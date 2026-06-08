using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QuerySpellingCorrectionProperties
{
	private const string LogPrefix = "QuerySpellingCorrectionProperties: ";

	private const string PropertyName = "Microsoft.QuerySpellingCorrectionProperties";

	private const string PropertyDescription = "Properties for the query spelling correction configuration";

	private readonly SearchServiceApplication _searchApp;

	private bool _contentAlignmentEnabled = true;

	private int _maxDictionarySize = 100000;

	private TimeSpan _maxProcessingTime = new TimeSpan(6, 0, 0);

	private bool _diacriticsInSuggestionsEnabled = true;

	private int _termFrequencyThreshold = 1000;

	private bool _securityTrimmingEnabled;

	private SpellingDictionaryType _spellingDictionary;

	internal bool FailedToRetrieve { get; set; }

	public bool ContentAlignmentEnabled
	{
		get
		{
			return _contentAlignmentEnabled;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "QuerySpellingCorrection", "ContentAlignmentEnabled", _contentAlignmentEnabled.ToString(), value.ToString());
			_contentAlignmentEnabled = value;
		}
	}

	public int MaxDictionarySize
	{
		get
		{
			return _maxDictionarySize;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "QuerySpellingCorrection", "MaxDictionarySize", _maxDictionarySize.ToString(), value.ToString());
			_maxDictionarySize = value;
		}
	}

	public TimeSpan MaxProcessingTime
	{
		get
		{
			return _maxProcessingTime;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "QuerySpellingCorrection", "MaxProcessingTime", _maxProcessingTime.ToString(), value.ToString());
			_maxProcessingTime = value;
		}
	}

	public bool DiacriticsInSuggestionsEnabled
	{
		get
		{
			return _diacriticsInSuggestionsEnabled;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "QuerySpellingCorrection", "DiacriticsInSuggestionsEnabled", _diacriticsInSuggestionsEnabled.ToString(), value.ToString());
			_diacriticsInSuggestionsEnabled = value;
		}
	}

	public int TermFrequencyThreshold
	{
		get
		{
			return _termFrequencyThreshold;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "QuerySpellingCorrection", "TermFrequencyThreshold", _termFrequencyThreshold.ToString(), value.ToString());
			_termFrequencyThreshold = value;
		}
	}

	public bool SecurityTrimmingEnabled
	{
		get
		{
			return _securityTrimmingEnabled;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "QuerySpellingCorrection", "SecurityTrimmingEnabled", _securityTrimmingEnabled.ToString(), value.ToString());
			_securityTrimmingEnabled = value;
		}
	}

	public SpellingDictionaryType SpellingDictionary
	{
		get
		{
			return _spellingDictionary;
		}
		set
		{
			ULSEvent.eventLinguisticsPropertyChanged.Send(ULS.LogSourceName, "QuerySpellingCorrection", "SpellingDictionary", _spellingDictionary.ToString(), value.ToString());
			_spellingDictionary = value;
		}
	}

	public QuerySpellingCorrectionProperties(SearchServiceApplication searchServiceApplication)
	{
		_searchApp = searchServiceApplication;
		IDictionary<string, string> dictionary = NlpPropertySet.GetProperties(_searchApp, "Microsoft.QuerySpellingCorrectionProperties");
		ULS.SendTraceTag(1626192u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "QuerySpellingCorrectionProperties: " + string.Format(CultureInfo.InvariantCulture, "Got properties: `{0}'", new object[1] { dictionary }));
		if (dictionary == null)
		{
			FailedToRetrieve = true;
			dictionary = new Dictionary<string, string>();
		}
		try
		{
			_contentAlignmentEnabled = Convert.ToBoolean(dictionary["contentAlignmentEnabled"], CultureInfo.InvariantCulture);
			_maxDictionarySize = Convert.ToInt32(dictionary["maxDictionarySize"], CultureInfo.InvariantCulture);
			_diacriticsInSuggestionsEnabled = Convert.ToBoolean(dictionary["diacriticsInSuggestionsEnabled"], CultureInfo.InvariantCulture);
			_termFrequencyThreshold = Convert.ToInt32(dictionary["termFrequencyThreshold"], CultureInfo.InvariantCulture);
			_securityTrimmingEnabled = Convert.ToBoolean(dictionary["securityTrimmingEnabled"], CultureInfo.InvariantCulture);
			_spellingDictionary = (SpellingDictionaryType)Enum.Parse(typeof(SpellingDictionaryType), dictionary["spellingDictionary"], ignoreCase: true);
			_maxProcessingTime = TimeSpan.Parse(dictionary["maxProcessingTime"], CultureInfo.InvariantCulture);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1626193u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QuerySpellingCorrectionProperties: " + string.Format(CultureInfo.InvariantCulture, "Failed to fetch properties: {0}; will use defaults: {1}", new object[2]
			{
				Logs.ExceptionInfo(ex),
				dictionary
			}));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "QuerySpellingCorrectionProperties(ContentAlignmentEnabled={0}, MaxDictionarySize = {1}, DiacriticsInSuggestionsEnabled={2}, TermFrequencyThreshold={3}, SecurityTrimmingEnabled={4}, SpellcheckDictionary={5}, MaxProcessingTime={6})", ContentAlignmentEnabled, MaxDictionarySize, DiacriticsInSuggestionsEnabled, TermFrequencyThreshold, SecurityTrimmingEnabled, SpellingDictionary, MaxProcessingTime);
	}

	public void UpdateProperties(bool throwOnError = false, bool persistToDb = false)
	{
		_searchApp.EnsureAdminWriteAccess();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("contentAlignmentEnabled", ContentAlignmentEnabled.ToString(CultureInfo.InvariantCulture));
		dictionary.Add("maxDictionarySize", MaxDictionarySize.ToString(CultureInfo.InvariantCulture));
		dictionary.Add("maxProcessingTime", MaxProcessingTime.ToString(string.Empty, CultureInfo.InvariantCulture));
		dictionary.Add("diacriticsInSuggestionsEnabled", DiacriticsInSuggestionsEnabled.ToString(CultureInfo.InvariantCulture));
		dictionary.Add("termFrequencyThreshold", TermFrequencyThreshold.ToString(CultureInfo.InvariantCulture));
		dictionary.Add("securityTrimmingEnabled", SecurityTrimmingEnabled.ToString(CultureInfo.InvariantCulture));
		dictionary.Add("spellingDictionary", SpellingDictionary.ToString(CultureInfo.InvariantCulture));
		Dictionary<string, string> newProperties = dictionary;
		ULS.SendTraceTag(1626194u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "QuerySpellingCorrectionProperties: Updating properties: " + this);
		NlpPropertySet.UpdateProperties(_searchApp, newProperties, "Microsoft.QuerySpellingCorrectionProperties", "Properties for the query spelling correction configuration", throwOnError);
		if (persistToDb)
		{
			_searchApp.SaveQscProperties(this);
		}
		else
		{
			_searchApp.SetQscPropertiesNeedUpdate();
		}
	}
}
