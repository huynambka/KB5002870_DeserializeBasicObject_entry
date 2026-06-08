using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web.Management;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("55c40bde-4bc1-404e-af7d-9719dcf837c6")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SessionStateDatabase : SPDatabase
{
	private SqlSession _sqlSession;

	private SqlSession SqlSession
	{
		get
		{
			if (_sqlSession == null)
			{
				ULS.SendTraceTag(1651275829u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "Getting new Sql session: {0}", SqlSession.GetConnectionStringForLogging(((SPDatabase)this).DatabaseConnectionString));
				_sqlSession = SqlSession.GetSession(((SPDatabase)this).DatabaseConnectionString, SPFeatureId.SPDatabase_StateDatabase);
			}
			return _sqlSession;
		}
	}

	[Obsolete("This constructor is reserved for use by SharePoint.")]
	public SessionStateDatabase()
	{
	}

	internal SessionStateDatabase(SPDatabaseParameters parameters)
		: base(parameters)
	{
		ULS.SendTraceTag(946562420u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateDatabase() called.");
		ThrowIfNonFarmAdministrator();
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
	}

	internal void GrantAccessInternal(SecurityIdentifier sid)
	{
		ULS.SendTraceTag(946562421u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "GrantAccessInternal({0}): Granting to DB {1}", sid.ToString(), ((SPPersistedObject)this).Name);
		((SPDatabase)this).GrantAccess(sid, "db_owner");
	}

	public override void Provision()
	{
		ULS.SendTraceTag(946562422u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateDatabase.Provision() called.");
		ThrowIfNonFarmAdministrator();
		Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
		dictionary.Add((DatabaseOptions)2, value: false);
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(((SPDatabase)this).DatabaseConnectionString);
		SPDatabase.Provision(sqlConnectionStringBuilder, (TextReader)new StringReader(""), dictionary);
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(946562423u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateDatabase: Executing Session State database script in database '{0}'.", ((SPPersistedObject)this).Name);
		SetupSessionStateTables(sqlConnectionStringBuilder.InitialCatalog, SqlSession);
	}

	private void ThrowIfNonFarmAdministrator()
	{
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(1651275830u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateDatabase.ThrowIfNonFarmAdministrator ({0}): Attempting to access farm admin restricted mode.", ((SPPersistedObject)this).Name);
			throw new SecurityException();
		}
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(946562426u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateDatabase: Unprovision() called.");
		ThrowIfNonFarmAdministrator();
		((SPDatabase)this).Unprovision();
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		((SPPersistedObject)this).Update();
	}

	public override void Update()
	{
		((SPDatabase)this).Update();
		ULS.SendTraceTag(1718891828u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "SessionStateDatabase.Update() called (ConnectionString: {0})", ((SPDatabase)this).DatabaseConnectionString);
	}

	private static void SetupSessionStateTables(string databaseName, SqlSession sqlSession)
	{
		ULS.SendTraceTag(946562609u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateDatabase.SetupSessionStateTables({0}): Executing.", databaseName);
		GetSessionStateInstallScripts(databaseName, out var deleteJobScript, out var addJobCategoryScript, out var deleteExpiredSessionScript, out var mainScript);
		ExecuteScript(sqlSession, deleteJobScript, ignoreSqlExceptionException: true);
		ExecuteScript(sqlSession, mainScript, ignoreSqlExceptionException: false);
		ExecuteScript(sqlSession, addJobCategoryScript, ignoreSqlExceptionException: true);
		ExecuteScript(sqlSession, deleteExpiredSessionScript, ignoreSqlExceptionException: true);
		ULS.SendTraceTag(946562610u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateDatabase.SetupSessionStateTables({0}): Completed.", databaseName);
	}

	internal bool HasUncleanedExpiredSessions()
	{
		using (SqlCommand command = new SqlCommand("\r\n                SELECT Count([SessionId])\r\n                FROM [dbo].[ASPStateTempSessions]\r\n                WHERE [Expires] < DateAdd(s, -300, GETUTCDATE())\r\n            "))
		{
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
			if (sqlDataReader.Read() && sqlDataReader.FieldCount > 0)
			{
				int? num = sqlDataReader[0] as int?;
				if (num.HasValue && num > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void GetSessionStateInstallScripts(string databaseName, out string deleteJobScript, out string addJobCategoryScript, out string deleteExpiredSessionScript, out string mainScript)
	{
		ULS.SendTraceTag(1651275831u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "Getting Session State install scripts");
		deleteJobScript = string.Empty;
		addJobCategoryScript = string.Empty;
		deleteExpiredSessionScript = string.Empty;
		string text = SqlServices.GenerateSessionStateScripts(install: true, SessionStateType.Custom, databaseName);
		Regex regex = new Regex("(?s:\\/\\* Drop the DeleteExpiredSessions_Job \\*\\/.+?\\bGO\\b)");
		Match match = regex.Match(text);
		if (match.Success)
		{
			deleteJobScript = match.Value;
			text = regex.Replace(text, string.Empty);
		}
		Regex regex2 = new Regex("(?s:\\/\\* Create the job to delete expired sessions \\*\\/.+?\\bGO\\b.+?\\bGO\\b)");
		Match match2 = regex2.Match(text);
		if (match2.Success)
		{
			string value = match2.Value;
			Regex regex3 = new Regex("(?s:.+?\\bGO\\b)");
			Match match3 = regex3.Match(value);
			if (match3.Success)
			{
				addJobCategoryScript = match3.Value;
				deleteExpiredSessionScript = value.Substring(addJobCategoryScript.Length);
			}
			text = regex2.Replace(text, string.Empty);
		}
		mainScript = text;
	}

	private static void ExecuteScript(SqlSession session, string sqlScript, bool ignoreSqlExceptionException)
	{
		if (string.IsNullOrEmpty(sqlScript))
		{
			ULS.SendTraceTag(946562611u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateDatabase: Missing SqlScript.");
			return;
		}
		string tempFileName = Path.GetTempFileName();
		try
		{
			using (StreamWriter streamWriter = new StreamWriter(tempFileName))
			{
				streamWriter.Write(sqlScript);
			}
			session.ExecuteScript(tempFileName);
		}
		catch (SqlException)
		{
			if (ignoreSqlExceptionException)
			{
				ULS.SendTraceTag(946562613u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "==== This is expected SqlException, Ignoring it.==== ");
				return;
			}
			throw;
		}
		finally
		{
			try
			{
				File.Delete(tempFileName);
			}
			catch (IOException)
			{
			}
		}
	}
}
