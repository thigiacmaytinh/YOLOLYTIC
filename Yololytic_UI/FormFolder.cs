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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGMT;
using TGMTcs;
using static Yololytic.Const;


namespace Yololytic
{
    public partial class FormFolder : Form
    {
        static FormFolder _instance;
        bool _inited = false;

        List<string> _filePaths = new List<string>();
        List<Predicted> _results = new List<Predicted>();

        Stopwatch _watch = new Stopwatch();

        int _imageIdx = -1;
        string _inputDir = "";
        string _outputDir = "";
        bool _enableOutput = false;
        string _imagePath = "";

        Bitmap m_bmp;
        double m_scaleX = 0;
        double m_scaleY = 0;
        double m_aspect = 0;

        string _outputMode = OutputModes.ExtractLabel;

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
            if (_instance == null)
                _instance = new FormFolder();
            return _instance;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormFolder_Load(object sender, EventArgs e)
        {
            txt_inputFolder.Text = TGMTregistry.GetInstance().ReadString("inputFolder");
            txt_outputFolder.Text = TGMTregistry.GetInstance().ReadString("outputFolder");
            _enableOutput = TGMTregistry.GetInstance().ReadBool("enableOutput");
            chk_outputFolder.Checked = _enableOutput;


            _outputMode = TGMTregistry.GetInstance().ReadString("folder_mode", OutputModes.ExtractLabel);
            if (_outputMode == OutputModes.Draw)
                rd_draw.Checked = true;
            else if (_outputMode == OutputModes.ExtractLabel)
                rd_extract.Checked = true;
            else
                rd_crop.Checked = true;



            int splitterDistance1 = TGMTregistry.GetInstance().ReadInt("splitContainer1", -1);
            if (splitterDistance1 != -1)
                splitContainer1.SplitterDistance = splitterDistance1;

            _inited = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormFolder_SizeChanged(object sender, EventArgs e)
        {
            AdjustSize();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormFolder_EnabledChanged(object sender, EventArgs e)
        {
            OnFormSelected(this.Enabled);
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

            _outputDir = TGMTutil.CorrectPath(txt_outputFolder.Text);

            TGMTregistry.GetInstance().SaveValue("outputFolder", txt_outputFolder.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void chk_outputFolder_CheckedChanged(object sender, EventArgs e)
        {
            txt_outputFolder.Enabled =
            rd_crop.Enabled =
            rd_draw.Enabled =
            rd_extract.Enabled =
            _enableOutput = chk_outputFolder.Checked;            

            TGMTregistry.GetInstance().SaveValue("enableOutput", chk_outputFolder.Checked);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void rd_draw_CheckedChanged(object sender, EventArgs e)
        {
            if(!_inited)
                return;
            OnOutputModeChanged();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void rd_extract_CheckedChanged(object sender, EventArgs e)
        {
            if(!_inited)
                return;
            OnOutputModeChanged();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void rd_crop_CheckedChanged(object sender, EventArgs e)
        {
            if(!_inited)
                return;
            OnOutputModeChanged();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerLoadFile_DoWork(object sender, DoWorkEventArgs e)
        {
            List<string> files = new List<string>();
            listView1.Items.Clear();

            if (!Directory.Exists(txt_inputFolder.Text))
                return;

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
            {
                FormMain.GetInstance().PrintError("Input folder not found");
                return;
            }
            _filePaths = (List<string>)e.Result;

            
            List<ListViewItem> items = new List<ListViewItem>();

            for (int i = 0; i < _filePaths.Count; i++)
            {
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(_filePaths[i]);
                item.SubItems.Add("");
                item.SubItems.Add("");
                items.Add(item);
            }

            listView1.Items.AddRange(items.ToArray());

            FormMain.GetInstance().PrintMessage("Loaded " + _filePaths.Count + " images");

            btn_detect.Enabled = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_detect_Click(object sender, EventArgs e)
        {
            if(btn_detect.Text == "Start")
            {
                btn_detect.Text = "Stop";

                _watch.Start();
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
            //bool draw = rd_draw.Checked;
            int imageCount = _filePaths.Count;

            Predicted[] orderedResults = new Predicted[imageCount];
            int[] totalByIndex = new int[imageCount];
            long[] elapsedByIndex = new long[imageCount];
            bool[] completed = new bool[imageCount];

            int nextDisplayIndex = 0;
            int canceled = 0;
            int nextWorkIndex = -1;

            object displayLock = new object();

            int workerCount = Math.Max(1, EngineMgr.GetInstance().MaxReader);
            Task[] workers = new Task[workerCount];

            for(int w = 0; w < workerCount; w++)
            {
                workers[w] = Task.Run(() =>
                {
                    while(true)
                    {
                        if(workerDetect.CancellationPending)
                        {
                            Interlocked.Exchange(ref canceled, 1);
                            return;
                        }

                        int i = Interlocked.Increment(ref nextWorkIndex);
                        if(i >= imageCount)
                            return;

                        string inputPathAbs = Path.Combine(_inputDir, _filePaths[i]);
                        string outputPathAbs = Path.Combine(_outputDir, Path.GetFileNameWithoutExtension(_filePaths[i]) + ".jpg");

                        Predicted result = EngineMgr.GetInstance().Detect(inputPathAbs);
                        if(result == null)
                            result = new Predicted();

                        Predicted filteredResult = new Predicted();
                        filteredResult.elapsedMilisecond = result.elapsedMilisecond;
                        filteredResult.bitmap = result.bitmap;

                        if(result.boxes != null)
                        {
                            for(int j = 0; j < result.boxes.Count; j++)
                            {
                                Box box = result.boxes[j];
                                if(Program.minScoreEnabled && box.score < Program.minScore)
                                    continue;
                                if(Program.enableFilterClass && !Program.classSelecteds.Contains(box.classID))
                                    continue;

                                filteredResult.boxes.Add(box);
                            }
                        }

                        orderedResults[i] = filteredResult;

                        if(_enableOutput)
                        {
                            if(_outputMode == OutputModes.Draw)
                            {
                                if(filteredResult.bitmap != null)
                                    filteredResult.bitmap.Save(outputPathAbs, ImageFormat.Jpeg);
                            }
                            else if(_outputMode == OutputModes.Crop)
                            {
                                using(Bitmap bmp = new Bitmap(inputPathAbs))
                                {
                                    for(int j = 0; j < filteredResult.boxes.Count; j++)
                                    {
                                        Box box = filteredResult.boxes[j];
                                        Rectangle rect = box.rect;
                                        rect.Intersect(new Rectangle(0, 0, bmp.Width, bmp.Height));
                                        if(rect.Width <= 0 || rect.Height <= 0)
                                            continue;
                                        using(Bitmap croppedBmp = bmp.Clone(rect, bmp.PixelFormat))
                                        {
                                            string fileName = Path.GetFileNameWithoutExtension(_filePaths[i]) + "_" + (j + 1) + ".jpg";
                                            string croppedPath = Path.Combine(_outputDir, fileName);
                                            croppedBmp.Save(croppedPath, ImageFormat.Jpeg);
                                        }
                                    }
                                }
                            }
                            else if(_outputMode == OutputModes.ExtractLabel)
                            {
                                using(Bitmap bmp = new Bitmap(inputPathAbs))
                                {
                                    List<string> content = new List<string>();
                                    for(int j = 0; j < filteredResult.boxes.Count; j++)
                                    {
                                        content.Add(GenRow(bmp.Width, bmp.Height, filteredResult.boxes[j]));
                                    }
                                    if(!File.Exists(outputPathAbs))
                                    {
                                        bmp.Save(outputPathAbs, ImageFormat.Jpeg);
                                    }

                                    string labelPath = Path.Combine(_outputDir, Path.GetFileNameWithoutExtension(_filePaths[i]) + ".txt");
                                    File.WriteAllLines(labelPath, content.ToArray());
                                }
                            }
                        }

                        totalByIndex[i] = (filteredResult.boxes == null) ? 0 : filteredResult.boxes.Count;
                        elapsedByIndex[i] = filteredResult.elapsedMilisecond;

                        List<int> readyToDisplay = null;

                        lock(displayLock)
                        {
                            completed[i] = true;

                            if(i == nextDisplayIndex)
                            {
                                readyToDisplay = new List<int>();
                                while(nextDisplayIndex < imageCount && completed[nextDisplayIndex])
                                {
                                    readyToDisplay.Add(nextDisplayIndex);
                                    nextDisplayIndex++;
                                }
                            }
                        }

                        if(readyToDisplay != null && readyToDisplay.Count > 0)
                        {
                            BeginInvoke(new Action(() =>
                            {
                                for(int k = 0; k < readyToDisplay.Count; k++)
                                {
                                    int index = readyToDisplay[k];
                                    listView1.Items[index].SubItems[2].Text = totalByIndex[index].ToString();
                                    listView1.Items[index].SubItems[3].Text = elapsedByIndex[index].ToString();
                                    listView1.EnsureVisible(index);
                                }
                            }));
                        }
                    }
                });
            }

            Task.WaitAll(workers);

            _results = orderedResults.ToList();

            if(canceled == 1)
                e.Cancel = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerDetect_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            circle1.Visible = false;
            listView1.Enabled = true;
            btn_detect.Text = "Start";

            _watch.Stop();
            FormMain.GetInstance().PrintSuccess(string.Format( "Elapsed: {0} ms", _watch.ElapsedMilliseconds));
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {
            if (!_inited)
                return;
            int distance = splitContainer1.SplitterDistance;
            TGMTregistry.GetInstance().SaveValue("splitContainer1", distance);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            _imageIdx = -1;
            if (listView1.SelectedIndices.Count == 0)
            {
                listView2.Items.Clear();
                return;
            }

            listView2.Items.Clear();

            _imageIdx = listView1.SelectedIndices[0];

            _imagePath = _inputDir + _filePaths[_imageIdx];

            m_bmp = TGMTimage.LoadBitmapWithoutLock(_imagePath);
            AdjustSize();

            if (_results.Count <= _imageIdx)
            {
                pictureBox1.Image = m_bmp;
                return;
            }

            
            Predicted predicted = _results[_imageIdx];
            Util.DrawObject(m_bmp, predicted.boxes, Program.drawRect, Program.drawText, _imageIdx);
            pictureBox1.Image = m_bmp;
            

            List <ListViewItem> items = new List<ListViewItem>();

            for (int i = 0; i < predicted.boxes.Count; i++)
            {
                Box box = predicted.boxes[i];
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(box.classID.ToString());
                item.SubItems.Add(box.className);
                item.SubItems.Add(box.score.ToString());
                items.Add(item);
            }
            this.Invoke(new Action(() =>
            {
                listView2.Items.AddRange(items.ToArray());
            }));
            
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////

        private void listView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listView1.SelectedIndices.Count == 0)
                return;

            int selectedIndex = listView1.SelectedIndices[0];
            _imagePath = _inputDir + _filePaths[selectedIndex];
            Process.Start(_imagePath);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////

        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Delete)
            {
                DeleteImage();
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////

        private void listView2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView2.SelectedIndices.Count == 0)
                return;

            int selectedIndex = listView2.SelectedIndices[0];

            if (listView1.SelectedIndices.Count == 0)
                return;

            int imageIndex = listView1.SelectedIndices[0];

            if (_results.Count <= imageIndex)
                return;

            Predicted predicted = _results[imageIndex];
            Box box = predicted.boxes[selectedIndex];
            string inputPathAbs = _inputDir + _filePaths[imageIndex];
            Bitmap bmp = TGMTimage.LoadBitmapWithoutLock(inputPathAbs);
            Util.DrawObject(bmp, predicted.boxes, Program.drawRect, Program.drawText, selectedIndex);
            pictureBox1.Image = bmp;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////

        string GenRow(double width, double height, Box box)
        {
            double x = box.rect.X / width;
            double y = box.rect.Y / height;
            double w = box.rect.Width / width;
            double h = box.rect.Height / height;
            double cx = x + w / 2;
            double cy = y + h / 2;

            return box.classID + " " + cx + " " + cy + " " + w + " " + h;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_openFolder_Click(object sender, EventArgs e)
        {
            if(_imagePath == "")
                return;

            System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + _imagePath + "\"");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_copyImage_Click(object sender, EventArgs e)
        {
            if (_imagePath == "")
                return;

            StringCollection paths = new StringCollection();
            paths.Add(_imagePath);

            Clipboard.SetFileDropList(paths);
            FormMain.GetInstance().PrintSuccess("Copied! Now open any folder and press Ctrl+V to paste.");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_copyImgPath_Click(object sender, EventArgs e)
        {
            if (_imagePath != "")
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

        void DeleteImage()
        {
            if(_imagePath == "" || _imageIdx == -1)
                return;

            try
            {
                string ext = Path.GetExtension(_imagePath).ToLower();
                string labelPath = _imagePath.Replace(ext, ".txt");

                int lastIdx = _imageIdx;
                File.Delete(_imagePath);      
                
                if(File.Exists(labelPath))
                {
                    File.Delete(labelPath);
                }


                _filePaths.RemoveAt(_imageIdx);
                _results.RemoveAt(_imageIdx);
                listView1.Items.RemoveAt(_imageIdx);
                FormMain.GetInstance().PrintSuccess("Deleted: " + _imagePath);

                if(lastIdx < listView1.Items.Count)
                {
                    listView1.Items[lastIdx].Selected = true;
                }
                else if(listView1.Items.Count > 0)
                {
                    listView1.Items[listView1.Items.Count - 1].Selected = true;
                }
            }
            catch(Exception ex)
            {
                FormMain.GetInstance().PrintError("Failed to delete: " + _imagePath + "\n" + ex.Message);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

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

        ////////////////////////////////////////////////////////////////////////////////////////////////////////

        void OnOutputModeChanged()
        {
            if(rd_draw.Checked)
            {
                _outputMode = OutputModes.Draw;
            }
            else if(rd_extract.Checked)
            {
                _outputMode = OutputModes.ExtractLabel;
            }
            else
            {
                _outputMode = OutputModes.Crop;
            }

            TGMTregistry.GetInstance().SaveValue("folder_mode", _outputMode);
        }
    }
}
