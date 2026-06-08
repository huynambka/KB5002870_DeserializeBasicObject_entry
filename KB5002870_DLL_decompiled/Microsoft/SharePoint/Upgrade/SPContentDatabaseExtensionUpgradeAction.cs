using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

public abstract class SPContentDatabaseExtensionUpgradeAction : SPDatabaseAction
{
	private ISqlSession m_session;

	protected internal override ISqlSession SqlSession => m_session;

	public override void Initialize(object upgradableObject, SPSequence sequence)
	{
		if (upgradableObject == null)
		{
			throw new ArgumentNullException("upgradableObject");
		}
		if (sequence == null)
		{
			throw new ArgumentNullException("sequence");
		}
		SPContentDatabase sPContentDatabase = upgradableObject as SPContentDatabase;
		if (sPContentDatabase == null)
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "UpgradableObjectNotContentDatabase");
			base.Log.ErrorTag(3731532u, text);
			throw new ArgumentException(text);
		}
		m_session = TransactionalSqlSession.GetSession(sPContentDatabase.DatabaseConnectionString);
		base.Initialize(upgradableObject, sequence);
	}

	protected void RunCommand(string sqlCommandText)
	{
		if (m_session == null)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ActionNotInitialized"));
		}
		using SqlCommand sqlCommand = new SqlCommand(sqlCommandText);
		try
		{
			sqlCommand.CommandType = CommandType.Text;
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(3731533u, "Exception running command for extension {0}.\nException: {1}\nSql Command: {2}", GetType().FullName, ex.ToString(), sqlCommandText);
			throw;
		}
	}
}
