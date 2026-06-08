using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class TextRun
{
	private const string DefaultCurrencySystemFormat = "{0:c}";

	private const string DefaultCurrencyFormatUnit = "{0:0.00} {1}";

	private const string DefaultCurrencyFormat = "{0:0.00}";

	private string textBlockName;

	private PTGFormula ptgFormula;

	private string format;

	private PTGFormula colorFormula;

	private string[] textShapeDataRefs;

	private string[] colorShapeDataRefs;

	internal string TextBlockName
	{
		get
		{
			return textBlockName;
		}
		set
		{
			textBlockName = value;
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

	internal string Format
	{
		get
		{
			return format;
		}
		set
		{
			format = value;
		}
	}

	internal PTGFormula ColorFormula
	{
		get
		{
			return colorFormula;
		}
		set
		{
			colorFormula = value;
		}
	}

	internal string[] TextShapeDataRefs => textShapeDataRefs;

	internal string[] ColorShapeDataRefs => colorShapeDataRefs;

	internal void ParseTextShapeDataRefs(string allRefs)
	{
		char[] separator = new char[1] { ';' };
		textShapeDataRefs = allRefs.Split(separator);
	}

	internal void ParseColorShapeDataRefs(string allRefs)
	{
		char[] separator = new char[1] { ';' };
		colorShapeDataRefs = allRefs.Split(separator);
	}

	internal void AddFormula(string formula)
	{
		ptgFormula = new PTGFormula(formula, isRef: false);
	}

	internal void AddColorFormula(string formula)
	{
		colorFormula = new PTGFormula(formula, isRef: false);
	}

	internal void Reset()
	{
		if (ptgFormula != null)
		{
			ptgFormula.Reset();
		}
		if (colorFormula != null)
		{
			colorFormula.Reset();
		}
	}

	internal bool Evaluate(XPathNavigator shapeInfoNavigator, PublishedDiagram publishedDiagram, XAMLUpdater xamlUpdater, string textSheetID, ref VGSPage vgsPage, Dictionary<string, int> shapeInfoChanged)
	{
		if (ptgFormula == null && colorFormula == null)
		{
			return false;
		}
		Reset();
		bool flag = false;
		bool flag2 = false;
		string newColor = "";
		if (colorFormula != null)
		{
			flag = DataInFormulaChanged(shapeInfoChanged, colorShapeDataRefs);
			if (flag && colorFormula.Evaluate(shapeInfoNavigator, null, ref vgsPage, xamlUpdater, allowErrTokenResult: false))
			{
				FormulaToken evaluatedFormula = colorFormula.EvaluatedFormula;
				if (evaluatedFormula != null)
				{
					newColor = evaluatedFormula.ToXAMLColor(publishedDiagram);
				}
			}
		}
		bool flag3 = true;
		string newValue = null;
		if (ptgFormula != null)
		{
			flag2 = DataInFormulaChanged(shapeInfoChanged, textShapeDataRefs);
			if (flag2)
			{
				flag3 = ptgFormula.Evaluate(shapeInfoNavigator, null, ref vgsPage, xamlUpdater, allowErrTokenResult: false);
				if (flag3 && xamlUpdater != null)
				{
					flag3 = false;
					FormulaToken evaluatedFormula2 = ptgFormula.EvaluatedFormula;
					if (evaluatedFormula2 != null)
					{
						VisioDataType visioTypeFromPtgType = FormulaToken.GetVisioTypeFromPtgType(evaluatedFormula2.TokenType);
						PTGTypeUnitsFormatting srcUnit = PTGTypeUnitsFormatting.ptgNumI;
						PTGTypeUnitsFormatting tokenType = (PTGTypeUnitsFormatting)evaluatedFormula2.TokenType;
						ServerAction serverAction;
						UnitLabel unitLabel;
						VisioCurrency curID;
						PTGTypeUnitsFormatting displayUnitType;
						int languageId;
						VisioCalendar calendarId;
						string text = DataFormatter.ParseFormatPictureElements(format, tokenType, out serverAction, out unitLabel, out curID, out displayUnitType, out languageId, out calendarId);
						if (FormulaToken.IsCurrency(evaluatedFormula2.TokenType))
						{
							if (curID == VisioCurrency.CYID_SYS)
							{
								curID = evaluatedFormula2.TokenCurrencyID;
							}
							VisioCurrency visioCurrency = publishedDiagram?.VGSApp.DefaultCurrencyID ?? VisioCurrency.CYID_SYS;
							if (curID == VisioCurrency.CYID_XXX)
							{
								text = "{0:0.00}";
							}
							else if (text.Equals("{0:c}") && curID != visioCurrency)
							{
								text = "{0:0.00} {1}";
							}
							switch (unitLabel)
							{
							case UnitLabel.ShortLowercase:
								unitLabel = UnitLabel.UniversalLowercase;
								break;
							case UnitLabel.ShortUppercase:
								unitLabel = UnitLabel.UniversalUppercase;
								break;
							}
						}
						newValue = DataFormatter.Format(publishedDiagram, evaluatedFormula2.TokenValue, visioTypeFromPtgType, text, srcUnit, displayUnitType, 1, evaluatedFormula2.Degree, languageId, calendarId, serverAction, unitLabel, curID);
					}
				}
			}
		}
		if (flag || flag2)
		{
			xamlUpdater.SetTextValue(textSheetID, newValue, newColor, TextBlockName);
		}
		return flag3;
	}

	private static bool DataInFormulaChanged(Dictionary<string, int> shapeInfoChanged, string[] shapeDataRefs)
	{
		bool result = false;
		if (shapeDataRefs == null || shapeDataRefs.Length == 0)
		{
			result = true;
		}
		else
		{
			foreach (string key in shapeDataRefs)
			{
				if (shapeInfoChanged.ContainsKey(key))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}
}
