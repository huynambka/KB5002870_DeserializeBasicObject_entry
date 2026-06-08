using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F24 RID: 12068
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class TimelineDataSourceToolPart : ToolPart, IDisposable
	{
		// Token: 0x0601D2D7 RID: 119511 RVA: 0x009FAE10 File Offset: 0x009F9010
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.Title = this.toolPartTitle;
			this._timelineWebPart = base.ParentToolPane.SelectedWebPart as SPTimelineWebPart;
			if (this._timelineWebPart == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("TATWebpart_ParentToolPane_Error"));
			}
			base.OnInit(e);
		}

		// Token: 0x0601D2D8 RID: 119512 RVA: 0x009FAE5E File Offset: 0x009F905E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (this.Page.IsPostBack && !SPUtility.ValidateFormDigest())
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SecurityValidationTimedOut"));
			}
			base.OnLoad(e);
		}

		// Token: 0x0601D2D9 RID: 119513 RVA: 0x009FAE8C File Offset: 0x009F908C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public override void ApplyChanges()
		{
			string text = this.pageAddressTextBox.Text;
			if (this.IsAddressValid(ref text))
			{
				this.pageAddressTextBox.Text = text;
				if (this.AreTypeAndSourceValid())
				{
					this._timelineWebPart.PageAddress = this.pageAddressTextBox.Text;
					if (this.Context != null)
					{
						Uri contextUri = SPAlternateUrl.ContextUri;
						string leftPart = contextUri.GetLeftPart(UriPartial.Authority);
						if (this._timelineWebPart.PageAddress.StartsWith(leftPart, StringComparison.OrdinalIgnoreCase))
						{
							this._timelineWebPart.PageAddress = this.pageAddressTextBox.Text.Substring(leftPart.Length);
						}
					}
					this._timelineWebPart.TypeSelection = this.typeDropDown.SelectedValue;
					this._timelineWebPart.SourceSelection = this.sourceDropDown.SelectedValue;
					this.validAddressMessage.Visible = false;
					if (!string.IsNullOrEmpty(this.viewNameDropdown.SelectedValue))
					{
						this._timelineWebPart.ViewName = this.viewNameDropdown.SelectedValue;
					}
					this.ApplyDataSourceSelections();
					base.ApplyChanges();
					return;
				}
				if (string.IsNullOrEmpty(this.typeDropDown.SelectedValue))
				{
					base.ApplyChanges();
					return;
				}
				this.DisplayAddressErrorMessage("InvalidTypeOrSource");
				this.RefreshTypeAndSourceDropDowns(true);
				throw new WebPartPageUserException();
			}
			else
			{
				if (string.IsNullOrEmpty(this.pageAddressTextBox.Text))
				{
					base.ApplyChanges();
					return;
				}
				this.DisplayAddressErrorMessage("InvalidUrl");
				throw new WebPartPageUserException();
			}
		}

		// Token: 0x0601D2DA RID: 119514 RVA: 0x009FAFF1 File Offset: 0x009F91F1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.CreateToolPartControls();
			base.CreateChildControls();
		}

		// Token: 0x0601D2DB RID: 119515 RVA: 0x009FB000 File Offset: 0x009F9200
		private void CreateToolPartControls()
		{
			Table table = new Table();
			TableRow tableRow = TimelineToolPartUtilities.CreateLabelRow(ref this.dataSourceHint, this.dataSourceHintString, null, false);
			TableRow tableRow2 = TimelineToolPartUtilities.CreateLabelRow(ref this.pageAddressLabel, this.pageAddressTitle, this.pageAddressDescription, false);
			TableRow tableRow3 = TimelineToolPartUtilities.CreateTextBoxRow(ref this.pageAddressTextBox, "PageAddressTextBox", this.pageAddressDescription, this.GetStoredPageAddress(), false, "TimelineDataSourceToolPart");
			TableRow tableRow4 = TimelineToolPartUtilities.CreateLabelRow(ref this.validAddressMessage, "", null, true);
			TableRow tableRow5 = TimelineToolPartUtilities.CreateLinkButtonRow(ref this.validatePageAddress, WebPartPageResource.GetString("Timeline_DataSource_ValidateURL_Button_Label"), WebPartPageResource.GetString("Timeline_DataSource_ValidateURL_Button_Description"), new EventHandler(this.validatePageAddress_OnClientClick), "ValidateUrl");
			TableRow tableRow6 = TimelineToolPartUtilities.CreateLabelRow(ref this.typeLabel, this.typeTitle, this.typeDescription, false);
			TableRow tableRow7 = TimelineToolPartUtilities.CreateDropdownRow(ref this.typeDropDown, "TypeDropDown", this.typeDescription, "TimelineDataSourceToolPart", new EventHandler(this.typeDropDown_SelectedIndexChanged), false);
			this.RefreshTypeDropDown(false);
			this.SelectStartingValue(this.typeDropDown, this._timelineWebPart.TypeSelection);
			TableRow tableRow8 = TimelineToolPartUtilities.CreateLabelRow(ref this.sourceLabel, this.sourceTitle, this.sourceDescription, false);
			TableRow tableRow9 = TimelineToolPartUtilities.CreateDropdownRow(ref this.sourceDropDown, "SourceDropDown", this.sourceDescription, "TimelineDataSourceToolPart", new EventHandler(this.sourceDropDown_SelectedIndexChanged), false);
			this.RefreshSourcesDropDown(false);
			this.SelectStartingValue(this.sourceDropDown, this._timelineWebPart.SourceSelection);
			TableRow tableRow10 = TimelineToolPartUtilities.CreateLabelRow(ref this.viewNameLabel, this.viewNameTitle, this.viewNameDescription, true);
			TableRow tableRow11 = TimelineToolPartUtilities.CreateDropdownRow(ref this.viewNameDropdown, "ViewNameDropDown", this.viewNameDescription, "TimelineDataSourceToolPart", null, true);
			this.RefreshViewDropDown();
			this.SelectStartingValue(this.viewNameDropdown, this._timelineWebPart.ViewName);
			table.Rows.Add(tableRow);
			table.Rows.Add(tableRow2);
			table.Rows.Add(tableRow3);
			table.Rows.Add(tableRow4);
			table.Rows.Add(tableRow5);
			table.Rows.Add(tableRow6);
			table.Rows.Add(tableRow7);
			table.Rows.Add(tableRow8);
			table.Rows.Add(tableRow9);
			table.Rows.Add(tableRow10);
			table.Rows.Add(tableRow11);
			this.Controls.Add(table);
		}

		// Token: 0x0601D2DC RID: 119516 RVA: 0x009FB268 File Offset: 0x009F9468
		private void SelectStartingValue(DropDownList dropDownControl, string startingValue)
		{
			bool flag = false;
			foreach (object obj in dropDownControl.Items)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Value == startingValue)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				startingValue = string.Empty;
			}
			if (!string.IsNullOrEmpty(startingValue))
			{
				dropDownControl.SelectedValue = startingValue;
			}
		}

		// Token: 0x0601D2DD RID: 119517 RVA: 0x009FB2E8 File Offset: 0x009F94E8
		private string GetStoredPageAddress()
		{
			string text = this._timelineWebPart.PageAddress;
			if (this.Context != null)
			{
				if (!string.IsNullOrEmpty(text) && Uri.IsWellFormedUriString(text, UriKind.Relative))
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					string leftPart = contextUri.GetLeftPart(UriPartial.Authority);
					text = leftPart + text;
				}
				if (string.IsNullOrEmpty(text) || !this.IsAddressValid(ref text))
				{
					text = SPAlternateUrl.GetOriginalUriFromRequest(this.Context.Request).ToString();
				}
			}
			return text;
		}

		// Token: 0x0601D2DE RID: 119518 RVA: 0x009FB35C File Offset: 0x009F955C
		private void AddTypesToDropdown()
		{
			if (this.TaskLists.Count > 0)
			{
				this.typeDropDown.Items.Add(new ListItem(WebPartPageResource.GetString("Timeline_DataSource_Type_List"), SPTimelineWebPart.TimelineTypeTaskList));
			}
			if (this.WebPartSources.Count > 0)
			{
				this.typeDropDown.Items.Add(new ListItem(WebPartPageResource.GetString("Timeline_DataSource_Type_Webpart"), SPTimelineWebPart.TimelineTypeConnected));
			}
		}

		// Token: 0x0601D2DF RID: 119519 RVA: 0x009FB3CD File Offset: 0x009F95CD
		private List<TimelineDataSourceToolPart.WebPartSourceInfo> GetWebPartSources()
		{
			if (this.typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeConnected)
			{
				return this.WebPartSources;
			}
			return new List<TimelineDataSourceToolPart.WebPartSourceInfo>();
		}

		// Token: 0x170096C8 RID: 38600
		// (get) Token: 0x0601D2E0 RID: 119520 RVA: 0x009FB3F2 File Offset: 0x009F95F2
		// (set) Token: 0x0601D2E1 RID: 119521 RVA: 0x009FB413 File Offset: 0x009F9613
		public SPWeb CurrentWeb
		{
			get
			{
				if (this._currentWeb == null)
				{
					this._currentWeb = this.CurrentSiteCollection.OpenWeb();
				}
				return this._currentWeb;
			}
			set
			{
				this._currentWeb = value;
			}
		}

		// Token: 0x170096C9 RID: 38601
		// (get) Token: 0x0601D2E2 RID: 119522 RVA: 0x009FB41C File Offset: 0x009F961C
		// (set) Token: 0x0601D2E3 RID: 119523 RVA: 0x009FB43D File Offset: 0x009F963D
		public SPSite CurrentSiteCollection
		{
			get
			{
				if (this._currentSiteCollection == null)
				{
					this._currentSiteCollection = new SPSite(this.GetStoredPageAddress());
				}
				return this._currentSiteCollection;
			}
			set
			{
				this._currentSiteCollection = value;
			}
		}

		// Token: 0x170096CA RID: 38602
		// (get) Token: 0x0601D2E4 RID: 119524 RVA: 0x009FB458 File Offset: 0x009F9658
		public List<SPList> TaskLists
		{
			get
			{
				return (from list in this.CurrentWeb.Lists.OfType<SPList>()
					where list.TemplateFeatureId == TimelineDataSourceToolPart.TaskListFeatureUid
					select list).ToList<SPList>();
			}
		}

		// Token: 0x170096CB RID: 38603
		// (get) Token: 0x0601D2E5 RID: 119525 RVA: 0x009FB4A0 File Offset: 0x009F96A0
		private List<TimelineDataSourceToolPart.WebPartSourceInfo> WebPartSources
		{
			get
			{
				List<TimelineDataSourceToolPart.WebPartSourceInfo> list = new List<TimelineDataSourceToolPart.WebPartSourceInfo>();
				string text = this.pageAddressTextBox.Text;
				if (this.IsAddressValid(ref text))
				{
					this.pageAddressTextBox.Text = text;
					WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page);
					foreach (object obj in currentWebPartManager.WebParts)
					{
						WebPart webPart = (WebPart)obj;
						ITimelineDataProvider timelineDataProvider = webPart as ITimelineDataProvider;
						if (timelineDataProvider != null)
						{
							list.Add(new TimelineDataSourceToolPart.WebPartSourceInfo
							{
								Title = webPart.DisplayTitle,
								Id = webPart.ID
							});
						}
					}
				}
				return list;
			}
		}

		// Token: 0x0601D2E6 RID: 119526 RVA: 0x009FB568 File Offset: 0x009F9768
		protected void RefreshTypeAndSourceDropDowns(bool addBlankOption)
		{
			this.RefreshTypeDropDown(addBlankOption);
			this.RefreshSourcesDropDown(addBlankOption);
			this.RefreshViewDropDown();
			this.typeDropDown.Enabled = true;
			this.sourceDropDown.Enabled = true;
		}

		// Token: 0x0601D2E7 RID: 119527 RVA: 0x009FB596 File Offset: 0x009F9796
		protected void RefreshTypeDropDown(bool addBlankOption)
		{
			this.typeDropDown.Items.Clear();
			if (addBlankOption)
			{
				this.typeDropDown.Items.Add("");
			}
			this.AddTypesToDropdown();
		}

		// Token: 0x0601D2E8 RID: 119528 RVA: 0x009FB5C8 File Offset: 0x009F97C8
		protected void RefreshSourcesDropDown(bool addBlankOption)
		{
			if (this.typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeConnected)
			{
				List<TimelineDataSourceToolPart.WebPartSourceInfo> webPartSources = this.GetWebPartSources();
				this.sourceDropDown.Items.Clear();
				if (addBlankOption)
				{
					this.sourceDropDown.Items.Add("");
				}
				using (List<TimelineDataSourceToolPart.WebPartSourceInfo>.Enumerator enumerator = webPartSources.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TimelineDataSourceToolPart.WebPartSourceInfo webPartSourceInfo = enumerator.Current;
						this.sourceDropDown.Items.Add(new ListItem(webPartSourceInfo.Title, webPartSourceInfo.Id));
						if (webPartSourceInfo.Id == this._timelineWebPart.SourceSelection)
						{
							this.sourceDropDown.SelectedValue = webPartSourceInfo.Id;
						}
					}
					return;
				}
			}
			this.sourceDropDown.Items.Clear();
			if (addBlankOption)
			{
				this.sourceDropDown.Items.Add("");
			}
			this.PopulateSourceDropDownWithLists();
		}

		// Token: 0x0601D2E9 RID: 119529 RVA: 0x009FB748 File Offset: 0x009F9948
		protected void PopulateSourceDropDownWithLists()
		{
			this.TaskLists.ForEach(delegate(SPList list)
			{
				string text = this.CurrentWeb.Title + " - " + list.Title;
				string text2 = list.ID.ToString(null, CultureInfo.InvariantCulture);
				this.sourceDropDown.Items.Add(new ListItem(text, text2));
				if (text2 == this._timelineWebPart.SourceSelection)
				{
					this.sourceDropDown.SelectedValue = text2;
				}
			});
		}

		// Token: 0x0601D2EA RID: 119530 RVA: 0x009FB764 File Offset: 0x009F9964
		protected void DisplayAddressErrorMessage(string errorType)
		{
			this.validAddressMessage.ForeColor = Color.Red;
			if (errorType == "InvalidUrl")
			{
				this.validAddressMessage.Text = WebPartPageResource.GetString("Timeline_DataSource_PageURL_Error");
			}
			else
			{
				this.validAddressMessage.Text = WebPartPageResource.GetString("Timeline_DataSource_TypeOrSource_Error");
			}
			this.validAddressMessage.Visible = true;
			this.typeDropDown.Enabled = false;
			this.sourceDropDown.Enabled = false;
		}

		// Token: 0x0601D2EB RID: 119531 RVA: 0x009FB7E0 File Offset: 0x009F99E0
		protected bool AreTypeAndSourceValid()
		{
			if (this.typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeTaskList)
			{
				return this.GetListFromSelection() != null;
			}
			if (this.typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeConnected)
			{
				foreach (TimelineDataSourceToolPart.WebPartSourceInfo webPartSourceInfo in this.WebPartSources)
				{
					if (this.sourceDropDown.SelectedValue == webPartSourceInfo.Id)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0601D2EC RID: 119532 RVA: 0x009FB888 File Offset: 0x009F9A88
		protected bool IsAddressValid(ref string address)
		{
			bool flag;
			try
			{
				if (!SPSite.ValidateDomainCompatibility(address, SPAlternateUrl.ContextUri.AbsoluteUri))
				{
					flag = false;
				}
				else
				{
					this._temporarySiteCollection = new SPSite(address);
					SPWeb spweb = this._temporarySiteCollection.OpenWeb();
					if (spweb.DoesUserHavePermissions(SPBasePermissions.ViewPages))
					{
						this.CurrentSiteCollection = this._temporarySiteCollection;
						this.CurrentWeb = spweb;
						address = this.CurrentWeb.Url;
						flag = true;
					}
					else
					{
						flag = false;
					}
				}
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			catch (FileNotFoundException)
			{
				flag = false;
			}
			catch (UriFormatException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601D2ED RID: 119533 RVA: 0x009FB934 File Offset: 0x009F9B34
		protected void RefreshViewDropDown()
		{
			TimelineDataSourceToolPart.RefreshViewDropDown(this.viewNameDropdown, this._timelineWebPart.ViewName, this.GetViewNames());
			this.viewNameLabel.Visible = true;
			this.viewNameDropdown.Visible = true;
		}

		// Token: 0x0601D2EE RID: 119534 RVA: 0x009FB96C File Offset: 0x009F9B6C
		internal static void RefreshViewDropDown(DropDownList viewNameDropdown, string startingValue, List<string> viewNames)
		{
			viewNameDropdown.Items.Clear();
			bool flag = false;
			foreach (string text in viewNames)
			{
				viewNameDropdown.Items.Add(text);
				if (text == startingValue)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				startingValue = string.Empty;
			}
			viewNameDropdown.SelectedValue = startingValue;
		}

		// Token: 0x0601D2EF RID: 119535 RVA: 0x009FB9E8 File Offset: 0x009F9BE8
		protected void ApplyDataSourceSelections()
		{
			if (this.typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeTaskList)
			{
				this._timelineWebPart.TimelineType = SPTimelineWebPart.TimelineTypeTaskList;
				this._timelineWebPart.CurrentTaskListWebAddress = this.pageAddressTextBox.Text;
				this.SetUpListConnection();
				return;
			}
			this._timelineWebPart.TimelineType = SPTimelineWebPart.TimelineTypeConnected;
			this.SetUpWebPartConnection();
		}

		// Token: 0x0601D2F0 RID: 119536 RVA: 0x009FBA4F File Offset: 0x009F9C4F
		protected void SetUpListConnection()
		{
			if (!string.IsNullOrEmpty(this.sourceDropDown.SelectedItem.Value))
			{
				this._timelineWebPart.ListId = this.sourceDropDown.SelectedItem.Value;
				return;
			}
			throw new WebPartPageUserException();
		}

		// Token: 0x0601D2F1 RID: 119537 RVA: 0x009FBA8C File Offset: 0x009F9C8C
		protected void SetUpWebPartConnection()
		{
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page);
			WebPart webPart = null;
			WebPart webPart2 = null;
			bool flag = false;
			bool flag2 = false;
			foreach (object obj in currentWebPartManager.WebParts)
			{
				WebPart webPart3 = (WebPart)obj;
				WebPart webPart4 = webPart3 as WebPart;
				if (!flag)
				{
					SPTimelineWebPart sptimelineWebPart = webPart3 as SPTimelineWebPart;
					if (sptimelineWebPart != null)
					{
						webPart = webPart4;
						if (webPart.ConnectionID == Guid.Empty)
						{
							webPart.ConnectionID = Guid.NewGuid();
						}
						flag = true;
					}
				}
				if (!flag2 && webPart3.ID == this.sourceDropDown.SelectedValue)
				{
					webPart2 = webPart4;
					if (webPart2.ConnectionID == Guid.Empty)
					{
						webPart2.ConnectionID = Guid.NewGuid();
					}
					flag2 = true;
				}
			}
			if (!flag || !flag2)
			{
				throw new InvalidOperationException();
			}
			ProviderConnectionPointCollection providerConnectionPoints = currentWebPartManager.GetProviderConnectionPoints(webPart2);
			ProviderConnectionPoint providerConnectionPoint = null;
			foreach (object obj2 in providerConnectionPoints)
			{
				ProviderConnectionPoint providerConnectionPoint2 = (ProviderConnectionPoint)obj2;
				if (providerConnectionPoint2.InterfaceType == typeof(ITimelineDataProvider))
				{
					providerConnectionPoint = providerConnectionPoint2;
					break;
				}
			}
			ConsumerConnectionPointCollection consumerConnectionPoints = currentWebPartManager.GetConsumerConnectionPoints(webPart);
			ConsumerConnectionPoint consumerConnectionPoint = null;
			foreach (object obj3 in consumerConnectionPoints)
			{
				ConsumerConnectionPoint consumerConnectionPoint2 = (ConsumerConnectionPoint)obj3;
				if (consumerConnectionPoint2.InterfaceType == typeof(ITimelineDataProvider))
				{
					consumerConnectionPoint = consumerConnectionPoint2;
					break;
				}
			}
			WebPartConnectionCollection connections = currentWebPartManager.Connections;
			foreach (object obj4 in connections)
			{
				WebPartConnection webPartConnection = (WebPartConnection)obj4;
				if (webPartConnection.ConsumerID == webPart.ID)
				{
					currentWebPartManager.DisconnectWebParts(webPartConnection);
				}
			}
			currentWebPartManager.ConnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint);
		}

		// Token: 0x0601D2F2 RID: 119538 RVA: 0x009FBCE0 File Offset: 0x009F9EE0
		protected void typeDropDown_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.RefreshSourcesDropDown(false);
			if (this.typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeTaskList)
			{
				this.RefreshViewDropDown();
				return;
			}
			this.viewNameLabel.Visible = false;
			this.viewNameDropdown.Visible = false;
		}

		// Token: 0x0601D2F3 RID: 119539 RVA: 0x009FBD1F File Offset: 0x009F9F1F
		protected void sourceDropDown_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeTaskList)
			{
				this.RefreshViewDropDown();
			}
		}

		// Token: 0x0601D2F4 RID: 119540 RVA: 0x009FBD40 File Offset: 0x009F9F40
		protected void validatePageAddress_OnClientClick(object sender, EventArgs e)
		{
			string text = this.pageAddressTextBox.Text;
			if (this.IsAddressValid(ref text))
			{
				this.pageAddressTextBox.Text = text;
				this.validAddressMessage.ForeColor = Color.LimeGreen;
				this.validAddressMessage.Text = WebPartPageResource.GetString("Timeline_DataSource_PageURL_Valid");
				this.validAddressMessage.Visible = true;
				this.RefreshTypeAndSourceDropDowns(false);
				return;
			}
			this.DisplayAddressErrorMessage("InvalidUrl");
		}

		// Token: 0x0601D2F5 RID: 119541 RVA: 0x009FBDFC File Offset: 0x009F9FFC
		private SPList GetListFromSelection()
		{
			SPList retVal = null;
			this.TaskLists.ForEach(delegate(SPList list)
			{
				if (this.sourceDropDown.SelectedValue == list.ID.ToString())
				{
					retVal = list;
				}
			});
			return retVal;
		}

		// Token: 0x0601D2F6 RID: 119542 RVA: 0x009FBE3C File Offset: 0x009FA03C
		private List<string> GetViewNames()
		{
			SPList splist = this.GetListFromSelection();
			if (splist == null && !string.IsNullOrEmpty(this._timelineWebPart.ListId))
			{
				splist = this._timelineWebPart.GetList(this._timelineWebPart.ListId);
			}
			return TimelineDataSourceToolPart.GetViewNames(splist);
		}

		// Token: 0x0601D2F7 RID: 119543 RVA: 0x009FBE84 File Offset: 0x009FA084
		internal static List<string> GetViewNames(SPList list)
		{
			List<string> list2 = new List<string>();
			if (list != null)
			{
				SPFolder rootFolder = list.RootFolder;
				if (rootFolder == null || !rootFolder.Exists)
				{
					return list2;
				}
				foreach (object obj in rootFolder.Properties.Keys)
				{
					string text = (string)obj;
					if (text.StartsWith("Timeline_", StringComparison.OrdinalIgnoreCase))
					{
						string text2 = rootFolder.Properties[text].ToString();
						if (!string.IsNullOrEmpty(text2))
						{
							string text3 = text.Substring("Timeline_".Length);
							list2.Add(text3);
						}
					}
				}
				if (list2.Count == 0)
				{
					list2.Add(WebPartPageResource.GetString("Timeline_List_DefaultViewName"));
				}
			}
			list2.Sort();
			return list2;
		}

		// Token: 0x0601D2F8 RID: 119544 RVA: 0x009FBF64 File Offset: 0x009FA164
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		public sealed override void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0601D2F9 RID: 119545 RVA: 0x009FBF74 File Offset: 0x009FA174
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected virtual void Dispose(bool disposing)
		{
			if (!this.m_Disposed)
			{
				if (disposing)
				{
					if (this._currentWeb != null)
					{
						this._currentWeb.Dispose();
						this._currentWeb = null;
					}
					if (this._currentSiteCollection != null)
					{
						this._currentSiteCollection.Dispose();
						this._currentSiteCollection = null;
					}
					if (this._temporarySiteCollection != null)
					{
						this._temporarySiteCollection.Dispose();
						this._temporarySiteCollection = null;
					}
				}
				this.m_Disposed = true;
			}
		}

		// Token: 0x040187E9 RID: 100329
		private const string _invalidUrl = "InvalidUrl";

		// Token: 0x040187EA RID: 100330
		private const string _invalidTypeOrSource = "InvalidTypeOrSource";

		// Token: 0x040187EB RID: 100331
		private const string _validateUrlId = "ValidateUrl";

		// Token: 0x040187EC RID: 100332
		private const string ToolPartQualifier = "TimelineDataSourceToolPart";

		// Token: 0x040187ED RID: 100333
		private SPTimelineWebPart _timelineWebPart;

		// Token: 0x040187EE RID: 100334
		private SPWeb _currentWeb;

		// Token: 0x040187EF RID: 100335
		private SPSite _currentSiteCollection;

		// Token: 0x040187F0 RID: 100336
		private SPSite _temporarySiteCollection;

		// Token: 0x040187F1 RID: 100337
		private static readonly Guid TaskListFeatureUid = new Guid("F9CE21F8-F437-4f7e-8BC6-946378C850F0");

		// Token: 0x040187F2 RID: 100338
		private string toolPartTitle = WebPartPageResource.GetString("Timeline_DataSource_ToolPart_Title");

		// Token: 0x040187F3 RID: 100339
		private Label dataSourceHint;

		// Token: 0x040187F4 RID: 100340
		private string dataSourceHintString = WebPartPageResource.GetString("Timeline_DataSource_ToolPart_Hint");

		// Token: 0x040187F5 RID: 100341
		private Label pageAddressLabel;

		// Token: 0x040187F6 RID: 100342
		private TextBox pageAddressTextBox;

		// Token: 0x040187F7 RID: 100343
		private string pageAddressTitle = WebPartPageResource.GetString("Timeline_DataSource_PageURL_Label");

		// Token: 0x040187F8 RID: 100344
		private string pageAddressDescription = WebPartPageResource.GetString("Timeline_DataSource_PageURL_Descr");

		// Token: 0x040187F9 RID: 100345
		private Label validAddressMessage;

		// Token: 0x040187FA RID: 100346
		private LinkButton validatePageAddress;

		// Token: 0x040187FB RID: 100347
		private Label typeLabel;

		// Token: 0x040187FC RID: 100348
		private DropDownList typeDropDown;

		// Token: 0x040187FD RID: 100349
		private string typeTitle = WebPartPageResource.GetString("Timeline_DataSource_Type_Label");

		// Token: 0x040187FE RID: 100350
		private string typeDescription = WebPartPageResource.GetString("Timeline_DataSource_Type_Descr");

		// Token: 0x040187FF RID: 100351
		private Label sourceLabel;

		// Token: 0x04018800 RID: 100352
		private DropDownList sourceDropDown;

		// Token: 0x04018801 RID: 100353
		private string sourceTitle = WebPartPageResource.GetString("Timeline_DataSource_Source_Label");

		// Token: 0x04018802 RID: 100354
		private string sourceDescription = WebPartPageResource.GetString("Timeline_DataSource_Source_Descr");

		// Token: 0x04018803 RID: 100355
		private Label viewNameLabel;

		// Token: 0x04018804 RID: 100356
		private DropDownList viewNameDropdown;

		// Token: 0x04018805 RID: 100357
		private string viewNameTitle = WebPartPageResource.GetString("Timeline_DataSource_ToolPart_ViewName_Label");

		// Token: 0x04018806 RID: 100358
		private string viewNameDescription = WebPartPageResource.GetString("Timeline_DataSource_ToolPart_ViewName_Desc");

		// Token: 0x04018807 RID: 100359
		private bool m_Disposed;

		// Token: 0x02002F25 RID: 12069
		private struct WebPartSourceInfo
		{
			// Token: 0x170096CC RID: 38604
			// (get) Token: 0x0601D2FD RID: 119549 RVA: 0x009FBFF2 File Offset: 0x009FA1F2
			// (set) Token: 0x0601D2FE RID: 119550 RVA: 0x009FBFFA File Offset: 0x009FA1FA
			internal string Title { get; set; }

			// Token: 0x170096CD RID: 38605
			// (get) Token: 0x0601D2FF RID: 119551 RVA: 0x009FC003 File Offset: 0x009FA203
			// (set) Token: 0x0601D300 RID: 119552 RVA: 0x009FC00B File Offset: 0x009FA20B
			internal string Id { get; set; }
		}
	}
}
