using System;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

internal abstract class TaxonomyDatabaseAction : SPDatabaseAction
{
	private ISqlSession sqlSession;

	protected MetadataWebServiceDatabase UpgradingMetadataDatabase => ((TaxonomyDatabaseSequence)(object)((SPDatabaseAction)this).SPDatabaseSequence).UpgradingMetadataDatabase;

	protected override ISqlSession SqlSession
	{
		get
		{
			MetadataWebServiceDatabase upgradingMetadataDatabase = UpgradingMetadataDatabase;
			if (sqlSession == null && (SPPersistedObject)(object)upgradingMetadataDatabase != (SPPersistedObject)null)
			{
				sqlSession = (ISqlSession)(object)TransactionalSqlSession.GetSession(((SPDatabase)upgradingMetadataDatabase).DatabaseConnectionString, allowCommit: true, SPFeatureId.SPDatabase_Taxonomy);
			}
			return sqlSession;
		}
	}

	internal static string ConvertScriptToServiceDBNamespace(string sqlScript)
	{
		if (Regex.IsMatch(sqlScript, "[^a-z]dbo\\.|\\[dbo\\]", RegexOptions.IgnoreCase))
		{
			throw new InvalidOperationException();
		}
		string text = sqlScript.Replace("[tax]", "[dbo]");
		if (Regex.IsMatch(text, "[^a-z]tax\\.|\\[tax\\]", RegexOptions.IgnoreCase))
		{
			throw new InvalidOperationException();
		}
		return text;
	}
}
