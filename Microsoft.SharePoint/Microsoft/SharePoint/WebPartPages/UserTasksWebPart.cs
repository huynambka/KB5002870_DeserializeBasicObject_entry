using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F7B RID: 12155
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/UserTasks")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class UserTasksWebPart : AggregationWebPart
	{
		// Token: 0x0601D760 RID: 120672 RVA: 0x00A2495D File Offset: 0x00A22B5D
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public UserTasksWebPart()
		{
			base.UseDefaultStyles = false;
		}

		// Token: 0x0601D761 RID: 120673 RVA: 0x00A24974 File Offset: 0x00A22B74
		protected override void WriteHeaderRow()
		{
			base.Write("<tr valign=\"top\" class=\"ms-viewheadertr\">");
			base.WriteStartDefaultTextCellHeaderTag();
			base.Write(SPResource.GetString("TypeColumn", new object[0]));
			base.WriteBlankImage();
			base.WriteEndDefaultTextCellHeaderTag();
			base.WriteStartDefaultTextCellHeaderTag();
			base.Write(SPResource.GetString("TaskColumn", new object[0]));
			base.WriteEndDefaultTextCellHeaderTag();
			if (this.DisplayItemLinkColumn)
			{
				base.WriteStartDefaultTextCellHeaderTag();
				base.Write(SPResource.GetString("ItemLinkColumn", new object[0]));
				base.WriteEndDefaultTextCellHeaderTag();
			}
			base.WriteStartDefaultTextCellHeaderTag();
			base.Write(SPResource.GetString("DueDateColumn", new object[0]));
			base.WriteEndDefaultTextCellHeaderTag();
			base.Write("</tr>");
		}

		// Token: 0x0601D762 RID: 120674 RVA: 0x00A24A30 File Offset: 0x00A22C30
		protected override bool WriteItemRow(DataRow row, bool alternate)
		{
			string text = (string)row[SPBuiltInFieldId.Title.ToString("B")];
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("NoTitle", new object[0]);
			}
			string text2 = (string)row[SPBuiltInFieldId.ID.ToString("B")];
			string text3 = (string)row["ListID"];
			string text4 = (string)row["WebID"];
			string text5 = (string)row[SPBuiltInFieldId.WorkflowLink.ToString("B")];
			string text6 = (string)row[SPBuiltInFieldId.TaskDueDate.ToString("B")];
			string text7 = (string)row[SPBuiltInFieldId.FSObjType.ToString("B")];
			string[] array = text5.Split(UserTasksWebPart.commaSpace, 10, StringSplitOptions.None);
			string text8 = "";
			string text9 = "";
			if (array != null && array.Length == 2)
			{
				text9 = array[0];
				text8 = array[1];
			}
			string text10;
			if (text7.EndsWith("1"))
			{
				text10 = SPUtility.ContextImagesRoot + "folder.gif";
			}
			else
			{
				text10 = SPUtility.ContextImagesRoot + "sts_list_tasks16.gif";
			}
			base.Write("<tr");
			if (alternate)
			{
				base.Write(" class=\"ms-alternating\"");
			}
			base.Write(">");
			base.Write("<td  align=\"left\" class=\"ms-vb-icon\">");
			base.WriteBeginAnchor();
			base.Write("href=\"");
			base.Write(SPHttpUtility.HtmlUrlAttributeEncode(base.GetDisplayFormUrlForId(text2, text3, text4)));
			base.Write("\">");
			base.Write("<img border=\"0\" src=\"");
			base.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(text10, true)));
			base.Write("\" alt=\"");
			base.Write(SPHttpUtility.HtmlEncode(text));
			base.Write("\" /></a></td>");
			base.WriteStartDefaultTextCellTag(false);
			base.WriteBeginAnchor();
			base.Write("href=\"");
			base.Write(SPHttpUtility.HtmlUrlAttributeEncode(base.GetDisplayFormUrlForId(text2, text3, text4)));
			base.Write("\">");
			base.Write(SPHttpUtility.HtmlEncode(text));
			base.Write("</a></td>");
			if (this.DisplayItemLinkColumn)
			{
				base.WriteStartDefaultTextCellTag(false);
				base.WriteBeginAnchor();
				base.Write("href=\"");
				base.Write(SPHttpUtility.HtmlUrlAttributeEncode(text9));
				base.Write("\">");
				base.Write(SPHttpUtility.HtmlEncode(text8));
				base.Write("</a></td>");
			}
			base.WriteStartDefaultTextCellTag(true);
			base.Write(SPHttpUtility.HtmlEncode(base.GetLocaleSensitiveDate(text6)));
			base.Write("</td>");
			base.Write("</tr>");
			return true;
		}

		// Token: 0x0601D763 RID: 120675 RVA: 0x00A24CF4 File Offset: 0x00A22EF4
		protected override SortedList GetEligibleItems()
		{
			SPSiteDataQuery spsiteDataQuery = new SPSiteDataQuery();
			string text = "<Where><Eq><FieldRef ID=\"" + SPBuiltInFieldId.AssignedTo.ToString("B") + "\" LookupId=\"TRUE\"/>";
			text = text + "<Value Type=\"Integer\">" + base.UserId + "</Value></Eq></Where>";
			string text2 = "<OrderBy><FieldRef ID=\"" + SPBuiltInFieldId.TaskDueDate.ToString("B") + "\"/></OrderBy>";
			spsiteDataQuery.Query = text + text2;
			spsiteDataQuery.Lists = "<Lists ServerTemplate=\"107\"/>";
			spsiteDataQuery.ViewFields = "<FieldRef ID=\"" + SPBuiltInFieldId.Title.ToString("B") + "\"/>";
			SPSiteDataQuery spsiteDataQuery2 = spsiteDataQuery;
			spsiteDataQuery2.ViewFields = spsiteDataQuery2.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.TaskDueDate.ToString("B") + "\" Nullable=\"TRUE\"/>";
			SPSiteDataQuery spsiteDataQuery3 = spsiteDataQuery;
			spsiteDataQuery3.ViewFields = spsiteDataQuery3.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.Completed.ToString("B") + "\" Nullable=\"TRUE\"/>";
			SPSiteDataQuery spsiteDataQuery4 = spsiteDataQuery;
			spsiteDataQuery4.ViewFields = spsiteDataQuery4.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.PercentComplete.ToString("B") + "\" Nullable=\"TRUE\"/>";
			SPSiteDataQuery spsiteDataQuery5 = spsiteDataQuery;
			spsiteDataQuery5.ViewFields = spsiteDataQuery5.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.TaskStatus.ToString("B") + "\" Nullable=\"TRUE\"/>";
			SPSiteDataQuery spsiteDataQuery6 = spsiteDataQuery;
			spsiteDataQuery6.ViewFields = spsiteDataQuery6.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.WorkflowLink.ToString("B") + "\" Nullable=\"TRUE\" Type=\"URL\"/>";
			SPSiteDataQuery spsiteDataQuery7 = spsiteDataQuery;
			spsiteDataQuery7.ViewFields = spsiteDataQuery7.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.FileRef.ToString("B") + "\"/>";
			SPSiteDataQuery spsiteDataQuery8 = spsiteDataQuery;
			spsiteDataQuery8.ViewFields = spsiteDataQuery8.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.ID.ToString("B") + "\"/>";
			SPSiteDataQuery spsiteDataQuery9 = spsiteDataQuery;
			spsiteDataQuery9.ViewFields = spsiteDataQuery9.ViewFields + "<FieldRef ID=\"" + SPBuiltInFieldId.FSObjType.ToString("B") + "\"/>";
			base.SetQueryFromProps(spsiteDataQuery);
			DataTable dataTable = base.RunQuery(spsiteDataQuery);
			SortedList sortedList = new SortedList();
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,Tasks_Completed;", "core", base.Web.Language);
			int num = 0;
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text3 = (string)dataRow[SPBuiltInFieldId.Completed.ToString("B")];
				string text4 = (string)dataRow[SPBuiltInFieldId.PercentComplete.ToString("B")];
				string text5 = (string)dataRow[SPBuiltInFieldId.TaskStatus.ToString("B")];
				if (text3 != "1" && text4 != null && !text4.StartsWith("1.0", true, CultureInfo.InvariantCulture) && localizedString != text5)
				{
					sortedList.Add(num++, dataRow);
				}
			}
			return sortedList;
		}

		// Token: 0x0601D764 RID: 120676 RVA: 0x00A25048 File Offset: 0x00A23248
		public bool ShouldSerializeDisplayItemLinkColumn()
		{
			return true;
		}

		// Token: 0x0601D765 RID: 120677 RVA: 0x00A2504C File Offset: 0x00A2324C
		protected override SortedList GetDesignTimeItems()
		{
			DataRow dataRow = new DataTable
			{
				Locale = CultureInfo.InvariantCulture,
				Columns = 
				{
					SPBuiltInFieldId.Title.ToString("B"),
					SPBuiltInFieldId.TaskDueDate.ToString("B"),
					SPBuiltInFieldId.Completed.ToString("B"),
					SPBuiltInFieldId.PercentComplete.ToString("B"),
					SPBuiltInFieldId.TaskStatus.ToString("B"),
					SPBuiltInFieldId.WorkflowLink.ToString("B"),
					SPBuiltInFieldId.FileRef.ToString("B"),
					SPBuiltInFieldId.ID.ToString("B"),
					SPBuiltInFieldId.FSObjType.ToString("B"),
					"ListId",
					"WebId"
				}
			}.Rows.Add(new object[0]);
			dataRow[SPBuiltInFieldId.Title.ToString("B")] = this.LoadResource("AggregationDesignTimeTitle");
			dataRow[SPBuiltInFieldId.TaskDueDate.ToString("B")] = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
			dataRow[SPBuiltInFieldId.Completed.ToString("B")] = "0";
			dataRow[SPBuiltInFieldId.PercentComplete.ToString("B")] = "0.0";
			dataRow[SPBuiltInFieldId.TaskStatus.ToString("B")] = "";
			dataRow[SPBuiltInFieldId.WorkflowLink.ToString("B")] = "";
			dataRow[SPBuiltInFieldId.FileRef.ToString("B")] = this.LoadResource("AggregationDesignTimeFieldRef");
			dataRow[SPBuiltInFieldId.ID.ToString("B")] = Guid.NewGuid().ToString("B");
			dataRow[SPBuiltInFieldId.FSObjType.ToString("B")] = "0";
			dataRow["ListId"] = Guid.NewGuid().ToString();
			dataRow["WebId"] = Guid.NewGuid().ToString();
			return new SortedList { { "", dataRow } };
		}

		// Token: 0x170097BD RID: 38845
		// (get) Token: 0x0601D766 RID: 120678 RVA: 0x00A25340 File Offset: 0x00A23540
		// (set) Token: 0x0601D767 RID: 120679 RVA: 0x00A25348 File Offset: 0x00A23548
		[WebPartStorage(Storage.Shared)]
		[XmlElement("DisplayItemLinkColumn", IsNullable = false)]
		[Resources("DisplayItemLinkColumnName", "Data", "DisplayItemLinkColumnDesc")]
		[DefaultValue(true)]
		public bool DisplayItemLinkColumn
		{
			get
			{
				return this.m_displayItemLink;
			}
			set
			{
				this.m_displayItemLink = value;
			}
		}

		// Token: 0x170097BE RID: 38846
		// (get) Token: 0x0601D768 RID: 120680 RVA: 0x00A25351 File Offset: 0x00A23551
		protected override uint QueryRowLimit
		{
			get
			{
				return 2147483647U;
			}
		}

		// Token: 0x04018ADD RID: 101085
		private static string[] commaSpace = new string[] { ", " };

		// Token: 0x04018ADE RID: 101086
		private bool m_displayItemLink = true;
	}
}
