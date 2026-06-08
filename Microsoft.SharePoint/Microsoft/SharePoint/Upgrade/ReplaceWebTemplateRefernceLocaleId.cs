using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B7 RID: 12727
	[TargetSchemaVersion("16.0.5.0")]
	internal class ReplaceWebTemplateRefernceLocaleId : SPContentDatabaseAction2
	{
		// Token: 0x17009D22 RID: 40226
		// (get) Token: 0x0601E6CB RID: 124619 RVA: 0x00A7A6C9 File Offset: 0x00A788C9
		public override string Description
		{
			get
			{
				return "Replace webTemplate reference localeId";
			}
		}

		// Token: 0x0601E6CC RID: 124620 RVA: 0x00A7A6D0 File Offset: 0x00A788D0
		public override void Upgrade()
		{
			this.UpdateWebTemplate();
		}

		// Token: 0x0601E6CD RID: 124621 RVA: 0x00A7A6D8 File Offset: 0x00A788D8
		private void UpdateWebTemplate()
		{
			Dictionary<int, int> languageReplacementMapping = SPWebTemplate.LanguageReplacementMapping;
			SPGlobalAdmin spglobalAdmin = new SPGlobalAdmin();
			List<int> list = new List<int>();
			foreach (object obj in spglobalAdmin.InstalledLanguages)
			{
				SPLanguage splanguage = (SPLanguage)obj;
				list.Add(splanguage.LCID);
			}
			List<int> list2 = new List<int>();
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(string.Format(this.sqlGetWebUseOldLcid, 3098, 2074)))
			{
				SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					list2.Add(sqlDataReader.GetInt32(0));
					list2.Add(sqlDataReader.GetInt32(1));
				}
				sqlDataReader.Close();
			}
			foreach (int num in languageReplacementMapping.Keys)
			{
				if (list2.Contains(num) && !list.Contains(languageReplacementMapping[num]))
				{
					base.Log.ErrorTag(22040604U, string.Format("Replacing web template fails, web(s) exist in content database using language LCID {0} but {1} language package is not installed", num, languageReplacementMapping[num]));
					throw new SPUpgradeException(string.Format("Replacing web template fails, web(s) exist in content database using language LCID {0} but {1} language package is not installed", num, languageReplacementMapping[num]));
				}
			}
			using (SqlCommand sqlCommand2 = SPSqlCommandFactory.Make(string.Format(this.sqlReplaceWebTemplateLcid, new object[] { 3098, 10266, 2074, 9242 })))
			{
				this.SqlSession.ExecuteNonQuery(sqlCommand2);
			}
		}

		// Token: 0x0401930C RID: 103180
		private string sqlReplaceWebTemplateLcid = "UPDATE AllWebs\r\nSET [Language] = (CASE WHEN [Language] = {0} Then {1}\r\n                       WHEN [Language] = {2} Then {3}\r\n\t\t\t\t\t   ELSE [Language]\r\n\t\t\t    END),\r\n\t[Locale] =  (CASE  WHEN [Locale] = {0} Then {1}\r\n                       WHEN [Locale] = {2} Then {3}\r\n\t\t\t\t\t   ELSE [Locale]\r\n\t\t\t    END)\r\nFROM [AllWebs]\r\nINNER JOIN [AllSites] ON [AllWebs].[SiteId] = [AllSites].[Id]\r\nWHERE ([AllWebs].[Language] = {0} or [AllWebs].[Language] = {2} or [AllWebs].[Locale] = {0} or [AllWebs].[Locale] = {2})\r\nAND CAST(SUBSTRING([AllSites].[PlatformVersion], 0, CHARINDEX('.', [AllSites].[PlatformVersion])) as int) = 15";

		// Token: 0x0401930D RID: 103181
		private string sqlGetWebUseOldLcid = "SELECT DISTINCT [AllWebs].[Language],[AllWebs].[Locale] \r\nFROM [AllWebs]\r\nINNER JOIN [AllSites] ON [AllWebs].[SiteId] = [AllSites].[Id]\r\nWHERE ([AllWebs].[Language] = {0} or [AllWebs].[Language] = {1} or [AllWebs].[Locale] = {0} or [AllWebs].[Locale] = {1})\r\nAND CAST(SUBSTRING([AllSites].[PlatformVersion], 0, CHARINDEX('.', [AllSites].[PlatformVersion])) as int) = 15";
	}
}
