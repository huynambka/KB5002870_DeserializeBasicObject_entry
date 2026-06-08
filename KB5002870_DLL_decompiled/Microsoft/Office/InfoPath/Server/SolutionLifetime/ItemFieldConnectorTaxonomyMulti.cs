using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorTaxonomyMulti : ItemFieldConnector
{
	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		object value = listItem.GetValue(fieldInformation);
		TaxonomyFieldValueCollection taxonomyFieldValueCollection = value as TaxonomyFieldValueCollection;
		if (value != null && taxonomyFieldValueCollection == null)
		{
			taxonomyFieldValueCollection = TaxonomyFieldControl.GetTaxonomyCollection(value.ToString());
		}
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		resultWriter.WriteStartElement(ItemFieldConnector.PartnerControlsNamespacePrefix, "Terms", ItemFieldConnector.PartnerControlsNamespace);
		if (taxonomyFieldValueCollection != null)
		{
			foreach (TaxonomyFieldValue item in taxonomyFieldValueCollection)
			{
				ItemFieldConnectorTaxonomy.WriteTermInfo(resultWriter, item);
			}
		}
		resultWriter.WriteEndElement();
		resultWriter.WriteEndElement();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		if (!IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			return;
		}
		TaxonomyField taxonomyField = ((SPItem)listItem).Fields.GetFieldByInternalName(fieldInformation.FieldInternalName) as TaxonomyField;
		TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection((SPField)(object)taxonomyField);
		string empty = string.Empty;
		XPathNodeIterator xPathNodeIterator = node.Select("*[local-name()='Terms']/*[local-name()='TermInfo']");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)taxonomyField);
			if (ItemFieldConnectorTaxonomy.SetTermInfo(item, taxonomyFieldValue))
			{
				taxonomyFieldValueCollection.Add(taxonomyFieldValue);
			}
		}
		empty = TaxonomyFieldControl.GetMultipleValueText(taxonomyFieldValueCollection);
		if (string.IsNullOrEmpty(empty))
		{
			((SPItem)listItem)[((SPItem)listItem).Fields[taxonomyField.TextField].InternalName] = null;
		}
		else
		{
			((SPItem)listItem)[((SPItem)listItem).Fields[taxonomyField.TextField].InternalName] = empty;
		}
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
