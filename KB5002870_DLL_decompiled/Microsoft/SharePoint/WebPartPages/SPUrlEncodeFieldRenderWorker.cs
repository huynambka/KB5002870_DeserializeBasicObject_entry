using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUrlEncodeFieldRenderWorker : SPFieldRenderWorker
{
	private BaseXsltListWebPart _webpart;

	public SPUrlEncodeFieldRenderWorker(BaseXsltListWebPart webpart)
	{
		_webpart = webpart;
	}

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		List<string> list = new List<string>();
		string text;
		if (fieldInfo.fieldIndex2 >= 0)
		{
			text = Convert.ToString(navigator.GetRowValue(fieldInfo.fieldIndex2), CultureInfo.InvariantCulture);
			if (fieldInfo.spfield2 != null && fieldInfo.spfield2.IsDateTimeField)
			{
				text = ProcessDateTimeRenderValue(text);
			}
			list.Add(text);
		}
		text = base.RenderField(fieldInfo, navigator);
		if (fieldInfo.spField.IsDateTimeField)
		{
			text = ProcessDateTimeRenderValue(text);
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
		return SPEncode.UrlEncode(SPUtility.ConvertMultiColumnValueToString(list, bAddLeadingTailingDelimiter: true, bPreserveEmpty: true));
	}

	private string ProcessDateTimeRenderValue(string renderValue)
	{
		if (_webpart is XsltListViewWebPart { Web: not null, DatesInUTC: not false } xsltListViewWebPart && (xsltListViewWebPart.RenderListDataParameters == null || !xsltListViewWebPart.RenderListDataParameters.DatesInUtc))
		{
			SPWeb web = xsltListViewWebPart.Web;
			DateTime date = (DateTime)SPFieldDateTime.GetDateTimeFromObject(web, SPDateFormat.DateTime, renderValue, bToUtc: false);
			SPRegionalSettings sPRegionalSettings = ((web.CurrentUser == null || web.CurrentUser.RegionalSettings == null) ? web.RegionalSettings : web.CurrentUser.RegionalSettings);
			return sPRegionalSettings.TimeZone.UTCToLocalTime(date).ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		}
		int num = renderValue.IndexOf('T');
		if (num > 0)
		{
			renderValue = renderValue.Substring(0, num);
		}
		return renderValue.Replace("-", "");
	}
}
