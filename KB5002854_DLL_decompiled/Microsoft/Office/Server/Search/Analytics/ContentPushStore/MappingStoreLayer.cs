using System;
using System.Data;
using System.IO;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Analytics.ContentPushStore;

internal class MappingStoreLayer
{
	private ContentPushStore cps;

	internal MappingStoreLayer(ContentPushStore cps)
	{
		this.cps = cps;
	}

	public long GetOrMap(ExternalKey key)
	{
		ShadowSqlParameter[] parameters = new ShadowSqlParameter[2]
		{
			new ShadowSqlParameter("@TenantId", SqlDbType.UniqueIdentifier, key.Tenant),
			new ShadowSqlParameter("@ExternalId", SqlDbType.NVarChar, key.Identifier)
		};
		object[] array = cps.SafeExecuteSproc("proc_MSS_CPGetOrMap_v1", "MSSCPIdMappingMap_v1", null, parameters).Single();
		long? num = array[0] as long?;
		if (num.HasValue)
		{
			return num.Value;
		}
		throw new InvalidDataException("The storage layer did not return the expected value.");
	}

	public long[] GetOrMap(ExternalKey[] identifiers)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(4825874u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "Storage layer received {0} items for idmapping. External id's [{1}]", identifiers.Length, string.Join(",", identifiers.Select((ExternalKey inp) => inp.Identifier)));
		}
		long[] array = new long[identifiers.Length];
		DataTable dataTable = new DataTable("MSSCP_MappingItem_Type_v1");
		dataTable.Columns.Add("TenantId", typeof(Guid));
		dataTable.Columns.Add("ExternalId", typeof(string));
		foreach (ExternalKey val in identifiers)
		{
			dataTable.Rows.Add(val.Tenant, val.Identifier);
		}
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@MappingItems", SqlDbType.Structured, dataTable, "dbo.MSSCP_MappingItem_Type_v1");
		int num2 = 0;
		foreach (object[] item in cps.SafeExecuteSproc("proc_MSS_CPGetOrMapBatch_v2", "MSSCPIdMappingMap_v1", "MSSCP_MappingItem_Type_v1", shadowSqlParameter))
		{
			long? num3 = item[0] as long?;
			if (num3.HasValue)
			{
				array[num2++] = num3.Value;
				continue;
			}
			throw new InvalidDataException("The storage layer did not return the expected value.");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(4825875u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "Storage layer returns {0} ids from idmapping. Internal id's [{1}]", array.Length, string.Join(",", array));
		}
		return array;
	}

	public ExternalKey GetReverseMapping(long identifier)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, identifier);
		object[] array = cps.SafeExecuteSproc("proc_MSS_CPGetOrMap_v1", "MSSCPIdMappingMap_v1", null, shadowSqlParameter).Single();
		Guid? guid = array[0] as Guid?;
		string text = array[1] as string;
		if (!guid.HasValue)
		{
			throw new InvalidDataException("The storage layer did not return the expected value.");
		}
		return new ExternalKey(guid.Value, text);
	}

	public void Remove(long identifier)
	{
		ShadowSqlParameter shadowSqlParameter = new ShadowSqlParameter("@InternalId", SqlDbType.BigInt, identifier);
		cps.SafeExecuteSproc("proc_MSS_CPRemoveMapping_v1", "MSSCPIdMappingMap_v1", null, shadowSqlParameter).Single();
	}
}
