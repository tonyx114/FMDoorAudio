using System.Collections.Generic;
using System.IO;
using System.Windows;
using Newtonsoft.Json;

namespace FMDoorAudio
{
    public partial class AddDoorWindow : Window
    {
        public Door SelectedDoor { get; private set; }

        public bool DeleteDoor { get; private set; } = false;

        private Door editingDoor;

        public AddDoorWindow()
        {
            InitializeComponent();
            LoadDoorSounds();
        }

        public AddDoorWindow(Door door) : this()
        {
            editingDoor = door;

            txtDoorName.Text = door.DoorName;

            foreach (DoorSound sound in cmbSound.Items)
            {
                if (sound.SoundSet == door.SoundSet)
                {
                    cmbSound.SelectedItem = sound;
                    break;
                }
            }

            btnGenerate.Content = "Save";
            btnDelete.Visibility = Visibility.Visible;
        }

        private void LoadDoorSounds()
        {
            if (!File.Exists("door.json"))
            {
                MessageBox.Show("door.json not found!");
                return;
            }

            string json = File.ReadAllText("door.json");

            DoorConfig config = JsonConvert.DeserializeObject<DoorConfig>(json);

            if (config == null || config.AvailableDoorSound == null)
            {
                MessageBox.Show("Invalid door.json");
                return;
            }

            cmbSound.ItemsSource = config.AvailableDoorSound;
            cmbSound.DisplayMemberPath = "Name";
            cmbSound.SelectedIndex = 0;
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDoorName.Text))
            {
                MessageBox.Show("Please enter a door name.");
                return;
            }

            if (cmbSound.SelectedItem == null)
            {
                MessageBox.Show("Please select a sound.");
                return;
            }

            DoorSound sound = (DoorSound)cmbSound.SelectedItem;

            if (editingDoor == null)
            {
                SelectedDoor = new Door()
                {
                    DoorName = txtDoorName.Text,
                    SoundName = sound.Name,
                    SoundSet = sound.SoundSet,
                    Params = sound.Params,
                    Value = sound.Value
                };
            }
            else
            {
                editingDoor.DoorName = txtDoorName.Text;
                editingDoor.SoundName = sound.Name;
                editingDoor.SoundSet = sound.SoundSet;
                editingDoor.Params = sound.Params;
                editingDoor.Value = sound.Value;

                SelectedDoor = editingDoor;
            }

            DialogResult = true;
            Close();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                "Delete this door?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                DeleteDoor = true;
                DialogResult = true;
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    public class DoorConfig
    {
        [JsonProperty("availableDoorSound")]
        public List<DoorSound> AvailableDoorSound { get; set; }
    }

    public class DoorSound
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("soundSet")]
        public string SoundSet { get; set; }

        [JsonProperty("Params")]
        public string Params { get; set; }

        [JsonProperty("value")]
        public double Value { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}