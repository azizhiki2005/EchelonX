namespace EchelonX
{
    internal class LinearSystemSolver
    {
        private const int _notFound = -1;
        private readonly double[,] _matrixInRef;
        private readonly List<(int row, int col)> _pivotPositions;
        public LinearSystemSolver(double[,] matrixInRef, List<(int row, int col)> pivotPositions)
        {
            _matrixInRef = UtilityClass.CloneMatrix(matrixInRef);
            _pivotPositions = new List<(int row,int col)>(pivotPositions);
        }
        public double[] SolvingMatrixInRef(double[,] matrixInRef, out string report)
        {
            report = string.Empty;
            if (!IsMatrixConsistante(matrixInRef, out string text))
            {
                report = "The Matrix is not Consistent (No Solutions) " + Environment.NewLine + text;
                return Array.Empty<double>();
            }

            if (!DoesMatrixHaveUniqueSolution(matrixInRef))
            {
                report = "The Matrix has Infinite Solutions!";
                return Array.Empty<double>();
            }
            // Unique solution
            double[] solution = GetSolutions(matrixInRef);
            report = UtilityClass.Report(solution);

            return solution;
        }
        private bool IsMatrixConsistante(double[,] matrixInRef, out string report)
        {
            report = string.Empty;

            if (_pivotPositions.Count == 0)
            {
                report = "This Matrix is fully Empty (no non zero row exist)";
                return false;
            }

            int rowIndexOfLastNonZeroRow = _pivotPositions.Last().row;

            int inconsistantRow = CheckForAnInconsistantRow(matrixInRef, rowIndexOfLastNonZeroRow);
            if (inconsistantRow != _notFound)
            {
                report = "Row: " + inconsistantRow + " is an inconsistante Row ";
                return false;
            }

            return true;
        }
        private int CheckForAnInconsistantRow(double[,] matrixInRef, int rowIndex)
        {
            int column = matrixInRef.GetLength(1) - 1;
            for (int i = rowIndex + 1; i < matrixInRef.GetLength(0); i++)
            {
                if (matrixInRef[i, column] != 0)
                {
                    return i;
                }
            }
            return _notFound;
        }
        private bool DoesMatrixHaveUniqueSolution(double[,] consistantMatrix)
        {
            int numberOfVars = consistantMatrix.GetLength(1) - 1;
            int numberOfNonZeroRows = _pivotPositions.Count;

            if (numberOfNonZeroRows == numberOfVars)
            {
                return true;
            }
            return false;
        }
        private double[] GetSolutions(double[,] matrix)
        {
            double[] vars = new double[matrix.GetLength(1) - 1];

            for (int i = matrix.GetLength(1) - 2; i >= 0; i--)
            {
                double result = matrix[i, matrix.GetLength(1) - 1];
                for (int j = 0; j < matrix.GetLength(1) - 1; j++)
                {
                    if (j != i)
                    {
                        result = result - (matrix[i, j] * vars[j]);
                    }
                }
                vars[i] = result;
            }
            return vars;
        }
    }
}
