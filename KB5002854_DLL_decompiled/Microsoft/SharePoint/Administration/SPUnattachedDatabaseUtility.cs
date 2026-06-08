using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Microsoft.SharePoint.Administration;

internal class SPUnattachedDatabaseUtility
{
	internal static string PopulateSiteCollection = "\r\nSELECT\r\n    CASE\r\n        WHEN Sites.HostHeader IS NOT NULL AND Webs.FullUrl='' THEN Sites.HostHeader\r\n        WHEN Sites.HostHeader IS NOT NULL THEN Sites.HostHeader + '/' + Webs.FullUrl\r\n        ELSE '/' + Webs.FullUrl\r\n    END as Path\r\nFROM\r\n    Sites,Webs\r\nWHERE\r\n    Sites.Id = Webs.SiteId AND\r\n    ParentWebId IS NULL\r\nORDER BY\r\n    Path";

	internal static string LookupServerRelativeUrl = "\r\nSELECT TOP 1\r\n    CASE\r\n        WHEN Sites.HostHeader IS NOT NULL AND Webs.FullUrl='' THEN Sites.HostHeader\r\n        WHEN Sites.HostHeader IS NOT NULL THEN Sites.HostHeader + '/' + Webs.FullUrl\r\n        ELSE '/' + Webs.FullUrl\r\n    END as Path,\r\nSiteId FROM Sites,Webs WHERE Sites.Id=Webs.SiteId AND ParentWebId IS NULL AND Sites.Id=@Id";

	internal static string LookupSiteId = "\r\nSELECT\r\n    TOP 1 SiteId\r\nFROM\r\n    Sites,Webs\r\nWHERE\r\n   Webs.SiteId = Sites.Id AND\r\n    Webs.ParentWebId IS NULL AND\r\n    Webs.FullUrl=@Path AND\r\n    Sites.HostHeader IS NULL";

	internal static string LookupHostHeaderSiteId = "\r\nSELECT\r\n    TOP 1 SiteId\r\nFROM\r\n    Sites,Webs\r\nWHERE\r\n    Webs.SiteId = Sites.Id AND\r\n    Webs.ParentWebId IS NULL AND\r\n    Webs.FullUrl=@Path AND\r\n    Sites.HostHeader=@HostHeader";

	internal static bool IsHostHeaderUrl(SPWebApplication webApp, Uri fullUrl)
	{
		bool flag = false;
		string value = webApp.GetResponseUri(SPUrlZone.Default).ToString();
		return !fullUrl.AbsoluteUri.StartsWith(value, StringComparison.Ordinal);
	}

	internal static Guid LookupIdContentDatabase(SPContentDatabase database, string serverRelativeUrl)
	{
		Guid result = Guid.Empty;
		string text = serverRelativeUrl;
		string value = null;
		bool flag = false;
		if (text.StartsWith("/", StringComparison.Ordinal))
		{
			text = text.Substring(1, text.Length - 1);
		}
		else
		{
			int num = text.IndexOf("/", StringComparison.OrdinalIgnoreCase);
			if (num == -1)
			{
				value = text;
				text = string.Empty;
			}
			else
			{
				value = text.Substring(0, num);
				text = text.Substring(num + 1);
				if (text == null)
				{
					text = string.Empty;
				}
			}
		}
		if (text.Length > SPConstants.MaximumSiteLength)
		{
			throw new FileNotFoundException(text);
		}
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			bool flag2 = false;
			if (string.IsNullOrEmpty(value))
			{
				sqlCommand.CommandText = LookupSiteId;
			}
			else
			{
				flag2 = true;
				sqlCommand.CommandText = LookupHostHeaderSiteId;
			}
			sqlCommand.CommandType = CommandType.Text;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar, SPConstants.MaximumSiteLength);
			sqlParameter2.Value = text;
			if (flag2)
			{
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@HostHeader", SqlDbType.NVarChar, SPConstants.SiteNameMaxLength);
				sqlParameter3.Value = value;
			}
			using (SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
			{
				if (sqlDataReader.Read())
				{
					result = sqlDataReader.GetGuid(0);
					flag = true;
				}
			}
			if ((int)sqlParameter.Value != 0)
			{
				throw new InvalidOperationException();
			}
		}
		if (!flag)
		{
			throw new FileNotFoundException(text);
		}
		return result;
	}

	internal static string LookupServerRelativeUrlContentDatabase(SPContentDatabase database, Guid siteId)
	{
		string result = null;
		bool flag = false;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = LookupServerRelativeUrl;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = siteId;
			using (SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
			{
				if (sqlDataReader.Read())
				{
					result = sqlDataReader.GetString(0);
					flag = true;
				}
			}
			if ((int)sqlParameter.Value != 0)
			{
				throw new InvalidOperationException();
			}
		}
		if (!flag)
		{
			throw new FileNotFoundException(siteId.ToString());
		}
		return result;
	}
}
