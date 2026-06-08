using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02001FE6 RID: 8166
	internal class DatePicker
	{
		// Token: 0x170060BA RID: 24762
		// (get) Token: 0x0601421E RID: 82462 RVA: 0x007CBEA8 File Offset: 0x007CA0A8
		// (set) Token: 0x0601421F RID: 82463 RVA: 0x007CBEB0 File Offset: 0x007CA0B0
		public bool DateOnly
		{
			get
			{
				return this.m_dateOnly;
			}
			set
			{
				this.m_dateOnly = value;
			}
		}

		// Token: 0x06014220 RID: 82464 RVA: 0x007CBEBC File Offset: 0x007CA0BC
		public DatePicker()
		{
			this.SelectedDayStyle = this.m_cssClassDayCenter;
			this.m_clusterImage = SPUtility.GetThemedImageUrl(SPUtility.ContextImagesRoot + "spcommon.png", "spcommon");
		}

		// Token: 0x06014221 RID: 82465 RVA: 0x007CC0F6 File Offset: 0x007CA2F6
		public DatePicker(Control parentControl)
			: this()
		{
			this.m_parentControl = parentControl;
		}

		// Token: 0x170060BB RID: 24763
		// (get) Token: 0x06014222 RID: 82466 RVA: 0x007CC105 File Offset: 0x007CA305
		// (set) Token: 0x06014223 RID: 82467 RVA: 0x007CC10D File Offset: 0x007CA30D
		public int LangId
		{
			get
			{
				return this.m_langId;
			}
			set
			{
				this.m_langId = value;
			}
		}

		// Token: 0x170060BC RID: 24764
		// (get) Token: 0x06014224 RID: 82468 RVA: 0x007CC116 File Offset: 0x007CA316
		internal CultureInfo LanguageCulture
		{
			get
			{
				if (this.m_LanguageCulture == null)
				{
					this.m_LanguageCulture = new CultureInfo(this.LangId, false);
				}
				return this.m_LanguageCulture;
			}
		}

		// Token: 0x170060BD RID: 24765
		// (set) Token: 0x06014225 RID: 82469 RVA: 0x007CC138 File Offset: 0x007CA338
		public string ImageDirName
		{
			set
			{
				this.m_imageDirName = SPHttpUtility.UrlPathEncode(value, true);
				this.m_invisibleImage = this.m_imageDirName + "blank.gif";
				this.m_backImage = this.m_imageDirName + "pickback.gif";
				this.m_forwardImage = this.m_imageDirName + "pickforward.gif";
			}
		}

		// Token: 0x170060BE RID: 24766
		// (get) Token: 0x06014226 RID: 82470 RVA: 0x007CC194 File Offset: 0x007CA394
		// (set) Token: 0x06014227 RID: 82471 RVA: 0x007CC19C File Offset: 0x007CA39C
		public string OnClickScriptHandler
		{
			get
			{
				return this.m_dayScriptName;
			}
			set
			{
				string text = SPStringUtility.RemoveNonAlphaNumericChars(value);
				if (!string.IsNullOrEmpty(text))
				{
					this.m_dayScriptName = text;
				}
			}
		}

		// Token: 0x170060BF RID: 24767
		// (get) Token: 0x06014228 RID: 82472 RVA: 0x007CC1BF File Offset: 0x007CA3BF
		// (set) Token: 0x06014229 RID: 82473 RVA: 0x007CC1C7 File Offset: 0x007CA3C7
		public string PrevMonthText
		{
			get
			{
				return this.m_prevNavText;
			}
			set
			{
				this.m_prevNavText = value;
			}
		}

		// Token: 0x170060C0 RID: 24768
		// (get) Token: 0x0601422A RID: 82474 RVA: 0x007CC1D0 File Offset: 0x007CA3D0
		// (set) Token: 0x0601422B RID: 82475 RVA: 0x007CC1D8 File Offset: 0x007CA3D8
		public string NextMonthText
		{
			get
			{
				return this.m_nextNavText;
			}
			set
			{
				this.m_nextNavText = value;
			}
		}

		// Token: 0x170060C1 RID: 24769
		// (get) Token: 0x0601422C RID: 82476 RVA: 0x007CC1E1 File Offset: 0x007CA3E1
		// (set) Token: 0x0601422D RID: 82477 RVA: 0x007CC1E9 File Offset: 0x007CA3E9
		public int StartMonthOffset
		{
			get
			{
				return this.m_StartMonthOffset;
			}
			set
			{
				if (value > -13 && value <= 0)
				{
					this.m_StartMonthOffset = value;
				}
			}
		}

		// Token: 0x170060C2 RID: 24770
		// (get) Token: 0x0601422E RID: 82478 RVA: 0x007CC1FB File Offset: 0x007CA3FB
		// (set) Token: 0x0601422F RID: 82479 RVA: 0x007CC203 File Offset: 0x007CA403
		public int EndMonthOffset
		{
			get
			{
				return this.m_EndMonthOffset;
			}
			set
			{
				if (value >= 0 && value < 13)
				{
					this.m_EndMonthOffset = value;
				}
			}
		}

		// Token: 0x170060C3 RID: 24771
		// (get) Token: 0x06014230 RID: 82480 RVA: 0x007CC215 File Offset: 0x007CA415
		// (set) Token: 0x06014231 RID: 82481 RVA: 0x007CC21D File Offset: 0x007CA41D
		public int MinJDay
		{
			get
			{
				return this.m_minJDay;
			}
			set
			{
				this.m_minJDay = value;
			}
		}

		// Token: 0x170060C4 RID: 24772
		// (get) Token: 0x06014232 RID: 82482 RVA: 0x007CC226 File Offset: 0x007CA426
		// (set) Token: 0x06014233 RID: 82483 RVA: 0x007CC22E File Offset: 0x007CA42E
		public int MaxJDay
		{
			get
			{
				return this.m_maxJDay;
			}
			set
			{
				this.m_maxJDay = value;
			}
		}

		// Token: 0x170060C5 RID: 24773
		// (get) Token: 0x06014234 RID: 82484 RVA: 0x007CC237 File Offset: 0x007CA437
		// (set) Token: 0x06014235 RID: 82485 RVA: 0x007CC23F File Offset: 0x007CA43F
		public bool ShowNextPrevNavigation
		{
			get
			{
				return this.m_bShowNextPrevNavigation;
			}
			set
			{
				this.m_bShowNextPrevNavigation = value;
			}
		}

		// Token: 0x170060C6 RID: 24774
		// (get) Token: 0x06014236 RID: 82486 RVA: 0x007CC248 File Offset: 0x007CA448
		// (set) Token: 0x06014237 RID: 82487 RVA: 0x007CC250 File Offset: 0x007CA450
		public bool ShowFooter
		{
			get
			{
				return this.m_bShowFooter;
			}
			set
			{
				this.m_bShowFooter = value;
			}
		}

		// Token: 0x170060C7 RID: 24775
		// (get) Token: 0x06014238 RID: 82488 RVA: 0x007CC259 File Offset: 0x007CA459
		// (set) Token: 0x06014239 RID: 82489 RVA: 0x007CC261 File Offset: 0x007CA461
		public bool ShowWeekNumber
		{
			get
			{
				return this.m_bShowWeekNumber;
			}
			set
			{
				this.m_bShowWeekNumber = value;
			}
		}

		// Token: 0x170060C8 RID: 24776
		// (get) Token: 0x0601423A RID: 82490 RVA: 0x007CC26A File Offset: 0x007CA46A
		// (set) Token: 0x0601423B RID: 82491 RVA: 0x007CC272 File Offset: 0x007CA472
		public bool ShowNotThisMonthDays
		{
			get
			{
				return this.m_bShowNotThisMonthDays;
			}
			set
			{
				this.m_bShowNotThisMonthDays = value;
			}
		}

		// Token: 0x170060C9 RID: 24777
		// (get) Token: 0x0601423C RID: 82492 RVA: 0x007CC27B File Offset: 0x007CA47B
		internal string CssClassDatePicker
		{
			get
			{
				return this.m_cssClassDatePicker;
			}
		}

		// Token: 0x170060CA RID: 24778
		// (get) Token: 0x0601423D RID: 82493 RVA: 0x007CC283 File Offset: 0x007CA483
		internal string CssClassMonthName
		{
			get
			{
				return this.m_cssClassMonthName;
			}
		}

		// Token: 0x170060CB RID: 24779
		// (get) Token: 0x0601423E RID: 82494 RVA: 0x007CC28B File Offset: 0x007CA48B
		// (set) Token: 0x0601423F RID: 82495 RVA: 0x007CC293 File Offset: 0x007CA493
		internal DateTime DateTime { get; set; }

		// Token: 0x170060CC RID: 24780
		// (get) Token: 0x06014240 RID: 82496 RVA: 0x007CC29C File Offset: 0x007CA49C
		// (set) Token: 0x06014241 RID: 82497 RVA: 0x007CC2A4 File Offset: 0x007CA4A4
		public DateOptions DateTimeOptions
		{
			get
			{
				return this.m_dopt;
			}
			set
			{
				this.m_dopt = value;
				this.m_bInit = false;
			}
		}

		// Token: 0x170060CD RID: 24781
		// (get) Token: 0x06014242 RID: 82498 RVA: 0x007CC2B4 File Offset: 0x007CA4B4
		// (set) Token: 0x06014243 RID: 82499 RVA: 0x007CC2BC File Offset: 0x007CA4BC
		public short FirstWeekOfYear
		{
			get
			{
				return this.m_FirstWeekOfYear;
			}
			set
			{
				this.m_FirstWeekOfYear = value;
			}
		}

		// Token: 0x170060CE RID: 24782
		// (get) Token: 0x06014244 RID: 82500 RVA: 0x007CC2C5 File Offset: 0x007CA4C5
		// (set) Token: 0x06014245 RID: 82501 RVA: 0x007CC2CD File Offset: 0x007CA4CD
		public bool Time24
		{
			get
			{
				return this.m_bTime24;
			}
			set
			{
				this.m_bTime24 = value;
			}
		}

		// Token: 0x06014246 RID: 82502 RVA: 0x007CC2D8 File Offset: 0x007CA4D8
		protected void Init()
		{
			if (this.m_bInit)
			{
				return;
			}
			if (this.m_dopt == null)
			{
				this.m_dopt = new DateOptions(null, SPCalendarType.None, null, null, null, null, null);
			}
			this.m_Today = this.m_dopt.Today;
			this.m_SelectedDate = this.m_dopt.SelectedDate;
			this.m_DayNames = this.m_dopt.GetDaysSuperShortAbbreviation();
			this.m_DayFullNames = this.m_dopt.DayNames;
			this.m_bNeedDirections = string.Compare(SPResource.GetString(this.LanguageCulture, "DirectionDirValue", new object[0]), "rtl", StringComparison.OrdinalIgnoreCase) == 0;
			this.m_forwardstr = SPResource.GetString(this.LanguageCulture, "DatePickerNextMonth", new object[0]);
			this.m_backstr = SPResource.GetString(this.LanguageCulture, "DatePickerPreviousMonth", new object[0]);
			this.m_acronymstr = SPResource.GetString(this.LanguageCulture, "DatePickerWeekAcronym", new object[0]);
			this.m_bInit = true;
		}

		// Token: 0x06014247 RID: 82503 RVA: 0x007CC3D1 File Offset: 0x007CA5D1
		private static string GetMoveToDateFormat(string formatPlaceholder)
		{
			if (ScriptLink.IsRegistered("datepicker.js", false, false))
			{
				return "DP_MoveToDate('" + formatPlaceholder + "');";
			}
			return "MoveToDate('" + formatPlaceholder + "');";
		}

		// Token: 0x170060CF RID: 24783
		// (get) Token: 0x06014248 RID: 82504 RVA: 0x007CC402 File Offset: 0x007CA602
		private static string WeekNumberSelectedLink
		{
			get
			{
				return "<div class=\"{0}\"><a href=\"javascript:" + DatePicker.GetMoveToDateFormat("{2}") + "\">{1}</a></div>";
			}
		}

		// Token: 0x170060D0 RID: 24784
		// (get) Token: 0x06014249 RID: 82505 RVA: 0x007CC41D File Offset: 0x007CA61D
		private static string AccessibleClass14
		{
			get
			{
				return "ms-offscreen";
			}
		}

		// Token: 0x170060D1 RID: 24785
		// (get) Token: 0x0601424A RID: 82506 RVA: 0x007CC424 File Offset: 0x007CA624
		private static string AccessibleClass15
		{
			get
			{
				return "ms-accessible";
			}
		}

		// Token: 0x170060D2 RID: 24786
		// (get) Token: 0x0601424B RID: 82507 RVA: 0x007CC42B File Offset: 0x007CA62B
		protected string CellFormatTD
		{
			get
			{
				if (this.m_suppressPostbackScript)
				{
					return "<td class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\"  onclick=\"javascript:{5}('{2}')\" {6} ><a href=\"javascript:void(0);\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";
				}
				if (this.m_dateOnly)
				{
					return "<td class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\"  onclick=\"javascript:{5}('{2}')\" {6} ><a href=\"javascript:{5}('{2}')\" role=\"button\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";
				}
				return "<td class=\"{0}\" onmouseover=\"DatePickerMouse(this, '{1}');\" onmouseout=\"DatePickerMouse(this, '{0}');\"  onmousedown=\"javascript:{5}('{2}', this)\" {6} ><a href=\"javascript:void(0);\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";
			}
		}

		// Token: 0x170060D3 RID: 24787
		// (get) Token: 0x0601424C RID: 82508 RVA: 0x007CC44E File Offset: 0x007CA64E
		protected string CellAccessibleClass
		{
			get
			{
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					return DatePicker.AccessibleClass15;
				}
				return DatePicker.AccessibleClass14;
			}
		}

		// Token: 0x0601424D RID: 82509 RVA: 0x007CC464 File Offset: 0x007CA664
		public virtual void RenderAsHtml(StringBuilder st)
		{
			this.Init();
			this.m_MonthInfo = new SimpleDate[this.m_EndMonthOffset - this.m_StartMonthOffset + 3];
			SimpleDate simpleDate = this.m_SelectedDate;
			for (int i = -1; i >= this.m_StartMonthOffset - 1; i--)
			{
				simpleDate = this.m_SelectedDate;
				try
				{
					simpleDate = this.m_dopt.AddMonths(simpleDate, i);
					if (!SPIntlCal.IsLocalDateValid(this.m_dopt.CalendarType, ref simpleDate, this.m_dopt.HijriAdjustment))
					{
						simpleDate.Year = -1;
					}
				}
				catch (ArgumentOutOfRangeException)
				{
					simpleDate.Year = -1;
				}
				this.m_MonthInfo[i - this.m_StartMonthOffset + 1] = simpleDate;
			}
			for (int i = 0; i <= this.m_EndMonthOffset + 1; i++)
			{
				simpleDate = this.m_SelectedDate;
				try
				{
					simpleDate = this.m_dopt.AddMonths(simpleDate, i);
					if (!SPIntlCal.IsLocalDateValid(this.m_dopt.CalendarType, ref simpleDate, this.m_dopt.HijriAdjustment))
					{
						simpleDate.Year = -1;
					}
				}
				catch (ArgumentOutOfRangeException)
				{
					simpleDate.Year = -1;
				}
				this.m_MonthInfo[i - this.m_StartMonthOffset + 1] = simpleDate;
			}
			for (int i = this.m_StartMonthOffset; i <= this.m_EndMonthOffset; i++)
			{
				if (this.m_MonthInfo[i - this.m_StartMonthOffset + 1].Year > 0)
				{
					this.RenderMonthAsHtml(st, i);
				}
			}
		}

		// Token: 0x170060D4 RID: 24788
		// (set) Token: 0x0601424E RID: 82510 RVA: 0x007CC5E0 File Offset: 0x007CA7E0
		internal bool SuppressPostbackScript
		{
			set
			{
				this.m_suppressPostbackScript = value;
			}
		}

		// Token: 0x0601424F RID: 82511 RVA: 0x007CC5EC File Offset: 0x007CA7EC
		private void RenderMonthAsHtml(StringBuilder st, int offset)
		{
			SimpleDate simpleDate = this.m_MonthInfo[offset - this.m_StartMonthOffset + 1];
			if (simpleDate.Year < 0)
			{
				return;
			}
			int num = SPIntlCal.DaysInLocalMonth(this.m_dopt.CalendarType, ref simpleDate, this.m_dopt.HijriAdjustment);
			if (offset == 0 && !this.m_suppressPostbackScript)
			{
				string text = string.Concat(new string[]
				{
					"g_currentID=\"",
					this.m_SelectedDate.Year.ToString("0000", CultureInfo.InvariantCulture),
					this.m_SelectedDate.Month.ToString("00", CultureInfo.InvariantCulture),
					this.m_SelectedDate.Day.ToString("00", CultureInfo.InvariantCulture),
					"\";"
				});
				if (this.m_parentControl != null)
				{
					SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this.m_parentControl), base.GetType(), "__datepicker__", text);
				}
				else
				{
					SPPageContentManager.RegisterStartupScript(HttpContext.Current.Handler as Page, base.GetType(), "__datepicker__", text);
				}
			}
			st.AppendFormat("\r<div id=\"{0}\" style=\"display:{1} {2} \" >\r", this.GetDivName(offset), (offset == 0) ? "block" : "none", this.m_bNeedDirections ? "; direction:rtl " : "; direction:ltr ");
			st.Append("<div class='ms-datepickerouter'> <div class='ms-quickLaunch'>");
			string text2 = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\" class=\"{0}\"  nowrap=\"nowrap\" ><a href='#' role=\"text\" onclick='MoveToViewDate(\"\",\"month\");return false;'>{1}</a></td>\r", new object[]
			{
				this.m_cssClassMonthName,
				string.Format(CultureInfo.InvariantCulture, this.m_headerformat, new object[] { this.m_dopt.GetMonthYearString(simpleDate) })
			});
			this.RenderPickerHeaderAsHtml(st, offset, text2, "datepicker");
			st.Append(string.Format(CultureInfo.InvariantCulture, "<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{0}\">\r", new object[] { this.m_cssClassDatePicker }));
			this.RenderDaysAsHtml(st, ref simpleDate, num);
			this.RenderFooterAsHtml(st, this.m_bShowWeekNumber ? 9 : 8);
			if (!this.m_dateOnly)
			{
				this.RenderTimeAsHtml(st, this.m_bShowWeekNumber ? 9 : 8, offset);
			}
			st.Append("</table>\r");
			st.Append("</div></div>");
			st.Append("</div></div>");
		}

		// Token: 0x06014250 RID: 82512 RVA: 0x007CC84C File Offset: 0x007CAA4C
		protected string GetDivName(int offset)
		{
			string text = "DatePickerDiv";
			if (offset < 0)
			{
				text = text + "M" + (-offset).ToString(CultureInfo.InvariantCulture);
			}
			else if (offset > 0)
			{
				text = text + "P" + offset.ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x06014251 RID: 82513 RVA: 0x007CC8A0 File Offset: 0x007CAAA0
		public void PreRender()
		{
			this.m_hoursDropDown = new DropDownList();
			this.m_hoursDropDown.CssClass = this.m_cssClassButton;
			this.m_minutesDropDown = new DropDownList();
			this.m_minutesDropDown.CssClass = this.m_cssClassButton;
			this.m_minutesDropDown.DataSource = this.m_minutes;
			this.m_minutesDropDown.DataBind();
			this.m_DoneButton = new Button();
			this.m_DoneButton.CssClass = this.m_cssClassEmphaisButton;
			this.m_DoneButton.Text = SPResource.GetString(this.LanguageCulture, "PageStateOkButton", new object[0]);
		}

		// Token: 0x06014252 RID: 82514 RVA: 0x007CC940 File Offset: 0x007CAB40
		protected void RenderPickerHeaderAsHtml(StringBuilder str, int offset, string headerstring, string picker)
		{
			SimpleDate simpleDate = this.m_MonthInfo[offset - this.m_StartMonthOffset];
			string text4;
			if (simpleDate.Year > -1 && this.m_bShowNextPrevNavigation)
			{
				SPContext spcontext = SPContext.Current;
				bool flag = false;
				if (spcontext != null && spcontext.Web != null && spcontext.Web.UIVersion >= 15)
				{
					flag = true;
				}
				string text = this.m_backstr + " " + ((picker == "datepicker") ? this.m_dopt.GetMonthYearString(simpleDate) : this.m_dopt.GetYearString(simpleDate));
				string text2 = (flag ? (this.m_bNeedDirections ? "ms-pagearrow-right" : "ms-pagearrow-left") : "");
				string text3 = (flag ? (this.m_bNeedDirections ? "ms-pagearrow-right-icon" : "ms-pagearrow-left-icon") : "");
				if (offset == this.m_StartMonthOffset)
				{
					int num = this.m_SelectedDate.Day;
					if (num > simpleDate.Day)
					{
						num = simpleDate.Day;
					}
					text4 = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r", new object[]
					{
						string.Format(CultureInfo.InvariantCulture, DatePicker.GetMoveToDateFormat("{0}"), new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.GetSerializedDayString(simpleDate)) }),
						string.IsNullOrEmpty(this.m_prevNavText) ? string.Format(CultureInfo.InvariantCulture, this.m_defaultPrevNavText, new object[]
						{
							text,
							flag ? this.m_clusterImage : (this.m_bNeedDirections ? this.m_forwardImage : this.m_backImage),
							text3
						}) : SPHttpUtility.HtmlEncode(this.m_prevNavText),
						"&lt;",
						text,
						text2
					});
				}
				else
				{
					string text5 = simpleDate.Year.ToString("0000", CultureInfo.InvariantCulture) + simpleDate.Month.ToString("00", CultureInfo.InvariantCulture) + "01";
					text4 = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r", new object[]
					{
						string.Format(CultureInfo.InvariantCulture, "HideUnhide('{0}','{1}','{2}');", new object[]
						{
							this.GetDivName(offset),
							this.GetDivName(offset - 1),
							text5
						}),
						string.IsNullOrEmpty(this.m_prevNavText) ? string.Format(CultureInfo.InvariantCulture, this.m_defaultPrevNavText, new object[]
						{
							text,
							flag ? this.m_clusterImage : (this.m_bNeedDirections ? this.m_forwardImage : this.m_backImage),
							text3
						}) : SPHttpUtility.HtmlEncode(this.m_prevNavText),
						"&lt;",
						text,
						text2
					});
				}
			}
			else
			{
				text4 = "<td>&#160;</td>";
			}
			SimpleDate simpleDate2 = this.m_MonthInfo[offset - this.m_StartMonthOffset + 2];
			string text9;
			if (simpleDate2.Year > -1 && this.m_bShowNextPrevNavigation)
			{
				SPContext spcontext2 = SPContext.Current;
				bool flag2 = false;
				if (spcontext2 != null && spcontext2.Web != null && spcontext2.Web.UIVersion >= 15)
				{
					flag2 = true;
				}
				string text6 = this.m_forwardstr + " " + ((picker == "datepicker") ? this.m_dopt.GetMonthYearString(simpleDate2) : this.m_dopt.GetYearString(simpleDate2));
				string text7 = (flag2 ? (this.m_bNeedDirections ? "ms-pagearrow-left" : "ms-pagearrow-right") : "");
				string text8 = (flag2 ? (this.m_bNeedDirections ? "ms-pagearrow-left-icon" : "ms-pagearrow-right-icon") : "");
				if (offset == this.m_EndMonthOffset)
				{
					int num2 = this.m_SelectedDate.Day;
					if (num2 > simpleDate2.Day)
					{
						num2 = simpleDate2.Day;
					}
					text9 = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r", new object[]
					{
						string.Format(CultureInfo.InvariantCulture, DatePicker.GetMoveToDateFormat("{0}"), new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.GetSerializedDayString(simpleDate2)) }),
						string.IsNullOrEmpty(this.m_nextNavText) ? string.Format(CultureInfo.InvariantCulture, this.m_defaultNextNavText, new object[]
						{
							text6,
							flag2 ? this.m_clusterImage : (this.m_bNeedDirections ? this.m_backImage : this.m_forwardImage),
							text8
						}) : SPHttpUtility.HtmlEncode(this.m_nextNavText),
						"&gt;",
						text6,
						text7
					});
				}
				else
				{
					string text5 = simpleDate2.Year.ToString("0000", CultureInfo.InvariantCulture) + simpleDate2.Month.ToString("00", CultureInfo.InvariantCulture) + "01";
					text9 = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r", new object[]
					{
						string.Format(CultureInfo.InvariantCulture, "HideUnhide('{0}','{1}','{2}');", new object[]
						{
							this.GetDivName(offset),
							this.GetDivName(offset + 1),
							text5
						}),
						string.IsNullOrEmpty(this.m_nextNavText) ? string.Format(CultureInfo.InvariantCulture, this.m_defaultNextNavText, new object[]
						{
							text6,
							flag2 ? this.m_clusterImage : (this.m_bNeedDirections ? this.m_backImage : this.m_forwardImage),
							text8
						}) : SPHttpUtility.HtmlEncode(this.m_nextNavText),
						"&gt;",
						text6,
						text7
					});
				}
			}
			else
			{
				text9 = "<td>&#160;</td>";
			}
			str.AppendFormat("<div class='ms-picker-header'><table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{3}\" ><tr>{0}{1}{2}</tr></table></div><div class='ms-picker-body'>", new object[] { text4, headerstring, text9, this.m_cssClassDatePicker });
		}

		// Token: 0x06014253 RID: 82515 RVA: 0x007CCF60 File Offset: 0x007CB160
		private bool RenderWeekHeaderAsHtml(StringBuilder st)
		{
			st.Append("<tr>\r");
			if (this.m_bShowWeekNumber)
			{
				st.AppendFormat(" <th scope=\"col\" class=\"{0}\" nowrap=\"nowrap\"><abbr aria-label={3} title={3}>&#160;{1}{2}</abbr></th>\r", new object[] { this.m_cssClassWeekDayName, "", "", "" });
			}
			for (int i = 0; i < 7; i++)
			{
				int num = (i + this.m_dopt.FirstDayOfWeek) % 7;
				st.AppendFormat(" <th scope=\"col\" class=\"{0}\" nowrap=\"nowrap\"><abbr aria-label={3} title={3}>&#160;{1}{2}</abbr></th>\r", new object[]
				{
					this.m_cssClassWeekDayName,
					this.m_DayNames[num],
					"&#160;",
					string.Format(CultureInfo.InvariantCulture, " \"{0}\" ", new object[] { this.m_DayFullNames[num] })
				});
			}
			st.Append("</tr>\r");
			return true;
		}

		// Token: 0x06014254 RID: 82516 RVA: 0x007CD03C File Offset: 0x007CB23C
		private bool RenderDaysAsHtml(StringBuilder st, ref SimpleDate selectedDate, int monthDays)
		{
			SimpleDate simpleDate = selectedDate;
			simpleDate.Day = 1;
			bool flag = false;
			int num = SPIntlCal.LocalToJulianDay(this.m_dopt.CalendarType, ref simpleDate, this.m_dopt.HijriAdjustment);
			int num2 = (num + 1) % 7;
			int firstDayOfWeek = this.m_dopt.FirstDayOfWeek;
			int num3 = 0;
			int num4 = num;
			if (num2 != firstDayOfWeek)
			{
				num3 = (num2 - firstDayOfWeek + 7) % 7;
				num4 -= num3;
				if (!SPIntlCal.IsSupportedLocalJulianDay(this.m_dopt.CalendarType, num4))
				{
					simpleDate.Year = -1;
				}
				else
				{
					SPIntlCal.JulianDayToLocal(this.m_dopt.CalendarType, num4, ref simpleDate, this.m_dopt.HijriAdjustment);
				}
			}
			int num5 = 7 * ((monthDays + num3 + 7 - 1) / 7);
			int num6 = num4 + num5 - 1;
			SimpleDate simpleDate2 = selectedDate;
			if (!SPIntlCal.IsSupportedLocalJulianDay(this.m_dopt.CalendarType, num6))
			{
				simpleDate2.Year = -1;
			}
			else
			{
				SPIntlCal.JulianDayToLocal(this.m_dopt.CalendarType, num6, ref simpleDate2, this.m_dopt.HijriAdjustment);
			}
			SimpleDate simpleDate3 = simpleDate;
			this.RenderWeekHeaderAsHtml(st);
			for (int i = 0; i < num5 / 7; i++)
			{
				st.Append("<tr>\r");
				if (this.m_bShowWeekNumber)
				{
					string text;
					int num7;
					if (simpleDate3.Year > -1)
					{
						simpleDate3 = this.m_dopt.fixYear(simpleDate3);
						text = this.GetDayString(simpleDate3);
						SimpleDate simpleDate4;
						try
						{
							simpleDate4 = this.m_dopt.AddDays(simpleDate3, 6);
						}
						catch (ArgumentOutOfRangeException)
						{
							simpleDate4 = simpleDate3;
						}
						num7 = SPIntlCal.GetWeekNumber(this.m_dopt.CalendarType, simpleDate4, this.m_dopt.FirstDayOfWeek, this.m_FirstWeekOfYear);
						if (num7 <= 0)
						{
							SimpleDate simpleDate5 = simpleDate3;
							simpleDate5.Day--;
							num7 = 1 + SPIntlCal.GetWeekNumber(this.m_dopt.CalendarType, simpleDate5, this.m_dopt.FirstDayOfWeek, this.m_FirstWeekOfYear);
						}
					}
					else
					{
						SimpleDate simpleDate4 = selectedDate;
						simpleDate4.Day = 1;
						simpleDate4 = this.m_dopt.fixYear(simpleDate4);
						num7 = SPIntlCal.GetWeekNumber(this.m_dopt.CalendarType, simpleDate4, this.m_dopt.FirstDayOfWeek, this.m_FirstWeekOfYear);
						text = this.GetDayString(simpleDate4);
					}
					st.AppendFormat("<td scope=\"row\" class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\">{2}</td>\r", flag ? (this.m_bNeedDirections ? (this.m_cssClassWeekSelected + "RTL") : this.m_cssClassWeekSelected) : (this.m_bNeedDirections ? (this.m_cssClassWeek + "RTL") : this.m_cssClassWeek), this.m_bNeedDirections ? (this.m_cssClassWeekSelected + "RTL") : this.m_cssClassWeekSelected, string.Format(CultureInfo.InvariantCulture, DatePicker.WeekNumberSelectedLink, new object[]
					{
						this.m_bNeedDirections ? (this.m_cssClassWeekBox + "RTL") : this.m_cssClassWeekBox,
						string.Format(CultureInfo.InvariantCulture, "<acronym title=\"{0}\" >{1}</acronym>", new object[]
						{
							string.Format(CultureInfo.InvariantCulture, this.m_acronymstr, new object[] { num7 }),
							num7
						}),
						SPHttpUtility.EcmaScriptStringLiteralEncode(text)
					}));
				}
				for (int j = 0; j < 7; j++)
				{
					simpleDate3 = this.m_dopt.fixYear(simpleDate3);
					bool flag2 = simpleDate3.Month == selectedDate.Month;
					bool flag3 = simpleDate3.Year == selectedDate.Year && simpleDate3.Month == selectedDate.Month && simpleDate3.Day == selectedDate.Day;
					bool flag4 = num4 <= this.m_maxJDay && num4 >= this.m_minJDay;
					if ((!this.m_bShowNotThisMonthDays & !flag2) || simpleDate3.Year <= 0)
					{
						st.AppendFormat("<td>&#160;</td>", new object[0]);
					}
					else
					{
						string text = this.GetSerializedDayString(simpleDate3);
						string dayChar = this.m_dopt.GetDayChar(simpleDate3.Day);
						string text2 = (flag2 ? (simpleDate3.Year.ToString("0000", CultureInfo.InvariantCulture) + simpleDate3.Month.ToString("00", CultureInfo.InvariantCulture) + simpleDate3.Day.ToString("00", CultureInfo.InvariantCulture)) : "");
						st.AppendFormat(flag4 ? this.CellFormatTD : "<td class=\"{0}\">{4}</td>\r", new object[]
						{
							this.GetDayStyle(flag3, flag2 && flag4, this.m_Today == simpleDate3),
							this.m_cssClassDayCenterOn,
							SPHttpUtility.EcmaScriptStringLiteralEncode(text),
							SPHttpUtility.HtmlEncode(text2),
							SPHttpUtility.HtmlEncode(dayChar),
							this.m_dateOnly ? this.m_dayScriptName : this.m_setDayScriptName,
							"",
							this.m_dopt.GetMonthNames(simpleDate3)[simpleDate3.Month - 1],
							" " + this.m_dopt.GetYearString(simpleDate3),
							this.CellAccessibleClass
						});
					}
					simpleDate3.Day++;
					if (7 * i + j == num3 - 1)
					{
						simpleDate3 = selectedDate;
						simpleDate3.Day = 1;
					}
					else if (7 * i + j == num3 + monthDays - 1)
					{
						simpleDate3 = simpleDate2;
						simpleDate3.Day = 1;
					}
					num4++;
				}
				st.Append("</tr>\r");
			}
			return true;
		}

		// Token: 0x06014255 RID: 82517 RVA: 0x007CD5F0 File Offset: 0x007CB7F0
		private string GetTodayDayString(string todayDate)
		{
			string @string = SPResource.GetString(this.LanguageCulture, "TodayDate", new object[0]);
			return string.Format(CultureInfo.InvariantCulture, @string, new object[] { todayDate });
		}

		// Token: 0x170060D5 RID: 24789
		// (get) Token: 0x06014256 RID: 82518 RVA: 0x007CD62B File Offset: 0x007CB82B
		// (set) Token: 0x06014257 RID: 82519 RVA: 0x007CD633 File Offset: 0x007CB833
		internal string SelectedDayStyle { get; set; }

		// Token: 0x06014258 RID: 82520 RVA: 0x007CD63C File Offset: 0x007CB83C
		private string GetDayStyle(bool isSelected, bool inMonth, bool isToday)
		{
			if (isToday)
			{
				return this.m_cssClassDayToday;
			}
			if (isSelected)
			{
				return this.SelectedDayStyle;
			}
			if (!inMonth)
			{
				return this.m_cssClassDayOtherMonth;
			}
			return this.m_cssClassDayCenter;
		}

		// Token: 0x06014259 RID: 82521 RVA: 0x007CD662 File Offset: 0x007CB862
		protected string GetDayString(SimpleDate di)
		{
			return this.m_dopt.GetShortDateString(di);
		}

		// Token: 0x0601425A RID: 82522 RVA: 0x007CD670 File Offset: 0x007CB870
		protected string GetISO8601DayString(SimpleDate di)
		{
			return this.m_dopt.GetISO8601DateString(di);
		}

		// Token: 0x0601425B RID: 82523 RVA: 0x007CD67E File Offset: 0x007CB87E
		protected string GetSerializedDayString(SimpleDate di)
		{
			if (this.m_dopt.HasIsoDateValue)
			{
				return this.GetISO8601DayString(di);
			}
			return this.GetDayString(di);
		}

		// Token: 0x0601425C RID: 82524 RVA: 0x007CD69C File Offset: 0x007CB89C
		private bool RenderTimeAsHtml(StringBuilder st, int colspan, int offset)
		{
			st.AppendFormat(CultureInfo.InvariantCulture, "<tr><td colspan=\"{2}\" class=\"{0}\" dir=\"{3}\"><div>", new object[]
			{
				this.m_cssClassTFooter,
				"Pick Time",
				colspan,
				SPResource.GetString(this.LanguageCulture, "DirectionDirValue", new object[0])
			});
			StringWriter stringWriter = new StringWriter(st, CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			this.m_hoursDropDown.DataSource = this.m_dopt.GetHoursString(this.m_bTime24, false);
			this.m_hoursDropDown.SelectedIndex = this.DateTime.Hour;
			this.m_hoursDropDown.DataBind();
			this.m_hoursDropDown.ID = this.m_hoursDropDownID + offset.ToString(CultureInfo.InvariantCulture);
			this.m_hoursDropDown.RenderControl(htmlTextWriter);
			this.m_hoursDropDown.Visible = false;
			this.m_minutesDropDown.ID = this.m_minutesDropDownID + offset.ToString(CultureInfo.InvariantCulture);
			this.m_minutesDropDown.RenderControl(htmlTextWriter);
			this.m_minutesDropDown.SelectedIndex = this.DateTime.Minute / 5;
			this.m_hoursDropDown.Visible = true;
			this.m_DoneButton.OnClientClick = string.Concat(new object[]
			{
				"ClickDayTime(\"",
				this.GetSerializedDayString(this.m_SelectedDate),
				"\",",
				offset,
				"); return false;"
			});
			this.m_DoneButton.RenderControl(htmlTextWriter);
			st.Append("</div></td></tr>");
			return true;
		}

		// Token: 0x0601425D RID: 82525 RVA: 0x007CD844 File Offset: 0x007CBA44
		protected bool RenderFooterAsHtml(StringBuilder st, int colspan)
		{
			if (!this.m_bShowFooter)
			{
				return true;
			}
			SPContext spcontext = SPContext.Current;
			string text;
			if (spcontext != null && spcontext.Web != null && spcontext.Web.UIVersion <= 3)
			{
				text = "<a style=\"text-decoration: none\"";
			}
			else
			{
				text = "<a";
			}
			text = text + " href=\"#\" onclick=\"var ifrm = GetIframe(); if (ifrm != null) ifrm.firstUp = true; " + DatePicker.GetMoveToDateFormat("{0}") + " return false;\">{1}</a>";
			string serializedDayString = this.GetSerializedDayString(this.m_Today);
			string text2 = string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(serializedDayString),
				SPHttpUtility.HtmlEncode(this.m_dopt.GetDowLongDateString(this.m_Today))
			});
			st.AppendFormat("<tr><td colspan=\"{2}\" class=\"{0}\" dir=\"{3}\"><div>{1}</div></td></tr>", new object[]
			{
				this.m_cssClassFooter + " " + this.m_cssClassTextSmall,
				this.GetTodayDayString(text2),
				colspan,
				SPResource.GetString(this.LanguageCulture, "DirectionDirValue", new object[0])
			});
			return true;
		}

		// Token: 0x0400D2F2 RID: 54002
		private const string m_sRTL = "RTL";

		// Token: 0x0400D2F3 RID: 54003
		protected const string m_divopen = "\r<div id=\"{0}\" style=\"display:{1} {2} \" >\r";

		// Token: 0x0400D2F4 RID: 54004
		protected const string m_dirrtl = "; direction:rtl ";

		// Token: 0x0400D2F5 RID: 54005
		protected const string m_dirltr = "; direction:ltr ";

		// Token: 0x0400D2F6 RID: 54006
		protected const string m_divclose = "</div>\r";

		// Token: 0x0400D2F7 RID: 54007
		protected const string m_tableopen_begin = "<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{0}\">\r";

		// Token: 0x0400D2F8 RID: 54008
		protected const string m_tableclose = "</table>\r";

		// Token: 0x0400D2F9 RID: 54009
		protected const string m_emptyformatTD = "<td>&#160;</td>";

		// Token: 0x0400D2FA RID: 54010
		protected const string m_cellformatTD = "<td class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\"  onclick=\"javascript:{5}('{2}')\" {6} ><a href=\"javascript:{5}('{2}')\" role=\"button\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";

		// Token: 0x0400D2FB RID: 54011
		protected const string m_cellformatTDTime = "<td class=\"{0}\" onmouseover=\"DatePickerMouse(this, '{1}');\" onmouseout=\"DatePickerMouse(this, '{0}');\"  onmousedown=\"javascript:{5}('{2}', this)\" {6} ><a href=\"javascript:void(0);\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";

		// Token: 0x0400D2FC RID: 54012
		protected const string m_cellformatTDAjax = "<td class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\"  onclick=\"javascript:{5}('{2}')\" {6} ><a href=\"javascript:void(0);\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";

		// Token: 0x0400D2FD RID: 54013
		protected const string m_cellformatTDDisabled = "<td class=\"{0}\">{4}</td>\r";

		// Token: 0x0400D2FE RID: 54014
		protected const string m_nextprevformat = " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r";

		// Token: 0x0400D2FF RID: 54015
		protected const string m_opendivs = "<div class='ms-datepickerouter'> <div class='ms-quickLaunch'>";

		// Token: 0x0400D300 RID: 54016
		protected const string m_closedivs = "</div></div>";

		// Token: 0x0400D301 RID: 54017
		protected const string m_firstrowformat = "<div class='ms-picker-header'><table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{3}\" ><tr>{0}{1}{2}</tr></table></div><div class='ms-picker-body'>";

		// Token: 0x0400D302 RID: 54018
		protected const string m_hideunhideformat = "HideUnhide('{0}','{1}','{2}');";

		// Token: 0x0400D303 RID: 54019
		protected const string m_dayabbr = " \"{0}\" ";

		// Token: 0x0400D304 RID: 54020
		private const string m_weeknumberformatTD = "<td scope=\"row\" class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\">{2}</td>\r";

		// Token: 0x0400D305 RID: 54021
		private const string m_weeknumberacronym = "<acronym title=\"{0}\" >{1}</acronym>";

		// Token: 0x0400D306 RID: 54022
		private const string m_monthformat = " <td align=\"center\" class=\"{0}\"  nowrap=\"nowrap\" ><a href='#' role=\"text\" onclick='MoveToViewDate(\"\",\"month\");return false;'>{1}</a></td>\r";

		// Token: 0x0400D307 RID: 54023
		private const string m_weekdayheader = " <th scope=\"col\" class=\"{0}\" nowrap=\"nowrap\"><abbr aria-label={3} title={3}>&#160;{1}{2}</abbr></th>\r";

		// Token: 0x0400D308 RID: 54024
		protected int m_StartMonthOffset = -1;

		// Token: 0x0400D309 RID: 54025
		protected int m_EndMonthOffset = 3;

		// Token: 0x0400D30A RID: 54026
		protected DateOptions m_dopt;

		// Token: 0x0400D30B RID: 54027
		protected SimpleDate m_SelectedDate;

		// Token: 0x0400D30C RID: 54028
		protected SimpleDate m_Today;

		// Token: 0x0400D30D RID: 54029
		protected SimpleDate[] m_MonthInfo;

		// Token: 0x0400D30E RID: 54030
		protected bool m_bNeedDirections;

		// Token: 0x0400D30F RID: 54031
		protected string m_invisibleImage = "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif";

		// Token: 0x0400D310 RID: 54032
		protected string m_backImage = "/" + SPUtility.ContextLayoutsFolder + "/images/pickback.gif";

		// Token: 0x0400D311 RID: 54033
		protected string m_forwardImage = "/" + SPUtility.ContextLayoutsFolder + "/images/pickforward.gif";

		// Token: 0x0400D312 RID: 54034
		protected string m_clusterImage;

		// Token: 0x0400D313 RID: 54035
		protected string m_forwardstr;

		// Token: 0x0400D314 RID: 54036
		protected string m_backstr;

		// Token: 0x0400D315 RID: 54037
		private string m_acronymstr;

		// Token: 0x0400D316 RID: 54038
		private string[] m_DayNames;

		// Token: 0x0400D317 RID: 54039
		private string[] m_DayFullNames;

		// Token: 0x0400D318 RID: 54040
		private string m_imageDirName;

		// Token: 0x0400D319 RID: 54041
		private bool m_bShowNextPrevNavigation = true;

		// Token: 0x0400D31A RID: 54042
		private bool m_bShowFooter = true;

		// Token: 0x0400D31B RID: 54043
		private bool m_bShowWeekNumber;

		// Token: 0x0400D31C RID: 54044
		private bool m_bShowNotThisMonthDays = true;

		// Token: 0x0400D31D RID: 54045
		private bool m_bTime24;

		// Token: 0x0400D31E RID: 54046
		private short m_FirstWeekOfYear;

		// Token: 0x0400D31F RID: 54047
		private int m_minJDay;

		// Token: 0x0400D320 RID: 54048
		private int m_maxJDay = 2666269;

		// Token: 0x0400D321 RID: 54049
		private string m_defaultPrevNavText = "<img border=\"0\" alt=\"{0}\" src=\"{1}\" class=\"{2}\"/>";

		// Token: 0x0400D322 RID: 54050
		private string m_defaultNextNavText = "<img border=\"0\" alt=\"{0}\" src=\"{1}\" class=\"{2}\"/>";

		// Token: 0x0400D323 RID: 54051
		private string m_prevNavText;

		// Token: 0x0400D324 RID: 54052
		private string m_nextNavText;

		// Token: 0x0400D325 RID: 54053
		private string m_cssClassDatePicker = "ms-picker-table";

		// Token: 0x0400D326 RID: 54054
		private string m_cssClassDayCenter = "ms-picker-daycenter";

		// Token: 0x0400D327 RID: 54055
		private string m_cssClassDayCenterOn = "ms-picker-daycenterOn";

		// Token: 0x0400D328 RID: 54056
		private string m_cssClassDayOtherMonth = "ms-picker-dayother";

		// Token: 0x0400D329 RID: 54057
		private string m_cssClassDayToday = "ms-picker-today";

		// Token: 0x0400D32A RID: 54058
		private string m_cssClassWeekSelected = "ms-picker-weekselected";

		// Token: 0x0400D32B RID: 54059
		private string m_cssClassWeek = "ms-picker-week";

		// Token: 0x0400D32C RID: 54060
		private string m_cssClassWeekDayName = "ms-picker-dayheader";

		// Token: 0x0400D32D RID: 54061
		private string m_cssClassMonthName = "ms-picker-month";

		// Token: 0x0400D32E RID: 54062
		private string m_cssClassFooter = "ms-picker-footer";

		// Token: 0x0400D32F RID: 54063
		private string m_cssClassTFooter = "ms-tpicker-footer";

		// Token: 0x0400D330 RID: 54064
		private string m_cssClassWeekBox = "ms-picker-weekbox";

		// Token: 0x0400D331 RID: 54065
		private string m_cssClassTextSmall = "ms-textSmall";

		// Token: 0x0400D332 RID: 54066
		private bool m_bInit;

		// Token: 0x0400D333 RID: 54067
		private string m_dayScriptName = "ClickDay";

		// Token: 0x0400D334 RID: 54068
		private string m_setDayScriptName = "SetSelectedDate";

		// Token: 0x0400D335 RID: 54069
		private int m_langId = Thread.CurrentThread.CurrentUICulture.LCID;

		// Token: 0x0400D336 RID: 54070
		private CultureInfo m_LanguageCulture;

		// Token: 0x0400D337 RID: 54071
		private DropDownList m_hoursDropDown;

		// Token: 0x0400D338 RID: 54072
		private DropDownList m_minutesDropDown;

		// Token: 0x0400D339 RID: 54073
		private Button m_DoneButton;

		// Token: 0x0400D33A RID: 54074
		private string m_hoursDropDownID = "DateHours";

		// Token: 0x0400D33B RID: 54075
		private string m_minutesDropDownID = "DateMinutes";

		// Token: 0x0400D33C RID: 54076
		private string m_cssClassButton = "ms-picker-button";

		// Token: 0x0400D33D RID: 54077
		private string m_cssClassEmphaisButton = "ms-button-emphasize";

		// Token: 0x0400D33E RID: 54078
		private bool m_dateOnly = true;

		// Token: 0x0400D33F RID: 54079
		private string[] m_minutes = new string[]
		{
			"00", "05", "10", "15", "20", "25", "30", "35", "40", "45",
			"50", "55"
		};

		// Token: 0x0400D340 RID: 54080
		private Control m_parentControl;

		// Token: 0x0400D341 RID: 54081
		protected string m_headerformat = "&#160;{0}&#160;";

		// Token: 0x0400D342 RID: 54082
		private bool m_suppressPostbackScript;
	}
}
