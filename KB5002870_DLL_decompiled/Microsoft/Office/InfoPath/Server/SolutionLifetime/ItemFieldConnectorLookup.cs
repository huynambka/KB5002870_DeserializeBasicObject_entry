using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorLookup : ItemFieldConnector
{
	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		base.WritePropertyFromItem(context, listItem, resultWriter, fieldInformation, itemFieldsNamespacePrefix, itemFieldsNamespace);
		WriteAuxDomValues(context.Document, listItem, fieldInformation);
	}

	internal override string GetValueByFieldInformation(Document document, ListField fieldInformation, XPathNavigator parentNode)
	{
		if (parentNode != null && !string.IsNullOrEmpty(fieldInformation.AuxDomName))
		{
			XPathNavigator nodeByField = fieldInformation.GetNodeByField(parentNode);
			if (nodeByField != null)
			{
				if (string.IsNullOrEmpty(nodeByField.Value))
				{
					return string.Empty;
				}
				if (!int.TryParse(nodeByField.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var _))
				{
					return null;
				}
				Microsoft.Office.InfoPath.Server.DocumentLifetime.DataObject dataObject = document.DataObjects[fieldInformation.AuxDomName];
				XPathNavigator xPathNavigator = dataObject.Xml.CreateNavigator();
				string xpath = string.Format(CultureInfo.InvariantCulture, "/dfs:myFields/dfs:dataFields/d:SharePointListItem_RW[d:ID='{0}']", new object[1] { nodeByField.Value });
				XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode(xpath, DataAdapterListDataProvider.AdapterNamespaceManager);
				if (xPathNavigator2 != null && xPathNavigator2.MoveToChild(fieldInformation.ShowFieldName, "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields"))
				{
					if (string.IsNullOrEmpty(xPathNavigator2.Value))
					{
						return string.Empty;
					}
					return xPathNavigator2.Value;
				}
			}
		}
		return null;
	}

	protected override string GetPropertyFromItemAsString(DataAdapterSharepointListQuery.ResultListItem listItem, ListField fieldInformation)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		object value = listItem.GetValue(fieldInformation);
		if (value == null)
		{
			return string.Empty;
		}
		SPFieldLookupValue val = new SPFieldLookupValue(value.ToString());
		return val.LookupId.ToString(CultureInfo.InvariantCulture);
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		base.SetPropertyFromXml(listItem, node, fieldInformation, document);
	}

	private static void WriteAuxDomValues(Document document, DataAdapterSharepointListQuery.ResultListItem listItem, ListField fieldInformation)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		object value = listItem.GetValue(fieldInformation);
		if (value != null)
		{
			SPFieldLookupValue val = new SPFieldLookupValue(value.ToString());
			string lookupIdValue = val.LookupId.ToString(CultureInfo.InvariantCulture);
			string lookupValue = val.LookupValue;
			EnsureAuxDomValue(document, fieldInformation, lookupIdValue, lookupValue);
		}
	}

	internal static void EnsureAuxDomValue(Document document, ListField fieldInformation, string lookupIdValue, string lookupShowFieldValue)
	{
		if (string.IsNullOrEmpty(fieldInformation.AuxDomName))
		{
			return;
		}
		Microsoft.Office.InfoPath.Server.DocumentLifetime.DataObject dataObjForLookup = document.DataObjects[fieldInformation.AuxDomName];
		using (new TemporaryChangeValue<bool>(value: false, dataObjForLookup.DelayQuerySupported, delegate(bool newValue)
		{
			dataObjForLookup.DelayQuerySupported = newValue;
		}))
		{
			XPathNavigator xPathNavigator = dataObjForLookup.Xml.CreateNavigator();
			string xpath = string.Format(CultureInfo.InvariantCulture, "/dfs:myFields/dfs:dataFields/d:SharePointListItem_RW[d:ID='{0}']", new object[1] { lookupIdValue });
			XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode(xpath, DataAdapterListDataProvider.AdapterNamespaceManager);
			if (xPathNavigator2 == null)
			{
				CreateNewItemRow(xPathNavigator, lookupIdValue, fieldInformation.ShowFieldName, lookupShowFieldValue);
			}
			else if (!xPathNavigator2.MoveToChild(fieldInformation.ShowFieldName, "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields"))
			{
				using (XmlWriter writer = xPathNavigator2.AppendChild())
				{
					WriteShowField(writer, fieldInformation.ShowFieldName, lookupShowFieldValue);
					return;
				}
			}
		}
	}

	private static void CreateNewItemRow(XPathNavigator xmlAuxDomDoc, string lookupIdValue, string lookupShowFieldName, string lookupShowFieldValue)
	{
		XPathNavigator xPathNavigator = xmlAuxDomDoc.SelectSingleNode("/dfs:myFields/dfs:dataFields", DataAdapterListDataProvider.AdapterNamespaceManager);
		using XmlWriter xmlWriter = xPathNavigator.AppendChild();
		xmlWriter.WriteStartElement("d", "SharePointListItem_RW", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
		xmlWriter.WriteStartElement("d", "ID", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
		xmlWriter.WriteValue(lookupIdValue);
		xmlWriter.WriteEndElement();
		WriteShowField(xmlWriter, lookupShowFieldName, lookupShowFieldValue);
		xmlWriter.WriteEndElement();
	}

	private static void WriteShowField(XmlWriter writer, string lookupShowFieldName, string lookupShowFieldValue)
	{
		writer.WriteStartElement("d", lookupShowFieldName, "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
		writer.WriteValue(lookupShowFieldValue);
		writer.WriteEndElement();
	}

	internal override bool CanUseInInputP2P()
	{
		return false;
	}
}
