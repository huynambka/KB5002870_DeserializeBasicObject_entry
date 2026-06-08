using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class LineToCoord : GeometryCoord
{
	private string lineToX;

	private string lineToY;

	private char syntaxChar;

	private bool syntaxCharOnly;

	internal LineToCoord(string x, string y, char ch)
	{
		lineToX = x;
		if (x.Length > 0 && char.IsLetter(x[0]))
		{
			lineToX = lineToX.Substring(1);
		}
		lineToY = y;
		syntaxChar = ch;
	}

	internal LineToCoord(char ch)
	{
		syntaxChar = ch;
		syntaxCharOnly = true;
	}

	internal double XCoordAsDouble()
	{
		return GetCoordAsDouble(lineToX);
	}

	internal double YCoordAsDouble()
	{
		return GetCoordAsDouble(lineToY);
	}

	internal bool IsXCoordEqual(double value)
	{
		return IsCoordEqual(XCoordAsDouble(), value);
	}

	internal bool IsYCoordEqual(double value)
	{
		return IsCoordEqual(YCoordAsDouble(), value);
	}

	internal bool UpdateValue(string newValue, Geometry.GeomCoords geomCoord)
	{
		if (geomCoord == Geometry.GeomCoords.lineToX)
		{
			lineToX = newValue;
		}
		else
		{
			lineToY = newValue;
		}
		return true;
	}

	internal string GetXAMLString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = " ";
		if (syntaxCharOnly)
		{
			stringBuilder = stringBuilder.Append(syntaxChar);
		}
		else
		{
			stringBuilder = stringBuilder.Append(syntaxChar);
			stringBuilder = stringBuilder.Append(lineToX);
			stringBuilder = stringBuilder.Append(value);
			stringBuilder = stringBuilder.Append(lineToY);
		}
		return stringBuilder.ToString();
	}

	private static double GetCoordAsDouble(string valueAsString)
	{
		double result = 0.0;
		try
		{
			result = Convert.ToDouble(valueAsString, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		return result;
	}

	private static bool IsCoordEqual(double thisValue, double valueToCompare)
	{
		return ShapeSheetFunctions.IsFuzzyEqual(thisValue, valueToCompare);
	}
}
