using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PWAViewManager : ViewManager
{
	private string _outlineColumn;

	private PJContext _pjContext;

	private bool _showOutlineColumnAsLink;

	public string OutlineColumn
	{
		get
		{
			return _outlineColumn;
		}
		set
		{
			_outlineColumn = value;
		}
	}

	public bool ShowOutlineColumnAsLink
	{
		get
		{
			return _showOutlineColumnAsLink;
		}
		set
		{
			_showOutlineColumnAsLink = value;
		}
	}

	public PWAViewManager(PJContext pjContext)
	{
		_pjContext = pjContext;
	}

	private PWAViewReportField[] GetFieldArrayFromFieldList(string fieldList)
	{
		string pattern = "([+#@]+)?([a-zA-Z_]+)(\\[(.*)])?(<([0-9]+)>)?({([0-9]+)})?";
		string[] array = fieldList.Split(',');
		PWAViewReportField[] array2 = new PWAViewReportField[array.Length];
		Regex regex = new Regex(pattern);
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = new PWAViewReportField();
			Match match = regex.Match(array[i]);
			array2[i].SQLName = match.Groups[2].Value;
			if (match.Groups[4].Success)
			{
				array2[i].Name = match.Groups[4].Value;
			}
			if (match.Groups[6].Success)
			{
				array2[i].ConvType = int.Parse(match.Groups[6].Value, CultureInfo.InvariantCulture);
			}
			if (match.Groups[1].Success)
			{
				switch (match.Groups[1].Value)
				{
				case "++":
					array2[i].Editable = true;
					array2[i].SuperEditable = true;
					break;
				case "+":
					array2[i].Editable = true;
					break;
				case "@":
					array2[i].IsCustomField = 1;
					break;
				case "#":
					OutlineColumn = array2[i].SQLName;
					array2[i].ConvType = 30;
					break;
				}
			}
			if (match.Groups[8].Success)
			{
				array2[i].AutoSize = 0;
				array2[i].Width = int.Parse(match.Groups[8].Value, CultureInfo.InvariantCulture);
			}
			else
			{
				array2[i].AutoSize = 1;
			}
		}
		return array2;
	}

	public static string GenerateFieldListForAXGrid(IEnumerable<PWAViewReportField> fields, bool showOutlineColumnAsLink, string outlineColumnName)
	{
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (PWAViewReportField field in fields)
		{
			if (field == null)
			{
				continue;
			}
			if (field.IsCustomField == 1)
			{
				stringBuilder.Append(field.SQLName);
			}
			else if (field.IsCustomField == 2)
			{
				stringBuilder.Append("@" + field.FieldUID.ToString());
			}
			else if (field.SQLName == outlineColumnName)
			{
				stringBuilder.Append("#" + field.SQLName + "[" + field.Name + "]");
				stringBuilder.Append(showOutlineColumnAsLink ? "<30>" : ((field.ConvType > 0) ? ("<" + field.ConvType + ">") : string.Empty));
				flag = true;
			}
			else
			{
				if (field.Editable)
				{
					stringBuilder.Append("+");
				}
				if (field.SuperEditable)
				{
					stringBuilder.Append("+");
				}
				stringBuilder.Append(field.SQLName + "[" + field.Name + "]");
				if (field.ConvType > 0)
				{
					stringBuilder.Append("<" + field.ConvType + ">");
				}
			}
			if (field.AutoSize == 0)
			{
				stringBuilder.Append("{" + field.Width + "}");
			}
			stringBuilder.Append(string.Concat("/", field.FieldUID, "\\"));
		}
		string text = stringBuilder.ToString().Substring(1);
		if (!flag)
		{
			text = "#" + text;
		}
		return text;
	}

	public string GetFieldListForAXGrid()
	{
		return GenerateFieldListForAXGrid(base.Fields, ShowOutlineColumnAsLink, OutlineColumn);
	}

	public XmlGridColumn InitGridColumnFromViewField(PWAViewReportField field)
	{
		return InitGridColumnFromViewField(field, DurationFormatType.Days, WorkFormatType.Days, DateFormatType.ShortDate);
	}

	public XmlGridColumn InitGridColumnFromViewField(PWAViewReportField field, DurationFormatType durationFormat, WorkFormatType workFormat, DateFormatType dateFormat)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		string empty = string.Empty;
		string text = HttpUtility.HtmlEncode(field.Name);
		empty = ((field.IsCustomField <= 0) ? field.SQLName : field.FieldUID.ToString());
		switch ((ConversionType)field.ConvType)
		{
		case ConversionType.BOOL:
		case ConversionType.YesNo:
			return new XmlGridCheckboxColumn(empty, text, empty, editable: true, _pjContext);
		case ConversionType.Percent:
		case ConversionType.Cost:
		case ConversionType.Units:
		case ConversionType.Number:
		case ConversionType.Double:
		case ConversionType.Word:
		case ConversionType.Time:
		case ConversionType.Long:
		case ConversionType.PercentWithDecimals:
			return new XmlGridNumericColumn(empty, text, empty, editable: true, (ConversionType)field.ConvType, _pjContext);
		case ConversionType.Duration:
			return new XmlGridNumericColumn(empty, text, empty, editable: true, ConversionType.Duration, durationFormat, WorkFormatType.Invalid, _pjContext);
		case ConversionType.Work:
			return new XmlGridNumericColumn(empty, text, empty, editable: true, ConversionType.Work, DurationFormatType.Invalid, workFormat, _pjContext);
		case ConversionType.Date:
		case ConversionType.FinishDate:
			return new XmlGridDateColumn(empty, text, empty, editable: true, dateFormat, (ConversionType)field.ConvType, _pjContext);
		case ConversionType.String:
		case ConversionType.Link:
		case ConversionType.HyperlinkFriendlyName:
		case ConversionType.HyperlinkLocation:
		case ConversionType.HyperlinkHRef:
			return new XmlGridTextColumn(empty, text, empty, editable: true, _pjContext);
		default:
			throw new ArgumentException(PJUtility.FormatString("ViewManager doesn't know how to create an XmlGridColumn object based on:\nConversionType: {0}\nName: {1}\nSQLName: {2}", (ConversionType)field.ConvType, text, field.SQLName), "field");
		}
	}

	public void InitViewReportInfo(string fieldList)
	{
		base.Fields = GetFieldArrayFromFieldList(fieldList);
		base.ViewType = ViewConstants.ViewType.NONE;
		base.DividerPosition = 300;
		base.TimeStampUID = PSUtility.NewSequentialUid();
	}

	public bool InitViewReportInfo(PWAViewReportsDataSet viewReportDS, Guid viewUID, int lcid)
	{
		if (viewUID == Guid.Empty || viewReportDS == null || viewReportDS.ViewReports == null || viewReportDS.ViewReports.Count == 0)
		{
			base.ViewReportDS = new PWAViewReportsDataSet();
			base.Fields = new PWAViewReportField[0];
			return false;
		}
		return base.InitViewReportInfo(viewReportDS, viewUID, lcid, normalizeCustomFieldNames: false);
	}

	public bool InitViewReportInfoForTimesheet(Guid tsUID, Guid viewUID, int lcid)
	{
		bool r = true;
		if (tsUID == Guid.Empty)
		{
			throw new ArgumentException("tsUID");
		}
		PWAViewReportsDataSet viewInfo = null;
		_pjContext.TryPSITag(1853012u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			viewInfo = psi.ViewWebService.ReadTimesheetView(tsUID, viewUID);
		}, delegate
		{
			r = false;
		}, () => false);
		if (r)
		{
			return InitViewReportInfo(viewInfo, viewUID, lcid);
		}
		return false;
	}

	public bool InitViewReportInfo(Guid viewUID, int lcid)
	{
		return InitViewReportInfo(LoadViewReportDS(viewUID), viewUID, lcid);
	}

	private PWAViewReportsDataSet LoadViewReportDS(Guid viewUID)
	{
		PWAViewReportsDataSet r = null;
		_pjContext.TryPSITag(1853013u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			r = psi.ViewWebService.ReadView(viewUID);
		}, delegate
		{
			r = null;
		}, () => false);
		return r;
	}

	public bool InitViewReportInfoForPreview(Guid viewUID, int lcid)
	{
		PWAViewReportsDataSet viewReportDS = LoadViewReportDS(viewUID);
		bool flag = InitViewReportInfo(viewReportDS, viewUID, lcid);
		if (flag)
		{
			base.Fields = base.Fields.Where((PWAViewReportField field) => !OmitFieldForPreview(field.SQLName)).ToArray();
			base.Fields.Apply(delegate(PWAViewReportField field)
			{
				if (field.SQLName == "TASK_SCHED_START" || field.SQLName == "TASK_SCHED_FINISH" || field.SQLName == "TASK_SCHED_DUR")
				{
					field.FieldUID = PSUtility.NewSequentialUid();
					field.Name = PJUtility.GetLocalizedString("VIEWMANAGER_PREVIOUS_TEXT", field.Name);
					field.SQLName += "_PREVIOUS";
				}
			});
			base.FilterXml = string.Empty;
		}
		return flag;
	}

	private bool OmitFieldForPreview(string field)
	{
		switch (field)
		{
		case "TASK_RTF_NOTES":
		case "TASK_IS_EFFORT_DRIVEN":
			return true;
		default:
			return false;
		}
	}
}
