using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace EchelonX
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private double[,] _originalMatrix = new double[0, 0];
        private double[,] _matrix = new double[0, 0];
        private double[,] _matrixInREF = new double[0, 0];
        private double[,] _matrixInRREF = new double[0, 0];

        private string _solutionText = string.Empty;

        private List<(int row, int col)> _pivotPositions = new List<(int row, int col)>();
        private List<MatrixState> _matrixStates = new List<MatrixState>();
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
        public string SolutionText
        {
            get => _solutionText;

            set
            {
                _solutionText = value;
                OnPropertyChanged(nameof(SolutionText));
            }
        }
        public void ConfirmInputsOfRowColumn(object sender, RoutedEventArgs e)
        {
            ClearGrid(OriginalMatrixGrid);
            ClearGrid(MatrixInREFGrid);
            ClearGrid(MatrixInRREFGrid);

            CollapseVisibilityOfOutputsSection();

            int rows = 0;
            int columns = 0;

            if (!int.TryParse(RowTextBox.Text, out int rowNumber) || !int.TryParse(ColumnTextBox.Text, out int columnNumber))
            {
                MessageBox.Show("Please Give A Valid Input for the RowNumber/ColumnNumber");
                return;
            }

            if (rowNumber < 1 || rowNumber > 20 || columnNumber < 1 || columnNumber > 20)
            {
                MessageBox.Show("Please Give A Valid Input for the RowNumber/ColNumber (<=25)");
                return;
            }

            rows = rowNumber;
            columns = columnNumber;

            _matrix = new double[rows, columns];

            confirmBtn.Visibility = Visibility.Visible;
            BorderOFUserInputsGrid.Visibility = Visibility.Visible;

            //Creat At Run Time The Three Grids (UserInputGridContainer,MatrixInREF Grid,MatrixInRREF Grid)
            UtilityClass.CreatMatrixGrid(rowNumber, columnNumber, OriginalMatrixGrid, false);
            UtilityClass.CreatMatrixGrid(rowNumber, columnNumber, MatrixInREFGrid, false);
            UtilityClass.CreatMatrixGrid(rowNumber, columnNumber, MatrixInRREFGrid, false);
        }
        public void ConfirmInputsOfMatrixValues(object sender, RoutedEventArgs e)
        {
            int columnIndex = _matrix.GetLength(1);

            foreach (UIElement kind in OriginalMatrixGrid.Children)
            {
                if (kind is TextBox tB)
                {
                    int row = Grid.GetRow(tB);
                    int col = Grid.GetColumn(tB);

                    int matrixCol;
                    if (col < columnIndex - 1)
                    {
                        matrixCol = Grid.GetColumn(tB);
                    }
                    else if (col == columnIndex)
                    {
                        matrixCol = columnIndex - 1;
                    }
                    else
                    {
                        continue;
                    }

                    if (!double.TryParse(tB.Text, out double value))
                    {
                        MessageBox.Show($"Please enter a Valid Input for the TextBox that is located in {row},{matrixCol}");
                        return;
                    }

                    _matrix[row, matrixCol] = value;
                }
            }

            MessageBox.Show("The Extraction of Inputs was succesfull!");
            _originalMatrix = UtilityClass.CloneMatrix(_matrix);

            CollapseVisibilityOfOutputsSection();
            CollapseVisibilityOfInputsSection(RowColStackPanel);

            OperationBtnsStackPanel.Visibility = Visibility.Visible;

            SolveInRef.IsEnabled = true;
            SolveInRref.IsEnabled = true;
            SelfSolveBtn.IsEnabled = true;

            SolveInRef.Visibility = Visibility.Visible;
            SolveInRref.Visibility = Visibility.Collapsed;
        }

        #region main Buttons
        public void SelfSolve(object sender, RoutedEventArgs e)
        {
            //Creat a window with the passing of the initiakMatrix as param
            var selfSolveWindow = new SelfSolveWindow(_originalMatrix)
            {
                Owner = this,
                Title = "Self Solve",
                WindowState = WindowState.Maximized,
                MinWidth = 300,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            selfSolveWindow.Show();
        }
        public void SolveToREFBtn(object sender, RoutedEventArgs e)
        {
            MatrixToREF solver = new MatrixToREF(_matrix);
            _matrixStates = solver.GetMatrixInRef(out List<(int row, int col)> pivotPositions);

            this._pivotPositions = pivotPositions;

            MatrixState lastMatrixState = _matrixStates.Last();
            _matrixInREF = lastMatrixState.State;

            BorderOfMatrixInREFGrid.Visibility = Visibility.Visible;
            DisplayTrans.Visibility = Visibility.Visible;
            MatrixInREFGrid.Visibility = Visibility.Visible;

            UtilityClass.FillMatrixGrid(MatrixInREFGrid, _matrixInREF, false);

            SolutionText = solver.GetSolution(_matrixInREF);

            SolveInRef.Visibility = Visibility.Collapsed;
            SolveInRref.Visibility = Visibility.Visible;
        }
        public void SolveToRREFBtn(object sender, RoutedEventArgs e)
        {
            REFToRREF rREFConverter = new REFToRREF(_matrixInREF, _pivotPositions);
            _matrixInRREF = rREFConverter.ConvertToRREF();

            UtilityClass.FillMatrixGrid(MatrixInRREFGrid, _matrixInRREF, false);

            REFToRREFArrow.Visibility = Visibility.Visible;
            BorderOfMatrixInRREFGrid.Visibility = Visibility.Visible;

            SolveInRref.IsEnabled = false;
        }
        public void Reset(object sender, RoutedEventArgs e)
        {
            OriginalMatrixGrid.Children.Clear();
            MatrixInREFGrid.Children.Clear();
            MatrixInRREFGrid.Children.Clear();

            RowTextBox.Text = string.Empty;
            ColumnTextBox.Text = string.Empty;
            SolutionText = string.Empty;

            RowColStackPanel.Visibility = Visibility.Visible;

            SelfSolveBtn.IsEnabled = false;
            SolveInRref.IsEnabled = false;

            SolveInRef.Visibility = Visibility.Visible;
            SolveInRref.Visibility = Visibility.Collapsed;

            CollapseVisibilityOfOutputsSection();
            CollapseVisibilityOfInputsSection(OperationBtnsStackPanel);
        }
        #endregion
        public void ShowHistory(object sender, RoutedEventArgs e)
        {
            var historyWindow = new HistoryWindow(_matrixStates, _matrix.GetLength(0), _matrix.GetLength(1))
            {
                Owner = this,
                MinWidth = 500,
                WindowState = WindowState.Maximized,
                Title = "Matrix States",
                WindowStartupLocation = WindowStartupLocation.CenterScreen

            };

            historyWindow.Show();
        }

        #region ToggleBtn
        public void DisplayTransformation(object sender, RoutedEventArgs e)
        {
            BorderOFUserInputsGrid.Visibility = Visibility.Visible;
            TransformationArrow.Visibility = Visibility.Visible;
            confirmBtn.Visibility = Visibility.Visible;

            DisplayTrans.Content = "Hide Transformation";

            SolveInRef.IsEnabled = false;
        }
        public void HideTransformation(object? sender, RoutedEventArgs? e)
        {
            CollapseVisibilityOfInputsSection(null);
            TransformationArrow.Visibility = Visibility.Collapsed;
            DisplayTrans.Content = "Display Transformation";
        }
        #endregion ToggleBtn

        #region Helpers
        public void CollapseVisibilityOfOutputsSection()
        {
            BorderOfMatrixInREFGrid.Visibility = Visibility.Collapsed;
            BorderOfMatrixInRREFGrid.Visibility = Visibility.Collapsed;

            DisplayTrans.Visibility = Visibility.Collapsed;
            TransformationArrow.Visibility = Visibility.Collapsed;
            REFToRREFArrow.Visibility = Visibility.Collapsed;

            DisplayTrans.IsChecked = false;
        }
        public void ClearGrid(Grid gridName)
        {
            gridName.Children.Clear();
            gridName.RowDefinitions.Clear();
            gridName.ColumnDefinitions.Clear();
        }
        public void CollapseVisibilityOfInputsSection(StackPanel? desiredStackPanel)
        {
            confirmBtn.Visibility = Visibility.Collapsed;
            BorderOFUserInputsGrid.Visibility = Visibility.Collapsed;

            if (desiredStackPanel != null)
            {
                desiredStackPanel.Visibility = Visibility.Collapsed;
            }
        }
        #endregion
    }
}