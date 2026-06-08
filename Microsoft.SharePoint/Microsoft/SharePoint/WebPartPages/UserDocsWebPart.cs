using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F79 RID: 12153
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/UserDocs")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class UserDocsWebPart : AggregationWebPart
	{
		// Token: 0x0601D743 RID: 120643 RVA: 0x00A237AC File Offset: 0x00A219AC
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public UserDocsWebPart()
		{
			base.UseDefaultStyles = false;
		}

		// Token: 0x0601D744 RID: 120644 RVA: 0x00A237CC File Offset: 0x00A219CC
		protected override void WriteHeaderRow()
		{
			base.Write("<tr valign=\"top\" class=\"ms-viewheadertr\">");
			base.WriteStartDefaultTextCellHeaderTag();
			base.Write(SPResource.GetString("TypeColumn", new object[0]));
			base.WriteBlankImage();
			base.WriteEndDefaultTextCellHeaderTag();
			base.WriteStartDefaultTextCellHeaderTag();
			base.Write(SPResource.GetString("NameColumn", new object[0]));
			base.WriteEndDefaultTextCellHeaderTag();
			base.WriteStartDefaultTextCellHeaderTag();
			base.Write(SPResource.GetString("DateColumn", new object[0]));
			base.WriteEndDefaultTextCellHeaderTag();
			if (this.DisplayFolderColumn)
			{
				base.WriteStartDefaultTextCellHeaderTag();
				base.Write(SPResource.GetString("LocationColumnHeader", new object[0]));
				base.WriteEndDefaultTextCellHeaderTag();
			}
			base.WriteStartDefaultTextCellHeaderTag();
			base.Write(SPResource.GetString("ViewProperties", new object[0]));
			base.WriteEndDefaultTextCellHeaderTag();
			base.Write("</tr>");
		}

		// Token: 0x0601D745 RID: 120645 RVA: 0x00A238A8 File Offset: 0x00A21AA8
		protected override bool WriteItemRow(DataRow row, bool alternate)
		{
			string text = (string)row[SPBuiltInFieldId.FileRef.ToString("B")];
			string text2 = (string)row[SPBuiltInFieldId.Modified.ToString("B")];
			string text3 = (string)row[SPBuiltInFieldId.ID.ToString("B")];
			string text4 = (string)row[SPBuiltInFieldId.PermMask.ToString("B")];
			string text5 = (string)row[SPBuiltInFieldId.ProgId.ToString("B")];
			string text6 = (string)row["ListID"];
			string text7 = (string)row["WebID"];
			string text8 = (string)row["ListProperty.RootFolder"];
			string text9 = (string)row["ListProperty.Title"];
			string text10 = (string)row["ListProperty.DefaultItemOpen"];
			string text11 = UserDocsWebPart.GetValuePart(text);
			string valuePart = UserDocsWebPart.GetValuePart((string)row[UserDocsWebPart.ID_CheckedOutUser]);
			string valuePart2 = UserDocsWebPart.GetValuePart((string)row[UserDocsWebPart.ID_IsCheckedoutToLocal]);
			string text12;
			string text13;
			Utility.SplitUrl(text11, out text12, out text13);
			if (!this.ShouldDisplayFile(Path.GetExtension(text13)))
			{
				return false;
			}
			if (!text11.StartsWith("/"))
			{
				text11 = "/" + text11;
			}
			int num = text12.LastIndexOf('/');
			string text14 = text12.Substring(num + 1);
			num = text11.LastIndexOf('/');
			string text15 = text11.Substring(0, num);
			string text16;
			string text17;
			SPUtility.GetIconAndControl(base.Web, text13, text5, IconSize.Size16, out text16, out text17);
			text16 = SPUtility.ContextImagesRoot + text16;
			base.Write("<tr");
			if (alternate)
			{
				base.Write(" class=\"ms-alternating\"");
			}
			base.Write(">");
			base.Write("<td align=\"left\" style=\"padding-bottom:1px\" class=\"ms-vb-icon\">");
			this.WriteLaunchClientStartAnchor(text17, text17, text11, valuePart, valuePart2, text4, text5, text10);
			base.Write("<img border=\"0\" src=\"");
			base.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(text16, true)));
			base.Write("\" alt=\"");
			base.Write(SPEncode.HtmlEncode(text13));
			base.Write("\" />");
			if (!string.IsNullOrEmpty(valuePart))
			{
				base.Write("<img src=\"" + SPUtility.ContextImagesRoot + "checkoutoverlay.gif\" ");
				base.Write("class=\"ms-vb-icon-overlay\" />");
			}
			base.Write("</a></td>");
			base.WriteStartDefaultTextCellTag(false);
			this.WriteLaunchClientStartAnchor(text17, text17, text11, valuePart, valuePart2, text4, text5, text10);
			base.Write(SPEncode.HtmlEncode(Path.GetFileNameWithoutExtension(text13)));
			base.Write("</a></td>");
			base.WriteStartDefaultTextCellTag(true);
			base.Write(SPEncode.HtmlEncode(base.GetLocaleSensitiveDate(text2)));
			base.Write("</td>");
			if (this.DisplayFolderColumn)
			{
				string text18 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(text15, true));
				string text19 = SPHttpUtility.HtmlUrlAttributeEncode(base.Web.Site.MakeFullUrl(text15));
				base.WriteStartDefaultTextCellTag(false);
				base.Write("<a href=\"");
				base.Write(text18);
				base.Write("\" title=\"");
				base.Write(text19);
				base.Write("\"");
				if (base.FramedPart)
				{
					base.Write(" target='_top'");
				}
				base.Write(">");
				if (string.Compare(text15, text8, StringComparison.OrdinalIgnoreCase) == 0)
				{
					base.Write(SPEncode.HtmlEncode(text9));
				}
				else
				{
					base.Write(SPEncode.HtmlEncode(text14));
				}
				base.Write("</a></td>");
			}
			base.Write("<td  align=\"center\" style=\"padding-bottom:1px\" class=\"ms-vb\">");
			base.Write("<a href=\"");
			base.Write(SPHttpUtility.HtmlUrlAttributeEncode(base.GetDisplayFormUrlForId(text3, text6, text7)));
			base.Write("\"");
			if (base.FramedPart)
			{
				base.Write(" target='_top'");
			}
			base.Write(">");
			base.Write("<img border=\"0\" src=\"" + SPUtility.ContextImagesRoot + "edititem.gif\" alt=\"");
			base.Write(SPResource.GetString("ViewProperties", new object[0]));
			base.Write("\" />");
			base.Write("</a></td>");
			base.Write("</tr>");
			return true;
		}

		// Token: 0x0601D746 RID: 120646 RVA: 0x00A23CF0 File Offset: 0x00A21EF0
		private bool ShouldDisplayFile(string fileExtension)
		{
			if (this.m_HideFileTypes == null)
			{
				return true;
			}
			foreach (string text in this.m_HideFileTypes.Split(new char[] { ';' }))
			{
				if (string.Compare(text, fileExtension, true, CultureInfo.InvariantCulture) == 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0601D747 RID: 120647 RVA: 0x00A23D50 File Offset: 0x00A21F50
		private void WriteLaunchClientStartAnchor(string control1, string control2, string fileurl, string checkOutUserId, string checkedOutToLocal, string permMask, string strProgId, string strDefaultItemOpen)
		{
			base.WriteBeginAnchor();
			base.Write("href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(fileurl, true)));
			base.Write("\"");
			base.Write(" onmousedown=\"return VerifyHref(this, event, ");
			this.AddJScriptFunctionParam(strDefaultItemOpen, true, false);
			this.AddJScriptFunctionParam(control2, true, false);
			this.AddJScriptFunctionParam(this.StrServerFileRedirect(fileurl, strProgId), false, SPUtility.ImprovedDurableLinksEnabled());
			base.Write(")\"");
			base.Write(" onclick=\"return DispEx(this,event,");
			this.AddJScriptFunctionParam("TRUE", true, false);
			this.AddJScriptFunctionParam("FALSE", true, false);
			this.AddJScriptFunctionParam("FALSE", true, false);
			this.AddJScriptFunctionParam(control1, true, false);
			this.AddJScriptFunctionParam(strDefaultItemOpen, true, false);
			this.AddJScriptFunctionParam(control2, true, false);
			this.AddJScriptFunctionParam("", true, false);
			this.AddJScriptFunctionParam(this.StrServerFileRedirect(fileurl, strProgId), true, SPUtility.ImprovedDurableLinksEnabled());
			this.AddJScriptFunctionParam(checkOutUserId, true, false);
			this.AddJScriptFunctionParam(Convert.ToString(base.Web.CurrentUser.ID, CultureInfo.InvariantCulture), true, false);
			this.AddJScriptFunctionParam("0", true, false);
			this.AddJScriptFunctionParam(checkedOutToLocal, true, false);
			this.AddJScriptFunctionParam(permMask, false, false);
			base.Write(")\">");
		}

		// Token: 0x0601D748 RID: 120648 RVA: 0x00A23E90 File Offset: 0x00A22090
		private string StrServerFileRedirect(string strFileUrl, string strProgId)
		{
			string text = SPHttpUtility.UrlPathEncodeEx(strFileUrl, true);
			return '1' + SPUtility.MapToServerFileRedirect(base.Web, text, strProgId);
		}

		// Token: 0x0601D749 RID: 120649 RVA: 0x00A23EBE File Offset: 0x00A220BE
		private void AddJScriptFunctionParam(string param, bool addCommaAfter, bool ecmaEncode = false)
		{
			base.Write("'");
			base.Write(ecmaEncode ? SPHttpUtility.EcmaScriptStringLiteralEncode(param) : param);
			base.Write("'");
			if (addCommaAfter)
			{
				base.Write(",");
			}
		}

		// Token: 0x170097B8 RID: 38840
		// (get) Token: 0x0601D74A RID: 120650 RVA: 0x00A23EF6 File Offset: 0x00A220F6
		// (set) Token: 0x0601D74B RID: 120651 RVA: 0x00A23EFE File Offset: 0x00A220FE
		[XmlElement("QueryLastModifiedBy", IsNullable = false)]
		[DefaultValue(true)]
		[WebPartStorage(Storage.Shared)]
		[Resources("QueryLastModifiedByName", "Data", "QueryLastModifiedByDesc")]
		public bool QueryLastModifiedBy
		{
			get
			{
				return this.m_queryLastModifiedBy;
			}
			set
			{
				this.m_queryLastModifiedBy = value;
			}
		}

		// Token: 0x0601D74C RID: 120652 RVA: 0x00A23F07 File Offset: 0x00A22107
		public bool ShouldSerializeQueryLastModifiedBy()
		{
			return true;
		}

		// Token: 0x170097B9 RID: 38841
		// (get) Token: 0x0601D74D RID: 120653 RVA: 0x00A23F0A File Offset: 0x00A2210A
		// (set) Token: 0x0601D74E RID: 120654 RVA: 0x00A23F12 File Offset: 0x00A22112
		[Resources("QueryCreatedByName", "Data", "QueryCreatedByDesc")]
		[WebPartStorage(Storage.Shared)]
		[DefaultValue(false)]
		[XmlElement("QueryCreatedBy", IsNullable = false)]
		public bool QueryCreatedBy
		{
			get
			{
				return this.m_queryCreatedBy;
			}
			set
			{
				this.m_queryCreatedBy = value;
			}
		}

		// Token: 0x0601D74F RID: 120655 RVA: 0x00A23F1B File Offset: 0x00A2211B
		public bool ShouldSerializeQueryCreatedBy()
		{
			return true;
		}

		// Token: 0x170097BA RID: 38842
		// (get) Token: 0x0601D750 RID: 120656 RVA: 0x00A23F1E File Offset: 0x00A2211E
		// (set) Token: 0x0601D751 RID: 120657 RVA: 0x00A23F26 File Offset: 0x00A22126
		[XmlElement("QueryCheckedOutBy", IsNullable = false)]
		[WebPartStorage(Storage.Shared)]
		[Resources("QueryCheckedOutByName", "Data", "QueryCheckedOutByDesc")]
		[DefaultValue(false)]
		public bool QueryCheckedOutBy
		{
			get
			{
				return this.m_queryCheckedOutBy;
			}
			set
			{
				this.m_queryCheckedOutBy = value;
			}
		}

		// Token: 0x0601D752 RID: 120658 RVA: 0x00A23F2F File Offset: 0x00A2212F
		public bool ShouldSerializeQueryCheckedOutBy()
		{
			return true;
		}

		// Token: 0x170097BB RID: 38843
		// (get) Token: 0x0601D753 RID: 120659 RVA: 0x00A23F32 File Offset: 0x00A22132
		// (set) Token: 0x0601D754 RID: 120660 RVA: 0x00A23F3A File Offset: 0x00A2213A
		[WebPartStorage(Storage.Shared)]
		[DefaultValue(true)]
		[Resources("DisplayFolderColumnName", "Data", "DisplayFolderColumnDesc")]
		[XmlElement("DisplayFolderColumn", IsNullable = false)]
		public bool DisplayFolderColumn
		{
			get
			{
				return this.m_displayFolderColumn;
			}
			set
			{
				this.m_displayFolderColumn = value;
			}
		}

		// Token: 0x0601D755 RID: 120661 RVA: 0x00A23F43 File Offset: 0x00A22143
		public bool ShouldSerializeDisplayFolderColumn()
		{
			return true;
		}

		// Token: 0x0601D756 RID: 120662 RVA: 0x00A23F48 File Offset: 0x00A22148
		protected override SortedList GetEligibleItems()
		{
			DataTable dataTable = null;
			DataTable dataTable2 = null;
			DataTable dataTable3 = null;
			if (this.QueryCreatedBy)
			{
				SPSiteDataQuery spsiteDataQuery = this.GetQueryForField(SPBuiltInFieldId.Author.ToString("B"), true);
				dataTable = base.RunQuery(spsiteDataQuery);
			}
			if (this.QueryCheckedOutBy)
			{
				SPSiteDataQuery spsiteDataQuery = this.GetQueryForField(SPBuiltInFieldId.CheckoutUser.ToString("B"), true);
				dataTable2 = base.RunQuery(spsiteDataQuery);
			}
			if (this.QueryLastModifiedBy)
			{
				SPSiteDataQuery spsiteDataQuery = this.GetQueryForField(SPBuiltInFieldId.Editor.ToString("B"), true);
				dataTable3 = base.RunQuery(spsiteDataQuery);
			}
			SortedList sortedList = new SortedList(new UserDocsWebPart.DataRowComparer());
			Hashtable hashtable = new Hashtable();
			if (dataTable != null)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.AddDataRowToHashAndSortedList(dataRow, hashtable, sortedList);
				}
			}
			if (dataTable2 != null)
			{
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					this.AddDataRowToHashAndSortedList(dataRow2, hashtable, sortedList);
				}
			}
			if (dataTable3 != null)
			{
				foreach (object obj3 in dataTable3.Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					this.AddDataRowToHashAndSortedList(dataRow3, hashtable, sortedList);
				}
			}
			return sortedList;
		}

		// Token: 0x0601D757 RID: 120663 RVA: 0x00A24100 File Offset: 0x00A22300
		private void AddDataRowToHashAndSortedList(DataRow row, Hashtable htKeys, SortedList slDocs)
		{
			string text = (string)row[SPBuiltInFieldId.Modified.ToString("B")];
			string text2 = (string)row[SPBuiltInFieldId.UniqueId.ToString("B")];
			DateTime.Parse(text, CultureInfo.InvariantCulture);
			if ((DataRow)htKeys[text2] == null)
			{
				htKeys[text2] = row;
				slDocs.Add(row, row);
			}
		}

		// Token: 0x0601D758 RID: 120664 RVA: 0x00A24178 File Offset: 0x00A22378
		private SPSiteDataQuery GetQueryForField(string fieldNameOrId, bool useId)
		{
			SPSiteDataQuery spsiteDataQuery = new SPSiteDataQuery();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where><And><Eq><FieldRef ");
			if (useId)
			{
				stringBuilder.Append("ID=\"");
			}
			else
			{
				stringBuilder.Append("Name=\"");
			}
			stringBuilder.Append(fieldNameOrId);
			stringBuilder.Append("\" LookupId=\"TRUE\"/>");
			stringBuilder.Append("<Value Type=\"Integer\">");
			stringBuilder.Append(base.UserId);
			stringBuilder.Append("</Value></Eq>");
			stringBuilder.Append("<Eq><FieldRef ID=\"" + SPBuiltInFieldId.FSObjType.ToString("B") + "\"/>");
			stringBuilder.Append("<Value Type=\"int\">0</Value></Eq>");
			stringBuilder.Append("</And></Where>");
			string text = "<OrderBy><FieldRef ID=\"" + SPBuiltInFieldId.Modified.ToString("B") + "\" ";
			text += "Ascending=\"False\"/>";
			text = text + "<FieldRef ID=\"" + SPBuiltInFieldId.FileLeafRef.ToString("B") + "\" /></OrderBy>";
			spsiteDataQuery.Query = stringBuilder.ToString() + text;
			spsiteDataQuery.Lists = "<Lists BaseType=\"1\"/>";
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.Title.ToString("B") + "\"/>");
			stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.Modified.ToString("B") + "\"/>");
			stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.FileRef.ToString("B") + "\"/>");
			stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.FileLeafRef.ToString("B") + "\"/>");
			stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.ID.ToString("B") + "\"/>");
			stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.UniqueId.ToString("B") + "\"/>");
			stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.PermMask.ToString("B") + "\"/>");
			stringBuilder2.Append("<FieldRef ID=\"" + SPBuiltInFieldId.ProgId.ToString("B") + "\"/>");
			stringBuilder2.Append("<FieldRef ID=\"" + UserDocsWebPart.ID_IsCheckedoutToLocal + "\"/>");
			stringBuilder2.Append("<FieldRef ID=\"" + UserDocsWebPart.ID_CheckedOutUser + "\"/>");
			stringBuilder2.Append("<ListProperty Name=\"Title\"/>");
			stringBuilder2.Append("<ListProperty Name=\"RootFolder\"/>");
			stringBuilder2.Append("<ListProperty Name=\"DefaultItemOpen\"/>");
			spsiteDataQuery.ViewFields = stringBuilder2.ToString();
			base.SetQueryFromProps(spsiteDataQuery);
			return spsiteDataQuery;
		}

		// Token: 0x0601D759 RID: 120665 RVA: 0x00A24460 File Offset: 0x00A22660
		protected override SortedList GetDesignTimeItems()
		{
			DataRow dataRow = new DataTable
			{
				Locale = CultureInfo.InvariantCulture,
				Columns = 
				{
					SPBuiltInFieldId.Title.ToString("B"),
					SPBuiltInFieldId.FileRef.ToString("B"),
					SPBuiltInFieldId.FileLeafRef.ToString("B"),
					SPBuiltInFieldId.Modified.ToString("B"),
					SPBuiltInFieldId.UniqueId.ToString("B"),
					SPBuiltInFieldId.PermMask.ToString("B"),
					SPBuiltInFieldId.ID.ToString("B"),
					UserDocsWebPart.ID_IsCheckedoutToLocal,
					UserDocsWebPart.ID_CheckedOutUser,
					"ListId",
					"WebId",
					"ListProperty.RootFolder",
					"ListProperty.Title",
					SPBuiltInFieldId.ProgId.ToString("B"),
					"ListProperty.DefaultItemOpen"
				}
			}.Rows.Add(new object[0]);
			dataRow[SPBuiltInFieldId.Title.ToString("B")] = "";
			dataRow[SPBuiltInFieldId.FileRef.ToString("B")] = this.LoadResource("AggregationDesignTimeFieldRef");
			dataRow[SPBuiltInFieldId.FileLeafRef.ToString("B")] = this.LoadResource("AggregationDesignTimeFileLeafRef");
			dataRow[SPBuiltInFieldId.Modified.ToString("B")] = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
			dataRow[SPBuiltInFieldId.UniqueId.ToString("B")] = Guid.NewGuid().ToString();
			dataRow[SPBuiltInFieldId.PermMask.ToString("B")] = "";
			dataRow[SPBuiltInFieldId.ID.ToString("B")] = 1;
			dataRow["ListId"] = Guid.NewGuid().ToString();
			dataRow["WebId"] = Guid.NewGuid().ToString();
			dataRow[UserDocsWebPart.ID_IsCheckedoutToLocal] = "";
			dataRow[UserDocsWebPart.ID_CheckedOutUser] = "";
			dataRow["ListProperty.RootFolder"] = "";
			dataRow["ListProperty.Title"] = "";
			dataRow[SPBuiltInFieldId.ProgId.ToString("B")] = "";
			dataRow["ListProperty.DefaultItemOpen"] = "";
			return new SortedList(new UserDocsWebPart.DataRowComparer()) { { "", dataRow } };
		}

		// Token: 0x0601D75A RID: 120666 RVA: 0x00A247C4 File Offset: 0x00A229C4
		private static string GetValuePart(string str)
		{
			int num = str.IndexOf(";#");
			if (num == -1 || num >= str.Length - 1)
			{
				return "";
			}
			return str.Substring(num + 2);
		}

		// Token: 0x170097BC RID: 38844
		// (get) Token: 0x0601D75C RID: 120668 RVA: 0x00A24804 File Offset: 0x00A22A04
		// (set) Token: 0x0601D75B RID: 120667 RVA: 0x00A247FB File Offset: 0x00A229FB
		[Category("")]
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		public string HideFileTypes
		{
			get
			{
				return this.m_HideFileTypes;
			}
			set
			{
				this.m_HideFileTypes = value;
			}
		}

		// Token: 0x04018AD6 RID: 101078
		private bool m_queryLastModifiedBy = true;

		// Token: 0x04018AD7 RID: 101079
		private bool m_queryCreatedBy;

		// Token: 0x04018AD8 RID: 101080
		private bool m_queryCheckedOutBy;

		// Token: 0x04018AD9 RID: 101081
		private bool m_displayFolderColumn = true;

		// Token: 0x04018ADA RID: 101082
		private static string ID_CheckedOutUser = "{a7b731a3-1df1-4d74-a5c6-e2efba617ae2}";

		// Token: 0x04018ADB RID: 101083
		private static string ID_IsCheckedoutToLocal = "{cfaabd0f-bdbd-4bc2-b375-1e779e2cad08}";

		// Token: 0x04018ADC RID: 101084
		private string m_HideFileTypes;

		// Token: 0x02002F7A RID: 12154
		private class DataRowComparer : IComparer
		{
			// Token: 0x0601D75E RID: 120670 RVA: 0x00A24824 File Offset: 0x00A22A24
			public int Compare(object x, object y)
			{
				DataRow dataRow = (DataRow)x;
				DataRow dataRow2 = (DataRow)y;
				DateTime dateTime = DateTime.Parse((string)dataRow[SPBuiltInFieldId.Modified.ToString("B")], CultureInfo.InvariantCulture);
				DateTime dateTime2 = DateTime.Parse((string)dataRow2[SPBuiltInFieldId.Modified.ToString("B")], CultureInfo.InvariantCulture);
				if (DateTime.Compare(dateTime, dateTime2) != 0)
				{
					return -DateTime.Compare(dateTime, dateTime2);
				}
				string valuePart = UserDocsWebPart.GetValuePart((string)dataRow[SPBuiltInFieldId.FileLeafRef.ToString("B")]);
				string valuePart2 = UserDocsWebPart.GetValuePart((string)dataRow2[SPBuiltInFieldId.FileLeafRef.ToString("B")]);
				if (string.Compare(valuePart, valuePart2) != 0)
				{
					return string.Compare(valuePart, valuePart2);
				}
				string text = (string)dataRow[SPBuiltInFieldId.UniqueId.ToString("B")];
				string text2 = (string)dataRow2[SPBuiltInFieldId.UniqueId.ToString("B")];
				string.Compare(text, text2);
				return string.Compare(text, text2);
			}
		}
	}
}
