using System;
using System.Drawing;
using System.Windows.Forms;
using System.Speech.Recognition;

namespace SimpleSpeechToText
{
    public class SimpleForm : Form
    {
        private Button startBtn, stopBtn;
        private TextBox textBox;

        public SimpleForm()
        {
            // Form
            this.Text = "Simple Speech to Text";
            this.Size = new Size(500, 300);

            // Butonlar
            startBtn = new Button { Text = "START", Location = new Point(20, 20), Size = new Size(80, 30) };
            stopBtn = new Button { Text = "STOP", Location = new Point(110, 20), Size = new Size(80, 30), Enabled = false };

            // TextBox
            textBox = new TextBox { Location = new Point(20, 60), Size = new Size(440, 150), Multiline = true };

            // Events
            startBtn.Click += StartListening;
            stopBtn.Click += StopListening;

            // Controls
            this.Controls.Add(startBtn);
            this.Controls.Add(stopBtn);
            this.Controls.Add(textBox);
        }

        private void StartListening(object sender, EventArgs e)
        {
            try
            {
                var recognizer = new SpeechRecognitionEngine();
                recognizer.LoadGrammar(new DictationGrammar());
                recognizer.SetInputToDefaultAudioDevice();
                recognizer.SpeechRecognized += (s, args) =>
                {
                    textBox.Invoke(new Action(() => textBox.Text += args.Result.Text + " "));
                };
                recognizer.RecognizeAsync(RecognizeMode.Multiple);

                startBtn.Enabled = false;
                stopBtn.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Speak in ENGLISH: " + ex.Message);
            }
        }

        private void StopListening(object sender, EventArgs e)
        {
            startBtn.Enabled = true;
            stopBtn.Enabled = false;
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new SimpleForm());
        }
    }
}