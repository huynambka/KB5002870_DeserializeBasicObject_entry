using System;
using System.Collections.Generic;
using System.Threading;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class ItemFieldConnector
{
	internal class Context
	{
		private SPFieldCollection _fields;

		private SPWeb _web;

		private Document _document;

		internal SPFieldCollection Fields => _fields;

		internal SPWeb Web => _web;

		internal Document Document => _document;

		internal Context(Document document)
		{
			_document = document;
		}

		internal Context(SPFieldCollection fields, Document document)
		{
			_fields = fields;
			_web = fields.Web;
			_document = document;
		}
	}

	internal static string PartnerControlsNamespace = "http://schemas.microsoft.com/office/infopath/2007/PartnerControls";

	internal static string PartnerControlsNamespacePrefix = "pc";

	private static Dictionary<string, ItemFieldConnector> _fieldConnectors;

	private static object _lockObject = new object();

	internal virtual void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		if (IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			string value = node.Value;
			if (string.IsNullOrEmpty(value))
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = null;
			}
			else
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = value;
			}
		}
	}

	internal virtual string GetValueByFieldInformation(Document document, ListField fieldInformation, XPathNavigator parentNode)
	{
		if (!CanUseInOutputP2P())
		{
			ULS.SendTraceTag(1831955001u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "GetValueByFieldInformation called for {0}", GetType().FullName);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		if (parentNode != null)
		{
			XPathNavigator nodeByField = fieldInformation.GetNodeByField(parentNode);
			if (nodeByField != null)
			{
				return nodeByField.Value;
			}
		}
		return null;
	}

	internal virtual void SetValueByFieldInformation(ListField fieldInformation, string value, XPathNavigator parentNode)
	{
		if (!CanUseInInputP2P())
		{
			ULS.SendTraceTag(1831955041u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "SetValueByFieldInformation called for {0}", GetType().FullName);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		XPathNavigator nodeByField = fieldInformation.GetNodeByField(parentNode);
		EventChange.SetValue(nodeByField, value);
	}

	internal virtual bool IsFieldTypeExpected(SPFieldCollection fields, ListField fieldInformation)
	{
		if (fields.ContainsField(fieldInformation.FieldInternalName))
		{
			return fields.GetFieldByInternalName(fieldInformation.FieldInternalName).TypeAsString == fieldInformation.FieldType;
		}
		return false;
	}

	internal virtual void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		string propertyFromItemAsString = GetPropertyFromItemAsString(listItem, fieldInformation);
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		if (string.IsNullOrEmpty(propertyFromItemAsString))
		{
			if (!fieldInformation.Required && !(fieldInformation.FieldType == "Choice") && !(fieldInformation.FieldType == "Text"))
			{
				resultWriter.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
			}
		}
		else
		{
			resultWriter.WriteString(propertyFromItemAsString);
		}
		resultWriter.WriteEndElement();
	}

	internal virtual bool IsCompatible(ListField listField, SPField sPField)
	{
		if (listField.FieldType == sPField.TypeAsString)
		{
			return true;
		}
		return false;
	}

	internal static ItemFieldConnector GetFieldConnector(ListField fieldInformation)
	{
		EnsureFieldConnectors();
		ItemFieldConnector itemFieldConnector = _fieldConnectors[fieldInformation.FieldType];
		if (itemFieldConnector == null)
		{
			throw new NotImplementedException();
		}
		return itemFieldConnector;
	}

	private static void EnsureFieldConnectors()
	{
		if (_fieldConnectors == null)
		{
			lock (_lockObject)
			{
				Dictionary<string, ItemFieldConnector> dictionary = new Dictionary<string, ItemFieldConnector>(StringComparer.OrdinalIgnoreCase);
				dictionary["Integer"] = new ItemFieldConnectorInteger();
				dictionary["Text"] = new ItemFieldConnector();
				dictionary["Note"] = new ItemFieldConnectorRichText();
				dictionary["DateTime"] = new ItemFieldConnectorDateTime();
				dictionary["Counter"] = new ItemFieldConnectorId();
				dictionary["Choice"] = new ItemFieldConnectorChoice();
				dictionary["Lookup"] = new ItemFieldConnectorLookup();
				dictionary["Boolean"] = new ItemFieldConnectorCheck();
				dictionary["Number"] = new ItemFieldConnectorNumber();
				dictionary["Currency"] = new ItemFieldConnectorNumber();
				dictionary["URL"] = new ItemFieldConnectorUrl();
				dictionary["Computed"] = new ItemFieldConnectorNoOp();
				dictionary["Threading"] = new ItemFieldConnectorNoOp();
				dictionary["Guid"] = new ItemFieldConnectorNoOp();
				dictionary["MultiChoice"] = new ItemFieldConnectorChoiceMulti();
				dictionary["GridChoice"] = new ItemFieldConnectorNoOp();
				dictionary["Calculated"] = new ItemFieldConnectorCalculated();
				dictionary["File"] = new ItemFieldConnectorNoOp();
				dictionary["Attachments"] = new ItemFieldConnectorAttachments();
				dictionary["User"] = new ItemFieldConnectorUsers();
				dictionary["Recurrence"] = new ItemFieldConnectorNoOp();
				dictionary["CrossProjectLink"] = new ItemFieldConnectorNoOp();
				dictionary["ModStat"] = new ItemFieldConnectorNoOp();
				dictionary["PageSeparator"] = new ItemFieldConnectorNoOp();
				dictionary["UserMulti"] = new ItemFieldConnectorUsers();
				dictionary["LookupMulti"] = new ItemFieldConnectorLookupMulti();
				dictionary["Plain"] = new ItemFieldConnectorRichText();
				dictionary["Compatible"] = new ItemFieldConnectorRichText();
				dictionary["FullHTML"] = new ItemFieldConnectorRichText();
				dictionary["TaxonomyFieldType"] = new ItemFieldConnectorTaxonomy();
				dictionary["TaxonomyFieldTypeMulti"] = new ItemFieldConnectorTaxonomyMulti();
				Thread.MemoryBarrier();
				_fieldConnectors = dictionary;
			}
		}
	}

	internal virtual bool IsChoice()
	{
		return false;
	}

	protected virtual string GetPropertyFromItemAsString(DataAdapterSharepointListQuery.ResultListItem listItem, ListField fieldInformation)
	{
		object value = listItem.GetValue(fieldInformation);
		if (value == null)
		{
			return string.Empty;
		}
		return value.ToString();
	}

	internal virtual bool CanUseInQuery()
	{
		return true;
	}

	internal virtual bool CanUseInOutputP2P()
	{
		return true;
	}

	internal virtual bool CanUseInInputP2P()
	{
		return true;
	}

	internal virtual bool CanUseInPTC()
	{
		return true;
	}
}
