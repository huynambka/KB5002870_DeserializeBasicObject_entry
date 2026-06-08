using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Translation;

internal class MetricsVisitor : RecordVisitor
{
	private Dictionary<ListItemRecordResult, List<string>> listItemResults = new Dictionary<ListItemRecordResult, List<string>>();

	private Dictionary<TermSetItemRecordResult, int> termSetItemResults = new Dictionary<TermSetItemRecordResult, int>();

	private bool dirty = true;

	private int listItemErrors;

	private int listItemWarnings;

	private int listItemSuccesses;

	private int termSetItemErrors;

	private int termSetItemWarnings;

	private int termSetItemSuccesses;

	internal int ListItemErrors
	{
		get
		{
			EnsureResultsCurrent();
			return listItemErrors;
		}
	}

	internal int ListItemWarnings
	{
		get
		{
			EnsureResultsCurrent();
			return listItemWarnings;
		}
	}

	internal int ListItemSuccesses
	{
		get
		{
			EnsureResultsCurrent();
			return listItemSuccesses;
		}
	}

	internal int TermSetItemErrors
	{
		get
		{
			EnsureResultsCurrent();
			return termSetItemErrors;
		}
	}

	internal int TermSetItemWarnings
	{
		get
		{
			EnsureResultsCurrent();
			return termSetItemWarnings;
		}
	}

	internal int TermSetItemSuccesses
	{
		get
		{
			EnsureResultsCurrent();
			return termSetItemSuccesses;
		}
	}

	internal override void Visit(ListItemRecord record)
	{
		if (listItemResults.TryGetValue(record.ListItemResult, out var value))
		{
			value.Add(record.ServerRelativeUrl);
		}
		else
		{
			value = new List<string>();
			value.Add(record.ServerRelativeUrl);
			listItemResults.Add(record.ListItemResult, value);
		}
		dirty = true;
	}

	internal override void Visit(TermSetItemRecord record)
	{
		if (!termSetItemResults.TryGetValue(record.TermSetItemResult, out var value))
		{
			value = 0;
		}
		if (record.Result != RecordResult.Success || record.Operation != RecordOperation.Instantiate)
		{
			value = (termSetItemResults[record.TermSetItemResult] = checked(value + 1));
			dirty = true;
		}
	}

	internal ReadOnlyCollection<string> GetItemsWithResult(ListItemRecordResult result)
	{
		if (!listItemResults.TryGetValue(result, out var value))
		{
			value = new List<string>();
		}
		return new ReadOnlyCollection<string>(value);
	}

	internal ReadOnlyCollection<string> GetItemsWithResult(RecordResult result)
	{
		List<string> list = new List<string>();
		foreach (ListItemRecordResult key in listItemResults.Keys)
		{
			if (ListItemRecord.ConvertToRecordResult(key) == result)
			{
				list.AddRange(listItemResults[key]);
			}
		}
		return new ReadOnlyCollection<string>(list);
	}

	private void EnsureResultsCurrent()
	{
		if (!dirty)
		{
			return;
		}
		listItemErrors = 0;
		listItemWarnings = 0;
		listItemSuccesses = 0;
		checked
		{
			foreach (ListItemRecordResult key in listItemResults.Keys)
			{
				switch (ListItemRecord.ConvertToRecordResult(key))
				{
				case RecordResult.Success:
					listItemSuccesses += listItemResults[key].Count;
					break;
				case RecordResult.Warning:
					listItemWarnings += listItemResults[key].Count;
					break;
				case RecordResult.Error:
					listItemErrors += listItemResults[key].Count;
					break;
				}
			}
			termSetItemErrors = 0;
			termSetItemWarnings = 0;
			termSetItemSuccesses = 0;
			foreach (KeyValuePair<TermSetItemRecordResult, int> termSetItemResult in termSetItemResults)
			{
				switch (TermSetItemRecord.ConvertToRecordResult(termSetItemResult.Key))
				{
				case RecordResult.Success:
					termSetItemSuccesses += termSetItemResult.Value;
					break;
				case RecordResult.Warning:
					termSetItemWarnings += termSetItemResult.Value;
					break;
				case RecordResult.Error:
					termSetItemErrors += termSetItemResult.Value;
					break;
				}
			}
			dirty = false;
		}
	}
}
