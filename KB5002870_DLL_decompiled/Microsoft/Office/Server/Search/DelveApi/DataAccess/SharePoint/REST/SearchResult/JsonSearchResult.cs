using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Tags;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal sealed class JsonSearchResult : SharePointSearchResult
{
	private IEnumerable<SimpleDataRow> resultRows;

	[DataMember(Name = "PrimaryQueryResult")]
	public QueryResult PrimaryQuery { get; set; }

	[DataMember(Name = "Properties")]
	public JsonArrayWrapper<KeyValue> PropertiesWrapper { get; set; }

	[DataMember]
	public int ElapsedTime { get; set; }

	public IEnumerable<KeyValue> Properties => PropertiesWrapper.Array;

	public JsonRelevantResults GetResultsFromPrimaryQuery()
	{
		if (PrimaryQuery == null)
		{
			return null;
		}
		return PrimaryQuery.RelevantResults;
	}

	public override string ToString()
	{
		JsonRelevantResults resultsFromPrimaryQuery = GetResultsFromPrimaryQuery();
		if (resultsFromPrimaryQuery != null)
		{
			SimpleDataTable table = resultsFromPrimaryQuery.Table;
			if (table != null)
			{
				SimpleDataRow[] rows = table.Rows;
				return string.Format(CultureInfo.InvariantCulture, "SearchResult: {0} result(s)", new object[1] { rows.Length });
			}
		}
		return "SearchResult: Nothing";
	}

	public override IList<User> ParsePeople()
	{
		if (!CheckForEmptyResult())
		{
			return null;
		}
		IList<User> list = new List<User>();
		foreach (SimpleDataRow resultRow in resultRows)
		{
			User user = CreateUserFromSearchRow(resultRow.Fields);
			if (user != null)
			{
				list.Add(user);
			}
		}
		return list;
	}

	public override IList<ContentItem> ParseContentItems(bool processEdges = true)
	{
		if (!CheckForEmptyResult())
		{
			return new ContentItem[0];
		}
		IList<ContentItem> list = new List<ContentItem>();
		foreach (SimpleDataRow resultRow in resultRows)
		{
			if (resultRow != null)
			{
				KeyValue[] fields = resultRow.Fields;
				ContentItem contentItem = CreateContentItemFromSearchRow(fields);
				if (contentItem != null)
				{
					list.Add(contentItem);
				}
			}
		}
		if (resultRows.Any() && !list.Any())
		{
			throw new MiddleTierException(DelveApiErrorCode.ResultsContainedNoValidItems, "Documents returned from search did not contain the required properties.", HttpStatusCode.InternalServerError);
		}
		return list;
	}

	public override IList<ActivityTag> ParseActivityTags()
	{
		if (!CheckForEmptyResult())
		{
			return new ActivityTag[0];
		}
		return resultRows.Select((SimpleDataRow r) => CreateActivityTagFromSearchRow(r.Fields)).ToArray();
	}

	public override IDictionary<ulong, IList<string>> ParseTags()
	{
		if (!CheckForEmptyResult())
		{
			return null;
		}
		Dictionary<ulong, IList<string>> dictionary = new Dictionary<ulong, IList<string>>();
		foreach (SimpleDataRow resultRow in resultRows)
		{
			KeyValue[] fields = resultRow.Fields;
			CreateTagsFromSearchRow(fields, dictionary);
		}
		return dictionary;
	}

	public override ulong? ParseActivityTagId()
	{
		if (!CheckForEmptyResult())
		{
			return null;
		}
		if (resultRows.Count() > 1)
		{
			ULS.SendTraceTag(8402573u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "ParseActivityTagId: Result contains more than one Activity tag item when searching by title.");
		}
		KeyValue[] fields = resultRows.First().Fields;
		return CreateActivityTagIdFromSearchRow(fields);
	}

	public override IList<Edge> ParseTagEdges()
	{
		if (!CheckForEmptyResult())
		{
			return null;
		}
		return resultRows.SelectMany((SimpleDataRow row) => CreateTagEdgesFromSearchRow(row.Fields)).ToList();
	}

	public override void ParseOrgData(User user, SharePointPersonProperties personProperties)
	{
		if (!CheckForEmptyResult())
		{
			return;
		}
		foreach (SimpleDataRow resultRow in resultRows)
		{
			KeyValue[] fields = resultRow.Fields;
			AddUserOrgDataFromSearchRow(fields, user, personProperties);
		}
		if (user.WorkingWith != null)
		{
			user.WorkingWith = user.WorkingWith.OrderByDescending((User x) => x.SortRank).ToList();
			if (user.CommonColleagues != null)
			{
				user.CommonColleagues = user.CommonColleagues.OrderByDescending((User x) => x.SortRank).ToList();
				user.CommonColleagues = user.CommonColleagues.Intersect(user.WorkingWith, new MiddleTierUtils.UserByIdComparer()).ToList();
			}
		}
		if (user.RelatedPeople != null)
		{
			user.RelatedPeople = user.RelatedPeople.OrderByDescending((User x) => x.SortRank).ToList();
		}
	}

	private bool CheckForEmptyResult()
	{
		JsonRelevantResults resultsFromPrimaryQuery = GetResultsFromPrimaryQuery();
		if (resultsFromPrimaryQuery == null)
		{
			return false;
		}
		SimpleDataTable table = resultsFromPrimaryQuery.Table;
		if (table == null)
		{
			return false;
		}
		ICollection<SimpleDataRow> rows = table.Rows;
		if (rows == null || rows.Count == 0)
		{
			return false;
		}
		resultRows = rows;
		return true;
	}

	protected override string GetStringValue(object source, string propertyName, bool safeExtract = true)
	{
		KeyValue[] keyValues = (KeyValue[])source;
		return keyValues.ExtractStringField(propertyName, safeExtract);
	}

	protected override bool GetBooleanValue(object source, string propertyName, bool defaultValue)
	{
		KeyValue[] keyValues = (KeyValue[])source;
		if (!keyValues.TryExtractBooleanField(propertyName, out var value))
		{
			return defaultValue;
		}
		return value;
	}

	protected override long GetLongValue(object source, string propertyName)
	{
		KeyValue[] keyValues = (KeyValue[])source;
		return keyValues.ExtractLongField(propertyName);
	}

	protected override DateTime GetDateTimeValue(object source, string propertyName)
	{
		KeyValue[] keyValues = (KeyValue[])source;
		return keyValues.ExtractDateTimeField(propertyName);
	}

	protected override bool SafeGetObjectValue(object source, string propertyName, out object value, StringComparison propertyComparison = StringComparison.InvariantCulture)
	{
		KeyValue[] keyValues = (KeyValue[])source;
		return keyValues.TryExtractObjectField(propertyName, out value, propertyComparison);
	}
}
