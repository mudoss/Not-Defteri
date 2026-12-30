# Not Defteri

Not Defteri, Windows için sade ve koyu temalı bir metin düzenleyicidir.

## Ne İşe Yarar
Not Defteri, Windows Notepad'in yerine geçen hafif bir düz metin düzenleyicisidir: dikkat dağıtmayan koyu arayüzüyle not almak ve kod yazmak için tasarlanmıştır.

---

## Program Özellikleri

- **📝 Hızlı düzenleme**: dosyalar anında açılır ve düzenlenir.
- **🌙 Koyu arayüz**: gece çalışırken göz yormaz.
- **💾 Standart dosyalar**: `.txt` dosyalarını sorunsuz açın, düzenleyin ve kaydedin.
- **🔎 Bul ve değiştir**: Bul (`Ctrl+F`), Sonrakini bul (`F3`), Değiştir (`Ctrl+H`) ve Satıra git (`Ctrl+G`).
- **🧾 Kodlama ve satır sonları**: UTF-8, BOM'lu UTF-8, UTF-16 LE / BE ya da ANSI olarak açın ve kaydedin; Windows (CRLF), Unix (LF) veya Macintosh (CR) satır sonlarını seçin — durum çubuğundaki kodlama ya da satır sonu yazısına tıklamanız yeterli.
- **🖋️ Biçimlendirme**: sözcük kaydırma, yazı tipi seçimi, yakınlaştırma, tarih-saat ekleme (`F5`), sayfa düzeni ve yazdırma.
- **🧰 Ekstra**: seçili metni Bing'de arama (`Ctrl+E`), sağ tık menüsünden sağdan sola yazma ve Unicode denetim karakterleri.
- **🪄 Windows Notepad'in yerine geçer**: kurulum, `notepad.exe` açıldığında Not Defteri'nin açılmasını sağlar; kaldırınca orijinal Notepad geri gelir.

---

## Ekran Görüntüleri

![Önizleme](screenshot.png)

---

## Nasıl Kullanılır

1. Not Defteri'ni başlatın.
2. Not yazın ya da var olan bir metin dosyasını açın.
3. Belgenizi kaydedin.

---

## İndirme ve Kurulum

1. [Releases](https://github.com/mudoss/Not-Defteri/releases) sayfasından `NotDefteri-Setup.exe` indirip çalıştırın (yönetici izni gerekir); `NotDefteri.exe` taşınabilir kopyadır, `NotDefteriLauncher.exe` kurulumun kullandığı küçük başlatıcıdır.
2. Kurulum masaüstü ve Başlat menüsü kısayollarını ekler ve `notepad.exe` komutunu Not Defteri'ne yönlendirir. `Revert to Windows Notepad.cmd` (ya da **Ayarlar > Uygulamalar**'dan kaldırmak) orijinal Notepad'i geri getirir.
3. Windows 10 ve Windows 11'de çalışır — gereken .NET Framework 4.x Windows ile birlikte gelir.

Ayarlar `%APPDATA%\NotDefteri` klasöründe tutulur.

---

## Klavye Kısayolları

| Tuşlar | İşlem |
|---|---|
| `Ctrl+N` / `Ctrl+Shift+N` | Yeni belge / yeni pencere |
| `Ctrl+O` | Aç |
| `Ctrl+S` / `Ctrl+Shift+S` | Kaydet / Farklı kaydet |
| `Ctrl+P` | Yazdır |
| `Ctrl+Z` / `Ctrl+X` / `Ctrl+C` / `Ctrl+V` / `Ctrl+A` | Geri al / kes / kopyala / yapıştır / tümünü seç |
| `Ctrl+F` / `F3` / `Shift+F3` | Bul / sonrakini bul / öncekini bul |
| `Ctrl+H` | Değiştir |
| `Ctrl+G` | Satıra git (sözcük kaydırma kapalıyken) |
| `F5` | Tarih ve saat ekle |
| `Ctrl+Plus` / `Ctrl+Minus` / `Ctrl+0` | Yakınlaştır / uzaklaştır / sıfırla |
| `Ctrl+E` | Seçili metni Bing'de ara |
| `Del` | Seçimi sil |

---

## Lisans

Not Defteri **PolyForm Noncommercial License 1.0.0** ile lisanslıdır — bkz. [LICENSE](LICENSE) veya <https://polyformproject.org/licenses/noncommercial/1.0.0>.

- **İzin verilen:** kişisel ve diğer ticari olmayan kullanım (inceleme, hobi projeleri, özel eğlence, araştırma, ticari olmayan kuruluşlar).
- **Yasak:** ticari kullanım, ticari dağıtım ve programın satılması.

Copyright (c) 2026 mudoss. Ticari lisans için yazarla iletişime geçin.
