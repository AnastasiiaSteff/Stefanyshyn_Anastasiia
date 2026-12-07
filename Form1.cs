using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace cSharp3
{
    public partial class Form1 : Form
    {
        private List<RealNumber> mathCluster = new List<RealNumber>();
        private string dataFilePath = Path.Combine(Application.StartupPath, "vector_data.txt");

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxInput.Text))
                {
                    MessageBox.Show("Будь ласка, заповніть перше поле введення!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //користувач не обрав тип об'єкта, але обрав операцію
                if (comboBoxObjectType.SelectedItem == null && comboBoxOperation.SelectedItem != null)
                {
                    string cleanText1 = textBoxInput.Text.Trim().Replace('.', ',');
                    string cleanText2 = textBoxInput2.Text.Trim().Replace('.', ',');
                    if (double.TryParse(textBoxInput.Text, out double inputVal) && double.TryParse(textBoxInput2.Text, out double inputVal2))
                    {
                        RealNumber num1 = new RealNumber(inputVal);
                        RealNumber num2 = new RealNumber(inputVal2);
                        RealNumber result = null;

                        switch (comboBoxOperation.SelectedItem.ToString())
                        {
                            case "+": result = num1 + num2; break;
                            case "-": result = num1 - num2; break;
                            case "*": result = num1 * num2; break;
                            case "/": result = num1 / num2; break;
                        }
                        if (result != null) labelResult.Text = $"Результат: {result}\nЙого норма: {result.Norm}";
                    }
                    else
                    {
                        MessageBox.Show("Для базових операцій введіть коректні числа в обидва поля!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }

                //кристувач просто хоче порахувати норму 1 об'єкта (без операції)
                if (comboBoxObjectType.SelectedItem != null && comboBoxOperation.SelectedItem == null)
                {
                    string rawData = textBoxInput.Text.Trim().Replace('.', ',');
                    string selectedType = comboBoxObjectType.SelectedItem.ToString();
                    RealNumber myObject = null;

                    switch (selectedType)
                    {
                        case "Дійсне число": myObject = RealNumber.Parse(rawData); break;
                        case "Комплексне число": myObject = ComplexNumber.ParseComplex(rawData); break;
                        case "Вектор": myObject = Vec.ParseVector(rawData); break;
                        case "Матриця": myObject = Matrix.ParseMatrix(rawData); break;
                    }

                    if (myObject != null)
                    {
                        labelResult.Text = $"Створено об'єкт: {myObject}\nРозрахована норма: {myObject.Norm:F4}";
                    }
                    return;
                }

                //обрано і тип об'єкта, і операцію
                if (comboBoxObjectType.SelectedItem != null && comboBoxOperation.SelectedItem != null)
                {
                    if (string.IsNullOrWhiteSpace(textBoxInput2.Text))
                    {
                        MessageBox.Show("Для виконання операцій заповніть друге поле введення!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string type = comboBoxObjectType.SelectedItem.ToString();
                    string op = comboBoxOperation.SelectedItem.ToString();
                    string raw1 = textBoxInput.Text.Trim().Replace('.', ',');
                    string raw2 = textBoxInput2.Text.Trim().Replace('.', ',');

                    if (comboBoxObjectType.SelectedItem?.ToString() == "Матриця" && comboBoxOperation.SelectedItem?.ToString() == "/")
                    {
                        try
                        {
                            Matrix m1 = Matrix.ParseMatrix(textBoxInput.Text.Trim());
                            Matrix m2 = Matrix.ParseMatrix(textBoxInput2.Text.Trim());
                            Matrix resultMatrix = m1 / m2;

                            labelResult.Text = $"Результат поелементного ділення: {resultMatrix}";
                            mathCluster.Add(resultMatrix);
                            listBoxCluster.Items.Add($"Матриця (частка): {resultMatrix} (Норма: {resultMatrix.Norm:F2})");
                        }
                        catch (ArgumentException argEx)
                        {
                            MessageBox.Show(argEx.Message, "Помилка розмірності", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        catch (DivideByZeroException divEx)
                        {
                            MessageBox.Show(divEx.Message, "Ділення на нуль", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        return;
                    }

                    if ((type == "Вектор" || type == "Вектор комплексних чисел") && (op == "*" || op == "/"))
                    {
                        labelResult.Text = $"Помилка: Пряма операція '{op}' між векторами не визначена у поточному контексті.";
                        return;
                    }

                    switch (type)
                    {
                        case "Дійсне число":
                            RealNumber r1 = RealNumber.Parse(raw1);
                            RealNumber r2 = RealNumber.Parse(raw2);
                            if (op == "+") labelResult.Text = $"Результат: {r1 + r2}";
                            if (op == "-") labelResult.Text = $"Результат: {r1 - r2}";
                            if (op == "*") labelResult.Text = $"Результат: {r1 * r2}";
                            if (op == "/") labelResult.Text = $"Результат: {r1 / r2}";
                            break;

                        case "Комплексне число":
                            ComplexNumber c1 = ComplexNumber.ParseComplex(raw1);
                            ComplexNumber c2 = ComplexNumber.ParseComplex(raw2);
                            if (op == "+") labelResult.Text = $"Результат: {c1 + c2}";
                            if (op == "-") labelResult.Text = $"Результат: {c1 - c2}";
                            if (op == "*") labelResult.Text = $"Результат: {c1 * c2}";
                            if (op == "/") labelResult.Text = $"Результат: {c1 / c2}";
                            break;

                        case "Матриця":
                            Matrix m1 = Matrix.ParseMatrix(raw1);
                            Matrix m2 = Matrix.ParseMatrix(raw2);
                            if (op == "+") labelResult.Text = $"Результат: {m1 + m2}";
                            if (op == "-") labelResult.Text = $"Результат: {m1 - m2}";
                            if (op == "*") labelResult.Text = $"Результат: {m1 * m2}";
                            if (op == "/") labelResult.Text = $"Результат: {m1 / m2}";
                            break;

                        case "Вектор":
                            Vec v1 = Vec.ParseVector(raw1);
                            Vec v2 = Vec.ParseVector(raw2);
                            if (op == "+") labelResult.Text = $"Результат: {v1 + v2}";
                            if (op == "-") labelResult.Text = $"Результат: {v1 - v2}";
                            break;

                        default:
                            labelResult.Text = "Цей тип об'єктів поки не підтримує парні операції.";
                            break;
                    }
                }
            }
            catch (FormatException)
            {
                labelResult.Text = "Помилка! Перевірте правильність введення даних.";
            }
            catch (DivideByZeroException ex)
            {
                labelResult.Text = $"Помилка: {ex.Message}";
            }
            catch (Exception ex)
            {
                labelResult.Text = $"Сталася помилка: {ex.Message}";
            }
        }


        private void buttonCopy_Click(object sender, EventArgs e)
        {
            string rawData = textBoxInput.Text.Trim().Replace('.', ',');
            if (double.TryParse(textBoxInput.Text, out double inputVal))
            {
                RealNumber originalNumber = new RealNumber(inputVal);
                RealNumber copiedNumber = new RealNumber(originalNumber);

                double valueFromCopy = copiedNumber.Value;
                double normFromCopy = copiedNumber.Norm;

                labelResult.Text = $"Оригінал: {inputVal}\nКопія зчитана через Property: {valueFromCopy}\nНорма копії: {normFromCopy}";
            }
            else
            {
                labelResult.Text = "Помилка введення основного числа!";
            }
        }

        private void buttonSet_Click(object sender, EventArgs e)
        {
            string rawData = textBoxInput.Text.Trim().Replace('.', ',');
            if (double.TryParse(textBoxInput.Text, out double initialVal) && double.TryParse(textBoxInput2.Text, out double newVal))
            {
                RealNumber number = new RealNumber(initialVal);
                number.Value = newVal;
                labelResult.Text = $"Значення успішно змінено на {number.Value}. Нова норма: {number.Norm}";
            }
            else
            {
                labelResult.Text = "Заповніть обидва текстові поля коректними числами!";
            }
        }
        private void comboBoxOperation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxObjectType.SelectedItem == null) return;

            switch (comboBoxObjectType.SelectedItem.ToString())
            {
                case "Дійсне число": labelHint.Text = "Формат введення: -15,5"; break;
                case "Комплексне число": labelHint.Text = "Формат введення (дійсне уявне): 3+4i або 1-2i"; break;
                case "Вектор": labelHint.Text = "Формат введення (через пробіл): 1 2 3 4"; break;
                case "Матриця": labelHint.Text = "Формат введення (рядки через ';'): 1 2; 3 4"; break;
                case "Вектор комплексних чисел": labelHint.Text = "Формат введення (числа через кому): 3+4i, 1-2i, 5+12i"; break;
            }
        }
        private void buttonProcessCluster_Click_1(object sender, EventArgs e)
        {
            if (mathCluster.Count == 0 && !File.Exists(dataFilePath))
            {
                labelResult.Text = "Кластер порожній! Додайте спочатку кілька об'єктів.";
                return;
            }

            string report = "Результати пізнього зв'язування\n";

            for (int i = 0; i < mathCluster.Count; i++)
            {
                RealNumber obj = mathCluster[i];
                double norm = obj.Norm;
                string realClassName = obj.GetType().Name;
                report += $"Об'єкт {i + 1} ({realClassName}): {obj} -> Норма = {norm:F3}\n";
            }

            if (File.Exists(dataFilePath))
            {
                ComplexVector loadedVector = new ComplexVector();
                loadedVector.LoadFromFile(dataFilePath);
                report += $"Завантажено з файлу: {loadedVector} -> Норма першого: {(loadedVector.Count > 0 ? loadedVector[0].Norm.ToString("F3") : "0")}\n";
            }

            labelResult.Text = report;
        }


        private void buttonAddToCluster_Click_1(object sender, EventArgs e)
        {
            try
            {
                string rawData = textBoxInput.Text.Trim().Replace('.', ',');
                if (comboBoxObjectType.SelectedItem == null) return;
                string selectedType = comboBoxObjectType.SelectedItem.ToString();

                if (selectedType == "Вектор комплексних чисел")
                {
                    string[] tokenNumbers = rawData.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                    if (tokenNumbers.Length == 0)
                        throw new FormatException("Вектор не містить елементів або формат неправильний (використовуйте ';' як роздільник)");
                    ComplexNumber[] complexArray = new ComplexNumber[tokenNumbers.Length];
                    for (int i = 0; i < tokenNumbers.Length; i++)
                    {
                        complexArray[i] = ComplexNumber.ParseComplex(tokenNumbers[i].Trim());
                    }
                    ComplexVector compVector = new ComplexVector(complexArray);
                    ComplexNumber maxCompNum = compVector.GetMaxIterator();
                    mathCluster.Add(compVector);
                    listBoxCluster.Items.Add($"[Вектор КЧ] {compVector}");
                    labelResult.Text = $"[Розраховано через Ітератор]\nСтворено вектор: {compVector}\nЕлемент з макс. модулем: {maxCompNum} (Модуль = {maxCompNum.Norm:F4})";

                    compVector.SaveToFile(dataFilePath);

                    textBoxInput.Clear();
                    return;
                }

                RealNumber newObject = null;
                switch (selectedType)
                {
                    case "Дійсне число": newObject = RealNumber.Parse(rawData); break;
                    case "Комплексне число": newObject = ComplexNumber.ParseComplex(rawData); break;
                    case "Вектор": newObject = Vec.ParseVector(rawData); break;
                    case "Матриця": newObject = Matrix.ParseMatrix(rawData); break;
                }

                if (newObject != null)
                {
                    mathCluster.Add(newObject);
                    listBoxCluster.Items.Add($"[{selectedType}] {newObject}");
                    textBoxInput.Clear();
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Помилка формату введення:\n{ex.Message}", "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Помилка! Формат введення даних для обраного типу!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBoxInput.Clear();
            textBoxInput2.Clear();

            comboBoxObjectType.SelectedIndex = -1;
            comboBoxOperation.SelectedIndex = -1;

            labelResult.Text = "Результат:";
            if (labelHint != null)
            {
                labelHint.Text = "Формат введення:";
            }

            listBoxCluster.Items.Clear();
            mathCluster.Clear();
            if (File.Exists(dataFilePath))
            {
                try { File.Delete(dataFilePath); } catch { }
            }

            textBoxInput.Focus();
        }

        private void buttonSaveToFile_Click(object sender, EventArgs e)
        {
            try
            {
                ComplexVector complexVector = null;
                foreach (var obj in mathCluster)
                {
                    if (obj is ComplexVector || obj.GetType().Name == "ComplexVector")
                    {
                        complexVector = (ComplexVector)obj;
                        break;
                    }
                }

                if (complexVector != null)
                {
                    complexVector.SaveToFile(dataFilePath);
                    MessageBox.Show($"Дані комплексного вектора успішно збережено у файл:\n{dataFilePath}",
                                    "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("У кластері не знайдено об'єкта типу 'ComplexVector' для збереження.",
                                    "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні у файл: {ex.Message}",
                                "Критична помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonLoadFromFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (!System.IO.File.Exists(dataFilePath))
                {
                    MessageBox.Show("Файл із даними ще не створено (відсутній на диску).",
                                    "Помилка читання", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ComplexVector loadedVector = new ComplexVector();
                loadedVector.LoadFromFile(dataFilePath);
                mathCluster.Add(loadedVector);
                listBoxCluster.Items.Add(loadedVector.ToString());

                MessageBox.Show("Дані комплексного вектора успішно зчитано з файлу та додано до кластера!",
                                "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при зчитуванні з файлу: {ex.Message}",
                                "Критична помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
        
            Application.Exit();
        }
    
    }
}