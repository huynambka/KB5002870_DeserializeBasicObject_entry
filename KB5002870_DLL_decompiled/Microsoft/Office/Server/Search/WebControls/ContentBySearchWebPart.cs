using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[ScriptDescriptorComponentType("Srch.ContentBySearch")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:ContentBySearchWebPart")]
public class ContentBySearchWebPart : ResultScriptWebPart
{
	private const int DefaultNumberOfItems = 3;

	private const string currentSiteUrl = "{CurrentSiteCollectionURL}";

	private const string currentTopic = "{Term}";

	private const string MASTER_PAGE_GALLERY_URL = "_catalogs/masterpage";

	private static readonly Tuple<string, string>[] SEOManagedProperties = new Tuple<string, string>[5]
	{
		new Tuple<string, string>("Title", "SeoPropBrowserTitle"),
		new Tuple<string, string>("Path", "CanonicalURLWithParameters"),
		new Tuple<string, string>("SeoBrowserTitleOWSTEXT", "SeoPropBrowserTitle"),
		new Tuple<string, string>("SeoKeywordsOWSTEXT", "SeoPropKeywords"),
		new Tuple<string, string>("SeoMetaDescriptionOWSTEXT", "SeoPropDescription")
	};

	private string resultType = "";

	private bool includeResultTypeConstraint;

	private bool shouldHideControlWhenEmpty = true;

	private int startingItemIndex = 1;

	private string propertyMappings = string.Empty;

	private string targetResultTable = "RelevantResults";

	private bool sourceSEOProperties;

	private bool logAnalyticsViewEvent;

	private bool overwriteResultPath = true;

	private bool? delayLoadTemplateScripts = null;

	protected DataRow substrateRow;

	protected DataRow intentRow;

	private bool resultsEvaluated;

	private string templateLocationValidationExp = "";

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool AlwaysRenderOnServer { get; set; }

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string ResultType
	{
		get
		{
			return resultType;
		}
		set
		{
			resultType = value;
		}
	}

	[ClientPropertyName("numberOfItems")]
	[DefaultValue(3)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public int NumberOfItems
	{
		get
		{
			return base.ResultsPerPage;
		}
		set
		{
			base.ResultsPerPage = value;
		}
	}

	[ClientPropertyName("includeResultTypeContraints")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool IncludeResultTypeConstraint
	{
		get
		{
			return includeResultTypeConstraint;
		}
		set
		{
			includeResultTypeConstraint = value;
		}
	}

	[ClientPropertyName("shouldHideControlWhenEmpty")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShouldHideControlWhenEmpty
	{
		get
		{
			return shouldHideControlWhenEmpty;
		}
		set
		{
			shouldHideControlWhenEmpty = value;
		}
	}

	internal override int NumberOfResultsToRequest => NumberOfItems + StartingItemIndex - 1;

	[ClientPropertyName("startingItemIndex")]
	[DefaultValue(1)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public int StartingItemIndex
	{
		get
		{
			return startingItemIndex;
		}
		set
		{
			try
			{
				DataVerification.ThrowIfOutOfRange(value, "StartingItemIndex", 1, 50, UseWebPartPageUserException: true);
				startingItemIndex = value;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1417954u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Setting webpart property failed: {0}", ex);
				base.Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, ex.GetType().ToString(), ex.Message, "", ex.StackTrace, ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true));
				throw ex;
			}
		}
	}

	protected override bool ShouldSearchForTemplateSelectedPropsValue
	{
		get
		{
			if (base.ShouldSearchForTemplateSelectedPropsValue)
			{
				return string.IsNullOrEmpty(PropertyMappings);
			}
			return false;
		}
	}

	[ClientPropertyName("propertyMappings")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string PropertyMappings
	{
		get
		{
			return propertyMappings;
		}
		set
		{
			propertyMappings = value;
			if (!string.IsNullOrEmpty(value))
			{
				propertyMappings = propertyMappings.Replace('"', '\'');
			}
			SyncSelectedPropertiesWithMappings(propertyMappings);
		}
	}

	[ClientPropertyName("targetResultTable")]
	[DefaultValue("RelevantResults")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string TargetResultTable
	{
		get
		{
			return targetResultTable;
		}
		set
		{
			targetResultTable = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool AddSEOPropertiesFromSearch
	{
		get
		{
			return sourceSEOProperties;
		}
		set
		{
			sourceSEOProperties = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool LogAnalyticsViewEvent
	{
		get
		{
			return logAnalyticsViewEvent;
		}
		set
		{
			logAnalyticsViewEvent = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool OverwriteResultPath
	{
		get
		{
			return overwriteResultPath;
		}
		set
		{
			overwriteResultPath = value;
		}
	}

	public override bool DelayLoadTemplateScripts
	{
		get
		{
			if (ScriptWebPart.IsFlightEnabled(SPContext.Current, ExpFeatureId.WexClassicPublishingPerfCBSDisplayTemplateReWriter))
			{
				if (!delayLoadTemplateScripts.HasValue)
				{
					new Uri(SPContext.Current.Site.PrimaryUri, "/_catalogs/masterpage/Display Templates/Content Web Parts/Control_List.js");
					delayLoadTemplateScripts = true;
				}
				return delayLoadTemplateScripts.Value;
			}
			return base.DelayLoadTemplateScripts;
		}
	}

	internal bool BypassCBSFeatureCheck { get; set; }

	protected override ComplexResultSort[] DefaultAvailableSorts => null;

	protected override string[] DefaultPreloadedItemTemplateIds => null;

	protected override string DefaultItemBodyTemplateId => "";

	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			new ContentBySearchToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
	}

	protected override void RegisterFrameworkScript()
	{
		base.RegisterFrameworkScript();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Search.CBS.js", false);
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ULS.SendTraceTag(17892161u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CBSWebpart::Start:{0}", DateTime.UtcNow.Ticks / 10000);
		SPMonitoredScope val = new SPMonitoredScope("ContentBySearchWebPart.OnInit", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			base.SkipUserPreferenceFetching = true;
			if (base.DataProvider != null)
			{
				base.DataProvider.SkipUserPreferenceFetching = true;
			}
			base.OnInit(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ContentBySearchWebPart.OnLoad", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (SPContext.Current != null && SPContext.Current.Site != null && !BypassCBSFeatureCheck && (SPContext.Current.Site.Features[FeatureIds.SmallBusinessWebsite] != null || SPContext.Current.Site.Features[FeatureIds.SearchDrivenContent] == null))
			{
				if (base.AppManager.QueryGroups.ContainsKey(base.QueryGroupName))
				{
					base.AppManager.QueryGroups[base.QueryGroupName].Displays.Remove(this);
					if (base.AppManager.QueryGroups[base.QueryGroupName].Displays.Count == 0)
					{
						base.AppManager.QueryGroups.Remove(base.QueryGroupName);
					}
				}
				((WebControl)(object)this).Enabled = false;
				if (SPContext.Current.Site.Features[FeatureIds.SmallBusinessWebsite] != null)
				{
					ULS.SendTraceTag(1680389u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Small business website feature is active.");
					base.Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, null, WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ErrorMessage_FeatureNotActivated), "", "", ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: false, encodeDetails: true));
				}
				else
				{
					ULS.SendTraceTag(4031006u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Search driven content isn't active.");
					base.Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, null, WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ErrorMessage_SDCFeatureNotActivated), "", "", ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: false, encodeDetails: true));
				}
				return;
			}
			if (!string.IsNullOrEmpty(templateLocationValidationExp))
			{
				throw new InvalidOperationException(templateLocationValidationExp);
			}
			if (base.DataProvider != null && base.DataProvider.SourceID == null && base.DataProvider.SourceName == null && base.DataProvider.SourceLevel == null)
			{
				SourceIdentifier sourceIdentifier = SourceIdentifier.CreateDefaultForCurrentContext();
				if (sourceIdentifier.Id.Equals("8413CD39-2156-4E00-B54D-11EFD9ABDB89", StringComparison.OrdinalIgnoreCase))
				{
					base.DataProvider.SourceID = Source.RecentlyChangedItemsSourceGuid;
				}
				else
				{
					base.DataProvider.SourceID = sourceIdentifier.Id;
				}
			}
			if (base.BypassResultTypes)
			{
				base.ShowBestBets = false;
				base.ShowPersonalFavorites = false;
				base.ShowDefinitions = false;
				base.ShowDidYouMean = false;
				if (TargetResultTable.Equals(KnownTableTypes.PersonalFavoriteResults, StringComparison.Ordinal))
				{
					base.ShowPersonalFavorites = true;
				}
				else if (TargetResultTable.Equals(KnownTableTypes.SpecialTermResults, StringComparison.Ordinal))
				{
					base.ShowBestBets = true;
				}
				else if (TargetResultTable.Equals(KnownTableTypes.DefinitionResults, StringComparison.Ordinal))
				{
					base.ShowDefinitions = true;
				}
			}
			bool flag = false;
			if (AlwaysRenderOnServer)
			{
				RenderOnServer = true;
				if (base.DataProvider != null)
				{
					base.DataProvider.RenderOnServer = true;
				}
			}
			if (base.DataProvider != null)
			{
				base.DataProvider.IgnoreContextualScope = true;
				base.DataProvider.EnableInterleaving = false;
				if (string.IsNullOrEmpty(base.RenderTemplateId) && string.IsNullOrEmpty(base.ItemTemplateId) && (string.IsNullOrEmpty(base.DataProvider.QueryTemplate) || base.DataProvider.QueryTemplate == "{searchboxquery}"))
				{
					SetCBSDefaultSettings();
					flag = true;
				}
				if (!base.DataProvider.Properties.ContainsKey("UpdateLinksForCatalogItems"))
				{
					base.DataProvider.Properties["UpdateLinksForCatalogItems"] = true;
				}
				if (!base.DataProvider.Properties.ContainsKey("EnableStacking"))
				{
					base.DataProvider.Properties["EnableStacking"] = true;
				}
			}
			if (string.IsNullOrEmpty(base.RenderTemplateId))
			{
				base.RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Content Web Parts/Control_List.js";
				flag = true;
			}
			if (string.IsNullOrEmpty(base.ItemTemplateId) && base.BypassResultTypes)
			{
				base.SelectedProperties = ContentBySearchToolPart.DefaultCBSSelectedProperties;
				base.ItemTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Content Web Parts/Item_Picture3Lines.js";
				flag = true;
			}
			if (string.IsNullOrEmpty(base.GroupTemplateId))
			{
				base.GroupTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Content Web Parts/Group_Content.js";
				flag = true;
			}
			if (flag && ((WebPart)(object)this).Zone != null)
			{
				UpdateWebPartProperty();
			}
			if (base.DataProvider != null)
			{
				base.DataProvider.TrimDuplicates = false;
			}
			if (base.AppManager != null)
			{
				if (AddSEOPropertiesFromSearch)
				{
					CatalogSearchContext.Current.SetContextValue("IsSearchPage", bool.TrueString);
				}
				if (LogAnalyticsViewEvent)
				{
					CatalogSearchContext.Current.SetContextValue(CatalogSearchContext.LogAnalyticsForCatalogPage, bool.TrueString);
				}
			}
			if (((Control)(object)this).Page != null && !UseSharedDataProvider)
			{
				((Control)(object)this).Page.PreRenderComplete += OnQueryResolved;
			}
			base.OnLoad(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		ULS.SendTraceTag(17892162u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CBSWebpart::RenderEnd:{0}", DateTime.UtcNow.Ticks / 10000);
	}

	public ContentBySearchWebPart()
	{
		base.ResultsPerPage = 3;
		base.BypassResultTypes = true;
	}

	protected void EnsureResultTables(bool overrideForcedAsync = false)
	{
		if (!resultsEvaluated)
		{
			GetSingleResultRows(overrideForcedAsync);
			resultsEvaluated = true;
		}
	}

	private void GetSingleResultRows(bool overrideForcedAsync)
	{
		if (base.AppManager == null)
		{
			return;
		}
		ResultTableCollection syncResult = base.AppManager.GetSyncResult(base.QueryGroupName, overrideForcedAsync);
		if (syncResult == null || syncResult.Count <= 0)
		{
			ULS.SendTraceTag(1352210u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ContentBySearchWebPart.GetSingleResultRows: There were no results for this query.");
			return;
		}
		IEnumerable<ResultTable> enumerable = syncResult.Filter("TableType", TargetResultTable);
		if (enumerable == null)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		ResultTable resultTable = null;
		foreach (ResultTable item in enumerable)
		{
			if (item == null || item.ResultRows.Count <= 0)
			{
				continue;
			}
			if (item.QueryRuleId != Guid.Empty)
			{
				resultTable = item;
				flag = resultTable.ResultRows.Count > 1;
				intentRow = resultTable.ResultRows[0];
				if (substrateRow == null)
				{
					substrateRow = intentRow;
				}
				continue;
			}
			ResultTable resultTable2 = item;
			substrateRow = resultTable2.ResultRows[0];
			flag2 = true;
			if (intentRow == null)
			{
				intentRow = substrateRow;
			}
			if (resultTable2.ResultRows.Count > 1)
			{
				ULS.SendTraceTag(1352211u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ContentBySearchWebPart.GetSingleResultRows: There were too many results returned. Consider using a display template.Using only the first result.");
			}
		}
		if (flag && flag2)
		{
			List<DataRow> list = (from DataRow irow in resultTable.ResultRows.AsParallel()
				where string.Compare((string)irow["Path"], (string)substrateRow["Path"], StringComparison.OrdinalIgnoreCase) == 0
				select irow).ToList();
			intentRow = ((list.Count > 0) ? list[0] : substrateRow);
		}
	}

	protected override bool IsTemplateLocationValid(string templateLink)
	{
		if (!string.IsNullOrEmpty(templateLink))
		{
			if (!templateLink.Contains("/"))
			{
				return true;
			}
			if (templateLink.StartsWith("~sitecollection/_catalogs/masterpage", StringComparison.OrdinalIgnoreCase) || templateLink.StartsWith("~site/_catalogs/masterpage", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				string text = SPContext.Current.Site.ServerRelativeUrl;
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
				if (templateLink.StartsWith(SPContext.Current.Site.Url + "/_catalogs/masterpage") || templateLink.StartsWith(text + "_catalogs/masterpage"))
				{
					return true;
				}
			}
			templateLocationValidationExp = string.Format(StringResourceManager.GetString(LocStringId.CBSError_InvalidTemplateUrl), templateLink);
			throw new InvalidOperationException(templateLocationValidationExp);
		}
		return true;
	}

	private static void PopulateSEOSearchContext(DataRow resultRow)
	{
		CatalogSearchContext current = CatalogSearchContext.Current;
		Tuple<string, string>[] sEOManagedProperties = SEOManagedProperties;
		foreach (Tuple<string, string> tuple in sEOManagedProperties)
		{
			if (resultRow.Table.Columns.Contains(tuple.Item1))
			{
				string text = resultRow[tuple.Item1] as string;
				if (!string.IsNullOrEmpty(text))
				{
					current.SetContextValue(tuple.Item2, text);
				}
			}
		}
	}

	private void OnQueryResolved(object sender, EventArgs e)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ULS.SendTraceTag(17892163u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CBSWebpart::OnQueryResolved:Start at {0}", DateTime.UtcNow.Ticks / 10000);
		SPMonitoredScope val = new SPMonitoredScope("ContentBySearchWebPart.OnQueryResolved", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if ((LogAnalyticsViewEvent || AddSEOPropertiesFromSearch) && base.DataProvider != null && !UseSharedDataProvider && !base.DataProvider.EffectiveAsynchronousResultRetrieval && base.DataProvider.Active)
			{
				if (IsSharePointCrawler())
				{
					ULS.SendTraceTag(17892164u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CBSWebpart::OnQueryResolved:End at {0} for SharePointCrawler", DateTime.UtcNow.Ticks / 10000);
					return;
				}
				EnsureResultTables();
				if (substrateRow != null)
				{
					if (AddSEOPropertiesFromSearch)
					{
						PopulateSEOSearchContext(substrateRow);
					}
					if (LogAnalyticsViewEvent)
					{
						CatalogUrlRewriter.StoreUrlForAnalytics(substrateRow);
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(17892165u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CBSWebpart::OnQueryResolved:End at {0}", DateTime.UtcNow.Ticks / 10000);
	}

	internal void SetCBSDefaultSettings()
	{
		if (base.DataProvider != null)
		{
			base.DataProvider.ClientType = "ContentSearchRegular";
		}
	}
}
