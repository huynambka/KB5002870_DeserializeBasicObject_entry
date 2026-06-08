using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryManager : List<LocationList>
{
	private int _maxtime = 60000;

	private string _query = string.Empty;

	private bool _firstGetResult;

	private bool _DeliverNoDup;

	private bool _needHighConfidenceResults;

	private bool _needSpecialTerms;

	private ArrayList _activeLocations = new ArrayList();

	private StringCollection _definedVariables = new StringCollection();

	private Hashtable _definedValues = new Hashtable();

	private Hashtable _systemValues = new Hashtable();

	internal TraceManager TraceLog = new TraceManager();

	public string UserQuery
	{
		get
		{
			return _query;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_NullArgument, CultureInfo.InvariantCulture), new object[1] { "UserQuery" }));
			}
			if (_query != value)
			{
				queryManagerInit();
				_query = value;
				_systemValues["userQuery"] = value;
			}
		}
	}

	public int Timeout
	{
		get
		{
			return _maxtime;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Federation_Boundary, CultureInfo.InvariantCulture), new object[2] { "Timeout", 1 }));
			}
			_maxtime = value;
		}
	}

	public string DefaultFASTSearchSort { get; set; }

	public bool TrimDuplicates
	{
		get
		{
			return _DeliverNoDup;
		}
		set
		{
			_DeliverNoDup = value;
		}
	}

	internal bool NeedHighConfidenceResults
	{
		get
		{
			return _needHighConfidenceResults;
		}
		set
		{
			_needHighConfidenceResults = value;
		}
	}

	internal bool NeedSpecialTerms
	{
		get
		{
			return _needSpecialTerms;
		}
		set
		{
			_needSpecialTerms = value;
		}
	}

	public QueryManager()
	{
		queryManagerInit();
	}

	private void queryManagerInit()
	{
		_activeLocations = new ArrayList();
		_definedValues = new Hashtable();
		_definedVariables = new StringCollection();
		_firstGetResult = true;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				LocationList current = enumerator.Current;
				foreach (Location item in current)
				{
					item._request = null;
					item._result = null;
					item._resultUsed = false;
				}
			}
		}
		ULS.SendTraceTag(1684828212u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QDRA init");
	}

	public bool IsTriggered(LocationList locationList)
	{
		bool result = false;
		if (locationList == null)
		{
			return false;
		}
		foreach (Location location in locationList)
		{
			if (location == null)
			{
				continue;
			}
			if (location.Config == null)
			{
				ULS.SendTraceTag(1684828213u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "IsTriggered: Location list contains location with null configuration!");
				throw new ArgumentNullException("location.Config");
			}
			if (location.Timeout == 0)
			{
				location.Timeout = Timeout;
			}
			try
			{
				if (findVariables(location) && mapquery(location))
				{
					if (!_activeLocations.Contains(location))
					{
						_activeLocations.Add(location);
					}
					ULS.SendTraceTag(1684828214u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Location {0} triggered", location.Config.InternalName);
					result = true;
				}
				else
				{
					ULS.SendTraceTag(1684828215u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Location {0} NOT triggered!", location.Config.InternalName);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684828216u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while checking location {0}: {1}", location.Config.InternalName, ex.GetType());
			}
		}
		return result;
	}

	public XmlDocument GetResults()
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				LocationList current = enumerator.Current;
				if (current != null)
				{
					return GetResults(current);
				}
			}
		}
		return null;
	}

	public XmlDocument GetResults(LocationList locationList)
	{
		return GetResults(locationList, locationList.ItemsPerPage, locationList.StartItem);
	}

	internal XmlDocument GetResults(LocationList locationList, int count)
	{
		return GetResults(locationList, count, locationList.StartItem);
	}

	internal XmlDocument GetResults(LocationList locationList, int count, int start)
	{
		if (locationList == null || locationList.Count == 0)
		{
			return null;
		}
		_ = DateTime.Now;
		if (!IsTriggered(locationList))
		{
			return null;
		}
		SendRequest(locationList, count);
		XmlDocument result = locationList.AggregateResults(this, count, start);
		foreach (Location location in locationList)
		{
			if (location.Config.Type == LocationType.LocalSharepoint)
			{
				TraceLog.Report(null, "Location: " + location.Config.InternalName + " WCF Time:", new TimeSpan(0, 0, 0, 0, location.SharepointWCFTime), location.CompletedTime, TraceType.Information);
				TraceLog.Report(null, "Location: " + location.Config.InternalName + " QP Time:", new TimeSpan(0, 0, 0, 0, location.SharepointQueryProcessingTime), location.CompletedTime, TraceType.Information);
				TraceLog.Report(null, "Location: " + location.Config.InternalName + " Database Time:", new TimeSpan(0, 0, 0, 0, location.SharepointDatabaseTime), location.CompletedTime, TraceType.Information);
			}
		}
		return result;
	}

	public void SendRequest(LocationList locationList, int count)
	{
		if (!_firstGetResult)
		{
			return;
		}
		_firstGetResult = false;
		foreach (Location activeLocation in _activeLocations)
		{
			if (activeLocation.LocationRuntime.SupportsAsync)
			{
				try
				{
					activeLocation.SendAsyncRequest(null);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1684828217u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while making async request on location {0}: {1}", activeLocation.Config.InternalName, ex.GetType());
				}
			}
		}
		foreach (Location activeLocation2 in _activeLocations)
		{
			if (!activeLocation2.LocationRuntime.SupportsAsync)
			{
				try
				{
					activeLocation2.GetResults(this);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1684828464u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while making synchronous request on location {0}: {1}", activeLocation2.Config.InternalName, ex2.GetType());
				}
			}
		}
	}

	internal string listVariables()
	{
		string text = string.Empty;
		StringEnumerator enumerator = _definedVariables.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				text = text + current + ":";
				StringEnumerator enumerator2 = ((StringCollection)_definedValues[current]).GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current2 = enumerator2.Current;
						text = text + " " + current2;
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				text += "\n";
			}
			return text;
		}
		finally
		{
			if (enumerator is IDisposable disposable2)
			{
				disposable2.Dispose();
			}
		}
	}

	private bool findVariables(Location location)
	{
		if (_definedVariables.Count == 0)
		{
			_definedVariables.Add("searchTerms");
			_definedValues["searchTerms"] = new StringCollection();
			((StringCollection)_definedValues["searchTerms"]).Add(UserQuery);
		}
		if (location.pattern == null)
		{
			return true;
		}
		location.pattern.Match((location.UserQuery == null) ? UserQuery : location.UserQuery);
		if (location.pattern.MatchVariables == null)
		{
			return true;
		}
		StringEnumerator enumerator = location.pattern.MatchVariables.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				_definedVariables.Add(current);
				StringCollection stringCollection = location.pattern.MatchValues(current);
				if (_definedValues[current] == null)
				{
					_definedValues[current] = new StringCollection();
				}
				if (stringCollection == null)
				{
					continue;
				}
				StringEnumerator enumerator2 = stringCollection.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current2 = enumerator2.Current;
						((StringCollection)_definedValues[current]).Add(current2);
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable2)
			{
				disposable2.Dispose();
			}
		}
		if (location.pattern.MatchValues(Pattern.DidMatch) == null)
		{
			return false;
		}
		return true;
	}

	private bool mapquery(Location location)
	{
		location.ConstrainedQuery = location.MapToStoreProperties((location.UserQuery == null) ? UserQuery : location.UserQuery);
		if (!string.IsNullOrEmpty(location.SupplementaryQueries))
		{
			if (string.IsNullOrEmpty(location.ConstrainedQuery))
			{
				location.ConstrainedQuery = location.ConstrainedQuery + " " + location.SupplementaryQueries;
			}
			else if (location.ConstrainedQuery.IndexOf(location.SupplementaryQueries.Trim(), StringComparison.Ordinal) == -1)
			{
				location.ConstrainedQuery = location.ConstrainedQuery + " " + location.SupplementaryQueries;
			}
			else
			{
				ULS.SendTraceTag(1684828465u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring SupplementaryQueries '{0}' because query string '{1}' already contains it.", "<PII location.SupplementaryQueries>", "<PII location.ConstrainedQuery>");
			}
		}
		if (!string.IsNullOrEmpty(location.Config.QueryRestriction) && location.LocationRuntime is SharePointSearchRuntime sharePointSearchRuntime)
		{
			if (string.IsNullOrEmpty(sharePointSearchRuntime.HiddenConstraints))
			{
				sharePointSearchRuntime.HiddenConstraints = location.Config.QueryRestriction;
			}
			else if (sharePointSearchRuntime.HiddenConstraints.IndexOf(location.Config.QueryRestriction.Trim(), StringComparison.Ordinal) == -1)
			{
				sharePointSearchRuntime.HiddenConstraints = sharePointSearchRuntime.HiddenConstraints + " " + location.Config.QueryRestriction;
			}
			else
			{
				ULS.SendTraceTag(1684828466u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Ignoring QueryRestriction '{0}' because hidden constraint string '{1}' already contains it.", location.Config.QueryRestriction, "<PII location.ConstrainedQuery>");
			}
		}
		location.MappedQueryTemplateUrl = rewritequery(location.Config.ConnectionUrlTemplate, location);
		location.MoreResultsLink = rewritequery(location.Config.MoreLinkTemplate, location);
		if (!string.IsNullOrEmpty(location.MappedQueryTemplateUrl))
		{
			return true;
		}
		return false;
	}

	private string rewritequery(string queryTemplate, Location location)
	{
		if (queryTemplate == null)
		{
			return null;
		}
		int adjo = 0;
		string text = rewrite(queryTemplate, ref adjo, location);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return text;
	}

	private string rewrite(string template, ref int adjo, Location location)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int adjo2 = 0;
		bool flag = false;
		int i;
		for (i = 0; i < template.Length && template[i] != '}'; i++)
		{
			if (template[i] == '{')
			{
				string value;
				if (template[i + 1] == '?')
				{
					value = rewrite(template.Substring(i + 2), ref adjo2, location);
					i += 1 + adjo2;
					stringBuilder.Append(value);
					break;
				}
				value = replacevar(template.Substring(i + 1), ref adjo2, location);
				i += adjo2;
				if (value == null)
				{
					flag = true;
				}
				else
				{
					stringBuilder.Append(value);
				}
			}
			else
			{
				stringBuilder.Append(template[i]);
			}
		}
		adjo = i + 1;
		if (flag)
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	private string replacevar(string template, ref int adjo, Location location)
	{
		int num = template.IndexOf('}');
		adjo = num + 1;
		string text;
		bool flag;
		if (template[num - 1] == '?')
		{
			text = template.Substring(0, num - 1);
			flag = true;
		}
		else
		{
			text = template.Substring(0, num);
			flag = false;
		}
		switch (text)
		{
		case "searchTerms":
			return location.LocationRuntime.EncodeForLocationQueryFormat((location.ConstrainedQuery == null) ? "" : location.ConstrainedQuery);
		case "startIndex":
			return string.Concat(location.StartItem);
		case "startItem":
			return string.Concat(location.StartItem);
		case "startPage":
			return string.Concat(location.StartItem / location.ItemsPerPage);
		case "count":
			return string.Concat(location.ItemsPerPage);
		case "itemsPerPage":
			return string.Concat(location.ItemsPerPage);
		case "language":
			if (location.RequestedLanguage != null)
			{
				return location.RequestedLanguage.IetfLanguageTag;
			}
			return CultureInfo.CurrentCulture.IetfLanguageTag;
		case "inputEncoding":
			return "utf-8";
		case "outputEncoding":
			return "utf-8";
		default:
		{
			if (_systemValues[text] != null)
			{
				return location.LocationRuntime.EncodeForLocationQueryFormat((string)_systemValues[text]);
			}
			if (_definedValues[text] == null || ((StringCollection)_definedValues[text]).Count == 0)
			{
				if (flag)
				{
					return string.Empty;
				}
				return null;
			}
			StringEnumerator enumerator = ((StringCollection)_definedValues[text]).GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (!string.IsNullOrEmpty(current))
					{
						return location.LocationRuntime.EncodeForLocationQueryFormat(current);
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			return string.Empty;
		}
		}
	}

	internal void RequestCompleted(XmlDocument xmlDoc)
	{
	}
}
