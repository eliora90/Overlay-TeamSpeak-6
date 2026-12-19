# Windows için TeamSpeak 6 oyun içi sesli sohbet göstergesi

[English](README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Polski](README.pl.md) · [简体中文](README.zh-CN.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português (Brasil)](README.pt-BR.md) · **Türkçe**

**Oyundan çıkmadan TeamSpeak 6 kanalında kimin konuştuğunu görün.** TS6 Overlay, ses kanalınızdaki katılımcıları oyun ekranında gösterir. Konuşanların adları kalın yazıyla ve renkli bir çerçeveyle vurgulanır. Mikrofonun ve sesin kapalı olduğunu ayrı kırmızı simgeler gösterir.

**[Windows x64 için son sürümü indirin](https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest)** · [MIT lisansı](LICENSE)

TS6 Overlay, Windows 10 ve 11’in 64 bit sürümlerinde **TeamSpeak 6.0.0-beta5.3** beta istemcisiyle çalışır. Bu bağımsız proje on dilde kullanılabilir. Kılavuz, uygulamanın 1.1.1 sürümünü kapsar.

![TeamSpeak 6 oyun içi göstergesinde üç farklı arka plan saydamlığıyla konuşan ve sesi kapalı katılımcılar](assets/screenshots/teamspeak-6-overlay.png)

## TS6 bağlantısını kurma

1. Aynı bilgisayarda TeamSpeak 6’yı açıp bir ses kanalına katılın. Yalnızca göstergeyi kullanacak kişinin programı kurması yeterlidir. Bot veya sunucu yöneticisi yetkisi gerekmez.
2. TeamSpeak ayarlarında **Remote Apps** erişimini açıp bağlantı noktasını kontrol edin. TS6 Overlay başlangıçta **5899** değerini kullanır. Stream Deck gibi bir uygulamanız varsa **Uygulama** sekmesine TeamSpeak’teki bağlantı noktasını girin.
3. **Assets** bölümünden EXE dosyasını indirin, kalıcı bir klasöre kaydedin ve çalıştırın. Windows sürümüne .NET dahildir. TeamSpeak izin istediğinde **TS6 Overlay** için erişimi onaylayın.
4. Windows bildirim alanındaki simgeye sağ tıklayıp **Settings** menüsünü açın. Her yeni sürüm ilk kez İngilizce açılır. Üstteki listeden **Türkçe** seçeneğini belirleyip **Kaydet** düğmesine tıklayın.

**Paneli taşıma.** Ayarlar açıkken masaüstündeki bir adı sürükleyerek tüm listeyi taşıyabilirsiniz. Fare düğmesini bıraktığınızda konum kaydedilir. Ayarları kapattığınızda önceki kilit durumu geri yüklenir.

Paneli göstermek veya gizlemek için `Alt+T` tuşlarına basın ya da simgeye çift tıklayın. Konumunu değiştirmek için **Yer paylaşımını taşı** seçeneğini kullanın, bir adı sürükleyin ve **Yer paylaşımını kilitle** seçeneğini seçin.

## Görünüm ve renkler

- Konuşma aralarında ekranın boş kalması için **Yalnızca konuşanlar** seçeneğini belirleyin ve **Uygulama** sekmesindeki **Oyunda durum mesajlarını göster** ayarını kapatın.
- **Yer paylaşımı** sekmesinde yazı boyutunu, hizalamayı, panel genişliğini ve avatar konumunu ayarlayın. **Renkler** bölümünde metin, vurgu ve arka plan renklerini seçebilirsiniz. **Etiket saydamlığı** yalnızca arka planı etkiler. %100 değerinde bile adlar, çerçeveler, avatarlar ve simgeler görünür kalır.
- Değişiklikler önizlemeye ve oyuna anında yansır. **Kaydet** düğmesi pencereyi açık tutar. **İptal** veya Esc yalnızca son kayıttan sonraki değişiklikleri geri alır.

![Türkçe görünüm ayarları, konuşan kişi önizlemesi ve renkler](assets/screenshots/tr-overlay.png)

## Takma adın yanında isim gösterme

Her oyuncu TeamSpeak’te kendi takma adına ve ardından kalem simgesine tıklayabilir. İstemcinin **Açıklama** alanına örneğin `Deniz` yazıp kaydedin. Uygulamada **Takma ad ve açıklamadaki ad** seçeneğini belirlediğinizde `TakmaAd (Deniz)` görünür. Açıklama boşsa yalnızca takma ad gösterilir.

## Bağlantı ve güncellemeler

**Uygulama** sekmesinden bağlantı noktasını, klavye kısayolunu, Windows ile başlatmayı ve tıklamaların oyuna iletilmesini ayarlayabilirsiniz. Bağlantı durumu pencerenin altında görünür.

Sürümünüzü GitHub’daki en son kararlı sürümle karşılaştırmak için **Güncellemeleri denetle** düğmesine tıklayın. **Başlangıçta güncellemeleri denetle** seçeneği varsayılan olarak kapalıdır. Yeni bir sürüm varsa **GitHub’ı aç** düğmesine tıklayıp EXE dosyasını indirin. **Çıkış** ile eski sürümü kapattıktan sonra dosyayı değiştirin. Kurulum elle yapılır.

![Türkçe Uygulama sekmesinde TeamSpeak bağlantı noktası ve güncelleme denetimi](assets/screenshots/tr-application.png)

## Sorun giderme ve yerel veriler

Liste boşsa bağlantı noktasını, erişim iznini ve ses kanalını kontrol edin. Birden fazla sunucuya bağlıysanız ilk bağlantı kullanılır. Tam ekranda gösterge görünmüyorsa kenarlıksız pencere modunu deneyin.

TS6 Overlay, TeamSpeak’e `127.0.0.1` üzerinden bağlanır. Avatarları indirir ve güncellemeleri denetlerken GitHub’a erişir. Telemetri göndermez. Ayarlar ve anahtar `%LocalAppData%\TS6Overlay\` klasöründe saklanır. `apikey-<port>.bin` dosyasını paylaşmayın. Windows anahtarı kullanıcı hesabınızla korur. 1.1.1 sürümüne geçerken TeamSpeak, TS6 Overlay için yeniden izin isteyebilir.

**1.1.1 sürümüne geçiş.** Eski sürümün otomatik başlatma seçeneğini kapatıp bildirim alanındaki simgeden çıkış yapın. Ayarlarınızı korumak için yeni sürümü ilk kez çalıştırmadan önce eski profilden yalnızca `config.json` dosyasını yeni klasöre kopyalayın.

[Kaynak koddan derleme (İngilizce)](README.md#building-from-source)

İlk sürüm, Hermes Agent (OpenAI ChatGPT 6 Sol + DeepSeek v4 flash 0713) ile vibe coding yöntemi kullanılarak oluşturuldu. v1.1.1 güncellemesi Codex’te ChatGPT 6.3-Astra ile geliştirildi.

## Projeyi destekleyin

Bu uygulamayı faydalı bulduysanız ve teşekkür etmek isterseniz bağış yapabilirsiniz. Göndermeden önce kripto para birimini ve ağı kontrol edin.

**ETH · Ethereum**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```

**BTC · Bitcoin**

```
bc1q89lj338xc7m76s92mmem7am0pfa59mchcmu7ze
```

**TRX · TRON**

```
TDRiD5UBuSNdTcpq2YUsLY7ap5ePRgQNTd
```

**BNB · BNB Smart Chain (BSC)**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```
