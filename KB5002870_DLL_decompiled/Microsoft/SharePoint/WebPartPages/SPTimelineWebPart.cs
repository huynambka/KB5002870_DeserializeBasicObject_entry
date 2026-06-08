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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPTimelineWebPart : WebPart, IWebPartPageComponentProvider, IDisposable
{
	internal const string PropertyNameForDefaultView = "TimelineDefaultView";

	private const string PropNameForSelectedView = "TimelineSelectedView";

	internal const string TimelineViewNameStem = "Timeline_";

	[NonSerialized]
	private TimelineControl _timeline;

	private ITimelineDataProvider _timelineDataProvider;

	private string _pageAddress;

	private string _typeSelection;

	private string _sourceSelection;

	[NonSerialized]
	private TimelineDataSourceToolPart _toolPart;

	private string _timelineType;

	private string _currentTaskListWebAddress;

	private string _listId;

	private string _viewName;

	private static readonly Guid TaskListFeatureUid = new Guid("F9CE21F8-F437-4f7e-8BC6-946378C850F0");

	private bool m_Disposed;

	public static string PropertyNameForSelectedView => "TimelineSelectedView";

	private string DataSourceIdForTimeline => "tlds" + ClientID;

	public string TimelineDataProviderStartupScript
	{
		get
		{
			if (TimelineDataProvider != null)
			{
				return TimelineDataProvider.TimelineDataProviderStartupScript;
			}
			return null;
		}
	}

	private ITimelineDataProvider TimelineDataProvider
	{
		get
		{
			return _timelineDataProvider;
		}
		set
		{
			_timelineDataProvider = value;
		}
	}

	private string TimelineDataProviderObject
	{
		get
		{
			if (TimelineDataProvider != null)
			{
				return TimelineDataProvider.JSDataSourceId;
			}
			return null;
		}
	}

	public static string TimelineTypeConnected => "ConnectedTimeline";

	public static string TimelineTypeTaskList => "TaskListTimeline";

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public string TimelineType
	{
		get
		{
			if (string.IsNullOrEmpty(_timelineType))
			{
				if (TimelineDataProvider != null)
				{
					return TimelineDataProvider.TimelineType;
				}
				return TimelineTypeConnected;
			}
			return _timelineType;
		}
		set
		{
			_timelineType = value;
		}
	}

	private string ConnectedDependantJSFileName
	{
		get
		{
			if (TimelineDataProvider != null)
			{
				return TimelineDataProvider.DependantJSFileName;
			}
			return null;
		}
	}

	private string ConnectedDependantJSType
	{
		get
		{
			if (TimelineDataProvider != null)
			{
				return TimelineDataProvider.DependantJSType;
			}
			return null;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public string PageAddress
	{
		get
		{
			if (string.IsNullOrEmpty(_pageAddress))
			{
				if (SPAlternateUrl.ContextUri != null)
				{
					return SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Path);
				}
				return null;
			}
			return _pageAddress;
		}
		set
		{
			_pageAddress = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public string TypeSelection
	{
		get
		{
			if (string.IsNullOrEmpty(_typeSelection))
			{
				return string.Empty;
			}
			return _typeSelection;
		}
		set
		{
			_typeSelection = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public string SourceSelection
	{
		get
		{
			if (string.IsNullOrEmpty(_sourceSelection))
			{
				return string.Empty;
			}
			return _sourceSelection;
		}
		set
		{
			_sourceSelection = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public string ListId
	{
		get
		{
			if (string.IsNullOrEmpty(_listId) && SPContext.Current != null && SPContext.Current.Web != null && TimelineType == TimelineTypeTaskList)
			{
				SPList sPList = null;
				if (!string.IsNullOrEmpty(SourceSelection) && Guid.TryParse(SourceSelection, out var _))
				{
					sPList = GetList(SourceSelection);
				}
				if (sPList == null)
				{
					sPList = (from list in SPContext.Current.Web.Lists.OfType<SPList>()
						where list.TemplateFeatureId == TaskListFeatureUid
						orderby list.Created
						select list).FirstOrDefault();
				}
				if (sPList != null)
				{
					_listId = sPList.ID.ToString();
				}
			}
			return _listId;
		}
		set
		{
			_listId = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public string CurrentTaskListWebAddress
	{
		get
		{
			if (string.IsNullOrEmpty(_currentTaskListWebAddress))
			{
				_currentTaskListWebAddress = null;
			}
			return _currentTaskListWebAddress;
		}
		set
		{
			_currentTaskListWebAddress = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string ViewName
	{
		get
		{
			if (string.IsNullOrEmpty(_viewName))
			{
				if (ListId == null)
				{
					return null;
				}
				SPList list = GetList(ListId);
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
			return _viewName;
		}
		set
		{
			_viewName = value;
		}
	}

	public WebPartContextualInfo WebPartContextualInfo => TimelineControl.GetWebPartContextualInfo(this);

	internal SPList GetList(string ListId)
	{
		try
		{
			if (SPContext.Current != null)
			{
				if (CurrentTaskListWebAddress != null)
				{
					using (SPSite sPSite = new SPSite(CurrentTaskListWebAddress))
					{
						ULS.SendTraceTag(2375689u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Timeline is attempting to get list from {0}", CurrentTaskListWebAddress);
						using SPWeb sPWeb = sPSite.OpenWeb();
						return sPWeb.Lists.GetList(new Guid(ListId), fetchMetadata: false, fetchSecurityData: false);
					}
				}
				SPWeb web = SPContext.Current.Web;
				return web.Lists.GetList(new Guid(ListId), fetchMetadata: false, fetchSecurityData: false);
			}
			return null;
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(2375690u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Timeline unable to get SPList: {0}", ex.Message);
			if (ex.ErrorCode == -2130575322)
			{
				return null;
			}
			throw;
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(2375691u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Timeline unable to get SPList: {0}", ex2.Message);
			return null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		InitializeCtx();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		_timeline = new TimelineControl();
		_timeline.DataSourceVariableName = DataSourceIdForTimeline;
		if (TimelineDataProvider != null)
		{
			_timeline.MinHeight = TimelineDataProvider.TimelineMinHeight;
		}
		Controls.Add(_timeline);
		base.CreateChildControls();
	}

	[LocalizableConnectionConsumer("Timeline_ConnectionConsumer_Label", "ITimelineDataProvider")]
	public void GetProviderInterface(ITimelineDataProvider timelineDataProvider)
	{
		TimelineDataProvider = timelineDataProvider;
	}

	protected void InitializeCtx()
	{
		string text;
		if (TimelineType == TimelineTypeTaskList)
		{
			SPList list = GetList(ListId);
			if (!string.IsNullOrEmpty(ListId) && list != null)
			{
				ULS.SendTraceTag(1049869u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Rendering list {0} for ProjectTimeline", ListId);
				int initialHeight = -1;
				text = _timeline.GenerateListDataSource(ListId, ViewName, list.ParentWebUrl, _timeline.FetchTimelineData(list, ViewName, ref initialHeight));
			}
			else
			{
				text = string.Empty;
			}
		}
		else if (!(TimelineType == TimelineTypeConnected))
		{
			text = ((!string.IsNullOrEmpty(TimelineType)) ? string.Empty : string.Empty);
		}
		else
		{
			ULS.SendTraceTag(1049870u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Connecting to a timeline data source with variable name: {0} for JS object: {1}", DataSourceIdForTimeline, TimelineDataProviderObject);
			if (TimelineDataProvider != null)
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0} var {1} = new SP.UI.Timeline.ConnectedTimelineDataSource(); {1}.Init({2});", new object[3] { TimelineDataProviderStartupScript, DataSourceIdForTimeline, TimelineDataProviderObject });
				if (!string.IsNullOrEmpty(ConnectedDependantJSFileName) && !string.IsNullOrEmpty(ConnectedDependantJSType))
				{
					_timeline.AddRequiredJsFile(ConnectedDependantJSFileName, ConnectedDependantJSType);
				}
				ULS.SendTraceTag(1049871u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Choosing name {0} for the name of the global JS variable for the ConnectedTimeline", DataSourceIdForTimeline);
			}
			else
			{
				text = string.Empty;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			_timeline.AddScriptBlockToPage(text);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (TimelineType == TimelineTypeConnected)
		{
			if (TimelineDataProvider != null)
			{
				base.Render(writer);
			}
			else
			{
				writer.WriteEncodedText(WebPartPageResource.GetString("TimelineWebPartNoConnection_Info"));
			}
		}
		else
		{
			base.Render(writer);
		}
	}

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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed override void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected virtual void Dispose(bool disposing)
	{
		if (m_Disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_toolPart != null)
			{
				_toolPart.Dispose();
				_toolPart = null;
			}
			base.Dispose();
		}
		m_Disposed = true;
	}
}
