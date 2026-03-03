using System.Windows;

namespace EchelonX
{
    internal class MatrixToREF
    {
        private const int _notFound = -1;

        private List<(int row, int col)> _pivotPositions = new List<(int row, int col)>();
        private double[,] matrix;
        public MatrixToREF(double[,] originalMatrix)
        {
            matrix = UtilityClass.CloneMatrix(originalMatrix);
        }
        public List<MatrixState> GetMatrixInRef(out List<(int row, int col)> pivotPositions)
        {
            pivotPositions = _pivotPositions;

            int currentrow = 0, currentcol = 0;
            List<MatrixState> matrixStates = new List<MatrixState>();

            MatrixState initialState = new MatrixState
            {
                State = UtilityClass.CloneMatrix(matrix),
                DescriptionOfTransformation = "Initial Matrix" + Environment.NewLine,
                IsInitialState = true,
                IsMatrixInRefState = false,
            };

            matrixStates.Add(initialState);

            while (currentrow < matrix.GetLength(0) && currentcol < matrix.GetLength(1) - 1)
            {
                //Determine the left most non zero Column
                int leftMostCol = GetLeftmostNonZeroColumn(matrix, currentrow, currentcol);
                if (leftMostCol < 0)
                {
                    break;
                }

                //determine the top of the left most column
                (int rowOfTop, int colOfTop) = DetermineTheTop(matrix, currentrow, leftMostCol);
                if (rowOfTop == _notFound || colOfTop == _notFound)
                {
                    throw new InvalidOperationException("Illogical Output From DetermineTheTop() Method");
                }

                //row switch
                if (rowOfTop != currentrow)
                {
                    MatrixState switchState = new MatrixState();
                    switchState.DescriptionOfTransformation = WriteLMNZC(leftMostCol) + Environment.NewLine;
                    switchState.DescriptionOfTransformation += WriteRowSwitch(rowOfTop, currentrow) + Environment.NewLine;
                    switchState.IsInitialState = false;
                    switchState.IsMatrixInRefState = false;

                    matrix = RowSwitch(matrix, rowOfTop, currentrow);
                    rowOfTop = currentrow;
                    colOfTop = currentcol;

                    switchState.State = UtilityClass.CloneMatrix(matrix);
                    matrixStates.Add(switchState);

                }

                _pivotPositions.Add((rowOfTop, colOfTop));
                matrix = MatrixAfterRowReduction(matrix, rowOfTop, colOfTop, out List<double> listOfFactors, out List<int> listOfRowIndexex);

                if (listOfFactors.Count > 0)
                {
                    MatrixState reductionState = new MatrixState();

                    reductionState.DescriptionOfTransformation = WriteLMNZC(leftMostCol) + Environment.NewLine;
                    reductionState.DescriptionOfTransformation += WriteRowReductionInfo(listOfFactors, rowOfTop, listOfRowIndexex) + Environment.NewLine;
                    reductionState.IsInitialState = false;
                    reductionState.IsMatrixInRefState = false;
                    reductionState.State = UtilityClass.CloneMatrix(matrix);
                    matrixStates.Add(reductionState);
                }

                pivotPositions = _pivotPositions;

                currentrow++; currentcol++;
            }

            //normilize the lást state of the matrix to have a correct ref implementaion
            double[,] matrixInRef = RefNormalization(matrix);

            MatrixState lastState = new MatrixState
            {
                DescriptionOfTransformation = "Normalized to REF" + Environment.NewLine,
                IsInitialState = false,
                IsMatrixInRefState = true,
                State = UtilityClass.CloneMatrix(matrixInRef)
            };

            matrixStates.Add(lastState);

            return matrixStates;
        }
        public string GetSolution(double[,] matrixInRef)
        {
            LinearSystemSolver solver = new LinearSystemSolver(matrixInRef,_pivotPositions);
            double[] solution = solver.SolvingMatrixInRef(matrixInRef,out string text);

            return text;
        }

        #region write function

        //LMNZC==Left Most Non Zero Column
        private static string WriteLMNZC(int leftmostnonzerocolumn)
        {
            string change = $"the lefmost nonzero column is: {leftmostnonzerocolumn}" + Environment.NewLine;
            return change;
        }

        private static string WriteRowSwitch(int FirstRow, int SecondRow)
        {
            string change = "";
            change += "R" + FirstRow + " <--> R" + SecondRow;
            return change;
        }

        private static string WriteRowReductionInfo(List<double> listOfFactors, int mainRow, List<int> listOfOtherRows)
        {
            string change = "";

            for (int i = 0; i < listOfFactors.Count; i++)
            {
                change += listOfFactors[i] + "R" + mainRow + " + R" + listOfOtherRows[i] + "--> new R" + mainRow + Environment.NewLine;
            }

            return change;
        }
        #endregion

        #region REF Functions
        private int GetLeftmostNonZeroColumn(double[,] matrix, int currentRow, int currentColumn)
        {
            for (int j = currentColumn; j < matrix.GetLength(1) - 1; j++)
            {
                for (int i = currentRow; i < matrix.GetLength(0); i++)
                {
                    if (UtilityClass.IsNonZero(matrix[i,j]))
                    {
                        return j;
                    }
                }
            }
            return _notFound;
        }
        private (int row, int col) DetermineTheTop(double[,] matrix, int currentrow, int colNumber)
        {
            for (int i = currentrow; i < matrix.GetLength(0); i++)
            {
                if (matrix[i, colNumber] != 0)
                {
                    return (i, colNumber);
                }
            }
            return (_notFound, _notFound);
        }

        //RowSwitch(matrix,5,2) swicth 5 with 2
        private double[,] RowSwitch(double[,] matrix, int indexOftheNonzeroTop, int indexOfTop)
        {
            for (int i = 0; i < matrix.GetLength(1); i++)
            {
                double temp = matrix[indexOftheNonzeroTop, i];
                matrix[indexOftheNonzeroTop, i] = matrix[indexOfTop, i];
                matrix[indexOfTop, i] = temp;
            }
            return matrix;
        }
        private double[,] MatrixAfterRowReduction(double[,] matrix, int rowOfTop, int colOfTop, out List<double> factors, out List<int> otherRowIndexs)
        {
            List<int> rowIndexes = GetRowIndexesOfNonZeroEntriesBelowPivotPosition(matrix, rowOfTop, colOfTop);
            otherRowIndexs = rowIndexes;

            factors = new List<double>();

            for (int i = 0; i < rowIndexes.Count; i++)
            {
                int rowIndex = rowIndexes[i];
                
                double scallingFactor = - (matrix[rowIndex, colOfTop] / matrix[rowOfTop, colOfTop]);

                factors.Add(scallingFactor);
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[rowIndex, j] = (scallingFactor * matrix[rowOfTop, j]) + matrix[rowIndex, j];
                }
            }
            return matrix;
        }
        private List<int> GetRowIndexesOfNonZeroEntriesBelowPivotPosition(double[,] matrix, int rowOfTop, int colOfTop)
        {
            List<int> rowIndexes = new List<int>();

            for (int i = rowOfTop + 1; i < matrix.GetLength(0); i++)
            {
                if (matrix[i, colOfTop] != 0)
                {
                    rowIndexes.Add(i);
                }
            }
            return rowIndexes;
        }
        private double[,] RefNormalization(double[,] matrix)
        {
            foreach (var pivotPosition in _pivotPositions)
            {
                double valueOfPivotPosition = matrix[pivotPosition.row, pivotPosition.col];
                double reverse = 1 / valueOfPivotPosition;

                for (int j = pivotPosition.col; j < matrix.GetLength(1); j++)
                {
                    matrix[pivotPosition.row, j] = matrix[pivotPosition.row, j] * reverse;
                }
            }
            return matrix;
        }
        #endregion
    }
}

