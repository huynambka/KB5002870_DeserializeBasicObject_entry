using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

internal class DBWriter
{
	private ISecureStoreCryptoProvider cryptoProvider;

	private KeyManager keyManager;

	private string secureStoreConnection;

	internal DBWriter(string connection, KeyManager keyManager)
	{
		secureStoreConnection = connection;
		this.keyManager = keyManager;
		cryptoProvider = new DotNetSecureStoreCryptoProvider();
	}

	internal string CreateApplication(TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims)
	{
		string text = null;
		Guid defaultPartitionId = SPServiceApplicationUtilities.DefaultPartitionId;
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(secureStoreConnection);
			SPSqlCommand createApplicationCommad = CommandBuilder.GetCreateApplicationCommad(defaultPartitionId, application, applicationFields, applicationClaims, cryptoProvider, keyManager.GetChecksum(), keyManager.GetEncryptedMasterKey(), SecureStoreThrottler.MaxTargetAppCountForUnpartionedDb);
			((SqlCommand)createApplicationCommad).Connection = sqlConnection;
			sqlConnection.Open();
			try
			{
				bool flag = false;
				int num = 1;
				do
				{
					((SqlCommand)createApplicationCommad).ExecuteNonQuery();
					flag = DuplicateApplicationFound(createApplicationCommad.ReturnValueParam);
					if (flag)
					{
						text = string.Format(CultureInfo.InstalledUICulture, "{0}_({1})", new object[2]
						{
							application.ApplicationId,
							num++
						});
						createApplicationCommad.Parameters["@ApplicationName"].Value = text;
					}
				}
				while (flag);
				Helper.ValidateSqlReturnValue(createApplicationCommad, createApplicationCommad.ReturnValueParam, null, string.Empty);
				return text;
			}
			finally
			{
				createApplicationCommad.Dispose();
			}
		}
		catch (SqlException ex)
		{
			throw new SecureStoreServiceException(Resources.GetResourceString("DatabaseWriteError", secureStoreConnection, ex.Message), ex);
		}
	}

	private static bool DuplicateApplicationFound(SqlParameter parameter)
	{
		bool result = false;
		if (parameter.Value != null)
		{
			result = (int)parameter.Value == -2140995400;
		}
		return result;
	}
}
