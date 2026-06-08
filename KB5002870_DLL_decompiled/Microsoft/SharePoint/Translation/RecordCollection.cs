using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class RecordCollection
{
	private List<Record> RecordsList { get; set; }

	private int PreviouslyVisitedCount { get; set; }

	internal RecordCollection()
	{
		RecordsList = new List<Record>();
		PreviouslyVisitedCount = 0;
	}

	internal void Add(Record record)
	{
		CommonUtilities.ConfirmNotNull((object)record, "record");
		RecordsList.Add(record);
	}

	internal void Accept(RecordVisitor visitor, RecordVisitOrder order, bool latestSuccessesOnly, bool excludePreviouslyVisited)
	{
		CommonUtilities.ConfirmNotNull((object)visitor, "visitor");
		if (RecordsList.Count == 0 || (excludePreviouslyVisited && RecordsList.Count <= PreviouslyVisitedCount))
		{
			return;
		}
		List<Record> list;
		if (latestSuccessesOnly)
		{
			list = GetLatestRecordsList(excludePreviouslyVisited);
		}
		else if (excludePreviouslyVisited)
		{
			list = new List<Record>();
			for (int i = PreviouslyVisitedCount; i < RecordsList.Count; i = checked(i + 1))
			{
				list.Add(RecordsList[i]);
			}
		}
		else
		{
			list = new List<Record>(RecordsList);
		}
		switch (order)
		{
		case RecordVisitOrder.Chronological:
			list.Sort((Record x, Record y) => DateTime.Compare(x.UtcTimeStamp, y.UtcTimeStamp));
			break;
		case RecordVisitOrder.UniqueId:
			list.Sort(delegate(Record x, Record y)
			{
				int num = string.Compare(x.UniqueId, y.UniqueId, StringComparison.Ordinal);
				if (num == 0)
				{
					num = DateTime.Compare(x.UtcTimeStamp, y.UtcTimeStamp);
				}
				return num;
			});
			break;
		default:
			throw new ArgumentOutOfRangeException("order");
		case RecordVisitOrder.None:
			break;
		}
		foreach (Record item in list)
		{
			item.Accept(visitor);
		}
		PreviouslyVisitedCount = RecordsList.Count;
	}

	private List<Record> GetLatestRecordsList(bool excludePreviouslyVisited)
	{
		List<Record> list = new List<Record>();
		if (excludePreviouslyVisited && RecordsList.Count <= PreviouslyVisitedCount)
		{
			return list;
		}
		Dictionary<string, List<Record>> dictionary = new Dictionary<string, List<Record>>();
		int num = (excludePreviouslyVisited ? PreviouslyVisitedCount : 0);
		checked
		{
			while (num < RecordsList.Count)
			{
				Record record = RecordsList[num++];
				if (!dictionary.ContainsKey(record.UniqueId))
				{
					List<Record> list2 = new List<Record>();
					list2.Add(record);
					dictionary.Add(record.UniqueId, list2);
					continue;
				}
				if (record.Result != RecordResult.Success)
				{
					List<Record> list3 = dictionary[record.UniqueId];
					for (int num2 = list3.Count - 1; num2 >= 0; num2--)
					{
						Record record2 = list3[num2];
						if (record2.Result == RecordResult.Success && record2.UtcTimeStamp <= record.UtcTimeStamp)
						{
							list3.RemoveAt(num2);
						}
					}
					list3.Add(record);
					continue;
				}
				List<Record> list4 = dictionary[record.UniqueId];
				int i;
				for (i = 0; i < list4.Count && list4[i].Result != RecordResult.Success; i++)
				{
				}
				if (i >= list4.Count)
				{
					bool flag = true;
					foreach (Record item in list4)
					{
						if (item.UtcTimeStamp >= record.UtcTimeStamp)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						list4.Add(record);
					}
				}
				else
				{
					Record record3 = list4[i];
					if (record3.UtcTimeStamp < record.UtcTimeStamp)
					{
						list4.RemoveAt(i);
						list4.Add(record);
					}
					else if (record3.UtcTimeStamp == record.UtcTimeStamp && (record3.Operation == RecordOperation.Instantiate || record.Operation == RecordOperation.Import))
					{
						list4.RemoveAt(i);
						list4.Add(record);
					}
				}
			}
			foreach (List<Record> value in dictionary.Values)
			{
				foreach (Record item2 in value)
				{
					list.Add(item2);
				}
			}
			return list;
		}
	}
}
