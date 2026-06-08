using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPAppendFieldRenderWorker : SPFieldRenderWorker
{
	private string formatString;

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (formatString == null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<a href=\"");
			string keyOrValueToEncode = navigator._listItems.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			string text = 4.ToString(CultureInfo.InvariantCulture);
			string value = navigator._listItems.List.ParentWeb.Url + "/" + SPUtility.GetLayoutsFolder(navigator._listItems.List.ParentWeb) + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&PageType=" + text;
			stringBuilder.Append(value);
			stringBuilder.Append("&ID={0}");
			stringBuilder.Append("#SPBookmark_");
			stringBuilder.Append(fieldInfo.fieldName);
			stringBuilder.Append("\">");
			stringBuilder.Append(WebPartPageResource.GetString("ViewEntries"));
			stringBuilder.Append("</a>");
			formatString = stringBuilder.ToString();
		}
		return string.Format(CultureInfo.InvariantCulture, formatString, new object[1] { (string)navigator.GetRowValue(fieldInfo) });
	}
}
