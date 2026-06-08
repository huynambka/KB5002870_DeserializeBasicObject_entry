using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal static class SelectSiteHelper
{
	internal enum Scope
	{
		All,
		WebApplication,
		ContentDatabase
	}

	internal static string BreakWords(string text, int maxWordLength)
	{
		if (text == null)
		{
			return null;
		}
		if (maxWordLength <= 0)
		{
			throw new ArgumentException();
		}
		if (text.Length < maxWordLength)
		{
			return text;
		}
		int num = text.Length / maxWordLength;
		StringBuilder stringBuilder = new StringBuilder(text.Length + num * 5);
		int num2 = 0;
		while (num2 < text.Length - maxWordLength)
		{
			bool flag = true;
			int num3 = num2;
			while (num2 - num3 < maxWordLength)
			{
				char c = text[num2];
				num2++;
				stringBuilder.Append(c);
				if (char.IsWhiteSpace(c))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				stringBuilder.Append("<wbr>");
			}
		}
		if (num2 < text.Length)
		{
			stringBuilder.Append(text.Substring(num2));
		}
		return stringBuilder.ToString();
	}

	internal static int GetSiteOffset(string pathSearch, Guid currentApplicationId, Guid currentDatabaseId, bool searchAllDatabases, Scope bestMatchOffsetScope, CollectionType siteCollectionType, out Guid bestMatchSiteId, out Guid bestMatchDatabaseId, out Guid bestMatchApplicationId)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected I4, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected I4, but got Unknown
		SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
		SPSiteMapDatabase val = (SPSiteMapDatabase)(object)((internalSiteMapProviderDatabase is SPSiteMapDatabase) ? internalSiteMapProviderDatabase : null);
		SPSqlCommand obj;
		SqlParameter sqlParameter = default(SqlParameter);
		SqlParameter sqlParameter2 = default(SqlParameter);
		SqlParameter sqlParameter3 = default(SqlParameter);
		SqlParameter sqlParameter4 = default(SqlParameter);
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)val))
		{
			int? num = (int)bestMatchOffsetScope;
			obj = SPStoredProceduresConfig.proc_getSiteBestMatch(searchAllDatabases ? ((Guid?)null) : ((currentDatabaseId != Guid.Empty) ? new Guid?(currentDatabaseId) : ((Guid?)null)), (!searchAllDatabases) ? ((Guid?)null) : ((currentApplicationId != Guid.Empty) ? new Guid?(currentApplicationId) : ((Guid?)null)), pathSearch, num, (int?)(int)siteCollectionType, ref sqlParameter, ref sqlParameter2, ref sqlParameter3, ref sqlParameter4);
		}
		else
		{
			int? num2 = (int)bestMatchOffsetScope;
			obj = SPStoredProceduresSiteMap.proc_getSiteBestMatch(searchAllDatabases ? ((Guid?)null) : ((currentDatabaseId != Guid.Empty) ? new Guid?(currentDatabaseId) : ((Guid?)null)), (!searchAllDatabases) ? ((Guid?)null) : ((currentApplicationId != Guid.Empty) ? new Guid?(currentApplicationId) : ((Guid?)null)), (Guid?)((SPPersistedObject)SPFarm.Local).Id, pathSearch, num2, (int?)(int)siteCollectionType, ref sqlParameter, ref sqlParameter2, ref sqlParameter3, ref sqlParameter4);
		}
		SPSqlCommand val2 = obj;
		try
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val && !val.SupportFarmIdFilterForDualMount)
			{
				val2.Parameters.RemoveAt("@FarmId");
			}
			internalSiteMapProviderDatabase.SqlSession.ExecuteNonQuery(SPSqlCommand.op_Implicit(val2));
			int result = (int)sqlParameter4.Value;
			bestMatchSiteId = ((sqlParameter.Value == DBNull.Value) ? Guid.Empty : ((Guid)sqlParameter.Value));
			bestMatchDatabaseId = ((sqlParameter2.Value == DBNull.Value) ? Guid.Empty : ((Guid)sqlParameter2.Value));
			bestMatchApplicationId = ((sqlParameter3.Value == DBNull.Value) ? Guid.Empty : ((Guid)sqlParameter3.Value));
			return result;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static int GetSiteOffsetUnattachedDB(string pathSearch, out Guid bestMatchSiteId, SPContentDatabase db)
	{
		SqlParameter sqlParameter = default(SqlParameter);
		SqlParameter sqlParameter2 = default(SqlParameter);
		SPSqlCommand val = SPStoredProceduresContent.proc_GetSitecollectionBestMatch(pathSearch, ref sqlParameter, ref sqlParameter2);
		try
		{
			int result = 0;
			bestMatchSiteId = Guid.Empty;
			using (((SPDatabase)db).SqlSession.ExecuteReader(SPSqlCommand.op_Implicit(val), CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection))
			{
				result = ((sqlParameter2.Value == DBNull.Value) ? (-1) : ((int)sqlParameter2.Value));
				bestMatchSiteId = ((sqlParameter.Value == DBNull.Value) ? Guid.Empty : ((Guid)sqlParameter.Value));
			}
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
