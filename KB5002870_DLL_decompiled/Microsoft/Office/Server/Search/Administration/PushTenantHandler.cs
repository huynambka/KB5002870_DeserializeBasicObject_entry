using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal class PushTenantHandler
{
	private const string UpdateTenantScript = "\r\ndeclare @StoredPushTenantId uniqueidentifier\r\ndeclare @StoredIndexPartitionId uniqueidentifier\r\ndeclare @StoredCurrentCertificateThumbprint varchar(60)\r\ndeclare @StoredUrn nvarchar(128)\r\ndeclare @StoredAdOU nvarchar(128)\r\ndeclare @StoredPortalUrl nvarchar(128)\r\ndeclare @StoredHybridFeatures int\r\n\r\nIF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSContentPushTenants' AND COLUMN_NAME = 'HybridFeatures')\r\nBEGIN\r\n    SELECT @StoredPushTenantId = PushTenantId\r\n          ,@StoredIndexPartitionId = IndexPartitionId\r\n          ,@StoredCurrentCertificateThumbprint = CurrentCertificateThumbprint\r\n          ,@StoredUrn = Urn\r\n          ,@StoredAdOU = AdOU\r\n          ,@StoredPortalUrl = PortalUrl\r\n          ,@StoredHybridFeatures = HybridFeatures\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  \r\n    IF @@ROWCOUNT = 0\r\n    BEGIN\r\n        INSERT INTO dbo.MSSContentPushTenants\r\n        (\r\n            PushTenantId,\r\n            IndexPartitionId,\r\n            CurrentCertificateThumbprint,\r\n            Urn,\r\n            AdOU,\r\n            PortalUrl,\r\n            HybridFeatures\r\n        )\r\n        VALUES(\r\n            @PushTenantId,\r\n            @IndexPartitionId,\r\n            @CurrentCertificateThumbprint,\r\n            @Urn,\r\n            @AdOU,\r\n            @PortalUrl,\r\n            @HybridFeatures\r\n        )\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        if @IndexPartitionId IS NOT NULL\r\n        BEGIN\r\n            set @StoredIndexPartitionId = @IndexPartitionId\r\n        END\r\n    \r\n        if @CurrentCertificateThumbprint IS NOT NULL\r\n        BEGIN\r\n            set @StoredCurrentCertificateThumbprint = @CurrentCertificateThumbprint\r\n        END\r\n    \r\n        if @Urn IS NOT NULL\r\n        BEGIN\r\n            set @StoredUrn = @Urn\r\n        END\r\n    \r\n        if @AdOU IS NOT NULL\r\n        BEGIN\r\n            set @StoredAdOU = @AdOU\r\n        END\r\n    \r\n        if @PortalUrl IS NOT NULL\r\n        BEGIN\r\n            set @StoredPortalUrl = @PortalUrl\r\n        END\r\n    \r\n        if @HybridFeatures IS NOT NULL\r\n        BEGIN\r\n            set @StoredHybridFeatures = @HybridFeatures\r\n        END\r\n    \r\n    \r\n        UPDATE dbo.MSSContentPushTenants SET\r\n            IndexPartitionId = @StoredIndexPartitionId,\r\n            CurrentCertificateThumbprint = @StoredCurrentCertificateThumbprint,\r\n            Urn = @StoredUrn,\r\n            AdOu = @StoredAdOU,\r\n            PortalUrl = @StoredPortalUrl,\r\n            HybridFeatures = @StoredHybridFeatures\r\n            WHERE PushTenantId = @PushTenantId\r\n    END\r\nEND\r\nELSE\r\nBEGIN\r\n    SELECT @StoredPushTenantId = PushTenantId\r\n          ,@StoredIndexPartitionId = IndexPartitionId\r\n          ,@StoredCurrentCertificateThumbprint = CurrentCertificateThumbprint\r\n          ,@StoredUrn = Urn\r\n          ,@StoredAdOU = AdOU\r\n          ,@StoredPortalUrl = PortalUrl\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  \r\n    IF @@ROWCOUNT = 0\r\n    BEGIN\r\n        INSERT INTO dbo.MSSContentPushTenants\r\n        (\r\n            PushTenantId,\r\n            IndexPartitionId,\r\n            CurrentCertificateThumbprint,\r\n            Urn,\r\n            AdOU,\r\n            PortalUrl \r\n        )\r\n        VALUES(\r\n            @PushTenantId,\r\n            @IndexPartitionId,\r\n            @CurrentCertificateThumbprint,\r\n            @Urn,\r\n            @AdOU,\r\n            @PortalUrl\r\n        )\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        if @IndexPartitionId IS NOT NULL\r\n        BEGIN\r\n            set @StoredIndexPartitionId = @IndexPartitionId\r\n        END\r\n    \r\n        if @CurrentCertificateThumbprint IS NOT NULL\r\n        BEGIN\r\n            set @StoredCurrentCertificateThumbprint = @CurrentCertificateThumbprint\r\n        END\r\n    \r\n        if @Urn IS NOT NULL\r\n        BEGIN\r\n            set @StoredUrn = @Urn\r\n        END\r\n    \r\n        if @AdOU IS NOT NULL\r\n        BEGIN\r\n            set @StoredAdOU = @AdOU\r\n        END\r\n    \r\n        if @PortalUrl IS NOT NULL\r\n        BEGIN\r\n            set @StoredPortalUrl = @PortalUrl\r\n        END\r\n    \r\n    \r\n        UPDATE dbo.MSSContentPushTenants SET\r\n            IndexPartitionId = @StoredIndexPartitionId,\r\n            CurrentCertificateThumbprint = @StoredCurrentCertificateThumbprint,\r\n            Urn = @StoredUrn,\r\n            AdOu = @StoredAdOU,\r\n            PortalUrl = @StoredPortalUrl\r\n            WHERE PushTenantId = @PushTenantId \r\n    END\r\nEND\r\n";

	private const string GetTenantScript = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSContentPushTenants')\r\n            AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\n  IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSContentPushTenants' AND COLUMN_NAME = 'HybridFeatures')\r\n  BEGIN\r\n    SELECT IndexPartitionId\r\n        ,CurrentCertificateThumbprint\r\n        ,Urn\r\n        ,AdOU\r\n        ,PortalUrl\r\n        ,HybridFeatures\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  END \r\n  ELSE\r\n  BEGIN\r\n      SELECT IndexPartitionId\r\n        ,CurrentCertificateThumbprint\r\n        ,Urn\r\n        ,AdOU\r\n        ,PortalUrl\r\n        ,HybridFeatures = 0\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  END\r\nEND\r\n";

	private const string GetAdOuLimitScript = "\r\nselect CHARACTER_MAXIMUM_LENGTH from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = 'MSSContentPushTenants' and COLUMN_NAME = 'AdOU'\r\n";

	private readonly Stopwatch stopwatch;

	private readonly TimedMemoryCache<Guid, PushTenantInformation2> cache;

	internal PushTenantHandler(int cacheSize, int cacheLifetime)
	{
		cache = new TimedMemoryCache<Guid, PushTenantInformation2>(cacheSize, cacheLifetime);
		stopwatch = new Stopwatch();
		stopwatch.Start();
	}

	internal CacheEntry<Guid, PushTenantInformation2> Get(Guid pushTenantId)
	{
		return cache.Get(pushTenantId, stopwatch.ElapsedMilliseconds);
	}

	internal CacheEntry<Guid, PushTenantInformation2> Update(Guid pushTenantId, PushTenantInformation2 pushTenantInformation)
	{
		return cache.Update(pushTenantId, pushTenantInformation, stopwatch.ElapsedMilliseconds);
	}

	private static string GetNullableString(SqlDataReader reader, int position)
	{
		if (!reader.IsDBNull(position))
		{
			return reader.GetString(position);
		}
		return null;
	}

	private static SqlParameter SqlNullableGuid(string paramName, Guid value)
	{
		return new SqlParameter(paramName, SqlDbType.UniqueIdentifier, 0, ParameterDirection.Input, isNullable: true, 0, 0, null, DataRowVersion.Current, Guid.Empty.Equals(value) ? DBNull.Value : ((object)value));
	}

	private static SqlParameter SqlNullableInt(string paramName, int value, bool isNull)
	{
		return new SqlParameter(paramName, SqlDbType.Int, 0, ParameterDirection.Input, isNullable: true, 0, 0, null, DataRowVersion.Current, isNull ? DBNull.Value : ((object)value));
	}

	private static SqlParameter SqlNullableVarChar(string paramName, int size, string value)
	{
		return new SqlParameter(paramName, SqlDbType.VarChar, size, ParameterDirection.Input, isNullable: true, 0, 0, null, DataRowVersion.Current, (value == null) ? ((IConvertible)DBNull.Value) : ((IConvertible)value));
	}

	private static SqlParameter SqlNullableNVarChar(string paramName, int size, string value)
	{
		return new SqlParameter(paramName, SqlDbType.NVarChar, size, ParameterDirection.Input, isNullable: true, 0, 0, null, DataRowVersion.Current, (value == null) ? ((IConvertible)DBNull.Value) : ((IConvertible)value));
	}

	public static int SkipFqdnPrefix(string adOu)
	{
		if (adOu == null)
		{
			throw new ArgumentNullException("adOu");
		}
		int num = adOu.IndexOf('/');
		if (num > 0)
		{
			int num2 = adOu.IndexOf(',');
			int num3 = adOu.IndexOf('=');
			if ((num2 < 0 || num2 > num) && (num3 < 0 || num3 > num))
			{
				return num + 1;
			}
		}
		return 0;
	}

	public static string GetFqdnPrefix(string adOu)
	{
		int num = SkipFqdnPrefix(adOu);
		if (num > 0)
		{
			return adOu.Substring(0, num - 1);
		}
		return null;
	}

	public static string BuildDcListFromFqdn(string fqdn)
	{
		if (string.IsNullOrEmpty(fqdn))
		{
			return string.Empty;
		}
		string[] array = fqdn.Split('.');
		if (array.Length == 0)
		{
			return string.Empty;
		}
		return ",DC=" + string.Join(",DC=", array);
	}

	internal static string FixupTruncatedAdOu(string storedAdOu, int limit)
	{
		if (storedAdOu != null && storedAdOu.Length == limit)
		{
			string fqdnPrefix = GetFqdnPrefix(storedAdOu);
			if (fqdnPrefix == null)
			{
				throw new InvalidOperationException("Could not get a valid SPODS AdOU, stored AdOU was truncated and no FQDN prefix");
			}
			string text = BuildDcListFromFqdn(fqdnPrefix);
			int num = storedAdOu.IndexOf(",DC=", StringComparison.OrdinalIgnoreCase);
			if (num < 0 || !text.StartsWith(storedAdOu.Substring(num), StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException("Could not get a valid SPODS AdOU, stored AdOU was truncated and FQDN prefix doesn't match DC=... components");
			}
			return storedAdOu.Substring(0, num) + text;
		}
		return storedAdOu;
	}

	internal static string GetAdOu(string adOu, int limit)
	{
		if (adOu != null && adOu.Length > limit)
		{
			string fqdnPrefix = GetFqdnPrefix(adOu);
			if (fqdnPrefix == null)
			{
				throw new InvalidOperationException("The SPODS AdOU value exceeds the database limit of " + limit + " characters (no FQDN prefix)");
			}
			int num = adOu.IndexOf(",DC=", StringComparison.OrdinalIgnoreCase);
			if (num < 0 || !adOu.Substring(num).Equals(BuildDcListFromFqdn(fqdnPrefix), StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException("The SPODS AdOU value exceeds the database limit of " + limit + " characters (cannot drop FQDN prefix)");
			}
			if (adOu.Length - fqdnPrefix.Length - 1 > limit)
			{
				throw new InvalidOperationException("The SPODS AdOU value exceeds the database limit of " + limit + " characters (after dropping FQDN prefix)");
			}
			adOu = adOu.Substring(fqdnPrefix.Length + 1);
		}
		return adOu;
	}

	private static int GetAdOuLimit(SearchServiceApplication searchServiceApplication)
	{
		int result = 128;
		using (SqlCommand sqlCommand = new SqlCommand("\r\nselect CHARACTER_MAXIMUM_LENGTH from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = 'MSSContentPushTenants' and COLUMN_NAME = 'AdOU'\r\n"))
		{
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = searchServiceApplication.SearchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				result = sqlDataReader.GetInt32(0);
			}
		}
		return result;
	}

	public void PreparePushTenant(SearchServiceApplication searchServiceApplication, PushTenantInformation2 tenantInfo)
	{
		int adOuLimit = GetAdOuLimit(searchServiceApplication);
		string adOu = GetAdOu(tenantInfo.AdOU, adOuLimit);
		using (SqlCommand sqlCommand = new SqlCommand("\r\ndeclare @StoredPushTenantId uniqueidentifier\r\ndeclare @StoredIndexPartitionId uniqueidentifier\r\ndeclare @StoredCurrentCertificateThumbprint varchar(60)\r\ndeclare @StoredUrn nvarchar(128)\r\ndeclare @StoredAdOU nvarchar(128)\r\ndeclare @StoredPortalUrl nvarchar(128)\r\ndeclare @StoredHybridFeatures int\r\n\r\nIF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSContentPushTenants' AND COLUMN_NAME = 'HybridFeatures')\r\nBEGIN\r\n    SELECT @StoredPushTenantId = PushTenantId\r\n          ,@StoredIndexPartitionId = IndexPartitionId\r\n          ,@StoredCurrentCertificateThumbprint = CurrentCertificateThumbprint\r\n          ,@StoredUrn = Urn\r\n          ,@StoredAdOU = AdOU\r\n          ,@StoredPortalUrl = PortalUrl\r\n          ,@StoredHybridFeatures = HybridFeatures\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  \r\n    IF @@ROWCOUNT = 0\r\n    BEGIN\r\n        INSERT INTO dbo.MSSContentPushTenants\r\n        (\r\n            PushTenantId,\r\n            IndexPartitionId,\r\n            CurrentCertificateThumbprint,\r\n            Urn,\r\n            AdOU,\r\n            PortalUrl,\r\n            HybridFeatures\r\n        )\r\n        VALUES(\r\n            @PushTenantId,\r\n            @IndexPartitionId,\r\n            @CurrentCertificateThumbprint,\r\n            @Urn,\r\n            @AdOU,\r\n            @PortalUrl,\r\n            @HybridFeatures\r\n        )\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        if @IndexPartitionId IS NOT NULL\r\n        BEGIN\r\n            set @StoredIndexPartitionId = @IndexPartitionId\r\n        END\r\n    \r\n        if @CurrentCertificateThumbprint IS NOT NULL\r\n        BEGIN\r\n            set @StoredCurrentCertificateThumbprint = @CurrentCertificateThumbprint\r\n        END\r\n    \r\n        if @Urn IS NOT NULL\r\n        BEGIN\r\n            set @StoredUrn = @Urn\r\n        END\r\n    \r\n        if @AdOU IS NOT NULL\r\n        BEGIN\r\n            set @StoredAdOU = @AdOU\r\n        END\r\n    \r\n        if @PortalUrl IS NOT NULL\r\n        BEGIN\r\n            set @StoredPortalUrl = @PortalUrl\r\n        END\r\n    \r\n        if @HybridFeatures IS NOT NULL\r\n        BEGIN\r\n            set @StoredHybridFeatures = @HybridFeatures\r\n        END\r\n    \r\n    \r\n        UPDATE dbo.MSSContentPushTenants SET\r\n            IndexPartitionId = @StoredIndexPartitionId,\r\n            CurrentCertificateThumbprint = @StoredCurrentCertificateThumbprint,\r\n            Urn = @StoredUrn,\r\n            AdOu = @StoredAdOU,\r\n            PortalUrl = @StoredPortalUrl,\r\n            HybridFeatures = @StoredHybridFeatures\r\n            WHERE PushTenantId = @PushTenantId\r\n    END\r\nEND\r\nELSE\r\nBEGIN\r\n    SELECT @StoredPushTenantId = PushTenantId\r\n          ,@StoredIndexPartitionId = IndexPartitionId\r\n          ,@StoredCurrentCertificateThumbprint = CurrentCertificateThumbprint\r\n          ,@StoredUrn = Urn\r\n          ,@StoredAdOU = AdOU\r\n          ,@StoredPortalUrl = PortalUrl\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  \r\n    IF @@ROWCOUNT = 0\r\n    BEGIN\r\n        INSERT INTO dbo.MSSContentPushTenants\r\n        (\r\n            PushTenantId,\r\n            IndexPartitionId,\r\n            CurrentCertificateThumbprint,\r\n            Urn,\r\n            AdOU,\r\n            PortalUrl \r\n        )\r\n        VALUES(\r\n            @PushTenantId,\r\n            @IndexPartitionId,\r\n            @CurrentCertificateThumbprint,\r\n            @Urn,\r\n            @AdOU,\r\n            @PortalUrl\r\n        )\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        if @IndexPartitionId IS NOT NULL\r\n        BEGIN\r\n            set @StoredIndexPartitionId = @IndexPartitionId\r\n        END\r\n    \r\n        if @CurrentCertificateThumbprint IS NOT NULL\r\n        BEGIN\r\n            set @StoredCurrentCertificateThumbprint = @CurrentCertificateThumbprint\r\n        END\r\n    \r\n        if @Urn IS NOT NULL\r\n        BEGIN\r\n            set @StoredUrn = @Urn\r\n        END\r\n    \r\n        if @AdOU IS NOT NULL\r\n        BEGIN\r\n            set @StoredAdOU = @AdOU\r\n        END\r\n    \r\n        if @PortalUrl IS NOT NULL\r\n        BEGIN\r\n            set @StoredPortalUrl = @PortalUrl\r\n        END\r\n    \r\n    \r\n        UPDATE dbo.MSSContentPushTenants SET\r\n            IndexPartitionId = @StoredIndexPartitionId,\r\n            CurrentCertificateThumbprint = @StoredCurrentCertificateThumbprint,\r\n            Urn = @StoredUrn,\r\n            AdOu = @StoredAdOU,\r\n            PortalUrl = @StoredPortalUrl\r\n            WHERE PushTenantId = @PushTenantId \r\n    END\r\nEND\r\n"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@PushTenantId", tenantInfo.PushTenantId);
			sqlCommand.Parameters.Add(SqlNullableGuid("@IndexPartitionId", tenantInfo.IndexPartitionId));
			sqlCommand.Parameters.Add(SqlNullableVarChar("@CurrentCertificateThumbprint", 60, tenantInfo.CurrentCertificateThumbprint));
			sqlCommand.Parameters.Add(SqlNullableNVarChar("@Urn", 128, tenantInfo.Urn));
			sqlCommand.Parameters.Add(SqlNullableNVarChar("@AdOU", adOuLimit, adOu));
			sqlCommand.Parameters.Add(SqlNullableNVarChar("@PortalUrl", 128, tenantInfo.PortalUrl));
			sqlCommand.Parameters.Add(SqlNullableInt("@HybridFeatures", (int)tenantInfo.HybridFeatures, isNull: false));
			searchServiceApplication.SearchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
		}
		if (tenantInfo.IndexPartitionId != tenantInfo.PushTenantId)
		{
			using (SqlCommand sqlCommand2 = new SqlCommand("\r\ndeclare @StoredPushTenantId uniqueidentifier\r\ndeclare @StoredIndexPartitionId uniqueidentifier\r\ndeclare @StoredCurrentCertificateThumbprint varchar(60)\r\ndeclare @StoredUrn nvarchar(128)\r\ndeclare @StoredAdOU nvarchar(128)\r\ndeclare @StoredPortalUrl nvarchar(128)\r\ndeclare @StoredHybridFeatures int\r\n\r\nIF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSContentPushTenants' AND COLUMN_NAME = 'HybridFeatures')\r\nBEGIN\r\n    SELECT @StoredPushTenantId = PushTenantId\r\n          ,@StoredIndexPartitionId = IndexPartitionId\r\n          ,@StoredCurrentCertificateThumbprint = CurrentCertificateThumbprint\r\n          ,@StoredUrn = Urn\r\n          ,@StoredAdOU = AdOU\r\n          ,@StoredPortalUrl = PortalUrl\r\n          ,@StoredHybridFeatures = HybridFeatures\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  \r\n    IF @@ROWCOUNT = 0\r\n    BEGIN\r\n        INSERT INTO dbo.MSSContentPushTenants\r\n        (\r\n            PushTenantId,\r\n            IndexPartitionId,\r\n            CurrentCertificateThumbprint,\r\n            Urn,\r\n            AdOU,\r\n            PortalUrl,\r\n            HybridFeatures\r\n        )\r\n        VALUES(\r\n            @PushTenantId,\r\n            @IndexPartitionId,\r\n            @CurrentCertificateThumbprint,\r\n            @Urn,\r\n            @AdOU,\r\n            @PortalUrl,\r\n            @HybridFeatures\r\n        )\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        if @IndexPartitionId IS NOT NULL\r\n        BEGIN\r\n            set @StoredIndexPartitionId = @IndexPartitionId\r\n        END\r\n    \r\n        if @CurrentCertificateThumbprint IS NOT NULL\r\n        BEGIN\r\n            set @StoredCurrentCertificateThumbprint = @CurrentCertificateThumbprint\r\n        END\r\n    \r\n        if @Urn IS NOT NULL\r\n        BEGIN\r\n            set @StoredUrn = @Urn\r\n        END\r\n    \r\n        if @AdOU IS NOT NULL\r\n        BEGIN\r\n            set @StoredAdOU = @AdOU\r\n        END\r\n    \r\n        if @PortalUrl IS NOT NULL\r\n        BEGIN\r\n            set @StoredPortalUrl = @PortalUrl\r\n        END\r\n    \r\n        if @HybridFeatures IS NOT NULL\r\n        BEGIN\r\n            set @StoredHybridFeatures = @HybridFeatures\r\n        END\r\n    \r\n    \r\n        UPDATE dbo.MSSContentPushTenants SET\r\n            IndexPartitionId = @StoredIndexPartitionId,\r\n            CurrentCertificateThumbprint = @StoredCurrentCertificateThumbprint,\r\n            Urn = @StoredUrn,\r\n            AdOu = @StoredAdOU,\r\n            PortalUrl = @StoredPortalUrl,\r\n            HybridFeatures = @StoredHybridFeatures\r\n            WHERE PushTenantId = @PushTenantId\r\n    END\r\nEND\r\nELSE\r\nBEGIN\r\n    SELECT @StoredPushTenantId = PushTenantId\r\n          ,@StoredIndexPartitionId = IndexPartitionId\r\n          ,@StoredCurrentCertificateThumbprint = CurrentCertificateThumbprint\r\n          ,@StoredUrn = Urn\r\n          ,@StoredAdOU = AdOU\r\n          ,@StoredPortalUrl = PortalUrl\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  \r\n    IF @@ROWCOUNT = 0\r\n    BEGIN\r\n        INSERT INTO dbo.MSSContentPushTenants\r\n        (\r\n            PushTenantId,\r\n            IndexPartitionId,\r\n            CurrentCertificateThumbprint,\r\n            Urn,\r\n            AdOU,\r\n            PortalUrl \r\n        )\r\n        VALUES(\r\n            @PushTenantId,\r\n            @IndexPartitionId,\r\n            @CurrentCertificateThumbprint,\r\n            @Urn,\r\n            @AdOU,\r\n            @PortalUrl\r\n        )\r\n    END\r\n    ELSE\r\n    BEGIN\r\n        if @IndexPartitionId IS NOT NULL\r\n        BEGIN\r\n            set @StoredIndexPartitionId = @IndexPartitionId\r\n        END\r\n    \r\n        if @CurrentCertificateThumbprint IS NOT NULL\r\n        BEGIN\r\n            set @StoredCurrentCertificateThumbprint = @CurrentCertificateThumbprint\r\n        END\r\n    \r\n        if @Urn IS NOT NULL\r\n        BEGIN\r\n            set @StoredUrn = @Urn\r\n        END\r\n    \r\n        if @AdOU IS NOT NULL\r\n        BEGIN\r\n            set @StoredAdOU = @AdOU\r\n        END\r\n    \r\n        if @PortalUrl IS NOT NULL\r\n        BEGIN\r\n            set @StoredPortalUrl = @PortalUrl\r\n        END\r\n    \r\n    \r\n        UPDATE dbo.MSSContentPushTenants SET\r\n            IndexPartitionId = @StoredIndexPartitionId,\r\n            CurrentCertificateThumbprint = @StoredCurrentCertificateThumbprint,\r\n            Urn = @StoredUrn,\r\n            AdOu = @StoredAdOU,\r\n            PortalUrl = @StoredPortalUrl\r\n            WHERE PushTenantId = @PushTenantId \r\n    END\r\nEND\r\n"))
			{
				sqlCommand2.CommandType = CommandType.Text;
				sqlCommand2.Parameters.AddWithValue("@PushTenantId", tenantInfo.IndexPartitionId);
				sqlCommand2.Parameters.Add(SqlNullableGuid("@IndexPartitionId", tenantInfo.IndexPartitionId));
				sqlCommand2.Parameters.Add(SqlNullableVarChar("@CurrentCertificateThumbprint", 60, tenantInfo.CurrentCertificateThumbprint));
				sqlCommand2.Parameters.Add(SqlNullableNVarChar("@Urn", 128, tenantInfo.Urn));
				sqlCommand2.Parameters.Add(SqlNullableNVarChar("@AdOU", adOuLimit, adOu));
				sqlCommand2.Parameters.Add(SqlNullableNVarChar("@PortalUrl", 128, tenantInfo.PortalUrl));
				sqlCommand2.Parameters.Add(SqlNullableInt("@HybridFeatures", (int)tenantInfo.HybridFeatures, isNull: false));
				searchServiceApplication.SearchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand2);
			}
		}
	}

	public PushTenantInformation2 GetPushTenantInfo(SearchServiceApplication searchServiceApplication, Guid pushTenantId)
	{
		CacheEntry<Guid, PushTenantInformation2> cacheEntry = Get(pushTenantId);
		if (cacheEntry != null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx))
			{
				if (cacheEntry.Value == null)
				{
					ULS.SendTraceTag(6631639u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Push tenant mapping for {0} from cache: not mapped", pushTenantId);
				}
				else
				{
					ULS.SendTraceTag(6631640u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "Push tenant mapping for {0} from cache: {1} ", pushTenantId, cacheEntry.Value.IndexPartitionId);
				}
			}
			return cacheEntry.Value;
		}
		int adOuLimit = GetAdOuLimit(searchServiceApplication);
		PushTenantInformation2 pushTenantInformation = null;
		using (SqlCommand sqlCommand = new SqlCommand("\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSContentPushTenants')\r\n            AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\n  IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSContentPushTenants' AND COLUMN_NAME = 'HybridFeatures')\r\n  BEGIN\r\n    SELECT IndexPartitionId\r\n        ,CurrentCertificateThumbprint\r\n        ,Urn\r\n        ,AdOU\r\n        ,PortalUrl\r\n        ,HybridFeatures\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  END \r\n  ELSE\r\n  BEGIN\r\n      SELECT IndexPartitionId\r\n        ,CurrentCertificateThumbprint\r\n        ,Urn\r\n        ,AdOU\r\n        ,PortalUrl\r\n        ,HybridFeatures = 0\r\n      FROM dbo.MSSContentPushTenants\r\n      WHERE PushTenantId = @PushTenantId\r\n  END\r\nEND\r\n"))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@PushTenantId", pushTenantId);
			using SqlDataReader sqlDataReader = searchServiceApplication.SearchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				PushTenantInformation2 pushTenantInformation2 = new PushTenantInformation2();
				pushTenantInformation2.PushTenantId = pushTenantId;
				pushTenantInformation2.IndexPartitionId = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
				pushTenantInformation2.CurrentCertificateThumbprint = GetNullableString(sqlDataReader, 1);
				pushTenantInformation2.Urn = GetNullableString(sqlDataReader, 2);
				pushTenantInformation2.AdOU = FixupTruncatedAdOu(GetNullableString(sqlDataReader, 3), adOuLimit);
				pushTenantInformation2.PortalUrl = GetNullableString(sqlDataReader, 4);
				pushTenantInformation2.HybridFeatures = (HybridFeaturesFlags)sqlDataReader.GetInt32(5);
				pushTenantInformation = pushTenantInformation2;
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
		{
			if (pushTenantInformation == null)
			{
				ULS.SendTraceTag(6631641u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Push tenant mapping for {0} not found in database", pushTenantId);
			}
			else
			{
				ULS.SendTraceTag(6631642u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Push tenant mapping for {0} from database: {1} ", pushTenantId, pushTenantInformation.IndexPartitionId);
			}
		}
		Update(pushTenantId, pushTenantInformation);
		return pushTenantInformation;
	}
}
