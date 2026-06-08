using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorRichText : ItemFieldConnector
{
	internal override bool IsFieldTypeExpected(SPFieldCollection fields, ListField fieldInformation)
	{
		if (fields.ContainsField(fieldInformation.FieldInternalName))
		{
			SPField fieldByInternalName = fields.GetFieldByInternalName(fieldInformation.FieldInternalName);
			return IsCompatible(fieldInformation, fieldByInternalName);
		}
		return false;
	}

	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		bool appendOnly = fieldInformation.AppendOnly;
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		if (!appendOnly)
		{
			WriteValueNode(fieldInformation, resultWriter, listItem.GetValue(fieldInformation));
		}
		else
		{
			if (!context.Document.HostInformation.ListIsDisplayPage)
			{
				resultWriter.WriteElementString(string.Empty, "Value", string.Empty, string.Empty);
			}
			IEnumerable<SPListItemVersion> versions = listItem.GetVersions();
			if (versions == null)
			{
				resultWriter.WriteStartElement(string.Empty, "History", string.Empty);
				resultWriter.WriteElementString(string.Empty, "Name", string.Empty, string.Empty);
				resultWriter.WriteElementString(string.Empty, "DateTime", string.Empty, string.Empty);
				resultWriter.WriteStartElement(string.Empty, "HistoryValue", string.Empty);
				WriteValueNode(fieldInformation, resultWriter, listItem.GetValue(fieldInformation));
				resultWriter.WriteEndElement();
				resultWriter.WriteEndElement();
			}
			else
			{
				foreach (SPListItemVersion item in versions)
				{
					if (item[fieldInformation.FieldInternalName] != null)
					{
						resultWriter.WriteStartElement(string.Empty, "History", string.Empty);
						resultWriter.WriteElementString(string.Empty, "Name", string.Empty, ((SPFieldLookupValue)item.CreatedBy).LookupValue);
						DateTime dateTime = item.Created;
						if (SPContext.Current != null && SPContext.Current.RegionalSettings != null && SPContext.Current.RegionalSettings.TimeZone != null)
						{
							dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
						}
						resultWriter.WriteElementString(string.Empty, "DateTime", string.Empty, dateTime.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture));
						resultWriter.WriteStartElement(string.Empty, "HistoryValue", string.Empty);
						WriteValueNode(fieldInformation, resultWriter, item[fieldInformation.FieldInternalName]);
						resultWriter.WriteEndElement();
						resultWriter.WriteEndElement();
					}
				}
			}
		}
		resultWriter.WriteEndElement();
	}

	private static void WriteValueNode(ListField fieldInformation, XmlWriter resultWriter, object value)
	{
		if (value == null)
		{
			return;
		}
		if (fieldInformation.FieldType.Equals("Plain", StringComparison.OrdinalIgnoreCase))
		{
			resultWriter.WriteString(value.ToString());
			return;
		}
		string s = (s = EventRichTextChange.HtmlToCleanXHtml(value.ToString(), makeDomCompatible: true));
		using StringReader input = new StringReader(s);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
		using XmlReader reader = XmlReader.Create(input, xmlReaderSettings);
		resultWriter.WriteNode(reader, defattr: false);
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (!((SPItem)listItem).Fields.ContainsField(fieldInformation.FieldInternalName))
		{
			return;
		}
		SPField fieldByInternalName = ((SPItem)listItem).Fields.GetFieldByInternalName(fieldInformation.FieldInternalName);
		if ((int)fieldByInternalName.Type == 3)
		{
			SPFieldMultiLineText val = (SPFieldMultiLineText)fieldByInternalName;
			XPathNavigator xPathNavigator = node;
			if (val.AppendOnly)
			{
				xPathNavigator = node.SelectSingleNode("*[local-name()='Value']");
			}
			string text = null;
			text = ((!fieldInformation.FieldType.Equals("Plain", StringComparison.OrdinalIgnoreCase)) ? EventRichTextChange.HtmlToCleanXHtml(xPathNavigator.InnerXml, makeDomCompatible: false) : xPathNavigator.Value);
			if (string.IsNullOrEmpty(text))
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = null;
			}
			else
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = text;
			}
		}
	}

	private XPathNavigator GetAppendOnlyValueNode(ListField fieldInformation, XPathNavigator parentNode)
	{
		if (parentNode != null)
		{
			XPathNavigator nodeByField = fieldInformation.GetNodeByField(parentNode);
			if (nodeByField != null)
			{
				return nodeByField.SelectSingleNode("*[local-name()='Value']");
			}
		}
		return null;
	}

	internal override string GetValueByFieldInformation(Document document, ListField fieldInformation, XPathNavigator parentNode)
	{
		if (fieldInformation.AppendOnly)
		{
			return GetAppendOnlyValueNode(fieldInformation, parentNode)?.Value;
		}
		return base.GetValueByFieldInformation(document, fieldInformation, parentNode);
	}

	internal override void SetValueByFieldInformation(ListField fieldInformation, string value, XPathNavigator parentNode)
	{
		if (fieldInformation.AppendOnly)
		{
			XPathNavigator appendOnlyValueNode = GetAppendOnlyValueNode(fieldInformation, parentNode);
			EventChange.SetValue(appendOnlyValueNode, value);
		}
		else
		{
			base.SetValueByFieldInformation(fieldInformation, value, parentNode);
		}
	}

	internal override bool CanUseInQuery()
	{
		return false;
	}

	internal override bool IsCompatible(ListField listField, SPField sPField)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		bool result = false;
		if ((int)sPField.Type == 3)
		{
			SPFieldMultiLineText val = (SPFieldMultiLineText)sPField;
			if (listField.AppendOnly == val.AppendOnly && ((!val.RichText && listField.FieldType.Equals("Plain", StringComparison.OrdinalIgnoreCase)) || (val.RichText && !listField.FieldType.Equals("Plain", StringComparison.OrdinalIgnoreCase))))
			{
				result = true;
			}
		}
		return result;
	}
}
