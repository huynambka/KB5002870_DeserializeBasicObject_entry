using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A3D RID: 2621
	internal class SPUnattachedDatabaseUtility
	{
		// Token: 0x06006D48 RID: 27976 RVA: 0x00334188 File Offset: 0x00332388
		internal static bool IsHostHeaderUrl(SPWebApplication webApp, Uri fullUrl)
		{
			string text = webApp.GetResponseUri(SPUrlZone.Default).ToString();
			return !fullUrl.AbsoluteUri.StartsWith(text, StringComparison.Ordinal);
		}

		// Token: 0x06006D49 RID: 27977 RVA: 0x003341B8 File Offset: 0x003323B8
		internal static Guid LookupIdContentDatabase(SPContentDatabase database, string serverRelativeUrl)
		{
			Guid guid = Guid.Empty;
			string text = serverRelativeUrl;
			string text2 = null;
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
					text2 = text;
					text = string.Empty;
				}
				else
				{
					text2 = text.Substring(0, num);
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
				if (string.IsNullOrEmpty(text2))
				{
					sqlCommand.CommandText = SPUnattachedDatabaseUtility.LookupSiteId;
				}
				else
				{
					flag2 = true;
					sqlCommand.CommandText = SPUnattachedDatabaseUtility.LookupHostHeaderSiteId;
				}
				sqlCommand.CommandType = CommandType.Text;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar, SPConstants.MaximumSiteLength);
				sqlParameter2.Value = text;
				if (flag2)
				{
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@HostHeader", SqlDbType.NVarChar, SPConstants.SiteNameMaxLength);
					sqlParameter3.Value = text2;
				}
				using (SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read())
					{
						guid = sqlDataReader.GetGuid(0);
						flag = true;
					}
				}
				int num2 = (int)sqlParameter.Value;
				if (num2 != 0)
				{
					throw new InvalidOperationException();
				}
			}
			if (!flag)
			{
				throw new FileNotFoundException(text);
			}
			return guid;
		}

		// Token: 0x06006D4A RID: 27978 RVA: 0x0033435C File Offset: 0x0033255C
		internal static string LookupServerRelativeUrlContentDatabase(SPContentDatabase database, Guid siteId)
		{
			string text = null;
			bool flag = false;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = SPUnattachedDatabaseUtility.LookupServerRelativeUrl;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier);
				sqlParameter2.Value = siteId;
				using (SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read())
					{
						text = sqlDataReader.GetString(0);
						flag = true;
					}
				}
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			if (!flag)
			{
				throw new FileNotFoundException(siteId.ToString());
			}
			return text;
		}

		// Token: 0x04004021 RID: 16417
		internal static string PopulateSiteCollection = "\r\nSELECT\r\n    CASE\r\n        WHEN Sites.HostHeader IS NOT NULL AND Webs.FullUrl='' THEN Sites.HostHeader\r\n        WHEN Sites.HostHeader IS NOT NULL THEN Sites.HostHeader + '/' + Webs.FullUrl\r\n        ELSE '/' + Webs.FullUrl\r\n    END as Path\r\nFROM\r\n    Sites,Webs\r\nWHERE\r\n    Sites.Id = Webs.SiteId AND\r\n    ParentWebId IS NULL\r\nORDER BY\r\n    Path";

		// Token: 0x04004022 RID: 16418
		internal static string LookupServerRelativeUrl = "\r\nSELECT TOP 1\r\n    CASE\r\n        WHEN Sites.HostHeader IS NOT NULL AND Webs.FullUrl='' THEN Sites.HostHeader\r\n        WHEN Sites.HostHeader IS NOT NULL THEN Sites.HostHeader + '/' + Webs.FullUrl\r\n        ELSE '/' + Webs.FullUrl\r\n    END as Path,\r\nSiteId FROM Sites,Webs WHERE Sites.Id=Webs.SiteId AND ParentWebId IS NULL AND Sites.Id=@Id";

		// Token: 0x04004023 RID: 16419
		internal static string LookupSiteId = "\r\nSELECT\r\n    TOP 1 SiteId\r\nFROM\r\n    Sites,Webs\r\nWHERE\r\n   Webs.SiteId = Sites.Id AND\r\n    Webs.ParentWebId IS NULL AND\r\n    Webs.FullUrl=@Path AND\r\n    Sites.HostHeader IS NULL";

		// Token: 0x04004024 RID: 16420
		internal static string LookupHostHeaderSiteId = "\r\nSELECT\r\n    TOP 1 SiteId\r\nFROM\r\n    Sites,Webs\r\nWHERE\r\n    Webs.SiteId = Sites.Id AND\r\n    Webs.ParentWebId IS NULL AND\r\n    Webs.FullUrl=@Path AND\r\n    Sites.HostHeader=@HostHeader";
	}
}
