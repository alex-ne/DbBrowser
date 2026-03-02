using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GeoMap
{
    public partial class FmMain : Form
    {
        DbDataBase _db;
        public FmMain()
        {
            InitializeComponent();
            _db = new DbDataBase("sps");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _db.Name = "kalamkas_sps";
            _db.Connect("postgres", "curr");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DbSchema sh =  _db.SchemaByName("deposit");
            DbTableInfo info = new DbTableInfo(_db);
            //textBox1.Text = info.TableInfoQuery("depositdata", "well");
            List<DbFieldInfo> lst = null;
            info.UpdateFieldsInfo("depositdata", "well", ref lst);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DbRelationsInfo info = new DbRelationsInfo(_db);
            //textBox1.Text = info.TableInfoQuery("depositdata", "well");
            List<DbFieldRelation> lst = null;
            info.UpdateRelationsInfo("depositdata", "well", ref lst);
        }
    }
}
