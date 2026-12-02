using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace TimbangCrop.Models
{
    public class RekapKomoditas
    {
        public string NamaKomoditas { get; set; } = "-";
        public int JumlahTrip { get; set; }
        public double TotalBeratSuratJalan { get; set; }
        public double TotalBeratNetto { get; set; }
        public int JumlahAnomali { get; set; }
        public int JumlahTertahan { get; set; }

        public double TotalSusutKg => Math.Round(TotalBeratSuratJalan - TotalBeratNetto, 2);

        public double PersenSusut => TotalBeratSuratJalan > 0
            ? Math.Round(TotalSusutKg / TotalBeratSuratJalan * 100.0, 2)
            : 0;
    }


    public class RekapLaporan
    {
        private readonly List<RekapKomoditas> _items = new List<RekapKomoditas>();

        public string NamaPeriode { get; }
        public DateTime TanggalDari { get; }
        public DateTime TanggalSampai { get; }

        public RekapLaporan(string namaPeriode, DateTime tanggalDari, DateTime tanggalSampai)
        {
            if (tanggalSampai < tanggalDari)
                throw new ArgumentException("Tanggal akhir periode tidak boleh sebelum tanggal awal.");

            NamaPeriode = namaPeriode;
            TanggalDari = tanggalDari;
            TanggalSampai = tanggalSampai;
        }

        public IReadOnlyList<RekapKomoditas> Items => _items.AsReadOnly();

        public void TambahItem(RekapKomoditas item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        public int TotalTrip => _items.Sum(i => i.JumlahTrip);
        public double TotalBeratSuratJalan => Math.Round(_items.Sum(i => i.TotalBeratSuratJalan), 2);
        public double TotalBeratNetto => Math.Round(_items.Sum(i => i.TotalBeratNetto), 2);
        public double TotalSusutKg => Math.Round(TotalBeratSuratJalan - TotalBeratNetto, 2);
        public int TotalAnomali => _items.Sum(i => i.JumlahAnomali);
        public int TotalTertahan => _items.Sum(i => i.JumlahTertahan);
        public int TotalNormal => TotalTrip - TotalAnomali;

        public double PersenAnomali => TotalTrip > 0 ? Math.Round((double)TotalAnomali / TotalTrip * 100.0, 1) : 0;
        public double PersenNormal => TotalTrip > 0 ? Math.Round(100.0 - PersenAnomali, 1) : 0;


        public string ToCsv()
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.AppendLine($"Rekap TimbangCrop;Periode: {NamaPeriode} ({TanggalDari:dd/MM/yyyy} - {TanggalSampai:dd/MM/yyyy})");
            sb.AppendLine("Komoditas;Jumlah Trip;Total Berat SJ (kg);Total Berat Netto (kg);Susut (kg);Susut (%);Jumlah Anomali;Anomali Tertahan");

            foreach (var i in _items)
            {
                sb.AppendLine(string.Join(";",
                    Escape(i.NamaKomoditas),
                    i.JumlahTrip.ToString(inv),
                    i.TotalBeratSuratJalan.ToString("0.00", inv),
                    i.TotalBeratNetto.ToString("0.00", inv),
                    i.TotalSusutKg.ToString("0.00", inv),
                    i.PersenSusut.ToString("0.00", inv),
                    i.JumlahAnomali.ToString(inv),
                    i.JumlahTertahan.ToString(inv)));
            }

            sb.AppendLine(string.Join(";",
                "TOTAL",
                TotalTrip.ToString(inv),
                TotalBeratSuratJalan.ToString("0.00", inv),
                TotalBeratNetto.ToString("0.00", inv),
                TotalSusutKg.ToString("0.00", inv),
                (TotalBeratSuratJalan > 0 ? TotalSusutKg / TotalBeratSuratJalan * 100 : 0).ToString("0.00", inv),
                TotalAnomali.ToString(inv),
                TotalTertahan.ToString(inv)));

            return sb.ToString();
        }

        private static string Escape(string value)
        {
            value ??= "";
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }

    public class TransaksiAnomali
    {
        public string IdTimbangan { get; set; } = "";
        public DateTime Tanggal { get; set; }
        public string NoSuratJalan { get; set; } = "-";
        public string NamaKomoditas { get; set; } = "-";
        public double BeratSuratJalan { get; set; }
        public double BeratNetto { get; set; }


        public double SelisihKg => Math.Round(BeratNetto - BeratSuratJalan, 2);

        public double PersentaseDeviasi => BeratSuratJalan > 0
            ? Math.Round(Math.Abs(SelisihKg) / BeratSuratJalan * 100.0, 2)
            : 0;
    }
}