using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGMT;
using TGMTcs;

namespace YoloClassify
{
    public partial class FormMain : Form
    {
        static FormMain m_instance;
        bool _inited = false;

        public FormMain()
        {
            InitializeComponent();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////
        public static FormMain GetInstance()
        {
            if (m_instance == null)
                m_instance = new FormMain();
            return m_instance;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormMain_Load(object sender, EventArgs e)
        {
            txt_weightPath.Pattern = "ONXX file|*.onnx";
            txt_classesPath.Pattern = "Classes file|*.names";

           

            Program.weightPath = TGMTregistry.GetInstance().ReadString("weightPath");
            txt_weightPath.Text = Program.weightPath;

            Program.classesPath = TGMTregistry.GetInstance().ReadString("classesPath");
            txt_classesPath.Text = Program.classesPath;

            Program.inputWidth = TGMTregistry.GetInstance().ReadInt("inputWidth", Program.inputWidth);
            txt_inputWidth.Text = Program.inputWidth.ToString();

            Program.inputHeight = TGMTregistry.GetInstance().ReadInt("inputHeight", Program.inputHeight);
            txt_inputHeight.Text = Program.inputHeight.ToString();

            AddFormToTab();

            this.Text += " " + TGMTutil.GetVersion();

#if DEBUG
            this.Text += " *";
#endif
            _inited = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            FormImage.GetInstance().Close();
            FormFolder.GetInstance().Close();
            //FormWebcam.GetInstance().Close();
            //FormCamera.GetInstance().Close();
            //FormVideo.GetInstance().Close();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_loadModel_Click(object sender, EventArgs e)
        {
            if(!File.Exists(txt_weightPath.Text))
            {
                PrintError("Weight file does not exist");
                return;
            }

            if (!File.Exists(txt_classesPath.Text))
            {
                PrintError("Classes file does not exist");
                return;
            }

            btn_loadModel.Enabled = false;
            circle1.Visible = true;
            bg_loadModel.RunWorkerAsync();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_weightPath_TextChanged(object sender, EventArgs e)
        {
            if(!_inited)
                return;

            Program.weightPath = txt_weightPath.Text;
            TGMTregistry.GetInstance().SaveValue("weightPath", Program.weightPath);
            PopupRecent.SaveStream(txt_weightPath.Name, txt_weightPath.Text);
            btn_loadModel.Enabled = txt_weightPath.Text != "" && txt_classesPath.Text != "";            
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_classesPath_TextChanged(object sender, EventArgs e)
        {
            if (!_inited)
                return;

            Program.classesPath = txt_classesPath.Text;
            TGMTregistry.GetInstance().SaveValue("classesPath", Program.classesPath);
            PopupRecent.SaveStream(txt_classesPath.Name, txt_classesPath.Text);
            btn_loadModel.Enabled = txt_weightPath.Text != "" && txt_classesPath.Text != "";
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_recentWeight_Click(object sender, EventArgs e)
        {
            PopupRecent popup = new PopupRecent();
            string selected = popup.Choose(txt_weightPath.Name);
            if(selected != "")
            {
                txt_weightPath.Text = selected;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_recentClass_Click(object sender, EventArgs e)
        {
            PopupRecent popup = new PopupRecent();
            string selected = popup.Choose(txt_classesPath.Name);
            if(selected != "")
            {
                txt_classesPath.Text = selected;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void wokerLoadModel_DoWork(object sender, DoWorkEventArgs e)
        {
            EngineMgr.GetInstance().Reset();
            EngineMgr.GetInstance().MaxReader = (int)txt_numEngine.Value;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void bg_loadModel_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            circle1.Visible = false;
            Program.inited = true;
            tabControl1.Enabled = true;
            btn_loadModel.Enabled = true;
            //lbl_cuda.Text = "CUDA: " + (Program.classifier.CudaEnabled ? "YES" : "NO");



            PrintSuccess("Load model success");

            FormImage.GetInstance().Enabled = true;
            FormFolder.GetInstance().Enabled = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_inputWidth_TextChanged(object sender, EventArgs e)
        {
            if(!_inited)
                return;
            Program.inputWidth = int.Parse(txt_inputWidth.Text);
            TGMTregistry.GetInstance().SaveValue("inputWidth", Program.inputWidth);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_inputHeight_TextChanged(object sender, EventArgs e)
        {
            if(!_inited)
                return;
            Program.inputHeight = int.Parse(txt_inputHeight.Text);
            TGMTregistry.GetInstance().SaveValue("inputHeight", Program.inputHeight);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void PrintError(string message)
        {
            lblMessage.ForeColor = Color.Red;
            if (message == "")
                lblMessage.Text = "";
            else
                lblMessage.Text = DateTime.Now.ToString("(hh:mm:ss)") + message;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void PrintSuccess(string message)
        {
            lblMessage.ForeColor = Color.Green;
            if (message == "")
                lblMessage.Text = "";
            else
                lblMessage.Text = DateTime.Now.ToString("(hh:mm:ss)") + message;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void PrintMessage(string message)
        {
            lblMessage.ForeColor = Color.Black;
            if (message == "")
                lblMessage.Text = "";
            else
                lblMessage.Text = DateTime.Now.ToString("(hh:mm:ss)") + message;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        void AddFormToTab()
        {
            tabPage1.Controls.Add(FormImage.GetInstance());
            FormImage.GetInstance().Show();
            FormImage.GetInstance().Enabled = false;


            tabPage2.Controls.Add(FormFolder.GetInstance());
            FormFolder.GetInstance().Show();
            FormFolder.GetInstance().Enabled = false;

            tabControl1.SelectedIndex = TGMTregistry.GetInstance().ReadInt("selected_tab_index", 0);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            TGMTregistry.GetInstance().SaveValue("selected_tab_index", tabControl1.SelectedIndex);

            FormImage.GetInstance().OnFormSelected(tabControl1.SelectedIndex == 0);
            FormFolder.GetInstance().OnFormSelected(tabControl1.SelectedIndex == 1);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_minScore_KeyPress(object sender, KeyPressEventArgs e)
        {
            TGMTform.OnlyInputNumber(sender, e);
        }


    }
}
