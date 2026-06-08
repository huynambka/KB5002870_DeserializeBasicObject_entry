using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class MatrixOfDoubles
{
	private double[][] _dataMatrix;

	private int _numRows;

	private int _numColumns;

	internal int NumRows => _numRows;

	internal int NumColumns => _numColumns;

	internal double this[int row, int col]
	{
		get
		{
			return _dataMatrix[row][col];
		}
		set
		{
			_dataMatrix[row][col] = value;
		}
	}

	internal MatrixOfDoubles()
	{
		_dataMatrix = null;
		_numRows = 0;
		_numColumns = 0;
	}

	internal MatrixOfDoubles(int numRows, int numColumns)
	{
		_numRows = numRows;
		_numColumns = numColumns;
		_dataMatrix = new double[_numRows][];
		for (int i = 0; i < _numRows; i++)
		{
			_dataMatrix[i] = new double[_numColumns];
		}
	}

	internal MatrixOfDoubles(MatrixOfDoubles that)
	{
		if (that.IsNull())
		{
			_dataMatrix = null;
			_numRows = 0;
			_numColumns = 0;
			return;
		}
		_numRows = that.NumRows;
		_dataMatrix = new double[_numRows][];
		_numColumns = that.NumColumns;
		for (int i = 0; i < _numRows; i++)
		{
			_dataMatrix[i] = new double[_numColumns];
			for (int j = 0; j < _numColumns; j++)
			{
				_dataMatrix[i][j] = that[i, j];
			}
		}
	}

	internal MatrixOfDoubles(List<List<double>> listOfLists)
	{
		if (listOfLists.Count == 0)
		{
			_dataMatrix = null;
			_numRows = 0;
			_numColumns = 0;
			return;
		}
		_numRows = listOfLists.Count;
		_dataMatrix = new double[_numRows][];
		for (int i = 0; i < _numRows; i++)
		{
			if (i == 0)
			{
				_numColumns = listOfLists[0].Count;
			}
			_dataMatrix[i] = new double[_numColumns];
			for (int j = 0; j < _numColumns; j++)
			{
				_dataMatrix[i][j] = listOfLists[i][j];
			}
		}
	}

	internal MatrixOfDoubles(double[][] doubleMatrix)
	{
		if (doubleMatrix == null || doubleMatrix.Length == 0)
		{
			_dataMatrix = null;
			_numRows = 0;
			_numColumns = 0;
			return;
		}
		_numRows = doubleMatrix.Length;
		_dataMatrix = new double[_numRows][];
		for (int i = 0; i < _numRows; i++)
		{
			if (i == 0)
			{
				_numColumns = doubleMatrix[0].Length;
			}
			_dataMatrix[i] = new double[_numColumns];
			for (int j = 0; j < _numColumns; j++)
			{
				_dataMatrix[i][j] = doubleMatrix[i][j];
			}
		}
	}

	internal bool IsNull()
	{
		if (_dataMatrix != null)
		{
			return _numRows == 0;
		}
		return true;
	}

	internal void SetToConstant(double value)
	{
		for (int i = 0; i < _numRows; i++)
		{
			_dataMatrix[i] = new double[_numColumns];
			for (int j = 0; j < _numColumns; j++)
			{
				_dataMatrix[i][j] = value;
			}
		}
	}

	internal MatrixOfDoubles Transpose()
	{
		int numColumns = _numColumns;
		int numRows = _numRows;
		double[][] array = new double[numColumns][];
		for (int i = 0; i < numColumns; i++)
		{
			array[i] = new double[numRows];
			for (int j = 0; j < numRows; j++)
			{
				array[i][j] = _dataMatrix[j][i];
			}
		}
		return new MatrixOfDoubles(array);
	}

	internal void ScalarDivide(double scalar)
	{
		ScalarMultiply(1.0 / scalar);
	}

	internal void ScalarMultiply(double scalar)
	{
		for (int i = 0; i < _numRows; i++)
		{
			for (int j = 0; j < _numColumns; j++)
			{
				_dataMatrix[i][j] *= scalar;
			}
		}
	}

	internal void ElementWiseAdd(MatrixOfDoubles that)
	{
		for (int i = 0; i < NumRows; i++)
		{
			for (int j = 0; j < NumColumns; j++)
			{
				_dataMatrix[i][j] += that[i, j];
			}
		}
	}

	internal double Determinant()
	{
		double swap = 0.0;
		MatrixOfDoubles matrixOfDoubles = LUDecompose(this, ref swap);
		for (int i = 0; i < _numRows; i++)
		{
			swap *= matrixOfDoubles[i, i];
		}
		return swap;
	}

	internal static MatrixOfDoubles Zeros(int numRows, int numColumns)
	{
		MatrixOfDoubles matrixOfDoubles = new MatrixOfDoubles(numRows, numColumns);
		matrixOfDoubles.SetToConstant(0.0);
		return matrixOfDoubles;
	}

	internal static MatrixOfDoubles Ones(int numRows, int numColumns)
	{
		MatrixOfDoubles matrixOfDoubles = new MatrixOfDoubles(numRows, numColumns);
		matrixOfDoubles.SetToConstant(1.0);
		return matrixOfDoubles;
	}

	internal static MatrixOfDoubles Identity(int dims)
	{
		MatrixOfDoubles matrixOfDoubles = Zeros(dims, dims);
		for (int i = 0; i < dims; i++)
		{
			matrixOfDoubles[i, i] = 1.0;
		}
		return matrixOfDoubles;
	}

	private static MatrixOfDoubles LUDecompose(MatrixOfDoubles dataMatrix, ref double swap)
	{
		int numRows = dataMatrix.NumRows;
		double[] array = new double[numRows];
		for (int i = 0; i < numRows; i++)
		{
			double num = 0.0;
			for (int j = 0; j < numRows; j++)
			{
				double num2 = Math.Abs(dataMatrix[i, j]);
				if (num2 > num)
				{
					num = num2;
				}
			}
			array[i] = 1.0 / num;
		}
		swap = 1.0;
		int num3 = 0;
		MatrixOfDoubles matrixOfDoubles = new MatrixOfDoubles(dataMatrix);
		for (int k = 0; k < numRows; k++)
		{
			for (int l = 0; l < k; l++)
			{
				double num4 = matrixOfDoubles[l, k];
				for (int m = 0; m < l; m++)
				{
					num4 -= matrixOfDoubles[l, m] * matrixOfDoubles[m, k];
				}
				matrixOfDoubles[l, k] = num4;
			}
			double num5 = 0.0;
			for (int n = k; n < numRows; n++)
			{
				double num6 = matrixOfDoubles[n, k];
				for (int num7 = 0; num7 < k; num7++)
				{
					num6 -= matrixOfDoubles[n, num7] * matrixOfDoubles[num7, k];
				}
				matrixOfDoubles[n, k] = num6;
				double num8 = array[n] * Math.Abs(num6);
				if (num8 >= num5)
				{
					num5 = num8;
					num3 = n;
				}
			}
			if (k != num3)
			{
				for (int num9 = 0; num9 < numRows; num9++)
				{
					double value = matrixOfDoubles[num3, num9];
					matrixOfDoubles[num3, num9] = matrixOfDoubles[k, num9];
					matrixOfDoubles[k, num9] = value;
				}
				array[num3] = array[k];
				swap *= -1.0;
			}
			if (matrixOfDoubles[k, k] == 0.0)
			{
				matrixOfDoubles[k, k] = double.Epsilon;
			}
			if (k != numRows - 1)
			{
				double num10 = 1.0 / matrixOfDoubles[k, k];
				for (int num11 = k + 1; num11 < numRows; num11++)
				{
					matrixOfDoubles[num11, k] *= num10;
				}
			}
		}
		return matrixOfDoubles;
	}
}
