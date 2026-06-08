using System;
using System.Data.SqlClient;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Utilities;

internal static class SspUtility
{
	public static string DefaultDatabaseConnectionString
	{
		get
		{
			string result = null;
			SPWebService contentService = SPWebService.ContentService;
			if ((SPPersistedObject)(object)contentService != (SPPersistedObject)null)
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
				sqlConnectionStringBuilder.DataSource = contentService.DefaultDatabaseInstance.NormalizedDataSource;
				sqlConnectionStringBuilder.InitialCatalog = "master";
				if (string.IsNullOrEmpty(contentService.DefaultDatabaseUsername))
				{
					sqlConnectionStringBuilder.IntegratedSecurity = true;
				}
				else
				{
					sqlConnectionStringBuilder.IntegratedSecurity = false;
					sqlConnectionStringBuilder.UserID = contentService.DefaultDatabaseUsername;
					sqlConnectionStringBuilder.Password = contentService.DefaultDatabasePassword;
				}
				result = sqlConnectionStringBuilder.ConnectionString;
			}
			return result;
		}
	}

	public static string MakeConnectionString(string server, string database, string username, string password)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = server;
		sqlConnectionStringBuilder.InitialCatalog = database;
		if (string.IsNullOrEmpty(username))
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		else
		{
			sqlConnectionStringBuilder.IntegratedSecurity = false;
			sqlConnectionStringBuilder.UserID = username;
			sqlConnectionStringBuilder.Password = password;
		}
		return sqlConnectionStringBuilder.ConnectionString;
	}

	public static string GetTrueErrorMessage(ArgumentException e)
	{
		string message = e.Message;
		int startIndex = message.LastIndexOf(Environment.NewLine, StringComparison.CurrentCulture);
		return message.Remove(startIndex);
	}

	public static string ValidateSspCredentials(string account, string password)
	{
		string result = null;
		if (!string.IsNullOrEmpty(account))
		{
			try
			{
				WindowsSecurity.ValidateCredentials(account, password, throwIfInvalid: true);
			}
			catch (ArgumentException ex)
			{
				result = ex.Message;
			}
			catch (InvalidOperationException ex2)
			{
				result = ex2.Message;
			}
			catch (Exception exceptionCaught)
			{
				result = ErrorUtility.LogExceptionAndMakeShortErrorMessage(exceptionCaught);
			}
		}
		return result;
	}

	private static string ValidateDatabase(string connectionString, DatabaseValidationOptions options, SharedDatabaseType sharedDatabaseType)
	{
		string result = null;
		try
		{
			SharedDatabase.Validate(SPFarm.Local, connectionString, options, sharedDatabaseType);
		}
		catch (ArgumentException ex)
		{
			result = ex.Message;
		}
		catch (InvalidOperationException ex2)
		{
			result = ex2.Message;
		}
		catch (Exception exceptionCaught)
		{
			result = ErrorUtility.LogExceptionAndMakeShortErrorMessage(exceptionCaught);
		}
		return result;
	}

	public static string ValidateNewDatabase(string connectionString)
	{
		return ValidateDatabase(connectionString, DatabaseValidationOptions.Create, SharedDatabaseType.None);
	}

	public static string ValidateExistingDatabase(string connectionString)
	{
		return ValidateDatabase(connectionString, DatabaseValidationOptions.Restore, SharedDatabaseType.None);
	}

	public static string ValidateNewOrExistingDatabase(string connectionString, SharedDatabaseType sharedDatabaseType)
	{
		return ValidateDatabase(connectionString, DatabaseValidationOptions.CreateOrRestore, sharedDatabaseType);
	}
}
