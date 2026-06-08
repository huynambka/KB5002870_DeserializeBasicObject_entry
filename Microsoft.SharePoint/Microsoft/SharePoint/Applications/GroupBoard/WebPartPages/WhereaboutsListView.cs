using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x0200359F RID: 13727
	internal class WhereaboutsListView : Control
	{
		// Token: 0x1700A3F7 RID: 41975
		// (get) Token: 0x0601FEDA RID: 130778 RVA: 0x00B10CE4 File Offset: 0x00B0EEE4
		public SPWeb Web
		{
			get
			{
				if (this.web == null)
				{
					this.web = SPControl.GetContextWeb(this.Context);
				}
				return this.web;
			}
		}

		// Token: 0x1700A3F8 RID: 41976
		// (get) Token: 0x0601FEDB RID: 130779 RVA: 0x00B10D08 File Offset: 0x00B0EF08
		public WhereaboutsWebPart ParentWebPart
		{
			get
			{
				if (this.parentWebPart == null)
				{
					for (Control control = this.Parent; control != null; control = control.Parent)
					{
						this.parentWebPart = control as WhereaboutsWebPart;
						if (this.parentWebPart != null)
						{
							break;
						}
					}
				}
				return this.parentWebPart;
			}
		}

		// Token: 0x0601FEDC RID: 130780 RVA: 0x00B10D4C File Offset: 0x00B0EF4C
		protected override void Render(HtmlTextWriter output)
		{
			List<SPListItem> whereaboutsListItemsFiltered = this.ParentWebPart.WhereaboutsListItemsFiltered;
			if (whereaboutsListItemsFiltered == null)
			{
				return;
			}
			Table table = new Table();
			TableRow tableRow = new TableRow();
			table.CssClass = "ms-summarystandardbody";
			table.Width = Unit.Percentage(100.0);
			table.CellSpacing = 0;
			table.CellPadding = 1;
			table.Attributes["rules"] = "rows";
			tableRow.CssClass = "ms-viewheadertr";
			tableRow.VerticalAlign = VerticalAlign.Top;
			tableRow.Cells.Add(WhereaboutsListView.WAItemHeader(string.Empty));
			tableRow.Cells.Add(WhereaboutsListView.WAItemHeader(SPResource.GetString("WebpartWANameColumn", new object[0]), SPResource.GetString("WebpartWANameColumnWidth", new object[0])));
			tableRow.Cells.Add(WhereaboutsListView.WAItemHeader(SPResource.GetString("WebpartWAWhereaboutsColumn", new object[0]), SPResource.GetString("WebpartWAWhereaboutsColumnWidth", new object[0])));
			tableRow.Cells.Add(WhereaboutsListView.WAItemHeader(SPResource.GetString("WebpartWAPeriodColumn", new object[0])));
			tableRow.Cells.Add(WhereaboutsListView.WAItemHeader(SPResource.GetString("WebpartWACallColumn", new object[0])));
			table.Rows.Add(tableRow);
			SPListItem whereaboutsListItemMe = this.ParentWebPart.WhereaboutsListItemMe;
			if (whereaboutsListItemMe != null)
			{
				string text = whereaboutsListItemMe["Name"].ToString();
				int num = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
				SPUser byID = this.ParentWebPart.SiteUsers.GetByID(num);
				TableRow tableRow2 = new TableRow();
				tableRow2.Cells.Add(this.WAIMField(byID, whereaboutsListItemMe));
				tableRow2.Cells.Add(this.WAItemField(byID, whereaboutsListItemMe, "Name"));
				tableRow2.Cells.Add(this.WAItemField(byID, whereaboutsListItemMe, "Whereabout"));
				tableRow2.Cells.Add(this.WAItemField(byID, whereaboutsListItemMe, "Period"));
				tableRow2.Cells.Add(this.WAUnreadCMField(byID));
				table.Rows.Add(tableRow2);
				if (whereaboutsListItemsFiltered.Count > 0)
				{
					TableRow tableRow3 = new TableRow();
					TableCell tableCell = new TableCell();
					tableCell.ColumnSpan = 5;
					tableCell.CssClass = "ms-partline";
					tableRow3.Cells.Add(tableCell);
					table.Rows.Add(tableRow3);
				}
			}
			for (int i = this.ParentWebPart.MinItemIndex; i < this.ParentWebPart.MaxItemIndex; i++)
			{
				SPListItem splistItem = whereaboutsListItemsFiltered[i];
				string text2 = splistItem["Name"].ToString();
				int num2 = Convert.ToInt32(text2.Substring(0, text2.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
				SPUser byID2 = this.ParentWebPart.SiteUsers.GetByID(num2);
				TableRow tableRow4 = new TableRow();
				tableRow4.Cells.Add(this.WAIMField(byID2, splistItem));
				tableRow4.Cells.Add(this.WAItemField(byID2, splistItem, "Name"));
				tableRow4.Cells.Add(this.WAItemField(byID2, splistItem, "Whereabout"));
				tableRow4.Cells.Add(this.WAItemField(byID2, splistItem, "Period"));
				tableRow4.Cells.Add(this.WAUnreadCMField(byID2));
				table.Rows.Add(tableRow4);
			}
			table.RenderControl(output);
		}

		// Token: 0x0601FEDD RID: 130781 RVA: 0x00B110DA File Offset: 0x00B0F2DA
		private static TableCell WAItemHeader(string name)
		{
			return WhereaboutsListView.WAItemHeader(name, null);
		}

		// Token: 0x0601FEDE RID: 130782 RVA: 0x00B110E4 File Offset: 0x00B0F2E4
		private static TableCell WAItemHeader(string name, string width)
		{
			TableCell tableCell = new TableCell();
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			Image image = new Image();
			tableCell.CssClass = "ms-vh2";
			tableCell.Wrap = false;
			htmlAnchor.InnerText = name;
			htmlGenericControl.Controls.Add(htmlAnchor);
			tableCell.Controls.Add(htmlGenericControl);
			if (width != null)
			{
				image.ImageUrl = SPEncode.UrlEncodeAsUrl(SPUtility.ContextImagesRoot + "blank.gif");
				image.Width = new Unit(width, CultureInfo.InvariantCulture);
				image.Height = 1;
				tableCell.Controls.Add(image);
			}
			return tableCell;
		}

		// Token: 0x0601FEDF RID: 130783 RVA: 0x00B11188 File Offset: 0x00B0F388
		private TableCell WAItemField(SPUser user, SPListItem listItem, string viewField)
		{
			SPList whereaboutsList = this.ParentWebPart.WhereaboutsList;
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-gb-vb2";
			if (viewField != null)
			{
				if (!(viewField == "Name"))
				{
					if (!(viewField == "Whereabout"))
					{
						if (viewField == "Period")
						{
							if (listItem != null)
							{
								string text = string.Empty;
								if (listItem["From"] != null)
								{
									text = ((DateTime)listItem["From"]).ToString("s", CultureInfo.InvariantCulture) + "Z";
								}
								string text2 = string.Empty;
								if (listItem["Until"] != null)
								{
									text2 = ((DateTime)listItem["Until"]).ToString("s", CultureInfo.InvariantCulture) + "Z";
								}
								string text3 = ((listItem["GoFromHome"] != null && (bool)listItem["GoFromHome"]) ? "1" : "0");
								string text4 = ((listItem["GoingHome"] != null && (bool)listItem["GoingHome"]) ? "1" : "0");
								string text5 = "pr = new Whereabouts_Period_Renderer({0},\"{1}\",\"{2}\",\"{3}\",\"{4}\");pr.BuildUI(\"{5}\");";
								text5 = string.Format(CultureInfo.InvariantCulture, text5, new object[]
								{
									SPEncode.ScriptEncode(this.ParentWebPart.Qualifier) + "DateOptions",
									SPEncode.ScriptEncode(text),
									SPEncode.ScriptEncode(text2),
									SPEncode.ScriptEncode(text3),
									SPEncode.ScriptEncode(text4),
									"Whereabouts_Period" + listItem.ID
								});
								string text6 = string.Empty;
								text6 += "<script>";
								text6 = text6 + "var renderPeriodValue = function(){" + text5 + "};";
								text6 += "if(window.addEventListener) window.addEventListener(\"load\", renderPeriodValue, false);";
								text6 += "else if(window.attachEvent) window.attachEvent(\"load\", renderPeriodValue);";
								text6 += "</script>";
								tableCell.Attributes.Add("id", "Whereabouts_Period" + listItem.ID);
								tableCell.Text = text6;
							}
						}
					}
					else
					{
						Table table = new Table();
						table.Height = Unit.Percentage(100.0);
						table.CellSpacing = 0;
						table.CssClass = "ms-unselectedtitle";
						table.Attributes["CTXName"] = "ctx" + this.ParentWebPart.Qualifier;
						if (listItem == null)
						{
							table.Attributes["ItemId"] = string.Empty;
						}
						else
						{
							table.Attributes["ItemId"] = SPEncode.HtmlEncode(listItem.ID.ToString(CultureInfo.InvariantCulture));
						}
						TableCell tableCell2 = new TableCell();
						TableCell tableCell3 = new TableCell();
						tableCell2.Width = Unit.Percentage(100.0);
						tableCell2.CssClass = "ms-vb";
						string text7 = string.Empty;
						if (listItem != null && listItem["Whereabout"] != null)
						{
							text7 = SPEncode.HtmlEncode(listItem["Whereabout"].ToString());
						}
						if (!GroupBoardUtility.CanEditWAList())
						{
							Label label = new Label();
							label.Text = text7;
							tableCell2.Controls.Add(label);
						}
						else
						{
							table.Attributes["onmouseover"] = string.Concat(new string[]
							{
								"Whereabouts_SetMenuParam('",
								this.ParentWebPart.Qualifier,
								"','",
								SPEncode.ScriptEncode(user.ID.ToString(CultureInfo.InvariantCulture)),
								"','",
								(this.ParentWebPart.CallTrackingList == null) ? string.Empty : SPEncode.ScriptEncode(this.ParentWebPart.CallTrackingListId.ToString()),
								"','",
								(this.ParentWebPart.EventList == null) ? string.Empty : SPEncode.ScriptEncode(this.ParentWebPart.EventListId.ToString()),
								"'); GroupBoard_OnItem(this);"
							});
							HyperLink hyperLink = new HyperLink();
							hyperLink.Text = text7;
							hyperLink.NavigateUrl = "#";
							hyperLink.Attributes["onfocus"] = string.Concat(new string[]
							{
								"Whereabouts_SetMenuParam('",
								this.ParentWebPart.Qualifier,
								"','",
								SPEncode.ScriptEncode(user.ID.ToString(CultureInfo.InvariantCulture)),
								"','",
								(this.ParentWebPart.CallTrackingList == null) ? string.Empty : SPEncode.ScriptEncode(this.ParentWebPart.CallTrackingListId.ToString()),
								"','",
								(this.ParentWebPart.EventList == null) ? string.Empty : SPEncode.ScriptEncode(this.ParentWebPart.EventListId.ToString()),
								"'); GroupBoard_OnLink(this);"
							});
							hyperLink.Attributes["onclick"] = "return false";
							tableCell2.Controls.Add(hyperLink);
						}
						Image image = new Image();
						image.ImageUrl = SPEncode.UrlEncodeAsUrl(SPUtility.ContextImagesRoot + "blank.gif");
						image.Width = 13;
						image.Style["visibility"] = "hidden";
						tableCell3.Controls.Add(image);
						TableRow tableRow = new TableRow();
						tableRow.Cells.Add(tableCell2);
						tableRow.Cells.Add(tableCell3);
						table.Rows.Add(tableRow);
						tableCell.CssClass = "ms-gb-vb-title";
						tableCell.Height = Unit.Percentage(100.0);
						tableCell.Controls.Add(table);
					}
				}
				else if (listItem == null || !GroupBoardUtility.CanEditWAList())
				{
					Label label2 = new Label();
					label2.Text = SPEncode.HtmlEncode(user.Name);
					tableCell.Controls.Add(label2);
				}
				else
				{
					HyperLink hyperLink2 = new HyperLink();
					hyperLink2.Attributes["href"] = SPEncode.UrlEncodeAsUrl(string.Concat(new string[]
					{
						this.Web.Url,
						"/",
						whereaboutsList.Forms[PAGETYPE.PAGE_EDITFORM].Url,
						"?ID=",
						listItem.ID.ToString(CultureInfo.InvariantCulture)
					}));
					hyperLink2.Attributes["onclick"] = "GoToLink(this);return false;";
					hyperLink2.Target = "_self";
					hyperLink2.Text = SPEncode.HtmlEncode(user.Name);
					tableCell.Controls.Add(hyperLink2);
				}
			}
			return tableCell;
		}

		// Token: 0x0601FEE0 RID: 130784 RVA: 0x00B118B4 File Offset: 0x00B0FAB4
		private TableCell WAIMField(SPUser user, SPListItem listItem)
		{
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-gb-vb2";
			if (listItem != null)
			{
				string sipaddress = this.ParentWebPart.PrincipalInfos[user.ID].SIPAddress;
				if (SPUtility.IsCompatibilityLevel15Up && !string.IsNullOrEmpty(sipaddress))
				{
					string text = string.Format(CultureInfo.InvariantCulture, "<span class='ms-imnSpan'><a href='#' onclick='IMNImageOnClick(event);return false;' class='ms-imnlink'><span class='ms-spimn-presenceWrapper ms-imnImg ms-spimn-imgSize-10x10'><img title='' alt='' name='imnmark' class='ms-spimn-img ms-spimn-presence-disconnected-10x10x32' src='/{0}/images/spimn.png' showofflinepawn='1' sip='{1}' id='imn_{2},type=sip' onload=\"var _This = this; IMNRC('{3}',_This);\" /></span></a></span>", new object[]
					{
						SPUtility.ContextLayoutsFolder,
						SPHttpUtility.HtmlEncode(sipaddress),
						this.ParentWebPart.Qualifier + listItem.ID.ToString(CultureInfo.InvariantCulture),
						SPHttpUtility.EcmaScriptStringLiteralEncode(sipaddress)
					});
					if (this.Page.AppRelativeVirtualPath == null)
					{
						this.Page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
					}
					try
					{
						EditingPageParser.VerifyControlOnSafeList(text, null, this.web, true, false);
					}
					catch (SafeControls.UnsafeControlException ex)
					{
						ULS.SendTraceTag(539068483U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "TableCell catch exception on VerifyControlOnSafeList Exception: {0}", new object[] { ex });
					}
					Control control;
					using (new AllowUnsafeControlsOverride())
					{
						control = base.TemplateControl.ParseControl(text, false);
					}
					tableCell.Controls.Add(control);
				}
				else
				{
					Image image = new Image();
					image.BorderWidth = 0;
					image.ImageAlign = ImageAlign.Middle;
					image.Height = 12;
					image.Width = 12;
					image.ImageUrl = SPEncode.UrlEncodeAsUrl(SPUtility.ContextImagesRoot + "blank.gif");
					image.Attributes.Add("alt", string.Empty);
					if (!string.IsNullOrEmpty(sipaddress))
					{
						image.Attributes["onload"] = "IMNRC('" + SPEncode.ScriptEncode(sipaddress) + "')";
						image.ID = "imn" + this.ParentWebPart.Qualifier + listItem.ID.ToString(CultureInfo.InvariantCulture);
					}
					HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
					htmlGenericControl.Controls.Add(image);
					tableCell.Controls.Add(htmlGenericControl);
				}
			}
			return tableCell;
		}

		// Token: 0x0601FEE1 RID: 130785 RVA: 0x00B11B00 File Offset: 0x00B0FD00
		private string GenerateCMViewUrlForUser(SPUser user, string baseViewId)
		{
			string text = string.Empty;
			if (this.Web != null && !string.IsNullOrEmpty(this.Web.Url))
			{
				string text2 = SPUtility.GetWebLayoutsFolder(this.Web) + "GroupBoardRedirect.aspx";
				text = SPHttpUtility.UrlPathEncodeEx(text2, true, true);
				text += "?Template=404";
				text = text + "&View=" + baseViewId;
				text += "&Param=";
				string text3 = "ExpandedCallTo";
				text += SPHttpUtility.UrlKeyValueEncode("FilterField1=" + text3 + "&");
				if (user != null)
				{
					text += SPHttpUtility.UrlKeyValueEncode("FilterValue1=" + user.Name);
				}
			}
			return text;
		}

		// Token: 0x0601FEE2 RID: 130786 RVA: 0x00B11BBC File Offset: 0x00B0FDBC
		private TableCell WAUnreadCMField(SPUser user)
		{
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-gb-vb2";
			SPList callTrackingList = this.ParentWebPart.CallTrackingList;
			if (callTrackingList == null)
			{
				return tableCell;
			}
			SPListItemCollection usersUnreadMemo = GroupBoardUtility.GetUsersUnreadMemo(user, callTrackingList);
			if (usersUnreadMemo != null && usersUnreadMemo.Count > 0)
			{
				string text = "4";
				ImageButton imageButton = new ImageButton();
				imageButton.BorderWidth = 0;
				imageButton.ImageAlign = ImageAlign.Middle;
				imageButton.ImageUrl = SPEncode.UrlEncodeAsUrl(SPUtility.ContextImagesRoot + "gbgetpc.gif");
				imageButton.Style["cursor"] = "pointer";
				imageButton.OnClientClick = "javascript:GoToPage('" + this.GenerateCMViewUrlForUser(user, text) + "');javascript:return false;";
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				foreach (object obj in usersUnreadMemo)
				{
					SPListItem splistItem = (SPListItem)obj;
					if (num++ > 0)
					{
						stringBuilder.Append("\n");
					}
					stringBuilder.Append(GroupBoardUtility.GetContentForCallTracking(this.web, splistItem));
				}
				imageButton.ToolTip = stringBuilder.ToString();
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
				htmlGenericControl.Controls.Add(imageButton);
				tableCell.Controls.Add(htmlGenericControl);
			}
			return tableCell;
		}

		// Token: 0x0401A037 RID: 106551
		private SPWeb web;

		// Token: 0x0401A038 RID: 106552
		private WhereaboutsWebPart parentWebPart;
	}
}
