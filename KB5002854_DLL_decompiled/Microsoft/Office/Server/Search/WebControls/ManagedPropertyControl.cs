using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.ServiceModel;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Html")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ManagedPropertyControl : DropDownList
{
	internal static string[] ManagedPropertiesToIgnoreForCollapsing = new string[49]
	{
		"clickdistance", "conversionperiod", "created", "detectedlanguageranking", "docrank", "eventrate", "hwboost", "lastmodifiedtime", "managedproperties", "mediaduration",
		"processingtime", "qlogclicks", "qloglastclicks", "qlogsiteclicks", "qlogsitelastclicks", "qlogsiteskips", "qlogskips", "recommendedfor", "recsclickedlifetime", "recsclickedrecent",
		"size", "usageevent10lifetime", "usageevent10recent", "usageevent11lifetime", "usageevent11recent", "usageevent12lifetime", "usageevent12recent", "usageevent1lifetime", "usageevent1recent", "usageevent2lifetime",
		"usageevent2recent", "usageevent3lifetime", "usageevent3recent", "usageevent4lifetime", "usageevent4recent", "usageevent5lifetime", "usageevent5recent", "usageevent6lifetime", "usageevent6recent", "usageevent7lifetime",
		"usageevent7recent", "usageevent8lifetime", "usageevent8recent", "usageevent9lifetime", "usageevent9recent", "viewslifetime", "viewslifetimeuniqueusers", "viewsrecent", "viewsrecentuniqueusers"
	};

	private static SearchServiceApplicationProxy searchAppProxy = null;

	private QueryBuilderAnalyticsEvents[] analyticsData;

	public bool IsSortable { get; set; }

	public bool IsSortableOrCollapsable { get; set; }

	public bool IsQueryable { get; set; }

	internal QueryBuilderAnalyticsEvents[] AnalyticsData
	{
		get
		{
			if (analyticsData == null)
			{
				SearchServiceApplicationProxy searchApplicationProxy = GetSearchApplicationProxy();
				if ((SPPersistedObject)(object)searchApplicationProxy == (SPPersistedObject)null)
				{
					return null;
				}
				Guid tenantId = ((SPContext.Current.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(SPContext.Current.Site.SiteSubscription.Id) : Guid.Empty);
				List<AnalyticsEventTypeDefinition> list = new List<AnalyticsEventTypeDefinition>();
				try
				{
					list.Add(searchApplicationProxy.GetAnalyticsEventTypeDefinition(tenantId, 1));
					list.Add(searchApplicationProxy.GetAnalyticsEventTypeDefinition(tenantId, 3));
					IList<AnalyticsEventTypeDefinition> analyticsEventTypeDefinitions = searchApplicationProxy.GetAnalyticsEventTypeDefinitions(tenantId, AnalyticsEventTypes.Custom);
					list.AddRange(analyticsEventTypeDefinitions);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1598426u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while getting events from search service application: {0}", ex.GetType());
					return null;
				}
				List<QueryBuilderAnalyticsEvents> list2 = new List<QueryBuilderAnalyticsEvents>();
				list2.Add(new QueryBuilderAnalyticsEvents("ViewsLifeTimeUniqueUsers"));
				list2.Add(new QueryBuilderAnalyticsEvents("ViewsRecentUniqueUsers"));
				foreach (AnalyticsEventTypeDefinition item in list)
				{
					string recentAnalyticsSearchManagedProperty = AnalyticsEventTypeDefinition.GetRecentAnalyticsSearchManagedProperty(item.EventTypeId);
					if (!string.IsNullOrEmpty(recentAnalyticsSearchManagedProperty))
					{
						list2.Add(new QueryBuilderAnalyticsEvents(recentAnalyticsSearchManagedProperty));
					}
					recentAnalyticsSearchManagedProperty = AnalyticsEventTypeDefinition.GetLifeTimeAnalyticsSearchManagedProperty(item.EventTypeId);
					if (!string.IsNullOrEmpty(recentAnalyticsSearchManagedProperty))
					{
						list2.Add(new QueryBuilderAnalyticsEvents(recentAnalyticsSearchManagedProperty));
					}
				}
				analyticsData = list2.ToArray();
			}
			return analyticsData;
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		try
		{
			if (IsSortableOrCollapsable)
			{
				PopulateCollapsableManagedPropertiesDropDown();
			}
			else if (IsSortable)
			{
				PopulateSortableManagedPropertiesDropDown();
			}
			else if (IsQueryable)
			{
				PopulateQueryableManagedPropertiesDropDown();
			}
			else
			{
				PopulateManagedPropertyControl();
			}
		}
		catch (Exception ex)
		{
			if (IsExceptionRecoverable(ex))
			{
				ULS.SendTraceTag(1869653u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Recoverable exception when trying to get managed properties from search service due to {0}", ex.GetType());
			}
			else
			{
				ULS.SendTraceTag(1869654u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "could not get managed properties from search service due to {0}. Stacktrace: {1}", ex.GetType(), ex.StackTrace);
			}
		}
	}

	private void PopulateManagedPropertyControl()
	{
		Items.Clear();
		Items.Add(new ListItem(string.Empty, string.Empty));
		IEnumerable<ManagedPropertyInfo> enumerable = Context.Items["AllManagedProperties"] as IEnumerable<ManagedPropertyInfo>;
		if (enumerable == null)
		{
			enumerable = GetManagedProperties(2000);
			Context.Items["AllManagedProperties"] = enumerable;
		}
		if (enumerable == null)
		{
			return;
		}
		foreach (ManagedPropertyInfo item in enumerable)
		{
			Items.Add(new ListItem(item.Name, item.Name));
		}
	}

	internal static bool IsExceptionRecoverable(Exception ex)
	{
		if (!(ex is SearchServiceNotFoundException) && !(ex is TimeoutException) && !(ex is SPEndpointAddressNotFoundException))
		{
			return ex is EndpointNotFoundException;
		}
		return true;
	}

	private void PopulateCollapsableManagedPropertiesDropDown()
	{
		Items.Clear();
		Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.QueryBuilder_DoNotCollapse), StringResourceManager.GetString(LocStringId.QueryBuilder_DoNotCollapse)));
		List<ManagedPropertyInfo> managedProperties = GetManagedProperties();
		if (managedProperties != null)
		{
			managedProperties.Where((ManagedPropertyInfo mp) => !ManagedPropertiesToIgnoreForCollapsing.Contains(mp.Name.ToLowerInvariant()));
			PopulateListBasedOnPredicate(managedProperties, (ManagedPropertyInfo p) => p.Refinable || p.Sortable);
			Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.QueryBuilder_ShowRefinersOnly), StringResourceManager.GetString(LocStringId.QueryBuilder_ShowRefinersOnly)));
		}
	}

	private void PopulateQueryableManagedPropertiesDropDown()
	{
		Items.Clear();
		IEnumerable<ManagedPropertyInfo> managedProperties = GetManagedProperties(2000);
		if (managedProperties != null)
		{
			PopulateListBasedOnPredicate(managedProperties, (ManagedPropertyInfo p) => p.Queryable);
		}
	}

	private void PopulateListBasedOnPredicate(IEnumerable<ManagedPropertyInfo> managedProperties, Predicate<ManagedPropertyInfo> filter)
	{
		foreach (ManagedPropertyInfo item in managedProperties.Where((ManagedPropertyInfo managedProperty) => filter(managedProperty)))
		{
			Items.Add(new ListItem(item.Name, item.Name));
		}
	}

	private List<ManagedPropertyInfo> GetManagedProperties()
	{
		SearchServiceApplicationProxy searchApplicationProxy = GetSearchApplicationProxy();
		if ((SPPersistedObject)(object)searchApplicationProxy == (SPPersistedObject)null)
		{
			return null;
		}
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			return null;
		}
		SearchObjectOwner owner = new SearchObjectOwner(SearchObjectLevel.SPSite, SPContext.Current.Site.RootWeb);
		return new List<ManagedPropertyInfo>(searchApplicationProxy.QueryManagedProperties(null, int.MaxValue, null, forward: true, 0, useFilterOnAliases: false, owner));
	}

	private static IEnumerable<ManagedPropertyInfo> GetManagedProperties(int limit)
	{
		ULS.SendTraceTag(4793099u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Fetching managed properties for managed property control.");
		IEnumerable<ManagedPropertyInfo> allManagedProperties = SearchUtilities.GetAllManagedProperties((bool?)true, (bool?)null);
		int num = allManagedProperties.Count();
		if (num < limit)
		{
			ULS.SendTraceTag(5248904u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Returning {0} managed properties from the SPSite level", new object[1] { num }));
			return allManagedProperties;
		}
		ULS.SendTraceTag(5248905u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Number of managed properties at the SPSite level is higher than limit. Limit: {0}. Got: {1}.", new object[2] { limit, num }));
		allManagedProperties = SearchUtilities.GetAllManagedProperties((SPSite)null, (bool?)true, (bool?)null, (bool?)true);
		num = allManagedProperties.Count();
		if (num < limit)
		{
			ULS.SendTraceTag(5248906u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Returning {0} managed properties from the SSA level", new object[1] { num }));
			return allManagedProperties;
		}
		ULS.SendTraceTag(5248907u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Number of managed properties at the SSA level is higher than limit. Limit: {0}. Got: {1}. Returning MPs with PID < 1000 || > 1000000000 (all OOB properties).", new object[2] { limit, num }));
		return allManagedProperties.Where((ManagedPropertyInfo mp) => mp.Pid < 1000 || mp.Pid > 1000000000);
	}

	private void PopulateSortableManagedPropertiesDropDown()
	{
		Items.Clear();
		string text = StringResourceManager.GetString(LocStringId.QueryBuilder_Default_Select);
		Items.Add(new ListItem(text, text));
		Items.Add(new ListItem("Rank", "Rank"));
		IEnumerable<ManagedPropertyInfo> allManagedProperties = SearchUtilities.GetAllManagedProperties((bool?)null, (bool?)true);
		if (allManagedProperties == null)
		{
			return;
		}
		foreach (ManagedPropertyInfo item in allManagedProperties)
		{
			Items.Add(new ListItem(item.Name, item.Name));
		}
	}

	internal static SearchServiceApplicationProxy GetSearchApplicationProxy()
	{
		if ((SPPersistedObject)(object)searchAppProxy != (SPPersistedObject)null)
		{
			return searchAppProxy;
		}
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			return null;
		}
		SPSite site = SPContext.Current.Site;
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(site);
			if (context != (SPServiceContext)null)
			{
				searchAppProxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) as SearchServiceApplicationProxy;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1110613u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Exception while getting search service application proxy: {0}", ex.GetType());
		}
		return searchAppProxy;
	}
}
