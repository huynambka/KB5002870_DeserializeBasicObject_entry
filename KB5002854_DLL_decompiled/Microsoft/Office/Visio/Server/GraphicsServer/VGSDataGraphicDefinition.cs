using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class VGSDataGraphicDefinition : VGSXmlParser
{
	private static string[] dataTypeNames = new string[3] { "DataGraphicDefs", "IconSetDef", "IconSetRule" };

	private static string[] iconSetDefFields = new string[1] { "DefID" };

	private static string[] iconSetRuleFields = new string[3] { "Name", "Formula", "Image" };

	private Dictionary<string, IconSetDef> iconSetDefs = new Dictionary<string, IconSetDef>();

	private IconSetDef currentIconSetDef;

	private IconSetRule currentIconSetRule;

	private string currentComplexDataName;

	internal static string[] DataTypeNames => dataTypeNames;

	internal static string[] IconSetDefFields => iconSetDefFields;

	internal static string[] IconSetRuleFields => iconSetRuleFields;

	internal Dictionary<string, IconSetDef> IconSetDefs => iconSetDefs;

	protected override void SetCurrentComplexDataName(string complexDataName)
	{
		if (complexDataName == DataTypeNames[0])
		{
			currentComplexDataName = DataTypeNames[0];
		}
		else if (complexDataName == DataTypeNames[1])
		{
			currentIconSetDef = new IconSetDef();
			currentComplexDataName = DataTypeNames[1];
		}
		else if (complexDataName == DataTypeNames[2])
		{
			currentIconSetRule = new IconSetRule();
			currentIconSetDef.IconSetRules.Add(currentIconSetRule);
			currentComplexDataName = DataTypeNames[2];
		}
	}

	protected override void SetAttributeValue(string attributeName, string attributeValue)
	{
		if (currentComplexDataName == DataTypeNames[1])
		{
			if (attributeName == IconSetDefFields[0])
			{
				currentIconSetDef.DefID = attributeValue;
				IconSetDefs.Add(currentIconSetDef.DefID, currentIconSetDef);
			}
		}
		else if (currentComplexDataName == DataTypeNames[2])
		{
			if (attributeName == IconSetRuleFields[0])
			{
				currentIconSetRule.Name = attributeValue;
			}
			else if (attributeName == IconSetRuleFields[1])
			{
				currentIconSetRule.Formula = attributeValue;
			}
			else if (attributeName == IconSetRuleFields[2])
			{
				currentIconSetRule.Image = attributeValue;
			}
		}
	}

	protected override void SetElementValue(string elementName, string elementValue)
	{
	}
}
