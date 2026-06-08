using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorCalculated : ItemFieldConnector
{
	internal const string c_strWSSSeparator = ";#";

	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		object value = listItem.GetValue(fieldInformation);
		string text;
		if (value == null)
		{
			text = string.Empty;
		}
		else
		{
			string text2 = value.ToString();
			int num = text2.IndexOf(";#", StringComparison.Ordinal);
			text = ((num < 0) ? text2 : text2.Substring(num + ";#".Length));
		}
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		if (!string.IsNullOrEmpty(text))
		{
			resultWriter.WriteString(text);
		}
		resultWriter.WriteEndElement();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
	}

	internal override bool CanUseInInputP2P()
	{
		return false;
	}
}
