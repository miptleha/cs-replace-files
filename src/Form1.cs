using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace ReplaceFiles
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTo_Click(object sender, EventArgs e)
        {
            var d = new FolderBrowserDialog();
            if (d.ShowDialog() == DialogResult.OK)
            {
                tbTo.Text = d.SelectedPath;
            }
        }

        private void btnFrom_Click(object sender, EventArgs e)
        {
            var d = new FolderBrowserDialog();
            if (d.ShowDialog() == DialogResult.OK)
            {
                tbFrom.Text = d.SelectedPath;
            }
        }

        private void btnReplace_Click(object sender, EventArgs e)
        {
            try
            {
                var filesTo = Directory.GetFiles(tbTo.Text);
                var notFound = new List<string>();
                foreach (var fTo in filesTo)
                {
                    var fn = Path.GetFileName(fTo);
                    var fFrom = Path.Combine(tbFrom.Text, fn);
                    if (!File.Exists(fFrom))
                    {
                        notFound.Add(fn);
                    }
                    else
                    {
                        File.Copy(fFrom, fTo, true);
                    }
                }

                MessageBox.Show("Список файлов не найденных в папке, из которой брать: " + string.Join(", ", notFound), "Файлы успешно заменены");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка");
            }
        }
    }
}
