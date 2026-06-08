using System;
using System.Data;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;

namespace Microsoft.Office.Server.Search.Analytics.ContentPushStore;

internal class StatusStoreLayer
{
	private ContentPushStore cps;

	internal StatusStoreLayer(ContentPushStore cps)
	{
		this.cps = cps;
	}

	public void Update(long id, int status)
	{
		ShadowSqlParameter[] parameters = new ShadowSqlParameter[2]
		{
			new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, id),
			new ShadowSqlParameter("@Status", SqlDbType.SmallInt, status)
		};
		foreach (object[] item in cps.SafeExecuteSproc("proc_MSS_CPUpdateStatus_v2", "MSSCPStatus_v1", null, parameters))
		{
			_ = item;
		}
	}

	public void Update(long id, long newId, int status)
	{
		ShadowSqlParameter[] parameters = new ShadowSqlParameter[3]
		{
			new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, id),
			new ShadowSqlParameter("@NewId", SqlDbType.BigInt, newId),
			new ShadowSqlParameter("@Status", SqlDbType.SmallInt, status)
		};
		foreach (object[] item in cps.SafeExecuteSproc("proc_MSS_CPUpdateStatusAndMappingAzure_v1", "MSSCPStatus_v1", null, parameters))
		{
			_ = item;
		}
	}

	public void Error(long id, int errorId, string error)
	{
		ShadowSqlParameter[] parameters = new ShadowSqlParameter[4]
		{
			new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, id),
			new ShadowSqlParameter("@Status", SqlDbType.SmallInt, 0),
			new ShadowSqlParameter("@ErrorCode", SqlDbType.SmallInt, errorId),
			new ShadowSqlParameter("@ErrorMessage", SqlDbType.NVarChar, error)
		};
		foreach (object[] item in cps.SafeExecuteSproc("proc_MSS_CPUpdateStatusError_v2", "MSSCPStatus_v1", null, parameters))
		{
			_ = item;
		}
	}

	public void Create(long id)
	{
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, id);
		foreach (object[] item in cps.SafeExecuteSproc("proc_MSS_CPCreateStatus_v2", "MSSCPStatus_v1", null, shadowSqlParameter))
		{
			_ = item;
		}
	}

	public void Create(long[] ids)
	{
		DataTable dataTable = new DataTable("MSSCP_StatusItem_Type_v1");
		dataTable.Columns.Add("InternalId", typeof(long));
		foreach (long num in ids)
		{
			dataTable.Rows.Add(num);
		}
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@InternalIds", SqlDbType.Structured, dataTable, "MSSCP_StatusItem_Type_v1");
		foreach (object[] item in cps.SafeExecuteSproc("proc_MSS_CPCreateStatusBatch_v2", "MSSCPStatus_v1", "MSSCP_StatusItem_Type_v1", shadowSqlParameter))
		{
			_ = item;
		}
	}

	public Status Get(long id)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, id);
		object[] array = cps.SafeExecuteSproc("proc_MSS_CPGetStatus_v2", "MSSCPStatus_v1", null, shadowSqlParameter).SingleOrDefault();
		if (array == null)
		{
			return new Status();
		}
		long? num = array[0] as long?;
		short? num2 = array[1] as short?;
		int? num3 = array[2] as int?;
		string errorMessage = array[3] as string;
		DateTime? dateTime = array[4] as DateTime?;
		DateTime? dateTime2 = array[5] as DateTime?;
		Status val = new Status();
		val.Identifier = (num.HasValue ? num.Value : (-1));
		val.State = (State)(num2.HasValue ? num2.Value : 0);
		val.Created = (dateTime2.HasValue ? dateTime2.Value : DateTime.MinValue);
		val.LastChanged = (dateTime.HasValue ? dateTime.Value : DateTime.MinValue);
		val.ErrorCode = (num3.HasValue ? num3.Value : 0);
		val.ErrorMessage = errorMessage;
		return val;
	}

	public Status[] Get(long[] ids)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		Status[] array = (Status[])(object)new Status[ids.Length];
		DataTable dataTable = new DataTable("MSSCP_StatusItem_Type_v1");
		dataTable.Columns.Add("InternalId", typeof(long));
		foreach (long num in ids)
		{
			dataTable.Rows.Add(num);
		}
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@InternalIds", SqlDbType.Structured, dataTable, "MSSCP_StatusItem_Type_v1");
		int num2 = 0;
		foreach (object[] item in cps.SafeExecuteSproc("proc_MSS_CPGetStatusBatch_v2", "MSSCPStatus_v1", "MSSCP_StatusItem_Type_v1", shadowSqlParameter))
		{
			long? num3 = item[0] as long?;
			short? num4 = item[1] as short?;
			int? num5 = item[2] as int?;
			string errorMessage = item[3] as string;
			DateTime? dateTime = item[4] as DateTime?;
			DateTime? dateTime2 = item[5] as DateTime?;
			Status val = new Status();
			val.Identifier = (num3.HasValue ? num3.Value : (-1));
			val.State = (State)(num4.HasValue ? num4.Value : 0);
			val.Created = (dateTime2.HasValue ? dateTime2.Value : DateTime.MinValue);
			val.LastChanged = (dateTime.HasValue ? dateTime.Value : DateTime.MinValue);
			val.ErrorCode = (num5.HasValue ? num5.Value : 0);
			val.ErrorMessage = errorMessage;
			Status val2 = val;
			array[num2++] = val2;
		}
		return array;
	}

	public void Remove(long id)
	{
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, id);
		foreach (object[] item in cps.SafeExecuteSproc("proc_MSS_CPRemoveStatus_v2", "MSSCPStatus_v1", null, shadowSqlParameter))
		{
			_ = item;
		}
	}
}
