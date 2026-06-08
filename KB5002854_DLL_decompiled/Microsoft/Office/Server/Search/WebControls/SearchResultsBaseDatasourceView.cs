using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SearchResultsBaseDatasourceView : DataSourceView, IXPathNavigator
{
	private SearchResultsBaseDatasource _DataSourceOwner;

	private QueryManager _Qdra;

	private bool _IsTriggeredInitialized;

	private bool _IsTriggered = true;

	private LocationList _LocationList;

	protected SearchResultsBaseDatasource DataSourceOwner => _DataSourceOwner;

	public QueryManager QueryManager
	{
		get
		{
			return _Qdra;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("Qdra");
			}
			_Qdra = value;
		}
	}

	public LocationList LocationList
	{
		get
		{
			return _LocationList;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_NullArgument, CultureInfo.InvariantCulture), new object[1] { "LocationList" }));
			}
			_LocationList = value;
		}
	}

	public virtual bool IsTriggered
	{
		get
		{
			if (!_IsTriggeredInitialized)
			{
				if (DataSourceOwner != null && DataSourceOwner.IsInPopupControlAsyncPostBack)
				{
					_IsTriggered = false;
					return _IsTriggered;
				}
				if (LocationList == null || LocationList.Count <= 0)
				{
					_IsTriggered = false;
					return _IsTriggered;
				}
				if (QueryManager == null)
				{
					ULS.SendTraceTag(1684944228u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Qdra is null. Cannot check the trigger. Returning false.");
					_IsTriggered = false;
					return _IsTriggered;
				}
				if (string.IsNullOrEmpty(QueryManager.UserQuery) && string.IsNullOrEmpty(DataSourceOwner.SupplementalQuery))
				{
					_IsTriggered = false;
					return _IsTriggered;
				}
				_IsTriggered = QueryManager.IsTriggered(LocationList);
				_IsTriggeredInitialized = true;
			}
			return _IsTriggered;
		}
	}

	public virtual string MoreLink
	{
		get
		{
			if (_LocationList != null && _LocationList.Count == 1)
			{
				return _LocationList[0].MoreResultsLink;
			}
			return null;
		}
	}

	public SearchResultsBaseDatasourceView(SearchResultsBaseDatasource dataSourceOwner, string viewName)
		: base(dataSourceOwner, viewName)
	{
		_DataSourceOwner = dataSourceOwner;
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		throw new NotSupportedException();
	}

	public virtual void AddSortOrder(SharePointSearchRuntime runtime)
	{
		if (runtime == null)
		{
			return;
		}
		SearchResultsBaseDatasource dataSourceOwner = DataSourceOwner;
		if (dataSourceOwner == null || runtime.KeywordQueryObject == null)
		{
			return;
		}
		if (dataSourceOwner.SortOrder != null && dataSourceOwner.SortOrder.Count > 0)
		{
			runtime.KeywordQueryObject.SortList.Clear();
			{
				foreach (Sort item in dataSourceOwner.SortOrder)
				{
					runtime.KeywordQueryObject.SortList.Add(item.Property, item.Direction);
				}
				return;
			}
		}
		runtime.KeywordQueryObject.SortList.Clear();
		runtime.KeywordQueryObject.SortList.Add("Rank", SortDirection.Descending);
	}

	internal virtual void AddSortOrder(FASTSearchRuntime runtime)
	{
		if (runtime == null)
		{
			return;
		}
		SearchResultsBaseDatasource dataSourceOwner = DataSourceOwner;
		if (dataSourceOwner == null || runtime.SortList == null)
		{
			return;
		}
		if (dataSourceOwner.SortOrder != null && dataSourceOwner.SortOrder.Count > 0)
		{
			runtime.SortList.Clear();
			{
				foreach (Sort item in dataSourceOwner.SortOrder)
				{
					runtime.SortList.Add(item.Property, item.Direction);
				}
				return;
			}
		}
		runtime.SortList.Clear();
	}

	public abstract void SetPropertiesOnQdra();

	public virtual XPathNavigator GetXPathNavigator(DataSourceSelectArguments selectArguments)
	{
		return null;
	}
}
