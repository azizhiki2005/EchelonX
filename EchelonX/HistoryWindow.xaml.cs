using System.Windows;
using System.Windows.Controls;

namespace EchelonX
{
    public partial class HistoryWindow : Window
    {
        private List<MatrixState> _matrixStates;
        private int _matrixRow;
        private int _matrixCol;

        public HistoryWindow(List<MatrixState> statesOfMatrix, int rowOfMatrix, int colOfMatrix)
        {
            InitializeComponent();

            _matrixStates = statesOfMatrix;
            _matrixRow = rowOfMatrix;
            _matrixCol = colOfMatrix;

            HistoryItemControle.ItemsSource = _matrixStates;
            DataContext = this;
        }
        public void FillContent(object sender, RoutedEventArgs e)
        {
            ContentControl content = (ContentControl)sender;
            var state = content.DataContext as MatrixState;

            var grid = new Grid();
            UtilityClass.CreatMatrixGrid(_matrixRow, _matrixCol, grid,false);

            if (state == null)
            {
                return;
            }

            UtilityClass.FillMatrixGrid(grid, state.State,false);
            content.Content = grid;
        }
    }
}
