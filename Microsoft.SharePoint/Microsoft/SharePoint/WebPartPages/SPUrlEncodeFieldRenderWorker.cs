using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D56 RID: 11606
	internal class SPUrlEncodeFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C249 RID: 115273 RVA: 0x00996290 File Offset: 0x00994490
		public SPUrlEncodeFieldRenderWorker(BaseXsltListWebPart webpart)
		{
			this._webpart = webpart;
		}

		// Token: 0x0601C24A RID: 115274 RVA: 0x009962A0 File Offset: 0x009944A0
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			List<string> list = new List<string>();
			string text;
			if (fieldInfo.fieldIndex2 >= 0)
			{
				text = Convert.ToString(navigator.GetRowValue(fieldInfo.fieldIndex2), CultureInfo.InvariantCulture);
				if (fieldInfo.spfield2 != null && fieldInfo.spfield2.IsDateTimeField)
				{
					text = this.ProcessDateTimeRenderValue(text);
				}
				list.Add(text);
			}
			text = base.RenderField(fieldInfo, navigator);
			if (fieldInfo.spField.IsDateTimeField)
			{
				text = this.ProcessDateTimeRenderValue(text);
			}
			else if (fieldInfo.bMayContainLookupId && fieldInfo.spField != null && (fieldInfo.spField.Type == SPFieldType.Lookup || fieldInfo.spField is SPFieldLookup))
			{
				int num = text.IndexOf(";#", StringComparison.Ordinal);
				if (num > 0 && num < text.Length - 2)
				{
					text = text.Substring(num + 2);
				}
			}
			list.Add(text);
			return SPEncode.UrlEncode(SPUtility.ConvertMultiColumnValueToString(list, true, true));
		}

		// Token: 0x0601C24B RID: 115275 RVA: 0x0099637C File Offset: 0x0099457C
		private string ProcessDateTimeRenderValue(string renderValue)
		{
			XsltListViewWebPart xsltListViewWebPart = this._webpart as XsltListViewWebPart;
			bool flag = xsltListViewWebPart != null && xsltListViewWebPart.Web != null && xsltListViewWebPart.DatesInUTC && (xsltListViewWebPart.RenderListDataParameters == null || !xsltListViewWebPart.RenderListDataParameters.DatesInUtc);
			if (flag)
			{
				SPWeb web = xsltListViewWebPart.Web;
				DateTime dateTime = (DateTime)SPFieldDateTime.GetDateTimeFromObject(web, SPDateFormat.DateTime, renderValue, false);
				SPRegionalSettings spregionalSettings;
				if (web.CurrentUser != null && web.CurrentUser.RegionalSettings != null)
				{
					spregionalSettings = web.CurrentUser.RegionalSettings;
				}
				else
				{
					spregionalSettings = web.RegionalSettings;
				}
				return spregionalSettings.TimeZone.UTCToLocalTime(dateTime).ToString("yyyyMMdd", CultureInfo.InvariantCulture);
			}
			int num = renderValue.IndexOf('T');
			if (num > 0)
			{
				renderValue = renderValue.Substring(0, num);
			}
			return renderValue.Replace("-", "");
		}

		// Token: 0x0401777D RID: 96125
		private BaseXsltListWebPart _webpart;
	}
}
