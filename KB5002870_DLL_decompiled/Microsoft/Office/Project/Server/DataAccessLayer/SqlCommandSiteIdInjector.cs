using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal static class SqlCommandSiteIdInjector
{
	private static readonly Regex sprocNameMatcher = new Regex("^ [ \\w \\[ \\] ]+ \\. (?<name> MSP_\\S+) $", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace | RegexOptions.CultureInvariant);

	private static readonly HashSet<string> sprocExemptions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"MSP_RETHROW_ERROR", "MSP_ADMIN_ReadServerVersion", "MSP_DAL_GetTableColumnInfo", "MSP_DAL_GetSprocParameterInfo", "MSP_Epm_GetSiteCollectionCount", "MSP_Epm_GenerateReportingViews", "MSP_Epm_DatabaseDropViewIfExists", "MSP_Epm_DatabaseDropViewsWithPattern", "MSP_Epm_DeleteEpmDynamicSingleTenantViews", "MSP_EPM_GetAllColumnPoolTables",
		"MSP_ADMIN_ReadProjectSiteIds", "MSP_GET_DATABASE_USAGE_BY_TABLE", "MSP_GET_ROW_COUNTS_BY_SITE_ID", "MSP_DBQUOTA_SET_QUOTA_USAGE", "MSP_ReadInstalledLanguages", "MSP_ANALYTICS_GetData", "MSP_DIAGNOSTICS_GetData"
	};

	public static void InjectSiteIdParameterIfNeeded(SqlCommand cmd, IProjectServerSqlSession session, Guid? siteId)
	{
		if (cmd.CommandType == CommandType.TableDirect)
		{
			throw new InvalidOperationException("SqlCommands using CommandType.TableDirect are not supported");
		}
		if (!siteId.HasValue)
		{
			EnsureSiteIdIsNotRequired(cmd);
		}
		else
		{
			EnsureSiteIdIsPresent(cmd, session, siteId.Value);
		}
	}

	private static void EnsureSiteIdIsNotRequired(SqlCommand cmd)
	{
		if (cmd.CommandType == CommandType.StoredProcedure && CommandRequiresSiteIdParameter(cmd))
		{
			ULS.SendTraceTag(3221215u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "A sproc requiring a siteId parameter is being called in a SqlSession that has no site affinity.  command={0}", cmd.CommandText);
			throw new InvalidOperationException("A sproc requiring a siteId parameter is being called in a SqlSession that has no site affinity.  SPROC=" + cmd.CommandText);
		}
	}

	private static void EnsureSiteIdIsPresent(SqlCommand cmd, IProjectServerSqlSession session, Guid siteId)
	{
		bool flag = CommandRequiresSiteIdParameter(cmd);
		Guid? siteIdParameterValueFromCallingParameterSetIfPresent = GetSiteIdParameterValueFromCallingParameterSetIfPresent(cmd.Parameters);
		bool hasValue = siteIdParameterValueFromCallingParameterSetIfPresent.HasValue;
		bool flag2 = siteIdParameterValueFromCallingParameterSetIfPresent == siteId;
		if (hasValue && !flag2)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "A siteId parameter is being passed to SQL with an invalid value that does not match the current SqlConnection's associated SiteId.  SPROC={0}, passed SiteId={1}, correct SiteId={2}", new object[3] { cmd.CommandText, siteIdParameterValueFromCallingParameterSetIfPresent.Value, siteId }));
		}
		if (cmd.CommandType == CommandType.StoredProcedure)
		{
			if (flag && !hasValue)
			{
				ULS.SendTraceTag(3221216u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx, "Intercepted SqlCommand is a Sproc call that requires a siteId and has none.  Injecting.  command={0}, siteid={1}", cmd.CommandText, siteId);
				cmd.Parameters.Insert(0, new SqlParameter("@siteId", SqlDbType.UniqueIdentifier)
				{
					Value = siteId
				});
			}
			else if (!flag && hasValue)
			{
				ULS.SendTraceTag(3221217u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx, "Intercepted SqlCommand is a Sproc call that does not require a siteId but has one.  This is possible in an N-1 configuration.  command={0}, siteid={1}", cmd.CommandText, siteId);
			}
		}
		else if (cmd.CommandType == CommandType.Text && flag && !hasValue)
		{
			ULS.SendTraceTag(3413518u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx, "Intercepted SqlCommand is a Text command that requires a siteId and has none.  Injecting.  command={0}, siteid={1}", cmd.CommandText, siteId);
			cmd.Parameters.Insert(0, new SqlParameter("@siteId", SqlDbType.UniqueIdentifier)
			{
				Value = siteId
			});
		}
	}

	private static bool CommandRequiresSiteIdParameter(SqlCommand cmd)
	{
		if (cmd.CommandType == CommandType.StoredProcedure)
		{
			Match match = sprocNameMatcher.Match(cmd.CommandText);
			if (match.Success)
			{
				return !sprocExemptions.Contains(match.Groups["name"].Value);
			}
			return false;
		}
		if (cmd.CommandType == CommandType.Text)
		{
			return cmd.CommandText.IndexOf("@siteId", StringComparison.Ordinal) != -1;
		}
		return false;
	}

	private static Guid? GetSiteIdParameterValueFromCallingParameterSetIfPresent(SqlParameterCollection parameters)
	{
		SqlParameter sqlParameter = (from p in parameters.OfType<SqlParameter>()
			where p.ParameterName == "@siteId"
			select p).FirstOrDefault();
		if (sqlParameter == null)
		{
			return null;
		}
		return sqlParameter.Value as Guid?;
	}
}
