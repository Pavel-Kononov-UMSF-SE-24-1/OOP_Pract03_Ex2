namespace OOP_Pract03_Ex2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            // Створюємо адаптер прямо тут
            IPrinter printer = new PrinterAdapter();

            // Використовуємо новий інтерфейс, але фактично працює старий клас
            printer.Print(text);

            // Для наочності показуємо результат на формі
            label1.Text = "Результат друку: " + text;
        }
    }

    // "Старий" клас
    public class OldPrinter
    {
        public void PrintOld(string text)
        {
            Console.WriteLine("Старий метод друку: " + text);
        }
    }

    // Новий інтерфейс
    public interface IPrinter
    {
        void Print(string text);
    }

    // Адаптер
    public class PrinterAdapter : IPrinter
    {
        private OldPrinter _oldPrinter = new OldPrinter();

        public void Print(string text)
        {
            _oldPrinter.PrintOld(text);
        }
    }
}
