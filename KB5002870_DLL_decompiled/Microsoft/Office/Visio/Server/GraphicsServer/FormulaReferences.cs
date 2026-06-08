using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class FormulaReferences : Dictionary<string, PTGFormula>
{
	internal void Add(string key, string ptgFormula)
	{
		PTGFormula value = new PTGFormula(ptgFormula, isRef: true);
		Add(key, value);
	}

	internal void Reset()
	{
		foreach (PTGFormula value in base.Values)
		{
			value.Reset();
		}
	}
}
