using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Manager;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics.ContentPushStore;

internal class QueueStoreLayer
{
	private readonly ContentPushStore cps;

	internal QueueStoreLayer(ContentPushStore cps)
	{
		this.cps = cps;
	}

	public ProcessingDocument[] Dequeue(int numberOfItems)
	{
		if (numberOfItems <= 0)
		{
			return null;
		}
		List<ProcessingDocument> list = new List<ProcessingDocument>(numberOfItems);
		foreach (object[] item2 in cps.SafeExecuteSproc("proc_MSS_CPDequeue_v2", "MSSCPProcessingQueue_v1", (string)null, (ShadowSqlParameter[])null))
		{
			if ((item2[0] as long?).HasValue)
			{
				byte[] buffer = item2[1] as byte[];
				MemoryStream stream = new MemoryStream(buffer, writable: false);
				ProcessingDocument item = DbSerializer.Deserialize(stream);
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public bool Enqueue(ProcessingDocument item)
	{
		ShadowSqlParameter[] parameters = new ShadowSqlParameter[2]
		{
			new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, item.InternalId),
			new ShadowSqlParameter("@Payload", SqlDbType.VarBinary, DbSerializer.Serialize(item))
		};
		foreach (object[] item2 in cps.SafeExecuteSproc("proc_MSS_CPEnqueue_v2", "MSSCPProcessingQueue_v1", null, parameters))
		{
			_ = item2;
		}
		return true;
	}

	public bool Enqueue(ProcessingDocument[] items)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(4825873u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "Storage layer received {0} items for the processing queue. Internal id's [{1}]", items.Length, string.Join(",", items.Select((ProcessingDocument inp) => inp.InternalId)));
		}
		DataTable dataTable = new DataTable("MSSCP_QueueItem_Type_v1");
		dataTable.Columns.Add("InternalId", typeof(long));
		dataTable.Columns.Add("Payload", typeof(byte[]));
		foreach (ProcessingDocument val in items)
		{
			dataTable.Rows.Add(val.InternalId, DbSerializer.Serialize(val));
		}
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@QueueItems", SqlDbType.Structured, dataTable, "dbo.MSSCP_QueueItem_Type_v1");
		foreach (object[] item in cps.SafeExecuteSproc("proc_MSS_CPEnqueueBatch_v2", "MSSCPProcessingQueue_v1", "MSSCP_QueueItem_Type_v1", shadowSqlParameter))
		{
			_ = item;
		}
		return true;
	}

	public void Complete(long item)
	{
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, item);
		foreach (object[] item2 in cps.SafeExecuteSproc("proc_MSS_CPComplete_v2", "MSSCPProcessingQueue_v1", null, shadowSqlParameter))
		{
			_ = item2;
		}
	}

	public void Abandon(long item)
	{
		ShadowSqlParameter[] parameters = new ShadowSqlParameter[2]
		{
			new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, item),
			new ShadowSqlParameter("@MaxTryCount", SqlDbType.Int, 10)
		};
		foreach (object[] item2 in cps.SafeExecuteSproc("proc_MSS_CPEnqueue_v2", "MSSCPProcessingQueue_v1", null, parameters))
		{
			_ = item2;
		}
	}

	public long[] RessurrectOrDelete(int minMinutesCheckedOut, int maxTryCount)
	{
		ShadowSqlParameter[] parameters = new ShadowSqlParameter[2]
		{
			new ShadowSqlParameter("@MinMinutes", SqlDbType.Int, minMinutesCheckedOut),
			new ShadowSqlParameter("@MaxTryCount", SqlDbType.Int, maxTryCount)
		};
		IList<object[]> list = cps.SafeExecuteSproc("proc_MSS_CPQueueRessurrection_v2", "MSSCPProcessingQueue_v1", null, parameters);
		int count = list.Count;
		long[] array = new long[count];
		for (int i = 0; i < count; i++)
		{
			object[] array2 = list[i];
			if (array2 != null && array2[0] != null)
			{
				long? num = array2[0] as long?;
				if (!num.HasValue)
				{
					return null;
				}
				array[i] = num.Value;
			}
		}
		return array;
	}
}
