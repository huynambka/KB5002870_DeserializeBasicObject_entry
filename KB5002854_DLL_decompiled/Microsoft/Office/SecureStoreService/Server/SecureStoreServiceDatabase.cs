using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SecureStoreService.Server;

[Guid("F65B989F-444E-4AF2-8CAC-1C8F50E378B3")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceDatabase : SPDatabase
{
	private SqlDatabaseManager manager;

	private SqlSession sqlSession;

	private object syncRoot = new object();

	private SecureStoreServiceApplication serviceApplication;

	internal byte[] Checksum
	{
		get
		{
			GetEncryptedMasterKey(out var _, out var _, out var checksum, out var _);
			return checksum;
		}
	}

	internal SqlDatabaseManager Manager
	{
		get
		{
			if (manager == null)
			{
				manager = SqlDatabaseManager.FromConnectionString(((SPDatabase)this).DatabaseConnectionString);
			}
			return manager;
		}
	}

	internal bool MasterSecretKeyExists
	{
		get
		{
			try
			{
				GetEncryptedMasterKey(out var encryptedMasterKey, out var initializationVector, out var _, out var _);
				if (encryptedMasterKey == null || initializationVector == null)
				{
					return false;
				}
				return true;
			}
			catch (SecureStoreServiceException ex)
			{
				ULS.SendTraceTag(8009411u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "MasterSecretKeyExists threw exception: {0}.", ex);
				return false;
			}
		}
	}

	internal SqlSession SqlSession
	{
		get
		{
			if (sqlSession == null)
			{
				lock (syncRoot)
				{
					if (sqlSession == null)
					{
						sqlSession = new SqlSession(((SPDatabase)this).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
					}
				}
			}
			return sqlSession;
		}
	}

	internal SecureStoreServiceApplication ServiceApplication
	{
		get
		{
			if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
			{
				serviceApplication = GetServiceApplication();
			}
			return serviceApplication;
		}
	}

	public SecureStoreServiceDatabase()
	{
	}

	private SecureStoreServiceDatabase(SPDatabaseParameters databaseParameters)
		: base(databaseParameters)
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)2;
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)Resources.ResourceManager.GetString("SecureStore_BR_DatabaseTypeName"));
		val.Information.SetParameter("SPDescription", (object)Resources.ResourceManager.GetString("SecureStore_BR_DatabaseDescription"));
	}

	public override void Delete()
	{
		ULS.SendTraceTag(1714842231u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Deleting database.");
		if (sqlSession != null)
		{
			sqlSession.ClearPool();
		}
		((SPPersistedObject)this).Delete();
		ULS.SendTraceTag(1714842232u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Database deleted.");
	}

	public override void Provision()
	{
		ULS.SendTraceTag(1714842220u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Provisioning started for SecureStoreServiceDatabase.");
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
		bool flag = false;
		bool exists = Manager.Exists;
		bool flag2 = false;
		if (exists)
		{
			flag2 = Manager.IsEmpty;
			flag = Manager.ExistsTable("SSSSecretMasterKey");
		}
		if (!exists || (exists && flag2))
		{
			Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
			dictionary.Add((DatabaseOptions)2, value: false);
			ULS.SendTraceTag(1714842221u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Database does not exist or exist but is empty, provisioning the database.");
			SPDatabase.Provision(((SPDatabase)this).DatabaseConnectionString, SPUtility.GetCurrentGenericSetupPath("Template\\sql\\SecureStoreDb.sql"), dictionary);
			ULS.SendTraceTag(1714842222u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Database has been provisioned.");
			SqlSession.ClearPool();
			((SPPersistedUpgradableObject)this).NeedsUpgrade = false;
		}
		else
		{
			if (!flag)
			{
				ULS.SendTraceTag(1714842227u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Database is not acceptable for use");
				throw new SecureStoreServiceException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("SharedService_Error_DatabaseUnusable"), new object[2]
				{
					((SPPersistedObject)this).Name,
					((SPDatabase)this).Server.Address
				}));
			}
			if (((SPPersistedUpgradableObject)this).NeedsUpgrade && !((SPPersistedUpgradableObject)this).ShouldDeferUpgradeActions && !((SPDatabase)this).ShouldSkipUpgradeForHigherSchemaVersion)
			{
				try
				{
					ULS.SendTraceTag(1714842223u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Database contains valid schema, invalidating.");
					((SPPersistedUpgradableObject)this).Invalidate();
					ULS.SendTraceTag(1714842224u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Upgrading the database to present schema.");
					SPManager instance = SPManager.Instance;
					instance.RunUpgradeSession((IUpgradable)(object)this, true);
					ULS.SendTraceTag(1714842225u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Database upgraded to present schema.");
				}
				catch (SPUpgradeException)
				{
					ULS.SendTraceTag(1714842226u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Upgrade of Secure Store Database '{0}' failed during DB attach.", ((SPPersistedObject)this).Name);
					throw;
				}
			}
		}
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(1714842228u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Provisioning done for SecureStoreServiceDatabase.");
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(1714842229u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unprovisioned the database.");
		((SPPersistedObject)this).Status = (SPObjectStatus)3;
		((SPPersistedObject)this).Update();
		if (sqlSession != null)
		{
			sqlSession.ClearPool();
		}
		((SPDatabase)this).Unprovision();
		((SPPersistedObject)this).Status = (SPObjectStatus)2;
		((SPPersistedObject)this).Update();
		ULS.SendTraceTag(1714842230u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Database unprovisioned.");
	}

	internal static SecureStoreServiceDatabase Create(SPDatabaseParameters databaseParameters)
	{
		ArgumentValidator.Validate<SPDatabaseParameters>(databaseParameters, "databaseParameters");
		databaseParameters.EnsureServiceInstance();
		SecureStoreServiceDatabase secureStoreServiceDatabase = new SecureStoreServiceDatabase(databaseParameters);
		((SPPersistedUpgradableObject)secureStoreServiceDatabase).NeedsUpgrade = true;
		return secureStoreServiceDatabase;
	}

	internal void GetEncryptedMasterKey(out byte[] encryptedMasterKey, out byte[] initializationVector, out byte[] checksum, out int version)
	{
		encryptedMasterKey = null;
		initializationVector = null;
		checksum = null;
		version = 0;
		bool flag = false;
		SqlCommand masterSecretKeyCommand = CommandBuilder.GetMasterSecretKeyCommand();
		SqlParameter sqlParameter = CommandBuilder.SetReturnParameter(masterSecretKeyCommand.Parameters);
		try
		{
			using (masterSecretKeyCommand)
			{
				SqlSession.ExecuteNonQuery(masterSecretKeyCommand);
			}
			if (sqlParameter.Value != null && (int)sqlParameter.Value == -2140991484)
			{
				flag = true;
			}
		}
		catch (SqlException ex)
		{
			flag = true;
			ULS.SendTraceTag(1714842218u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Unexpected exception while executing the sqlcommand : '{0}'.", ex);
		}
		if (!flag)
		{
			try
			{
				encryptedMasterKey = (byte[])masterSecretKeyCommand.Parameters["@EncryptedKey"].Value;
				initializationVector = (byte[])masterSecretKeyCommand.Parameters["@IV"].Value;
				checksum = (byte[])masterSecretKeyCommand.Parameters["@CheckSum"].Value;
				version = (int)masterSecretKeyCommand.Parameters["@Version"].Value;
			}
			catch (SqlException ex2)
			{
				flag = true;
				ULS.SendTraceTag(1714842219u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Unexpected exception while reading the key/iv/checksum from database : '{0}'.", ex2);
			}
		}
		if (flag)
		{
			throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SecureStore_KM_MasterSecretKeyNotPresent"));
		}
	}

	internal void GrantAccess(string name)
	{
		if (SqlSession.IsSqlAzure)
		{
			return;
		}
		ArgumentValidator.Validate(name, "name");
		try
		{
			if (!Manager.HasAccess(name))
			{
				Manager.GrantAccess(name);
			}
			Manager.AddRoleMember("SPDataAccess", name);
		}
		catch
		{
			ULS.SendTraceTag(811456u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Failed to grant access to application pool account. Ignore this message if using SQL authentication.");
			if (string.IsNullOrEmpty(name))
			{
				throw;
			}
		}
	}

	internal bool IsMatch(SPDatabaseParameters databaseParameters)
	{
		ArgumentValidator.Validate<SPDatabaseParameters>(databaseParameters, "databaseParameters");
		bool result = true;
		if (databaseParameters.Database != ((SPPersistedObject)this).Name || databaseParameters.Server != ((SPDatabase)this).NormalizedDataSource || databaseParameters.Username != ((SPDatabase)this).Username || databaseParameters.Password != ((SPDatabase)this).Password)
		{
			result = false;
		}
		return result;
	}

	internal void RevokeAccess(string name)
	{
		if (!SqlSession.IsSqlAzure)
		{
			ArgumentValidator.Validate(name, "name");
			if (Manager.HasAccess(name))
			{
				Manager.RevokeAccess(name);
			}
		}
	}

	internal void SetMasterSecretKey(byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, out int version)
	{
		SetMasterSecretKey(encryptedMasterKey, initializationVector, checksum, SqlSession, out version);
	}

	internal void SetMasterSecretKey(byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, SqlSession session, out int version)
	{
		ArgumentValidator.Validate(session, "session");
		if (encryptedMasterKey == null || encryptedMasterKey.Length == 0)
		{
			throw new ArgumentException("encryptedMasterKey");
		}
		if (initializationVector == null || initializationVector.Length == 0)
		{
			throw new ArgumentException("encryptedMasterKey");
		}
		if (checksum == null || checksum.Length == 0)
		{
			throw new ArgumentException("encryptedMasterKey");
		}
		SqlCommand setMasterSecretKeyCommand = CommandBuilder.GetSetMasterSecretKeyCommand(encryptedMasterKey, initializationVector, checksum);
		using (setMasterSecretKeyCommand)
		{
			session.ExecuteNonQuery(setMasterSecretKeyCommand);
			version = (int)setMasterSecretKeyCommand.Parameters["@Version"].Value;
		}
	}

	private SecureStoreServiceApplication GetServiceApplication()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return null;
		}
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)local.Services)
		{
			if (!((SPPersistedObject)(object)item != (SPPersistedObject)null))
			{
				continue;
			}
			foreach (SPServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)item.Applications)
			{
				SecureStoreServiceApplication secureStoreServiceApplication = item2 as SecureStoreServiceApplication;
				if ((SPPersistedObject)(object)secureStoreServiceApplication != (SPPersistedObject)null)
				{
					SecureStoreServiceDatabase database = secureStoreServiceApplication.Database;
					if ((SPPersistedObject)(object)database != (SPPersistedObject)null && ((SPPersistedObject)database).Id == ((SPPersistedObject)this).Id)
					{
						return secureStoreServiceApplication;
					}
				}
			}
		}
		return null;
	}
}
