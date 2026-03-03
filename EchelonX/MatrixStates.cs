using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EchelonX
{
    public class MatrixState
    {
        public double[,] State { get; set; }
        public string? DescriptionOfTransformation { get; set; }
        public int? TransformationNumber { get; set; }
        public bool IsInitialState {  get; set; }
        public bool IsMatrixInRefState {  get; set; }
    }
}
