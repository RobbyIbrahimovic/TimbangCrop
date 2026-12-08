using System;
using System.Collections.Generic;
using System.Text;
using TimbangCrop.Models;

namespace TimbangCrop.Controllers
{
    public class PercentageToleranceValidator : IVerificationValidator
    {
        public VerificationResult ValidateWeight(double beratSuratJalan, double beratNettoRiil, double batasToleransiPersen)
        {
            if (beratSuratJalan <= 0)
            {
                return new VerificationResult
                {
                    IsValid = false,
                    DeviasiKg = Math.Round(beratNettoRiil - beratSuratJalan, 2),
                    PersentaseDeviasi = 0,
                    Pesan = "Berat surat jalan harus lebih dari 0 kg."
                };
            }

            double batasAman = Math.Abs(batasToleransiPersen);
            double selisihKg = beratNettoRiil - beratSuratJalan;
            double deviasiAbsKg = Math.Abs(selisihKg);
            double persenSelisih = Math.Round((deviasiAbsKg / beratSuratJalan) * 100.0, 2);
            bool isValid = persenSelisih <= batasAman;

            string selisihFormat = selisihKg >= 0 ? $"+{Math.Round(selisihKg, 2):0.00}" : $"{Math.Round(selisihKg, 2):0.00}";

            return new VerificationResult
            {
                IsValid = isValid,
                DeviasiKg = Math.Round(selisihKg, 2),
                PersentaseDeviasi = persenSelisih,
                Pesan = isValid
                    ? $"AMAN: Selisih {selisihFormat} kg (Deviasi: {persenSelisih:0.00}%, batas ±{batasAman:0.00}%)."
                    : $"ANOMALI: Selisih {selisihFormat} kg (Deviasi: {persenSelisih:0.00}% melebihi batas ±{batasAman:0.00}%)."
            };
        }
    }
}