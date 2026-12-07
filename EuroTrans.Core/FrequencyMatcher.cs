using System;
using System.Collections.Generic;
using System.Text;

namespace EuroTrans.Core
{
    internal class FrequencyMatcher
    {
        List<HistoricalTransplant> history;
        public FrequencyMatcher(List<HistoricalTransplant> History)
        {
            history = History;
        }

        public double match(RecipientPatient recipient, DonorHeart donor)
        {
            int totalTransplants = 0;
            int successfulTransplants = 0;
            double result = 0.0;

            foreach (HistoricalTransplant transplant in history)
            {
                if (transplant.BloodTypeDH == donor.BloodType && transplant.BloodTypeRP == recipient.BloodType)
                {
                    totalTransplants++;
                    if (transplant.Successful == true) successfulTransplants++;
                }
            }

            result = (double)successfulTransplants / totalTransplants;

            return result;
        }
    }
}
