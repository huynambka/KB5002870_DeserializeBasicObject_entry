using System;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing;

public sealed class SearchTokenExpansionContext : IDisposable
{
	public const string TokenExpansionListIdName = "ListId";

	public const string TokenExpansionListItemIdName = "ListItemId";

	public const string TokenExpansionTermIdName = "TermId";

	public const string TokenExpansionTermSetIdName = "TermSetId";

	public const string TokenExpansionTermStoreIdName = "TermStoreId";

	private readonly Guid listId = Guid.Empty;

	private readonly int listItemId;

	private string url;

	private readonly Guid termId;

	private readonly Guid termSetId;

	private readonly Guid termStoreId;

	private Guid siteId = Guid.Empty;

	private Guid webId = Guid.Empty;

	private SPList list;

	private SPListItem listItem;

	private Term term;

	private SPTimeZone timeZone;

	private SPContext context;

	private bool contextDisposeNeeded;

	private bool contextInitialized;

	public string Url
	{
		get
		{
			return url;
		}
		private set
		{
			url = value;
		}
	}

	public SPList List
	{
		get
		{
			if (list == null && listId != Guid.Empty && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Lists != null)
			{
				list = SPContext.Current.Web.Lists[listId];
			}
			return list;
		}
		private set
		{
			list = value;
		}
	}

	public SPListItem ListItem
	{
		get
		{
			if (listItem == null)
			{
				if (SPContext.Current != null && SPContext.Current.ListItem != null)
				{
					listItem = SPContext.Current.ListItem;
				}
				else if (listItemId > 0 && List != null)
				{
					listItem = List.GetItemById(listItemId);
				}
			}
			return listItem;
		}
		private set
		{
			listItem = value;
		}
	}

	public Term Term
	{
		get
		{
			if (term == null && termId != Guid.Empty && termSetId != Guid.Empty && termStoreId != Guid.Empty && TaxonomyNavigationContext.Current != null)
			{
				term = TaxonomyNavigationContext.Current.GetReaderElevatedNavigationTermIfAuthorized(termStoreId, termSetId, termId);
				if (term == null)
				{
					term = TaxonomyContext.GetTerm(termStoreId, termSetId, termId);
				}
			}
			return term;
		}
		private set
		{
			term = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return siteId;
		}
		private set
		{
			siteId = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return webId;
		}
		private set
		{
			webId = value;
		}
	}

	public static SearchTokenExpansionContext Current
	{
		get
		{
			SearchTokenExpansionContext searchTokenExpansionContext = new SearchTokenExpansionContext();
			if (SPContext.Current != null)
			{
				searchTokenExpansionContext.List = SPContext.Current.List;
			}
			if (SPContext.Current != null && SPContext.Current.List != null)
			{
				searchTokenExpansionContext.ListItem = SPContext.Current.ListItem;
			}
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				searchTokenExpansionContext.Url = HttpContext.Current.Request.RawUrl;
			}
			if (TaxonomyNavigationContext.Current != null)
			{
				searchTokenExpansionContext.Term = TaxonomyNavigationContext.Current.GetReaderElevatedNavigationTermIfAuthorized();
			}
			return searchTokenExpansionContext;
		}
	}

	internal SPTimeZone TimeZone
	{
		get
		{
			return timeZone;
		}
		private set
		{
			timeZone = value;
		}
	}

	private SearchTokenExpansionContext()
	{
	}

	public SearchTokenExpansionContext(Guid listId, int listItemId, string url, Guid termId, Guid termSetId, Guid termStoreId, int timeZoneId = -1)
	{
		this.listId = listId;
		this.listItemId = listItemId;
		this.url = url;
		this.termId = termId;
		this.termSetId = termSetId;
		this.termStoreId = termStoreId;
		timeZone = TimeZoneManager.LookupTimeZone(timeZoneId);
	}

	public static SearchTokenExpansionContext GetContextFromQueryProperties(QueryProperties properties)
	{
		Guid result = Guid.Empty;
		int result2 = 0;
		Guid result3 = Guid.Empty;
		Guid result4 = Guid.Empty;
		Guid result5 = Guid.Empty;
		Guid empty = Guid.Empty;
		Guid empty2 = Guid.Empty;
		if (!properties.ContainsKey("ListId") && !properties.ContainsKey("ListItemId") && !properties.ContainsKey("TermId") && !properties.ContainsKey("TermSetId") && !properties.ContainsKey("TermStoreId"))
		{
			SearchTokenExpansionContext current = Current;
			current.SiteId = properties.SiteId;
			current.WebId = properties.WebId;
			return current;
		}
		if (properties.ContainsKey("ListId") && properties["ListId"] != null && !Guid.TryParse(properties["ListId"].ToString(), out result))
		{
			result = Guid.Empty;
		}
		if (properties.ContainsKey("ListItemId") && properties["ListItemId"] != null && !int.TryParse(properties["ListItemId"].ToString(), out result2))
		{
			result2 = 0;
		}
		if (properties.ContainsKey("TermId") && properties["TermId"] != null && !Guid.TryParse(properties["TermId"].ToString(), out result3))
		{
			result3 = Guid.Empty;
		}
		if (properties.ContainsKey("TermSetId") && properties["TermSetId"] != null && !Guid.TryParse(properties["TermSetId"].ToString(), out result4))
		{
			result4 = Guid.Empty;
		}
		if (properties.ContainsKey("TermStoreId") && properties["TermStoreId"] != null && !Guid.TryParse(properties["TermStoreId"].ToString(), out result5))
		{
			result5 = Guid.Empty;
		}
		empty = properties.WebId;
		empty2 = properties.SiteId;
		SearchTokenExpansionContext searchTokenExpansionContext = new SearchTokenExpansionContext(result, result2, properties.ResultsUrl, result3, result4, result5, properties.TimeZoneID);
		searchTokenExpansionContext.WebId = empty;
		searchTokenExpansionContext.SiteId = empty2;
		return searchTokenExpansionContext;
	}

	public void Dispose()
	{
		Dispose(userRequested: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool userRequested)
	{
		if (context != null && contextDisposeNeeded)
		{
			if (context.Site != null)
			{
				context.Site.Dispose();
			}
			if (context.Web != null)
			{
				context.Web.Dispose();
			}
			context = null;
		}
	}

	public SPContext GetSPContext()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		if (!SPKillSwitch.IsActivated(SearchTokenExpansion.SPContextFallbackKillSwitch, "1/12/2017", "SPContextFallbackKillSwitch"))
		{
			if (!contextInitialized)
			{
				contextInitialized = true;
				if (SPContext.IsCurrentContextInitialized && SPContext.Current != null)
				{
					context = SPContext.Current;
				}
				else if (context == null && siteId != Guid.Empty && webId != Guid.Empty)
				{
					try
					{
						contextDisposeNeeded = true;
						SPSite val = new SPSite(siteId);
						SPWeb val2 = val.OpenWeb(webId);
						context = SPContext.GetContext(val2);
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (ThreadAbortException)
					{
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(21348757u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "Exception while creating an SPContext object, Some token expansion will probably fail: {0}", ex3.GetType());
					}
				}
				else
				{
					ULS.SendTraceTag(21108383u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "Unable to get an SPContext object. Some token expansions will probably fail.");
				}
			}
			return context;
		}
		return SPContext.Current;
	}
}
