using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EuroTrans.Core
{
    public class HistoricalTransplant
    {
        public int ID { get; set; }
        public string BloodTypeDH { get; set; }
        public string BloodTypeRP { get; set; }
        public bool Successful { get; set; }

        public HistoricalTransplant(int id, string bloodTypeDH, string bloodTypeRP, bool successful)
        {
            ID = id;
            BloodTypeDH = bloodTypeDH;
            BloodTypeRP = bloodTypeRP;
            Successful = successful;
        }
    }
}