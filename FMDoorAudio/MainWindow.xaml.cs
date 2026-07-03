using Microsoft.Win32;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace FMDoorAudio
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Door> Doors { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Doors = new ObservableCollection<Door>();

            DoorGrid.ItemsSource = Doors;
        }


        private void DoorGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DoorGrid.SelectedItem == null)
                return;

            Door selectedDoor = (Door)DoorGrid.SelectedItem;

            AddDoorWindow window = new AddDoorWindow(selectedDoor);

            if (window.ShowDialog() == true)
            {
                if (window.DeleteDoor)
                {
                    Doors.Remove(selectedDoor); 
                }

                DoorGrid.Items.Refresh();
            }
        }

        public static uint Joaat(string input)
        {
            uint hash = 0;

            foreach (char c in input.ToLowerInvariant())
            {
                hash += c;
                hash += (hash << 10);
                hash ^= (hash >> 6);
            }

            hash += (hash << 3);
            hash ^= (hash >> 11);
            hash += (hash << 15);

            return hash;
        }
        private void AddDoor_Click(object sender, RoutedEventArgs e)
        {
            AddDoorWindow window = new AddDoorWindow();

            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                Doors.Add(window.SelectedDoor);
            }
        }

        private void SaveProject_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "FM Door Audio Project (*.FTDA)|*.FTDA";
            dialog.DefaultExt = ".FTDA";
            dialog.FileName = "NewProject";

            if (dialog.ShowDialog() != true)
                return;

            string json = JsonConvert.SerializeObject(Doors, Formatting.Indented);

            File.WriteAllText(dialog.FileName, json);

            MessageBox.Show("Project saved.");
        }

        private void OpenProject_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "FM Door Audio Project (*.FTDA)|*.FTDA";

            if (dialog.ShowDialog() != true)
                return;

            string json = File.ReadAllText(dialog.FileName);

            var list = JsonConvert.DeserializeObject<List<Door>>(json);

            Doors.Clear();

            foreach (var door in list)
            {
                Doors.Add(door);
            }

            MessageBox.Show("Project loaded.");
        }

        private void SaveXml_Click(object sender, RoutedEventArgs e)
        {
            if (Doors.Count == 0)
            {
                MessageBox.Show("No doors added.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "XML File (*.xml)|*.xml";
            dialog.FileName = "NewAudio.dat151.rel.xml";

            if (dialog.ShowDialog() != true)
                return;

            StringBuilder xml = new StringBuilder();

            xml.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            xml.AppendLine("<Dat151>");
            xml.AppendLine("  <Version value=\"9458585\" />");
            xml.AppendLine("  <Items>");

            foreach (var door in Doors)
            {
                xml.AppendLine("    <Item type=\"DoorAudioSettings\" ntOffset=\"0\">");
                xml.AppendLine($"      <Name>d_{door.DoorName}</Name>");
                xml.AppendLine($"      <Sounds>{door.SoundSet}</Sounds>");
                xml.AppendLine($"      <TuningParams>{door.Params}</TuningParams>");
                xml.AppendLine($"      <MaxOcclusion value=\"{door.Value}\" />");
                xml.AppendLine("    </Item>");

                string hash = Joaat(door.DoorName).ToString("x8");

                xml.AppendLine("    <Item type=\"DoorAudioSettingsLink\" ntOffset=\"0\">");
                xml.AppendLine($"      <Name>dasl_{hash}</Name>");
                xml.AppendLine($"      <Door>d_{door.DoorName}</Door>");
                xml.AppendLine("    </Item>");
            }

            xml.AppendLine("  </Items>");
            xml.AppendLine("</Dat151>");

            string path = dialog.FileName;

            File.WriteAllText(path, xml.ToString());
            MessageBox.Show("XML saved successfully.");
        }
    }


    public class Door
    {
        public string DoorName { get; set; }

        public string SoundName { get; set; }

        public string SoundSet { get; set; }

        public string Params { get; set; }

        public double Value { get; set; }
    }
}