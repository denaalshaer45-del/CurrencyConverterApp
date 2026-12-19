using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace CurrencyConverterApp
{
    public class CurrencyService
    {
        // SortedList عشان التواريخ تترتب تلقائيا من الأقدم للأحدث
        public SortedList<DateTime, ExchangeRateData> Archive { get; private set; }

        // List + Tuple للمفضلة - المطلوب في المشروع
        public List<Tuple<string, string>> Favorites { get; private set; }

        // ملف حفظ المفضلة
        private string favoritesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "favorites.txt");

        public CurrencyService()
        {
            Archive = new SortedList<DateTime, ExchangeRateData>();
            Favorites = new List<Tuple<string, string>>();
            LoadFavorites();
        }

        // قراءة المفضلة من الملف عند بدء التشغيل
        private void LoadFavorites()
        {
            try
            {
                if (!File.Exists(favoritesPath)) return;

                foreach (string line in File.ReadAllLines(favoritesPath))
                {
                    string[] parts = line.Split(',');
                    if (parts.Length == 2)
                    {
                        var pair = new Tuple<string, string>(parts[0].Trim(), parts[1].Trim());
                        if (!Favorites.Contains(pair))
                            Favorites.Add(pair);
                    }
                }
            }
            catch
            {
            }
        }

        // حفظ المفضلة في الملف
        private void SaveFavorites()
        {
            try
            {
                var lines = Favorites.Select(f => f.Item1 + "," + f.Item2);
                File.WriteAllLines(favoritesPath, lines);
            }
            catch
            {
            }
        }

        // تحميل ملف واحد
        public bool LoadFile(string filePath, out string error)
        {
            error = "";
            try
            {
                string json = File.ReadAllText(filePath);
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                ExchangeRateData data = serializer.Deserialize<ExchangeRateData>(json);

                DateTime date = DateTime.ParseExact(data.Date, "yyyy-MM-dd", null);

                if (data.Base != "USD")
                {
                    error = "العملة المرجعية يجب أن تكون USD";
                    return false;
                }
                if (!data.Rates.ContainsKey("USD") || data.Rates["USD"] != 1)
                {
                    error = "يجب أن يحتوي الملف على USD بسعر 1";
                    return false;
                }
                if (data.Rates.Any(r => r.Value <= 0))
                {
                    error = "جميع الأسعار يجب أن تكون موجبة";
                    return false;
                }

                if (Archive.ContainsKey(date))
                    Archive[date] = data;
                else
                    Archive.Add(date, data);

                return true;
            }
            catch (Exception ex)
            {
                error = "فشل قراءة الملف: " + ex.Message;
                return false;
            }
        }

        // أحدث يوم
        public ExchangeRateData GetLatest()
        {
            if (Archive.Count == 0) return null;
            return Archive.Values[Archive.Count - 1];
        }

        // قاعدة التحويل المطلوبة في المشروع
        // الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر)
        public decimal Convert(decimal amount, string from, string to, ExchangeRateData data)
        {
            decimal fromRate = data.Rates[from];
            decimal toRate = data.Rates[to];
            return amount * (toRate / fromRate);
        }

        public decimal GetUnitRate(string from, string to, ExchangeRateData data)
        {
            return data.Rates[to] / data.Rates[from];
        }

        // إضافة للمفضلة بدون تكرار
        public bool AddFavorite(string from, string to)
        {
            var pair = new Tuple<string, string>(from, to);
            if (Favorites.Contains(pair)) return false;
            Favorites.Add(pair);
            SaveFavorites();
            return true;
        }

        public void RemoveFavorite(string from, string to)
        {
            Favorites.RemoveAll(f => f.Item1 == from && f.Item2 == to);
            SaveFavorites();
        }

        public void ClearFavorites()
        {
            Favorites.Clear();
            SaveFavorites();
        }
    }
}