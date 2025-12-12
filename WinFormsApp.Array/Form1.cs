namespace WinFormsApp.Array
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] data = textBox1.Lines;
            int[] numbers = new int[data.Length];
            for (int i = 0; i < data.Length; i++) // วน loop เพื่อแปลง string เป็น int
            {
                if (int.TryParse(data[i], out int number))
                {
                    numbers[i] = number;
                }
                else
                {
                    numbers[i] = 0; // Default to 0 if parsing fails
                }
            }
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++) // วน loop เพื่อหาผลรวม
            {
                sum += numbers[i]; //รวมค่าเข้าไปในตัวแปร sum
            }
            // คำนวณค่าเฉลี่ย
            //double average = (double)sum / numbers.Length;
            double average = Convert.ToDouble(sum) / numbers.Length;



            // แสดงผลลัพธ์
            lblCount.Text = "จำนวนสมาชิกข้อมูล : " + numbers.Length;
            lblsum.Text = "ผลรวม : " + sum;
            lblAverage.Text = "ค่าเฉลี่ย : " + average;
            lblHigh.Text = "ค่าสูงสุด : " + numbers.Max();
            lblLow.Text = "ค่าต่ำสุด : " + numbers.Min();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string [,] data = new string[5,3] 
            { 
                {"ธันวา","ท๊อบ","หนองคาย"}, 
                {"ณัฐภูมิ","ท๊อบ", "หนองคาย",},
                {"วัชชิระ","ท๊อบ", "อุดรธานี"},
                {"ศุภกิจ","ท๊อบ", "ขอนแก่น"},
                {"กิตติพงษ์","ท๊อบ", "มหาสารคาม"}
            };
            int rows = data.GetLength(0); // จำนวนแถว
            int cols = data.GetLength(1); // จำนวนคอลัมน์
            string result = "";
            for (int i = 0; i < rows; i++) // วน loop แถว
            {
                result += "ข้อมูลแถวที่ " + (i + 1) + " : ";
                result += "ชื่อจริง: " + data[i, 0] + ", ";
                result += "ชื่อเล่น: " + data[i, 1] + ", ";
                result += "จังหวัด: " + data[i, 2] + Environment.NewLine;// ขึ้นบรรทัดใหม่ หรือ \n
            }
            textBox2.Text = result;

            //MessageBox.Show(result);
            //TextBox2.Show = result;
        }
    }
}
