using EchelonX;
namespace Matrices
{
    internal class SelfSolveMatrix
    {
        private readonly double[,] _matrix;
        public SelfSolveMatrix(double[,] matrix)
        {
            _matrix = UtilityClass.CloneMatrix(matrix);
        }

        public double[,] GetMatrixAfterRowReplacement(int targetRow, double targetRowFactor, int sourceRow, double sourceRowFactor)
        {
            for (int j = 0; j < _matrix.GetLength(1); j++)
            {
                _matrix[targetRow, j] = _matrix[targetRow, j] * targetRowFactor + _matrix[sourceRow, j] * sourceRowFactor;
            }

            return _matrix;
        }

        public double[,] GetMatrixAfterRowSwitch(int rowNr1, int rowNr2)
        {
            double temp;
            for (int j = 0; j < _matrix.GetLength(1); j++)
            {
                temp = _matrix[rowNr1, j];
                _matrix[rowNr1, j] = _matrix[rowNr2, j];
                _matrix[rowNr2, j] = temp;
            }

            return _matrix;
        }

        public double[,] GetMatrixAfterRowScaling(int row, double scale)
        {
            for (int j = 0; j < _matrix.GetLength(1); j++)
            {
                _matrix[row, j] *= scale;
            }

            return _matrix;
        }
    }
}
