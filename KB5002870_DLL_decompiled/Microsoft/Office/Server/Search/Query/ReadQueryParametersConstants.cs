using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal static class ReadQueryParametersConstants
{
	public static class QueryParameterOwnerRecord
	{
		public const int Id = 0;

		public const int FarmId = 1;

		public const int TenantId = 2;

		public const int SiteCollectionId = 3;

		public const int SiteId = 4;

		public const int LastModified = 5;

		public const int IsDeleted = 6;

		public const int DisableInheritance = 7;

		public static SearchObjectOwner ReadOwner(SqlDataReader reader)
		{
			Guid databaseId = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			SearchObjectOwner searchObjectOwner = new SearchObjectOwner(reader);
			searchObjectOwner.DatabaseId = databaseId;
			return searchObjectOwner;
		}
	}

	public static class QueryParameterRecord
	{
		public const int OwnerId = 0;

		public const int ParameterName = 1;
	}

	public static class QueryParameterOwnerTable
	{
		public const string OwnerId = "OwnerId";

		public static DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("OwnerId", Type.GetType("System.Guid"));
			return dataTable;
		}

		public static void WriteOwnerIdTable(List<Guid> owners, DataTable ownerIdTable)
		{
			if (owners == null)
			{
				return;
			}
			foreach (Guid owner in owners)
			{
				DataRow dataRow = ownerIdTable.NewRow();
				dataRow["OwnerId"] = owner;
				ownerIdTable.Rows.Add(dataRow);
			}
		}
	}

	public const string StoreProcedureName_GetQueryParameterSpecification = "proc_MSS_GetQueryParameterSpecification";

	public const string StoreProcedureName_GetQueryCertParameterSpecification = "proc_MSS_GetQueryCertParameterSpecification";

	public const string StoreProcedureName_GetUpdatedQueryParameterSpecifications = "proc_MSS_GetUpdatedQueryParameterSpecifications";

	public const string ParameterName_IncludeHigherLevels = "@IncludeHigherLevels";

	public const string ParameterName_FromTimestamp = "@FromTimestamp";

	public const string ParameterName_OwnerIds = "@OwnerIds";
}
