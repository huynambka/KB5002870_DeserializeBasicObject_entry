using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorUrl : ItemFieldConnector
{
	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		object value = listItem.GetValue(fieldInformation);
		string value2 = string.Empty;
		string value3 = string.Empty;
		if (value != null)
		{
			string text = value.ToString();
			SPFieldUrlValue val = new SPFieldUrlValue(text);
			if (val.Url != null)
			{
				value3 = val.Url;
			}
			if (val.Description != null)
			{
				value2 = val.Description;
			}
		}
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		resultWriter.WriteAttributeString("Description", value2);
		resultWriter.WriteValue(value3);
		resultWriter.WriteEndElement();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		//IL_0069: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (!IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			return;
		}
		string attribute = node.GetAttribute("Description", "");
		string value = node.Value;
		SPFieldUrlValue val = new SPFieldUrlValue();
		val.Url = value;
		val.Description = attribute;
		string text = ((object)val).ToString();
		if (string.IsNullOrEmpty(text))
		{
			((SPItem)listItem)[fieldInformation.FieldInternalName] = null;
			return;
		}
		try
		{
			((SPItem)listItem)[fieldInformation.FieldInternalName] = text;
		}
		catch (SPException ex)
		{
			SPException innerException = ex;
			throw new DataAdapterException(document.Solution.DataAdapters.MainSubmitAdapter, DataAdapterExceptionType.UserReadable, (Exception)(object)innerException, InfoPathResourceManager.Ids.UrlFieldInvalidValue);
		}
	}
}
