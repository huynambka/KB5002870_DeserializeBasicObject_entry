using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPDateTimeFieldRenderWorker : SPFieldRenderWorker
{
	public bool m_originalValue;

	private BaseXsltListWebPart _webpart;

	private static readonly Guid inUTCKillSwitch = new Guid("13BC3269-99D2-41DA-8920-AFD86F319EDC");

	public SPDateTimeFieldRenderWorker(BaseXsltListWebPart webpart)
	{
		_webpart = webpart;
	}

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string empty = string.Empty;
		SPDateFormat sPDateFormat = SPDateFormat.ISO8601;
		object rowValue = navigator.GetRowValue(fieldInfo);
		if (rowValue == null)
		{
			return string.Empty;
		}
		SPDateFormat sPDateFormat2 = SPDateFormat.DateTime;
		SPFieldDateTime sPFieldDateTime = fieldInfo.spField as SPFieldDateTime;
		if (sPFieldDateTime != null && sPFieldDateTime.DisplayFormat == SPDateTimeFieldFormatType.DateOnly)
		{
			sPDateFormat2 = SPDateFormat.DateOnly;
		}
		else if (sPFieldDateTime == null && fieldInfo.spField is SPFieldCalculated { DateFormat: SPDateTimeFieldFormatType.DateOnly })
		{
			sPDateFormat2 = SPDateFormat.DateOnly;
		}
		string text = rowValue as string;
		XsltListViewWebPart xsltListViewWebPart = _webpart as XsltListViewWebPart;
		bool flag = xsltListViewWebPart?.ModernGroupInUTC ?? false;
		bool flag2 = ((!SPKillSwitch.IsActivated(inUTCKillSwitch, "01/20/2019", "dateInUTC")) ? (xsltListViewWebPart != null && xsltListViewWebPart.DatesInUTC && (xsltListViewWebPart.RenderListDataParameters == null || !xsltListViewWebPart.RenderListDataParameters.DatesInUtc)) : (_webpart != null && (_webpart.HasCustomFormatter || flag)));
		switch (fieldInfo.virtualField)
		{
		case VirtualFieldType.DateOnly:
			sPDateFormat = SPDateFormat.DateOnly;
			break;
		case VirtualFieldType.TimeOnly:
			sPDateFormat = SPDateFormat.TimeOnly;
			break;
		case VirtualFieldType.ISO8601:
			sPDateFormat = SPDateFormat.ISO8601;
			break;
		case VirtualFieldType.MonthDayOnly:
			sPDateFormat = SPDateFormat.MonthDayOnly;
			break;
		case VirtualFieldType.MonthYearOnly:
			sPDateFormat = SPDateFormat.MonthYearOnly;
			break;
		case VirtualFieldType.LongDate:
			sPDateFormat = SPDateFormat.LongDate;
			break;
		case VirtualFieldType.FriendlyDisplay:
			if (SPRelativeDateTime.isFriendlyDateTimeEnabled(sPFieldDateTime))
			{
				m_originalValue = true;
				sPDateFormat = sPDateFormat2;
				break;
			}
			return string.Empty;
		default:
			if (text != null && !m_originalValue && !flag && (SPKillSwitch.IsActivated(inUTCKillSwitch, "01/20/2019", "dateInUTC") || !flag2) && ((sPFieldDateTime != null && !SPRelativeDateTime.isFriendlyDateTimeEnabled(sPFieldDateTime)) || (_webpart != null && _webpart.RenderListDataParameters != null && _webpart.RenderListDataParameters.DatesInUtc)))
			{
				return text;
			}
			sPDateFormat = sPDateFormat2;
			break;
		}
		SPWeb web = navigator._listItems.List.Fields.Web;
		object obj = SPFieldDateTime.GetDateTimeFromObject(web, m_originalValue ? SPDateFormat.ISO8601 : sPDateFormat2, rowValue, bToUtc: false);
		if (!SPKillSwitch.IsActivated(DataFormWebPart.s_guidSendOriginalValueKillSwitch, "05/04/2017", "DataFormWebPart.SendOringalValueToClient") && flag2 && obj is DateTime)
		{
			SPRegionalSettings sPRegionalSettings = ((web.CurrentUser == null || web.CurrentUser.RegionalSettings == null) ? web.RegionalSettings : web.CurrentUser.RegionalSettings);
			obj = sPRegionalSettings.TimeZone.UTCToLocalTime((DateTime)obj);
			if (fieldInfo.bGroupDisp)
			{
				sPDateFormat = SPDateFormat.DateOnly;
			}
		}
		if (fieldInfo.virtualField == VirtualFieldType.FriendlyDisplay)
		{
			empty = SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(web, DateTime.UtcNow, (DateTime)obj, sPDateFormat == SPDateFormat.DateTime);
			if (sPFieldDateTime.InternalName == "Modified" || sPFieldDateTime.InternalName == "Created")
			{
				string[] array = empty.Split('|');
				if (array.Length >= 2 && array[0] != "0" && array[1] == "1")
				{
					empty = "1|0|1";
				}
			}
		}
		else
		{
			empty = SPUtility.FormatDateTime(sPDateFormat, (DateTime)obj, web, text);
		}
		return empty;
	}
}
