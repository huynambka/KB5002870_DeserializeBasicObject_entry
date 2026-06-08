using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[Guid("4E2F2EB2-47CB-4cfc-8AF2-35290498B0D2")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BdcServiceDatabase : SPDatabase
{
	private const string BdcServiceDatabaseSqlScript = "Template\\sql\\Bdc.sql";

	internal override SqlPartitionKey PartitionKey => null;

	public BdcServiceDatabase()
	{
	}

	internal BdcServiceDatabase(SPDatabaseParameters databaseParameters)
		: base(databaseParameters)
	{
	}

	internal static BdcServiceDatabase Create(SPDatabaseParameters databaseParameters)
	{
		ULS.SendTraceTag(962999405u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Ensuring parent db service exists");
		databaseParameters.EnsureServiceInstance();
		ULS.SendTraceTag(962999406u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Registering new BDC service database");
		BdcServiceDatabase bdcServiceDatabase = new BdcServiceDatabase(databaseParameters);
		bdcServiceDatabase.NeedsUpgrade = true;
		try
		{
			bdcServiceDatabase.Update();
			return bdcServiceDatabase;
		}
		catch
		{
			ULS.SendTraceTag(962999407u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Database object already exist with name : {0}", new object[1] { bdcServiceDatabase.Name }));
			throw;
		}
	}

	public override void Provision()
	{
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(962999408u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceDatabase::Provision()");
		Status = SPObjectStatus.Provisioning;
		Update();
		ULS.SendTraceTag(962999409u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning BDC Database with Connection String '{0}'", new object[1] { SqlSession.GetConnectionStringForLogging(base.DatabaseConnectionString) }));
		ULS.SendTraceTag(962999410u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning BDC Database with SQL script at '{0}'", new object[1] { Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\Bdc.sql", 15) }));
		bool flag = false;
		bool exists = base.Exists;
		bool flag2 = false;
		if (exists)
		{
			flag2 = IsEmpty();
			flag = TableExists("AR_MetadataObject");
		}
		if (!exists || (exists && flag2))
		{
			Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
			dictionary.Add(DatabaseOptions.AutoClose, value: false);
			ULS.SendTraceTag(962999411u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database does not exist or exist but is empty, provisioning the database.");
			SPDatabase.Provision(base.DatabaseConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\Bdc.sql", 15), dictionary);
			ULS.SendTraceTag(962999412u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database has been provisioned.");
			NeedsUpgrade = false;
		}
		else
		{
			if (!flag)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Provisioning_CannotUseDB"), new object[2]
				{
					Name,
					base.Server.Address
				}));
			}
			if (NeedsUpgrade && !base.ShouldDeferUpgradeActions)
			{
				try
				{
					ULS.SendTraceTag(962999413u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database contains valid schema, invalidating.");
					Invalidate();
					ULS.SendTraceTag(962999414u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Upgrading the BDC database to present schema.");
					SPManager instance = SPManager.Instance;
					instance.RunUpgradeSession(this, bRecursive: true);
					ULS.SendTraceTag(962999415u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database upgraded to present schema.");
				}
				catch (SPUpgradeException)
				{
					ULS.SendTraceTag(962999416u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Upgrade of Secure Store Database '{0}' failed during DB attach.", Name);
					throw;
				}
			}
		}
		try
		{
			BdcDatabaseRoleManager.AddBdcRolesToDatabase(base.SqlSession);
		}
		catch (SqlException ex2)
		{
			string text = string.Empty;
			SqlErrorCollection errors = ex2.Errors;
			if (errors.Count > 0)
			{
				text = errors[0].Number.ToString(CultureInfo.CurrentCulture);
			}
			if (ex2.Number != 3906)
			{
				throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_SqlException"), new object[1] { text }));
			}
		}
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(962999417u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceDatabase::Provision()");
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(962999418u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unprovisioned the BDC database.");
		if (base.SqlSession != null)
		{
			base.SqlSession.ClearPool();
		}
		base.Unprovision();
		ULS.SendTraceTag(962999600u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database unprovisioned.");
	}

	public override void Delete()
	{
		ULS.SendTraceTag(962999601u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting BDC database.");
		if (base.SqlSession != null)
		{
			base.SqlSession.ClearPool();
		}
		base.Delete();
		ULS.SendTraceTag(962999602u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database deleted.");
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", Resources.ResourceManager.GetString("ApplicationRegistry_BackupRestore_DatabaseTypeName"));
		sPBackupRestoreObject.Information.SetParameter("SPDescription", Resources.ResourceManager.GetString("ApplicationRegistry_BackupRestore_DatabaseTypeDescription"));
	}

	internal bool IsMatch(SPDatabaseParameters databaseParameters)
	{
		bool result = true;
		if (databaseParameters.Database != Name || databaseParameters.Server != base.NormalizedDataSource || databaseParameters.Username != base.Username || databaseParameters.Password != base.Password)
		{
			result = false;
		}
		return result;
	}
}
