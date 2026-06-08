using System.Xml.XPath;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class FormulaElement
{
	private string sheetName;

	private string attribute;

	private PTGFormula ptgFormula;

	internal string SheetName
	{
		get
		{
			return sheetName;
		}
		set
		{
			sheetName = value;
		}
	}

	internal string Attribute
	{
		get
		{
			return attribute;
		}
		set
		{
			attribute = value;
		}
	}

	internal PTGFormula PTGFormula
	{
		get
		{
			return ptgFormula;
		}
		set
		{
			ptgFormula = value;
		}
	}

	internal FormulaElement(string name, string attrib, string form)
	{
		sheetName = name;
		attribute = attrib;
		ptgFormula = new PTGFormula(form, isRef: false);
	}

	internal bool Evaluate(XPathNavigator shapeInfoNavigator, FormulaReferences formulaRefs, XAMLUpdater xamlUpdater, bool reset, ref VGSPage vgsPage)
	{
		if (ptgFormula == null)
		{
			return false;
		}
		if (reset)
		{
			ptgFormula.Reset();
		}
		bool flag = ptgFormula.Evaluate(shapeInfoNavigator, formulaRefs, ref vgsPage, xamlUpdater, allowErrTokenResult: false);
		if (flag && xamlUpdater != null)
		{
			flag = xamlUpdater.UpdateAttribute(attribute, 0, ptgFormula.EvaluatedFormula);
		}
		return flag;
	}
}
