using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Device_Config_Tool
{
    public partial class WaitForm : Form
    {
        public WaitForm()
        {
            InitializeComponent();
            Service.UiScaler.Apply(this);
            this.StartPosition = FormStartPosition.CenterParent;
        }
        public WaitForm(Form parent)
        {
            InitializeComponent();
            Service.UiScaler.Apply(this);
            if(parent != null)
            {
                this.StartPosition = FormStartPosition.Manual;
                this.Location= new Point(parent.Location.X+parent.Width/2-this.Width/2,parent.Location.Y+parent.Height/2-this.Height/2);
                   
            }
            else 
            {
                this.StartPosition = FormStartPosition.CenterParent;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
