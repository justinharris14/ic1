using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GameScriptManager
{
    
    public class Node
    {
        public int Number { get; set; }
        public string Text { get; set; }
        public Node Next { get; set; }

        public Node(int number, string text)
        {
            Number = number;
            Text = text;
            Next = null;
        }

        public override string ToString() => $"{Number} {Text}";
    }

   
    public class ScriptLinkedList
    {
        public Node Head { get; private set; }

        public ScriptLinkedList() { Head = null; }

        public void Add(int number, string text)
        {
            var node = new Node(number, text);
            if (Head == null)
            {
                Head = node;
                return;
            }

            var cur = Head;
            while (cur.Next != null) cur = cur.Next;
            cur.Next = node;
        }

       
        public void BubbleSort()
        {
            if (Head == null || Head.Next == null) return;

            bool swapped;
            do
            {
                swapped = false;
                var cur = Head;
                while (cur.Next != null)
                {
                    if (cur.Number > cur.Next.Number)
                    {
                        
                        int tempNum = cur.Number;
                        string tempText = cur.Text;

                        cur.Number = cur.Next.Number;
                        cur.Text = cur.Next.Text;

                        cur.Next.Number = tempNum;
                        cur.Next.Text = tempText;

                        swapped = true;
                    }
                    cur = cur.Next;
                }
            } while (swapped);
        }

        public List<Node> ToList()
        {
            var list = new List<Node>();
            var cur = Head;
            while (cur != null)
            {
                list.Add(cur);
                cur = cur.Next;
            }
            return list;
        }

        public string GetFullScriptText()
        {
            var parts = new List<string>();
            var cur = Head;
            while (cur != null)
            {
                parts.Add(cur.ToString());
                cur = cur.Next;
            }
            return string.Join(Environment.NewLine + Environment.NewLine, parts);
        }
    }


    public class MainForm : Form
    {
        private ScriptLinkedList scriptList = new ScriptLinkedList();
        private RichTextBox fullViewBox;
        private TextBox singleLineBox;
        private Button nextBtn, prevBtn, sortBtn, fullViewBtn, singleViewBtn;
        private Label modeLabel, counterLabel;
        private List<Node> nodes = new List<Node>();
        private int currentIndex = 0;

        public MainForm()
        {
            Text = "Game Script Manager";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;

            InitializeComponents();
            PopulateWithSampleData();
            
            scriptList.BubbleSort();
            nodes = scriptList.ToList();
            ShowFullView();
        }

        private void InitializeComponents()
        {
            fullViewBox = new RichTextBox()
            {
                Location = new Point(20, 60),
                Size = new Size(540, 460),
                ReadOnly = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom,
                WordWrap = true,
                Font = new Font("Segoe UI", 10)
            };

            singleLineBox = new TextBox()
            {
                Location = new Point(20, 60),
                Size = new Size(540, 60),
                ReadOnly = true,
                Multiline = true,
                Visible = false,
                Font = new Font("Segoe UI", 11),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            nextBtn = new Button() { Text = "Next ▶", Location = new Point(580, 160), Size = new Size(120, 40) };
            prevBtn = new Button() { Text = "⏮ Previous", Location = new Point(580, 110), Size = new Size(120, 40) };
            sortBtn = new Button() { Text = "Sort & Refresh", Location = new Point(720, 110), Size = new Size(140, 40) };
            fullViewBtn = new Button() { Text = "Full Script View", Location = new Point(580, 60), Size = new Size(140, 40) };
            singleViewBtn = new Button() { Text = "One-Line View", Location = new Point(720, 60), Size = new Size(140, 40) };

            modeLabel = new Label() { Text = "Mode:", Location = new Point(580, 20), Size = new Size(60, 25) };
            counterLabel = new Label() { Text = "0 / 0", Location = new Point(720, 20), Size = new Size(140, 25) };

            Controls.Add(fullViewBox);
            Controls.Add(singleLineBox);
            Controls.Add(nextBtn);
            Controls.Add(prevBtn);
            Controls.Add(sortBtn);
            Controls.Add(fullViewBtn);
            Controls.Add(singleViewBtn);
            Controls.Add(modeLabel);
            Controls.Add(counterLabel);

            nextBtn.Click += NextBtn_Click;
            prevBtn.Click += PrevBtn_Click;
            sortBtn.Click += SortBtn_Click;
            fullViewBtn.Click += FullViewBtn_Click;
            singleViewBtn.Click += SingleViewBtn_Click;
        }

        private void PopulateWithSampleData()
        {
            
            scriptList = new ScriptLinkedList();
            scriptList.Add(3, "With every line of code mastered, Alex gains experience points, leveling up and unlocking new abilities like Debugging Dash and Algorithmic Aura.");
            scriptList.Add(12, "The tale of Alex, the IT student-turned-digital-legend, is forever etched in the annals of Cybersphere, inspiring aspiring programmers to pursue their dreams.");
            scriptList.Add(4, "The Firewall Fortress looms ahead, its defenses formidable, but Alex's mastery of cybersecurity allows them to breach the walls with a series of perfectly timed hacks.");
            scriptList.Add(2, "Armed with a trusty keyboard and a digital sword, Alex enters the Coding Caverns, where bugs and glitches guard the treasures of programming wisdom.");
            scriptList.Add(1, "In the virtual realm of Cybersphere, our hero, Alex, a determined IT student, embarks on an epic quest for knowledge.");
            scriptList.Add(7, "Along the journey, Alex forges alliances with NPC coders, forming a guild known as \"Syntax Sentinels,\" united by their dedication to digital mastery.");
            scriptList.Add(10, "Victory is hard-won, but Alex's leadership and IT prowess lead to the defeat of the Malware Marauders, restoring peace to Cybersphere.");
            scriptList.Add(11, "Celebrated as a digital hero, Alex stands at the forefront of innovation, using the knowledge gained to create groundbreaking applications that shape the future of technology.");
            scriptList.Add(9, "In a climactic battle, Alex and the Syntax Sentinels engage in a virtual war, using complex algorithms and strategic thinking to outwit the Malware Marauders' schemes.");
            scriptList.Add(5, "Inside the fortress, a virtual reality riddle awaits – a puzzle that can only be solved by applying principles of encryption and decryption learned during countless late-night study sessions.");
            scriptList.Add(6, "Emerging victorious, Alex discovers the hidden Repository of the Ancients, a collection of long-lost IT texts rumored to contain the ultimate programming language.");
            scriptList.Add(8, "The guild faces its nemesis in the form of the Malware Marauders, a rival group aiming to spread chaos and disrupt the digital realm.");
        }

        private void ShowFullView()
        {
            fullViewBox.Visible = true;
            singleLineBox.Visible = false;
            fullViewBox.Text = scriptList.GetFullScriptText();
            modeLabel.Text = "Mode: Full Script";
            counterLabel.Text = $"Lines: {nodes.Count}";
        }

        private void ShowSingleView()
        {
            fullViewBox.Visible = false;
            singleLineBox.Visible = true;
            if (nodes == null || nodes.Count == 0) nodes = scriptList.ToList();
            currentIndex = Math.Clamp(currentIndex, 0, Math.Max(0, nodes.Count - 1));
            UpdateSingleLineBox();
            modeLabel.Text = "Mode: One-Line";
            counterLabel.Text = $"{currentIndex + 1} / {nodes.Count}";
        }

        private void UpdateSingleLineBox()
        {
            if (nodes == null || nodes.Count == 0)
            {
                singleLineBox.Text = "(no script data)";
                counterLabel.Text = "0 / 0";
                return;
            }

            var node = nodes[currentIndex];
            singleLineBox.Text = node.ToString();
            counterLabel.Text = $"{currentIndex + 1} / {nodes.Count}";
        }

        private void NextBtn_Click(object sender, EventArgs e)
        {
            if (nodes == null || nodes.Count == 0) return;
            currentIndex = Math.Min(nodes.Count - 1, currentIndex + 1);
            UpdateSingleLineBox();
        }

        private void PrevBtn_Click(object sender, EventArgs e)
        {
            if (nodes == null || nodes.Count == 0) return;
            currentIndex = Math.Max(0, currentIndex - 1);
            UpdateSingleLineBox();
        }

        private void SortBtn_Click(object sender, EventArgs e)
        {
            scriptList.BubbleSort();
            nodes = scriptList.ToList();
            // refresh both views
            fullViewBox.Text = scriptList.GetFullScriptText();
            UpdateSingleLineBox();
        }

        private void FullViewBtn_Click(object sender, EventArgs e) => ShowFullView();
        private void SingleViewBtn_Click(object sender, EventArgs e) => ShowSingleView();

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
