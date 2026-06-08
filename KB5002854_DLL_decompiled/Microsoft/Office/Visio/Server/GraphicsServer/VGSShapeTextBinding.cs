using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class VGSShapeTextBinding : VGSXmlParser
{
	public const string AttributeField = "Name";

	private static string[] dataTypeNames = new string[3] { "Page", "ShapeText", "TextRun" };

	private static string[] textRunFields = new string[6] { "Name", "Formula", "Format", "Color", "DataRefs", "DataRefsColor" };

	private string name;

	private SortedDictionary<string, ShapeText> shapeTexts = new SortedDictionary<string, ShapeText>();

	private ShapeText currentShapeText;

	private TextRun currentTextRun;

	private string currentComplexDataName;

	public static string[] DataTypeNames => dataTypeNames;

	public static string[] TextRunFields => textRunFields;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public SortedDictionary<string, ShapeText> ShapeTexts => shapeTexts;

	public ShapeText GetShapeText(string objectName)
	{
		return shapeTexts[objectName];
	}

	protected override void SetCurrentComplexDataName(string complexDataName)
	{
		if (complexDataName == dataTypeNames[0])
		{
			currentComplexDataName = dataTypeNames[0];
		}
		else if (complexDataName == dataTypeNames[1])
		{
			currentShapeText = new ShapeText();
			currentComplexDataName = dataTypeNames[1];
		}
		else if (complexDataName == dataTypeNames[2])
		{
			currentTextRun = new TextRun();
			currentComplexDataName = dataTypeNames[2];
		}
	}

	protected override void SetAttributeValue(string attributeName, string attributeValue)
	{
		if (currentComplexDataName == dataTypeNames[0])
		{
			if (attributeName == "Name")
			{
				Name = attributeValue;
			}
		}
		else if (currentComplexDataName == dataTypeNames[1])
		{
			if (attributeName == "Name")
			{
				currentShapeText.Name = attributeValue;
				ShapeTexts.Add(currentShapeText.Name, currentShapeText);
			}
		}
		else if (currentComplexDataName == dataTypeNames[2])
		{
			if (attributeName == textRunFields[0])
			{
				currentTextRun.TextBlockName = attributeValue;
				currentShapeText.TextRuns.Add(currentTextRun.TextBlockName, currentTextRun);
			}
			else if (attributeName == textRunFields[1])
			{
				currentTextRun.AddFormula(attributeValue);
			}
			else if (attributeName == textRunFields[2])
			{
				currentTextRun.Format = attributeValue;
			}
			else if (attributeName == textRunFields[3])
			{
				currentTextRun.AddColorFormula(attributeValue);
			}
			else if (attributeName == textRunFields[4])
			{
				currentTextRun.ParseTextShapeDataRefs(attributeValue);
			}
			else if (attributeName == textRunFields[5])
			{
				currentTextRun.ParseColorShapeDataRefs(attributeValue);
			}
		}
	}

	protected override void SetElementValue(string elementName, string elementValue)
	{
	}
}
