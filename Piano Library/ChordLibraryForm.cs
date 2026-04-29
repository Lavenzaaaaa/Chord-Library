using System;
using System.Drawing;
using System.Windows.Forms;

namespace PianoHubApp
{
    // No partial, no designer dependency
    public class ChordLibraryForm : Form
    {
        private ComboBox comboNote;
        private ComboBox comboChordType;
        private Button btnPlay;
        private Panel panelKeyboard;

        private Button btnC, btnD, btnE, btnF, btnG, btnA, btnB;

        public ChordLibraryForm()
        {
            this.Text = "Chord Library";
            this.Size = new Size(600, 300);

            Label lblTitle = new Label()
            {
                Text = "CHORD LIBRARY",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(200, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // Note selector
            Label lblNote = new Label() { Text = "Note:", Location = new Point(50, 70) };
            comboNote = new ComboBox() { Location = new Point(100, 70), Width = 80 };
            comboNote.Items.AddRange(new string[] { "C", "D", "E", "F", "G", "A", "B" });
            comboNote.SelectedIndex = 0;

            // Chord type selector
            Label lblType = new Label() { Text = "Chord Type:", Location = new Point(200, 70) };
            comboChordType = new ComboBox() { Location = new Point(280, 70), Width = 80 };
            comboChordType.Items.AddRange(new string[] { "MAJ", "MIN" });
            comboChordType.SelectedIndex = 0;

            this.Controls.Add(lblNote);
            this.Controls.Add(comboNote);
            this.Controls.Add(lblType);
            this.Controls.Add(comboChordType);

            // Play button
            btnPlay = new Button() { Text = "PLAY", Location = new Point(400, 70), Width = 80 };
            btnPlay.Click += BtnPlay_Click;
            this.Controls.Add(btnPlay);

            // Keyboard panel
            panelKeyboard = new Panel() { Location = new Point(50, 120), Size = new Size(500, 100) };
            this.Controls.Add(panelKeyboard);

            // Add piano keys (C–B)
            btnC = CreateKey("C", 0);
            btnD = CreateKey("D", 1);
            btnE = CreateKey("E", 2);
            btnF = CreateKey("F", 3);
            btnG = CreateKey("G", 4);
            btnA = CreateKey("A", 5);
            btnB = CreateKey("B", 6);

            panelKeyboard.Controls.AddRange(new Control[] { btnC, btnD, btnE, btnF, btnG, btnA, btnB });
        }

        private Button CreateKey(string note, int position)
        {
            return new Button()
            {
                Text = note,
                Location = new Point(position * 70, 0),
                Size = new Size(70, 100),
                BackColor = Color.White
            };
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            string root = comboNote.SelectedItem.ToString();
            string type = comboChordType.SelectedItem.ToString();
            HighlightChord(root, type);
            MessageBox.Show($"{root} {type} chord played!");
        }

        private void HighlightChord(string root, string type)
        {
            foreach (Control c in panelKeyboard.Controls)
                if (c is Button) c.BackColor = Color.White;

            if (root == "C" && type == "MAJ")
            {
                btnC.BackColor = Color.Yellow;
                btnE.BackColor = Color.Yellow;
                btnG.BackColor = Color.Yellow;
            }
            else if (root == "C" && type == "MIN")
            {
                btnC.BackColor = Color.Yellow;
                btnD.BackColor = Color.Yellow; // simplified minor chord
                btnG.BackColor = Color.Yellow;
            }
        }
    }
}
