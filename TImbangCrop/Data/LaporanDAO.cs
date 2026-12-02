using System;
using System.Collections.Generic;
using Npgsql;
using TimbangCrop.Models;

namespace TimbangCrop.Data
{
    public class LaporanDAO
    {
        public const string StatusAman = "AMAN";
        public const string StatusAnomali = "ANOMALI";
        public const string StatusApproved = "APPROVED";
        public const string StatusRejected = "REJECTED";
        private const string CteStatus =
            "WITH status_trx AS ( " +
            "  SELECT id_timbangan, " +
            "         BOOL_OR(status = 'ANOMALI') AS pernah_anomali, " +
            "         (ARRAY_AGG(status ORDER BY timestamp DESC))[1] AS status_akhir " +
            "  FROM log_penimbangan GROUP BY id_timbangan ) ";

        public static List<TransaksiAnomali> GetTransaksiAnomaliTertahan()
        {
            var hasil = new List<TransaksiAnomali>();

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            KomoditasJoin(conn, out string namaExpr, out string join);
            string sql = CteStatus +
                $"SELECT p.id_timbangan, pb.tanggal, pb.no_surat_jalan, {namaExpr} AS nama_komoditas, " +
                "       pb.berat_surat_jalan, p.berat_netto " +
                "FROM penimbangan p " +
                "JOIN penerimaan_barang pb ON pb.id_penerimaan = p.id_penerimaan " +
                join +
                "JOIN status_trx s ON s.id_timbangan = p.id_timbangan " +
                "WHERE s.status_akhir = 'ANOMALI' " +
                "ORDER BY pb.tanggal ASC";

            using var cmd = new NpgsqlCommand(sql, conn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                hasil.Add(new TransaksiAnomali
                {
                    IdTimbangan = rd.GetString(0),
                    Tanggal = rd.IsDBNull(1) ? DateTime.MinValue : rd.GetDateTime(1),
                    NoSuratJalan = rd.IsDBNull(2) ? "-" : rd.GetString(2),
                    NamaKomoditas = rd.IsDBNull(3) ? "-" : rd.GetString(3),
                    BeratSuratJalan = rd.IsDBNull(4) ? 0 : Convert.ToDouble(rd.GetValue(4)),
                    BeratNetto = rd.IsDBNull(5) ? 0 : Convert.ToDouble(rd.GetValue(5))
                });
            }

            return hasil;
        }

        public static int HitungAnomaliTertahan()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = CteStatus + "SELECT COUNT(*) FROM status_trx WHERE status_akhir = 'ANOMALI'";
            using var cmd = new NpgsqlCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static RekapLaporan GetRekap(string namaPeriode, DateTime dari, DateTime sampai)
        {
            var rekap = new RekapLaporan(namaPeriode, dari.Date, sampai.Date);

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            KomoditasJoin(conn, out string namaExpr, out string join);
            string sql = CteStatus +
                $"SELECT {namaExpr} AS nama_komoditas, " +
                "       COUNT(p.id_timbangan) AS jumlah_trip, " +
                "       COALESCE(SUM(pb.berat_surat_jalan), 0) AS total_sj, " +
                "       COALESCE(SUM(p.berat_netto), 0) AS total_netto, " +
                "       COUNT(*) FILTER (WHERE s.pernah_anomali) AS jumlah_anomali, " +
                "       COUNT(*) FILTER (WHERE s.status_akhir = 'ANOMALI') AS jumlah_tertahan " +
                "FROM penimbangan p " +
                "JOIN penerimaan_barang pb ON pb.id_penerimaan = p.id_penerimaan " +
                join +
                "LEFT JOIN status_trx s ON s.id_timbangan = p.id_timbangan " +
                "WHERE pb.tanggal >= @dari AND pb.tanggal < @sampai " +
                $"GROUP BY {namaExpr} " +
                "ORDER BY 1";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("dari", dari.Date);
            cmd.Parameters.AddWithValue("sampai", sampai.Date.AddDays(1)); // < hari berikutnya = sampai akhir hari

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                rekap.TambahItem(new RekapKomoditas
                {
                    NamaKomoditas = rd.IsDBNull(0) ? "-" : rd.GetString(0),
                    JumlahTrip = Convert.ToInt32(rd.GetValue(1)),
                    TotalBeratSuratJalan = Convert.ToDouble(rd.GetValue(2)),
                    TotalBeratNetto = Convert.ToDouble(rd.GetValue(3)),
                    JumlahAnomali = Convert.ToInt32(rd.GetValue(4)),
                    JumlahTertahan = Convert.ToInt32(rd.GetValue(5))
                });
            }

            return rekap;
        }

        private static void KomoditasJoin(NpgsqlConnection conn, out string namaExpr, out string join)
        {
            const string cek =
                "SELECT COUNT(*) FROM information_schema.columns " +
                "WHERE table_name = 'komoditas' AND column_name IN ('id_komoditas', 'nama_komoditas')";
            using var cmd = new NpgsqlCommand(cek, conn);
            bool adaTabelKomoditas = Convert.ToInt32(cmd.ExecuteScalar()) == 2;

            if (adaTabelKomoditas)
            {
                namaExpr = "COALESCE(k.nama_komoditas, pb.id_komoditas)";
                join = "LEFT JOIN komoditas k ON k.id_komoditas = pb.id_komoditas ";
            }
            else
            {
                namaExpr = "pb.id_komoditas";
                join = "";
            }
        }
    }
}