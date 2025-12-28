using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace anamnezOtomasyonu
{
    internal class hekimBilgi
    {
        // Bu fonksiyon, Hasta nesnesini alıp bir rapor (string) döndürecek
        public static string AnalizEt(patientData hasta)
        {
            StringBuilder rapor = new StringBuilder();
            rapor.AppendLine($"--- KLİNİK KARAR DESTEK RAPORU ({hasta.KayitTarihi.ToShortDateString()}) ---");
            rapor.AppendLine($"Hasta: {hasta.Name} | Yaş: {hasta.Age}");
            rapor.AppendLine("--------------------------------------------------");

            if (hasta.anamnez.Contains("Hepatit B") || hasta.anamnez.Contains("Hepatit C") || hasta.anamnez.Contains("HIV") || hasta.anamnez.Contains("Tuberküloz"))
            {
                rapor.AppendLine("⚠️⚠️⚠️HASTANIN BULAŞICI HASTALIĞI MEVCUTTUR⚠️⚠️⚠️");
                rapor.AppendLine("Bulaşı engellemek için mutlaka önlemlerinizi alın!\n");
            }

            bool diyabetVar = hasta.anamnez.Contains("Tip 1 Diyabet") || hasta.anamnez.Contains("Tip 2 Diyabet");

            if (diyabetVar)
            {
                rapor.AppendLine("⚠️ DİYABET YÖNETİMİ:");
                rapor.AppendLine("- HbA1c değeri son 3 ay içinde ölçüldü mü? (< %7 ideal, > %9 elektif işlem ertelenmeli).");
                rapor.AppendLine("- Sabah randevusu verilmeli ve hasta tok gelmeli.\n");
            }
            if (hasta.anamnez.Contains("İnsülin"))
            {
                rapor.AppendLine("İnsülin kullanımı mevcuttur.");
                rapor.AppendLine("Hasta randevu öncesi rutin kahvaltısını ve rutin dozunu kullanmalıdır.");
            }
            if (hasta.anamnez.Contains("Hipotiroid"))
            {
                rapor.AppendLine("⚠️ HİPOTİROİD MEVCUT:");
                rapor.AppendLine("Kontrolsüz hastalarda elektif tedavi ertelenir. İlaç (Levotiroksin) kullanan stabil hastalarda rutin tedavi uygulanır");
                rapor.AppendLine("Sedatife, anesteziğe karşı aşırı duyarlılık gelişebilir. Doz azaltılmalıdır.");
            }
            if (hasta.anamnez.Contains("Hipertiroid"))
            {
                rapor.AppendLine("⚠️ HİPERTİROİD MEVCUT:");
                rapor.AppendLine("Kontrolsüz hastalarda kesinlikle kontrendikedir.");
                rapor.AppendLine("Maksimum 0.036 mg epinefrin (yaklaşık 2 karpül 1:100.000 adrenalinli anestezik) aşılmamalıdır.");
            }
            //List<string> glp1Ilaclari = new List<string> { "Ozempic", "Wegovy", "Rybelsus", "Saxenda", "Trulicity" };
            
            if (hasta.anamnez.Contains("GLP-1 Agonisti"))
            {
                rapor.AppendLine("🔴 KRİTİK UYARI (GLP-1 AGONİSTİ):");
                rapor.AppendLine("  Hasta GLP-1 agonisti kullanıyor. Mide boşalması gecikmiş olabilir.");
                rapor.AppendLine("  Sedasyon/Genel Anestezi yapılacaksa pulmoner aspirasyon riski yüksektir!");
                rapor.AppendLine("  Haftalık doz ise işlemden 1 hafta önce kesilmesi için konsültasyon isteyin.\n");
            }
           

            if (hasta.anamnez.Contains("Hipertansiyon"))
            {
                rapor.AppendLine("⚠️ HİPERTANSİYON YÖNETİMİ:");
                rapor.AppendLine("- İşlem öncesi tansiyon ölçülmeli. >180/110 mmHg ise işlem KESİNLİKLE yapılmaz.");
                rapor.AppendLine("140-159/90-99 mmHg ise lokal anestezikte epinefrin dozu kısıtlanır.(Max: 0.04 mg)");
                rapor.AppendLine("160-179/100-109 mmHg ise elektif işlemlerin ertelenmeli ancak acil ağrı dindirme, pulpotomi veya basit çekim gibi işlemler, sıkı monitörizasyon ve anksiyete kontrolü (sedasyon, nitröz oksit) altında yapılabilir.\n");
            
                if (hasta.anamnez.Contains("Beta Bloker"))
                {
                    rapor.AppendLine("🔴 İLAÇ ETKİLEŞİMİ UYARISI:");
                    rapor.AppendLine("  Hasta Non-selektif Beta Bloker kullanıyor.");
                    rapor.AppendLine("  Epinefrinli anestezik hipertansif kriz yapabilir.");
                    rapor.AppendLine("  ÖNERİ: Mepivakain (%3) kullanın veya max 1 karpül ile sınırlayın.\n");
                }
            }
            
            if (hasta.anamnez.Contains("Osteoporoz") || hasta.anamnez.Contains("Bifosfonat"))
            {
                rapor.AppendLine("⚠️ MRONJ (Çene Kemikonekrozu) RİSKİ:");
                rapor.AppendLine("- Hasta bifosfonat grubu ilaç kullanıyor.");
                rapor.AppendLine("- İlaç kullanım süresi sorgulanmalı (>4 yıl ise risk artar).");
                rapor.AppendLine("- CTX testine güvenmeyin (AAOMS 2022).");
                rapor.AppendLine("- Çekim yerine mümkünse kanal tedavisi tercih edin.\n");
            }

            if (hasta.anamnez.Contains("Kortizon"))
            {
                rapor.AppendLine("⚠️ ADRENAL YETMEZLİK RİSKİ:");
                rapor.AppendLine("- Risk Grubu: Son 1 yıl içinde, 2-3 haftadan uzun süre, günde 20 mg Hidrokortizon eşdeğeri (veya 5 mg Prednizolon, 0.75 mg Deksametazon) veya daha yüksek dozda steroid kullanan hastalar. \r\nMajör cerrahide stres dozu gerekebilir.\n");
            }

            if (hasta.anamnez.Contains("Antikoagülan"))
            {
                rapor.AppendLine("⚠️ ANTİKOAGÜLAN KULLANIMI");
                rapor.AppendLine("Warfarin(Coumadin) kullanılıyorsa: INR>4 işlem kontrendikedir.");
                rapor.AppendLine("Yeni nesil antikoagülan kullanılıyorsa: Periodontal tedavi, 1-2 diş çekimi -> İlaç kesilmez.");
                rapor.AppendLine("Çoklu çekim, flep cerrahisi: Rivaroksaban/Edoksaban işlem günü sabah dozu atlanır. Apikaban/Dabigatran genelde sabah dozu atlanır veya 24 saat(2 doz) ara verilir.\n");
                if (hasta.anamnez.Contains("Böbrek Yetmezliği")) { rapor.AppendLine("Böbrek yetmezliği mevcut: KONSÜLTASYON ŞART\n"); }
            }

            if (hasta.anamnez.Contains("Antiagregan"))
            {
                rapor.AppendLine("⚠️ ANTİAGREGAN KULLANIMI");
                rapor.AppendLine("Tekli kullanım: İlaç kesilmez, lokal kanama kontrolü yeterlidir.");
                rapor.AppendLine("İkili kullanım: Diş hekimi tarafından kesilmemelidir. KONSÜLTASYON ŞARTTIR.\n");
            }

            if (hasta.anamnez.Contains("Kalp Nakli") || hasta.anamnez.Contains("Konjenital Kalp Hastalıkları") || hasta.anamnez.Contains("Prostetik Kalp Kapağı") || hasta.anamnez.Contains("Endokardit Öyküsü")) {
                rapor.AppendLine("⚠️ Hastanın ANTİBİYOTİK PROFİLAKSİSİ endikasyonu mevcuttur.");
                rapor.AppendLine("İşlemden 30-60 dk önce yetişkinlerde 2g Amoksisilin");
                rapor.AppendLine("PENİSİLİN ALERJİSİ MEVCUTSA: ○ Azitromisin (500mg) veya Klaritromisin (500mg).○ Doksisiklin (100mg).○ Sefaleksin (2g) - Anafilaksi öyküsü olmayan alerjilerde.\n");
            }
            if (hasta.anamnez.Any(x => x.Contains("Hemofili") || x.Contains("Von Willebrand")))
            {
                rapor.AppendLine("🩸 HEMATOLOJİ UYARISI (Hemofili / vWD):");
                rapor.AppendLine("  - BLOK ANESTEZİ RİSKİ: Faktör düzeyi %50-75 olmadan blok yapma (Derin hematom riski).");
                rapor.AppendLine("  - ÇEKİM: Basit çekim için faktör %30-50 olmalı + Traneksamik asit kullanılmalı.");
                rapor.AppendLine("  - Majör cerrahide hedef %75-100'dür.");
                rapor.AppendLine("  - İnhibitör varlığı sorgulanmalı (Varsa sadece hastane ortamında tedavi).");
            }
            if (hasta.anamnez.Contains("Anemi"))
            {
                rapor.AppendLine("🩸 ANEMİ KONTROLÜ:");
                rapor.AppendLine("  - Hemoglobin (Hb) değeri sorgula.");
                rapor.AppendLine("  - Hb < 10 g/dL ise genel anestezi ve elektif cerrahi RİSKLİDİR (Hipoksi riski).");
                rapor.AppendLine("  - Sadece lokal anestezi ile acil işlemler yapılabilir.");
            }

            if (hasta.anamnez.Contains("Kemoterapi"))
            {
                rapor.AppendLine("☢️ KEMOTERAPİ HASTASI:");
                rapor.AppendLine("  - ZAMANLAMA: Kürden sonraki 7-14. günler (Nadir dönemi) işlem YAPMA.");
                rapor.AppendLine("  - En uygun zaman: Bir sonraki kürden hemen önceki hafta (17-20. günler).");
                rapor.AppendLine("  - KAN TABLOSU İSTE:");
                rapor.AppendLine("    * Nötrofil (ANC) < 1000 ise: Sadece acil işlem + Geniş spektrumlu antibiyotik.");
                rapor.AppendLine("    * Trombosit < 40.000 ise: İnvaziv işlem YASAK (Spontan kanama riski).");
                rapor.AppendLine("    * Trombosit 40k-75k arası: Lokal hemostatik önlemlerle (sütür, spongostan) basit çekim.");
            }

            if (hasta.anamnez.Contains("Böbrek Yetmezliği") || hasta.anamnez.Contains("Diyaliz Öyküsü"))
            {
                rapor.AppendLine("⚠️ BÖBREK VE DİYALİZ YÖNETİMİ:");
                rapor.AppendLine("  - ZAMANLAMA: Diyaliz günü işlem YAPMA (Heparin/Kanama riski).");
                rapor.AppendLine("  - Diyalizden bir gün sonra (Diyaliz dışı gün) tedavi için en uygun zamandır.");
                rapor.AppendLine("  - Şant (Fistül) kolundan tansiyon ölçme, damar yolu açma.");
                rapor.AppendLine("  - Antibiyotik profilaksisi için Nefroloji konsültasyonu iste.");

                // İlaç Toksisitesi
                rapor.AppendLine("  💊 İLAÇ UYARISI (Nefrotoksisite):");
                rapor.AppendLine("    ❌ YASAK: NSAİİ grubu (İbuprofen, Apranax, Diklofenak, Majezik vb.).");
                rapor.AppendLine("    ✅ GÜVENLİ: Parasetamol (Minoset, Parol).");
                rapor.AppendLine("    ⚠️ DİKKAT: GFR < 30 ise antibiyotik doz aralığını aç (örn. 8 saat yerine 12 saat).");
            }

            if (hasta.anamnez.Contains("Radyoterapi"))
            {
                rapor.AppendLine("☢️ RADYOTERAPİ GEÇMİŞİ (ORN RİSKİ):");
                rapor.AppendLine("  - Toplam doz > 60 Gy ise Osteoradyonekroz riski YÜKSEK.");
                rapor.AppendLine("  - Mümkünse çekimden kaçın, kanal tedavisi yap.");
                rapor.AppendLine("  - Çekim zorunluysa: Flep kaldırma, travmatik çalışma.");
                rapor.AppendLine("  - PENTOCLO (Pentoksifilin + Tokoferol) protokolünü değerlendir.");
            }

            if (hasta.anamnez.Contains("Bifosfonat"))
            {
                rapor.AppendLine("🦴 MRONJ (Çene Kemik Nekrozu) RİSKİ:");
                rapor.AppendLine("  - CTX testine güvenme (AAOMS 2022).");

                if (hasta.anamnez.Contains("Kanser Tedavisi"))
                {
                    rapor.AppendLine("  🔴 ONKOLOJİ HASTASI (IV İlaç/Yüksek Doz):");
                    rapor.AppendLine("    - İLACI KESMEK ÖNERİLMEZ (İskelet olayları riski > Nekroz riski).");
                    rapor.AppendLine("    - Çekimden kaçın, kök kanal tedavisi veya koron amputasyonu yap.");
                }
                else
                {
                    rapor.AppendLine("  🟡 OSTEOPOROZ HASTASI (Oral İlaç):");
                    rapor.AppendLine("    - Kullanım < 4 yıl ise: İlaç kesilmez, işlem yapılır.");
                    rapor.AppendLine("    - Kullanım > 4 yıl veya Steroid kullanımı varsa: 2 ay ilaç tatili düşünülebilir.");
                }
            }

            if (rapor.Length < 150)
            {
                rapor.AppendLine("✅ Sistemik açıdan belirgin bir kontrendikasyon saptanmadı.");
            }
            

            return rapor.ToString();
        }
    }
}
