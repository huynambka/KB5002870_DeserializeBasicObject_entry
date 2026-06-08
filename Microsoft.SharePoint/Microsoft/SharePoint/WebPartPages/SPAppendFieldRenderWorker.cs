using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D43 RID: 11587
	internal class SPAppendFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C220 RID: 115232 RVA: 0x00995A44 File Offset: 0x00993C44
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (this.formatString == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<a href=\"");
				string text = navigator._listItems.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				string text2 = 4.ToString(CultureInfo.InvariantCulture);
				string text3 = string.Concat(new string[]
				{
					navigator._listItems.List.ParentWeb.Url,
					"/",
					SPUtility.GetLayoutsFolder(navigator._listItems.List.ParentWeb),
					"/listform.aspx?ListId=",
					SPHttpUtility.UrlKeyValueEncode(text),
					"&PageType=",
					text2
				});
				stringBuilder.Append(text3);
				stringBuilder.Append("&ID={0}");
				stringBuilder.Append("#SPBookmark_");
				stringBuilder.Append(fieldInfo.fieldName);
				stringBuilder.Append("\">");
				stringBuilder.Append(WebPartPageResource.GetString("ViewEntries"));
				stringBuilder.Append("</a>");
				this.formatString = stringBuilder.ToString();
			}
			return string.Format(CultureInfo.InvariantCulture, this.formatString, new object[] { (string)navigator.GetRowValue(fieldInfo) });
		}

		// Token: 0x04017772 RID: 96114
		private string formatString;
	}
}
