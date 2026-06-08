using System;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorDateTime : ItemFieldConnector
{
	protected override string GetPropertyFromItemAsString(DataAdapterSharepointListQuery.ResultListItem listItem, ListField fieldInformation)
	{
		object value = listItem.GetValue(fieldInformation);
		if (value == null)
		{
			return string.Empty;
		}
		if (value is DateTime dateTime)
		{
			return dateTime.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
		}
		if (DateTime.TryParse(value.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return result.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
		}
		return value.ToString();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		if (IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			string value = node.Value;
			DateTime result;
			if (string.IsNullOrEmpty(value))
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = null;
			}
			else if (DateTime.TryParse(value.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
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
