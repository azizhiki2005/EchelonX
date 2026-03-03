namespace EchelonX
{
    class REFToRREF
    {
        private readonly double[,] matrix;
        private readonly List<(int row, int col)> pivotPositions;
        private const double EPSILON = 1e-10;

        public REFToRREF(double[,] matrixInREF, List<(int row, int col)> pivotPositions)
        {
            matrix = UtilityClass.CloneMatrix(matrixInREF);
            this.pivotPositions = pivotPositions;
        }

        public double[,] ConvertToRREF()
        {
            EliminateAbovePivots();
            return matrix;
        }

        private void EliminateAbovePivots()
        {
            foreach (var pivotPosition in pivotPositions)
            {
                EliminateAbovePivot(pivotPosition.row, pivotPosition.col);
            }
        }

        private void EliminateAbovePivot(int pivotRow, int pivotCol)
        {
            for (int row = 0; row < pivotRow; row++)
            {
                double entryValue = matrix[row, pivotCol];

                if (IsNonZero(entryValue))
                {
                    AddScaledRow(row, pivotRow, scalar: -entryValue);
                }
            }
        }

        private void AddScaledRow(int RN1, int RN2, double scalar)
        {
            for (int col = 0; col < matrix.GetLength(1); col++)
            {
                matrix[RN1, col] += scalar * matrix[RN2, col];
            }
        }

        private bool IsNonZero(double value) => Math.Abs(value) > EPSILON;
    }
}
