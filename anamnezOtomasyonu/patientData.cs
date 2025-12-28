using System;
using System.Collections.Generic;
using System.Text;

namespace anamnezOtomasyonu
{
    internal class patientData
    {
        public DateTime KayitTarihi { get; set; }
        public string ID { get; set; }
        public string Name { get; set; }
        public string Age { get; set; }

        public List<string> anamnez { get; set; } = new List<string>();
        public string hastaRapor { get; set; }
    }
}
