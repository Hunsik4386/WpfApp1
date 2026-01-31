using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private readonly Inv inv;
        private readonly Lst lst;

        public MainWindow()
        {
            InitializeComponent();

            var bd = AppDomain.CurrentDomain.BaseDirectory;
            inv = new Inv(System.IO.Path.Combine(bd, "inventory.txt"));
            lst = new Lst(System.IO.Path.Combine(bd, "lists.txt"));

            ph(rc); ph(bc); ph(cc); ph(pb);
        }

        private void sh(int n)
        {
            hm.Visibility = n == 0 ? Visibility.Visible : Visibility.Collapsed;
            p1.Visibility = n == 1 ? Visibility.Visible : Visibility.Collapsed;
            p2.Visibility = n == 2 ? Visibility.Visible : Visibility.Collapsed;
            p3.Visibility = n == 3 ? Visibility.Visible : Visibility.Collapsed;
            p4.Visibility = n == 4 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void bk(object s, RoutedEventArgs e)
        {
            sh(0);
        }

        private void go1(object s, RoutedEventArgs e)
        {
            sh(1);
            rc.Clear(); rq.Text = "1"; r1.Text = "";
            rc.Focus();
        }

        private void go2(object s, RoutedEventArgs e)
        {
            sh(2);
            bc.Clear(); bq.Text = "1"; r2.Text = "";
            bc.Focus();
        }

        private void go3(object s, RoutedEventArgs e)
        {
            sh(3);
            cc.Clear(); r3.Text = "";
            cc.Focus();
        }

        private void go4(object s, RoutedEventArgs e)
        {
            sh(4);
            ln.Clear(); pb.Clear(); r4.Text = "";
            rf();
        }

        private void ad(object s, RoutedEventArgs e)
        {
            try
            {
                var cd = rc.Text;
                var qt = pi(rq.Text);
                inv.ad(cd, qt);
                r1.Text = "готово. залишок: " + inv.gt(cd);
                rc.SelectAll();
                rc.Focus();
            }
            catch (Exception ex)
            {
                r1.Text = "помилка: " + ex.Message;
            }
        }

        private void rm(object s, RoutedEventArgs e)
        {
            try
            {
                var cd = bc.Text;
                var qt = pi(bq.Text);
                inv.rm(cd, qt);
                r2.Text = "готово. залишок: " + inv.gt(cd);
                bc.SelectAll();
                bc.Focus();
            }
            catch (Exception ex)
            {
                r2.Text = "помилка: " + ex.Message;
            }
        }

        private void ck(object s, RoutedEventArgs e)
        {
            try
            {
                var cd = (cc.Text ?? "").Trim();
                if (string.IsNullOrWhiteSpace(cd)) throw new ArgumentException("введи код");
                if (!cd.All(char.IsDigit)) throw new ArgumentException("код має містити лише цифри");
                r3.Text = "код: " + cd + "   залишок: " + inv.gt(cd);
            }
            catch (Exception ex)
            {
                r3.Text = "помилка: " + ex.Message;
            }
        }

        private void nl(object s, RoutedEventArgs e)
        {
            try
            {
                var nm = (ln.Text ?? "").Trim();
                lst.cr(nm);
                ln.Clear();
                rf();
                lb.SelectedItem = nm;
                r4.Text = "створено: " + nm;
            }
            catch (Exception ex)
            {
                r4.Text = "помилка: " + ex.Message;
            }
        }

        private void al(object s, RoutedEventArgs e)
        {
            try
            {
                var nm = lb.SelectedItem as string;
                if (string.IsNullOrWhiteSpace(nm)) throw new ArgumentException("вибери список");
                var cd = (pb.Text ?? "").Trim();
                lst.ad(nm, cd);
                pb.SelectAll();
                pb.Focus();
                shl(nm);
                r4.Text = "додано: " + cd;
            }
            catch (Exception ex)
            {
                r4.Text = "помилка: " + ex.Message;
            }
        }

        private void sl(object s, SelectionChangedEventArgs e)
        {
            var nm = lb.SelectedItem as string;
            if (!string.IsNullOrWhiteSpace(nm)) shl(nm);
        }

        private void rf()
        {
            lb.ItemsSource = lst.ls().OrderBy(x => x).ToArray();
            il.ItemsSource = null;
        }

        private void shl(string nm)
        {
            il.ItemsSource = lst.gt(nm).OrderBy(x => x).ToArray();
        }

        private int pi(string t)
        {
            int q;
            if (!int.TryParse((t ?? "").Trim(), out q)) throw new ArgumentException("кількість має бути числом");
            if (q <= 0) throw new ArgumentException("кількість має бути > 0");
            return q;
        }

        private void di(object s, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void ph(TextBox tb)
        {
            DataObject.AddPastingHandler(tb, dp);
        }

        private void dp(object s, DataObjectPastingEventArgs e)
        {
            var tb = s as TextBox;
            if (tb == null) { e.CancelCommand(); return; }
            if (!e.DataObject.GetDataPresent(DataFormats.Text)) { e.CancelCommand(); return; }

            var t = (e.DataObject.GetData(DataFormats.Text) as string) ?? "";
            if (!t.All(char.IsDigit)) { e.CancelCommand(); return; }

            var nt = tb.Text.Remove(tb.SelectionStart, tb.SelectionLength).Insert(tb.SelectionStart, t);
            if (!nt.All(char.IsDigit)) e.CancelCommand();
        }

        private void e1(object s, KeyEventArgs e) { if (e.Key == Key.Enter) ad(s, new RoutedEventArgs()); }
        private void e2(object s, KeyEventArgs e) { if (e.Key == Key.Enter) rm(s, new RoutedEventArgs()); }
        private void e3(object s, KeyEventArgs e) { if (e.Key == Key.Enter) ck(s, new RoutedEventArgs()); }
        private void e4(object s, KeyEventArgs e) { if (e.Key == Key.Enter) al(s, new RoutedEventArgs()); }
    }
}
