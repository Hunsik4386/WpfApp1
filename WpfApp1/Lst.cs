using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WpfApp1
{
    public sealed class Lst
    {
        private readonly string fp;
        private readonly Dictionary<string, HashSet<string>> mp;

        public Lst(string p)
        {
            fp = p;
            mp = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            ld();
        }

        public string[] ls()
        {
            return mp.Keys.ToArray();
        }

        public string[] gt(string nm)
        {
            nm = nn(nm);
            HashSet<string> st;
            return mp.TryGetValue(nm, out st) ? st.ToArray() : new string[0];
        }

        public void cr(string nm)
        {
            nm = nn(nm);
            if (mp.ContainsKey(nm)) throw new ArgumentException("такий список вже є");
            mp[nm] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            sv();
        }

        public void ad(string nm, string cd)
        {
            nm = nn(nm);
            cd = nc(cd);
            if (!mp.ContainsKey(nm)) mp[nm] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            mp[nm].Add(cd);
            sv();
        }

        private void ld()
        {
            if (!File.Exists(fp)) return;

            foreach (var ln in File.ReadAllLines(fp))
            {
                if (string.IsNullOrWhiteSpace(ln)) continue;

                var p = ln.Split('|');
                if (p.Length != 2) continue;

                var nm = p[0].Trim();
                if (string.IsNullOrWhiteSpace(nm)) continue;

                var st = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var cs = p[1].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var c in cs)
                {
                    var cd = c.Trim();
                    if (!string.IsNullOrWhiteSpace(cd) && cd.All(char.IsDigit))
                        st.Add(cd);
                }

                mp[nm] = st;
            }
        }

        private void sv()
        {
            using (var wr = new StreamWriter(fp, false))
            {
                foreach (var x in mp)
                    wr.WriteLine(x.Key + "|" + string.Join(",", x.Value));
            }
        }

        private string nn(string nm)
        {
            nm = (nm ?? "").Trim();
            if (string.IsNullOrWhiteSpace(nm)) throw new ArgumentException("назва списку порожня");
            if (nm.Contains("|")) throw new ArgumentException("у назві не можна |");
            return nm;
        }

        private string nc(string cd)
        {
            cd = (cd ?? "").Trim();
            if (string.IsNullOrWhiteSpace(cd)) throw new ArgumentException("штрих-код порожній");
            if (!cd.All(char.IsDigit)) throw new ArgumentException("штрих-код має містити лише цифри");
            if (cd.Contains(",") || cd.Contains("|")) throw new ArgumentException("у коді не можна , або |");
            return cd;
        }
    }
}
