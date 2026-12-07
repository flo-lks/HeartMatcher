using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EuroTrans.Core;

namespace EuroTrans_ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HeartManager heartManager = new();
            HospitalManager hospitalManager = new();
            PatientManager patientManager = new(hospitalManager);
            CandidateManager candidateManager = new();

            var history = new List<HistoricalTransplant>
            {
                // O+ -> O+ (4/5)
                new HistoricalTransplant(1, "O+", "O+", true),
                new HistoricalTransplant(2, "O+", "O+", true),
                new HistoricalTransplant(3, "O+", "O+", true),
                new HistoricalTransplant(4, "O+", "O+", true),
                new HistoricalTransplant(5, "O+", "O+", false),

                // O- -> A+ (3/4)
                new HistoricalTransplant(6, "O-", "A+", true),
                new HistoricalTransplant(7, "O-", "A+", true),
                new HistoricalTransplant(8, "O-", "A+", true),
                new HistoricalTransplant(9, "O-", "A+", false),

                // A+ -> A+ (4/5)
                new HistoricalTransplant(10, "A+", "A+", true),
                new HistoricalTransplant(11, "A+", "A+", true),
                new HistoricalTransplant(12, "A+", "A+", true),
                new HistoricalTransplant(13, "A+", "A+", true),
                new HistoricalTransplant(14, "A+", "A+", false),

                // A- -> AB+ (3/4)
                new HistoricalTransplant(15, "A-", "AB+", true),
                new HistoricalTransplant(16, "A-", "AB+", true),
                new HistoricalTransplant(17, "A-", "AB+", true),
                new HistoricalTransplant(18, "A-", "AB+", false),

                // B- -> B- (2/3)
                new HistoricalTransplant(19, "B-", "B-", true),
                new HistoricalTransplant(20, "B-", "B-", true),
                new HistoricalTransplant(21, "B-", "B-", false),

                // B+ -> AB+ (3/4)
                new HistoricalTransplant(22, "B+", "AB+", true),
                new HistoricalTransplant(23, "B+", "AB+", true),
                new HistoricalTransplant(24, "B+", "AB+", true),
                new HistoricalTransplant(25, "B+", "AB+", false),

                // AB- -> AB- (2/3)
                new HistoricalTransplant(26, "AB-", "AB-", true),
                new HistoricalTransplant(27, "AB-", "AB-", true),
                new HistoricalTransplant(28, "AB-", "AB-", false),

                // A+ -> O+ (1/4)
                new HistoricalTransplant(29, "A+", "O+", false),
                new HistoricalTransplant(30, "A+", "O+", false),
                new HistoricalTransplant(31, "A+", "O+", false),
                new HistoricalTransplant(32, "A+", "O+", true),

                // B+ -> A+ (0/3)
                new HistoricalTransplant(33, "B+", "A+", false),
                new HistoricalTransplant(34, "B+", "A+", false),
                new HistoricalTransplant(35, "B+", "A+", false),

                // AB+ -> O- (0/3)
                new HistoricalTransplant(36, "AB+", "O-", false),
                new HistoricalTransplant(37, "AB+", "O-", false),
                new HistoricalTransplant(38, "AB+", "O-", false),

                // O+ -> O- (1/2)
                new HistoricalTransplant(39, "O+", "O-", false),
                new HistoricalTransplant(40, "O+", "O-", true)
            };

            var patient1 = new RecipientPatient(1, "John", "Doe", "O-", 45, 1, false);
            var heart1 = new DonorHeart(1, "A+", 50, 1, 1, false);

            var frequencyMatcher = new FrequencyMatcher(history);
            var result = frequencyMatcher.match(patient1, heart1);

            Console.WriteLine($"Frequency Match Result: {result}");

            /*
            ExtendedMatcher extendedMatcher = new();
            extendedMatcher.Match(patientManager, heartManager, candidateManager);

            if(candidateManager.GetAll().Count == 0)
            {
                Console.WriteLine("No matches found.");
            }

            foreach (Candidate match in candidateManager.GetAll())
            {
                Console.WriteLine($"Patient: {match.RecipientPatient.Firstname} {match.RecipientPatient.Lastname} - HerzId: {match.DonorHeart.Id}");
            }
            */
        }
    }
}