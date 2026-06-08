using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Tags;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class DataTableSearchResult : SharePointSearchResult
{
	private readonly DataTable resultsTable;

	public DataTableSearchResult(DataTable resultsTable)
	{
		this.resultsTable = resultsTable;
	}

	public override IList<User> ParsePeople()
	{
		if (resultsTable == null)
		{
			return null;
		}
		IList<User> list = new List<User>();
		foreach (DataRow item in resultsTable.Rows.Cast<DataRow>())
		{
			User user = CreateUserFromSearchRow(item);
			if (user != null)
			{
				list.Add(user);
			}
		}
		return list;
	}

	public override IList<ContentItem> ParseContentItems(bool processEdges = true)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_ParseContentItems", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (resultsTable == null)
			{
				return new ContentItem[0];
			}
			IList<ContentItem> list = new List<ContentItem>();
			foreach (DataRow item in resultsTable.Rows.Cast<DataRow>())
			{
				ContentItem contentItem = CreateContentItemFromSearchRow(item);
				if (contentItem != null)
				{
					list.Add(contentItem);
				}
				else
				{
					ULS.SendTraceTag(18952661u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ParseContentItems: Null Item from CreateContentItemFromSearchRow");
				}
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override IList<ActivityTag> ParseActivityTags()
	{
		if (resultsTable == null)
		{
			return new ActivityTag[0];
		}
		return (from DataRow row in resultsTable.Rows
			select CreateActivityTagFromSearchRow(row)).ToArray();
	}

	public override IDictionary<ulong, IList<string>> ParseTags()
	{
		if (resultsTable == null)
		{
			return null;
		}
		Dictionary<ulong, IList<string>> dictionary = new Dictionary<ulong, IList<string>>();
		foreach (DataRow item in resultsTable.Rows.Cast<DataRow>())
		{
			CreateTagsFromSearchRow(item, dictionary);
		}
		return dictionary;
	}

	public override IList<Edge> ParseTagEdges()
	{
		if (resultsTable == null)
		{
			return null;
		}
		List<Edge> list = new List<Edge>();
		foreach (DataRow item in resultsTable.Rows.Cast<DataRow>())
		{
			list.AddRange(CreateTagEdgesFromSearchRow(item));
		}
		return list;
	}

	public override ulong? ParseActivityTagId()
	{
		if (resultsTable == null || resultsTable.Rows.Count == 0)
		{
			return null;
		}
		if (resultsTable.Rows.Count > 1)
		{
			ULS.SendTraceTag(8402528u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "ParseActivityTagId: Result contains more than one Activity tag item when searching by title.");
		}
		DataRow fields = resultsTable.Rows[0];
		return CreateActivityTagIdFromSearchRow(fields);
	}

	public override void ParseOrgData(User user, SharePointPersonProperties personProperties)
	{
		if (resultsTable == null)
		{
			return;
		}
		foreach (DataRow item in resultsTable.Rows.Cast<DataRow>())
		{
			AddUserOrgDataFromSearchRow(item, user, personProperties);
		}
	}

	protected override string GetStringValue(object source, string propertyName, bool safeExtract = true)
	{
		DataRow dataRow = (DataRow)source;
		if (safeExtract && !dataRow.Table.Columns.Contains(propertyName))
		{
			return null;
		}
		return dataRow.Field<string>(propertyName);
	}

	protected override bool GetBooleanValue(object source, string propertyName, bool defaultValue)
	{
		DataRow dataRow = (DataRow)source;
		if (!dataRow.Table.Columns.Contains(propertyName))
		{
			return defaultValue;
		}
		bool? flag = dataRow.Field<bool?>(propertyName);
		if (!flag.HasValue)
		{
			return defaultValue;
		}
		return flag.Value;
	}

	protected override long GetLongValue(object source, string propertyName)
	{
		DataRow dataRow = (DataRow)source;
		long result = 0L;
		if (!dataRow.Table.Columns.Contains(propertyName))
		{
			return result;
		}
		long? num = dataRow.Field<long?>(propertyName);
		if (!num.HasValue)
		{
			return result;
		}
		return num.Value;
	}

	protected override DateTime GetDateTimeValue(object source, string propertyName)
	{
		DateTime minValue = DateTime.MinValue;
		DataRow dataRow = (DataRow)source;
		try
		{
			if (!dataRow.Table.Columns.Contains(propertyName) || dataRow.IsNull(propertyName))
			{
				ULS.SendTraceTag(19740057u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "GetDateTimeValue: propertyname " + propertyName + " doesn't exit or null in row");
				return minValue;
			}
			return dataRow.Field<DateTime>(propertyName);
		}
		catch (InvalidCastException ex)
		{
			ULS.SendTraceTag(20575952u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "DataTableSearchResult::GetDateTimeValue. propertyname:{0}, value:{1}, Exception:{2}", propertyName, dataRow.Field<string>(propertyName), ex);
			return minValue;
		}
	}

	protected override bool SafeGetObjectValue(object source, string propertyName, out object value, StringComparison propertyComparison = StringComparison.InvariantCulture)
	{
		DataRow dataRow = (DataRow)source;
		if (dataRow.Table.Columns.Contains(propertyName) && !dataRow.IsNull(propertyName))
		{
			value = dataRow[propertyName];
			return true;
		}
		value = null;
		return false;
	}
}
