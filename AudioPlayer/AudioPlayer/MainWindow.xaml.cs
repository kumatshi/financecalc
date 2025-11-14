using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AudioPlayer
{
    public partial class MainWindow : Window
    {
        private LinkedList<Uri> playlist = new LinkedList<Uri>();
        private LinkedListNode<Uri> currentTrack;
        private MediaPlayer mediaPlayer = new MediaPlayer();

        public MainWindow()
        {
            InitializeComponent();
            LoadPlaylist();
            TrackList.SelectionChanged += TrackList_SelectionChanged; // Добавлен обработчик выбора трека
        }

        private void LoadPlaylist()
        {
            string musicFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "playlist");
            if (!Directory.Exists(musicFolder)) Directory.CreateDirectory(musicFolder);

            var files = Directory.GetFiles(musicFolder, "*.mp3");
            foreach (var file in files)
            {
                var uri = new Uri(file);
                playlist.AddLast(uri);
                TrackList.Items.Add(Path.GetFileName(file)); // Добавление трека в список
            }

            if (playlist.First != null)
            {
                currentTrack = playlist.First;
                PlayCurrentTrack();
            }
        }

        private void TrackList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TrackList.SelectedIndex >= 0)
            {
                var selectedTrackName = TrackList.SelectedItem.ToString();
                currentTrack = playlist.First;
                while (currentTrack != null && !Path.GetFileName(currentTrack.Value.LocalPath).Equals(selectedTrackName))
                {
                    currentTrack = currentTrack.Next;
                }
                PlayCurrentTrack();
            }
        }

        private void PlayCurrentTrack()
        {
            if (currentTrack == null) return;
            mediaPlayer.Open(currentTrack.Value);
            mediaPlayer.Play();
            TrackLabel.Content = Path.GetFileName(currentTrack.Value.LocalPath);
        }

        private void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            mediaPlayer.Play();
        }

        private void BtnPause_Click(object sender, RoutedEventArgs e)
        {
            mediaPlayer.Pause();
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (currentTrack?.Next != null)
            {
                currentTrack = currentTrack.Next;
                PlayCurrentTrack();
            }
        }

        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (currentTrack?.Previous != null)
            {
                currentTrack = currentTrack.Previous;
                PlayCurrentTrack();
            }
        }

        private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            mediaPlayer.Volume = e.NewValue;
        }

        private void ListBox_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                foreach (var file in files.Where(f => f.EndsWith(".mp3")))
                {
                    var uri = new Uri(file);
                    playlist.AddLast(uri);
                    TrackList.Items.Add(Path.GetFileName(file)); 
                }
            }
        }
    }
}
