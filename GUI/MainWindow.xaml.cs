using System.Windows;
using System.Windows.Controls;
using System; 

namespace GUI
{
    public partial class MainWindow : Window
    {
        Calc.Calculator calc = new();

        public MainWindow(){ 
            InitializeComponent(); 
            UpdateHistoryDisplay(); 
        }
        
        private void UpdateHistoryDisplay()
        {
            HistoryList.ItemsSource = calc.History;
            HistoryList.Items.Refresh();
            
            if (HistoryList.Items.Count > 0)
                HistoryList.ScrollIntoView(HistoryList.Items[^1]);
        }

        
        void Btn(object sender, RoutedEventArgs e)
        {
            if (Input.Text == "0" && !((Button)sender).Content.ToString().Equals("."))
                Input.Text = "";

            if (sender is Button b)
                Input.Text += b.Content.ToString();
        }

        
        void BtnFunc(object sender, RoutedEventArgs e)
        {
            if (Input.Text == "0")
                Input.Text = "";

            if (sender is Button b)
            {
                Input.Text += b.Content.ToString() + "(";
            }
        }
        
        
        void BtnSpecialUnary(object sender, RoutedEventArgs e)
        {
            if (Input.Text == "0") return;

            if (sender is Button b)
            {
                if (b.Content.ToString() == "%")
                {
                    Input.Text += b.Content.ToString();
                }
            }
        }
        
        
        void BtnSignChange(object sender, RoutedEventArgs e)
        {
            if (Input.Text == "0" || Input.Text == "") return;

            try
            {
                string operand = Input.Text;
                if (!double.TryParse(operand, out _))
                {
                    operand = calc.Process(operand).ToString();
                }
                
                
                string expressionToRecord = $"{operand}neg";
                Input.Text = calc.Process(expressionToRecord).ToString();
                UpdateHistoryDisplay(); 
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Calculation Error");
                Input.Text = "0";
            }
        }

        
        void BtnInverse(object sender, RoutedEventArgs e)
{
    if (Input.Text == "0" || Input.Text == "") return;

    try
    {
        string operand = Input.Text;
        if (!double.TryParse(operand, out _))
        {
            operand = calc.Process(operand).ToString();
        }
        
        if (double.Parse(operand) == 0) throw new DivideByZeroException("Cannot divide by zero.");

        string expressionToRecord = $"inv({operand})";
        
        Input.Text = calc.Process(expressionToRecord).ToString();
        UpdateHistoryDisplay();
            }
            catch (DivideByZeroException dbze)
            {
                MessageBox.Show(dbze.Message, "Math Error");
                Input.Text = "0";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Calculation Error");
                Input.Text = "0";
            }
        }

        
        void BtnSquare(object sender, RoutedEventArgs e)
        {
            if (Input.Text == "0" || Input.Text == "") return;
            
            try
            {
                string operand = Input.Text;
                if (!double.TryParse(operand, out _))
                {
                    operand = calc.Process(operand).ToString();
                }
                
                
                string expressionToRecord = $"{operand}^2";
                Input.Text = calc.Process(expressionToRecord).ToString();
                UpdateHistoryDisplay();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Calculation Error");
                Input.Text = "0";
            }
        }

        
        void BtnSqrt(object sender, RoutedEventArgs e)
        {
            if (Input.Text == "0" || Input.Text == "") return;

            try
            {
                string operand = Input.Text;
                if (!double.TryParse(operand, out _))
                {
                    operand = calc.Process(operand).ToString();
                }
                
                if (double.Parse(operand) < 0) throw new ArgumentException("Cannot take the square root of a negative number.");
                
                
                string expressionToRecord = $"sqrt({operand})";
                Input.Text = calc.Process(expressionToRecord).ToString();
                UpdateHistoryDisplay();
            }
            catch (ArgumentException ae)
            {
                MessageBox.Show(ae.Message, "Math Error");
                Input.Text = "0";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Calculation Error");
                Input.Text = "0";
            }
        }
        
        
        void BtnNotImplemented(object sender, RoutedEventArgs e)
        {
            if (sender is Button b)
            {
                 MessageBox.Show($"The '{b.Content}' function is not yet implemented.","Feature Missing");
            }
        }
        
        
        void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (Input.Text.Length > 1)
            {
                Input.Text = Input.Text.Substring(0, Input.Text.Length - 1);
            }
            else
            {
                Input.Text = "0";
            }
        }
        
        
        void Clear_Click(object sender, RoutedEventArgs e)
        {
            
            Input.Text = "0";

            
            calc.History.Clear();
            calc.Vars.Clear();

            
            UpdateHistoryDisplay();
        }

        
        void ClearEntry_Click(object sender, RoutedEventArgs e)
        {
            
            Input.Text = "0";
        }

        
        void Calc(object sender, RoutedEventArgs e)
        {
            try {
                string expression = Input.Text == "0" ? "" : Input.Text;
                
                Input.Text = calc.Process(expression).ToString();
                
                UpdateHistoryDisplay(); 
            }
            catch(System.Exception ex){
                MessageBox.Show(ex.Message);
            }
        }
    }
}