using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x02002FCE RID: 12238
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/GBW/WhatsNew")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Guid("85C38277-470A-434f-B836-5E0FB4F4223C")]
	[SupportsAttributeMarkup(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WhatsNewWebPart : WebPart, IDesignTimeHtmlProvider
	{
		// Token: 0x1700985D RID: 39005
		// (get) Token: 0x0601DA03 RID: 121347 RVA: 0x00A359FE File Offset: 0x00A33BFE
		// (set) Token: 0x0601DA04 RID: 121348 RVA: 0x00A35A06 File Offset: 0x00A33C06
		[XmlElement(ElementName = "NumItemsPerson")]
		[WebPartStorage(Storage.Personal)]
		public int NumItemsPerson
		{
			get
			{
				return this.maxItemsPerson;
			}
			set
			{
				if (base.ShouldValidate && (value < 1 || value > 100))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
				}
				this.maxItemsPerson = value;
			}
		}

		// Token: 0x1700985E RID: 39006
		// (get) Token: 0x0601DA05 RID: 121349 RVA: 0x00A35A30 File Offset: 0x00A33C30
		// (set) Token: 0x0601DA06 RID: 121350 RVA: 0x00A35A38 File Offset: 0x00A33C38
		[WebPartStorage(Storage.Personal)]
		[XmlElement(ElementName = "NumItemsShared")]
		public int NumItemsShared
		{
			get
			{
				return this.maxItemsShared;
			}
			set
			{
				if (base.ShouldValidate && (value < 1 || value > 100))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
				}
				this.maxItemsShared = value;
			}
		}

		// Token: 0x1700985F RID: 39007
		// (get) Token: 0x0601DA07 RID: 121351 RVA: 0x00A35A62 File Offset: 0x00A33C62
		// (set) Token: 0x0601DA08 RID: 121352 RVA: 0x00A35A6A File Offset: 0x00A33C6A
		[WebPartStorage(Storage.Personal)]
		[XmlElement(ElementName = "MaxDaysRetrieve")]
		public int MaxDaysRetrieve
		{
			get
			{
				return this.maxDaysRetrieve;
			}
			set
			{
				if (base.ShouldValidate && (value < 1 || value > 7))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyOverflowException"));
				}
				this.maxDaysRetrieve = value;
			}
		}

		// Token: 0x17009860 RID: 39008
		// (get) Token: 0x0601DA09 RID: 121353 RVA: 0x00A35A93 File Offset: 0x00A33C93
		// (set) Token: 0x0601DA0A RID: 121354 RVA: 0x00A35A9B File Offset: 0x00A33C9B
		[XmlElement(ElementName = "ShowDetails")]
		[WebPartStorage(Storage.Personal)]
		public bool ShowDetails { get; set; }

		// Token: 0x17009861 RID: 39009
		// (get) Token: 0x0601DA0B RID: 121355 RVA: 0x00A35AA4 File Offset: 0x00A33CA4
		// (set) Token: 0x0601DA0C RID: 121356 RVA: 0x00A35AAC File Offset: 0x00A33CAC
		[WebPartStorage(Storage.Personal)]
		[XmlElement(ElementName = "TargetConfig")]
		public string TargetConfig { get; set; }

		// Token: 0x0601DA0D RID: 121357 RVA: 0x00A35AB5 File Offset: 0x00A33CB5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601DA0E RID: 121358 RVA: 0x00A35AB8 File Offset: 0x00A33CB8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			return new ToolPart[]
			{
				new WhatsNewToolPart(),
				new WebPartToolPart()
			};
		}

		// Token: 0x0601DA0F RID: 121359 RVA: 0x00A35ADF File Offset: 0x00A33CDF
		public WhatsNewWebPart()
		{
			this.templateCreated = WebPartPageResource.GetString("WhatsNewTemplateCreated");
			this.templateModified = WebPartPageResource.GetString("WhatsNewTemplateModified");
		}

		// Token: 0x0601DA10 RID: 121360 RVA: 0x00A35B1C File Offset: 0x00A33D1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return base.RenderWebPartForDesign();
		}

		// Token: 0x0601DA11 RID: 121361 RVA: 0x00A35B24 File Offset: 0x00A33D24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			WhatsNewTargetConfig whatsNewTargetConfig = new WhatsNewTargetConfig(base.Web, this.TargetConfig);
			if (whatsNewTargetConfig.Count == 0)
			{
				this.RenderNoConfig(writer);
				return;
			}
			writer.Write("<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\" width=\"100%\">");
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				WhatsNewWebPart.QueryManager queryManager = new WhatsNewWebPart.PersonalQueryManager(base.Web, whatsNewTargetConfig, this.NumItemsPerson, this.MaxDaysRetrieve);
				if (queryManager.HasListToQuery)
				{
					this.RenderGroup(spchunkedStringBuffer, queryManager.ExecuteQuery(this.ShowDetails), WhatsNewWebPart.GetWebPartString("WhatsNewHeaderPersonal"));
					spchunkedStringBuffer.Append("<tr><td colspan=\"2\"><img src=\"" + SPUtility.ContextImagesRoot + "blank.gif\" height=\"5\" width=\"1\"/></td></tr>");
				}
				queryManager = new WhatsNewWebPart.SharedQueryManager(base.Web, whatsNewTargetConfig, this.NumItemsShared, this.MaxDaysRetrieve);
				if (queryManager.HasListToQuery)
				{
					this.RenderGroup(spchunkedStringBuffer, queryManager.ExecuteQuery(this.ShowDetails), WhatsNewWebPart.GetWebPartString("WhatsNewHeaderShared"));
				}
				writer.Write(spchunkedStringBuffer.ToString());
			}
			writer.Write("</table>");
		}

		// Token: 0x0601DA12 RID: 121362 RVA: 0x00A35C30 File Offset: 0x00A33E30
		private void RenderNoConfig(HtmlTextWriter writer)
		{
			writer.Write("<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\" width=\"100%\">");
			writer.Write("<tr><td class=\"ms-vb\">");
			if (base.DesignMode)
			{
				writer.WriteLine(WhatsNewWebPart.GetWebPartString("WhatsNewDefaultMessageDesignMode"));
			}
			else if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
			{
				writer.WriteLine(SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, "WhatsNewDefaultMessage")));
			}
			writer.Write("</td></tr>");
			writer.Write("</table>");
		}

		// Token: 0x0601DA13 RID: 121363 RVA: 0x00A35CA4 File Offset: 0x00A33EA4
		private void RenderGroup(SPChunkedStringBuffer cb, DataTable tableResult, string headerTitle)
		{
			int length = cb.Length;
			try
			{
				cb.Append("<tr class=\"ms-viewheadertr\"><th colspan=\"2\" class=\"ms-vh2\">");
				cb.Append(headerTitle);
				cb.Append("</th></tr>");
				if (tableResult.Rows.Count == 0)
				{
					cb.Append("<tr><td colspan=\"2\" class=\"ms-vb\">" + WhatsNewWebPart.GetResourceString("SMGenericEmptyMessage") + "</td></tr>");
				}
				else
				{
					foreach (object obj in tableResult.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.WriteDataRow(cb, dataRow);
					}
				}
			}
			catch (Exception ex)
			{
				cb.SetLength(length);
				cb.Append("<tr><td colspan=\"2\">");
				cb.Append(WhatsNewWebPart.GetWebPartString("GenericErrorText"));
				cb.Append("</td></tr><tr><td colspan=\"2\"><b>");
				cb.Append(SPHttpUtility.HtmlEncode(ex.Message));
				cb.Append("</b></td></tr>");
				string text = ex.Message + ex.StackTrace;
				if (ex.InnerException != null)
				{
					text = text + " Inner Exception: " + ex.InnerException.Message + ex.InnerException.StackTrace;
				}
				ULS.SendTraceTag(962880621U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, text);
			}
		}

		// Token: 0x0601DA14 RID: 121364 RVA: 0x00A35E04 File Offset: 0x00A34004
		private string GetDoclibDisplayScript(DataRow row, SPList list, string leafName)
		{
			string text = SPUtility.MapToControl(base.Web, leafName, string.Empty);
			string text2 = ((list.DefaultItemOpen == DefaultItemOpen.Browser) ? "1" : "0");
			SPFieldLookupValue spfieldLookupValue = row["CheckedOutUserId"] as SPFieldLookupValue;
			string text3 = ((spfieldLookupValue == null) ? string.Empty : spfieldLookupValue.LookupValue);
			string text4 = ((base.Web.CurrentUser != null) ? base.Web.CurrentUser.ID.ToString(CultureInfo.InvariantCulture) : string.Empty);
			string text5 = (list.ForceCheckout ? "1" : "0");
			return string.Format(CultureInfo.InvariantCulture, "return DispEx(this,event,'{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')", new object[]
			{
				"TRUE",
				"FALSE",
				"FALSE",
				text,
				text2,
				text,
				string.Empty,
				string.Empty,
				SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
				text4,
				text5,
				(string)row["IsCheckedoutToLocal"],
				(string)row["PermMask"]
			});
		}

		// Token: 0x0601DA15 RID: 121365 RVA: 0x00A35F40 File Offset: 0x00A34140
		private void WriteDataRow(SPChunkedStringBuffer cb, DataRow row)
		{
			SPList splist = base.Web.Lists[(Guid)row["ListID"]];
			string text = null;
			string text2 = null;
			string text6;
			if (splist.BaseType == SPBaseType.DocumentLibrary)
			{
				string text3 = (string)row["FileRef"];
				string text4;
				string text5;
				Utility.SplitUrl(text3, out text4, out text5);
				text2 = this.GetDoclibDisplayScript(row, splist, text5);
				text6 = base.Web.Site.MakeFullUrl(text3);
				text = text5;
			}
			else if (splist.BaseTemplate == SPListTemplateType.Links)
			{
				SPFieldUrlValue spfieldUrlValue = (SPFieldUrlValue)row["URL"];
				text6 = spfieldUrlValue.Url;
			}
			else
			{
				text6 = this.GetDispFormUrl(splist.ID, (int)row["ID"]);
			}
			if (text == null)
			{
				text = (string)row["Title"];
			}
			SPFieldLookupValue spfieldLookupValue;
			DateTime dateTime;
			string text7;
			if ((DateTime)row["Modified"] != (DateTime)row["Created"])
			{
				spfieldLookupValue = (SPFieldLookupValue)row["Editor"];
				dateTime = (DateTime)row["Modified"];
				text7 = this.templateModified;
			}
			else
			{
				spfieldLookupValue = (SPFieldLookupValue)row["Author"];
				dateTime = (DateTime)row["Created"];
				text7 = this.templateCreated;
			}
			string toolTipMessage = this.GetToolTipMessage(dateTime, spfieldLookupValue.LookupValue, splist.Title);
			string itemLinkHtmlNoEncode = WhatsNewWebPart.GetItemLinkHtmlNoEncode(text6, text2, toolTipMessage, SPHttpUtility.HtmlEncode(text));
			cb.Append("<tr>");
			cb.Append("<td style=\"padding-bottom: 5px\" class=\"ms-vb\"><nobr>");
			cb.Append("<img src=\"" + SPUtility.ContextImagesRoot + "square.gif\"/>");
			cb.Append("&#160;");
			cb.Append("</nobr></td>");
			cb.Append("<td width=\"100%\" class=\"ms-vb\" style=\"padding-left:5px;padding-bottom:5px\">");
			if (this.ShowDetails)
			{
				cb.Append(string.Format(CultureInfo.InvariantCulture, text7, new object[]
				{
					this.FormatDate(dateTime),
					SPHttpUtility.HtmlEncode(splist.Title),
					itemLinkHtmlNoEncode,
					this.GetPersonItem(spfieldLookupValue)
				}));
			}
			else
			{
				cb.Append(this.FormatDate(dateTime));
				cb.Append(" ");
				cb.Append(itemLinkHtmlNoEncode);
			}
			cb.Append("</td>");
			cb.Append("</tr>");
		}

		// Token: 0x0601DA16 RID: 121366 RVA: 0x00A3619C File Offset: 0x00A3439C
		private string GetToolTipMessage(DateTime dateTimeUTC, string userName, string listName)
		{
			return SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, WhatsNewWebPart.GetWebPartString("WhatsNewItemTooltip"), new object[]
			{
				SPUtility.FormatDate(base.Web, dateTimeUTC, SPDateFormat.DateTime),
				userName,
				listName
			}));
		}

		// Token: 0x0601DA17 RID: 121367 RVA: 0x00A361E4 File Offset: 0x00A343E4
		private static string GetItemLinkHtmlNoEncode(string linkTarget, string onclick, string toolTip, string title)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<a href=\"");
			stringBuilder.Append(linkTarget);
			stringBuilder.Append("\" title=\"");
			stringBuilder.Append(toolTip);
			stringBuilder.Append("\"");
			if (onclick != null)
			{
				stringBuilder.AppendFormat(" onclick=\"{0}\"", onclick);
			}
			stringBuilder.Append(">");
			stringBuilder.Append(title);
			stringBuilder.Append("</a>");
			return stringBuilder.ToString();
		}

		// Token: 0x0601DA18 RID: 121368 RVA: 0x00A36264 File Offset: 0x00A34464
		private string GetDispFormUrl(Guid listid, int itemid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPHttpUtility.UrlPathEncodeEx(base.Web.ServerRelativeUrl.TrimEnd(new char[] { '/' }), true));
			stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(base.Web) + "/copyutil.aspx?Use=id");
			stringBuilder.Append("&Action=dispform&ItemId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(itemid.ToString(CultureInfo.InvariantCulture)));
			stringBuilder.Append("&ListId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(listid.ToString("B")));
			stringBuilder.Append("&InThisWeb=1");
			stringBuilder.Append("&Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPUtility.GetPageUrlPath(HttpContext.Current)));
			return stringBuilder.ToString();
		}

		// Token: 0x0601DA19 RID: 121369 RVA: 0x00A36340 File Offset: 0x00A34540
		private string GetPersonItem(SPFieldLookupValue person)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<nobr><span>");
			stringBuilder.Append("<a href=\"");
			stringBuilder.Append(base.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Web) + "/userdisp.aspx"));
			stringBuilder.Append("?id=");
			stringBuilder.Append(person.LookupId.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("&Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPUtility.GetPageUrlPath(HttpContext.Current)));
			stringBuilder.Append("\">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(person.LookupValue));
			stringBuilder.Append("</a>");
			stringBuilder.Append("<img border=\"0\" height=\"1\" width=\"3\" src=\"" + SPUtility.ContextImagesRoot + "blank.gif\"/>");
			stringBuilder.Append("</span></nobr>");
			return stringBuilder.ToString();
		}

		// Token: 0x0601DA1A RID: 121370 RVA: 0x00A36434 File Offset: 0x00A34634
		private string FormatDate(DateTime utcTime)
		{
			SPTimeZone timeZone = SPContext.Current.RegionalSettings.TimeZone;
			DateTime dateTime = timeZone.UTCToLocalTime(DateTime.UtcNow);
			DateTime dateTime2 = timeZone.UTCToLocalTime(utcTime);
			if (dateTime.Year == dateTime2.Year && dateTime.Month == dateTime2.Month && dateTime.Day == dateTime2.Day)
			{
				return SPHttpUtility.HtmlEncode(SPUtility.FormatDate(base.Web, utcTime, SPDateFormat.TimeOnly));
			}
			return SPHttpUtility.HtmlEncode(SPUtility.FormatDate(base.Web, utcTime, SPDateFormat.DateOnly));
		}

		// Token: 0x0601DA1B RID: 121371 RVA: 0x00A364BA File Offset: 0x00A346BA
		private static string GetResourceString(string key)
		{
			return SPHttpUtility.HtmlEncode(SPResource.GetString(key, new object[0]));
		}

		// Token: 0x0601DA1C RID: 121372 RVA: 0x00A364CD File Offset: 0x00A346CD
		private static string GetWebPartString(string key)
		{
			return SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(key));
		}

		// Token: 0x04018C6B RID: 101483
		private const int NUMITEMS_DEFAULT = 5;

		// Token: 0x04018C6C RID: 101484
		private const int NUMITEMS_MAX = 100;

		// Token: 0x04018C6D RID: 101485
		private const int NUMITEMS_MIN = 1;

		// Token: 0x04018C6E RID: 101486
		internal const string FLD_ID = "ID";

		// Token: 0x04018C6F RID: 101487
		internal const string FLD_PERMMASK = "PermMask";

		// Token: 0x04018C70 RID: 101488
		internal const string FLD_WEBID = "WebID";

		// Token: 0x04018C71 RID: 101489
		internal const string FLD_LISTID = "ListID";

		// Token: 0x04018C72 RID: 101490
		internal const string FLD_MODIFIED = "Modified";

		// Token: 0x04018C73 RID: 101491
		internal const string FLD_CREATED = "Created";

		// Token: 0x04018C74 RID: 101492
		internal const string FLD_EDITOR = "Editor";

		// Token: 0x04018C75 RID: 101493
		internal const string FLD_AUTHOR = "Author";

		// Token: 0x04018C76 RID: 101494
		internal const string FLD_URL = "URL";

		// Token: 0x04018C77 RID: 101495
		internal const string FLD_CONTID = "ContentTypeId";

		// Token: 0x04018C78 RID: 101496
		internal const string FLD_BASENAME = "BaseName";

		// Token: 0x04018C79 RID: 101497
		internal const string FLD_DISCUSSION_TITLE = "DiscussionTitleLookup";

		// Token: 0x04018C7A RID: 101498
		internal const string FLD_CHECKEDOUTUSERID = "CheckedOutUserId";

		// Token: 0x04018C7B RID: 101499
		internal const string FLD_ISCHECKEDOUTTOLOCAL = "IsCheckedoutToLocal";

		// Token: 0x04018C7C RID: 101500
		private const string DOCLIB_ONCLICK = "return DispEx(this,event,'{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')";

		// Token: 0x04018C7D RID: 101501
		private int maxItemsPerson = 5;

		// Token: 0x04018C7E RID: 101502
		private int maxItemsShared = 5;

		// Token: 0x04018C7F RID: 101503
		private int maxDaysRetrieve = 3;

		// Token: 0x04018C80 RID: 101504
		private readonly string templateCreated;

		// Token: 0x04018C81 RID: 101505
		private readonly string templateModified;

		// Token: 0x02002FCF RID: 12239
		private abstract class QueryManager
		{
			// Token: 0x0601DA1D RID: 121373 RVA: 0x00A364DC File Offset: 0x00A346DC
			internal QueryManager(SPWeb web, int numMax, int daysMax)
			{
				this.web = web;
				this.numMax = numMax;
				this.daysMax = daysMax;
			}

			// Token: 0x17009862 RID: 39010
			// (get) Token: 0x0601DA1E RID: 121374 RVA: 0x00A36610 File Offset: 0x00A34810
			internal bool HasListToQuery
			{
				get
				{
					return this.configList.Count != 0;
				}
			}

			// Token: 0x0601DA1F RID: 121375 RVA: 0x00A36624 File Offset: 0x00A34824
			internal DataTable ExecuteQuery(bool splitCreatedUpdated)
			{
				SPTimeZone timeZone = SPContext.Current.RegionalSettings.TimeZone;
				DateTime dateTime = DateTime.UtcNow.AddDays((double)(-(double)this.daysMax));
				DataTable dataTable = this.CreateEmptyDataTable();
				if (this.web != null && this.web.CurrentUser == null && this is WhatsNewWebPart.PersonalQueryManager)
				{
					return dataTable;
				}
				foreach (WhatsNewWebPart.QueryItem queryItem in this.configList)
				{
					if (queryItem.lastItemModifiedDate < dateTime)
					{
						break;
					}
					if (queryItem.itemCount != 0)
					{
						this.ExecuteListQuery(timeZone.UTCToLocalTime(dateTime), dataTable, queryItem, splitCreatedUpdated);
						while (dataTable.Rows.Count > this.numMax)
						{
							dataTable.Rows.RemoveAt(this.numMax);
						}
						if (dataTable.Rows.Count == this.numMax)
						{
							dateTime = (DateTime)dataTable.Rows[this.numMax - 1]["Modified"];
						}
					}
				}
				return dataTable;
			}

			// Token: 0x0601DA20 RID: 121376 RVA: 0x00A3674C File Offset: 0x00A3494C
			private void ExecuteListQuery(DateTime bottomTime, DataTable master, WhatsNewWebPart.QueryItem target, bool splitCreatedUpdated)
			{
				SPList splist = this.web.Lists[target.listId];
				foreach (object obj in splist.GetItems(new SPQuery
				{
					Query = target.GetQueryString(bottomTime),
					ViewFields = target.GetFieldsString(this.presetFields.Keys),
					RowLimit = (uint)this.numMax,
					DatesInUtc = true,
					ViewAttributes = "Scope=\"Recursive\""
				}))
				{
					SPListItem splistItem = (SPListItem)obj;
					DataRow dataRow = master.NewRow();
					foreach (string text in this.presetFields.Keys)
					{
						object obj2 = splistItem.GetValue(text, false);
						string text2 = obj2 as string;
						if (text2 != null)
						{
							SPField fieldByInternalName = splistItem.Fields.GetFieldByInternalName(text);
							if (fieldByInternalName.Type != SPFieldType.Text && fieldByInternalName.Type != SPFieldType.Note && !SPListItem.IsLookupToDocsField(fieldByInternalName.InternalName))
							{
								obj2 = fieldByInternalName.GetFieldValue(text2);
							}
						}
						dataRow[text] = obj2;
					}
					dataRow["ID"] = splistItem.GetFieldValue("ID");
					dataRow["Title"] = splistItem.DisplayName;
					if (splist.BaseTemplate == SPListTemplateType.Links)
					{
						dataRow["URL"] = splistItem.GetFieldValue("URL");
					}
					if (splist.BaseType == SPBaseType.DocumentLibrary)
					{
						dataRow["CheckedOutUserId"] = splistItem.GetFieldValue("CheckedOutUserId");
						dataRow["IsCheckedoutToLocal"] = splistItem.GetFieldValue("IsCheckedoutToLocal");
					}
					dataRow["ListID"] = splist.ID;
					dataRow["WebID"] = this.web.ID;
					if (splitCreatedUpdated)
					{
						DateTime dateTime = (DateTime)dataRow["Modified"];
						DateTime dateTime2 = (DateTime)dataRow["Created"];
						TimeSpan timeSpan = new TimeSpan(0, 0, 5);
						TimeSpan timeSpan2 = ((dateTime > dateTime2) ? (dateTime - dateTime2) : (dateTime2 - dateTime));
						if (timeSpan2 > timeSpan)
						{
							DataRow dataRow2 = master.NewRow();
							foreach (object obj3 in master.Columns)
							{
								DataColumn dataColumn = (DataColumn)obj3;
								if (dataRow.Table.Columns.Contains(dataColumn.ColumnName))
								{
									dataRow2[dataColumn] = dataRow[dataColumn];
								}
							}
							dataRow2["Modified"] = dateTime2;
							dataRow2["Editor"] = dataRow["Author"];
							WhatsNewWebPart.QueryManager.LocateAndPlaceRow(master, dataRow2);
						}
					}
					WhatsNewWebPart.QueryManager.LocateAndPlaceRow(master, dataRow);
				}
			}

			// Token: 0x0601DA21 RID: 121377 RVA: 0x00A36A9C File Offset: 0x00A34C9C
			private static void LocateAndPlaceRow(DataTable master, DataRow row)
			{
				bool flag = false;
				DateTime dateTime = (DateTime)row["Modified"];
				for (int i = 0; i < master.Rows.Count; i++)
				{
					DateTime dateTime2 = (DateTime)master.Rows[i]["Modified"];
					if (dateTime > dateTime2)
					{
						flag = true;
						master.Rows.InsertAt(row, i);
						break;
					}
					if (dateTime == dateTime2 && (Guid)master.Rows[i]["WebID"] == (Guid)row["WebID"] && (Guid)master.Rows[i]["ListID"] == (Guid)row["ListID"] && (int)master.Rows[i]["ID"] == (int)row["ID"])
					{
						return;
					}
				}
				if (!flag)
				{
					master.Rows.Add(row);
				}
			}

			// Token: 0x0601DA22 RID: 121378 RVA: 0x00A36BC0 File Offset: 0x00A34DC0
			private DataTable CreateEmptyDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.CurrentCulture;
				foreach (string text in this.presetFields.Keys)
				{
					dataTable.Columns.Add(text, this.presetFields[text]);
				}
				foreach (string text2 in this.optionalFields.Keys)
				{
					dataTable.Columns.Add(text2, this.optionalFields[text2]);
				}
				dataTable.Columns.Add("ID", typeof(int));
				dataTable.Columns.Add("ListID", typeof(Guid));
				dataTable.Columns.Add("WebID", typeof(Guid));
				return dataTable;
			}

			// Token: 0x0601DA23 RID: 121379
			protected abstract bool VerifyTarget(WhatsNewWebPart.QueryItem listInfo);

			// Token: 0x0601DA24 RID: 121380 RVA: 0x00A36CE8 File Offset: 0x00A34EE8
			protected void InitializeListInfos(WhatsNewTargetConfig config)
			{
				for (int i = 0; i < config.Count; i++)
				{
					SPList splist = this.web.Lists[config.GetGuid(i)];
					WhatsNewWebPart.QueryItem queryItem = new WhatsNewWebPart.QueryItem();
					queryItem.listId = splist.ID;
					queryItem.baseType = splist.BaseType;
					queryItem.tempalteType = splist.BaseTemplate;
					queryItem.lastItemModifiedDate = splist.LastItemModifiedDate;
					queryItem.itemCount = splist.ItemCount;
					queryItem.fieldName = config.GetField(i);
					if (this.VerifyTarget(queryItem))
					{
						bool flag = false;
						for (int j = 0; j < this.configList.Count; j++)
						{
							if (this.configList[j].IsEqual(queryItem.listId, queryItem.fieldName))
							{
								flag = true;
								break;
							}
							if (this.configList[j].lastItemModifiedDate <= queryItem.lastItemModifiedDate)
							{
								this.configList.Insert(j, queryItem);
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							this.configList.Add(queryItem);
						}
					}
				}
			}

			// Token: 0x04018C84 RID: 101508
			protected SPWeb web;

			// Token: 0x04018C85 RID: 101509
			protected int numMax;

			// Token: 0x04018C86 RID: 101510
			protected int daysMax;

			// Token: 0x04018C87 RID: 101511
			protected List<WhatsNewWebPart.QueryItem> configList = new List<WhatsNewWebPart.QueryItem>();

			// Token: 0x04018C88 RID: 101512
			private Dictionary<string, Type> optionalFields = new Dictionary<string, Type>
			{
				{
					"URL",
					typeof(object)
				},
				{
					"IsCheckedoutToLocal",
					typeof(string)
				},
				{
					"CheckedOutUserId",
					typeof(object)
				}
			};

			// Token: 0x04018C89 RID: 101513
			private Dictionary<string, Type> presetFields = new Dictionary<string, Type>
			{
				{
					"Title",
					typeof(string)
				},
				{
					"FileRef",
					typeof(string)
				},
				{
					"ContentTypeId",
					typeof(string)
				},
				{
					"Modified",
					typeof(DateTime)
				},
				{
					"Created",
					typeof(DateTime)
				},
				{
					"Editor",
					typeof(object)
				},
				{
					"Author",
					typeof(object)
				},
				{
					"PermMask",
					typeof(string)
				}
			};
		}

		// Token: 0x02002FD0 RID: 12240
		private sealed class SharedQueryManager : WhatsNewWebPart.QueryManager
		{
			// Token: 0x0601DA25 RID: 121381 RVA: 0x00A36DFF File Offset: 0x00A34FFF
			public SharedQueryManager(SPWeb web, WhatsNewTargetConfig config, int numMax, int daysMax)
				: base(web, numMax, daysMax)
			{
				base.InitializeListInfos(config);
			}

			// Token: 0x0601DA26 RID: 121382 RVA: 0x00A36E12 File Offset: 0x00A35012
			protected override bool VerifyTarget(WhatsNewWebPart.QueryItem listInfo)
			{
				return listInfo.fieldName == null;
			}
		}

		// Token: 0x02002FD1 RID: 12241
		private sealed class PersonalQueryManager : WhatsNewWebPart.QueryManager
		{
			// Token: 0x0601DA27 RID: 121383 RVA: 0x00A36E1D File Offset: 0x00A3501D
			public PersonalQueryManager(SPWeb web, WhatsNewTargetConfig config, int numMax, int daysMax)
				: base(web, numMax, daysMax)
			{
				base.InitializeListInfos(config);
			}

			// Token: 0x0601DA28 RID: 121384 RVA: 0x00A36E30 File Offset: 0x00A35030
			protected override bool VerifyTarget(WhatsNewWebPart.QueryItem listInfo)
			{
				return listInfo.fieldName != null;
			}
		}

		// Token: 0x02002FD2 RID: 12242
		private sealed class QueryItem
		{
			// Token: 0x0601DA29 RID: 121385 RVA: 0x00A36E40 File Offset: 0x00A35040
			internal string GetQueryString(DateTime bottomTime)
			{
				string text = SPUtility.CreateISO8601DateTimeFromSystemDateTime(bottomTime);
				if (this.fieldName != null)
				{
					return "<Where><And><Eq><FieldRef Name=\"FSObjType\"/><Value Type=\"Integer\">0</Value></Eq><And>" + string.Format(CultureInfo.InvariantCulture, "<Or><Membership Type=\"CurrentUserGroups\"><FieldRef Name=\"{0}\"/></Membership>\r\n<Eq><FieldRef Name=\"{0}\"/><Value Type=\"Integer\"><UserID/></Value></Eq></Or>", new object[] { this.fieldName }) + string.Format(CultureInfo.InvariantCulture, "<Geq><FieldRef Name=\"Modified\"/><Value Type=\"DateTime\">{0}</Value></Geq>", new object[] { text }) + "</And></And></Where><OrderBy><FieldRef Name=\"Modified\" Ascending=\"FALSE\"/></OrderBy>";
				}
				return "<Where><And><Eq><FieldRef Name=\"FSObjType\"/><Value Type=\"Integer\">0</Value></Eq>" + string.Format(CultureInfo.InvariantCulture, "<Geq><FieldRef Name=\"Modified\"/><Value Type=\"DateTime\">{0}</Value></Geq>", new object[] { text }) + "</And></Where><OrderBy><FieldRef Name=\"Modified\" Ascending=\"FALSE\"/></OrderBy>";
			}

			// Token: 0x0601DA2A RID: 121386 RVA: 0x00A36ED4 File Offset: 0x00A350D4
			internal string GetFieldsString(IEnumerable<string> fields)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in fields)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[] { text }));
				}
				if (this.tempalteType == SPListTemplateType.Links)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[] { "URL" }));
				}
				if (this.baseType == SPBaseType.DocumentLibrary)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[] { "BaseName" }));
				}
				if (this.tempalteType == SPListTemplateType.DiscussionBoard)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[] { "DiscussionTitleLookup" }));
				}
				if (this.baseType == SPBaseType.DocumentLibrary)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[] { "CheckedOutUserId" }));
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\" />", new object[] { "IsCheckedoutToLocal" }));
				}
				return stringBuilder.ToString();
			}

			// Token: 0x0601DA2B RID: 121387 RVA: 0x00A37038 File Offset: 0x00A35238
			internal bool IsEqual(Guid target, string name)
			{
				return this.listId == target && this.fieldName == name;
			}

			// Token: 0x04018C8A RID: 101514
			private const string LISTID = "<List ID=\"{0}\"/>";

			// Token: 0x04018C8B RID: 101515
			private const string FIELDREF = "<FieldRef Name=\"{0}\" />";

			// Token: 0x04018C8C RID: 101516
			private const string ORDERBY = "<OrderBy><FieldRef Name=\"Modified\" Ascending=\"FALSE\"/></OrderBy>";

			// Token: 0x04018C8D RID: 101517
			private const string CONDITION_TYPE = "<Eq><FieldRef Name=\"FSObjType\"/><Value Type=\"Integer\">0</Value></Eq>";

			// Token: 0x04018C8E RID: 101518
			private const string CONDITION_USER = "<Or><Membership Type=\"CurrentUserGroups\"><FieldRef Name=\"{0}\"/></Membership>\r\n<Eq><FieldRef Name=\"{0}\"/><Value Type=\"Integer\"><UserID/></Value></Eq></Or>";

			// Token: 0x04018C8F RID: 101519
			private const string CONDITION_MODIFIED = "<Geq><FieldRef Name=\"Modified\"/><Value Type=\"DateTime\">{0}</Value></Geq>";

			// Token: 0x04018C90 RID: 101520
			internal Guid listId;

			// Token: 0x04018C91 RID: 101521
			internal string fieldName;

			// Token: 0x04018C92 RID: 101522
			internal DateTime lastItemModifiedDate;

			// Token: 0x04018C93 RID: 101523
			internal SPListTemplateType tempalteType;

			// Token: 0x04018C94 RID: 101524
			internal SPBaseType baseType;

			// Token: 0x04018C95 RID: 101525
			internal int itemCount;
		}
	}
}
