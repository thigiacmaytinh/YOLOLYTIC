using NAudio;
using NAudio.Utils;
using OpenCV;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Collections.Concurrent;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGMT;
using TGMTcs;
using static Yololytic.Const;



namespace Yololytic
{
    public partial class FormExtractVideo : Form
    {
        static FormExtractVideo m_instance;

        bool m_formClosed = false;
        public bool m_isBusy = false;

        string m_outputDir = "";
        int m_totalFrame = 0;
        string m_fileName = "";

        Dictionary<int, Color> m_colors = new Dictionary<int, Color>();

        int _minImageWidth = 0;
        int _resizeImageWidth = 0;

        long _frameIndex = 0;

        int frameSkip = 0;
        
        bool m_overwrite = false;
        bool _inited = false;

        int _frameStep = 1;
        string _extractMode = ExtractModes.FrameAndLabel;
        DateTime _lastUpdate = DateTime.Now;

        readonly ConcurrentQueue<ListViewItem> _pendingListItems = new ConcurrentQueue<ListViewItem>();
        readonly System.Windows.Forms.Timer _timerFlush = new System.Windows.Forms.Timer();
        const int _maxListFlushPerTick = 200;

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public FormExtractVideo()
        {
            InitializeComponent();

            this.AutoScaleMode = AutoScaleMode.None;
            this.TopLevel = false;
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;

            TGMTform.SetDoubleBuffer(listView1);

            _timerFlush.Interval = 150;
            _timerFlush.Tick += TimerFlush_Tick;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static FormExtractVideo GetInstance()
        {
            if (m_instance == null)
                m_instance = new FormExtractVideo();
            return m_instance;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormExtract_Load(object sender, EventArgs e)
        {
            txt_inputVideo.Text = TGMTregistry.GetInstance().ReadString(this.Name + "txt_inputVideo");
            m_outputDir = TGMTutil.CorrectPath(TGMTregistry.GetInstance().ReadString("outputDir"));
            txt_output.Text = m_outputDir;

            _minImageWidth = TGMTregistry.GetInstance().ReadInt("minArea", _minImageWidth);
            txt_resizeImageWidth.Text = _minImageWidth.ToString();

            m_overwrite = chk_overWrite.Checked = TGMTregistry.GetInstance().ReadBool("chk_overWrite", m_overwrite);
            _frameIndex = TGMTregistry.GetInstance().ReadInt(this.Name +  "frameIndex", 0);
            txt_frameIndex.Text = _frameIndex.ToString();

            _frameStep = TGMTregistry.GetInstance().ReadInt(this.Name + "frameStep", _frameStep);
            txt_skipFrame.Text = _frameStep.ToString();

            _extractMode = TGMTregistry.GetInstance().ReadString(this.Name + "extractMode", _extractMode);
            if(_extractMode == ExtractModes.FrameOnly)
            {
                rd_extractOnly.Checked = true;
            }
            else
            {
                rd_frameAndLabel.Checked = true;
            }
            

            _inited = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormExtract_SizeChanged(object sender, EventArgs e)
        {
            pictureBox1.Width = pnCamera1.Width;
            pictureBox1.Height = pnCamera1.Height;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void OnFormSelected(bool selected)
        {
            if (selected)
            {
                FFMPEG.OnVideoFrame += OnVideoFrame;
            }
            else
            {
                FFMPEG.OnVideoFrame -= OnVideoFrame;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_start_Click(object sender, EventArgs e)
        {
            if(btn_start.Text == "Start")
            {
                if(txt_output.Text == "")
                {
                    MessageBox.Show("Output folder is empty");
                    return;
                }

                string outputDir = TGMTutil.CorrectPath(txt_output.Text) + Path.GetFileNameWithoutExtension(txt_inputVideo.Text);
                Directory.CreateDirectory(outputDir);

                listView1.Items.Clear();
                while(_pendingListItems.TryDequeue(out _)) { }

                _frameIndex = long.Parse(txt_frameIndex.Text);
                FFMPEG.PlayVideoAsync(txt_inputVideo.Text, _frameIndex, _frameStep);

                _timerFlush.Start();
                m_formClosed = false;
                btn_start.Text = "Stop";
            }
            else
            {
                FFMPEG.StopVideo();
                _timerFlush.Stop();
                FlushPendingListItems();
                btn_start.Text = "Start";
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_inputVideo_TextChanged(object sender, EventArgs e)
        {
            _frameIndex = 0;
            txt_frameIndex.Text = "0";
            txt_inputVideo.Text = txt_inputVideo.Text.Replace("\"", "");
            TGMTregistry.GetInstance().SaveValue(this.Name + "txt_inputVideo", txt_inputVideo.Text);

            if (!File.Exists(txt_inputVideo.Text))
                return;

            m_totalFrame = FFMPEG.CountTotalFrame(txt_inputVideo.Text);

            lbl_count.Text = "Total frame: " + m_totalFrame;

            m_fileName = Path.GetFileName(txt_inputVideo.Text);
            pictureBox1.Image = FFMPEG.ReadFrame(txt_inputVideo.Text, 0);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void chk_overWrite_CheckedChanged(object sender, EventArgs e)
        {
            m_overwrite = chk_overWrite.Checked;
            TGMTregistry.GetInstance().SaveValue("chk_overWrite", chk_overWrite.Checked);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_frameIndex_TextChanged(object sender, EventArgs e)
        {
            if(!_inited)
                return;

            _frameIndex = long.Parse(txt_frameIndex.Text);
            TGMTregistry.GetInstance().SaveValue(this.Name + "frameIndex", _frameIndex);

            pictureBox1.Image = FFMPEG.ReadFrame(txt_inputVideo.Text, _frameIndex);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_output_TextChanged(object sender, EventArgs e)
        {
            if(!_inited) return;

            txt_output.Text = txt_output.Text.Replace("\"", "");
            m_outputDir = TGMTutil.CorrectPath(txt_output.Text);

            TGMTregistry.GetInstance().SaveValue("outputDir", txt_output.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_frameStep_TextChanged(object sender, EventArgs e)
        {
            if(!_inited) return;

            _frameStep = int.Parse(txt_skipFrame.Text);
            TGMTregistry.GetInstance().SaveValue(this.Name + "frameStep", _frameStep);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_maxImageWidth_TextChanged(object sender, EventArgs e)
        {
            if(!_inited) return;

            _minImageWidth = int.Parse(txt_resizeImageWidth.Text);
            TGMTregistry.GetInstance().SaveValue("maxImageWidth", _minImageWidth);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void rd_extractOnly_CheckedChanged(object sender, EventArgs e)
        {
            if(rd_extractOnly.Checked)
            {
                _extractMode = ExtractModes.FrameOnly;
            }
            else
            {
                _extractMode = ExtractModes.FrameAndLabel;
            }

            TGMTregistry.GetInstance().SaveValue(this.Name + "extractMode", _extractMode);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void OnVideoFrame(Bitmap frame, bool isEndFrame, long frameIndex)
        {
            if(frame == null)
            {
                if(isEndFrame)
                {
                    MessageBox.Show("Đã đọc hoàn tất", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.BeginInvoke(new Action(() =>
                    {
                        _timerFlush.Stop();
                        FlushPendingListItems(true);
                        btn_start.Text = "Start";
                    }));

                    TGMTregistry.GetInstance().SaveValue(this.Name + "frameIndex", _frameIndex);
                }
                return;
            }

            _frameIndex = frameIndex;
            Bitmap bmp = TGMTimage.FastClone(frame);

            var elapsedMs = (DateTime.Now - _lastUpdate).TotalMilliseconds;
            bool shouldUpdate = elapsedMs > 500;

            if(shouldUpdate)
            {
                Bitmap bmpDisplay = TGMTimage.FastClone(frame);
                this.BeginInvoke(new Action(() =>
                {
                    _lastUpdate = DateTime.Now;
                    bmpDisplay = TGMTimage.ResizeBitmapByWidth(bmpDisplay, pictureBox1.Width);
                    pictureBox1.Image = bmpDisplay;
                    pictureBox1.Invalidate();
                    txt_frameIndex.Text = frameIndex.ToString();
                }));
            }

            string outFilePath = GenFilePath(m_outputDir);

            int numObject = 0;
            List<Box> boxes = null;

            if(_extractMode == ExtractModes.FrameAndLabel)
            {
                Predicted predicted = EngineMgr.GetInstance().Detect(bmp);
                boxes = predicted.boxes;
                numObject = boxes.Count;
            }

            Task.Run(() =>
            {
                try
                {
                    Save(bmp, outFilePath, boxes);
                }
                finally
                {
                    bmp.Dispose();
                }
            });

            var item = new ListViewItem(frameIndex.ToString());
            item.SubItems.Add(outFilePath);
            item.SubItems.Add(numObject.ToString());
            _pendingListItems.Enqueue(item);

            Thread.Sleep(5);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        void Save(Bitmap bmp, string outImagePath, List<Box> boxes)
        {
            int numObject = 0;
            
            if(boxes != null)
                numObject = boxes.Count;
                

            List<string> content = new List<string>();
            for(int i = 0; i < numObject; i++)
            {
                Box box = boxes[i];
                if(Program.enableFilterClass && !Program.classSelecteds.Contains(box.classID))
                    continue;

                if(_minImageWidth > 0)
                {
                    int area = box.rect.Width * box.rect.Height;
                    if(area < _minImageWidth)
                        continue;
                }
                content.Add(GenRow(bmp.Width, bmp.Height, box));
            }



            bool isLabelFileExist = false;
            string ext = Path.GetExtension(outImagePath);
            string outTextPath = outImagePath.Replace(ext, ".txt");
            if(File.Exists(outTextPath))
            {
                isLabelFileExist = true;
                if(m_overwrite)
                {
                    File.Delete(outTextPath);
                    isLabelFileExist = false;
                }
            }
            if(!isLabelFileExist)
                File.WriteAllLines(outTextPath, content.ToArray());




            bool isImageFileExist = false;
            if(File.Exists(outImagePath))
            {
                isImageFileExist = true;
                if(m_overwrite)
                {
                    File.Delete(outImagePath);
                    isImageFileExist = false;
                }
            }

            if(!isImageFileExist)
            {
                if(_resizeImageWidth > 0)
                {
                    if(bmp.Width > _resizeImageWidth)
                    {
                        bmp = TGMTimage.ResizeBitmapByWidth(bmp, _resizeImageWidth);
                    }
                }
                bmp.Save(outImagePath, ImageFormat.Jpeg);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormExtract_FormClosing(object sender, FormClosingEventArgs e)
        {
            FFMPEG.StopVideo();
            m_formClosed = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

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

        public string GenFilePath(string saveDir)
        {
            string dirName = Path.GetFileNameWithoutExtension(m_fileName);
            string filePath = saveDir + dirName + "\\" + m_fileName + "_";
            filePath += String.Format("{0:00000}", _frameIndex)  + ".jpg";
            return filePath;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void TimerFlush_Tick(object sender, EventArgs e)
        {
            FlushPendingListItems(false);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FlushPendingListItems(bool flushAll = false)
        {
            if(listView1.IsDisposed || !listView1.IsHandleCreated)
                return;

            if(!flushAll && _pendingListItems.IsEmpty)
                return;

            listView1.BeginUpdate();

            int added = 0;
            int maxToAdd = flushAll ? int.MaxValue : _maxListFlushPerTick;

            while(added < maxToAdd && _pendingListItems.TryDequeue(out ListViewItem item))
            {
                listView1.Items.Add(item);
                added++;
            }

            if(listView1.Items.Count > 0)
                listView1.EnsureVisible(listView1.Items.Count - 1);

            listView1.EndUpdate();
        }
    }
}
