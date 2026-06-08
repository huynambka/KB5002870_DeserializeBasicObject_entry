using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D5C RID: 11612
	internal class SPDateTimeFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C258 RID: 115288 RVA: 0x00996828 File Offset: 0x00994A28
		public SPDateTimeFieldRenderWorker(BaseXsltListWebPart webpart)
		{
			this._webpart = webpart;
		}

		// Token: 0x0601C259 RID: 115289 RVA: 0x00996838 File Offset: 0x00994A38
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string text = string.Empty;
			object rowValue = navigator.GetRowValue(fieldInfo);
			if (rowValue == null)
			{
				return string.Empty;
			}
			SPDateFormat spdateFormat = SPDateFormat.DateTime;
			SPFieldDateTime spfieldDateTime = fieldInfo.spField as SPFieldDateTime;
			if (spfieldDateTime != null && spfieldDateTime.DisplayFormat == SPDateTimeFieldFormatType.DateOnly)
			{
				spdateFormat = SPDateFormat.DateOnly;
			}
			else if (spfieldDateTime == null)
			{
				SPFieldCalculated spfieldCalculated = fieldInfo.spField as SPFieldCalculated;
				if (spfieldCalculated != null && spfieldCalculated.DateFormat == SPDateTimeFieldFormatType.DateOnly)
				{
					spdateFormat = SPDateFormat.DateOnly;
				}
			}
			string text2 = rowValue as string;
			XsltListViewWebPart xsltListViewWebPart = this._webpart as XsltListViewWebPart;
			bool flag = xsltListViewWebPart != null && xsltListViewWebPart.ModernGroupInUTC;
			bool flag2 = (SPKillSwitch.IsActivated(SPDateTimeFieldRenderWorker.inUTCKillSwitch, "01/20/2019", "dateInUTC") ? (this._webpart != null && (this._webpart.HasCustomFormatter || flag)) : (xsltListViewWebPart != null && xsltListViewWebPart.DatesInUTC && (xsltListViewWebPart.RenderListDataParameters == null || !xsltListViewWebPart.RenderListDataParameters.DatesInUtc)));
			SPDateFormat spdateFormat2;
			switch (fieldInfo.virtualField)
			{
			case VirtualFieldType.DateOnly:
				spdateFormat2 = SPDateFormat.DateOnly;
				break;
			case VirtualFieldType.TimeOnly:
				spdateFormat2 = SPDateFormat.TimeOnly;
				break;
			case VirtualFieldType.ISO8601:
				spdateFormat2 = SPDateFormat.ISO8601;
				break;
			case VirtualFieldType.MonthDayOnly:
				spdateFormat2 = SPDateFormat.MonthDayOnly;
				break;
			case VirtualFieldType.MonthYearOnly:
				spdateFormat2 = SPDateFormat.MonthYearOnly;
				break;
			case VirtualFieldType.LongDate:
				spdateFormat2 = SPDateFormat.LongDate;
				break;
			case VirtualFieldType.FriendlyDisplay:
				if (!SPRelativeDateTime.isFriendlyDateTimeEnabled(spfieldDateTime))
				{
					return string.Empty;
				}
				this.m_originalValue = true;
				spdateFormat2 = spdateFormat;
				break;
			default:
				if (text2 != null && !this.m_originalValue && !flag && (SPKillSwitch.IsActivated(SPDateTimeFieldRenderWorker.inUTCKillSwitch, "01/20/2019", "dateInUTC") || !flag2) && ((spfieldDateTime != null && !SPRelativeDateTime.isFriendlyDateTimeEnabled(spfieldDateTime)) || (this._webpart != null && this._webpart.RenderListDataParameters != null && this._webpart.RenderListDataParameters.DatesInUtc)))
				{
					return text2;
				}
				spdateFormat2 = spdateFormat;
				break;
			}
			SPWeb web = navigator._listItems.List.Fields.Web;
			object obj = SPFieldDateTime.GetDateTimeFromObject(web, this.m_originalValue ? SPDateFormat.ISO8601 : spdateFormat, rowValue, false);
			if (!SPKillSwitch.IsActivated(DataFormWebPart.s_guidSendOriginalValueKillSwitch, "05/04/2017", "DataFormWebPart.SendOringalValueToClient") && flag2 && obj is DateTime)
			{
				SPRegionalSettings spregionalSettings;
				if (web.CurrentUser != null && web.CurrentUser.RegionalSettings != null)
				{
					spregionalSettings = web.CurrentUser.RegionalSettings;
				}
				else
				{
					spregionalSettings = web.RegionalSettings;
				}
				obj = spregionalSettings.TimeZone.UTCToLocalTime((DateTime)obj);
				if (fieldInfo.bGroupDisp)
				{
					spdateFormat2 = SPDateFormat.DateOnly;
				}
			}
			if (fieldInfo.virtualField == VirtualFieldType.FriendlyDisplay)
			{
				text = SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(web, DateTime.UtcNow, (DateTime)obj, spdateFormat2 == SPDateFormat.DateTime);
				if (spfieldDateTime.InternalName == "Modified" || spfieldDateTime.InternalName == "Created")
				{
					string[] array = text.Split(new char[] { '|' });
					if (array.Length >= 2 && array[0] != "0" && array[1] == "1")
					{
						text = "1|0|1";
					}
				}
			}
			else
			{
				text = SPUtility.FormatDateTime(spdateFormat2, (DateTime)obj, web, text2);
			}
			return text;
		}

		// Token: 0x04017788 RID: 96136
		public bool m_originalValue;

		// Token: 0x04017789 RID: 96137
		private BaseXsltListWebPart _webpart;

		// Token: 0x0401778A RID: 96138
		private static readonly Guid inUTCKillSwitch = new Guid("13BC3269-99D2-41DA-8920-AFD86F319EDC");
	}
}
