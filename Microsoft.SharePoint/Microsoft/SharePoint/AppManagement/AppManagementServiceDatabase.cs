using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x020038A2 RID: 14498
	[Guid("a7ffd4d1-d755-40c9-a8a0-50d729f10596")]
	internal sealed class AppManagementServiceDatabase : SPScaleOutDatabase
	{
		// Token: 0x1700A8D9 RID: 43225
		// (get) Token: 0x06021987 RID: 137607 RVA: 0x00BB9B08 File Offset: 0x00BB7D08
		private static byte[] MaxPartitionKey
		{
			get
			{
				if (AppManagementServiceDatabase.maxPartitionKey == null)
				{
					lock (AppManagementServiceDatabase.syncObject)
					{
						if (AppManagementServiceDatabase.maxPartitionKey == null)
						{
							int num = SPAppManagementSqlSchema.SchemaLatest.PartitionKeySize - 17;
							AppManagementServiceDatabase.maxPartitionKey = new byte[num];
							for (int i = 0; i < num; i++)
							{
								AppManagementServiceDatabase.maxPartitionKey[i] = byte.MaxValue;
							}
						}
					}
				}
				return AppManagementServiceDatabase.maxPartitionKey;
			}
		}

		// Token: 0x06021988 RID: 137608 RVA: 0x00BB9B88 File Offset: 0x00BB7D88
		[EditorBrowsable(EditorBrowsableState.Never)]
		public AppManagementServiceDatabase()
		{
		}

		// Token: 0x06021989 RID: 137609 RVA: 0x00BB9B90 File Offset: 0x00BB7D90
		internal AppManagementServiceDatabase(SPDatabaseParameters databaseParameters)
			: base(databaseParameters)
		{
			this.NeedsUpgrade = true;
			this.Status = SPObjectStatus.Offline;
		}

		// Token: 0x1700A8DA RID: 43226
		// (get) Token: 0x0602198A RID: 137610 RVA: 0x00BB9BA7 File Offset: 0x00BB7DA7
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceDatabaseTypeName", new object[0]);
			}
		}

		// Token: 0x0602198B RID: 137611 RVA: 0x00BB9BBE File Offset: 0x00BB7DBE
		internal static AppManagementServiceDatabase Create(SPDatabaseParameters databaseParameters)
		{
			return AppManagementServiceDatabase.Create(databaseParameters, false);
		}

		// Token: 0x0602198C RID: 137612 RVA: 0x00BB9BC8 File Offset: 0x00BB7DC8
		internal static AppManagementServiceDatabase Create(SPDatabaseParameters databaseParameters, bool needsWholeDataRange)
		{
			ULS.SendTraceTag(295429U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Ensuring parent db service exists");
			databaseParameters.EnsureServiceInstance();
			ULS.SendTraceTag(295430U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Register new AppManagement service database");
			AppManagementServiceDatabase appManagementServiceDatabase = new AppManagementServiceDatabase(databaseParameters);
			appManagementServiceDatabase.needsWholeDataRange = needsWholeDataRange;
			appManagementServiceDatabase.Update();
			return appManagementServiceDatabase;
		}

		// Token: 0x0602198D RID: 137613 RVA: 0x00BB9C20 File Offset: 0x00BB7E20
		public override void Provision()
		{
			ULS.SendTraceTag(295431U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Verbose, "Provisioning AppManagementServiceDatabase {0}", new object[] { SqlSession.GetConnectionStringForLogging(base.DatabaseConnectionString) });
			this.Status = SPObjectStatus.Provisioning;
			bool exists = base.Exists;
			bool flag = false;
			if (exists)
			{
				flag = base.IsEmpty();
			}
			if (exists && !flag)
			{
				bool flag2 = base.TableExists("AM_LicensedAppInfo");
				if (flag2)
				{
					if (!this.NeedsUpgrade || base.ShouldDeferUpgradeActions)
					{
						goto IL_017D;
					}
					try
					{
						ULS.SendTraceTag(295432U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagement Database contains valid schema, invalidating.");
						this.Invalidate();
						ULS.SendTraceTag(295433U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Upgrading the AppManagement database to present schema.");
						this.NeedsUpgrade = true;
						SPManager instance = SPManager.Instance;
						instance.RunUpgradeSession(this, true);
						ULS.SendTraceTag(295434U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppManagement Database upgraded to present schema.");
						goto IL_017D;
					}
					catch (SPUpgradeException)
					{
						ULS.SendTraceTag(295435U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Upgrade of AppManagement '{0}' failed during DB attach.", new object[] { this.Name });
						throw;
					}
				}
				throw new SPUncleanDatabaseException(this.Name, base.Server.Address);
			}
			ULS.SendTraceTag(295436U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppManagement Database does not exist or exist but is empty, provisioning the database.");
			Dictionary<SPDatabase.DatabaseOptions, bool> dictionary = new Dictionary<SPDatabase.DatabaseOptions, bool>();
			dictionary.Add(SPDatabase.DatabaseOptions.AutoClose, false);
			SPDatabase.Provision(base.DatabaseConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("template\\sql\\appmng.sql"), dictionary);
			this.NeedsUpgrade = false;
			ULS.SendTraceTag(295437U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppManagement Database was provisioned.");
			IL_017D:
			if (this.needsWholeDataRange)
			{
				if (base.GetDataRange() == null)
				{
					base.CreateDataRange(AppManagementServiceDatabase.GenerateCompositeKey(Guid.Empty, 0, Guid.Empty), null);
				}
				this.needsWholeDataRange = false;
			}
			SPProcessIdentity processIdentity = base.Farm.TimerService.ProcessIdentity;
			bool flag3;
			SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(SPServer.Local, out flag3);
			base.GrantAccess(machineRelativeSecurityIdentifier, "db_owner");
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(295438U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Exiting AppManagementServiceDatabase::Provision()");
		}

		// Token: 0x0602198E RID: 137614 RVA: 0x00BB9E3C File Offset: 0x00BB803C
		internal void GrantServiceAndApplicationPoolAccess(AppManagementServiceApplication serviceApp)
		{
			if (serviceApp == null)
			{
				throw new ArgumentNullException("serviceApp");
			}
			SPProcessIdentity processIdentity = base.Farm.TimerService.ProcessIdentity;
			bool flag;
			SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(SPServer.Local, out flag);
			base.GrantAccess(machineRelativeSecurityIdentifier, "db_owner");
			foreach (SecurityIdentifier securityIdentifier in serviceApp.GetDependentProcessAccounts())
			{
				base.GrantAccess(securityIdentifier, "SPDataAccess");
			}
		}

		// Token: 0x0602198F RID: 137615 RVA: 0x00BB9ED4 File Offset: 0x00BB80D4
		public bool IsMatch(SPDatabaseParameters parameters)
		{
			return parameters.Database == this.Name && parameters.Server == base.NormalizedDataSource;
		}

		// Token: 0x06021990 RID: 137616 RVA: 0x00BB9EFC File Offset: 0x00BB80FC
		internal void EnsureApplicationPoolAccess(SecurityIdentifier sid)
		{
			base.GrantAccess(sid, "SPDataAccess");
		}

		// Token: 0x06021991 RID: 137617 RVA: 0x00BB9F0C File Offset: 0x00BB810C
		public override void Unprovision()
		{
			ULS.SendTraceTag(295439U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unprovisioning the AppManagement database.");
			if (base.SqlSession != null)
			{
				base.SqlSession.ClearPool();
			}
			base.Unprovision();
			ULS.SendTraceTag(295440U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppManagement Database unprovisioned.");
		}

		// Token: 0x06021992 RID: 137618 RVA: 0x00BB9F60 File Offset: 0x00BB8160
		public override void Delete()
		{
			ULS.SendTraceTag(295441U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Deleting AppManagment database.");
			if (base.SqlSession != null)
			{
				base.SqlSession.ClearPool();
			}
			base.Delete();
			ULS.SendTraceTag(295442U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppManagement Database deleted.");
		}

		// Token: 0x06021993 RID: 137619 RVA: 0x00BB9FB4 File Offset: 0x00BB81B4
		internal override int GetMoveChunkWeight(long partitionWeightToMove)
		{
			int num = 50;
			if (partitionWeightToMove >= 5000L)
			{
				num = 100;
			}
			return num;
		}

		// Token: 0x06021994 RID: 137620 RVA: 0x00BB9FD4 File Offset: 0x00BB81D4
		private static Guid? ReadGuid(SqlDataReader reader, int index)
		{
			Guid? guid = null;
			if (!reader.IsDBNull(index))
			{
				guid = new Guid?(reader.GetGuid(index));
			}
			return guid;
		}

		// Token: 0x06021995 RID: 137621 RVA: 0x00BBA004 File Offset: 0x00BB8204
		internal static void CopyGuidBytes(Guid guidValue, byte[] compositeKey, ref int targetIndex)
		{
			byte[] array = guidValue.ToByteArray();
			Buffer.BlockCopy(array, 0, compositeKey, targetIndex, 16);
			targetIndex += 16;
		}

		// Token: 0x06021996 RID: 137622 RVA: 0x00BBA02C File Offset: 0x00BB822C
		private static byte[] GenerateCompositeKey(Guid tenantId, byte dataSetType)
		{
			byte[] array = new byte[17];
			int num = 0;
			AppManagementServiceDatabase.CopyGuidBytes(tenantId, array, ref num);
			array[num] = dataSetType;
			return array;
		}

		// Token: 0x06021997 RID: 137623 RVA: 0x00BBA054 File Offset: 0x00BB8254
		private static byte[] GenerateCompositeKey(Guid tenantId, byte dataSetType, Guid partitionKey)
		{
			byte[] array = new byte[33];
			int num = 0;
			AppManagementServiceDatabase.CopyGuidBytes(tenantId, array, ref num);
			array[num++] = dataSetType;
			AppManagementServiceDatabase.CopyGuidBytes(partitionKey, array, ref num);
			return array;
		}

		// Token: 0x06021998 RID: 137624 RVA: 0x00BBA088 File Offset: 0x00BB8288
		private static byte[] GenerateCompositeKey(Guid tenantId, byte dataSetType, byte[] partitionKey)
		{
			byte[] array = new byte[partitionKey.Length + 17];
			int num = 0;
			AppManagementServiceDatabase.CopyGuidBytes(tenantId, array, ref num);
			array[num++] = dataSetType;
			Buffer.BlockCopy(partitionKey, 0, array, 17, partitionKey.Length);
			return array;
		}

		// Token: 0x06021999 RID: 137625 RVA: 0x00BBA0C2 File Offset: 0x00BB82C2
		public static byte[] GenerateMaxCompositeKeyForTenant(Guid tenantId)
		{
			return AppManagementServiceDatabase.GenerateCompositeKey(tenantId, byte.MaxValue, AppManagementServiceDatabase.MaxPartitionKey);
		}

		// Token: 0x0602199A RID: 137626 RVA: 0x00BBA0D4 File Offset: 0x00BB82D4
		public static byte[] GenerateMaxCompositeKeyForTenant(Guid tenantId, AppManagementDataSetType dataSetType)
		{
			return AppManagementServiceDatabase.GenerateCompositeKey(tenantId, (byte)dataSetType, AppManagementServiceDatabase.MaxPartitionKey);
		}

		// Token: 0x0602199B RID: 137627 RVA: 0x00BBA0E3 File Offset: 0x00BB82E3
		public static byte[] GenerateMinCompositeKeyForTenant(Guid tenantId)
		{
			return AppManagementServiceDatabase.GenerateCompositeKey(tenantId, 0);
		}

		// Token: 0x0602199C RID: 137628 RVA: 0x00BBA0EC File Offset: 0x00BB82EC
		public static byte[] GenerateMinCompositeKeyForTenant(Guid tenantId, AppManagementDataSetType dataSetType)
		{
			return AppManagementServiceDatabase.GenerateCompositeKey(tenantId, (byte)dataSetType);
		}

		// Token: 0x0602199D RID: 137629 RVA: 0x00BBA0F6 File Offset: 0x00BB82F6
		public static byte[] GenerateCompositeKey(Guid tenantId, AppManagementDataSetType dataSetType, Guid partitionKey)
		{
			return AppManagementServiceDatabase.GenerateCompositeKey(tenantId, (byte)dataSetType, partitionKey);
		}

		// Token: 0x0602199E RID: 137630 RVA: 0x00BBA104 File Offset: 0x00BB8304
		private static byte[] GenerateCompositeKey(Guid tenantId, byte dataSetType, string partitionKey)
		{
			if (string.IsNullOrEmpty(partitionKey))
			{
				throw new ArgumentNullException("partitionKey");
			}
			byte[] bytes = Encoding.Unicode.GetBytes(partitionKey.ToUpperInvariant());
			if (bytes.Length > 512)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("partitionKey");
			}
			byte[] array = new byte[17 + bytes.Length];
			int num = 0;
			AppManagementServiceDatabase.CopyGuidBytes(tenantId, array, ref num);
			array[num++] = dataSetType;
			Buffer.BlockCopy(bytes, 0, array, num, bytes.Length);
			return array;
		}

		// Token: 0x0602199F RID: 137631 RVA: 0x00BBA176 File Offset: 0x00BB8376
		public static byte[] GenerateCompositeKey(Guid tenantId, AppManagementDataSetType dataSetType, string partitionKey)
		{
			return AppManagementServiceDatabase.GenerateCompositeKey(tenantId, (byte)dataSetType, partitionKey);
		}

		// Token: 0x060219A0 RID: 137632 RVA: 0x00BBA181 File Offset: 0x00BB8381
		public static byte[] GenerateCompositeKey(Guid tenantId, AppManagementDataSetType dataSetType)
		{
			return AppManagementServiceDatabase.GenerateCompositeKey(tenantId, (byte)dataSetType);
		}

		// Token: 0x0401B0CD RID: 110797
		private const string DatabaseSchemaNameString = "AppMng";

		// Token: 0x0401B0CE RID: 110798
		private const int LargeMoveWeightLimit = 5000;

		// Token: 0x0401B0CF RID: 110799
		private const int SmallMoveChunkWeight = 50;

		// Token: 0x0401B0D0 RID: 110800
		private const int LargeMoveChunkWeight = 100;

		// Token: 0x0401B0D1 RID: 110801
		private static byte[] maxPartitionKey;

		// Token: 0x0401B0D2 RID: 110802
		private static object syncObject = new object();

		// Token: 0x0401B0D3 RID: 110803
		[Persisted]
		private bool needsWholeDataRange;
	}
}
