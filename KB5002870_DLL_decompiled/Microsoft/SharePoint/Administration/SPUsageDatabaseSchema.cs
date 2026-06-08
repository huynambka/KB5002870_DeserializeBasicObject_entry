using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPUsageDatabaseSchema
{
	internal const string UsageDatabaseSqlScript = "Template\\sql\\usagedb.sql";

	internal const string DiagnosticsSqlScript = "Template\\sql\\diagnostics.sql";

	internal const string ConfigurationTable = "Configuration";

	internal const int HostHeaderMaxSize = 256;

	internal const int DirNameMaxSize = 256;

	internal const int LeafNameMaxSize = 256;

	internal const int UserLoginMaxSize = 300;

	internal const int FullUrlMaxSize = 260;

	internal const int ServerNameMaxSize = 128;

	internal const int WebAppNameMaxSize = 255;

	internal const int JobTitleMaxSize = 255;

	internal const int ContentTypeIdMaxSize = 1024;

	internal const int MachineIPv4MaxSize = 16;

	internal const int MachineIPv6MaxSize = 46;

	internal const int RequestTypeMaxSize = 16;

	internal const long UsageDataSizeInBytes = 10000000000000L;

	internal const long MaxUsageFileSize = 524288L;

	internal const int QueryStringMaxSize = 512;

	internal const int UserAgentMaxSize = 512;

	internal const int TableNameMaxSize = 100;

	internal const int TableColumnsMaxSize = 3800;

	internal const int TableKeysMaxSize = 255;

	internal const byte RetentionPolicyMaxDays = 31;

	internal const byte RetentionPolicyDefaultDays = 7;

	internal const byte RetentionPolicyFileSystemDays = 5;

	internal const int ClaimsAuthenticationTimeTypeMaxSize = 60;

	internal const int TypeNameMaxSize = 300;

	internal const int SessionIdMaxSize = 64;

	internal const int BrowserMaxSize = 128;

	internal const int TitleMaxSize = 128;

	internal const int ExportObjectTypeMaxSize = 64;

	internal const int CSOMClientTagMaxSize = 32;

	internal const int ClientServiceActionNameMaxSize = 256;

	internal const int AppIdMaxSize = 256;

	internal const int AppTitleMaxSize = 256;

	internal const int AssetIdMaxSize = 16;

	internal const int ContentMarketMaxSize = 10;

	internal const int ApplicationNameMaxSize = 256;

	internal const int IfMatchHeaderMaxSize = 512;

	internal const int ContentTypeHeaderMaxSize = 256;

	internal const int AcceptHeaderMaxSize = 256;

	internal const int HttpMethodMaxSize = 32;

	internal const int TagIdMaxSize = 16;

	internal const int UserKeyMaxSize = 300;

	internal const int ContentDatabaseMaxSize = 128;

	internal const int ThrottlingMaxSize = 128;

	internal const int CobaltTelemetryMaxSize = 512;

	internal const int PerfStatsMaxSize = 512;

	internal const int NAPIStatMaxSize = 256;

	internal const int EdgeRefStringMaxSize = 128;

	internal const int SyntheticRequestStringMaxSize = 40;

	internal const int FileSyncRequestValuesMaxSize = 256;

	internal const int WopiRequestMaxSize = 32;

	internal static string GetTrimmedValue(string value, int size)
	{
		if (!string.IsNullOrEmpty(value) && value.Length > size)
		{
			return value.Substring(0, size);
		}
		if (value != null)
		{
			return value;
		}
		return string.Empty;
	}

	internal static string FormatTableColumns(IList<SPColumnDefinition> columns)
	{
		if (columns == null || columns.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPColumnDefinition column in columns)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} {1} , ", new object[2] { column.Name, column.TypeName });
		}
		if (stringBuilder.Length > 2)
		{
			stringBuilder.Remove(stringBuilder.Length - 2, 2);
		}
		return stringBuilder.ToString();
	}

	internal static string FormatTableKeys(string[] keys)
	{
		if (keys == null || keys.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < keys.Length; i++)
		{
			stringBuilder.Append(keys[i]);
			stringBuilder.Append(" ");
			stringBuilder.Append(keys[i]);
			stringBuilder.Append(" , ");
		}
		if (stringBuilder.Length > 2)
		{
			stringBuilder.Remove(stringBuilder.Length - 2, 2);
		}
		return stringBuilder.ToString();
	}

	internal static bool TypeIsVariable(SqlDbType type)
	{
		return type.ToString().ToUpperInvariant().Contains("VAR");
	}
}
