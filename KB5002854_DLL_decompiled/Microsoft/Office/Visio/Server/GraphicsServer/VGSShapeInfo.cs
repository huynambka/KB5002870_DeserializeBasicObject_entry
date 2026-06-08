using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class VGSShapeInfo : VGSXmlParser
{
	public const string DefaultUnitsTextField = "DefaultUnitsText";

	public const string DefaultUnitsAngleField = "DefaultUnitsAngle";

	public const string DefaultUnitsDurationField = "DefaultUnitsDuration";

	public const string DefaultUnitsPageField = "DefaultUnitsPage";

	private PTGTypeUnitsFormatting defaultUnitsText;

	private PTGTypeUnitsFormatting defaultUnitsAngle;

	private PTGTypeUnitsFormatting defaultUnitsDuration;

	private PTGTypeUnitsFormatting defaultUnitsPage;

	public PTGTypeUnitsFormatting DefaultUnitsText => defaultUnitsText;

	public PTGTypeUnitsFormatting DefaultUnitsAngle => defaultUnitsAngle;

	public PTGTypeUnitsFormatting DefaultUnitsDuration => defaultUnitsDuration;

	public PTGTypeUnitsFormatting DefaultUnitsPage => defaultUnitsPage;

	public new void PopulateDataFromStream(Stream stream)
	{
		PopulateRootAttributeData(stream);
	}

	public new void PopulateData(string str)
	{
		PopulateRootAttributeData(str);
	}

	protected override void SetAttributeValue(string attributeName, string attributeValue)
	{
		switch (attributeName)
		{
		case "DefaultUnitsText":
			defaultUnitsText = (PTGTypeUnitsFormatting)Convert.ToInt32(attributeValue, CultureInfo.InvariantCulture);
			break;
		case "DefaultUnitsAngle":
			defaultUnitsAngle = (PTGTypeUnitsFormatting)Convert.ToInt32(attributeValue, CultureInfo.InvariantCulture);
			break;
		case "DefaultUnitsDuration":
			defaultUnitsDuration = (PTGTypeUnitsFormatting)Convert.ToInt32(attributeValue, CultureInfo.InvariantCulture);
			break;
		case "DefaultUnitsPage":
			defaultUnitsPage = (PTGTypeUnitsFormatting)Convert.ToInt32(attributeValue, CultureInfo.InvariantCulture);
			break;
		}
	}
}
