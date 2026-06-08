using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B9A RID: 2970
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class SPUsageDatabaseSchema
	{
		// Token: 0x06007E21 RID: 32289 RVA: 0x003985AA File Offset: 0x003967AA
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

		// Token: 0x06007E22 RID: 32290 RVA: 0x003985D0 File Offset: 0x003967D0
		internal static string FormatTableColumns(IList<SPColumnDefinition> columns)
		{
			if (columns == null || columns.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPColumnDefinition spcolumnDefinition in columns)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} {1} , ", new object[] { spcolumnDefinition.Name, spcolumnDefinition.TypeName });
			}
			if (stringBuilder.Length > 2)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06007E23 RID: 32291 RVA: 0x00398674 File Offset: 0x00396874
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

		// Token: 0x06007E24 RID: 32292 RVA: 0x003986EE File Offset: 0x003968EE
		internal static bool TypeIsVariable(SqlDbType type)
		{
			return type.ToString().ToUpperInvariant().Contains("VAR");
		}

		// Token: 0x040046CE RID: 18126
		internal const string UsageDatabaseSqlScript = "Template\\sql\\usagedb.sql";

		// Token: 0x040046CF RID: 18127
		internal const string DiagnosticsSqlScript = "Template\\sql\\diagnostics.sql";

		// Token: 0x040046D0 RID: 18128
		internal const string ConfigurationTable = "Configuration";

		// Token: 0x040046D1 RID: 18129
		internal const int HostHeaderMaxSize = 256;

		// Token: 0x040046D2 RID: 18130
		internal const int DirNameMaxSize = 256;

		// Token: 0x040046D3 RID: 18131
		internal const int LeafNameMaxSize = 256;

		// Token: 0x040046D4 RID: 18132
		internal const int UserLoginMaxSize = 300;

		// Token: 0x040046D5 RID: 18133
		internal const int FullUrlMaxSize = 260;

		// Token: 0x040046D6 RID: 18134
		internal const int ServerNameMaxSize = 128;

		// Token: 0x040046D7 RID: 18135
		internal const int WebAppNameMaxSize = 255;

		// Token: 0x040046D8 RID: 18136
		internal const int JobTitleMaxSize = 255;

		// Token: 0x040046D9 RID: 18137
		internal const int ContentTypeIdMaxSize = 1024;

		// Token: 0x040046DA RID: 18138
		internal const int MachineIPv4MaxSize = 16;

		// Token: 0x040046DB RID: 18139
		internal const int MachineIPv6MaxSize = 46;

		// Token: 0x040046DC RID: 18140
		internal const int RequestTypeMaxSize = 16;

		// Token: 0x040046DD RID: 18141
		internal const long UsageDataSizeInBytes = 10000000000000L;

		// Token: 0x040046DE RID: 18142
		internal const long MaxUsageFileSize = 524288L;

		// Token: 0x040046DF RID: 18143
		internal const int QueryStringMaxSize = 512;

		// Token: 0x040046E0 RID: 18144
		internal const int UserAgentMaxSize = 512;

		// Token: 0x040046E1 RID: 18145
		internal const int TableNameMaxSize = 100;

		// Token: 0x040046E2 RID: 18146
		internal const int TableColumnsMaxSize = 3800;

		// Token: 0x040046E3 RID: 18147
		internal const int TableKeysMaxSize = 255;

		// Token: 0x040046E4 RID: 18148
		internal const byte RetentionPolicyMaxDays = 31;

		// Token: 0x040046E5 RID: 18149
		internal const byte RetentionPolicyDefaultDays = 7;

		// Token: 0x040046E6 RID: 18150
		internal const byte RetentionPolicyFileSystemDays = 5;

		// Token: 0x040046E7 RID: 18151
		internal const int ClaimsAuthenticationTimeTypeMaxSize = 60;

		// Token: 0x040046E8 RID: 18152
		internal const int TypeNameMaxSize = 300;

		// Token: 0x040046E9 RID: 18153
		internal const int SessionIdMaxSize = 64;

		// Token: 0x040046EA RID: 18154
		internal const int BrowserMaxSize = 128;

		// Token: 0x040046EB RID: 18155
		internal const int TitleMaxSize = 128;

		// Token: 0x040046EC RID: 18156
		internal const int ExportObjectTypeMaxSize = 64;

		// Token: 0x040046ED RID: 18157
		internal const int CSOMClientTagMaxSize = 32;

		// Token: 0x040046EE RID: 18158
		internal const int ClientServiceActionNameMaxSize = 256;

		// Token: 0x040046EF RID: 18159
		internal const int AppIdMaxSize = 256;

		// Token: 0x040046F0 RID: 18160
		internal const int AppTitleMaxSize = 256;

		// Token: 0x040046F1 RID: 18161
		internal const int AssetIdMaxSize = 16;

		// Token: 0x040046F2 RID: 18162
		internal const int ContentMarketMaxSize = 10;

		// Token: 0x040046F3 RID: 18163
		internal const int ApplicationNameMaxSize = 256;

		// Token: 0x040046F4 RID: 18164
		internal const int IfMatchHeaderMaxSize = 512;

		// Token: 0x040046F5 RID: 18165
		internal const int ContentTypeHeaderMaxSize = 256;

		// Token: 0x040046F6 RID: 18166
		internal const int AcceptHeaderMaxSize = 256;

		// Token: 0x040046F7 RID: 18167
		internal const int HttpMethodMaxSize = 32;

		// Token: 0x040046F8 RID: 18168
		internal const int TagIdMaxSize = 16;

		// Token: 0x040046F9 RID: 18169
		internal const int UserKeyMaxSize = 300;

		// Token: 0x040046FA RID: 18170
		internal const int ContentDatabaseMaxSize = 128;

		// Token: 0x040046FB RID: 18171
		internal const int ThrottlingMaxSize = 128;

		// Token: 0x040046FC RID: 18172
		internal const int CobaltTelemetryMaxSize = 512;

		// Token: 0x040046FD RID: 18173
		internal const int PerfStatsMaxSize = 512;

		// Token: 0x040046FE RID: 18174
		internal const int NAPIStatMaxSize = 256;

		// Token: 0x040046FF RID: 18175
		internal const int EdgeRefStringMaxSize = 128;

		// Token: 0x04004700 RID: 18176
		internal const int SyntheticRequestStringMaxSize = 40;

		// Token: 0x04004701 RID: 18177
		internal const int FileSyncRequestValuesMaxSize = 256;

		// Token: 0x04004702 RID: 18178
		internal const int WopiRequestMaxSize = 32;
	}
}
