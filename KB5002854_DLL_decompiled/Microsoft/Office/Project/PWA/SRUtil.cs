using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SRUtil
{
	public static ArrayList XmlToData(string xml)
	{
		ArrayList arrayList = new ArrayList();
		using XmlReader reader = XmlReader.Create(new StringReader(xml));
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlElement childNode in documentElement.ChildNodes)
		{
			arrayList.Add(new SRSection
			{
				Index = Convert.ToInt32(childNode["Index"].InnerText, CultureInfo.InvariantCulture),
				Name = childNode["Name"].InnerText,
				Desc = childNode["Description"].InnerText,
				Text = childNode["Text"].InnerText
			});
		}
		arrayList.Sort();
		return arrayList;
	}

	public static void GetGuidsCsvForDBChanges(string[] oldList, string[] newList, out string addList, out string delList, out string updList, bool bPerformInputSort)
	{
		if (bPerformInputSort)
		{
			Array.Sort(oldList);
			Array.Sort(newList);
		}
		addList = string.Empty;
		delList = string.Empty;
		updList = string.Empty;
		int num = 0;
		int num2 = 0;
		while (num < oldList.Length || num2 < newList.Length)
		{
			if (num == oldList.Length)
			{
				addList = addList + newList[num2++] + ',';
				continue;
			}
			if (num2 == newList.Length)
			{
				delList = delList + oldList[num++] + ',';
				continue;
			}
			if (string.Compare(oldList[num], newList[num2], StringComparison.OrdinalIgnoreCase) > 0)
			{
				addList = addList + newList[num2++] + ',';
				continue;
			}
			if (string.Compare(oldList[num], newList[num2], StringComparison.OrdinalIgnoreCase) < 0)
			{
				delList = delList + oldList[num++] + ',';
				continue;
			}
			updList = updList + oldList[num++] + ',';
			num2++;
		}
		addList = addList.TrimEnd(',');
		delList = delList.TrimEnd(',');
		updList = updList.TrimEnd(',');
	}

	public static string GeneratePeriodsHtml(Guid srUid, Guid resUid)
	{
		return GeneratePeriodsHtml(srUid, resUid, new SrPeriod(0L, 0L));
	}

	public static string GeneratePeriodsHtml(Guid srUid, Guid resUid, SrPeriod current)
	{
		string buffer = string.Empty;
		StatusReportsDataSet statusReportsDataSet = PJContext.Current.PSI.PWAWebService.StatusReportsReadAvailablePeriods(srUid, resUid);
		DateTime end = current.End;
		if (current.Start != DateTime.MinValue)
		{
			statusReportsDataSet.Periods.AddPeriodsRow(current.Start, current.End);
			statusReportsDataSet.Periods.DefaultView.Sort = "Start";
		}
		if (statusReportsDataSet.Periods.Rows.Count == 0)
		{
			return buffer;
		}
		StringBuilder stringBuilder = new StringBuilder("<select id=\"idPeriodsFromSvr\" name=\"idPeriodsFromSvr\" title=\"");
		stringBuilder.Append(PJUtility.GetLocalizedString("SR_RESPONSEEDIT_PERIOD_SUMMARY"));
		stringBuilder.Append("\">");
		WriteHtml(ref buffer, stringBuilder.ToString());
		TextConverter textConverter = new TextConverter(PJContext.Current);
		textConverter.Configuration.DateDefaultFormat = DateFormatType.ShortDate;
		foreach (DataRowView item in statusReportsDataSet.Periods.DefaultView)
		{
			StatusReportsDataSet.PeriodsRow periodsRow = (StatusReportsDataSet.PeriodsRow)item.Row;
			SrPeriod p = new SrPeriod(periodsRow.Start.Ticks, periodsRow.End.Ticks);
			WriteHtml(ref buffer, PJUtility.FormatString("   <option value=\"{0}\" {1}>{2}</option>", p.Start.Ticks.ToString(CultureInfo.InvariantCulture) + p.End.Ticks.ToString(CultureInfo.InvariantCulture), (end != DateTime.MinValue) ? SetSelectedAttrib(end, p.End) : string.Empty, FormatFixedPitchDate(p, textConverter)));
		}
		WriteHtml(ref buffer, "</select>");
		return buffer;
	}

	private static string FormatFixedPitchDate(SrPeriod p, TextConverter textConverter)
	{
		int num = 10;
		StringBuilder stringBuilder = new StringBuilder();
		string text = textConverter.Date.ToString(p.Start);
		for (int i = 0; i < num - text.Length; i++)
		{
			stringBuilder.Append("&nbsp;");
		}
		stringBuilder.Append(text);
		stringBuilder.Append(" - ");
		string text2 = textConverter.Date.ToString(p.End);
		for (int j = 0; j < num - text2.Length; j++)
		{
			stringBuilder.Append("&nbsp;");
		}
		stringBuilder.Append(text2);
		return stringBuilder.ToString();
	}

	private static string SetSelectedAttrib(DateTime dateDue, DateTime dateEnd)
	{
		string result = string.Empty;
		if (dateDue == dateEnd)
		{
			result = " selected=\"true\"";
		}
		return result;
	}

	public static string WrapInDiv(string text, string cssClassName)
	{
		return PJUtility.FormatString("<div class=\"{1}\">{0}</div>", text, cssClassName);
	}

	public static void WriteHtmlLine(ref string buffer, string s)
	{
		WriteHtml(ref buffer, s + "<br>");
	}

	public static void WriteHtml(ref string buffer, string s)
	{
		buffer = buffer + s + "\n";
	}
}
