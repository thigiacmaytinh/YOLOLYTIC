using NAudio;
using NAudio.Utils;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGMT;
using TGMTcs;


namespace YoloClassify
{
    public partial class FormFolder : Form
    {

        static FormFolder m_instance;

        List<string> _filePaths = new List<string>();
        List<YOLOobject> _results = new List<YOLOobject>();

        Stopwatch m_watch = new Stopwatch();

        int _imageIdx = -1;
        string _imagePath = "";
        string _inputDir = "";
        string m_outputDir = "";
        bool m_enableOutput = false;

        Bitmap m_bmp;
        double m_scaleX = 0;
        double m_scaleY = 0;
        double m_aspect = 0;

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public FormFolder()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            this.TopLevel = false;
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////
        
        public static FormFolder GetInstance()
        {
            if (m_instance == null)
                m_instance = new FormFolder();
            return m_instance;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormFolder_Load(object sender, EventArgs e)
        {
            txt_inputFolder.Text = TGMTregistry.GetInstance().ReadString("inputFolder");
            txt_outputFolder.Text = TGMTregistry.GetInstance().ReadString("outputFolder");
            chk_outputFolder.Checked = TGMTregistry.GetInstance().ReadBool("enableOutput");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////
        
		public void OnFormSelected(bool selected)
        {
            if (selected)
            {

            }
            else
            {

            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormFolder_SizeChanged(object sender, EventArgs e)
        {
            AdjustSize();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_inputFolder_TextChanged(object sender, EventArgs e)
        {
            _inputDir = TGMTutil.CorrectPath(txt_inputFolder.Text);
            listView1.Items.Clear();
            workerLoadFile.RunWorkerAsync();

            TGMTregistry.GetInstance().SaveValue("inputFolder", txt_inputFolder.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_outputFolder_TextChanged(object sender, EventArgs e)
        {

            m_outputDir = TGMTutil.CorrectPath(txt_outputFolder.Text);

            if (!Directory.Exists(m_outputDir))
            {
                Directory.CreateDirectory(m_outputDir);
            }

            //for (int i = 0; i < Program.classes.Count; i++)
            //{
            //    string classFolder = Path.Combine(m_outputDir, Program.classes[i]);
            //    if (!Directory.Exists(classFolder))
            //    {
            //        Directory.CreateDirectory(classFolder);
            //    }
            //}

            TGMTregistry.GetInstance().SaveValue("outputFolder", txt_outputFolder.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void chk_outputFolder_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_outputFolder.Checked)
            {
                txt_outputFolder.Enabled = true;
                m_enableOutput = true;
            }
            else
            {
                txt_outputFolder.Enabled = false;
                m_enableOutput = false;
            }

            TGMTregistry.GetInstance().SaveValue("enableOutput", chk_outputFolder.Checked);
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listView1.SelectedIndices.Count == 0)
                return;


            _imageIdx = listView1.SelectedIndices[0];
            _imagePath = _inputDir + _filePaths[_imageIdx];


            m_bmp = TGMTimage.LoadBitmapWithoutLock(_imagePath);
            AdjustSize();
            pictureBox1.Image = m_bmp;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Delete)
            {
                DeleteImage();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerLoadFile_DoWork(object sender, DoWorkEventArgs e)
        {
            if(!Directory.Exists(txt_inputFolder.Text))
                return;

            List<string> files = new List<string>();
            listView1.Items.Clear();

            string[] fileList = Directory.GetFiles(txt_inputFolder.Text, "*.jpg");
            foreach (string filePath in fileList)
            {
                files.Add(Path.GetFileName(filePath));
            }

            fileList = Directory.GetFiles(txt_inputFolder.Text, "*.png");
            foreach (string filePath in fileList)
            {
                files.Add(Path.GetFileName(filePath));
            }

            fileList = Directory.GetFiles(txt_inputFolder.Text, "*.bmp");
            foreach (string filePath in fileList)
            {
                files.Add(Path.GetFileName(filePath));
            }

            e.Result = files;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerLoadFile_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if(e.Result == null)
                return;
            _filePaths = (List<string>)e.Result;


            List<ListViewItem> items = new List<ListViewItem>();

            for(int i = 0; i < _filePaths.Count; i++)
            {
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(_filePaths[i]);
                item.SubItems.Add("");
                item.SubItems.Add("");
                item.SubItems.Add("");
                items.Add(item);
            }

            listView1.Items.AddRange(items.ToArray());

            FormMain.GetInstance().PrintMessage("Loaded " + _filePaths.Count + " images");

            btn_detect.Enabled = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_copyImage_Click(object sender, EventArgs e)
        {
            if(_imagePath == "")
                return;

            StringCollection paths = new StringCollection();
            paths.Add(_imagePath);

            Clipboard.SetFileDropList(paths);
            FormMain.GetInstance().PrintSuccess("Copied! Now open any folder and press Ctrl+V to paste.");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_openFolder_Click(object sender, EventArgs e)
        {
            if(_imagePath == "")
                return;

            System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + _imagePath + "\"");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_copyImgPath_Click(object sender, EventArgs e)
        {
            if(_imagePath != "")
            {
                Clipboard.SetText(_imagePath);
                FormMain.GetInstance().PrintSuccess("Image path copied to clipboard");
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_delete_Click(object sender, EventArgs e)
        {
            DeleteImage();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_detect_Click(object sender, EventArgs e)
        {
            if(btn_detect.Text == "Start")
            {
                btn_detect.Text = "Stop";

                m_watch.Start();
                _results.Clear();



                if (chk_outputFolder.Checked && txt_outputFolder.Text != "")
                {
                    Directory.CreateDirectory(txt_outputFolder.Text);
                }

                workerDetect.RunWorkerAsync();
                circle1.Visible = true;
                listView1.Enabled = false;
            }
            else
            {
                workerDetect.CancelAsync();
                btn_detect.Text = "Start";
                circle1.Visible = false;
                listView1.Enabled = true;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerDetect_DoWork(object sender, DoWorkEventArgs e)
        {
            for (int i = 0; i < _filePaths.Count; i++)
            {
                if(workerDetect.CancellationPending)
                {
                    e.Cancel = true;
                    break;
                }

                string inputPathAbs = _inputDir + _filePaths[i];

                YOLOobject result = EngineMgr.GetInstance().Detect(inputPathAbs);
                _results.Add(result);
                if (m_enableOutput)
                {
                    Bitmap bmp = new Bitmap(inputPathAbs);

                    string classFolder = Path.Combine(m_outputDir, result.className);

                    if (!Directory.Exists(classFolder))
                    {
                        Directory.CreateDirectory(classFolder);
                    }

                    string outputPathAbs = Path.Combine(classFolder, _filePaths[i]);
                    bmp.Save(outputPathAbs, ImageFormat.Jpeg);
                }

                this.Invoke(new Action(() =>
                {
                    listView1.Items[i].SubItems[2].Text = result.classId.ToString();
                    listView1.Items[i].SubItems[3].Text = result.className;
                    listView1.Items[i].SubItems[4].Text = result.confidence.ToString("N2");

                    // Check if SubItems[1] starts with any class name and SubItems[3] is not equal to it
                    //foreach (string className in Program.classes)
                    //{
                    //    if (listView1.Items[i].SubItems[1].Text.StartsWith(className) &&
                    //        listView1.Items[i].SubItems[3].Text != className)
                    //    {
                    //        listView1.Items[i].ForeColor = Color.Red;
                    //        break;
                    //    }
                    //}

                    listView1.EnsureVisible(i);
                }));                
            }            
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerDetect_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            circle1.Visible = false;
            listView1.Enabled = true;
            btn_detect.Text = "Start";

            m_watch.Stop();
            FormMain.GetInstance().PrintSuccess($"Elapsed: {m_watch.ElapsedMilliseconds} ms");
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////

        void AdjustSize()
        {
            if(m_bmp == null)
                return;

            m_aspect = (double)m_bmp.Width / (double)m_bmp.Height;
            double panelAspect = (double)panelPicture.Width / (double)panelPicture.Height;
            if(m_aspect > panelAspect)
            {
                pictureBox1.Width = panelPicture.Width;
                pictureBox1.Height = (int)(pictureBox1.Width / m_aspect);
            }
            else if(m_aspect < panelAspect)
            {
                pictureBox1.Height = panelPicture.Height;
                pictureBox1.Width = (int)(pictureBox1.Height * m_aspect);
            }
            m_scaleX = (double)m_bmp.Width / pictureBox1.Width;
            m_scaleY = (double)m_bmp.Height / pictureBox1.Height;
        }



        ////////////////////////////////////////////////////////////////////////////////////////////////////

        void DeleteImage()
        {
            if(_imagePath == "" || _imageIdx == -1)
                return;

            try
            {
                File.Delete(_imagePath);


                _filePaths.RemoveAt(_imageIdx);
                _results.RemoveAt(_imageIdx);
                listView1.Items.RemoveAt(_imageIdx);
                FormMain.GetInstance().PrintSuccess("Deleted: " + _imagePath);
            }
            catch(Exception ex)
            {
                FormMain.GetInstance().PrintError("Failed to delete: " + _imagePath + "\n" + ex.Message);
            }
        }


    }
}
