using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class SheetFormulas
{
	private Dictionary<string, Formulas> sheetFormulas = new Dictionary<string, Formulas>();

	public Dictionary<string, Formulas> SheetFormulaDictionary
	{
		get
		{
			return sheetFormulas;
		}
		set
		{
			sheetFormulas = value;
		}
	}

	public bool AddFormula(string shapeUniqueID, string attributeName, string formula)
	{
		Formulas value = null;
		if (!sheetFormulas.TryGetValue(shapeUniqueID, out value))
		{
			value = new Formulas();
			if (value != null)
			{
				value.AddFormula(shapeUniqueID, attributeName, formula);
				sheetFormulas.Add(shapeUniqueID, value);
			}
		}
		else
		{
			value?.AddFormula(shapeUniqueID, attributeName, formula);
		}
		return true;
	}

	public bool AddGeometry(string shapeUniqueID, Geometry geometry)
	{
		Formulas value = null;
		if (!sheetFormulas.TryGetValue(shapeUniqueID, out value))
		{
			value = new Formulas();
			if (value != null)
			{
				value.AddGeometry(geometry);
				sheetFormulas.Add(shapeUniqueID, value);
			}
		}
		else
		{
			value?.AddGeometry(geometry);
		}
		return true;
	}
}
