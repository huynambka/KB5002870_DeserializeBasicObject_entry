using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.PageInstrumentation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageImpressionListItem
{
	internal const string strEditor = "Editor";

	public const string ClickFieldName = "piCD";

	public int PageImpressionListIndex { get; protected set; }

	public int Position { get; protected set; }

	public string Id { get; set; }

	public string Name { get; set; }

	public string Reference { get; set; }

	public string ClientId { get; set; }

	public string Author { get; set; }

	internal PageImpressionListItem(int listIndex, int position)
	{
		PageImpressionListIndex = listIndex;
		Position = position;
	}

	public bool AddField(string fieldName, string fieldValue)
	{
		switch (fieldName)
		{
		case "FileRef":
			Reference = fieldValue;
			return true;
		case "Title":
			Name = fieldValue;
			return true;
		case "FileLeafRef":
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				int num = SPUtility.StsBinaryCompareIndexOf(fieldValue, ";#");
				if (num >= 0)
				{
					fieldValue = fieldValue.Remove(0, num + 2);
				}
			}
			Name = fieldValue;
			return true;
		case "ID":
			Id = fieldValue;
			return true;
		case "Editor":
			Author = fieldValue;
			return true;
		default:
			return false;
		}
	}

	public bool AddField(string fieldName, object fieldValue)
	{
		switch (fieldName)
		{
		case "FileRef":
		case "Title":
		case "FileLeafRef":
		case "ID":
		case "Editor":
			return AddField(fieldName, fieldValue.ToString());
		default:
			return false;
		}
	}

	public string GetItemClickData()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { PageImpressionListIndex, Position });
	}
}
