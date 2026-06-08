using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F27 RID: 12071
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPTimelineWebPart : WebPart, IWebPartPageComponentProvider, IDisposable
	{
		// Token: 0x170096CE RID: 38606
		// (get) Token: 0x0601D306 RID: 119558 RVA: 0x009FC1F4 File Offset: 0x009FA3F4
		public static string PropertyNameForSelectedView
		{
			get
			{
				return "TimelineSelectedView";
			}
		}

		// Token: 0x170096CF RID: 38607
		// (get) Token: 0x0601D307 RID: 119559 RVA: 0x009FC1FB File Offset: 0x009FA3FB
		private string DataSourceIdForTimeline
		{
			get
			{
				return "tlds" + this.ClientID;
			}
		}

		// Token: 0x170096D0 RID: 38608
		// (get) Token: 0x0601D308 RID: 119560 RVA: 0x009FC20D File Offset: 0x009FA40D
		public string TimelineDataProviderStartupScript
		{
			get
			{
				if (this.TimelineDataProvider != null)
				{
					return this.TimelineDataProvider.TimelineDataProviderStartupScript;
				}
				return null;
			}
		}

		// Token: 0x170096D1 RID: 38609
		// (get) Token: 0x0601D309 RID: 119561 RVA: 0x009FC224 File Offset: 0x009FA424
		// (set) Token: 0x0601D30A RID: 119562 RVA: 0x009FC22C File Offset: 0x009FA42C
		private ITimelineDataProvider TimelineDataProvider
		{
			get
			{
				return this._timelineDataProvider;
			}
			set
			{
				this._timelineDataProvider = value;
			}
		}

		// Token: 0x170096D2 RID: 38610
		// (get) Token: 0x0601D30B RID: 119563 RVA: 0x009FC235 File Offset: 0x009FA435
		private string TimelineDataProviderObject
		{
			get
			{
				if (this.TimelineDataProvider != null)
				{
					return this.TimelineDataProvider.JSDataSourceId;
				}
				return null;
			}
		}

		// Token: 0x170096D3 RID: 38611
		// (get) Token: 0x0601D30C RID: 119564 RVA: 0x009FC24C File Offset: 0x009FA44C
		public static string TimelineTypeConnected
		{
			get
			{
				return "ConnectedTimeline";
			}
		}

		// Token: 0x170096D4 RID: 38612
		// (get) Token: 0x0601D30D RID: 119565 RVA: 0x009FC253 File Offset: 0x009FA453
		public static string TimelineTypeTaskList
		{
			get
			{
				return "TaskListTimeline";
			}
		}

		// Token: 0x170096D5 RID: 38613
		// (get) Token: 0x0601D30E RID: 119566 RVA: 0x009FC25A File Offset: 0x009FA45A
		// (set) Token: 0x0601D30F RID: 119567 RVA: 0x009FC289 File Offset: 0x009FA489
		[Personalizable(PersonalizationScope.Shared)]
		[WebPartStorage(Storage.Shared)]
		[WebBrowsable(false)]
		public string TimelineType
		{
			get
			{
				if (!string.IsNullOrEmpty(this._timelineType))
				{
					return this._timelineType;
				}
				if (this.TimelineDataProvider != null)
				{
					return this.TimelineDataProvider.TimelineType;
				}
				return SPTimelineWebPart.TimelineTypeConnected;
			}
			set
			{
				this._timelineType = value;
			}
		}

		// Token: 0x170096D6 RID: 38614
		// (get) Token: 0x0601D310 RID: 119568 RVA: 0x009FC292 File Offset: 0x009FA492
		private string ConnectedDependantJSFileName
		{
			get
			{
				if (this.TimelineDataProvider != null)
				{
					return this.TimelineDataProvider.DependantJSFileName;
				}
				return null;
			}
		}

		// Token: 0x170096D7 RID: 38615
		// (get) Token: 0x0601D311 RID: 119569 RVA: 0x009FC2A9 File Offset: 0x009FA4A9
		private string ConnectedDependantJSType
		{
			get
			{
				if (this.TimelineDataProvider != null)
				{
					return this.TimelineDataProvider.DependantJSType;
				}
				return null;
			}
		}

		// Token: 0x170096D8 RID: 38616
		// (get) Token: 0x0601D312 RID: 119570 RVA: 0x009FC2C0 File Offset: 0x009FA4C0
		// (set) Token: 0x0601D313 RID: 119571 RVA: 0x009FC2F0 File Offset: 0x009FA4F0
		[WebPartStorage(Storage.Shared)]
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public string PageAddress
		{
			get
			{
				if (!string.IsNullOrEmpty(this._pageAddress))
				{
					return this._pageAddress;
				}
				if (SPAlternateUrl.ContextUri != null)
				{
					return SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Path);
				}
				return null;
			}
			set
			{
				this._pageAddress = value;
			}
		}

		// Token: 0x170096D9 RID: 38617
		// (get) Token: 0x0601D314 RID: 119572 RVA: 0x009FC2F9 File Offset: 0x009FA4F9
		// (set) Token: 0x0601D315 RID: 119573 RVA: 0x009FC314 File Offset: 0x009FA514
		[WebBrowsable(false)]
		[WebPartStorage(Storage.Shared)]
		[Personalizable(PersonalizationScope.Shared)]
		public string TypeSelection
		{
			get
			{
				if (string.IsNullOrEmpty(this._typeSelection))
				{
					return string.Empty;
				}
				return this._typeSelection;
			}
			set
			{
				this._typeSelection = value;
			}
		}

		// Token: 0x170096DA RID: 38618
		// (get) Token: 0x0601D316 RID: 119574 RVA: 0x009FC31D File Offset: 0x009FA51D
		// (set) Token: 0x0601D317 RID: 119575 RVA: 0x009FC338 File Offset: 0x009FA538
		[WebPartStorage(Storage.Shared)]
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public string SourceSelection
		{
			get
			{
				if (string.IsNullOrEmpty(this._sourceSelection))
				{
					return string.Empty;
				}
				return this._sourceSelection;
			}
			set
			{
				this._sourceSelection = value;
			}
		}

		// Token: 0x170096DB RID: 38619
		// (get) Token: 0x0601D318 RID: 119576 RVA: 0x009FC35C File Offset: 0x009FA55C
		// (set) Token: 0x0601D319 RID: 119577 RVA: 0x009FC456 File Offset: 0x009FA656
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		[WebPartStorage(Storage.Shared)]
		public string ListId
		{
			get
			{
				if (string.IsNullOrEmpty(this._listId) && SPContext.Current != null && SPContext.Current.Web != null && this.TimelineType == SPTimelineWebPart.TimelineTypeTaskList)
				{
					SPList splist = null;
					Guid guid;
					if (!string.IsNullOrEmpty(this.SourceSelection) && Guid.TryParse(this.SourceSelection, out guid))
					{
						splist = this.GetList(this.SourceSelection);
					}
					if (splist == null)
					{
						splist = (from list in SPContext.Current.Web.Lists.OfType<SPList>()
							where list.TemplateFeatureId == SPTimelineWebPart.TaskListFeatureUid
							orderby list.Created
							select list).FirstOrDefault<SPList>();
					}
					if (splist != null)
					{
						this._listId = splist.ID.ToString();
					}
				}
				return this._listId;
			}
			set
			{
				this._listId = value;
			}
		}

		// Token: 0x170096DC RID: 38620
		// (get) Token: 0x0601D31A RID: 119578 RVA: 0x009FC45F File Offset: 0x009FA65F
		// (set) Token: 0x0601D31B RID: 119579 RVA: 0x009FC47B File Offset: 0x009FA67B
		[WebBrowsable(false)]
		[WebPartStorage(Storage.Shared)]
		[Personalizable(PersonalizationScope.Shared)]
		public string CurrentTaskListWebAddress
		{
			get
			{
				if (string.IsNullOrEmpty(this._currentTaskListWebAddress))
				{
					this._currentTaskListWebAddress = null;
				}
				return this._currentTaskListWebAddress;
			}
			set
			{
				this._currentTaskListWebAddress = value;
			}
		}

		// Token: 0x170096DD RID: 38621
		// (get) Token: 0x0601D31C RID: 119580 RVA: 0x009FC484 File Offset: 0x009FA684
		// (set) Token: 0x0601D31D RID: 119581 RVA: 0x009FC4FA File Offset: 0x009FA6FA
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public string ViewName
		{
			get
			{
				if (!string.IsNullOrEmpty(this._viewName))
				{
					return this._viewName;
				}
				if (this.ListId == null)
				{
					return null;
				}
				SPList list = this.GetList(this.ListId);
				if (list == null)
				{
					return null;
				}
				SPFolder rootFolder = list.RootFolder;
				if (rootFolder == null || !rootFolder.Exists)
				{
					return null;
				}
				string text = (string)rootFolder.GetProperty("TimelineDefaultView");
				if (string.IsNullOrEmpty(text))
				{
					text = WebPartPageResource.GetString("Timeline_List_DefaultViewName");
				}
				return text;
			}
			set
			{
				this._viewName = value;
			}
		}

		// Token: 0x0601D31E RID: 119582 RVA: 0x009FC504 File Offset: 0x009FA704
		internal SPList GetList(string ListId)
		{
			SPList splist;
			try
			{
				if (SPContext.Current != null)
				{
					if (this.CurrentTaskListWebAddress != null)
					{
						using (SPSite spsite = new SPSite(this.CurrentTaskListWebAddress))
						{
							ULS.SendTraceTag(2375689U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Timeline is attempting to get list from {0}", new object[] { this.CurrentTaskListWebAddress });
							using (SPWeb spweb = spsite.OpenWeb())
							{
								return spweb.Lists.GetList(new Guid(ListId), false, false);
							}
						}
					}
					SPWeb web = SPContext.Current.Web;
					splist = web.Lists.GetList(new Guid(ListId), false, false);
				}
				else
				{
					splist = null;
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(2375690U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Timeline unable to get SPList: {0}", new object[] { ex.Message });
				if (ex.ErrorCode != -2130575322)
				{
					throw;
				}
				splist = null;
			}
			catch (FileNotFoundException ex2)
			{
				ULS.SendTraceTag(2375691U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Timeline unable to get SPList: {0}", new object[] { ex2.Message });
				splist = null;
			}
			return splist;
		}

		// Token: 0x0601D31F RID: 119583 RVA: 0x009FC65C File Offset: 0x009FA85C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.InitializeCtx();
		}

		// Token: 0x0601D320 RID: 119584 RVA: 0x009FC664 File Offset: 0x009FA864
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601D321 RID: 119585 RVA: 0x009FC668 File Offset: 0x009FA868
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this._timeline = new TimelineControl();
			this._timeline.DataSourceVariableName = this.DataSourceIdForTimeline;
			if (this.TimelineDataProvider != null)
			{
				this._timeline.MinHeight = this.TimelineDataProvider.TimelineMinHeight;
			}
			this.Controls.Add(this._timeline);
			base.CreateChildControls();
		}

		// Token: 0x0601D322 RID: 119586 RVA: 0x009FC6C6 File Offset: 0x009FA8C6
		[LocalizableConnectionConsumer("Timeline_ConnectionConsumer_Label", "ITimelineDataProvider")]
		public void GetProviderInterface(ITimelineDataProvider timelineDataProvider)
		{
			this.TimelineDataProvider = timelineDataProvider;
		}

		// Token: 0x0601D323 RID: 119587 RVA: 0x009FC6D0 File Offset: 0x009FA8D0
		protected void InitializeCtx()
		{
			string text;
			if (this.TimelineType == SPTimelineWebPart.TimelineTypeTaskList)
			{
				SPList list = this.GetList(this.ListId);
				if (!string.IsNullOrEmpty(this.ListId) && list != null)
				{
					ULS.SendTraceTag(1049869U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Rendering list {0} for ProjectTimeline", new object[] { this.ListId });
					int num = -1;
					text = this._timeline.GenerateListDataSource(this.ListId, this.ViewName, list.ParentWebUrl, this._timeline.FetchTimelineData(list, this.ViewName, ref num));
				}
				else
				{
					text = string.Empty;
				}
			}
			else if (this.TimelineType == SPTimelineWebPart.TimelineTypeConnected)
			{
				ULS.SendTraceTag(1049870U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Connecting to a timeline data source with variable name: {0} for JS object: {1}", new object[] { this.DataSourceIdForTimeline, this.TimelineDataProviderObject });
				if (this.TimelineDataProvider != null)
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0} var {1} = new SP.UI.Timeline.ConnectedTimelineDataSource(); {1}.Init({2});", new object[] { this.TimelineDataProviderStartupScript, this.DataSourceIdForTimeline, this.TimelineDataProviderObject });
					if (!string.IsNullOrEmpty(this.ConnectedDependantJSFileName) && !string.IsNullOrEmpty(this.ConnectedDependantJSType))
					{
						this._timeline.AddRequiredJsFile(this.ConnectedDependantJSFileName, this.ConnectedDependantJSType);
					}
					ULS.SendTraceTag(1049871U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Choosing name {0} for the name of the global JS variable for the ConnectedTimeline", new object[] { this.DataSourceIdForTimeline });
				}
				else
				{
					text = string.Empty;
				}
			}
			else if (string.IsNullOrEmpty(this.TimelineType))
			{
				text = string.Empty;
			}
			else
			{
				text = string.Empty;
			}
			if (!string.IsNullOrEmpty(text))
			{
				this._timeline.AddScriptBlockToPage(text);
			}
		}

		// Token: 0x170096DE RID: 38622
		// (get) Token: 0x0601D324 RID: 119588 RVA: 0x009FC89A File Offset: 0x009FAA9A
		public WebPartContextualInfo WebPartContextualInfo
		{
			get
			{
				return TimelineControl.GetWebPartContextualInfo(this);
			}
		}

		// Token: 0x0601D325 RID: 119589 RVA: 0x009FC8A2 File Offset: 0x009FAAA2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (!(this.TimelineType == SPTimelineWebPart.TimelineTypeConnected))
			{
				base.Render(writer);
				return;
			}
			if (this.TimelineDataProvider != null)
			{
				base.Render(writer);
				return;
			}
			writer.WriteEncodedText(WebPartPageResource.GetString("TimelineWebPartNoConnection_Info"));
		}

		// Token: 0x0601D326 RID: 119590 RVA: 0x009FC8E0 File Offset: 0x009FAAE0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			ToolPart toolPart = new TimelineDataSourceToolPart();
			ToolPart[] toolParts = base.GetToolParts();
			ToolPart[] array = new ToolPart[toolParts.Length + 1];
			array[0] = toolPart;
			toolParts.CopyTo(array, 1);
			return array;
		}

		// Token: 0x0601D327 RID: 119591 RVA: 0x009FC912 File Offset: 0x009FAB12
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		public sealed override void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0601D328 RID: 119592 RVA: 0x009FC921 File Offset: 0x009FAB21
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected virtual void Dispose(bool disposing)
		{
			if (!this.m_Disposed)
			{
				if (disposing)
				{
					if (this._toolPart != null)
					{
						this._toolPart.Dispose();
						this._toolPart = null;
					}
					base.Dispose();
				}
				this.m_Disposed = true;
			}
		}

		// Token: 0x0401880B RID: 100363
		internal const string PropertyNameForDefaultView = "TimelineDefaultView";

		// Token: 0x0401880C RID: 100364
		private const string PropNameForSelectedView = "TimelineSelectedView";

		// Token: 0x0401880D RID: 100365
		internal const string TimelineViewNameStem = "Timeline_";

		// Token: 0x0401880E RID: 100366
		[NonSerialized]
		private TimelineControl _timeline;

		// Token: 0x0401880F RID: 100367
		private ITimelineDataProvider _timelineDataProvider;

		// Token: 0x04018810 RID: 100368
		private string _pageAddress;

		// Token: 0x04018811 RID: 100369
		private string _typeSelection;

		// Token: 0x04018812 RID: 100370
		private string _sourceSelection;

		// Token: 0x04018813 RID: 100371
		[NonSerialized]
		private TimelineDataSourceToolPart _toolPart;

		// Token: 0x04018814 RID: 100372
		private string _timelineType;

		// Token: 0x04018815 RID: 100373
		private string _currentTaskListWebAddress;

		// Token: 0x04018816 RID: 100374
		private string _listId;

		// Token: 0x04018817 RID: 100375
		private string _viewName;

		// Token: 0x04018818 RID: 100376
		private static readonly Guid TaskListFeatureUid = new Guid("F9CE21F8-F437-4f7e-8BC6-946378C850F0");

		// Token: 0x04018819 RID: 100377
		private bool m_Disposed;
	}
}
