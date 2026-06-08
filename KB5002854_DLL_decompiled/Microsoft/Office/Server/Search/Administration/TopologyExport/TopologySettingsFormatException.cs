using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public class TopologySettingsFormatException : FormatException
{
	internal TopologySettingsFormatException(string message)
		: base(message)
	{
	}

	internal static TopologySettingsFormatException MissingTag(string tagName, XmlNode node)
	{
		string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.TopologySettings_MissingXmlTag), new object[2] { tagName, node.Name });
		return new TopologySettingsFormatException(message);
	}
}
