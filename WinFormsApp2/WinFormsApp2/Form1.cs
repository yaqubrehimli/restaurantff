namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double total = 0;
        double yekun = 0;

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Yarpaq Dolması - 9 Azn");
            total += 9;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Lule kabab - 11 Azn");
            total += 11;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Şah plov - 20 Azn");
            total += 20;
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Şabalıdlı quzu - 13 Azn");
            total += 13;
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Mərci şorbası - 6 Azn");
            total += 6;
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Medalyon - 29 Azn");
            total += 29;
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Salmon steyk - 20 Azn");
            total += 20;
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Monastr - 12 Azn");
            total += 12;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Faxitos toyuq - 13 Azn");
            total += 13;
        }
        private void pictureBox7_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Stroqonov toyuq - 13 Azn");
            total += 13;
        }
        private void pictureBox16_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Ballı tort - 9 Azn");
            total += 9;
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Sokolad vulkan - 9 Azn");
            total += 9;
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Turk paxlavası - 12 Azn");
            total += 12;
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("San sebastian - 10 Azn");
            total += 10;
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Sudlu paxlava - 12 Azn");
            total += 12;
        }

        private void pictureBox21_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Samovar çayı - 10 Azn");
            total += 10;
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Americano - 7 Azn");
            total += 7;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("kola banka - 4 Azn");
            total += 4;
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Fanta banka - 4 Azn");
            total += 4;
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Sprite banka - 4 Azn");
            total += 4;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Silinsinmi?", "Diqqət", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes)
            {
                switch (listBox1.SelectedItem)
                {
                    case "Yarpaq Dolması - 9 Azn":
                        total -= 9;
                        break;
                    case "Lule kabab - 11 Azn":
                        total -= 11;
                        break;
                    case "Şabalıdlı quzu - 13 Azn":
                        total -= 13;
                        break;
                    case "Şah plov - 20 Azn":
                        total -= 20;
                        break;
                    case "Mərci şorbası - 6 Azn":
                        total -= 6;
                        break;
                    case "Medalyon - 29 Azn":
                        total -= 29;
                        break;
                    case "Salmon steyk - 20 Azn":
                        total -= 20;
                        break;
                    case "Faxitos toyuq - 13 Azn":
                        total -= 13;
                        break;
                    case "Monastr - 12 Azn":
                        total -= 12;
                        break;
                    case "Stroqonov toyuq - 13 Azn":
                        total -= 13;
                        break;
                    case "Ballı tort - 9 Azn":
                        total -= 9;
                        break;
                    case "Sokolad vulkan - 9 Azn":
                        total -= 9;
                        break;
                    case "Turk paxlavası - 12 Azn":
                        total -= 12;
                        break;
                    case "San sebastian - 10 Azn":
                        total -= 10;
                        break;
                    case "Sudlu paxlava - 12 Azn":
                        total -= 9;
                        break;
                    case "Americano - 7 Azn":
                        total -= 7;
                        break;
                    case "Samovar çayı - 10 Azn":
                        total -= 10;
                        break;
                    case "kola banka - 4 Azn":
                        total -= 4;
                        break;
                    case "Fanta banka - 4 Azn":
                        total -= 4;
                        break;
                    case "Sprite banka - 4 Azn":
                        total -= 4;
                        break;
                }
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult dd = MessageBox.Show("Temizlensinmi?", "Diqqət", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dd == DialogResult.Yes)
            {
                listBox1.Items.Clear();
                total = 0;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                string item = listBox1.Items[i].ToString();
                string ad = item.Split('-')[0].Trim();


                switch (item)
                {
                    case "Samovar çayı - 10 Azn":
                    case "Americano - 7 Azn":
                    case "kola banka - 4 Azn":
                    case "Fanta banka - 4 Azn":
                    case "Sprite banka - 4 Azn":
                        listBox2.Items.Add(ad);
                        break;

                    default:
                        listBox3.Items.Add(ad);
                        break;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double servis = total * 0.10;
            yekun = total + servis;
            listBox4.Items.Add("    Gourmet Azerbaijan    ");
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                listBox4.Items.Add(listBox1.Items[i].ToString());
            }

            listBox4.Items.Add("----------------------");
            listBox4.Items.Add("Cəm: " + total + " Azn");
            listBox4.Items.Add("Servis haqqı (10%): " + servis + " Azn");
            listBox4.Items.Add("Yekun məbləğ: " + yekun + " Azn");
            listBox4.Items.Add("----------------------");
            listBox4.Items.Add("Nuş olsun :)");
        }

        private void label7_Click(object sender, EventArgs e)
        {

            double o = Convert.ToDouble(textBox1.Text);
            if (total < o)
            {
                label8.Text = (o - yekun).ToString() + " Azn";

            }
            else
            {
                label8.Text = "Xəta baş verdi";
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            label8.Text = "";
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();
        }
    }
}