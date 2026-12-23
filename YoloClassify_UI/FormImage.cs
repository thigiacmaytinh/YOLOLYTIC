using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGMT;
using TGMTcs;

namespace YoloClassify
{
    public partial class FormImage : Form
    {
        static FormImage m_instance;
        

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public FormImage()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            this.TopLevel = false;
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormImage_Load(object sender, EventArgs e)
        {
            txt_imagePath.Text = TGMTregistry.GetInstance().ReadString("txt_imagePath");

            
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////
        
        public static FormImage GetInstance()
        {
            if (m_instance == null)
                m_instance = new FormImage();
            return m_instance;
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////
        
		public void OnFormSelected(bool selected)
        {
            if (selected)
            {

            }
            else
            {
                
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        void Predict()
        {
            
            if (!File.Exists(txt_imagePath.Text))
                return;

            listView1.Items.Clear();
            circle1.Visible = true;
            workerPredict.RunWorkerAsync();
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_imagePath_TextChanged(object sender, EventArgs e)
        {
            if (!File.Exists(txt_imagePath.Text))
                return;

            pictureBox1.Image = TGMTimage.LoadBitmapWithoutLock(txt_imagePath.Text);
            TGMTregistry.GetInstance().SaveValue("txt_imagePath", txt_imagePath.Text);
            Predict();
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_predict_Click(object sender, EventArgs e)
        {
            Predict();
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerPredict_DoWork(object sender, DoWorkEventArgs e)
        {
            YOLOobject result = EngineMgr.GetInstance().Detect(txt_imagePath.Text);
            e.Result = result;
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerPredict_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {

            YOLOobject result = (YOLOobject)e.Result;

            if (result.classId == -1 && result.error != "")
            {
                if (result.error.Contains("-201"))
                {
                    FormMain.GetInstance().PrintError("Wrong size of model");
                }
                else
                {
                    MessageBox.Show(result.error);
                }
                
                circle1.Visible = false;
                return;
            }

            ListViewItem item = new ListViewItem((1).ToString());
            item.SubItems.Add(result.classId.ToString());
            item.SubItems.Add(result.className);
            item.SubItems.Add(result.confidence.ToString());

            listView1.Items.Add(item);
            

            pictureBox1.Image = TGMTimage.LoadBitmapWithoutLock(txt_imagePath.Text);

            circle1.Visible = false;
        }

        
    }
}
