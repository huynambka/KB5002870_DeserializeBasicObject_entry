using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023CB RID: 9163
	internal class GanttV3 : Control, IGantt
	{
		// Token: 0x17006BEC RID: 27628
		// (get) Token: 0x0601684B RID: 92235 RVA: 0x0089D860 File Offset: 0x0089BA60
		// (set) Token: 0x0601684C RID: 92236 RVA: 0x0089D868 File Offset: 0x0089BA68
		public DataTable DataSource
		{
			get
			{
				return this.m_dtListData;
			}
			set
			{
				this.m_dtListData = value;
			}
		}

		// Token: 0x17006BED RID: 27629
		// (get) Token: 0x0601684D RID: 92237 RVA: 0x0089D871 File Offset: 0x0089BA71
		// (set) Token: 0x0601684E RID: 92238 RVA: 0x0089D879 File Offset: 0x0089BA79
		public SPListItemCollection DataSourceItemCollection { private get; set; }

		// Token: 0x17006BEE RID: 27630
		// (get) Token: 0x0601684F RID: 92239 RVA: 0x0089D882 File Offset: 0x0089BA82
		public bool RequiresData
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06016850 RID: 92240 RVA: 0x0089D888 File Offset: 0x0089BA88
		private void ApplyGanttDragOperation()
		{
			int num = Convert.ToInt32(this.hiddenDataInputListItemId.Value, CultureInfo.InvariantCulture);
			int num2 = Convert.ToInt32(this.hiddenDataInputOffset.Value, CultureInfo.InvariantCulture);
			DateTime dateTime = DateTime.Parse(this.hiddenDataInputOriginalTaskStartDate.Value, this.m_web.Locale);
			DateTime dateTime2 = DateTime.Parse(this.hiddenDataInputOriginalTaskFinishDate.Value, this.m_web.Locale);
			SPListItem itemById = this.m_dataSourceList.GetItemById(num);
			if (itemById == null)
			{
				return;
			}
			bool flag = false;
			SPField fieldByInternalName = itemById.Fields.GetFieldByInternalName(this.m_startDateColumnName);
			SPField fieldByInternalName2 = itemById.Fields.GetFieldByInternalName(this.m_finishDateColumnName);
			if (fieldByInternalName != null && fieldByInternalName2 != null && itemById[this.m_startDateColumnName] is DateTime && itemById[this.m_finishDateColumnName] is DateTime && (DateTime)itemById[this.m_startDateColumnName] > (DateTime)itemById[this.m_finishDateColumnName])
			{
				flag = true;
			}
			if (fieldByInternalName != null && itemById[this.m_startDateColumnName] is DateTime)
			{
				DateTime dateTime3 = (DateTime)itemById[this.m_startDateColumnName];
				if (dateTime3.Date == dateTime.Date || (flag && dateTime3.Date == dateTime2.Date))
				{
					DateTime dateTime4 = dateTime3.AddDays((double)num2);
					itemById[this.m_startDateColumnName] = dateTime4;
				}
			}
			if (fieldByInternalName2 != null && itemById[this.m_finishDateColumnName] is DateTime)
			{
				DateTime dateTime5 = (DateTime)itemById[this.m_finishDateColumnName];
				if (dateTime5.Date == dateTime2.Date || (flag && dateTime5.Date == dateTime.Date))
				{
					DateTime dateTime6 = dateTime5.AddDays((double)num2);
					itemById[this.m_finishDateColumnName] = dateTime6;
				}
			}
			if ((this.m_dataSourceList.BaseTemplate == SPListTemplateType.Events || (itemById.ContentType != null && itemById.ContentType.Id.IsChildOf(SPBuiltInContentTypeId.Event))) && this.m_dataSourceList.Fields.ContainsField("fAllDayEvent"))
			{
				itemById["fAllDayEvent"] = itemById["fAllDayEvent"];
			}
			itemById.Update();
			SPUtility.Redirect(SPContext.GetContext(this.Context).ViewContext.RedirectUrl, SPRedirectFlags.Static | SPRedirectFlags.UseSource, this.Context);
		}

		// Token: 0x06016851 RID: 92241 RVA: 0x0089DB14 File Offset: 0x0089BD14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument == "ganttDrag")
			{
				this.ApplyGanttDragOperation();
			}
		}

		// Token: 0x17006BEF RID: 27631
		// (get) Token: 0x06016852 RID: 92242 RVA: 0x0089DB29 File Offset: 0x0089BD29
		public SPList DataSourceList
		{
			get
			{
				return this.m_dataSourceList;
			}
		}

		// Token: 0x06016853 RID: 92243 RVA: 0x0089DB34 File Offset: 0x0089BD34
		public GanttV3(string ID, SPList dataSourceList, SPView dataSourceView, string taskTitleColumnName, string startDateColumnName, string finishDateColumnName, string percentCompleteColumnName)
		{
			base.ID = ID;
			if (dataSourceList != null)
			{
				this.m_web = dataSourceList.ParentWeb;
				this.m_context = SPContext.GetContext(this.Context);
				this.m_workDays = this.m_context.RegionalSettings.WorkDays;
				this.m_dateOptions = SPMobileUtility.GetDateOptions(this.m_context, (SPCalendarType)this.m_context.RegionalSettings.CalendarType);
				this.m_dataSourceList = dataSourceList;
				this.m_startDateColumnName = startDateColumnName;
				this.m_finishDateColumnName = finishDateColumnName;
				this.m_taskTitleColumnName = taskTitleColumnName;
				this.m_percentCompleteColumnName = percentCompleteColumnName;
				return;
			}
			throw new ArgumentException();
		}

		// Token: 0x06016854 RID: 92244 RVA: 0x0089DBD4 File Offset: 0x0089BDD4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.hiddenDataInputOffset = new HtmlInputHidden();
			this.hiddenDataInputOffset.Value = "0";
			this.Controls.Add(this.hiddenDataInputOffset);
			this.hiddenDataInputListItemId = new HtmlInputHidden();
			this.hiddenDataInputListItemId.Value = "0";
			this.Controls.Add(this.hiddenDataInputListItemId);
			this.hiddenDataInputOriginalTaskStartDate = new HtmlInputHidden();
			this.hiddenDataInputOriginalTaskStartDate.Value = "0";
			this.Controls.Add(this.hiddenDataInputOriginalTaskStartDate);
			this.hiddenDataInputOriginalTaskFinishDate = new HtmlInputHidden();
			this.hiddenDataInputOriginalTaskFinishDate.Value = "0";
			this.Controls.Add(this.hiddenDataInputOriginalTaskFinishDate);
		}

		// Token: 0x06016855 RID: 92245 RVA: 0x0089DC97 File Offset: 0x0089BE97
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			ScriptLink.Register(this, this.Page, "GanttScript.js", false);
		}

		// Token: 0x06016856 RID: 92246 RVA: 0x0089DCAB File Offset: 0x0089BEAB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
		}

		// Token: 0x06016857 RID: 92247 RVA: 0x0089DCB3 File Offset: 0x0089BEB3
		public bool IsWorkingDay(DayOfWeek day)
		{
			return (this.m_workDays & (short)Math.Pow(2.0, (double)(DayOfWeek.Saturday - day))) > 0;
		}

		// Token: 0x06016858 RID: 92248 RVA: 0x0089DCD8 File Offset: 0x0089BED8
		private string GetGanttCellContent(string taskTitle, GanttV3.GanttBarType style, ref int numberOfWholeDaysToShade)
		{
			if (style == GanttV3.GanttBarType.Empty)
			{
				return "";
			}
			string text = "";
			if (numberOfWholeDaysToShade > 0)
			{
				numberOfWholeDaysToShade--;
				switch (style)
				{
				case GanttV3.GanttBarType.LeftBar:
					text = (this.m_context.RegionalSettings.IsRightToLeft ? "EndStatused.gif" : "StartStatused.gif");
					break;
				case GanttV3.GanttBarType.MiddleBar:
					text = "CenterStatused.gif";
					break;
				case GanttV3.GanttBarType.RightBar:
					text = (this.m_context.RegionalSettings.IsRightToLeft ? "StartStatused.gif" : "EndStatused.gif");
					break;
				case GanttV3.GanttBarType.MileStone:
					text = "MileStone.gif";
					break;
				}
			}
			else
			{
				switch (style)
				{
				case GanttV3.GanttBarType.LeftBar:
					text = (this.m_context.RegionalSettings.IsRightToLeft ? "EndNormal.gif" : "StartNormal.gif");
					break;
				case GanttV3.GanttBarType.MiddleBar:
					text = "CenterNormal.gif";
					break;
				case GanttV3.GanttBarType.RightBar:
					text = (this.m_context.RegionalSettings.IsRightToLeft ? "StartNormal.gif" : "EndNormal.gif");
					break;
				case GanttV3.GanttBarType.MileStone:
					text = "MileStone.gif";
					break;
				}
			}
			if (text.Length > 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "<img {2} src=\"/" + SPUtility.ContextLayoutsFolder + "/images/{0}\" width=\"100%\" height=\"{1}\" title=\"{3}\" alt=\"\"/>", new object[]
				{
					text,
					20.ToString(CultureInfo.InvariantCulture),
					this.GetGanttImageClass(),
					taskTitle
				});
			}
			return "ERR";
		}

		// Token: 0x06016859 RID: 92249 RVA: 0x0089DE38 File Offset: 0x0089C038
		private bool ValidateMinimumGanttColumns(SPList list)
		{
			return list.Fields.GetField(this.m_startDateColumnName, false) != null && list.Fields.GetField(this.m_startDateColumnName).IsDateTimeField && list.Fields.GetField(this.m_finishDateColumnName, false) != null && list.Fields.GetField(this.m_finishDateColumnName).IsDateTimeField && list.Fields.GetField(this.m_taskTitleColumnName, false) != null && list.Fields.GetField(this.m_taskTitleColumnName).Type == SPFieldType.Text && (string.IsNullOrEmpty(this.m_percentCompleteColumnName) || (list.Fields.GetField(this.m_percentCompleteColumnName, false) != null && list.Fields.GetField(this.m_percentCompleteColumnName).Type == SPFieldType.Number));
		}

		// Token: 0x0601685A RID: 92250 RVA: 0x0089DF0C File Offset: 0x0089C10C
		private string GetDragDropEventHookups()
		{
			SPField fieldByInternalName = this.m_dataSourceList.Fields.GetFieldByInternalName(this.m_startDateColumnName);
			SPField fieldByInternalName2 = this.m_dataSourceList.Fields.GetFieldByInternalName(this.m_finishDateColumnName);
			if (this.Page != null && this.Page.Request.Browser.Browser.IndexOf("IE", StringComparison.OrdinalIgnoreCase) > -1 && this.Page.Request.Browser.MajorVersion >= 6 && this.m_web.DoesUserHavePermissions(SPBasePermissions.EditListItems) && fieldByInternalName.Id != SPBuiltInFieldId.Created && fieldByInternalName.Id != SPBuiltInFieldId.Modified && fieldByInternalName2.Id != SPBuiltInFieldId.Created && fieldByInternalName2.Id != SPBuiltInFieldId.Modified && !this.m_context.IsDesignTime)
			{
				string text = this.Page.ClientScript.GetPostBackEventReference(this, "ganttDrag");
				text = text.Replace("'", "\\'");
				return string.Format(CultureInfo.InvariantCulture, "ondragstart='ganttDragStart();' ondragenter='ganttDragEnter();' ondragover='event.returnValue=false;' ondragend='ganttDragEnd();' \r\n                ondrop=\"ganttDrop({0},{1},{2},{3},'{4}');\"", new object[]
				{
					this.hiddenDataInputOffset.ClientID,
					this.hiddenDataInputListItemId.ClientID,
					this.hiddenDataInputOriginalTaskStartDate.ClientID,
					this.hiddenDataInputOriginalTaskFinishDate.ClientID,
					text
				});
			}
			return string.Empty;
		}

		// Token: 0x0601685B RID: 92251 RVA: 0x0089E094 File Offset: 0x0089C294
		private bool WriteGanttRow(DateTime ganttRegionStartDate, DateTime ganttRegionFinishDate, DataRow row, HtmlTextWriter writer, bool hasRecurrenceInfo)
		{
			int num = 0;
			int num2 = 0;
			string text = "";
			string text2 = "";
			DateTime dateTime = DateTime.MinValue;
			DateTime dateTime2 = DateTime.MinValue;
			double num3 = 0.0;
			if (row != null)
			{
				num = (int)row["ID"];
				if (row[this.m_startDateColumnName] is DBNull && row[this.m_finishDateColumnName] is DBNull)
				{
					return false;
				}
				if (row[this.m_startDateColumnName] is DateTime)
				{
					dateTime = ((DateTime)row[this.m_startDateColumnName]).Date;
				}
				if (row[this.m_finishDateColumnName] is DateTime)
				{
					dateTime2 = ((DateTime)row[this.m_finishDateColumnName]).Date;
				}
				if (dateTime > dateTime2 && dateTime != DateTime.MinValue && dateTime2 != DateTime.MinValue)
				{
					DateTime dateTime3 = dateTime2;
					dateTime2 = dateTime;
					dateTime = dateTime3;
				}
				object obj = row[this.m_taskTitleColumnName];
				text = SPHttpUtility.HtmlEncode((obj != DBNull.Value) ? ((string)obj) : string.Empty);
				text2 = text;
				if (!string.IsNullOrEmpty(this.m_percentCompleteColumnName) && row[this.m_percentCompleteColumnName] is double)
				{
					num3 = (double)row[this.m_percentCompleteColumnName];
				}
				int num4;
				if (dateTime2 == DateTime.MinValue || dateTime == DateTime.MinValue || dateTime2.Date == dateTime.Date)
				{
					num4 = 1;
				}
				else
				{
					num4 = (dateTime2 - dateTime).Days + 1;
				}
				double num5 = (double)num4 * num3;
				num2 = Convert.ToInt32(Math.Floor(num5));
			}
			if (row == null || text2.Length == 0)
			{
				text2 = "&#160;";
			}
			else
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-ganttTitleCellText\"><a href=\"{0}?ID={1}\">{2}</a></div>", new object[]
				{
					SPHttpUtility.UrlPathEncodeEx(this.m_dataSourceList.RootFolderUrl + "/DispForm.aspx", true),
					SPHttpUtility.UrlKeyValueEncode(num),
					text2
				});
			}
			bool flag = false;
			if (row == null)
			{
				flag = true;
			}
			else if (hasRecurrenceInfo)
			{
				string text3 = row[this.m_dataSourceList.Fields[SPBuiltInFieldId.fRecurrence].InternalName] as string;
				flag = text3 != null && (text3 == "1" || text3 == "-1" || text3 == "true");
			}
			writer.WriteLine("            <tr tpId=\"{0}\" originalTaskStartDate=\"{1}\" originalTaskFinishDate=\"{2}\" class=\"ms-ganttTaskRow\" height=\"{3}\" dragDisabled=\"{4}\">", new object[]
			{
				num,
				dateTime,
				dateTime2,
				20,
				flag.ToString(CultureInfo.InvariantCulture).ToLower(CultureInfo.InvariantCulture)
			});
			writer.WriteLine("               <th scope=\"row\" nowrap=\"nowrap\" title=\"{0}\" class=\"ms-ganttTitleCell\">{1}</th>", text, text2);
			DateTime dateTime4 = ganttRegionStartDate;
			while (dateTime4 <= ganttRegionFinishDate)
			{
				string text4;
				if (this.IsWorkingDay(dateTime4.DayOfWeek))
				{
					text4 = "ms-GWD";
				}
				else
				{
					text4 = "ms-GNWD";
				}
				if (dateTime4.Date == this.m_web.ServerNow.Date)
				{
					text4 = "ms-GT";
				}
				if (!(dateTime != DateTime.MinValue) && !(dateTime2 != DateTime.MinValue))
				{
					goto IL_0488;
				}
				if ((dateTime4 == dateTime && dateTime4 == dateTime2) || (dateTime4 == dateTime && dateTime2 == DateTime.MinValue) || (dateTime4 == dateTime2 && dateTime == DateTime.MinValue))
				{
					writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, this.GetGanttCellContent(text, GanttV3.GanttBarType.MileStone, ref num2));
				}
				else if (dateTime4 == dateTime && dateTime < dateTime2)
				{
					writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, this.GetGanttCellContent(text, GanttV3.GanttBarType.LeftBar, ref num2));
				}
				else if (dateTime4 == dateTime2 && dateTime < dateTime2)
				{
					writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, this.GetGanttCellContent(text, GanttV3.GanttBarType.RightBar, ref num2));
				}
				else
				{
					if (!(dateTime4 > dateTime) || !(dateTime4 < dateTime2) || !(dateTime != DateTime.MinValue) || !(dateTime2 != DateTime.MinValue))
					{
						goto IL_0488;
					}
					writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, this.GetGanttCellContent(text, GanttV3.GanttBarType.MiddleBar, ref num2));
				}
				IL_04A1:
				dateTime4 = dateTime4.AddDays(1.0);
				continue;
				IL_0488:
				writer.WriteLine("<td class=\"{0}\">{1}</td>", text4, this.GetGanttCellContent(text, GanttV3.GanttBarType.Empty, ref num2));
				goto IL_04A1;
			}
			writer.WriteLine("            </tr>");
			return true;
		}

		// Token: 0x0601685C RID: 92252 RVA: 0x0089E570 File Offset: 0x0089C770
		private string GetGanttDivClass()
		{
			if (!this.m_context.IsDesignTime && this.Page != null && this.Page.Request.Browser.Browser.IndexOf("IE", StringComparison.OrdinalIgnoreCase) > -1 && this.Page.Request.Browser.MajorVersion >= 6)
			{
				return "ms-ganttDiv";
			}
			return "ms-ganttDivNotIE";
		}

		// Token: 0x0601685D RID: 92253 RVA: 0x0089E5D8 File Offset: 0x0089C7D8
		private string GetGanttImageClass()
		{
			if (!this.m_context.IsDesignTime && this.Page != null && this.Page.Request.Browser.Browser.IndexOf("IE", StringComparison.OrdinalIgnoreCase) > -1 && this.Page.Request.Browser.MajorVersion >= 6)
			{
				return "class=\"ms-ganttNonTransparentImage\"";
			}
			return "";
		}

		// Token: 0x0601685E RID: 92254 RVA: 0x0089E640 File Offset: 0x0089C840
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.m_dataSourceList == null)
			{
				writer.Write("<div class=\"ms-descriptiontext\" style=\"padding: 5px;\">");
				writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("GanttNoList", new object[0])));
				writer.Write("</div>");
				writer.WriteLine();
				return;
			}
			if (!this.ValidateMinimumGanttColumns(this.m_dataSourceList))
			{
				writer.Write("<div class=\"ms-descriptiontext\" style=\"padding: 5px;\">");
				writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("GanttMissingFields", new object[0])));
				writer.Write("</div>");
				writer.WriteLine();
				return;
			}
			if (this.m_context.IsDesignTime || this.Page == null || !SPUtility.IsAccessibilityMode(this.Page.Request))
			{
				if (!this.m_context.IsDesignTime)
				{
					writer.Write("<div class=\"ms-hidden\">");
					writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("GanttMoreAccessibleRecommeded", new object[0])));
					writer.WriteLine("</div>");
				}
				DateTime dateTime3;
				DateTime dateTime6;
				if (this.m_dtListData != null)
				{
					DateTime dateTime;
					try
					{
						dateTime = (DateTime)this.m_dtListData.Compute("Min(" + this.m_startDateColumnName + ")", "");
					}
					catch (InvalidCastException)
					{
						dateTime = this.m_web.ServerNow;
					}
					DateTime dateTime2;
					try
					{
						dateTime2 = (DateTime)this.m_dtListData.Compute("Min(" + this.m_finishDateColumnName + ")", "");
					}
					catch (InvalidCastException)
					{
						dateTime2 = this.m_web.ServerNow;
					}
					dateTime3 = ((dateTime <= dateTime2) ? dateTime : dateTime2);
					DateTime dateTime4;
					try
					{
						dateTime4 = (DateTime)this.m_dtListData.Compute("Max(" + this.m_startDateColumnName + ")", "");
					}
					catch (InvalidCastException)
					{
						dateTime4 = dateTime3;
					}
					DateTime dateTime5;
					try
					{
						dateTime5 = (DateTime)this.m_dtListData.Compute("Max(" + this.m_finishDateColumnName + ")", "");
					}
					catch (InvalidCastException)
					{
						dateTime5 = dateTime3;
					}
					dateTime6 = ((dateTime5 >= dateTime4) ? dateTime5 : dateTime4);
				}
				else
				{
					dateTime3 = this.m_web.ServerNow;
					dateTime6 = dateTime3;
				}
				dateTime3 = dateTime3.Date;
				dateTime6 = dateTime6.Date;
				int num = (int)(this.m_context.RegionalSettings.FirstDayOfWeek - (uint)dateTime3.DayOfWeek);
				if (num > 0)
				{
					num -= 7;
				}
				DateTime dateTime7 = dateTime3.AddDays((double)num);
				DateTime dateTime8 = dateTime7.AddDays(90.0);
				if (dateTime8 < dateTime6)
				{
					dateTime8 = dateTime6;
				}
				DateTime dateTime9 = (this.m_context.IsDesignTime ? dateTime7.AddDays(41.0) : dateTime7.AddYears(2).AddDays(-1.0));
				if (dateTime8 > dateTime9)
				{
					dateTime8 = dateTime9;
				}
				int num2 = (int)(this.m_context.RegionalSettings.FirstDayOfWeek - 1U);
				if (num2 == -1)
				{
					num2 = 6;
				}
				int num3 = num2 - (int)dateTime8.DayOfWeek;
				if (num3 < 0)
				{
					num3 += 7;
				}
				dateTime8 = dateTime8.AddDays((double)num3);
				writer.WriteLine("       <table class=\"ms-ganttOuterTable\" cellpadding=\"0\" cellspacing=\"0\" ><tr><td style=\"vertical-align:top;\" >");
				writer.WriteLine("        <div class=\"{0}\" >", this.GetGanttDivClass());
				writer.WriteLine("         <table cellpadding=\"0\" cellspacing=\"0\" id=\"GanttTable\" class=\"ms-ganttInnerTable\" {0}>", this.GetDragDropEventHookups());
				writer.WriteLine("            <tr>");
				string text = this.m_dataSourceList.Fields.GetFieldByInternalName(this.m_taskTitleColumnName).Title;
				text = SPHttpUtility.HtmlEncode(text);
				writer.WriteLine("               <th scope=\"col\" rowspan=\"2\" class=\"ms-ganttTitleHeaderCell\">{0}</th>", text);
				DateTime dateTime10 = dateTime7;
				while (dateTime10 <= dateTime8)
				{
					SimpleDate simpleDate = new SimpleDate(dateTime10.Year, dateTime10.Month, dateTime10.Day);
					int num4 = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
					SimpleDate simpleDate2 = new SimpleDate(dateTime10.Year, dateTime10.Month, dateTime10.Day);
					SPIntlCal.JulianDayToLocal((SPCalendarType)this.m_context.RegionalSettings.CalendarType, num4, ref simpleDate2, this.m_dateOptions.HijriAdjustment);
					writer.WriteLine("               <th scope=\"col\" class=\"ms-ganttMajorTimeUnitHeaderCell\" colspan=\"7\">{0}</th>", this.m_dateOptions.GetShortDateString(simpleDate2));
					dateTime10 = dateTime10.AddDays(7.0);
				}
				writer.WriteLine("            </tr>");
				writer.WriteLine("            <tr class=\"ms-ganttDetailTimeUnitRow\">");
				DateTime dateTime11 = dateTime7;
				while (dateTime11 <= dateTime8)
				{
					writer.Write(this.GetTimeUnitGroupHeader(dateTime11));
					dateTime11 = dateTime11.AddDays(7.0);
				}
				writer.WriteLine("</tr>");
				bool flag = this.m_dataSourceList.Fields.Contains(SPBuiltInFieldId.fRecurrence);
				int i = 10;
				if (this.m_dtListData != null)
				{
					int j = (this.m_context.IsDesignTime ? Math.Min(this.m_dtListData.Rows.Count, 10) : this.m_dtListData.Rows.Count);
					int num5 = 0;
					while (j > 0)
					{
						if (num5 >= this.m_dtListData.Rows.Count)
						{
							break;
						}
						DataRow dataRow = this.m_dtListData.Rows[num5];
						if (this.WriteGanttRow(dateTime7, dateTime8, dataRow, writer, flag))
						{
							j--;
							i--;
						}
						num5++;
					}
				}
				while (i > 0)
				{
					this.WriteGanttRow(dateTime7, dateTime8, null, writer, flag);
					i--;
				}
				writer.WriteLine("            <tr height='1px'>");
				writer.WriteLine("              <td><img src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif' width='100px' height='1px' alt=''/></td>");
				DateTime dateTime12 = dateTime7;
				while (dateTime12 <= dateTime8)
				{
					writer.Write("<td height='1px'><img src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif' width='{0}px' height='1px' alt=''/></td>", 16.ToString(CultureInfo.InvariantCulture));
					dateTime12 = dateTime12.AddDays(1.0);
				}
				writer.WriteLine("            </tr></table></div></td></tr></table>");
			}
			else
			{
				writer.Write("<div class=\"ms-descriptiontext\" style=\"padding: 5px;\">");
				writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("GanttNotRendered", new object[0])));
				writer.WriteLine("</div>");
			}
			base.Render(writer);
		}

		// Token: 0x0601685F RID: 92255 RVA: 0x0089EC68 File Offset: 0x0089CE68
		private string GetTimeUnitGroupHeader(DateTime periodStart)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 7; i++)
			{
				DateTime dateTime = periodStart.AddDays((double)i);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<th scope=\"col\"><abbr title=\"{0}\">{1}</abbr></th>", new object[]
				{
					this.m_dateOptions.DayNames[(int)dateTime.DayOfWeek],
					this.m_dateOptions.GetDaysSuperShortAbbreviation()[(int)dateTime.DayOfWeek]
				});
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400E663 RID: 58979
		private const int minimumNumberOfGanttDays = 91;

		// Token: 0x0400E664 RID: 58980
		private const int maximumNumberOfGanttYears = 2;

		// Token: 0x0400E665 RID: 58981
		private const int minimumNumberOfGanttRows = 10;

		// Token: 0x0400E666 RID: 58982
		private const int cellWidth = 16;

		// Token: 0x0400E667 RID: 58983
		private const int cellHeight = 20;

		// Token: 0x0400E668 RID: 58984
		private const int maximumWeeksInDesignMode = 6;

		// Token: 0x0400E669 RID: 58985
		private const int maximumItemsInDesignMode = 10;

		// Token: 0x0400E66A RID: 58986
		private SPList m_dataSourceList;

		// Token: 0x0400E66B RID: 58987
		private SPContext m_context;

		// Token: 0x0400E66C RID: 58988
		private string m_startDateColumnName;

		// Token: 0x0400E66D RID: 58989
		private string m_finishDateColumnName;

		// Token: 0x0400E66E RID: 58990
		private string m_taskTitleColumnName;

		// Token: 0x0400E66F RID: 58991
		private string m_percentCompleteColumnName;

		// Token: 0x0400E670 RID: 58992
		private DataTable m_dtListData;

		// Token: 0x0400E671 RID: 58993
		private short m_workDays;

		// Token: 0x0400E672 RID: 58994
		private DateOptions m_dateOptions;

		// Token: 0x0400E673 RID: 58995
		private SPWeb m_web;

		// Token: 0x0400E674 RID: 58996
		private HtmlInputHidden hiddenDataInputOffset;

		// Token: 0x0400E675 RID: 58997
		private HtmlInputHidden hiddenDataInputListItemId;

		// Token: 0x0400E676 RID: 58998
		private HtmlInputHidden hiddenDataInputOriginalTaskStartDate;

		// Token: 0x0400E677 RID: 58999
		private HtmlInputHidden hiddenDataInputOriginalTaskFinishDate;

		// Token: 0x020023CC RID: 9164
		private enum GanttBarType : byte
		{
			// Token: 0x0400E67A RID: 59002
			LeftBar,
			// Token: 0x0400E67B RID: 59003
			MiddleBar,
			// Token: 0x0400E67C RID: 59004
			RightBar,
			// Token: 0x0400E67D RID: 59005
			MileStone,
			// Token: 0x0400E67E RID: 59006
			Empty
		}
	}
}
