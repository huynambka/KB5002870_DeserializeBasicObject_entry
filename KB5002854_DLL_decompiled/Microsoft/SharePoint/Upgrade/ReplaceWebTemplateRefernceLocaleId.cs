using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal class ReplaceWebTemplateRefernceLocaleId : SPContentDatabaseAction2
{
	private string sqlReplaceWebTemplateLcid = "UPDATE AllWebs\r\nSET [Language] = (CASE WHEN [Language] = {0} Then {1}\r\n                       WHEN [Language] = {2} Then {3}\r\n\t\t\t\t\t   ELSE [Language]\r\n\t\t\t    END),\r\n\t[Locale] =  (CASE  WHEN [Locale] = {0} Then {1}\r\n                       WHEN [Locale] = {2} Then {3}\r\n\t\t\t\t\t   ELSE [Locale]\r\n\t\t\t    END)\r\nFROM [AllWebs]\r\nINNER JOIN [AllSites] ON [AllWebs].[SiteId] = [AllSites].[Id]\r\nWHERE ([AllWebs].[Language] = {0} or [AllWebs].[Language] = {2} or [AllWebs].[Locale] = {0} or [AllWebs].[Locale] = {2})\r\nAND CAST(SUBSTRING([AllSites].[PlatformVersion], 0, CHARINDEX('.', [AllSites].[PlatformVersion])) as int) = 15";

	private string sqlGetWebUseOldLcid = "SELECT DISTINCT [AllWebs].[Language],[AllWebs].[Locale] \r\nFROM [AllWebs]\r\nINNER JOIN [AllSites] ON [AllWebs].[SiteId] = [AllSites].[Id]\r\nWHERE ([AllWebs].[Language] = {0} or [AllWebs].[Language] = {1} or [AllWebs].[Locale] = {0} or [AllWebs].[Locale] = {1})\r\nAND CAST(SUBSTRING([AllSites].[PlatformVersion], 0, CHARINDEX('.', [AllSites].[PlatformVersion])) as int) = 15";

	public override string Description => "Replace webTemplate reference localeId";

	public override void Upgrade()
	{
		UpdateWebTemplate();
	}

	private void UpdateWebTemplate()
	{
		Dictionary<int, int> languageReplacementMapping = SPWebTemplate.LanguageReplacementMapping;
		SPGlobalAdmin sPGlobalAdmin = new SPGlobalAdmin();
		List<int> list = new List<int>();
		foreach (SPLanguage installedLanguage in sPGlobalAdmin.InstalledLanguages)
		{
			list.Add(installedLanguage.LCID);
		}
		List<int> list2 = new List<int>();
		using (SqlCommand command = SPSqlCommandFactory.Make(string.Format(sqlGetWebUseOldLcid, 3098, 2074)))
		{
			SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				list2.Add(sqlDataReader.GetInt32(0));
				list2.Add(sqlDataReader.GetInt32(1));
			}
			sqlDataReader.Close();
		}
		foreach (int key in languageReplacementMapping.Keys)
		{
			if (list2.Contains(key) && !list.Contains(languageReplacementMapping[key]))
			{
				base.Log.ErrorTag(22040604u, $"Replacing web template fails, web(s) exist in content database using language LCID {key} but {languageReplacementMapping[key]} language package is not installed");
				throw new SPUpgradeException($"Replacing web template fails, web(s) exist in content database using language LCID {key} but {languageReplacementMapping[key]} language package is not installed");
			}
		}
		using SqlCommand command2 = SPSqlCommandFactory.Make(string.Format(sqlReplaceWebTemplateLcid, 3098, 10266, 2074, 9242));
		SqlSession.ExecuteNonQuery(command2);
	}
}
