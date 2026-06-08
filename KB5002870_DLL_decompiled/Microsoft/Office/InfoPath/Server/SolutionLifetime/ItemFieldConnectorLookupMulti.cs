using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorLookupMulti : ItemFieldConnector
{
	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		object value = listItem.GetValue(fieldInformation);
		List<string> list;
		if (value == null)
		{
			list = new List<string>();
		}
		else
		{
			SPFieldLookupValueCollection val = (SPFieldLookupValueCollection)((value is SPFieldLookupValueCollection) ? value : null);
			if (val == null)
			{
				val = new SPFieldLookupValueCollection(value.ToString());
			}
			list = new List<string>();
			foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)val)
			{
				string text = item.LookupId.ToString(CultureInfo.InvariantCulture);
				list.Add(text);
				list.Add(item.LookupValue);
				ItemFieldConnectorLookup.EnsureAuxDomValue(context.Document, fieldInformation, text, item.LookupValue);
			}
		}
		ULS.ShipAssertTag(1831955052u, ULSCat.msoulscat_formservices_runtime_dataconnections, list.Count % 2 == 0, "Lookup multi field should have pairs of (id, value). Found one with odd number of pieces {0}. Field {1}", list.Count, fieldInformation.FieldInternalName);
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		for (int i = 0; i < list.Count; i++)
		{
			if (i % 2 == 0)
			{
				resultWriter.WriteElementString("Value", list[i]);
			}
		}
		resultWriter.WriteEndElement();
	}

	internal override string GetValueByFieldInformation(Document document, ListField fieldInformation, XPathNavigator parentNode)
	{
		if (parentNode != null)
		{
			XPathNavigator nodeByField = fieldInformation.GetNodeByField(parentNode);
			if (nodeByField != null)
			{
				SPFieldLookupValueCollection val = ComputeStringValue(nodeByField);
				if (((List<SPFieldLookupValue>)(object)val).Count == 0)
				{
					return string.Empty;
				}
				return ((object)val).ToString();
			}
		}
		return null;
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		if (IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			SPFieldLookupValueCollection val = ComputeStringValue(node);
			if (((List<SPFieldLookupValue>)(object)val).Count == 0)
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = null;
			}
			else
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = val;
			}
		}
	}

	private static SPFieldLookupValueCollection ComputeStringValue(XPathNavigator node)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		XPathNodeIterator xPathNodeIterator = node.Select("*[local-name()='Value']");
		SPFieldLookupValueCollection val = new SPFieldLookupValueCollection();
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			if (int.TryParse(item.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				((List<SPFieldLookupValue>)(object)val).Add(new SPFieldLookupValue(result, string.Empty));
			}
		}
		return val;
	}

	internal override bool CanUseInQuery()
	{
		return false;
	}

	internal override bool CanUseInInputP2P()
	{
		return false;
	}
}
