using System;
using System.Windows.Forms;
using NAudio.Wave;

namespace Проигрователь_2
{
    public partial class Form1 : Form
    {
        private AudioFileReader audioFile;   // выбранный аудиофайл
        private WaveOutEvent outputDevice;   // устройство для воспроизведения

        public Form1()
        {
            InitializeComponent();
            buttonPause.Enabled = false; // по умолчанию пауза недоступна
        }

       

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            try
            {
                // Если путь пустой
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Файл не выбран!");
                    return;
                }

                // Если уже что-то играет — остановить
                StopAudio();

                // Загружаем аудио
                audioFile = new AudioFileReader(textBox1.Text);
                outputDevice = new WaveOutEvent();
                outputDevice.Init(audioFile);

                // Воспроизведение
                outputDevice.Play();
                label1.Text = "Сейчас играет: " + textBox1.Text;

                // Кнопки
                buttonPlay.Enabled = false;
                buttonPause.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // Метод для остановки и очистки ресурсов
        private void StopAudio()
        {
            if (outputDevice != null)
            {
                outputDevice.Stop();
                outputDevice.Dispose();
                outputDevice = null;
            }

            if (audioFile != null)
            {
                audioFile.Dispose();
                audioFile = null;
            }

            buttonPlay.Enabled = true;
            buttonPause.Enabled = false;
        }

        // При закрытии формы — очистить ресурсы
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopAudio();
            base.OnFormClosing(e);
        }

        private void buttonPause_Click(object sender, EventArgs e)
        {
            if (outputDevice != null)
            {
                if (outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    outputDevice.Pause();
                    label1.Text = "Пауза";
                }
                else if (outputDevice.PlaybackState == PlaybackState.Paused)
                {
                    outputDevice.Play();
                    label1.Text = "Сейчас играет: " + textBox1.Text;
                }
            }
        }

        private void открытьФайлToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Аудиофайлы|*.mp3;*.wav|Все файлы|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    textBox1.Text = dialog.FileName;
                    label1.Text = "Выбранный файл: " + dialog.FileName;
                }
            }
        }
    }
    }




