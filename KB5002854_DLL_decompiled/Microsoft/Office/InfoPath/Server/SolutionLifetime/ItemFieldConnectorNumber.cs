using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ItemFieldConnectorNumber : ItemFieldConnector
{
	protected override string GetPropertyFromItemAsString(DataAdapterSharepointListQuery.ResultListItem listItem, ListField fieldInformation)
	{
		object value = listItem.GetValue(fieldInformation);
		if (value == null)
		{
			return string.Empty;
		}
		if (value is double num)
		{
			return num.ToString("R", CultureInfo.InvariantCulture.NumberFormat);
		}
		if (double.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result))
		{
			return result.ToString("R", CultureInfo.InvariantCulture.NumberFormat);
		}
		return value.ToString();
	}

	internal override void SetPropertyFromXml(SPListItem listItem, XPathNavigator node, ListField fieldInformation, Document document)
	{
		if (IsFieldTypeExpected(((SPItem)listItem).Fields, fieldInformation))
		{
			string value = node.Value;
			double result;
			if (string.IsNullOrEmpty(value))
			{
				((SPItem)listItem)[fieldInformation.FieldInternalName] = null;
			}
			else if (double.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out result))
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
