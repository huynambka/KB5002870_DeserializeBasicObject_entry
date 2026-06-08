using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("C51BDA47-9471-44D4-9BF7-E3513C0BB6B3")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppUsageProvider : SPUsageProvider
{
	private IList<SPColumnDefinition> _columns;

	public override string Description => SPResource.GetString("SPAppUsageProviderDescription");

	public override string TableName => "AppUsage";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (_columns == null)
			{
				_columns = new List<SPColumnDefinition>();
				_columns.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				_columns.Add(new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier));
				_columns.Add(new SPColumnDefinition("EventId", SqlDbType.Int));
				_columns.Add(new SPColumnDefinition("Value", SqlDbType.NVarChar, 2048));
				_columns.Add(new SPColumnDefinition("AppId", SqlDbType.UniqueIdentifier));
				_columns.Add(new SPColumnDefinition("AppInstanceId", SqlDbType.UniqueIdentifier));
				_columns.Add(new SPColumnDefinition("InstallLocation", SqlDbType.NVarChar, 2048));
			}
			return _columns;
		}
	}

	public override Type UsageEntryType => typeof(SPAppUsageEntry);

	public static SPAppUsageProvider Local => SPUsageDefinition.GetLocal<SPAppUsageProvider>();

	private SqlSession SqlSession
	{
		get
		{
			if (base.UsageApplication != null && base.UsageApplication.UsageDatabase != null)
			{
				return base.UsageApplication.UsageDatabase.SqlSession;
			}
			return null;
		}
	}

	public SPAppUsageProvider()
	{
	}

	public SPAppUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] objArray)
	{
		return new SPAppUsageEntry(objArray);
	}

	public override void OnProvisioning()
	{
		base.OnProvisioning();
		CreateSQLObjects();
	}

	private void CreateSQLObjects()
	{
		List<SPColumnDefinition> list = new List<SPColumnDefinition>();
		list.Add(new SPColumnDefinition("AppId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, indexInASC: false));
		CreateIndex("IX_AppUsage_AppId", list);
		List<SPColumnDefinition> list2 = new List<SPColumnDefinition>();
		list2.Add(new SPColumnDefinition("AppInstanceId", SqlDbType.UniqueIdentifier));
		list2.Add(new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, indexInASC: false));
		CreateIndex("IX_AppUsage_AppInstanceId", list2);
		CreateTVF("AppInstanceId", "@AppInstanceId uniqueidentifier, @BeginTime DateTime,@EndTime DateTime", "IX_AppUsage_AppInstanceId", "AppInstanceId = @AppInstanceId AND (LogTime Between @BeginTime and @EndTime)");
		CreateTVF("AppId", "@AppId uniqueidentifier, @TenantId uniqueidentifier, @BeginTime DateTime,@EndTime DateTime", "IX_AppUsage_AppId", "AppId = @AppId AND SiteSubscriptionId  = @TenantId AND (LogTime Between @BeginTime and @EndTime)");
	}

	private void CreateTVF(string column, string parameters, string indexName, string indexFilter)
	{
		SqlSession sqlSession = SqlSession;
		if (sqlSession == null)
		{
			ULS.SendTraceTag(1353688u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create TVF for AppUsage failed because SqlSession was null.");
			return;
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.prc_AppUsageCreateTVFHelper";
		sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = TableName;
		sqlCommand.Parameters.Add(new SqlParameter("@Column", SqlDbType.NVarChar)).Value = column;
		sqlCommand.Parameters.Add(new SqlParameter("@InputParameters", SqlDbType.NVarChar)).Value = parameters;
		sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
		sqlCommand.Parameters.Add(new SqlParameter("@IndexFilter", SqlDbType.NVarChar)).Value = indexFilter;
		try
		{
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1353689u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create tvf for {0} failed with {1}.", TableName, ex.Message);
		}
	}
}
