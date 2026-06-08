using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

internal abstract class EnsureSearchDatabaseActionBase : SearchServiceApplicationAction
{
	protected bool TryCreateDatabase(SPDatabaseParameters parameters)
	{
		SqlDatabaseManager sqlDatabaseManager = new SqlDatabaseManager(parameters.Server, parameters.Database, parameters.Username, parameters.Password);
		bool result = true;
		try
		{
			if (!sqlDatabaseManager.Exists)
			{
				((SPAction)this).Log.DebugTag(2474257u, "Creating database '{0}'.", new object[1] { sqlDatabaseManager.FullName });
				sqlDatabaseManager.Create(SqlCollation.Latin1_General_CI_AS_KS_WS);
			}
		}
		catch (SqlException)
		{
			result = false;
		}
		return result;
	}

	protected SPDatabaseParameters GetDatabaseParameters(string whatDatabase)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		SPWebService contentService = SPWebService.ContentService;
		string defaultDatabaseUsername = contentService.DefaultDatabaseUsername;
		string defaultDatabasePassword = contentService.DefaultDatabasePassword;
		string text = string.Format(CultureInfo.InvariantCulture, "Search{0}DBConnectionString", new object[1] { whatDatabase });
		string property = ((SPAction)this).SPSequence.GetProperty(text);
		bool flag = !string.IsNullOrEmpty(property);
		string text2;
		string text3;
		if (!flag)
		{
			text2 = contentService.DefaultDatabaseInstance.NormalizedDataSource;
			text3 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}DB", new object[2]
			{
				((SPPersistedObject)base.SearchApplication).Name,
				whatDatabase
			});
		}
		else
		{
			((SPAction)this).Log.DebugTag(2474258u, string.Format(CultureInfo.InvariantCulture, "Using pre-created search {1} database: {0}", new object[2] { property, whatDatabase }));
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(property);
			text2 = sqlConnectionStringBuilder.DataSource;
			text3 = sqlConnectionStringBuilder.InitialCatalog;
		}
		SPDatabaseParameters val = SPDatabaseParameters.CreateParameters(text3, text2, defaultDatabaseUsername, defaultDatabasePassword, (string)null, (SPDatabaseParameterOptions)(!flag));
		if (!flag && !TryCreateDatabase(val))
		{
			string text4 = string.Format(CultureInfo.InvariantCulture, "Cannot create search {0} database; use config xml to specify connection string of pre-created database", new object[1] { whatDatabase });
			((SPAction)this).Log.ErrorTag(2474259u, text4);
			throw new SPUpgradeException(text4);
		}
		return val;
	}
}
