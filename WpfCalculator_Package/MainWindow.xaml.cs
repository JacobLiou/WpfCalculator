using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace WpfCalculator
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        // 属性变化通知
        public event PropertyChangedEventHandler? PropertyChanged;

        private string _displayText = "0";
        private string _historyText = "";
        private double _currentValue = 0;
        private double _previousValue = 0;
        private string _currentOperator = "";
        private bool _isNewEntry = true;
        private bool _hasMemory = false;
        private double _memoryValue = 0;

        public string DisplayText
        {
            get => _displayText;
            set
            {
                _displayText = value;
                OnPropertyChanged();
            }
        }

        public string HistoryText
        {
            get => _historyText;
            set
            {
                _historyText = value;
                OnPropertyChanged();
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // 数字按钮点击
        private void Number_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is string number)
            {
                if (_isNewEntry)
                {
                    DisplayText = number;
                    _isNewEntry = false;
                }
                else
                {
                    // 防止超过16位
                    if (DisplayText.Replace("-", "").Replace(".", "").Length >= 16)
                        return;

                    // 避免显示多余的0 (如 "00")
                    if (DisplayText == "0" && number != "0")
                        DisplayText = number;
                    else if (DisplayText != "0" || number != "0")
                        DisplayText += number;
                }
            }
        }

        // 小数点按钮点击
        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            if (_isNewEntry)
            {
                DisplayText = "0.";
                _isNewEntry = false;
            }
            else if (!DisplayText.Contains("."))
            {
                DisplayText += ".";
            }
        }

        // 运算符按钮点击
        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is string op)
            {
                if (!_isNewEntry)
                {
                    _currentValue = double.Parse(DisplayText);

                    if (_currentOperator != "" && !_isNewEntry)
                    {
                        CalculateResult();
                        _previousValue = _currentValue;
                    }
                    else
                    {
                        _previousValue = _currentValue;
                    }
                }

                _currentOperator = op;
                _isNewEntry = true;

                // 更新历史显示
                UpdateHistory();
            }
        }

        // 等于按钮点击
        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            if (_currentOperator != "")
            {
                CalculateResult();
                _currentOperator = "";
                HistoryText = "";
            }
        }

        // 计算结果
        private void CalculateResult()
        {
            if (!double.TryParse(DisplayText, out _currentValue))
                return;

            switch (_currentOperator)
            {
                case "+":
                    _currentValue = _previousValue + _currentValue;
                    break;
                case "-":
                    _currentValue = _previousValue - _currentValue;
                    break;
                case "×":
                    _currentValue = _previousValue * _currentValue;
                    break;
                case "÷":
                    if (_currentValue == 0)
                    {
                        DisplayText = "无法除以零";
                        _isNewEntry = true;
                        _currentOperator = "";
                        return;
                    }
                    _currentValue = _previousValue / _currentValue;
                    break;
            }

            // 处理结果格式
            DisplayText = FormatResult(_currentValue);
            _previousValue = _currentValue;
        }

        // 格式化结果
        private string FormatResult(double value)
        {
            if (double.IsInfinity(value) || double.IsNaN(value))
                return "无法除以零";

            // 如果是整数，不显示小数点
            if (value == Math.Floor(value) && Math.Abs(value) < 1E15)
                return value.ToString("0");

            // 处理科学计数法
            string result = value.ToString("0.##############");
            return result;
        }

        // 更新历史显示
        private void UpdateHistory()
        {
            string opSymbol = _currentOperator switch
            {
                "+" => "+",
                "-" => "-",
                "×" => "×",
                "÷" => "÷",
                _ => ""
            };
            HistoryText = $"{_previousValue} {opSymbol}";
        }

        // 清除按钮 (C)
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            DisplayText = "0";
            HistoryText = "";
            _currentValue = 0;
            _previousValue = 0;
            _currentOperator = "";
            _isNewEntry = true;
        }

        // 清除输入按钮 (CE)
        private void ClearEntry_Click(object sender, RoutedEventArgs e)
        {
            DisplayText = "0";
            _isNewEntry = true;
        }

        // 退格按钮
        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (_isNewEntry) return;

            if (DisplayText.Length > 1)
            {
                DisplayText = DisplayText.Substring(0, DisplayText.Length - 1);
            }
            else
            {
                DisplayText = "0";
                _isNewEntry = true;
            }
        }

        // 正负号切换
        private void Negate_Click(object sender, RoutedEventArgs e)
        {
            if (DisplayText == "0" || DisplayText == "无法除以零")
                return;

            if (DisplayText.StartsWith("-"))
                DisplayText = DisplayText.Substring(1);
            else
                DisplayText = "-" + DisplayText;
        }

        // 百分号
        private void Percent_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DisplayText, out double value))
            {
                // 如果有运算符挂起，则相对于前一个值计算百分比
                if (_currentOperator != "" && !_isNewEntry)
                {
                    value = _previousValue * value / 100;
                }
                else
                {
                    value = value / 100;
                }
                DisplayText = FormatResult(value);
                _isNewEntry = true;
            }
        }

        // 倒数 (1/x)
        private void Reciprocal_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DisplayText, out double value) && value != 0)
            {
                value = 1 / value;
                DisplayText = FormatResult(value);
            }
            else if (value == 0)
            {
                DisplayText = "无法除以零";
            }
        }

        // 平方 (x²)
        private void Square_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DisplayText, out double value))
            {
                value = value * value;
                DisplayText = FormatResult(value);
            }
        }

        // 平方根 (√x)
        private void SquareRoot_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DisplayText, out double value) && value >= 0)
            {
                value = Math.Sqrt(value);
                DisplayText = FormatResult(value);
            }
            else if (value < 0)
            {
                DisplayText = "无效输入";
            }
        }

        // 记忆功能 - 清除内存
        private void MemoryClear_Click(object sender, RoutedEventArgs e)
        {
            _memoryValue = 0;
            _hasMemory = false;
        }

        // 记忆功能 - recall
        private void MemoryRecall_Click(object sender, RoutedEventArgs e)
        {
            if (_hasMemory)
            {
                DisplayText = FormatResult(_memoryValue);
                _isNewEntry = true;
            }
        }

        // 记忆功能 - 加
        private void MemoryAdd_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DisplayText, out double value))
            {
                _memoryValue += value;
                _hasMemory = true;
            }
        }

        // 记忆功能 - 减
        private void MemorySubtract_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DisplayText, out double value))
            {
                _memoryValue -= value;
                _hasMemory = true;
            }
        }

        // 记忆功能 - 存储
        private void MemoryStore_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DisplayText, out double value))
            {
                _memoryValue = value;
                _hasMemory = true;
            }
        }

        // 记忆功能 - 显示
        private void MemoryShow_Click(object sender, RoutedEventArgs e)
        {
            if (_hasMemory)
            {
                DisplayText = FormatResult(_memoryValue);
            }
        }

        // 键盘事件处理
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                // 数字键
                case Key.D0:
                case Key.NumPad0:
                    Number_Click(this, new RoutedEventArgs());
                    break;
                case Key.D1:
                case Key.NumPad1:
                    Number_Click(this, new RoutedEventArgs());
                    break;
                case Key.D2:
                case Key.NumPad2:
                    Number_Click(this, new RoutedEventArgs());
                    break;
                case Key.D3:
                case Key.NumPad3:
                    Number_Click(this, new RoutedEventArgs());
                    break;
                case Key.D4:
                case Key.NumPad4:
                    Number_Click(this, new RoutedEventArgs());
                    break;
                case Key.D5:
                case Key.NumPad5:
                    Number_Click(this, new RoutedEventArgs());
                    break;
                case Key.D6:
                case Key.NumPad6:
                    Number_Click(this, new RoutedEventArgs());
                    break;
                case Key.D7:
                case Key.NumPad7:
                    Number_Click(this, new RoutedEventArgs());
                    break;
                case Key.D8:
                    // 乘号
                    break;
                case Key.NumPad8:
                    break;
                case Key.D9:
                case Key.NumPad9:
                    Number_Click(this, new RoutedEventArgs());
                    break;

                // 运算符
                case Key.Add:
                    var addButton = this.Content as System.Windows.Controls.Button;
                    Operator_Click(this, new RoutedEventArgs());
                    break;
                case Key.Subtract:
                case Key.OemMinus:
                    Operator_Click(this, new RoutedEventArgs());
                    break;
                case Key.Multiply:
                    Operator_Click(this, new RoutedEventArgs());
                    break;
                case Key.Divide:
                case Key.OemQuestion:
                    Operator_Click(this, new RoutedEventArgs());
                    break;

                // 其他键
                case Key.Enter:
                case Key.OemPeriod:
                case Key.Decimal:
                    if (!DisplayText.Contains("."))
                        Decimal_Click(this, new RoutedEventArgs());
                    break;
                case Key.Back:
                    Backspace_Click(this, new RoutedEventArgs());
                    break;
                case Key.Escape:
                    Clear_Click(this, new RoutedEventArgs());
                    break;
                case Key.Delete:
                    ClearEntry_Click(this, new RoutedEventArgs());
                    break;
            }

            // 处理数字键盘的直接输入
            if (e.Key >= Key.D0 && e.Key <= Key.D9)
            {
                var tag = ((int)e.Key - Key.D0).ToString();
                var button = FindButtonByTag(tag);
                if (button != null)
                {
                    Number_Click(button, new RoutedEventArgs());
                }
            }
            else if (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
            {
                var tag = ((int)e.Key - Key.NumPad0).ToString();
                var button = FindButtonByTag(tag);
                if (button != null)
                {
                    Number_Click(button, new RoutedEventArgs());
                }
            }
            else if (e.Key == Key.OemPlus && (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
            {
                // Shift + = is +
                var button = FindButtonByTag("+");
                if (button != null) Operator_Click(button, new RoutedEventArgs());
            }
            else if (e.Key == Key.OemPlus)
            {
                var button = FindButtonByTag("+");
                if (button != null) Operator_Click(button, new RoutedEventArgs());
            }
            else if (e.Key == Key.OemMinus)
            {
                var button = FindButtonByTag("-");
                if (button != null) Operator_Click(button, new RoutedEventArgs());
            }
            else if (e.Key == Key.OemQuestion)  // /
            {
                var button = FindButtonByTag("÷");
                if (button != null) Operator_Click(button, new RoutedEventArgs());
            }
        }

        private System.Windows.Controls.Button? FindButtonByTag(string tag)
        {
            // 查找带有特定Tag的按钮
            return null; // 简化实现
        }
    }
}
