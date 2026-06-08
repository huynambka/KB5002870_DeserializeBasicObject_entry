using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LinguisticComponentsStatusProperties
{
	private const string LogPrefix = "LinguisticComponentsStatusProperties: ";

	private const string PropertyName = "Microsoft.LinguisticComponentsStatus";

	private const string PropertyDescription = "Properties for the activation status of linguistic components";

	private readonly SearchServiceApplication _searchApp;

	private bool _thesaurusEnabled = true;

	private bool _stemmingEnabled = true;

	private bool _querySpellingEnabled = true;

	private bool _entityExtractionEnabled = true;

	internal bool FailedToRetrieve { get; set; }

	public bool ThesaurusEnabled
	{
		get
		{
			return _thesaurusEnabled;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "LinguisticComponentsStatus", "ThesaurusEnabled", _thesaurusEnabled.ToString(), value.ToString());
			_thesaurusEnabled = value;
		}
	}

	public bool StemmingEnabled
	{
		get
		{
			return _stemmingEnabled;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "LinguisticComponentsStatus", "StemmingEnabled", _stemmingEnabled.ToString(), value.ToString());
			_stemmingEnabled = value;
		}
	}

	public bool QuerySpellingEnabled
	{
		get
		{
			return _querySpellingEnabled;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "LinguisticComponentsStatus", "QuerySpellingEnabled", _querySpellingEnabled.ToString(), value.ToString());
			_querySpellingEnabled = value;
		}
	}

	public bool EntityExtractionEnabled
	{
		get
		{
			return _entityExtractionEnabled;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "LinguisticComponentsStatus", "EntityExtractionEnabled", _entityExtractionEnabled.ToString(), value.ToString());
			_entityExtractionEnabled = value;
		}
	}

	public LinguisticComponentsStatusProperties(SearchServiceApplication searchServiceApplication)
	{
		_searchApp = searchServiceApplication;
		IDictionary<string, string> dictionary = NlpPropertySet.GetProperties(_searchApp, "Microsoft.LinguisticComponentsStatus");
		ULS.SendTraceTag(2101657u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "LinguisticComponentsStatusProperties: " + string.Format(CultureInfo.InvariantCulture, "Got properties: `{0}'", new object[1] { dictionary }));
		if (dictionary == null)
		{
			FailedToRetrieve = true;
			dictionary = new Dictionary<string, string>();
		}
		try
		{
			_thesaurusEnabled = Convert.ToBoolean(dictionary["thesaurusEnabled"], CultureInfo.InvariantCulture);
			_stemmingEnabled = Convert.ToBoolean(dictionary["stemmingEnabled"], CultureInfo.InvariantCulture);
			_querySpellingEnabled = Convert.ToBoolean(dictionary["querySpellingEnabled"], CultureInfo.InvariantCulture);
			_entityExtractionEnabled = Convert.ToBoolean(dictionary["entityExtractionEnabled"], CultureInfo.InvariantCulture);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2101658u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinguisticComponentsStatusProperties: " + string.Format(CultureInfo.InvariantCulture, "Failed to fetch properties: {0}; will use defaults: {1}", new object[2] { ex, dictionary }));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "LinguisticComponentsStatus(ThesaurusEnabled={0}, StemmingEnabled = {1}, QuerySpellingEnabled={2}, EntityExtractionEnabled={3})", ThesaurusEnabled, StemmingEnabled, QuerySpellingEnabled, EntityExtractionEnabled);
	}

	public void UpdateProperties(bool throwOnError = false, bool persistToDb = false)
	{
		_searchApp.EnsureAdminWriteAccess();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("thesaurusEnabled", ThesaurusEnabled.ToString(CultureInfo.InvariantCulture));
		dictionary.Add("stemmingEnabled", StemmingEnabled.ToString(CultureInfo.InvariantCulture));
		dictionary.Add("querySpellingEnabled", QuerySpellingEnabled.ToString(CultureInfo.InvariantCulture));
		dictionary.Add("entityExtractionEnabled", EntityExtractionEnabled.ToString(CultureInfo.InvariantCulture));
		Dictionary<string, string> newProperties = dictionary;
		ULS.SendTraceTag(2101659u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "LinguisticComponentsStatusProperties: Updating properties: " + this);
		NlpPropertySet.UpdateProperties(_searchApp, newProperties, "Microsoft.LinguisticComponentsStatus", "Properties for the activation status of linguistic components", throwOnError);
		if (persistToDb)
		{
			_searchApp.SaveLingComponentsStatusProperties(this);
		}
		else
		{
			_searchApp.SetLingComponentsStatusPropertiesNeedUpdate();
		}
	}
}
