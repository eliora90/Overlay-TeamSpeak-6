"""Public-release hygiene checks: no personal data leaks in tracked sources.

Two layers:

* optional local blocklist ``tests/personal-tokens.txt`` (git-ignored, never
  published) listing real nicknames / names of the owner's TeamSpeak server;
  it is read when present so the repository never has to contain them;
* generic shape checks (consumer e-mail domains, non-synthetic GUIDs) that work
  in a fresh clone.
"""
import os
from pathlib import Path
import re
import struct
import unittest

ROOT = Path(__file__).resolve().parents[1]
BLOCKLIST = Path(__file__).resolve().parent / "personal-tokens.txt"
SOURCE_FILES = sorted(
    [path for path in (ROOT / "src").rglob("*.cs")
     if not {"obj", "bin"}.intersection(path.relative_to(ROOT).parts)]
    + list((ROOT / "tests").glob("*.py")) + list((ROOT / "scripts").glob("*.py"))
)
TRACKED_SOURCES = SOURCE_FILES + sorted(ROOT.glob("README*.md")) + sorted(ROOT.glob("src/*/*.csproj"))

CONSUMER_MAIL = re.compile(r"@(gmail|googlemail|yandex|ya|mail|inbox|bk|list|outlook|hotmail)\.(ru|com|by|kz)", re.I)
GUID = re.compile(r"\b[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\b")
URL = re.compile(r"https?://\S+")
# Public constants from specifications, not service identifiers.
KNOWN_PUBLIC_GUIDS = {"258eafa5-e914-47da-95ca-c5ab0dc85b11"}


def without_urls(text: str) -> str:
    """Drop links: the publishing account name legitimately appears in repository URLs."""
    return URL.sub("", text)


class SecurityHygieneTests(unittest.TestCase):
    def test_local_blocklist_is_absent_from_every_tracked_source(self):
        if not BLOCKLIST.exists():
            self.skipTest("no local blocklist")
        tokens = [t.strip() for t in BLOCKLIST.read_text(encoding="utf-8").splitlines()
                  if t.strip() and not t.startswith("#")]
        for path in TRACKED_SOURCES:
            text = without_urls(path.read_text(encoding="utf-8")).casefold()
            for token in tokens:
                self.assertFalse(token.casefold() in text, f"Private data found in {path.name}")

    def test_no_consumer_email_addresses(self):
        for path in TRACKED_SOURCES:
            found = CONSUMER_MAIL.search(path.read_text(encoding="utf-8"))
            self.assertFalse(bool(found), f"{path.name} contains a personal e-mail address")

    def test_no_windows_user_directories(self):
        for path in TRACKED_SOURCES:
            found = re.search(r"[a-z]:[\\/]+Users[\\/]+", path.read_text(encoding="utf-8"), re.I)
            self.assertFalse(bool(found), f"Private profile path in {path.name}")

    def test_release_executable_has_no_profile_paths(self):
        exe = Path(os.environ.get("TS6_RELEASE_EXE", ROOT / "publish" / "TS6Overlay.exe"))
        if "TS6_RELEASE_EXE" not in os.environ and not exe.is_file():
            self.skipTest("publish first or set TS6_RELEASE_EXE to the release artifact")
        # A compiler may retain the full path of a PDB even when no PDB is distributed.
        markers = [str(ROOT), "\\Users\\", "/Users/", "/home/"]
        if BLOCKLIST.exists():
            markers.extend(t.strip() for t in BLOCKLIST.read_text(encoding="utf-8").splitlines()
                           if t.strip() and not t.startswith("#"))
        binary = exe.read_bytes().lower()
        for marker in markers:
            for encoding in ("utf-8", "utf-16le"):
                self.assertFalse(marker.encode(encoding).lower() in binary,
                                 "Release executable contains private data or a local path")

    def test_docs_images_have_no_exif_or_text_chunks(self):
        for path in (ROOT / "assets").rglob("*.png"):
            data = path.read_bytes()
            self.assertEqual(data[:8], b"\x89PNG\r\n\x1a\n")
            pos = 8
            while pos < len(data):
                length, kind = struct.unpack_from(">I4s", data, pos)
                self.assertNotIn(kind, (b"eXIf", b"tEXt", b"iTXt", b"zTXt"), path.name)
                pos += length + 12
            self.assertEqual(pos, len(data))

    def test_local_key_storage_is_user_protected(self):
        source = (ROOT / "src/TS6Overlay/Config.cs").read_text(encoding="utf-8")
        self.assertIn("ProtectedData.Protect(", source)
        self.assertIn("ProtectedData.Unprotect(", source)
        self.assertIn("DataProtectionScope.CurrentUser", source)
        self.assertIn("apikey-{port}.bin", source)
        self.assertNotIn("AppDir", source)
        self.assertNotIn("File.WriteAllText(file, key)", source)

    def test_service_identifiers_stay_obviously_synthetic(self):
        # Documentation legitimately links GitHub attachment UUIDs; only code matters here.
        for path in SOURCE_FILES:
            for value in GUID.findall(path.read_text(encoding="utf-8")):
                if value.lower() in KNOWN_PUBLIC_GUIDS:
                    continue
                distinct = len(set(value.replace("-", "").lower()))
                self.assertLessEqual(distinct, 6, f"{path.name} contains a realistic GUID")

    def test_avatar_downloads_are_size_limited(self):
        source = (ROOT / "src/TS6Overlay/AvatarCache.cs").read_text(encoding="utf-8")
        self.assertIn("private const long MaxAvatarBytes", source)
        self.assertIn("ContentLength", source)
        self.assertIn("ReadAsStreamAsync", source)

    def test_avatar_downloads_accept_only_http_and_https(self):
        source = (ROOT / "src/TS6Overlay/AvatarCache.cs").read_text(encoding="utf-8")
        self.assertIn("Uri.UriSchemeHttps", source)
        self.assertIn("Uri.UriSchemeHttp", source)
        self.assertIn("Uri.TryCreate(url, UriKind.Absolute, out var uri)", source)
        self.assertIn("AllowAutoRedirect = false", source)
        self.assertIn("UseCookies = false", source)
        self.assertIn("uri.IsLoopback", source)
        self.assertIn("uri.UserInfo", source)


if __name__ == "__main__":
    unittest.main()
