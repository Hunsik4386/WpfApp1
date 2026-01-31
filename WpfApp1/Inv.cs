using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WpfApp1
{
    public sealed class Inv
    {
        private readonly string fp;
        private readonly Dictionary<string, int> it;

        public Inv(string p)
        {
            fp = p;
            it = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            ld();
        }

        public int gt(string cd)
        {
            cd = nc(cd);
            int q;
            return it.TryGetValue(cd, out q) ? q : 0;
        }

        public void ad(string cd, int qt)
        {
            cd = nc(cd);
            if (qt <= 0) throw new ArgumentException("кількість має бути > 0");
            it[cd] = gt(cd) + qt;
            sv();
        }

        public void rm(string cd, int qt)
        {
            cd = nc(cd);
            if (qt <= 0) throw new ArgumentException("кількість має бути > 0");
            var cu = gt(cd);
            if (cu <= 0) throw new InvalidOperationException("товару нема");
            if (qt > cu) throw new InvalidOperationException("недостатньо. на складі: " + cu);
            var lf = cu - qt;
            if (lf == 0) it.Remove(cd);
            else it[cd] = lf;
            sv();
        }

        private void ld()
        {
            if (!File.Exists(fp)) return;

            foreach (var ln in File.ReadAllLines(fp))
            {
                if (string.IsNullOrWhiteSpace(ln)) continue;
                var ps = ln.Split('=');
                if (ps.Length != 2) continue;

                int q;
                if (int.TryParse(ps[1], out q))
                {
                    var cd = ps[0].Trim();
                    if (!string.IsNullOrWhiteSpace(cd) && cd.All(char.IsDigit))
                        it[cd] = q;
                }
            }
        }

        private void sv()
        {
            using (var wr = new StreamWriter(fp, false))
                foreach (var x in it)
                    wr.WriteLine(x.Key + "=" + x.Value);
        }

        private string nc(string cd)
        {
            cd = (cd ?? "").Trim();
            if (string.IsNullOrWhiteSpace(cd)) throw new ArgumentException("код порожній");
            if (!cd.All(char.IsDigit)) throw new ArgumentException("код має містити лише цифри");
            return cd;
        }
    }
}
