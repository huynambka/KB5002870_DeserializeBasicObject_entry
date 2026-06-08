using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class Formulas
{
	private List<FormulaElement> formulaElements = new List<FormulaElement>();

	private List<Geometry> geometryElements = new List<Geometry>();

	public List<FormulaElement> FormulaElements
	{
		get
		{
			return formulaElements;
		}
		set
		{
			formulaElements = value;
		}
	}

	public List<Geometry> GeometryElements
	{
		get
		{
			return geometryElements;
		}
		set
		{
			geometryElements = value;
		}
	}

	public bool AddFormula(string shapeUniqueID, string attributeName, string formula)
	{
		FormulaElement item = new FormulaElement(shapeUniqueID, attributeName, formula);
		formulaElements.Add(item);
		return true;
	}

	public bool AddGeometry(Geometry geometry)
	{
		geometryElements.Add(geometry);
		return true;
	}
}
