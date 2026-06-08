using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Management.Automation;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.SecureStoreService.Server;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class DataMigrater
{
	private DBWriter secureStoreWriter;

	private DBReader ssoReader;

	internal DataMigrater(string ssoConection, string secureStoreConnection, KeyManager keyManager)
	{
		ssoReader = new DBReader(ssoConection);
		secureStoreWriter = new DBWriter(secureStoreConnection, keyManager);
	}

	internal void MigrateApplications(Cmdlet commandShell)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		ssoReader.Initialize();
		try
		{
			using SqlConnection sqlConnection = ssoReader.GetConnection();
			using SqlCommand sqlCommand = CommandBuilder.GetSprocCommandWithoutParameters("dbo.sso_RetrieveApplications", sqlConnection);
			sqlConnection.Open();
			SqlParameter paramReturn = CommandBuilder.SetReturnParameter(sqlCommand.Parameters);
			using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
			{
				while (sqlDataReader.Read())
				{
					string applicationId = null;
					try
					{
						bool isWindowsAppType;
						TargetApplication targetApplication = ssoReader.ReadApplication(sqlDataReader, out applicationId, out isWindowsAppType);
						applicationId = targetApplication.ApplicationId;
						IList<TargetApplicationField> applicationFields = ssoReader.ReadApplicationFields(targetApplication.ApplicationId, isWindowsAppType);
						TargetApplicationClaims applicationClaims = ssoReader.PrepareApplicationClaims(targetApplication);
						string text = secureStoreWriter.CreateApplication(targetApplication, applicationFields, applicationClaims);
						if (text == null)
						{
							commandShell.WriteVerbose(Resources.GetResourceString("ApplicationMigratedMessage", applicationId));
						}
						else
						{
							commandShell.WriteVerbose(Resources.GetResourceString("ApplicationMigratedWithConflictMessage", applicationId, text));
						}
					}
					catch (ArgumentException innerException)
					{
						string resourceString = Resources.GetResourceString("ApplicationDataNotMigratedError", applicationId);
						ErrorRecord val = new ErrorRecord((Exception)(object)new SecureStoreServiceException(resourceString, innerException), string.Empty, (ErrorCategory)6, (object)applicationId);
						commandShell.WriteError(val);
					}
					catch (FaultException<SecureStoreServiceFault> innerException2)
					{
						string resourceString2 = Resources.GetResourceString("ApplicationDataNotMigratedError", applicationId);
						ErrorRecord val2 = new ErrorRecord((Exception)(object)new SecureStoreServiceException(resourceString2, innerException2), string.Empty, (ErrorCategory)6, (object)applicationId);
						commandShell.WriteError(val2);
					}
				}
			}
			Helper.ValidateSqlReturnValue(sqlCommand, paramReturn, null, string.Empty);
		}
		catch (SqlException ex)
		{
			throw new SecureStoreServiceException(Resources.GetResourceString("DataMigrationError", ex.Message), ex);
		}
		catch (InvalidOperationException ex2)
		{
			throw new SecureStoreServiceException(Resources.GetResourceString("DataMigrationError", ex2.Message), ex2);
		}
	}
}
