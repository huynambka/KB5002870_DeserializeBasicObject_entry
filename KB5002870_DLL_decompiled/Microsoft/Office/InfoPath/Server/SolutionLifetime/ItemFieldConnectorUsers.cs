using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorUsers : ItemFieldConnector
{
	private class RemoteUserField
	{
		internal string DisplayValue { get; set; }

		internal string LoginName { get; set; }

		private static bool TryCreateUserField(string id, string value, out RemoteUserField field)
		{
			field = null;
			List<string> list = ParseMultipleLookupValue(value, ',', '#');
			if (list.Count != 5)
			{
				ULS.SendTraceTag(1831955057u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "TryCreateUserField: Loosing information - Unexpected value for single user field (id={1}):{0}", value, id);
				return false;
			}
			field = new RemoteUserField
			{
				DisplayValue = list[4],
				LoginName = list[1]
			};
			return true;
		}

		internal static List<RemoteUserField> ParseUserValue(string userFieldValue)
		{
			List<string> list = ParseMultipleLookupValue(userFieldValue, ';', '#');
			List<RemoteUserField> list2 = new List<RemoteUserField>();
			if (list.Count % 2 != 0)
			{
				ULS.SendTraceTag(1831955059u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "ParseUserValue: Loosing information - Unexpected value for user field {0}", userFieldValue);
				return list2;
			}
			for (int i = 0; i < list.Count; i += 2)
			{
				if (TryCreateUserField(list[i], list[i + 1], out var field))
				{
					list2.Add(field);
				}
			}
			return list2;
		}
	}

	private enum ParseState
	{
		Regular,
		Escape
	}

	internal override void WritePropertyFromItem(Context context, DataAdapterSharepointListQuery.ResultListItem listItem, XmlWriter resultWriter, ListField fieldInformation, string itemFieldsNamespacePrefix, string itemFieldsNamespace)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		object value = listItem.GetValue(fieldInformation);
		resultWriter.WriteStartElement(itemFieldsNamespacePrefix, fieldInformation.FieldInternalName, itemFieldsNamespace);
		if (context.Web == null)
		{
			List<RemoteUserField> list = RemoteUserField.ParseUserValue(value.ToString());
			foreach (RemoteUserField item in list)
			{
				resultWriter.WriteStartElement(ItemFieldConnector.PartnerControlsNamespacePrefix, "Person", ItemFieldConnector.PartnerControlsNamespace);
				resultWriter.WriteElementString(ItemFieldConnector.PartnerControlsNamespacePrefix, "DisplayName", ItemFieldConnector.PartnerControlsNamespace, item.DisplayValue);
				resultWriter.WriteElementString(ItemFieldConnector.PartnerControlsNamespacePrefix, "AccountId", ItemFieldConnector.PartnerControlsNamespace, item.LoginName);
				resultWriter.WriteElementString(ItemFieldConnector.PartnerControlsNamespacePrefix, "AccountType", ItemFieldConnector.PartnerControlsNamespace, "");
				resultWriter.WriteEndElement();
			}
		}
		else
		{
			SPFieldUserValueCollection val = (SPFieldUserValueCollection)((value is SPFieldUserValueCollection) ? value : null);
			if (value == null)
			{
				val = new SPFieldUserValueCollection();
			}
			else if (val == null)
			{
				val = new SPFieldUserValueCollection(context.Web, value.ToString());
			}
			foreach (SPFieldUserValue item2 in (List<SPFieldUserValue>)(object)val)
			{
				SiteAndWebCache.Fetch().GetUserInformation(context.Web, item2, out var displayName, out var loginName, out var isDomainGroup);
				resultWriter.WriteStartElement(ItemFieldConnector.PartnerControlsNamespacePrefix, "Person", ItemFieldConnector.PartnerControlsNamespace);
				resultWriter.WriteElementString(ItemFieldConnector.PartnerControlsNamespacePrefix, "DisplayName", ItemFieldConnector.PartnerControlsNamespace, displayName);
				resultWriter.WriteElementString(ItemFieldConnector.PartnerControlsNamespacePrefix, "AccountId", ItemFieldConnector.PartnerControlsNamespace, loginName);
				resultWriter.WriteElementString(ItemFieldConnector.PartnerControlsNamespacePrefix, "AccountType", ItemFieldConnector.PartnerControlsNamespace, isDomainGroup ? "Group" : "User");
				resultWriter.WriteEndElement();
			}
		}
		resultWriter.WriteEndElement();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		if (!IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			return;
		}
		SPFieldUserValueCollection val = new SPFieldUserValueCollection();
		XPathNodeIterator xPathNodeIterator = node.Select("*[local-name()='Person']");
		foreach (XPathNavigator item2 in xPathNodeIterator)
		{
			XPathNavigator xPathNavigator2 = item2.SelectSingleNode("*[local-name()='AccountId']");
			int num = -1;
			string value = xPathNavigator2.Value;
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(1831955055u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.VerboseEx, "People picker field with name {0} contained empty user", fieldInformation.FieldInternalName);
			}
			else
			{
				SPFieldUserValue item = new SPFieldUserValue(listItem.Web, num, value);
				((List<SPFieldUserValue>)(object)val).Add(item);
			}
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

	private static List<string> ParseMultipleLookupValue(string unparsedValue, char escapeChar, char separatorChar)
	{
		List<string> list = new List<string>();
		ParseState parseState = ParseState.Regular;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in unparsedValue)
		{
			switch (parseState)
			{
			case ParseState.Regular:
				if (c == escapeChar)
				{
					parseState = ParseState.Escape;
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			case ParseState.Escape:
				if (c == escapeChar)
				{
					parseState = ParseState.Regular;
					stringBuilder.Append(escapeChar);
				}
				else if (c == separatorChar)
				{
					parseState = ParseState.Regular;
					list.Add(stringBuilder.ToString());
					stringBuilder = new StringBuilder();
				}
				else
				{
					ULS.ShipAssertTag(1831955060u, ULSCat.msoulscat_formservices_runtime_dataconnections, condition: false);
					parseState = ParseState.Regular;
					stringBuilder.Append(c);
				}
				break;
			}
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	internal override bool CanUseInOutputP2P()
	{
		return false;
	}

	internal override bool CanUseInInputP2P()
	{
		return false;
	}
}
