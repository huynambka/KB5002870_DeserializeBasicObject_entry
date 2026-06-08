using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Administration;

internal class RichResultsUtils
{
	internal const string ReturnValueName = "ReturnValue";

	internal static Guid getGuidFromString(string strGuid)
	{
		if (string.IsNullOrEmpty(strGuid))
		{
			return Guid.Empty;
		}
		return new Guid(strGuid);
	}

	internal static SqlParameter GetReturnValueParameter()
	{
		SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		return sqlParameter;
	}

	internal static SqlParameter GetParameter(string name, object value)
	{
		return new SqlParameter("@" + name, value);
	}

	internal static void ThrowIfImmutable(bool builtIn)
	{
		if (builtIn)
		{
			throw new InvalidOperationException("built-in objects are immutable");
		}
	}

	internal static void ThrowIfDeleted(bool isDeleted)
	{
		if (isDeleted)
		{
			throw new InvalidOperationException("cannot modify deleted object");
		}
	}

	internal static SqlDataReader ExecuteReader(SqlCommand command, SqlSession sqlSession)
	{
		try
		{
			SqlDataReader result = sqlSession.ExecuteReader(command);
			if (Convert.ToInt32(command.Parameters["@ReturnValue"].Value, CultureInfo.InvariantCulture) != 0)
			{
				ULS.SendTraceTag(132176u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error executing stored procedure " + command.CommandText + ": failed with error: " + command.Parameters["@ReturnValue"].Value.ToString());
				throw new DatabaseException(command.CommandText + " failed with error: " + command.Parameters["@ReturnValue"].Value.ToString());
			}
			return result;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(132177u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error executing stored procedure " + command.CommandText + ": " + Logs.ExceptionInfo((Exception)ex));
			throw;
		}
	}

	internal static void ExecuteNonQuery(SqlCommand command, SqlSession sqlSession)
	{
		try
		{
			sqlSession.ExecuteNonQuery(command);
			if (Convert.ToInt32(command.Parameters["@ReturnValue"].Value, CultureInfo.InvariantCulture) != 0)
			{
				ULS.SendTraceTag(132178u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error executing stored procedure " + command.CommandText + ": failed with error: " + command.Parameters["@ReturnValue"].Value.ToString());
				throw new DatabaseException(command.CommandText + " failed with error: " + command.Parameters["@ReturnValue"].Value.ToString());
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(132179u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error executing stored procedure " + command.CommandText + ": " + Logs.ExceptionInfo((Exception)ex));
			throw;
		}
	}

	internal static void PopulateCommandParameters<T>(SqlCommand command, IList<MemberDescription<T>> members, T instance)
	{
		foreach (MemberDescription<T> member in members)
		{
			member.AddAsInput(command, instance);
		}
		command.Parameters.Add(GetReturnValueParameter());
	}

	internal static SPWeb GetSPWebObjectFromPipeBind(SPWebPipeBind spwebPipeBind)
	{
		//IL_0011: Expected O, but got Unknown
		if (spwebPipeBind == null)
		{
			return null;
		}
		SPWeb val = null;
		try
		{
			return ((SPCmdletPipeBind<SPWeb>)(object)spwebPipeBind).Read();
		}
		catch (SPCmdletPipeBindException ex)
		{
			SPCmdletPipeBindException ex2 = ex;
			ULS.SendTraceTag(132180u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error reading SPWebPipeBind: " + Logs.ExceptionInfo((Exception)(object)ex2));
			throw new UnauthorizedAccessException();
		}
	}

	internal static SPSite GetSPSiteObjectFromPipeBind(SPSitePipeBind spsitePipeBind)
	{
		//IL_0011: Expected O, but got Unknown
		if (spsitePipeBind == null)
		{
			return null;
		}
		SPSite val = null;
		try
		{
			return ((SPCmdletPipeBind<SPSite>)(object)spsitePipeBind).Read();
		}
		catch (SPCmdletPipeBindException ex)
		{
			SPCmdletPipeBindException ex2 = ex;
			ULS.SendTraceTag(132181u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error reading SPSitePipeBind: " + Logs.ExceptionInfo((Exception)(object)ex2));
			throw new UnauthorizedAccessException();
		}
	}

	internal static SearchObjectOwner GetOwnerFromSPWeb(SPWeb web)
	{
		if (web == null)
		{
			return new SearchObjectOwner(SearchObjectLevel.Ssa);
		}
		return new SearchObjectOwner(SearchObjectLevel.SPWeb, web);
	}

	internal static Guid GetGuidForOwnerLevel(SearchObjectOwner owner)
	{
		Guid result = Guid.Empty;
		switch (owner.Level)
		{
		case SearchObjectLevel.SPWeb:
			result = owner.SPWebId;
			break;
		case SearchObjectLevel.SPSite:
			result = owner.SPSiteId;
			break;
		case SearchObjectLevel.SPSiteSubscription:
			result = owner.SPSiteSubscriptionId;
			break;
		}
		return result;
	}

	internal static string ParseManagePropertyMappings(string mappings)
	{
		string empty = string.Empty;
		empty = mappings.Replace("'", "");
		empty = empty.Replace("\"", "");
		string[] array = empty.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Contains(":"))
			{
				int num = array[i].LastIndexOf(':');
				if (num > 0 && num < array[i].Length - 1)
				{
					array[i] = array[i].Substring(num + 1);
				}
			}
			array[i] = array[i].Replace(";", ",");
		}
		return string.Join(",", array);
	}
}
