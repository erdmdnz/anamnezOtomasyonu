using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text.Json;
using System.Windows.Forms;
using System.Xml.Linq;

namespace anamnezOtomasyonu
{
    public partial class Form1 : Form
    {
        public Dictionary<string, List<string>> sistemik = new Dictionary<string, List<string>>();
        public List<string> ilac = new List<string>();
        private bool isMainMenu = true, MIin6months = false;
        string seciliKategori = "";
        private patientData pd = new patientData();
        List<string> currentDiseases = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            getSystemicData();
            setSystemicData();
            getDrugData();
            setDrugData();
            getPatientLogs();
        }
        private void getSystemicData()
        {

            sistemik.Add("Kardiyovasküler Hastalýklar", new List<string> {
                "Hipertansiyon", "Kalp Yetmezliði", "Aritmi", "Koroner Arter Hastalýðý", "Endokardit Öyküsü", "MI Öyküsü"
            });

            sistemik.Add("Endokrin Hastalýklar", new List<string> {
                "Tip 1 Diyabet", "Tip 2 Diyabet", "Hipotiroidi", "Hipertiroidi", "Cushing Sendromu", "Addison Hastalýðý"
            });

            sistemik.Add("Nörolojik Hastalýklar", new List<string> {
                "Epilepsi", "Parkinson", "Alzheimer", "Multipl Skleroz (MS)", "Felç (Ýnme) Öyküsü"
            });

            sistemik.Add("Kan Hastalýklarý", new List<string> {
                "Hemofili", "Anemi", "Von Willebrand"
            });

            sistemik.Add("Osteoporoz", new List<string> {
                "Osteoporoz"
            });
            sistemik.Add("Böbrek Hastalýklarý", new List<string> {
                "Böbrek Yetmezliði", "Diyaliz Öyküsü"
            });
            sistemik.Add("Bulaþýcý Hastalýklar", new List<string> {
                "Hepatit B", "Hepatit C", "HIV", "Tuberküloz"
            });
            sistemik.Add("Diðer Hastalýklar", new List<string>
            {
                "Prostetik Kalp Kapaðý", "Konjenital Kalp Hastalýklarý", "Kalp Nakli", "Kemoterapi", "Radyoterapi", "Kanser Tedavisi"
            });
        }
        private void getDrugData()
        {
            ilac.Add("Bifosfonat");
            ilac.Add("Antiagregan");
            ilac.Add("Antikoagülan");
            ilac.Add("Antidepresan");
            ilac.Add("Antihipertansif");
            ilac.Add("Ýnsülin");
            ilac.Add("Kortizon");
            ilac.Add("Ýmmünsüpresan");
            ilac.Add("GLP-1 Agonisti");
            ilac.Add("Beta Bloker");
        }
        private void setDrugData()
        {
            listBox2.DataSource = null;
            listBox2.DataSource = new List<string>(ilac);

        }
        private void setSystemicData()
        {
            listBox1.DataSource = null;
            listBox1.DataSource = new List<string>(sistemik.Keys);
            isMainMenu = true;
            button1.Visible = false;

        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            string secilenOge = listBox1.SelectedItem.ToString();

            if (isMainMenu)
            {
                if (sistemik.ContainsKey(secilenOge))
                {
                    seciliKategori = secilenOge;
                    listBox1.DataSource = null;
                    listBox1.DataSource = sistemik[secilenOge];
                    isMainMenu = false;
                    button1.Visible = true;
                }
            }
            else
            {
                if (!listBoxSecilenler.Items.Contains(secilenOge))
                {
                    if (secilenOge == "MI Öyküsü")
                    {
                        DialogResult cevap = MessageBox.Show("MI öyküsü son 6 ay içinde mi?", "MI Öyküsü", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (cevap == DialogResult.Yes) { MIin6months = true; }
                        else { MIin6months = false; }
                    }
                    listBoxSecilenler.Items.Add(secilenOge);
                }
                else
                {
                    MessageBox.Show("Bu hastalýk zaten eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            setSystemicData();
        }

        private void listBox2_DoubleClick(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem == null) return;

            listBoxSecilenler.Items.Add((string)listBox2.SelectedItem);
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void sistemikTab_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBoxSecilenler.Items.Clear();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void getPatientLogs()
        {
            listBox3.Items.Clear();

            string klasorYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DentalHastaKayitlari");

            if (Directory.Exists(klasorYolu))
            {
                string[] dosyalar = Directory.GetFiles(klasorYolu, "*.json");

                foreach (string dosya in dosyalar)
                {
                    string dosyaAdi = Path.GetFileNameWithoutExtension(dosya);
                    listBox3.Items.Add(dosyaAdi);
                }
            }
        }


        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtAge.Text))
            {
                MessageBox.Show("Hasta ismi veya yaþý boþ olamaz.");
                return;
            }
            pd.ID = Guid.NewGuid().ToString();
            pd.Name = txtName.Text;
            pd.Age = txtAge.Text;
            pd.KayitTarihi = DateTime.Now;
            
            //öneriler eklenince buradan richtextobx içeriði de loglanacak

            foreach (var item in listBoxSecilenler.Items)
            {
                pd.anamnez.Add(item.ToString());
            }
            pd.hastaRapor = hekimBilgi.AnalizEt(pd);
            richTextBox1.Text = pd.hastaRapor;

            string jsonVeri = JsonSerializer.Serialize(pd, new JsonSerializerOptions { WriteIndented = true });
            string klasorYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DentalHastaKayitlari");
            if (!Directory.Exists(klasorYolu))
            {
                Directory.CreateDirectory(klasorYolu);
            }
            string dosyaAdi = $"{pd.Name}_{pd.Age}.json";
            string tamYol = Path.Combine(klasorYolu, dosyaAdi);
            File.WriteAllText(tamYol, jsonVeri);
            MessageBox.Show("Hasta baþarýyla kaydedildi!");
            getPatientLogs();
        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox3.SelectedItem == null) { return; }
            string secilenDosyaAdi = listBox3.SelectedItem.ToString();
            string klasorYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DentalHastaKayitlari");
            string tamDosyaYolu = Path.Combine(klasorYolu, secilenDosyaAdi + ".json");
            if (File.Exists(tamDosyaYolu))
            {
                try
                {
                    string okunanJson = File.ReadAllText(tamDosyaYolu);
                    patientData yuklenenHasta = JsonSerializer.Deserialize<patientData>(okunanJson);
                    txtName.Text = yuklenenHasta.Name;
                    txtAge.Text = yuklenenHasta.Age; 
                    richTextBox1.Text = yuklenenHasta.hastaRapor;
                    listBoxSecilenler.Items.Clear();
                    
                    if (yuklenenHasta.anamnez != null)
                    {
                        foreach (string hastalik in yuklenenHasta.anamnez)
                        {
                            listBoxSecilenler.Items.Add(hastalik);
                        }
                        if (yuklenenHasta.anamnez.Contains("Hepatit B") || yuklenenHasta.anamnez.Contains("Hepatit C") || yuklenenHasta.anamnez.Contains("HIV") || yuklenenHasta.anamnez.Contains("Tuberküloz"))
                        {
                            MessageBox.Show("Hastanýn bulaþýcý hastalýk anamnezi mevcuttur!", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }

                  //  string analizRaporu = hekimBilgi.AnalizEt(yuklenenHasta);
                   // richTextBox1.Text = analizRaporu;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya okunurken bir hata oluþtu: " + ex.Message);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox3.SelectedItem != null) {
                string klasorYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DentalHastaKayitlari");

            }
        }
    }
}
