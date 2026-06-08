using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RecommendationsProperties
{
	private const string LogPrefix = "RecommendationsProperties: ";

	private const string PropertyName = "Microsoft.RecommendationsProperties";

	private const string PropertyDescription = "Properties for the status of recommendations settings";

	private readonly SearchServiceApplication _searchApp;

	private bool _securityTrimmingEnabled = true;

	internal bool FailedToRetrieve;

	public bool SecurityTrimmingEnabled
	{
		get
		{
			return _securityTrimmingEnabled;
		}
		set
		{
			_securityTrimmingEnabled = value;
		}
	}

	public RecommendationsProperties(SearchServiceApplication searchServiceApplication)
	{
		_searchApp = searchServiceApplication;
		IDictionary<string, string> dictionary = NlpPropertySet.GetProperties(_searchApp, "Microsoft.RecommendationsProperties");
		ULS.SendTraceTag(2214096u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RecommendationsProperties: " + string.Format(CultureInfo.InvariantCulture, "Got properties"));
		if (dictionary == null)
		{
			FailedToRetrieve = true;
			dictionary = new Dictionary<string, string>();
		}
		try
		{
			_securityTrimmingEnabled = Convert.ToBoolean(dictionary["securityTrimmingEnabled"], CultureInfo.InvariantCulture);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2214097u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RecommendationsProperties: " + string.Format(CultureInfo.InvariantCulture, "Failed to fetch properties: {0}; will use defaults", new object[2]
			{
				Logs.ExceptionInfo(ex),
				dictionary
			}));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "RecommendationsProperties(SecurityTrimmingEnabled={0})", new object[1] { _securityTrimmingEnabled });
	}

	public void UpdateProperties(bool throwOnError = false, bool persistToDb = false)
	{
		_searchApp.EnsureAdminWriteAccess();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("securityTrimmingEnabled", SecurityTrimmingEnabled.ToString(CultureInfo.InvariantCulture));
		Dictionary<string, string> newProperties = dictionary;
		ULS.SendTraceTag(2214098u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "RecommendationsProperties: Updating properties: " + this);
		NlpPropertySet.UpdateProperties(_searchApp, newProperties, "Microsoft.RecommendationsProperties", "Properties for the status of recommendations settings", throwOnError);
		if (!persistToDb)
		{
			_searchApp.SetRecommendationsPropertiesNeedUpdate();
		}
		else
		{
			SearchAdminUtils.SetBoolProperty(_searchApp, "RecsSecurityTrimmingEnabled", SecurityTrimmingEnabled);
		}
		ULS.SendTraceTag(2214099u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "RecommendationSettings: SecurityTrimmingEnabled is now {0}", SecurityTrimmingEnabled);
	}
}
