using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorChoiceMulti : ItemFieldConnector
{
	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		object value = listItem.GetValue(fieldInformation);
		SPFieldMultiChoiceValue val = (SPFieldMultiChoiceValue)((value is SPFieldMultiChoiceValue) ? value : null);
		if (value == null)
		{
			val = new SPFieldMultiChoiceValue();
		}
		else if (val == null)
		{
			string text = value.ToString();
			val = new SPFieldMultiChoiceValue(text);
		}
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		for (int i = 0; i < val.Count; i++)
		{
			resultWriter.WriteElementString("Value", val[i]);
		}
		resultWriter.WriteEndElement();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (!IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			return;
		}
		SPFieldMultiChoiceValue val = new SPFieldMultiChoiceValue();
		XPathNodeIterator xPathNodeIterator = node.Select("*[local-name()='Value']");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			val.Add(item.Value);
		}
		string text = ((object)val).ToString();
		if (string.IsNullOrEmpty(text))
		{
			((SPItem)listItem)[fieldInformation.FieldInternalName] = null;
		}
		else
		{
			((SPItem)listItem)[fieldInformation.FieldInternalName] = text;
		}
	}

	internal override bool CanUseInQuery()
	{
		return false;
	}

	internal override bool CanUseInInputP2P()
	{
		return false;
	}

	internal override bool CanUseInOutputP2P()
	{
		return false;
	}
}
