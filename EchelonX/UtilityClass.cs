using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EchelonX
{
    public static class UtilityClass
    {
        private const double EPSILON = 1e-10;
        public static double[,] CloneMatrix(double[,] matrix)
        {
            if (matrix == null)
            {
                throw new ArgumentNullException(nameof(matrix));
            }

            return (double[,])matrix.Clone();
        }
        public static bool IsNonZero(double value) => Math.Abs(value) > EPSILON;
        public static void CreatMatrixGrid(int rowNumber,int columnNumber,Grid gridName,bool includeSelectionColumn = false,RoutedEventHandler? checkedHandler = null, RoutedEventHandler? uncheckedHandler = null)
        {
            Grid grid = gridName;

            // Add first column for checkboxes if needed
            if (includeSelectionColumn)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            }

            // Add rows
            for (int i = 0; i < rowNumber; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition
                {
                    Height = new GridLength(70)
                });
            }

            // Add main columns for matrix values
            for (int j = 0; j < columnNumber - 1; j++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(150)
                });
            }

            // Add separator column
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });

            // Add result column
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });

            // Add row label column if checkboxes are included
            if (includeSelectionColumn)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            }

            // Calculate column offset based on whether checkboxes exist
            int columnOffset = includeSelectionColumn ? 1 : 0;

            // Add vertical border line
            for (int i = 0; i < rowNumber; i++)
            {
                var borderLine = new Border
                {
                    Background = Brushes.Black,
                    Width = 2,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Stretch
                };

                Grid.SetRow(borderLine, i);
                Grid.SetColumn(borderLine, columnNumber - 1 + columnOffset);
                grid.Children.Add(borderLine);
            }

            // Add selection checkboxes if enabled
            if (includeSelectionColumn)
            {
                for (int i = 0; i < rowNumber; i++)
                {
                    var selectionCheckBox = new CheckBox
                    {
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        FontSize = 12,
                        Margin = new Thickness(2),
                        Padding = new Thickness(2),
                        Tag = i,
                    };

                    // Attach event handlers if provided
                    if (checkedHandler != null)
                        selectionCheckBox.Checked += checkedHandler;

                    if (uncheckedHandler != null)
                        selectionCheckBox.Unchecked += uncheckedHandler;

                    Grid.SetRow(selectionCheckBox, i);
                    Grid.SetColumn(selectionCheckBox, 0);
                    grid.Children.Add(selectionCheckBox);
                }
            }

            // Add matrix value textboxes
            for (int i = 0; i < rowNumber; i++)
            {
                for (int j = 0; j < columnNumber - 1; j++)
                {
                    var valueTextBox = new TextBox
                    {
                        TextAlignment = TextAlignment.Center,
                        FontSize = 18,
                        FontWeight = FontWeights.Bold,
                        VerticalContentAlignment = VerticalAlignment.Center,
                        Height = 50,
                        Margin = new Thickness(2),
                        Padding = new Thickness(2)
                    };

                    Grid.SetRow(valueTextBox, i);
                    Grid.SetColumn(valueTextBox, j + columnOffset);
                    grid.Children.Add(valueTextBox);
                }
            }

            // Add result column textboxes
            for (int i = 0; i < rowNumber; i++)
            {
                var valueTextBox = new TextBox
                {
                    TextAlignment = TextAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Height = 50,
                    FontSize = 18,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(2),
                    Padding = new Thickness(2)
                };

                Grid.SetRow(valueTextBox, i);
                Grid.SetColumn(valueTextBox, columnNumber + columnOffset);
                grid.Children.Add(valueTextBox);
            }

            // Add row index labels if checkboxes are included
            if (includeSelectionColumn)
            {
                for (int i = 0; i < rowNumber; i++)
                {
                    var rowIndexTextBlock = new TextBlock
                    {
                        Text = $"R{i}",
                        FontWeight = FontWeights.Bold,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        FontSize = 12,
                        Margin = new Thickness(2),
                        Padding = new Thickness(2),
                    };

                    Grid.SetRow(rowIndexTextBlock, i);
                    Grid.SetColumn(rowIndexTextBlock, columnNumber + 1 + columnOffset);
                    grid.Children.Add(rowIndexTextBlock);
                }
            }
        }
        public static void FillMatrixGrid(Grid WantedGrid, double[,] matrix, bool isitSelfSolveGrid)
        {
            int columnNumber = matrix.GetLength(1);

            foreach (UIElement kind in WantedGrid.Children)
            {
                if (kind is TextBox tb)
                {
                    int row = Grid.GetRow(tb);
                    int column = Grid.GetColumn(tb);

                    int matrixColumn;

                    if (isitSelfSolveGrid)
                    {
                        if (column == 0)
                        {
                            continue;
                        }
                        if (column < columnNumber)
                        {
                            matrixColumn = column - 1;
                        }
                        else if (column == columnNumber + 1)
                        {
                            matrixColumn = columnNumber - 1;
                        }
                        else
                        {
                            continue;
                        }
                    }

                    else
                    {
                        if (column < columnNumber - 1)
                        {
                            matrixColumn = column;
                        }
                        else if (column == columnNumber)
                        {
                            matrixColumn = columnNumber - 1;
                        }
                        else
                        {
                            continue;
                        }
                    }

                    tb.IsReadOnly = true;
                    tb.Text = matrix[row, matrixColumn].ToString("F2");
                }
            }
        }
        public static bool TryParseFraction(string textBoxInput, out double result)
        {
            result = 0;

            if (string.IsNullOrWhiteSpace(textBoxInput))
            {
                return false;
            }

            if (textBoxInput.Contains("/"))
            {
                string[] numbers = textBoxInput.Split("/");

                if (numbers.Length != 2)
                {
                    return false;
                }

                if (!double.TryParse(numbers[0].Trim(), out double numerator))
                {
                    return false;
                }

                if (!double.TryParse(numbers[1].Trim(), out double denumerator) || denumerator == 0)
                {
                    return false;
                }

                result = numerator / denumerator;
                return true;
            }
            else
            {
                if (double.TryParse(textBoxInput, out double number))
                {
                    result = number;
                    return true;
                }
                else
                {
                    return false;

                }
            }
        }
        public static string Report(double[] solutions)
        {
            string text = "S:{(";
            foreach (double item in solutions)
            {
                text += item + "; ";
            }

            text = text.Substring(0, text.Length - 2);
            text = text + ")}";

            return text;
        }

    }
}
