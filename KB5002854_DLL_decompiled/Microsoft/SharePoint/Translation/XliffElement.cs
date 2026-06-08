using System.Xml;

namespace Microsoft.SharePoint.Translation;

internal abstract class XliffElement
{
	internal const string HtmlDataTypeXml = "html";

	internal const string PlainTextDataTypeXml = "plaintext";

	internal abstract void Deserialize(XmlNode node, XmlNamespaceManager nsmgr);

	internal abstract void Serialize(XmlWriter writer, XliffElement parent);

	internal abstract void EnsureValidForExport();

	internal abstract bool IsImportable();

	internal static string GetDataTypeXmlFromEnum(XliffDataType dataType)
	{
		return dataType switch
		{
			XliffDataType.Html => "html", 
			XliffDataType.PlainText => "plaintext", 
			_ => string.Empty, 
		};
	}

	internal static XliffDataType GetDataTypeEnumFromXml(string dataType)
	{
		if (string.IsNullOrWhiteSpace(dataType))
		{
			return XliffDataType.None;
		}
		return dataType switch
		{
			"html" => XliffDataType.Html, 
			"plaintext" => XliffDataType.PlainText, 
			_ => XliffDataType.Unknown, 
		};
	}
}
