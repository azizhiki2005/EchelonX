using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Matrices;

namespace EchelonX
{
    public partial class SelfSolveWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private List<CheckBox> _selectedCheckBoxes = new List<CheckBox>();
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ElementaryRowOperation ChosenOperation;

        private SelfSolveMatrix solver;

        private double[,] workingMatrix;
        private int? _firstSelectedRowIndex;
        private int? _secondSelectedRowIndex;

        private double _multiplicator1;
        private double _multiplicator2;

        private CheckBox? _targetCB;
        private CheckBox? _sourceCB;

        public string _firstRow = "__";
        public string _secondRow = "__";
        public string _factoreN1 = "(Factor1)";
        public string _factoreN2 = "(Factor2)";
        public string FirstRow
        {
            get => _firstRow;
            set
            {
                _firstRow = value;
                OnPropertyChanged(nameof(FirstRow));
                OnPropertyChanged(nameof(OperationText));
                OnPropertyChanged(nameof(NewRowText));
                OnPropertyChanged(nameof(RowSwitchFirstText));
                OnPropertyChanged(nameof(RowScalingFirstText));
                OnPropertyChanged(nameof(RowScalingSecondText));
            }
        }
        public string SecondRow
        {
            get => _secondRow;
            set
            {
                _secondRow = value;
                OnPropertyChanged(nameof(SecondRow));
                OnPropertyChanged(nameof(OperationText));
                OnPropertyChanged(nameof(RowSwitchSecondText));

            }
        }
        public string FactorN1
        {
            get => _factoreN1;
            set
            {
                _factoreN1 = value;
                OnPropertyChanged(nameof(FactorN1));
                OnPropertyChanged(nameof(OperationText));
                OnPropertyChanged(nameof(RowScalingFirstText));
            }
        }
        public string FactorN2
        {
            get => _factoreN2;
            set
            {
                _factoreN2 = value;
                OnPropertyChanged(nameof(FactorN2));
                OnPropertyChanged(nameof(OperationText));
            }
        }
        public string OperationText
        {
            get
            {
                return $" {_factoreN1}*R{_firstRow} + {_factoreN2}*R{_secondRow}";
            }
        }
        public string NewRowText
        {
            get
            {
                return $"new R{_firstRow}";
            }
        }
        public string RowSwitchFirstText
        {
            get
            {
                return $" R{_firstRow}";
            }
        }
        public string RowSwitchSecondText
        {
            get
            {
                return $" R{_secondRow}";
            }
        }
        public string RowScalingFirstText
        {
            get
            {
                return $"R{_firstRow}*{_factoreN1}";
            }
        }
        public string RowScalingSecondText
        {
            get
            {
                return $" new R{_firstRow}";
            }
        }
        public enum ElementaryRowOperation
        {
            RowReplacemet,
            RowSwitching,
            RowScaling
        }
        public SelfSolveWindow(double[,] matrix)
        {
            InitializeComponent();
            workingMatrix = UtilityClass.CloneMatrix(matrix);

            solver = new SelfSolveMatrix(workingMatrix);

            this.DataContext = this;

            UtilityClass.CreatMatrixGrid(matrix.GetLength(0), matrix.GetLength(1), SelfSolveGrid, includeSelectionColumn: true, checkedHandler: CheckCB, uncheckedHandler: UncheckCB);
            UtilityClass.FillMatrixGrid(SelfSolveGrid, workingMatrix, true);
            FillComboBox();
        }
        public void FillComboBox()
        {
            RowElementaryOperationsComboBox.ItemsSource = Enum.GetValues(typeof(ElementaryRowOperation));
        }

        #region ToggleButton/CheckBox (SelfSolve/RowSelection)
        public void CheckCB(object sender, RoutedEventArgs e)
        {
            var checkBox = (CheckBox)sender;

            if (!_selectedCheckBoxes.Contains(checkBox))
            {
                _selectedCheckBoxes.Add(checkBox);
            }

            if (_selectedCheckBoxes.Count == 1)
            {
                UpdateTargetCB(checkBox);
                return;
            }
            else if (_selectedCheckBoxes.Count == 2)
            {
                //Row Scalling Case: Where we need just one Checked Box (Checking second one = switch old Checked CB <--> new Checked CB)
                if (ChosenOperation == ElementaryRowOperation.RowScaling)
                {
                    //Extract the Frist Checked ChecKBox 
                    CheckBox firstCheckedCB = _selectedCheckBoxes[0];

                    //UncheckCB() Gets Executed Automaticly (Remove the first (old,recently extracted) checkBox from the list) Uncheck it)
                    firstCheckedCB.IsChecked = false;
                    //Update the checked CB
                    UpdateTargetCB(checkBox);

                    return;
                }

                UpdateSourceCB(checkBox);

                //Disable Other CBs
                foreach (UIElement kind in SelfSolveGrid.Children)
                {
                    if (kind is CheckBox cB && !_selectedCheckBoxes.Contains(cB))
                    {
                        cB.IsEnabled = false;
                    }
                }
            }
        }
        public void UncheckCB(object sender, RoutedEventArgs e)
        {
            var uncheckedCB = (CheckBox)sender;
            _selectedCheckBoxes.Remove(uncheckedCB);

            if (_selectedCheckBoxes.Count < 2)
            {
                foreach (UIElement kind in SelfSolveGrid.Children)
                {
                    if (kind is CheckBox cB)
                    {
                        cB.IsEnabled = true;
                    }
                }
            }

            if (_sourceCB == uncheckedCB)
            {
                _sourceCB = null;
                _secondSelectedRowIndex = null;
                SecondRow = "__";
            }
            else if (_targetCB == uncheckedCB)
            {
                _targetCB = null;
                _firstSelectedRowIndex = null;
                FirstRow = "__";

            }
        }
        public void SetFactorsChecked(object sender, RoutedEventArgs e)
        {
            if (!UtilityClass.TryParseFraction(factor1TextBox.Text, out double firstFactor))
            {
                MessageBox.Show("Please Enter A valid Input For Factor1");
                return;
            }

            FactorN1 = factor1TextBox.Text;
            _multiplicator1 = firstFactor;

            if (ChosenOperation == ElementaryRowOperation.RowReplacemet)
            {
                if (!UtilityClass.TryParseFraction(factor2TextBox.Text, out double secondFactor))
                {
                    MessageBox.Show("Please Enter A valid Input For Factor2");
                    return;
                }

                FactorN2 = factor2TextBox.Text;
                _multiplicator2 = secondFactor;
            }

            //Disable write ability for the two TextBoxes
            factor1TextBox.IsReadOnly = true;
            factor2TextBox.IsReadOnly = true;
        }
        public void SetFactorsUnChecked(object sender, RoutedEventArgs e)
        {
            //Enable Write ability for The Two TextBoxes
            factor1TextBox.IsReadOnly = false;
            factor2TextBox.IsReadOnly = false;
        }

        #endregion
        public void RowElementaryOperationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems == null)
            {
                return;
            }

            RowElementaryOperationsStackPanel.HorizontalAlignment = HorizontalAlignment.Left;
            FactorsInputAndResetBtnStackPanel.Visibility = Visibility.Visible;

            var comboBox = (ComboBox)sender;
            ElementaryRowOperation selectedElemantaryRowOperation = (ElementaryRowOperation)comboBox.SelectedItem;
            switch (selectedElemantaryRowOperation)
            {
                case ElementaryRowOperation.RowReplacemet:

                    ResetBtn(null, null);
                    VsibilitySwitcher(ElementaryRowOperation.RowReplacemet, RowReplacementStackPanle, RowSwitchStackPanel, RowScalingStackPanle);
                    break;

                case ElementaryRowOperation.RowSwitching:

                    ResetBtn(null, null);
                    VsibilitySwitcher(ElementaryRowOperation.RowSwitching, RowSwitchStackPanel, RowReplacementStackPanle, RowScalingStackPanle);

                    break;

                case ElementaryRowOperation.RowScaling:

                    ResetBtn(null, null);
                    VsibilitySwitcher(ElementaryRowOperation.RowScaling, RowScalingStackPanle, RowSwitchStackPanel, RowReplacementStackPanle);

                    break;
            }
        }
        public void ResetBtn(object? sender, RoutedEventArgs? e)
        {
            SetFactors.IsChecked = false;
            factor1TextBox.IsReadOnly = false;
            factor2TextBox.IsReadOnly = false;

            factor1TextBox.Clear();
            factor2TextBox.Clear();

            FactorN1 = "(Factor1)";
            FactorN2 = "(Factor2)";

            foreach (UIElement kind in SelfSolveGrid.Children)
            {
                if (kind is CheckBox cB)
                {
                    cB.IsEnabled = true;
                    cB.IsChecked = false;
                }
            }
        }
        public void SelfSolveBtn(object sender, RoutedEventArgs e)
        {
            if ((SetFactors.IsChecked == false && ChosenOperation != ElementaryRowOperation.RowSwitching) || _firstSelectedRowIndex == null)
            {
                MessageBox.Show("Please Check the SetFactor Button TO confirm the factors");
                return;
            }

            switch (ChosenOperation)
            {
                case ElementaryRowOperation.RowReplacemet:

                    if (_secondSelectedRowIndex == null)
                    {
                        return;
                    }
                    workingMatrix = solver.GetMatrixAfterRowReplacement(_firstSelectedRowIndex.Value, _multiplicator1, _secondSelectedRowIndex.Value, _multiplicator2);
                    UtilityClass.FillMatrixGrid(SelfSolveGrid, workingMatrix, true);
                    ResetBtn(null, null);
                    break;

                case ElementaryRowOperation.RowSwitching:

                    if (_secondSelectedRowIndex == null)
                    {
                        return;
                    }
                    workingMatrix = solver.GetMatrixAfterRowSwitch(_firstSelectedRowIndex.Value, _secondSelectedRowIndex.Value);
                    UtilityClass.FillMatrixGrid(SelfSolveGrid, workingMatrix, true);
                    ResetBtn(null, null);
                    break;

                case ElementaryRowOperation.RowScaling:
                    workingMatrix = solver.GetMatrixAfterRowScaling(_firstSelectedRowIndex.Value, _multiplicator1);
                    UtilityClass.FillMatrixGrid(SelfSolveGrid, workingMatrix, true);
                    ResetBtn(null, null);
                    break;

            }

        }

        #region Helpers
        public void VsibilitySwitcher(ElementaryRowOperation chosenOperation, StackPanel stackPanelForChosenOperation, StackPanel secondStackPanel, StackPanel thirdStackPanel)
        {
            stackPanelForChosenOperation.Visibility = Visibility.Visible;
            secondStackPanel.Visibility = Visibility.Collapsed;
            thirdStackPanel.Visibility = Visibility.Collapsed;

            //Show Factor1 Inputs Field when RowSwitch option is not selected (We dont need Factors in Row Switching)
            bool showFactor1 = chosenOperation != ElementaryRowOperation.RowSwitching;
            //Show Factor2 Inputs Field when RowReplacemnt option is selected (We Only need Factor1 and Factor2 Inputs in Row Replacing)
            bool showFactor2 = chosenOperation == ElementaryRowOperation.RowReplacemet;

            SetVisibility(showFactor1, factor1TextBlock, factor1TextBox);
            SetVisibility(showFactor2, factor2TextBlock, factor2TextBox);

            SetFactors.Visibility = showFactor1 ? Visibility.Visible : Visibility.Collapsed;
            ChosenOperation = chosenOperation;
        }
        public void SetVisibility(bool isVisibil, TextBlock textBlock, TextBox textBox)
        {
            //Dynamic Visbility Switcher 
            var visibility = isVisibil ? Visibility.Visible : Visibility.Collapsed;
            textBlock.Visibility = visibility;
            textBox.Visibility = visibility;
        }
        public void UpdateTargetCB(CheckBox checkBox)
        {
            _targetCB = checkBox;

            if (!int.TryParse(checkBox.Tag.ToString(), out int value))
            {
                return;
            }

            _firstSelectedRowIndex = value;
            FirstRow = value.ToString();
        }
        public void UpdateSourceCB(CheckBox checkBox)
        {
            _sourceCB = checkBox;

            if (!int.TryParse(checkBox.Tag.ToString(), out int value))
            {
                return;
            }

            _secondSelectedRowIndex = value;
            SecondRow = value.ToString();
        }
        #endregion
    }
}
