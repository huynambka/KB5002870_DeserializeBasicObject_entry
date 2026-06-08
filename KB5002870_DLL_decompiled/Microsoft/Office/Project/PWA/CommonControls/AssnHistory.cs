using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.PWA.StatusingLib;
using Microsoft.Office.Project.PWA.StatusingLib.NodeConsistencyMapping;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AssnHistory : Table
{
	private Guid _itemGuid;

	private AssnHistoryDataSet _historyDS;

	private string _tableCSSClass;

	private string _titleCSSClass;

	private string _detailsCSSClass;

	private string _commentsCSSClass;

	private PJContext _pjContext;

	private AssnHistoryItemType _itemtype;

	private TextConverter _textConv;

	private TimeSpan _utcOffset;

	private SQLMapping sqlmap;

	public Guid ItemGuid
	{
		get
		{
			return _itemGuid;
		}
		set
		{
			_itemGuid = value;
		}
	}

	public string TableCSSClass
	{
		get
		{
			return _tableCSSClass;
		}
		set
		{
			_tableCSSClass = value;
		}
	}

	public string TitleCSSClass
	{
		get
		{
			return _titleCSSClass;
		}
		set
		{
			_titleCSSClass = value;
		}
	}

	public string DetailsCSSClass
	{
		get
		{
			return _detailsCSSClass;
		}
		set
		{
			_detailsCSSClass = value;
		}
	}

	public string CommentsCSSClass
	{
		get
		{
			return _commentsCSSClass;
		}
		set
		{
			_commentsCSSClass = value;
		}
	}

	public AssnHistoryItemType ItemType
	{
		get
		{
			return _itemtype;
		}
		set
		{
			_itemtype = value;
		}
	}

	public virtual PJContext PjContext
	{
		get
		{
			bool found = false;
			if (_pjContext == null || _pjContext.IsDisposed)
			{
				PJContext pJContextForWebControl = WebControlPJContextHelper.GetPJContextForWebControl(this, out found);
				if (!found)
				{
					return pJContextForWebControl;
				}
				_pjContext = pJContextForWebControl;
			}
			return _pjContext;
		}
		set
		{
			_pjContext = value;
		}
	}

	public TextConverter TextConverter
	{
		get
		{
			if (_textConv == null)
			{
				_textConv = CreateDefaultTextConverter();
			}
			return _textConv;
		}
		set
		{
			_textConv = value;
		}
	}

	public AssnHistoryDataSet AssignmentHistoryDataSet
	{
		get
		{
			return _historyDS;
		}
		set
		{
			_historyDS = value;
		}
	}

	public AssnHistory()
	{
		_itemGuid = Guid.Empty;
		_itemtype = AssnHistoryItemType.Assignment;
		_tableCSSClass = "AssnHistoryControl";
		_titleCSSClass = "ms-textLarge AssnHistoryControl_TitleRow";
		_detailsCSSClass = "AssnHistoryControl_DetailsRow";
		_commentsCSSClass = "AssnHistoryControl_CommentsRow";
	}

	private string GetUpdateTypeLabel(byte label)
	{
		return label switch
		{
			0 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_UPDATELABEL_UPDATE"), 
			1 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_UPDATELABEL_REJECTIONREQUEST"), 
			2 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_UPDATELABEL_NEWTASK"), 
			3 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_UPDATELABEL_DELEGATION"), 
			4 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_UPDATELABEL_NEWASSN"), 
			5 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_UPDATELABEL_TEAMDELEGATION"), 
			6 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_UPDATELABEL_DELETETASK"), 
			7 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_UPDATELABEL_DELETEASSN"), 
			_ => string.Empty, 
		};
	}

	private string GetActionLabel(byte label)
	{
		return label switch
		{
			0 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_ACTIONLABEL_PENDING"), 
			1 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_ACTIONLABEL_ACCEPTED"), 
			2 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_ACTIONLABEL_REJECTED"), 
			_ => string.Empty, 
		};
	}

	private string GetCommentTypeLabel(byte label)
	{
		return label switch
		{
			0 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_COMMENTLABEL_SUBMITTED"), 
			1 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_COMMENTLABEL_APPROVED"), 
			2 => PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_COMMENTLABEL_REJECTED"), 
			_ => string.Empty, 
		};
	}

	protected override void OnInit(EventArgs e)
	{
		CssClass = _tableCSSClass;
	}

	protected override void OnPreRender(EventArgs e)
	{
		sqlmap = StatusingDataAccess.GetSQLMapping(PjContext);
		_utcOffset = PJUtility.CurrentTimeZoneOffset;
		if (_historyDS == null)
		{
			_historyDS = PjContext.PSI.StatusingWebService.ReadAssignmentHistory(_itemGuid, _itemtype);
		}
		if (_historyDS != null && _historyDS.History.Rows.Count > 0)
		{
			Guid guid = Guid.Empty;
			bool flag = false;
			TableCell tableCell = null;
			{
				foreach (AssnHistoryDataSet.HistoryRow item in _historyDS.History)
				{
					Guid aSSN_TRANS_UID = item.ASSN_TRANS_UID;
					if (guid != aSSN_TRANS_UID)
					{
						if (flag)
						{
							TableRow tableRow = new TableRow();
							TableRow tableRow2 = new TableRow();
							Rows.Add(tableRow);
							Rows.Add(tableRow2);
							tableRow.CssClass = _titleCSSClass;
							tableRow2.CssClass = _detailsCSSClass;
							TableCell tableCell2 = new TableCell();
							tableCell2.Text = string.Empty;
							tableCell2.ColumnSpan = 2;
							tableRow.Cells.Add(tableCell2);
							HtmlImage htmlImage = new HtmlImage();
							tableCell2.Controls.Add(htmlImage);
							htmlImage.Src = PJUtility.PWAImagePath("blank.gif");
							htmlImage.Attributes.Add("alt", string.Empty);
							htmlImage.Style.Add("width", "10px");
							htmlImage.Style.Add("height", "10px");
							TableCell tableCell3 = new TableCell();
							tableCell3.Text = string.Empty;
							tableCell3.ColumnSpan = 2;
							tableRow2.Cells.Add(tableCell3);
							HtmlImage htmlImage2 = new HtmlImage();
							tableCell3.Controls.Add(htmlImage2);
							htmlImage2.Src = PJUtility.PWAImagePath("blank.gif");
							htmlImage2.Attributes.Add("alt", string.Empty);
							htmlImage2.Style.Add("width", "10px");
							htmlImage2.Style.Add("height", "50px");
						}
						InitHeaderRow(item);
						guid = aSSN_TRANS_UID;
						flag = (item.ASSN_TRANS_TYPE_ENUM == 2 || item.ASSN_TRANS_TYPE_ENUM == 4) && item.ASSN_TRANS_ACTION_ENUM == 0;
						TableRow tableRow3 = new TableRow();
						tableRow3.CssClass = _commentsCSSClass;
						Rows.Add(tableRow3);
						tableCell = new TableCell();
						tableCell.ColumnSpan = 2;
						tableRow3.Cells.Add(tableCell);
					}
					RenderRowComments(tableCell, item);
				}
				return;
			}
		}
		ShowErrorMsg(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_NOHISTORY_LABEL"));
	}

	protected void InitHeaderRow(AssnHistoryDataSet.HistoryRow row)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		TableRow tableRow = new TableRow();
		TableRow tableRow2 = new TableRow();
		Rows.Add(tableRow);
		Rows.Add(tableRow2);
		tableRow.CssClass = _titleCSSClass;
		tableRow2.CssClass = _detailsCSSClass;
		ChangeLog changeLog = (row.IsASSN_CHANGE_DATANull() ? new ChangeLog() : ChangeLog.FromBytes(new ByteArray(row.ASSN_CHANGE_DATA)));
		ChangeLog changeLog2 = (row.IsTASK_CHANGE_DATANull() ? new ChangeLog() : ChangeLog.FromBytes(new ByteArray(row.TASK_CHANGE_DATA)));
		int wASSN_UPDATE_TRACKING_MODE = row.WASSN_UPDATE_TRACKING_MODE;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		byte aSSN_TRANS_ACTION_ENUM = row.ASSN_TRANS_ACTION_ENUM;
		byte aSSN_TRANS_TYPE_ENUM = row.ASSN_TRANS_TYPE_ENUM;
		stringBuilder.AppendFormat(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_TITLE_TEMPLATE"), GetUpdateTypeLabel(aSSN_TRANS_TYPE_ENUM), GetActionLabel(aSSN_TRANS_ACTION_ENUM));
		StatusUpdateType statusUpdateType = (StatusUpdateType)aSSN_TRANS_TYPE_ENUM;
		if (statusUpdateType == StatusUpdateType.Delegate || statusUpdateType == StatusUpdateType.TeamDelegate)
		{
			string arg = HttpUtility.HtmlEncode(row.RES_NAME);
			string arg2 = HttpUtility.HtmlEncode(row.IsRES_NAME_DELEGATEENull() ? PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_MISSING") : row.RES_NAME_DELEGATEE);
			stringBuilder2.AppendFormat(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_DELEGATETEXT_TEMPLATE"), arg, arg2);
			if (!row.IsASSN_TRANS_DELEGATE_DATENull())
			{
				sqlmap.GetPidName(251658252u, out var name, out var type);
				if (type != ConversionType.Invalid)
				{
					stringBuilder2.AppendFormat(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_DELEGATETEXT_TEMPLATE"), name, HttpUtility.HtmlEncode(TextConverter.ToString(type, PJUtility.ConvertUtcToLocal(row.ASSN_TRANS_DELEGATE_DATE, _utcOffset))));
				}
			}
		}
		else if (changeLog.Count > 0 || changeLog2.Count > 0)
		{
			bool flag = false;
			bool flag2 = false;
			double num = 0.0;
			double num2 = 0.0;
			Dictionary<uint, Change> dictionary = new Dictionary<uint, Change>(changeLog.Count);
			Dictionary<uint, Dictionary<DateTime, PeriodData>> dictionary2 = new Dictionary<uint, Dictionary<DateTime, PeriodData>>();
			Dictionary<Guid, CustomFieldChangeData> dictionary3 = new Dictionary<Guid, CustomFieldChangeData>(changeLog.Count);
			foreach (Change item in changeLog)
			{
				if (item.Value is PeriodData)
				{
					if (dictionary2.ContainsKey(item.Pid))
					{
						Dictionary<DateTime, PeriodData> dictionary4 = dictionary2[item.Pid];
						PeriodData value2 = (PeriodData)item.Value;
						if (dictionary4.ContainsKey(value2.Start))
						{
							dictionary4[value2.Start] = value2;
						}
						else
						{
							dictionary4.Add(value2.Start, value2);
						}
					}
					else
					{
						Dictionary<DateTime, PeriodData> dictionary5 = new Dictionary<DateTime, PeriodData>();
						PeriodData value3 = (PeriodData)item.Value;
						dictionary5.Add(value3.Start, value3);
						dictionary2.Add(item.Pid, dictionary5);
					}
				}
				else if (item.Value is CustomFieldChangeData)
				{
					CustomFieldChangeData value4 = (CustomFieldChangeData)item.Value;
					if (dictionary3.ContainsKey(value4.Pid))
					{
						dictionary3[value4.Pid] = value4;
					}
					else
					{
						dictionary3.Add(value4.Pid, value4);
					}
				}
				else if (dictionary.ContainsKey(item.Pid))
				{
					dictionary[item.Pid] = item;
				}
				else
				{
					dictionary.Add(item.Pid, item);
				}
			}
			foreach (Change item2 in changeLog2)
			{
				if (dictionary.ContainsKey(item2.Pid))
				{
					dictionary[item2.Pid] = item2;
				}
				else
				{
					dictionary.Add(item2.Pid, item2);
				}
			}
			if (dictionary2.Count > 0)
			{
				Dictionary<uint, Dictionary<DateTime, PeriodData>>.Enumerator enumerator3 = dictionary2.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					Dictionary<DateTime, PeriodData>.Enumerator enumerator4 = enumerator3.Current.Value.GetEnumerator();
					while (enumerator4.MoveNext())
					{
						PeriodData value6 = enumerator4.Current.Value;
						sqlmap.GetPidName(enumerator3.Current.Key, out var name2, out var _);
						DateTime start = value6.Start;
						DateTime dateTime = value6.End.AddTicks(-1L);
						if (start.Date == dateTime.Date)
						{
							stringBuilder2.AppendFormat(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_PERIODCHANGESINGLE_TEMPLATE"), name2, TextConverter.Date.ToString(start, DateFormatType.ShortDate), TextConverter.ToString(ConversionType.Work, value6.Value));
							continue;
						}
						stringBuilder2.AppendFormat(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_PERIODCHANGEMULTI_TEMPLATE"), name2, TextConverter.Date.ToString(start, DateFormatType.ShortDate), TextConverter.Date.ToString(dateTime, DateFormatType.ShortDate), TextConverter.ToString(ConversionType.Work, value6.Value));
					}
				}
			}
			if (dictionary.Count > 0)
			{
				Dictionary<uint, Change>.Enumerator enumerator5 = dictionary.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					Change value7 = enumerator5.Current.Value;
					string name3 = string.Empty;
					ConversionType type3 = ConversionType.Invalid;
					object obj = null;
					object obj2 = null;
					sqlmap.GetPidName(value7.Pid, out name3, out type3);
					obj = value7.Value;
					obj2 = value7.PreviousValue;
					if (value7.Pid == 251658274)
					{
						flag = true;
						num = (double)value7.Value;
					}
					if (value7.Pid == 251658250)
					{
						flag2 = true;
						num2 = (double)value7.Value;
					}
					if (type3 != ConversionType.Invalid)
					{
						string s = ConvertValueToString(obj, type3);
						string s2 = ConvertValueToString(obj2, type3);
						stringBuilder2.AppendFormat(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_DETAILSTEXT_TEMPLATE"), name3, HttpUtility.HtmlEncode(s2), HttpUtility.HtmlEncode(s));
					}
				}
			}
			if (dictionary3.Count > 0)
			{
				Dictionary<Guid, CustomFieldChangeData>.Enumerator enumerator6 = dictionary3.GetEnumerator();
				while (enumerator6.MoveNext())
				{
					CustomFieldChangeData value8 = enumerator6.Current.Value;
					string empty = string.Empty;
					ConversionType conversionType = ConversionType.Invalid;
					empty = value8.CFName;
					conversionType = CustomFieldConversionType(value8.Value, value8.CFType);
					if (conversionType != ConversionType.Invalid)
					{
						string text = ConvertValueToString(value8.Value, conversionType);
						if (text.Length > 50)
						{
							text = text.Substring(0, 50) + "...";
						}
						stringBuilder2.AppendFormat(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_DETAILSTEXT_TEMPLATE"), empty, string.Empty, HttpUtility.HtmlEncode(text));
					}
				}
			}
			if (wASSN_UPDATE_TRACKING_MODE == 2 && flag)
			{
				stringBuilder.AppendFormat(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_PCTCOMPLETE_TEMPLATE"), num.ToString(Thread.CurrentThread.CurrentCulture));
			}
			if ((wASSN_UPDATE_TRACKING_MODE == 3 || wASSN_UPDATE_TRACKING_MODE == 1) && flag2)
			{
				stringBuilder.AppendFormat(PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_ACTWORK_TEMPLATE"), TextConverter.ToString(ConversionType.Work, num2));
			}
		}
		DateTime dateTime2 = PJUtility.ConvertUtcToLocal(row.IsASSN_TRANS_UPDATE_DATENull() ? row.ASSN_TRANS_SUBMIT_DATE : row.ASSN_TRANS_UPDATE_DATE, _utcOffset);
		stringBuilder.Append(TextConverter.Date.ToString(dateTime2, DateFormatType.ShortDateTime));
		TableCell tableCell = new TableCell();
		tableCell.Text = stringBuilder.ToString();
		tableCell.ColumnSpan = 2;
		tableRow.Cells.Add(tableCell);
		TableCell tableCell2 = new TableCell();
		tableCell2.Text = PJUtility.GetLocalizedString("WEBCONTROLS_ASSNHISTORY_DETAILS_LABEL");
		tableRow2.Cells.Add(tableCell2);
		TableCell tableCell3 = new TableCell();
		tableCell3.Text = stringBuilder2.ToString();
		tableRow2.Cells.Add(tableCell3);
	}

	private ConversionType CustomFieldConversionType(object item, CustomField.LocalType cfType)
	{
		ConversionType result = ConversionType.Invalid;
		if (item != null)
		{
			switch (cfType)
			{
			case CustomField.LocalType.Duration:
				result = ConversionType.Duration;
				break;
			case CustomField.LocalType.Date:
			case CustomField.LocalType.FinishDate:
			case CustomField.LocalType.StartDate:
				result = ConversionType.Date;
				break;
			case CustomField.LocalType.Flag:
				result = ConversionType.BOOL;
				break;
			case CustomField.LocalType.Cost:
				result = ConversionType.Cost;
				break;
			case CustomField.LocalType.Text:
				result = ConversionType.String;
				break;
			case CustomField.LocalType.Number:
				result = ConversionType.Number;
				break;
			}
		}
		return result;
	}

	private string ConvertValueToString(object value, ConversionType propType)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (value != null && value is LookupTableValueData)
		{
			return ConvertValueToString(((LookupTableValueData)value).LTValue, propType);
		}
		if (value != null && value is List<LookupTableValueData>)
		{
			List<LookupTableValueData> list = (List<LookupTableValueData>)value;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < list.Count; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(ConvertValueToString(list[i].LTValue, propType));
			}
			return stringBuilder.ToString();
		}
		if (value != null && value is RelTime && ConversionType.Duration == propType)
		{
			value = ((RelTime)value).Units;
		}
		return TextConverter.ToString(propType, value);
	}

	protected void RenderRowComments(TableCell tdComments, AssnHistoryDataSet.HistoryRow row)
	{
		byte aSSN_TRANS_COMMENT_TYPE_ENUM = row.ASSN_TRANS_COMMENT_TYPE_ENUM;
		DateTime dateTime = PJUtility.ConvertUtcToLocal(row.ASSN_TRANS_DATE_ENTERED, _utcOffset);
		string text = HttpUtility.HtmlEncode(row.RES_NAME);
		string text2 = HttpUtility.HtmlEncode(row.ASSN_TRANS_COMMENT).Replace("\n", "<br>");
		string text3 = PJUtility.FormatString("<div class=\"ms-textLarge\">{0}: {1} &lt;{2}&gt;</div><div style=\"padding-{4}: 15px;\">{3}</div>", GetCommentTypeLabel(aSSN_TRANS_COMMENT_TYPE_ENUM), TextConverter.Date.ToString(dateTime, DateFormatType.ShortDateTime), text, text2, PJContext.Current.LanguageDirection.left);
		tdComments.Controls.Add(new LiteralControl(text3));
	}

	protected void ShowErrorMsg(string msg)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.BorderStyle = BorderStyle.Solid;
		tableCell.BorderWidth = Unit.Pixel(1);
		tableCell.Style.Add(HtmlTextWriterStyle.Padding, "5px");
		tableCell.CssClass = "ms-error";
		tableCell.Text = HttpUtility.HtmlEncode(msg);
		tableRow.Cells.Add(tableCell);
		Rows.Add(tableRow);
	}

	private TextConverter CreateDefaultTextConverter()
	{
		TextConverter textConverter = new TextConverter(PjContext);
		textConverter.Date.DefaultFormat = DateFormatType.ShortDateTime;
		textConverter.Work.DefaultFormat = WorkFormatType.Hours;
		textConverter.Duration.DefaultFormat = DurationFormatType.Hours;
		textConverter.SetCurrency(PjContext.ServerCurrency);
		textConverter.Configuration.UtcOffsetTicks = PJUtility.CurrentTimeZoneOffset.Ticks;
		return textConverter;
	}
}
