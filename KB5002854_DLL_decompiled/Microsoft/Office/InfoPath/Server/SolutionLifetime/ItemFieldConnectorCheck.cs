using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorCheck : ItemFieldConnector
{
	protected override string GetPropertyFromItemAsString(DataAdapterSharepointListQuery.ResultListItem listItem, ListField fieldInformation)
	{
		object value = listItem.GetValue(fieldInformation);
		if (value == null)
		{
			return string.Empty;
		}
		if (value is bool)
		{
			if (!(bool)value)
			{
				return "false";
			}
			return "true";
		}
		if (bool.TryParse(value.ToString(), out var result))
		{
			if (!result)
			{
				return "false";
			}
			return "true";
		}
		return value.ToString();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		if (IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			string value = node.Value;
			bool result;
			if (string.IsNullOrEmpty(value))
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = null;
			}
			else if (bool.TryParse(value.ToString(), out result))
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = result;
			}
			else
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = value;
			}
		}
	}
}
