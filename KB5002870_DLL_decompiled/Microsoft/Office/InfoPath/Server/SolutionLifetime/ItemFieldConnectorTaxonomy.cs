using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorTaxonomy : ItemFieldConnector
{
	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		object value = listItem.GetValue(fieldInformation);
		TaxonomyFieldValue taxonomyFieldValue = value as TaxonomyFieldValue;
		if (value != null && taxonomyFieldValue == null)
		{
			TaxonomyFieldValueCollection taxonomyCollection = TaxonomyFieldControl.GetTaxonomyCollection(value.ToString());
			using List<TaxonomyFieldValue>.Enumerator enumerator = taxonomyCollection.GetEnumerator();
			if (enumerator.MoveNext())
			{
				TaxonomyFieldValue current = enumerator.Current;
				taxonomyFieldValue = current;
			}
		}
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		resultWriter.WriteStartElement(ItemFieldConnector.PartnerControlsNamespacePrefix, "Terms", ItemFieldConnector.PartnerControlsNamespace);
		if (taxonomyFieldValue != null)
		{
			WriteTermInfo(resultWriter, taxonomyFieldValue);
		}
		resultWriter.WriteEndElement();
		resultWriter.WriteEndElement();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		if (IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			TaxonomyField taxonomyField = ((SPItem)listItem).Fields.GetFieldByInternalName(fieldInformation.FieldInternalName) as TaxonomyField;
			TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)taxonomyField);
			string text = string.Empty;
			XPathNavigator xPathNavigator = node.SelectSingleNode("*[local-name()='Terms']/*[local-name()='TermInfo']");
			if (xPathNavigator != null && SetTermInfo(xPathNavigator, taxonomyFieldValue))
			{
				text = taxonomyFieldValue.ToString();
			}
			if (string.IsNullOrEmpty(text))
			{
				((SPItem)listItem)[((SPItem)listItem).Fields[taxonomyField.TextField].InternalName] = null;
			}
			else
			{
				((SPItem)listItem)[((SPItem)listItem).Fields[taxonomyField.TextField].InternalName] = text;
			}
		}
	}

	internal static bool SetTermInfo(XPathNavigator termInfoValueNode, TaxonomyFieldValue taxonomyFieldValue)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		XPathNavigator xPathNavigator = termInfoValueNode.SelectSingleNode("*[local-name()='TermName']");
		if (xPathNavigator == null)
		{
			return false;
		}
		empty = xPathNavigator.Value;
		XPathNavigator xPathNavigator2 = termInfoValueNode.SelectSingleNode("*[local-name()='TermId']");
		if (xPathNavigator2 == null)
		{
			return false;
		}
		empty2 = xPathNavigator2.Value;
		if (string.IsNullOrEmpty(empty) || string.IsNullOrEmpty(empty2))
		{
			return false;
		}
		taxonomyFieldValue.Label = empty;
		taxonomyFieldValue.TermGuid = empty2;
		return true;
	}

	internal static void WriteTermInfo(XmlWriter resultWriter, TaxonomyFieldValue taxonomyFieldValue)
	{
		resultWriter.WriteStartElement(ItemFieldConnector.PartnerControlsNamespacePrefix, "TermInfo", ItemFieldConnector.PartnerControlsNamespace);
		resultWriter.WriteElementString(ItemFieldConnector.PartnerControlsNamespacePrefix, "TermName", ItemFieldConnector.PartnerControlsNamespace, taxonomyFieldValue.Label);
		resultWriter.WriteElementString(ItemFieldConnector.PartnerControlsNamespacePrefix, "TermId", ItemFieldConnector.PartnerControlsNamespace, taxonomyFieldValue.TermGuid);
		resultWriter.WriteEndElement();
	}

	internal override bool CanUseInQuery()
	{
		return false;
	}

	internal override bool CanUseInPTC()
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
