using System;
using System.Configuration;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Keywords;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class AdminOMHelperBase : IDisposable
{
	protected KeywordContext _kwdContext;

	protected SearchSettingGroup _searchSettingsGroup;

	protected string _lastError;

	protected int _numericErrorCode;

	private SPServiceContext _serviceContext;

	internal string LastError => _lastError;

	internal int NumericErrorCode => _numericErrorCode;

	private FASTAdminProxy FastAdminProxy
	{
		get
		{
			ULS.SendTraceTag(1684813624u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Attempting to get FAST Admin Proxy");
			SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy((_serviceContext == (SPServiceContext)null) ? SPServiceContext.Current : _serviceContext);
			if (searchServiceApplicationProxy.FASTAdminProxy == null)
			{
				throw new ConfigurationErrorsException(StringResourceManager.GetString(LocStringId.FSAdmin_InValid_Configuration_Error_Message));
			}
			return searchServiceApplicationProxy.FASTAdminProxy;
		}
	}

	internal AdminOMHelperBase()
	{
	}

	internal AdminOMHelperBase(string siteID)
		: this()
	{
		ULS.SendTraceTag(1684813618u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Retrieving Keyword Context");
		_kwdContext = FastAdminProxy.KeywordContext;
		ULS.SendTraceTag(1684813619u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Retrived Keyword Context");
		SearchSettingGroupCollection searchSettingGroups = _kwdContext.SearchSettingGroups;
		_searchSettingsGroup = ((!searchSettingGroups.ContainsSearchSettingGroup(siteID)) ? searchSettingGroups.AddSearchSettingGroup(siteID) : searchSettingGroups.GetSearchSettingGroup(siteID));
		ULS.SendTraceTag(1684813620u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Retrived Search Setting Group");
	}

	internal AdminOMHelperBase(string SiteID, SPServiceContext ServiceContext)
	{
		_serviceContext = ServiceContext;
		ULS.SendTraceTag(1684813621u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Retrieving Keyword Context");
		_kwdContext = FastAdminProxy.KeywordContext;
		ULS.SendTraceTag(1684813622u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Retrived Keyword Context");
		SearchSettingGroupCollection searchSettingGroups = _kwdContext.SearchSettingGroups;
		_searchSettingsGroup = ((!searchSettingGroups.ContainsSearchSettingGroup(SiteID)) ? searchSettingGroups.AddSearchSettingGroup(SiteID) : searchSettingGroups.GetSearchSettingGroup(SiteID));
		ULS.SendTraceTag(1684813623u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Retrived Search Setting Group");
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
	}
}
