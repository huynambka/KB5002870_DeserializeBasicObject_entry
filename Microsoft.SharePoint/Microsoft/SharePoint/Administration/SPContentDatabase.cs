using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Xml;
using AbsBlobStore;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007ED RID: 2029
	[Guid("3D4F5451-1735-48bb-B920-76C1EC240B1D")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPContentDatabase : SPDatabase, IDatabaseSnapshotRestore, IMigratable, ISPWorkItemHost
	{
		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x06004F99 RID: 20377 RVA: 0x0026AF26 File Offset: 0x00269126
		private Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x06004F9A RID: 20378 RVA: 0x0026AF90 File Offset: 0x00269190
		internal static bool ContentDBShouldUseDboAccount
		{
			get
			{
				if (SPContentDatabase.m_ShouldUseDboAccount == null)
				{
					bool keyExists = false;
					Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
					{
						try
						{
							using (Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEFarmCredentials, true))
							{
								keyExists = true;
							}
						}
						catch (SecurityException)
						{
						}
					});
					ULS.SendTraceTag(4466832U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "SPDatabase.ShouldUseDboAccount(): return {0}", new object[] { keyExists.ToString(CultureInfo.InvariantCulture) });
					SPContentDatabase.m_ShouldUseDboAccount = new bool?(keyExists);
				}
				return SPContentDatabase.m_ShouldUseDboAccount.Value;
			}
		}

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x06004F9B RID: 20379 RVA: 0x0026B012 File Offset: 0x00269212
		internal override bool ShouldUseDboAccount
		{
			get
			{
				if (!SPKillSwitch.IsActivated(new Guid("2d642334-6979-43ce-90ab-572e204c23ab"), "11/10/2017", "ShouldUseDboAccount for non-content dbs"))
				{
					return base.ShouldUseDboAccount;
				}
				return SPContentDatabase.ContentDBShouldUseDboAccount;
			}
		}

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x06004F9C RID: 20380 RVA: 0x0026B03C File Offset: 0x0026923C
		public bool CanBeProcessedByTimerJobs
		{
			get
			{
				return this.m_CachedResult = SPContentDatabaseLockManager.CheckCanProcessContentDatabase(this, false);
			}
		}

		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x06004F9D RID: 20381 RVA: 0x0026B059 File Offset: 0x00269259
		// (set) Token: 0x06004F9E RID: 20382 RVA: 0x0026B061 File Offset: 0x00269261
		internal int AddFlags
		{
			get
			{
				return this.m_addFlags;
			}
			set
			{
				this.m_addFlags = value;
			}
		}

		// Token: 0x170015AB RID: 5547
		// (get) Token: 0x06004F9F RID: 20383 RVA: 0x0026B06A File Offset: 0x0026926A
		public bool IsAttachedToFarm
		{
			get
			{
				return this.m_IsAttachedToFarm;
			}
		}

		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x06004FA0 RID: 20384 RVA: 0x0026B072 File Offset: 0x00269272
		public bool ExistsInFarm
		{
			get
			{
				return this.m_ExistsInFarm;
			}
		}

		// Token: 0x170015AD RID: 5549
		// (get) Token: 0x06004FA1 RID: 20385 RVA: 0x0026B07A File Offset: 0x0026927A
		public new string Server
		{
			get
			{
				return base.ServiceInstance.NormalizedDataSource;
			}
		}

		// Token: 0x170015AE RID: 5550
		// (get) Token: 0x06004FA2 RID: 20386 RVA: 0x0026B087 File Offset: 0x00269287
		// (set) Token: 0x06004FA3 RID: 20387 RVA: 0x0026B08F File Offset: 0x0026928F
		public SPServiceInstance SearchServiceInstance
		{
			get
			{
				return this.m_SearchServiceInstance;
			}
			set
			{
				this.m_SearchServiceInstance = value;
			}
		}

		// Token: 0x170015AF RID: 5551
		// (get) Token: 0x06004FA4 RID: 20388 RVA: 0x0026B098 File Offset: 0x00269298
		// (set) Token: 0x06004FA5 RID: 20389 RVA: 0x0026B0A0 File Offset: 0x002692A0
		public SPTimerServiceInstance PreferredTimerServiceInstance
		{
			get
			{
				return this.m_preferredTimerServiceInstance;
			}
			set
			{
				this.m_preferredTimerServiceInstance = value;
			}
		}

		// Token: 0x170015B0 RID: 5552
		// (get) Token: 0x06004FA6 RID: 20390 RVA: 0x0026B0AC File Offset: 0x002692AC
		internal override SqlPartitionKey PartitionKey
		{
			get
			{
				return new SqlPartitionKey(Guid.Empty, Guid.Parse("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF"))
				{
					PartitionType = SqlPartitionType.Unspecified
				};
			}
		}

		// Token: 0x170015B1 RID: 5553
		// (get) Token: 0x06004FA7 RID: 20391 RVA: 0x0026B0D6 File Offset: 0x002692D6
		internal override bool SecurityOnOperationCheck
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170015B2 RID: 5554
		// (get) Token: 0x06004FA8 RID: 20392 RVA: 0x0026B0D9 File Offset: 0x002692D9
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("ContentDatabaseTypeName", new object[0]);
			}
		}

		// Token: 0x170015B3 RID: 5555
		// (get) Token: 0x06004FA9 RID: 20393 RVA: 0x0026B0EC File Offset: 0x002692EC
		public int CurrentSiteCount
		{
			get
			{
				if (!this.m_IsAttachedToFarm)
				{
					return this.UnattachedSiteCount();
				}
				if (this.m_nCurrentSiteCount == -1)
				{
					SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
					this.m_nCurrentSiteCount = this.GetSiteCountFromDb(internalSiteMapProviderDatabase);
				}
				return this.m_nCurrentSiteCount;
			}
		}

		// Token: 0x06004FAA RID: 20394 RVA: 0x0026B130 File Offset: 0x00269330
		internal int GetSiteCountFromDb(SPDatabase db)
		{
			int num;
			using (SPSqlCommand spsqlCommand = ((db is SPSiteMapDatabase) ? SPStoredProceduresSiteMap.proc_getSiteCount(new Guid?(base.Id)) : SPStoredProceduresConfig.proc_getSiteCount(new Guid?(base.Id))))
			{
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read())
					{
						num = sqlDataReader.GetInt32(0);
					}
					else
					{
						num = 0;
					}
				}
			}
			return num;
		}

		// Token: 0x170015B4 RID: 5556
		// (get) Token: 0x06004FAB RID: 20395 RVA: 0x0026B1C4 File Offset: 0x002693C4
		// (set) Token: 0x06004FAC RID: 20396 RVA: 0x0026B21C File Offset: 0x0026941C
		internal Guid DatabaseId
		{
			get
			{
				if (this.m_DatabaseId == Guid.Empty)
				{
					try
					{
						string databaseInformation = this.GetDatabaseInformation("Id");
						if (databaseInformation != null)
						{
							this.m_DatabaseId = new Guid(databaseInformation);
						}
					}
					catch (FormatException)
					{
					}
				}
				return this.m_DatabaseId;
			}
			set
			{
				if (value != Guid.Empty)
				{
					this.SetDatabaseInformation("Id", value.ToString());
				}
				this.m_DatabaseId = value;
			}
		}

		// Token: 0x170015B5 RID: 5557
		// (get) Token: 0x06004FAD RID: 20397 RVA: 0x0026B24A File Offset: 0x0026944A
		// (set) Token: 0x06004FAE RID: 20398 RVA: 0x0026B252 File Offset: 0x00269452
		internal int PartitionBucketId
		{
			get
			{
				return this.m_PartitionBucketId;
			}
			set
			{
				this.m_PartitionBucketId = value;
			}
		}

		// Token: 0x170015B6 RID: 5558
		// (get) Token: 0x06004FAF RID: 20399 RVA: 0x0026B25B File Offset: 0x0026945B
		// (set) Token: 0x06004FB0 RID: 20400 RVA: 0x0026B27C File Offset: 0x0026947C
		internal string AlternateAccessMappingXml
		{
			get
			{
				if (this.m_AlternateAccessMappingXml == null)
				{
					this.m_AlternateAccessMappingXml = this.GetDatabaseInformation("AlternateAccessMappingXml");
				}
				return this.m_AlternateAccessMappingXml;
			}
			set
			{
				this.SetDatabaseInformation("AlternateAccessMappingXml", value);
				this.m_AlternateAccessMappingXml = value;
			}
		}

		// Token: 0x170015B7 RID: 5559
		// (get) Token: 0x06004FB1 RID: 20401 RVA: 0x0026B294 File Offset: 0x00269494
		// (set) Token: 0x06004FB2 RID: 20402 RVA: 0x0026B2F0 File Offset: 0x002694F0
		public uint ConcurrentSiteUpgradeSessionLimit
		{
			get
			{
				if (this.m_ConcurrentSiteUpgradeSessionLimit == null)
				{
					try
					{
						string databaseInformation = this.GetDatabaseInformation("ConcurrentSiteUpgradeSessionLimit");
						this.m_ConcurrentSiteUpgradeSessionLimit = new uint?(uint.Parse(databaseInformation, CultureInfo.InvariantCulture));
					}
					catch (FormatException)
					{
					}
				}
				return this.m_ConcurrentSiteUpgradeSessionLimit.Value;
			}
			set
			{
				this.SetDatabaseInformation("ConcurrentSiteUpgradeSessionLimit", value.ToString(CultureInfo.InvariantCulture));
				this.m_ConcurrentSiteUpgradeSessionLimit = new uint?(value);
			}
		}

		// Token: 0x170015B8 RID: 5560
		// (get) Token: 0x06004FB3 RID: 20403 RVA: 0x0026B315 File Offset: 0x00269515
		// (set) Token: 0x06004FB4 RID: 20404 RVA: 0x0026B322 File Offset: 0x00269522
		public string LastSweepSyncChangeToken
		{
			get
			{
				return this.GetDatabaseInformation("_System_LastSweepSyncChangeToken");
			}
			set
			{
				this.SetDatabaseInformation("_System_LastSweepSyncChangeToken", value);
			}
		}

		// Token: 0x170015B9 RID: 5561
		// (get) Token: 0x06004FB5 RID: 20405 RVA: 0x0026B330 File Offset: 0x00269530
		// (set) Token: 0x06004FB6 RID: 20406 RVA: 0x0026B33D File Offset: 0x0026953D
		public string LastProfileSyncChangeToken
		{
			get
			{
				return this.GetDatabaseInformation("_System_LastProfileSyncChangeToken");
			}
			set
			{
				this.SetDatabaseInformation("_System_LastProfileSyncChangeToken", value);
			}
		}

		// Token: 0x170015BA RID: 5562
		// (get) Token: 0x06004FB7 RID: 20407 RVA: 0x0026B34B File Offset: 0x0026954B
		// (set) Token: 0x06004FB8 RID: 20408 RVA: 0x0026B358 File Offset: 0x00269558
		public string LastMembershipSyncChangeToken
		{
			get
			{
				return this.GetDatabaseInformation("_System_LastMembershipSyncChangeToken");
			}
			set
			{
				this.SetDatabaseInformation("_System_LastMembershipSyncChangeToken", value);
			}
		}

		// Token: 0x170015BB RID: 5563
		// (get) Token: 0x06004FB9 RID: 20409 RVA: 0x0026B368 File Offset: 0x00269568
		// (set) Token: 0x06004FBA RID: 20410 RVA: 0x0026B3BC File Offset: 0x002695BC
		public bool SkipOrphanCheck
		{
			get
			{
				string databaseInformation = this.GetDatabaseInformation("_SkipOrphanCheck_Until_Time");
				if (!string.IsNullOrEmpty(databaseInformation))
				{
					try
					{
						DateTime dateTime = Convert.ToDateTime(databaseInformation, CultureInfo.InvariantCulture);
						return DateTime.UtcNow <= dateTime;
					}
					catch (FormatException)
					{
					}
					return false;
				}
				return false;
			}
			set
			{
				string text = (value ? DateTime.UtcNow.AddHours(20.0) : DateTime.MinValue).ToString(CultureInfo.InvariantCulture);
				this.SetDatabaseInformation("_SkipOrphanCheck_Until_Time", text);
			}
		}

		// Token: 0x170015BC RID: 5564
		// (get) Token: 0x06004FBB RID: 20411 RVA: 0x0026B403 File Offset: 0x00269603
		public override bool IsReadOnly
		{
			get
			{
				return base.IsReadOnly || this.LogicalReadOnly;
			}
		}

		// Token: 0x170015BD RID: 5565
		// (get) Token: 0x06004FBC RID: 20412 RVA: 0x0026B415 File Offset: 0x00269615
		// (set) Token: 0x06004FBD RID: 20413 RVA: 0x0026B42A File Offset: 0x0026962A
		internal bool LogicalReadOnly
		{
			get
			{
				return !string.IsNullOrEmpty(this.GetDatabaseInformation("_LogicalReadOnly"));
			}
			set
			{
				this.SetDatabaseInformation("_LogicalReadOnly", value ? "1" : null);
				this.Update();
			}
		}

		// Token: 0x170015BE RID: 5566
		// (get) Token: 0x06004FBE RID: 20414 RVA: 0x0026B448 File Offset: 0x00269648
		// (set) Token: 0x06004FBF RID: 20415 RVA: 0x0026B51C File Offset: 0x0026971C
		internal bool SkipDrainInlineStreamUntilTomorrow
		{
			get
			{
				string databaseInformation = this.GetDatabaseInformation("_SkipDrainStreamUntilTomorrow");
				if (!string.IsNullOrEmpty(databaseInformation))
				{
					string[] array = databaseInformation.Split(new char[] { ';' });
					string text = array[0];
					try
					{
						DateTime dateTime = Convert.ToDateTime(text, CultureInfo.InvariantCulture);
						if (DateTime.UtcNow <= dateTime)
						{
							return true;
						}
						ULS.SendTraceTag(6416159U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ABS Draining for Database {0} was skipped because it is being processed currently by another machine in the farm. Locked until {1}", new object[] { this.Name, text });
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(6416160U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining for Database {0} failed to translate the datetime {1} into a datetime format", new object[] { this.Name, text });
					}
					return false;
				}
				return false;
			}
			set
			{
				this.LockForDrain(value, 0L);
			}
		}

		// Token: 0x06004FC0 RID: 20416 RVA: 0x0026B528 File Offset: 0x00269728
		internal void LockForDrain(bool fLock, long bytesDrained)
		{
			string text = string.Concat(new object[]
			{
				(fLock ? DateTime.UtcNow.AddHours(1.0) : DateTime.UtcNow.AddYears(-1)).ToString(CultureInfo.InvariantCulture),
				';',
				Environment.MachineName,
				";",
				ULS.CorrelationGetVisibleID().ToString(),
				";",
				bytesDrained.ToString(CultureInfo.InvariantCulture)
			});
			this.SetDatabaseInformation("_SkipDrainStreamUntilTomorrow", text);
		}

		// Token: 0x170015BF RID: 5567
		// (get) Token: 0x06004FC1 RID: 20417 RVA: 0x0026B5DC File Offset: 0x002697DC
		internal DateTime SkipDrainInlineStreamExpires
		{
			get
			{
				string text = this.GetDatabaseInformation("_SkipDrainStreamUntilTomorrow");
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Split(new char[] { ';' })[0];
					try
					{
						return Convert.ToDateTime(text, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
					}
				}
				return DateTime.MinValue;
			}
		}

		// Token: 0x06004FC2 RID: 20418 RVA: 0x0026B640 File Offset: 0x00269840
		internal void LockForAbsLocatorValidation(bool lockForProcessing, long blobsProcessed)
		{
			DateTime dateTime = (lockForProcessing ? DateTime.UtcNow.AddHours(1.0) : DateTime.UtcNow.AddYears(-1));
			this.LockForAbsLocatorValidationUntilTime(dateTime, blobsProcessed);
		}

		// Token: 0x06004FC3 RID: 20419 RVA: 0x0026B680 File Offset: 0x00269880
		internal void LockForAbsLocatorValidationUntilTime(DateTime expirationTime, long blobsProcessed)
		{
			DateTime dateTime = expirationTime;
			string text = string.Join(";", new string[]
			{
				dateTime.ToString(CultureInfo.InvariantCulture),
				Environment.MachineName,
				ULS.CorrelationGetVisibleID().ToString(),
				blobsProcessed.ToString(CultureInfo.InvariantCulture)
			});
			this.SetDatabaseInformation("_SkipAbsLocatorValidationStreamUntilTomorrow", text);
		}

		// Token: 0x170015C0 RID: 5568
		// (get) Token: 0x06004FC4 RID: 20420 RVA: 0x0026B6EC File Offset: 0x002698EC
		internal DateTime SkipAbsLocatorValidationStreamExpires
		{
			get
			{
				string text = this.GetDatabaseInformation("_SkipAbsLocatorValidationStreamUntilTomorrow");
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Split(new char[] { ';' })[0];
					try
					{
						return Convert.ToDateTime(text, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
					}
				}
				return DateTime.MinValue;
			}
		}

		// Token: 0x170015C1 RID: 5569
		// (get) Token: 0x06004FC5 RID: 20421 RVA: 0x0026B750 File Offset: 0x00269950
		// (set) Token: 0x06004FC6 RID: 20422 RVA: 0x0026B7C4 File Offset: 0x002699C4
		internal bool UseNonClusterIndexForABSLocatorValidation
		{
			get
			{
				if (!this.SupportsDefaultValueForAbsLocator)
				{
					return false;
				}
				string databaseInformation = this.GetDatabaseInformation("_UseClusterIndexForABSLocatorDate");
				if (!string.IsNullOrEmpty(databaseInformation))
				{
					try
					{
						return Convert.ToBoolean(databaseInformation, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(19714703U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "We could not parse {0} into a boolean, so returning false", new object[] { databaseInformation });
					}
					return false;
				}
				return false;
			}
			set
			{
				string text = value.ToString(CultureInfo.InvariantCulture);
				this.SetDatabaseInformation("_UseClusterIndexForABSLocatorDate", text);
			}
		}

		// Token: 0x170015C2 RID: 5570
		// (get) Token: 0x06004FC7 RID: 20423 RVA: 0x0026B7EA File Offset: 0x002699EA
		// (set) Token: 0x06004FC8 RID: 20424 RVA: 0x0026B7F7 File Offset: 0x002699F7
		public DateTime LastGroupSyncTime
		{
			get
			{
				return this.GetLastSyncTime("_System_LastGroupSyncTime");
			}
			set
			{
				this.SetLastSyncTime("_System_LastGroupSyncTime", value);
			}
		}

		// Token: 0x170015C3 RID: 5571
		// (get) Token: 0x06004FC9 RID: 20425 RVA: 0x0026B805 File Offset: 0x00269A05
		// (set) Token: 0x06004FCA RID: 20426 RVA: 0x0026B812 File Offset: 0x00269A12
		public DateTime LastProfileSyncTime
		{
			get
			{
				return this.GetLastSyncTime("_System_LastProfileSyncTime");
			}
			set
			{
				this.SetLastSyncTime("_System_LastProfileSyncTime", value);
			}
		}

		// Token: 0x170015C4 RID: 5572
		// (get) Token: 0x06004FCB RID: 20427 RVA: 0x0026B820 File Offset: 0x00269A20
		// (set) Token: 0x06004FCC RID: 20428 RVA: 0x0026B82D File Offset: 0x00269A2D
		public DateTime LastLanguageAndRegionSyncTime
		{
			get
			{
				return this.GetLastSyncTime("_System_LastLanguageAndRegionSyncTime");
			}
			set
			{
				this.SetLastSyncTime("_System_LastLanguageAndRegionSyncTime", value);
			}
		}

		// Token: 0x06004FCD RID: 20429 RVA: 0x0026B83C File Offset: 0x00269A3C
		private void SetLastSyncTime(string key, DateTime value)
		{
			if (value == DateTime.MinValue)
			{
				this.SetDatabaseInformation(key, string.Empty);
				return;
			}
			if (value.Kind == DateTimeKind.Local && !TimeZoneInfo.Local.IsInvalidTime(value))
			{
				value = TimeZoneInfo.ConvertTimeToUtc(value);
			}
			else if (value.Kind == DateTimeKind.Unspecified)
			{
				value = DateTime.SpecifyKind(value, DateTimeKind.Utc);
			}
			string text = value.ToString("O", CultureInfo.InvariantCulture);
			this.SetDatabaseInformation(key, text);
		}

		// Token: 0x06004FCE RID: 20430 RVA: 0x0026B8B0 File Offset: 0x00269AB0
		private DateTime GetLastSyncTime(string key)
		{
			string databaseInformation = this.GetDatabaseInformation(key);
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				try
				{
					DateTime dateTime = Convert.ToDateTime(databaseInformation, CultureInfo.InvariantCulture);
					if (dateTime.Kind == DateTimeKind.Local && !TimeZoneInfo.Local.IsInvalidTime(dateTime))
					{
						dateTime = TimeZoneInfo.ConvertTimeToUtc(dateTime, TimeZoneInfo.Local);
					}
					else if (dateTime.Kind == DateTimeKind.Unspecified)
					{
						dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
					}
					return dateTime;
				}
				catch (FormatException)
				{
				}
			}
			return DateTime.MinValue;
		}

		// Token: 0x170015C5 RID: 5573
		// (get) Token: 0x06004FCF RID: 20431 RVA: 0x0026B930 File Offset: 0x00269B30
		// (set) Token: 0x06004FD0 RID: 20432 RVA: 0x0026B93E File Offset: 0x00269B3E
		internal bool AbsLocatorPopulationEnabled
		{
			get
			{
				return this.GetBoolValue("_AbsLocatorPopulationEnabled", true);
			}
			set
			{
				this.SetBoolValue("_AbsLocatorPopulationEnabled", value);
			}
		}

		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06004FD1 RID: 20433 RVA: 0x0026B94C File Offset: 0x00269B4C
		// (set) Token: 0x06004FD2 RID: 20434 RVA: 0x0026B95A File Offset: 0x00269B5A
		internal bool DrainingToAbsTimerJobEnabled
		{
			get
			{
				return this.GetBoolValue("_start_draintoabs_TimerJob", true);
			}
			set
			{
				this.SetBoolValue("_start_draintoabs_TimerJob", value);
			}
		}

		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06004FD3 RID: 20435 RVA: 0x0026B968 File Offset: 0x00269B68
		// (set) Token: 0x06004FD4 RID: 20436 RVA: 0x0026B976 File Offset: 0x00269B76
		internal bool EnableCompressionJob
		{
			get
			{
				return this.GetBoolValue("_EnableCompressionJob", false);
			}
			set
			{
				this.SetBoolValue("_EnableCompressionJob", value);
			}
		}

		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06004FD5 RID: 20437 RVA: 0x0026B984 File Offset: 0x00269B84
		// (set) Token: 0x06004FD6 RID: 20438 RVA: 0x0026B9B5 File Offset: 0x00269BB5
		internal bool EnableDirectWriteToAbs
		{
			get
			{
				if (this._enableDirectWriteToAbs == null)
				{
					this._enableDirectWriteToAbs = new bool?(this.GetBoolValue("_EnableDirectWriteToAbs", true));
				}
				return this._enableDirectWriteToAbs.Value;
			}
			set
			{
				this.SetBoolValue("_EnableDirectWriteToAbs", value);
			}
		}

		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x06004FD7 RID: 20439 RVA: 0x0026B9C3 File Offset: 0x00269BC3
		// (set) Token: 0x06004FD8 RID: 20440 RVA: 0x0026B9F4 File Offset: 0x00269BF4
		internal bool EnableNonContentDirectWriteToAbs
		{
			get
			{
				if (this._enableNonContentDirectWriteToAbs == null)
				{
					this._enableNonContentDirectWriteToAbs = new bool?(this.GetBoolValue("_EnableDirectNonContentWriteToAbs", true));
				}
				return this._enableNonContentDirectWriteToAbs.Value;
			}
			set
			{
				this.SetBoolValue("_EnableDirectNonContentWriteToAbs", value);
			}
		}

		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x06004FD9 RID: 20441 RVA: 0x0026BA02 File Offset: 0x00269C02
		// (set) Token: 0x06004FDA RID: 20442 RVA: 0x0026BA10 File Offset: 0x00269C10
		internal bool IncrementalBlobDeleteEnablePopulateDeadBlobs
		{
			get
			{
				return this.GetBoolValue("IncrementalBlobDelete_EnablePopulateDeadBlobs", false);
			}
			set
			{
				this.SetBoolValue("IncrementalBlobDelete_EnablePopulateDeadBlobs", value);
			}
		}

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x06004FDB RID: 20443 RVA: 0x0026BA1E File Offset: 0x00269C1E
		// (set) Token: 0x06004FDC RID: 20444 RVA: 0x0026BA2C File Offset: 0x00269C2C
		internal bool IncrementalBlobDeleteEnableTimerJob
		{
			get
			{
				return this.GetBoolValue("IncrementalBlobDelete_EnableTimerJob", true);
			}
			set
			{
				this.SetBoolValue("IncrementalBlobDelete_EnableTimerJob", value);
			}
		}

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x06004FDD RID: 20445 RVA: 0x0026BA3A File Offset: 0x00269C3A
		// (set) Token: 0x06004FDE RID: 20446 RVA: 0x0026BA48 File Offset: 0x00269C48
		internal bool IncrementalBlobDeleteEnableDeadBlobDeletion
		{
			get
			{
				return this.GetBoolValue("IncrementalBlobDelete_EnableDeadBlobDeletion", false);
			}
			set
			{
				this.SetBoolValue("IncrementalBlobDelete_EnableDeadBlobDeletion", value);
			}
		}

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06004FDF RID: 20447 RVA: 0x0026BA56 File Offset: 0x00269C56
		// (set) Token: 0x06004FE0 RID: 20448 RVA: 0x0026BA68 File Offset: 0x00269C68
		internal int IncrementalBlobDeleteBatchSize
		{
			get
			{
				return this.GetIntDatabaseInformation("IncrementalBlobDelete_BatchSize", 1000);
			}
			set
			{
				this.SetIntDatabaseInformation("IncrementalBlobDelete_BatchSize", value);
			}
		}

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06004FE1 RID: 20449 RVA: 0x0026BA76 File Offset: 0x00269C76
		// (set) Token: 0x06004FE2 RID: 20450 RVA: 0x0026BA84 File Offset: 0x00269C84
		internal int IncrementalBlobDeleteEval1PeriodDays
		{
			get
			{
				return this.GetIntDatabaseInformation("IncrementalBlobDelete_Eval1PeriodDays", 7);
			}
			set
			{
				this.SetIntDatabaseInformation("IncrementalBlobDelete_Eval1PeriodDays", value);
			}
		}

		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06004FE3 RID: 20451 RVA: 0x0026BA92 File Offset: 0x00269C92
		// (set) Token: 0x06004FE4 RID: 20452 RVA: 0x0026BAA0 File Offset: 0x00269CA0
		internal bool IncrementalBlobDeleteKeepSkippedBlobs
		{
			get
			{
				return this.GetBoolValue("IncrementalBlobDelete_KeepSkippedBlobs", false);
			}
			set
			{
				this.SetBoolValue("IncrementalBlobDelete_KeepSkippedBlobs", value);
			}
		}

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x06004FE5 RID: 20453 RVA: 0x0026BAB8 File Offset: 0x00269CB8
		// (set) Token: 0x06004FE6 RID: 20454 RVA: 0x0026BB24 File Offset: 0x00269D24
		internal Guid[] IncrementalBlobDeleteIncludeSiteIds
		{
			get
			{
				string databaseInformation = this.GetDatabaseInformation("IncrementalBlobDelete_IncludeSiteIds");
				if (!string.IsNullOrEmpty(databaseInformation))
				{
					return (from s in databaseInformation.Split(new char[] { ',' })
						select Guid.Parse(s)).ToArray<Guid>();
				}
				return null;
			}
			set
			{
				if (value != null && value.Any<Guid>())
				{
					this.SetDatabaseInformation("IncrementalBlobDelete_IncludeSiteIds", string.Join(",", value.Select<Guid, string>((Guid g) => g.ToString("D"))));
					return;
				}
				this.SetDatabaseInformation("IncrementalBlobDelete_IncludeSiteIds", null);
			}
		}

		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x06004FE7 RID: 20455 RVA: 0x0026BB8C File Offset: 0x00269D8C
		// (set) Token: 0x06004FE8 RID: 20456 RVA: 0x0026BBF8 File Offset: 0x00269DF8
		internal Guid[] IncrementalBlobDeleteExcludeSiteIds
		{
			get
			{
				string databaseInformation = this.GetDatabaseInformation("IncrementalBlobDelete_ExcludeSiteIds");
				if (!string.IsNullOrEmpty(databaseInformation))
				{
					return (from s in databaseInformation.Split(new char[] { ',' })
						select Guid.Parse(s)).ToArray<Guid>();
				}
				return null;
			}
			set
			{
				if (value != null && value.Any<Guid>())
				{
					this.SetDatabaseInformation("IncrementalBlobDelete_ExcludeSiteIds", string.Join(",", value.Select<Guid, string>((Guid g) => g.ToString("D"))));
					return;
				}
				this.SetDatabaseInformation("IncrementalBlobDelete_ExcludeSiteIds", null);
			}
		}

		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x06004FE9 RID: 20457 RVA: 0x0026BC55 File Offset: 0x00269E55
		// (set) Token: 0x06004FEA RID: 20458 RVA: 0x0026BC62 File Offset: 0x00269E62
		internal string AbsAltCredSourceLocator
		{
			get
			{
				return this.GetDatabaseInformation("_AbsAltCredSourceLocator");
			}
			set
			{
				this.SetDatabaseInformation("_AbsAltCredSourceLocator", value);
			}
		}

		// Token: 0x06004FEB RID: 20459 RVA: 0x0026BC70 File Offset: 0x00269E70
		private void SetIntDatabaseInformation(string key, int value)
		{
			this.SetDatabaseInformation(key, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06004FEC RID: 20460 RVA: 0x0026BC88 File Offset: 0x00269E88
		private int GetIntDatabaseInformation(string key, int defaultValue)
		{
			int num;
			if (int.TryParse(this.GetDatabaseInformation(key), out num))
			{
				return num;
			}
			return defaultValue;
		}

		// Token: 0x06004FED RID: 20461 RVA: 0x0026BCA8 File Offset: 0x00269EA8
		private void SetBoolValue(string key, bool value)
		{
			string text = value.ToString(CultureInfo.InvariantCulture);
			this.SetDatabaseInformation(key, text);
		}

		// Token: 0x06004FEE RID: 20462 RVA: 0x0026BCCC File Offset: 0x00269ECC
		private bool GetBoolValue(string key, bool defaultvalue)
		{
			string databaseInformation = this.GetDatabaseInformation(key);
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				try
				{
					return Convert.ToBoolean(databaseInformation, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
				return defaultvalue;
			}
			return defaultvalue;
		}

		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x06004FEF RID: 20463 RVA: 0x0026BD10 File Offset: 0x00269F10
		// (set) Token: 0x06004FF0 RID: 20464 RVA: 0x0026BD45 File Offset: 0x00269F45
		internal DateTime ReadFromDatabaseAbsCredentialsExpiration
		{
			get
			{
				if (this._ReadFromDatabaseAbsCredentialsExpiration == null)
				{
					this._ReadFromDatabaseAbsCredentialsExpiration = new DateTime?(this.GetDateTimeValue("_ReadFromDatabaseAbsCredentialsExpiration", DateTime.MinValue));
				}
				return this._ReadFromDatabaseAbsCredentialsExpiration.Value;
			}
			set
			{
				this.SetDateTimeValue("_ReadFromDatabaseAbsCredentialsExpiration", value);
			}
		}

		// Token: 0x06004FF1 RID: 20465 RVA: 0x0026BD54 File Offset: 0x00269F54
		private void SetDateTimeValue(string key, DateTime value)
		{
			string text = value.ToString(CultureInfo.InvariantCulture);
			this.SetDatabaseInformation(key, text);
		}

		// Token: 0x06004FF2 RID: 20466 RVA: 0x0026BD78 File Offset: 0x00269F78
		private DateTime GetDateTimeValue(string key, DateTime defaultvalue)
		{
			string databaseInformation = this.GetDatabaseInformation(key);
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				try
				{
					return Convert.ToDateTime(databaseInformation, CultureInfo.InvariantCulture);
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(18617428U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "We were not able to cast the database read credentials expiration date to date value: {0} . {1}", new object[] { databaseInformation, ex });
				}
				return defaultvalue;
			}
			return defaultvalue;
		}

		// Token: 0x06004FF3 RID: 20467 RVA: 0x0026BDE8 File Offset: 0x00269FE8
		internal List<Tuple<string, List<Uri>>> GetAllAbsAlternateCredentialsUris()
		{
			return new List<Tuple<string, List<Uri>>>();
		}

		// Token: 0x06004FF4 RID: 20468 RVA: 0x0026BDFC File Offset: 0x00269FFC
		internal List<List<Uri>> GetAbsAlternateCredentialsUris(string absLocatorId)
		{
			IEnumerable<string> containerLocators = Utils.GetContainerLocators(absLocatorId);
			List<List<Uri>> list = new List<List<Uri>>();
			List<Uri> list2 = null;
			foreach (string text in containerLocators)
			{
				if (this._absAltCredUriLocatorMap.TryGetValue(text, out list2))
				{
					DateTime sasExpiration = Utils.GetSasExpiration(list2[0].Query);
					if (sasExpiration > DateTime.UtcNow.AddHours(1.0))
					{
						list.Add(list2);
						continue;
					}
					ULS.SendTraceTag(25188514U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Alt creds for [ContainerLocator={0}] expiring soon [Expiry={1:g}], removing from cache", new object[] { text, sasExpiration });
					this._absAltCredUriLocatorMap.TryRemove(text, out list2);
				}
				string mappedContainerLocator = this.GetMappedContainerLocator(text);
				list2 = this.GetUriCollectionValue(SPContentDatabase.GenerateAbsContainerAltCredKey(mappedContainerLocator), null);
				if (list2 != null && list2.Count > 0)
				{
					this._absAltCredUriLocatorMap[text] = list2;
					ULS.SendTraceTag(24404764U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Caching verified alt creds for [ContainerLocator={0}] [MappedContainerLocator={1}]", new object[] { text, mappedContainerLocator });
					list.Add(list2);
				}
			}
			if (list.Count <= 0)
			{
				return null;
			}
			return list;
		}

		// Token: 0x06004FF5 RID: 20469 RVA: 0x0026BF60 File Offset: 0x0026A160
		private string GetMappedContainerLocator(string containerLocator)
		{
			string text = containerLocator;
			if (!this._absAltCredSourceDestinationMap.TryGetValue(containerLocator, out text))
			{
				text = this.GetDatabaseInformation(SPContentDatabase.GenerateAbsContainerMappingKey(containerLocator));
				if (string.IsNullOrWhiteSpace(text))
				{
					ConcurrentDictionary<string, string> absAltCredSourceDestinationMap = this._absAltCredSourceDestinationMap;
					text = containerLocator;
					absAltCredSourceDestinationMap[containerLocator] = containerLocator;
				}
				else
				{
					ULS.SendTraceTag(24991185U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Caching mapping for [ContainerLocator={0}] [MappedContainerLocator={1}]", new object[] { containerLocator, text });
					this._absAltCredSourceDestinationMap[containerLocator] = text;
				}
			}
			return text;
		}

		// Token: 0x06004FF6 RID: 20470 RVA: 0x0026BFDC File Offset: 0x0026A1DC
		internal void SetFarmMoveAbsAlternateCredentialMapping(List<Uri> altCredSourcePrimaryContainerUris, List<Uri> altCredSourceDRContainerUris, List<Uri> destinationPrimaryContainerUris, List<Uri> destinationDRContainerUris)
		{
			string text = Utils.GenerateContainerLocator(altCredSourceDRContainerUris);
			string text2 = Utils.GenerateContainerLocator(destinationPrimaryContainerUris);
			ULS.SendTraceTag(24991186U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Setting containerLocator mapping on [Database={0}], [ContainerLocatorSource={1}] [ContainerLocatorDestination={2}]", new object[] { this.Name, text, text2 });
			this.SetAbsAlternateCredentialsUris(altCredSourcePrimaryContainerUris);
			this.SetAbsAlternateCredentialsUris(altCredSourceDRContainerUris);
			this.SetAbsAlternateCredentialsUris(destinationPrimaryContainerUris);
			this.SetAbsAlternateCredentialsUris(destinationDRContainerUris);
			this.SetDatabaseInformation(SPContentDatabase.GenerateAbsContainerMappingKey(text), text2);
			string text3 = Utils.GenerateContainerLocator(altCredSourcePrimaryContainerUris);
			if (!SPKillSwitch.IsActivated(SPContentDatabase.AbsAltCredTouchSourceKillSwitch, "03/27/2017", "SNAP_Abs_UseAltCredTouchSource"))
			{
				this.AbsAltCredSourceLocator = text3;
			}
		}

		// Token: 0x06004FF7 RID: 20471 RVA: 0x0026C074 File Offset: 0x0026A274
		private void SetAbsAlternateCredentialsUris(List<Uri> altCredUris)
		{
			string text = Utils.GenerateContainerLocator(altCredUris);
			ULS.SendTraceTag(24404766U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Setting alt creds on [Database={0}] for [ContainerLocator={1}]", new object[] { this.Name, text });
			this.SetUriCollectionValue(SPContentDatabase.GenerateAbsContainerAltCredKey(text), altCredUris);
			this._absAltCredUriLocatorMap[text] = altCredUris;
			this.AbsLocatorPopulationEnabled = true;
		}

		// Token: 0x06004FF8 RID: 20472 RVA: 0x0026C0D4 File Offset: 0x0026A2D4
		private static string GenerateAbsContainerAltCredKey(string containerLocator)
		{
			return string.Join(";", new string[]
			{
				"_AbsAltCred",
				containerLocator,
				string.Empty
			});
		}

		// Token: 0x06004FF9 RID: 20473 RVA: 0x0026C108 File Offset: 0x0026A308
		private static string GetAbsContainerLocatorFromAltCredKey(string altCredKey)
		{
			return altCredKey.Split(new char[] { ";"[0] })[1];
		}

		// Token: 0x06004FFA RID: 20474 RVA: 0x0026C134 File Offset: 0x0026A334
		private static string GenerateAbsContainerMappingKey(string containerLocator)
		{
			return string.Join(";", new string[]
			{
				"_AbsAltMappedCred",
				containerLocator,
				string.Empty
			});
		}

		// Token: 0x06004FFB RID: 20475 RVA: 0x0026C168 File Offset: 0x0026A368
		internal List<Uri> ReadAbsCredentialsUrisBySiteId(string siteId)
		{
			List<Uri> list = null;
			if (!string.IsNullOrEmpty(siteId) && !this.readAbsCredentialsUrisBySiteIdCache.TryGetValue(siteId, out list))
			{
				string text = siteId + "_OdbUri";
				list = this.GetUriCollectionValue(text, new List<Uri>());
				this.readAbsCredentialsUrisBySiteIdCache.TryAdd(siteId, list);
			}
			return list;
		}

		// Token: 0x06004FFC RID: 20476 RVA: 0x0026C1B8 File Offset: 0x0026A3B8
		internal void SetAbsCredentialsUrisBySiteId(string siteId, List<Uri> value)
		{
			string text = siteId + "_OdbUri";
			this.SetUriCollectionValue(text, value);
			this.SetAbsAlternateCredentialsUris(value);
			this.AbsValidateBlobsFixMode = ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex.ToString();
		}

		// Token: 0x06004FFD RID: 20477 RVA: 0x0026C1FC File Offset: 0x0026A3FC
		private void SetUriCollectionValue(string key, List<Uri> value)
		{
			string text = string.Join(';'.ToString(), value.Select<Uri, string>((Uri v) => v.AbsoluteUri));
			this.SetDatabaseInformation(key, text);
		}

		// Token: 0x06004FFE RID: 20478 RVA: 0x0026C244 File Offset: 0x0026A444
		private List<Uri> GetUriCollectionValue(string key, List<Uri> defaultValue)
		{
			string databaseInformation = this.GetDatabaseInformation(key);
			return this.GetUriCollectionFromValue(databaseInformation, defaultValue);
		}

		// Token: 0x06004FFF RID: 20479 RVA: 0x0026C264 File Offset: 0x0026A464
		private List<Uri> GetUriCollectionFromValue(string uriCollectionString, List<Uri> defaultValue)
		{
			if (!string.IsNullOrEmpty(uriCollectionString))
			{
				try
				{
					List<Uri> list = new List<Uri>();
					foreach (string text in uriCollectionString.Split(new char[] { ';' }).OrderBy<string, string>((string a) => a, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(new Uri(text));
					}
					return list;
				}
				catch (UriFormatException)
				{
					ULS.SendTraceTag(18617429U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "We were unable to cast the database credentials to a list of Uris.");
					throw new FormatException("The Uri collection in the database is invalid");
				}
				return defaultValue;
			}
			return defaultValue;
		}

		// Token: 0x06005000 RID: 20480 RVA: 0x0026C338 File Offset: 0x0026A538
		internal void PopulateReadFromDatabaseAbsCredentialsUris(DateTime expirationDate)
		{
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore != null)
			{
				this.SetAbsAlternateCredentialsUris(currentContentAbsStore.GenerateListOfPrimaryReadCredentials(ref expirationDate));
				this.SetAbsAlternateCredentialsUris(currentContentAbsStore.GenerateListOfDRReadCredentials(ref expirationDate));
				ULS.SendTraceTag(18617430U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Set the Read Credentials in database with expiration of {0}", new object[] { expirationDate });
				return;
			}
			ULS.SendTraceTag(18617431U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Cannot get the current ABS Blob Store");
			throw new InvalidOperationException("Abs is not configured on this farm.");
		}

		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x06005001 RID: 20481 RVA: 0x0026C3B2 File Offset: 0x0026A5B2
		// (set) Token: 0x06005002 RID: 20482 RVA: 0x0026C3D4 File Offset: 0x0026A5D4
		internal string AbsValidateBlobsFixMode
		{
			get
			{
				if (this._absValidateBlobsFixModeValue == null)
				{
					this._absValidateBlobsFixModeValue = this.GetDatabaseInformation("_AbsLocatorValidationFixMode");
				}
				return this._absValidateBlobsFixModeValue;
			}
			set
			{
				ValidateBlobsFixMode validateBlobsFixMode;
				if (Enum.TryParse<ValidateBlobsFixMode>(value, out validateBlobsFixMode))
				{
					ULS.SendTraceTag(22086173U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Setting [AbsValidateBlobsFixMode={0}] on [Database={1}]", new object[] { value, this.Name });
					this.SetDatabaseInformation("_AbsLocatorValidationFixMode", value);
				}
			}
		}

		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x06005003 RID: 20483 RVA: 0x0026C422 File Offset: 0x0026A622
		// (set) Token: 0x06005004 RID: 20484 RVA: 0x0026C458 File Offset: 0x0026A658
		internal DateTime AbsLastCleanRunForValidateBlobs
		{
			get
			{
				if (this._absLastCleanRunForValidateBlobs == null)
				{
					this._absLastCleanRunForValidateBlobs = new DateTime?(this.GetDateTimeValue("_AbsLastCleanRunForValidateBlobs", DateTime.MaxValue));
				}
				return this._absLastCleanRunForValidateBlobs.Value;
			}
			set
			{
				if (value != this.AbsLastCleanRunForValidateBlobs && (this.AbsLastCleanRunForValidateBlobs == DateTime.MaxValue || value == DateTime.MaxValue))
				{
					this.SetDateTimeValue("_AbsLastCleanRunForValidateBlobs", value);
					this._absLastCleanRunForValidateBlobs = new DateTime?(value);
				}
			}
		}

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x06005005 RID: 20485 RVA: 0x0026C4AA File Offset: 0x0026A6AA
		// (set) Token: 0x06005006 RID: 20486 RVA: 0x0026C4CC File Offset: 0x0026A6CC
		internal string AbsValidateBlobsDeleteMode
		{
			get
			{
				if (this._absValidateBlobsDeleteModeValue == null)
				{
					this._absValidateBlobsDeleteModeValue = this.GetDatabaseInformation("_AbsLocatorValidationDeleteMode");
				}
				return this._absValidateBlobsDeleteModeValue;
			}
			set
			{
				ValidateBlobsDeleteMode validateBlobsDeleteMode;
				if (Enum.TryParse<ValidateBlobsDeleteMode>(value, out validateBlobsDeleteMode))
				{
					ULS.SendTraceTag(36226658U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Setting [AbsValidateBlobsDeleteMode={0}] on [Database={1}]", new object[] { value, this.Name });
					this.SetDatabaseInformation("_AbsLocatorValidationDeleteMode", value);
				}
			}
		}

		// Token: 0x06005007 RID: 20487 RVA: 0x0026C51C File Offset: 0x0026A71C
		public List<Guid> GetSitesInUserSyncQueue(int maxRetryCount)
		{
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSitesInUserSyncQueue(new int?(maxRetryCount)))
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = (Guid)sqlDataReader["SiteID"];
						list.Add(guid);
					}
				}
			}
			return list;
		}

		// Token: 0x06005008 RID: 20488 RVA: 0x0026C5A4 File Offset: 0x0026A7A4
		public void AddSitesToUserSyncQueue(bool forceSync, List<Guid> siteIds)
		{
			if (siteIds == null)
			{
				throw new ArgumentNullException("siteIds");
			}
			if (siteIds.Count == 0)
			{
				return;
			}
			SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddSitesToUserSyncQueue(new bool?(forceSync), out tvpArrayOfGuids))
			{
				foreach (Guid guid in siteIds)
				{
					tvpArrayOfGuids.Add(guid);
				}
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06005009 RID: 20489 RVA: 0x0026C644 File Offset: 0x0026A844
		public void WriteFailedSiteInUserSyncQueue(Guid siteId, int maxRetryCount, string errorMessage)
		{
			Guid? guid = new Guid?(siteId);
			int? num = new int?(maxRetryCount);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_WriteFailedSiteInUserSyncQueue(guid, errorMessage, num))
			{
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0600500A RID: 20490 RVA: 0x0026C694 File Offset: 0x0026A894
		public void RemoveSiteFromUserSyncQueue(Guid siteId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RemoveSiteFromUserSyncQueue(new Guid?(siteId)))
			{
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x0600500C RID: 20492 RVA: 0x0026C710 File Offset: 0x0026A910
		// (set) Token: 0x0600500B RID: 20491 RVA: 0x0026C6DC File Offset: 0x0026A8DC
		public DateTime LastSearchCrawlSyncTime
		{
			get
			{
				DateTime minValue = DateTime.MinValue;
				string databaseInformation = this.GetDatabaseInformation("_System_LastCrawlTime");
				if (!string.IsNullOrEmpty(databaseInformation))
				{
					long num = 0L;
					if (long.TryParse(databaseInformation, out num))
					{
						minValue = new DateTime(num, DateTimeKind.Utc);
					}
				}
				return minValue;
			}
			set
			{
				this.SetDatabaseInformation("_System_LastCrawlTime", value.ToUniversalTime().Ticks.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x0600500D RID: 20493 RVA: 0x0026C750 File Offset: 0x0026A950
		// (set) Token: 0x0600500E RID: 20494 RVA: 0x0026C790 File Offset: 0x0026A990
		internal int RemoteBlobStoreCollectionId
		{
			get
			{
				int num = 0;
				string databaseInformation = this.GetDatabaseInformation("RbsCollectionId");
				if (databaseInformation != null)
				{
					try
					{
						num = int.Parse(databaseInformation, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
					}
				}
				return num;
			}
			set
			{
				string text = null;
				if (value != 0)
				{
					text = value.ToString(CultureInfo.InvariantCulture);
				}
				this.SetDatabaseInformation("RbsCollectionId", text);
			}
		}

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x0600500F RID: 20495 RVA: 0x0026C7BC File Offset: 0x0026A9BC
		// (set) Token: 0x06005010 RID: 20496 RVA: 0x0026C7E0 File Offset: 0x0026A9E0
		internal string RemoteBlobStoreProviderName
		{
			get
			{
				string text = this.GetDatabaseInformation("RbsProvider");
				if (string.IsNullOrEmpty(text))
				{
					text = null;
				}
				return text;
			}
			set
			{
				string text = value;
				if (string.IsNullOrEmpty(text))
				{
					text = null;
				}
				this.SetDatabaseInformation("RbsProvider", text);
			}
		}

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x06005011 RID: 20497 RVA: 0x0026C808 File Offset: 0x0026AA08
		// (set) Token: 0x06005012 RID: 20498 RVA: 0x0026C82A File Offset: 0x0026AA2A
		internal bool RbsEnabled
		{
			get
			{
				string databaseInformation = this.GetDatabaseInformation("RbsEnabled");
				return !string.IsNullOrEmpty(databaseInformation);
			}
			set
			{
				this.SetDatabaseInformation("RbsEnabled", value ? "1" : null);
			}
		}

		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06005013 RID: 20499 RVA: 0x0026C842 File Offset: 0x0026AA42
		// (set) Token: 0x06005014 RID: 20500 RVA: 0x0026C84A File Offset: 0x0026AA4A
		internal DateTime LastModifiedTimeForSync
		{
			get
			{
				return this.m_restoredTimeForReplicaId;
			}
			set
			{
				if (value != DateTime.MinValue)
				{
					this.m_restoredTimeForReplicaId = value;
				}
			}
		}

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06005015 RID: 20501 RVA: 0x0026C860 File Offset: 0x0026AA60
		// (set) Token: 0x06005016 RID: 20502 RVA: 0x0026C868 File Offset: 0x0026AA68
		public DateTime RestoredTime
		{
			get
			{
				return this.m_restoredTime;
			}
			internal set
			{
				this.m_restoredTime = value;
			}
		}

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06005017 RID: 20503 RVA: 0x0026C871 File Offset: 0x0026AA71
		public List<SPMaintenanceWindow> MaintenanceWindows
		{
			get
			{
				if (this.m_maintenanceWindows == null)
				{
					this.m_maintenanceWindows = new List<SPMaintenanceWindow>();
				}
				return this.m_maintenanceWindows;
			}
		}

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06005018 RID: 20504 RVA: 0x0026C88C File Offset: 0x0026AA8C
		public SPContentDatabaseExtensionCollection DatabaseExtensions
		{
			get
			{
				if (this.m_databaseExtensions == null)
				{
					if (this.IsPostRegisterFixupFlagSet(SPContentDatabasePostRegisterFixupFlag.DatabaseExtensionsPromote))
					{
						ULS.SendTraceTag(4532428U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "null database extensions - this is expected just after the register-spcontentdatabase and before the run of fix-up timer job.");
						if (this.PromoteProperties())
						{
							if (this.m_databaseExtensions == null)
							{
								ULS.SendTraceTag(4532429U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "property promotion succeeded but database extensions are still null. Assigning a new collection.");
								this.m_databaseExtensions = new SPContentDatabaseExtensionCollection();
							}
							else
							{
								ULS.SendTraceTag(4532430U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "property promotion succeeded and got the list of the database extensions.");
							}
							this.ClearPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.DatabaseExtensionsPromote);
						}
						else
						{
							ULS.SendTraceTag(4532431U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "property promotion failed, cannot get the list of database extensions, Assigning a new collection.");
							this.m_databaseExtensions = new SPContentDatabaseExtensionCollection();
						}
					}
					else
					{
						ULS.SendTraceTag(4532432U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "null database extensions, creating a new collection.");
						this.m_databaseExtensions = new SPContentDatabaseExtensionCollection();
					}
				}
				return this.m_databaseExtensions;
			}
		}

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06005019 RID: 20505 RVA: 0x0026C962 File Offset: 0x0026AB62
		// (set) Token: 0x0600501A RID: 20506 RVA: 0x0026C96A File Offset: 0x0026AB6A
		internal int PostRegisterFixupFlags
		{
			get
			{
				return this.m_PostRegisterFixupFlags;
			}
			set
			{
				this.m_PostRegisterFixupFlags = value;
			}
		}

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x0600501B RID: 20507 RVA: 0x0026C973 File Offset: 0x0026AB73
		// (set) Token: 0x0600501C RID: 20508 RVA: 0x0026C97B File Offset: 0x0026AB7B
		private bool InUpgradeSession
		{
			get
			{
				return this.m_InUpgradeSession;
			}
			set
			{
				this.m_InUpgradeSession = value;
			}
		}

		// Token: 0x0600501D RID: 20509 RVA: 0x0026C984 File Offset: 0x0026AB84
		internal IEnumerable<SqlSchema> GetSchemasIncludingExtensions()
		{
			List<SqlSchema> list = new List<SqlSchema>();
			list.Add(this.Schema);
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)this.DatabaseExtensions))
			{
				string text;
				try
				{
					text = string.Format(CultureInfo.InvariantCulture, "Calling SchemasForVersion for {0}", new object[] { spcontentDatabaseExtension.GetType().ToString() });
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17089566U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Exception thrown inside GetSchemasIncludingExtensions: {0}", new object[] { ex.ToString() });
					text = "Calling SchemasForVersion for unknown extension";
				}
				using (new SPMonitoredScope(text))
				{
					foreach (SqlSchema sqlSchema in spcontentDatabaseExtension.SchemasForVersion)
					{
						list.Add(sqlSchema);
					}
				}
			}
			return list;
		}

		// Token: 0x0600501E RID: 20510 RVA: 0x0026CAB8 File Offset: 0x0026ACB8
		public SPMaintenanceWindow GetMaintenanceWindow(DateTime date)
		{
			if (this.m_maintenanceWindows != null)
			{
				foreach (SPMaintenanceWindow spmaintenanceWindow in this.m_maintenanceWindows)
				{
					if (spmaintenanceWindow != null && spmaintenanceWindow.ShouldNotify(date))
					{
						return spmaintenanceWindow;
					}
				}
			}
			return null;
		}

		// Token: 0x0600501F RID: 20511 RVA: 0x0026CB20 File Offset: 0x0026AD20
		private int UnattachedSiteCount()
		{
			int num = this.m_nCurrentSiteCount;
			if (this.m_nCurrentSiteCount == -1)
			{
				using (SqlCommand sqlCommand = new SqlCommand("SELECT count(*) FROM Sites"))
				{
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							num = sqlDataReader.GetInt32(0);
						}
					}
				}
			}
			return num;
		}

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x06005020 RID: 20512 RVA: 0x0026CBA4 File Offset: 0x0026ADA4
		// (set) Token: 0x06005021 RID: 20513 RVA: 0x0026CBAC File Offset: 0x0026ADAC
		public int WarningSiteCount
		{
			get
			{
				return this.m_nWarningSiteCount;
			}
			set
			{
				if (this.m_nWarningSiteCount != value)
				{
					this.m_nWarningSiteCount = value;
					this.Details["WarningSiteCount"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06005022 RID: 20514 RVA: 0x0026CBD4 File Offset: 0x0026ADD4
		// (set) Token: 0x06005023 RID: 20515 RVA: 0x0026CBDC File Offset: 0x0026ADDC
		public int MaximumSiteCount
		{
			get
			{
				return this.m_nMaximumSiteCount;
			}
			set
			{
				if (this.m_nMaximumSiteCount != value)
				{
					this.m_nMaximumSiteCount = value;
					this.Details["MaximumSiteCount"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x06005024 RID: 20516 RVA: 0x0026CC04 File Offset: 0x0026AE04
		// (set) Token: 0x06005025 RID: 20517 RVA: 0x0026CC0C File Offset: 0x0026AE0C
		public override SPObjectStatus Status
		{
			get
			{
				return base.Status;
			}
			set
			{
				if (base.Status != value)
				{
					this.Details["Status"] = Convert.ToString(value);
					base.Status = value;
				}
			}
		}

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06005026 RID: 20518 RVA: 0x0026CC39 File Offset: 0x0026AE39
		// (set) Token: 0x06005027 RID: 20519 RVA: 0x0026CC44 File Offset: 0x0026AE44
		public override SPDatabaseServiceInstance FailoverServiceInstance
		{
			get
			{
				return base.FailoverServiceInstance;
			}
			set
			{
				if (base.FailoverServiceInstance != value)
				{
					if (value != null)
					{
						this.Details["FailoverServiceInstance"] = value.DisplayName;
					}
					else
					{
						this.Details["FailoverServiceInstanceSetToNull"] = "true";
					}
					base.FailoverServiceInstance = value;
				}
			}
		}

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x06005028 RID: 20520 RVA: 0x0026CC9C File Offset: 0x0026AE9C
		// (set) Token: 0x06005029 RID: 20521 RVA: 0x0026CE14 File Offset: 0x0026B014
		public SPWebApplication WebApplication
		{
			get
			{
				if (this.m_WebApplication == null)
				{
					SPContentDatabase.SPDependantWebApplications spdependantWebApplications = new SPContentDatabase.SPDependantWebApplications(this);
					int num = 0;
					foreach (SPWebApplication spwebApplication in spdependantWebApplications)
					{
						num++;
						this.m_WebApplication = spwebApplication;
					}
				}
				if (this.m_WebApplication != null && this.m_WebApplication.ConfigurationDatabase != null)
				{
					return (SPWebApplication)this.m_WebApplication.ConfigurationDatabase.GetObject(this.m_WebApplication.Id);
				}
				if (this.m_WebApplication == null)
				{
					SPWebService contentService = SPWebService.ContentService;
					if (contentService != null)
					{
						foreach (SPWebApplication spwebApplication2 in contentService.WebApplications)
						{
							if (spwebApplication2.ContentDatabases[base.Id] != null)
							{
								ULS.SendTraceTag(5863194U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database {0} with Id {1} has no dependency on any web application but in the ContentDatabases collection of web application {2}.", new object[] { this.Name, base.Id, spwebApplication2.Name });
								this.m_WebApplication = spwebApplication2;
								break;
							}
						}
					}
				}
				return this.m_WebApplication;
			}
			internal set
			{
				if (this.m_WebApplication != value)
				{
					this.m_WebApplication = value;
					this.Details["WebApplication"] = ((this.m_WebApplication != null) ? this.m_WebApplication.DisplayName : "null");
				}
			}
		}

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x0600502A RID: 20522 RVA: 0x0026CE66 File Offset: 0x0026B066
		public SPChangeToken CurrentChangeToken
		{
			get
			{
				return new SPChangeToken(this, false);
			}
		}

		// Token: 0x0600502B RID: 20523 RVA: 0x0026CE6F File Offset: 0x0026B06F
		internal SPChangeToken LatestChangeToken(bool readOnlyIntent)
		{
			return new SPChangeToken(this, readOnlyIntent);
		}

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x0600502C RID: 20524 RVA: 0x0026CE78 File Offset: 0x0026B078
		public SPSiteCollection Sites
		{
			get
			{
				return this.GetSites(SPUrlZone.Default);
			}
		}

		// Token: 0x0600502D RID: 20525 RVA: 0x0026CE81 File Offset: 0x0026B081
		public SPDeletedSite GetDeletedSite(Guid id)
		{
			return new SPDeletedSite(this, id);
		}

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x0600502E RID: 20526 RVA: 0x0026CE8C File Offset: 0x0026B08C
		internal bool IsSiteRestoreCapable
		{
			get
			{
				Version schemaVersion = this.SchemaVersion;
				Version version = new Version("4.1.1.0");
				return schemaVersion >= version;
			}
		}

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x0600502F RID: 20527 RVA: 0x0026CEB8 File Offset: 0x0026B0B8
		internal Version SchemaVersion
		{
			get
			{
				Version buildVersion = base.BuildVersion;
				return base.VersionsCache[new Guid("6333368D-85F0-4EF5-8241-5252B12B2E50")];
			}
		}

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x06005030 RID: 20528 RVA: 0x0026CEE4 File Offset: 0x0026B0E4
		internal Version Phase2SequenceSchemaVersion
		{
			get
			{
				Version buildVersion = base.BuildVersion;
				return base.VersionsCache[new Guid("1A707EF5-45B2-4235-9327-021E5F9B8BB0")];
			}
		}

		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x06005031 RID: 20529 RVA: 0x0026CF0F File Offset: 0x0026B10F
		internal SPSqlSchema Schema
		{
			get
			{
				return SPSqlSchema.GetSchemaForVersion(this.SchemaVersion, null, null);
			}
		}

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x06005032 RID: 20530 RVA: 0x0026CF20 File Offset: 0x0026B120
		internal Version StoredProceduresSchemaVersion
		{
			get
			{
				Version buildVersion = base.BuildVersion;
				return base.VersionsCache[new Guid("980ACB89-1B99-4E1F-A039-187CAD928276")];
			}
		}

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x06005033 RID: 20531 RVA: 0x0026CF4B File Offset: 0x0026B14B
		internal bool SupportsNextBSNAllocated
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.63.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.52.0");
			}
		}

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x06005034 RID: 20532 RVA: 0x0026CF7B File Offset: 0x0026B17B
		internal bool SupportsDocVersionEvents
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.50.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.33.0");
			}
		}

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x06005035 RID: 20533 RVA: 0x0026CFAB File Offset: 0x0026B1AB
		internal bool SupportsDocVersionEventsImportExport
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.41.0");
			}
		}

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x06005036 RID: 20534 RVA: 0x0026CFC2 File Offset: 0x0026B1C2
		internal bool SupportsComments
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.139.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.246.0");
			}
		}

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x06005037 RID: 20535 RVA: 0x0026CFF2 File Offset: 0x0026B1F2
		internal bool SupportsCommentsImportExport
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.150.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.274.0");
			}
		}

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x06005038 RID: 20536 RVA: 0x0026D024 File Offset: 0x0026B224
		internal bool SupportsDynamicClaims
		{
			get
			{
				bool flag = this.SchemaVersion >= new Version("16.0.45.0");
				bool flag2 = this.StoredProceduresSchemaVersion >= new Version("16.0.30.0");
				return flag && flag2;
			}
		}

		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x06005039 RID: 20537 RVA: 0x0026D063 File Offset: 0x0026B263
		internal bool SupportsNewETagComputation
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.37.0");
			}
		}

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x0600503A RID: 20538 RVA: 0x0026D07A File Offset: 0x0026B27A
		internal bool SupportsDeferSiteDeleteEvent
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.76.0");
			}
		}

		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x0600503B RID: 20539 RVA: 0x0026D091 File Offset: 0x0026B291
		internal bool SupportsPrefixSuffixForUniqueFileName
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.55.0");
			}
		}

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x0600503C RID: 20540 RVA: 0x0026D0A8 File Offset: 0x0026B2A8
		internal bool Supports_proc_DeleteAllSitesButV2
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.34.0");
			}
		}

		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x0600503D RID: 20541 RVA: 0x0026D0BF File Offset: 0x0026B2BF
		internal bool Supports_proc_DeleteAllSitesButV3
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.222.0");
			}
		}

		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x0600503E RID: 20542 RVA: 0x0026D0D6 File Offset: 0x0026B2D6
		internal bool Supports_proc_GradualDeleteSites
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.32.0");
			}
		}

		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x0600503F RID: 20543 RVA: 0x0026D0ED File Offset: 0x0026B2ED
		internal bool SupportsItemLevelChangeLogQuery
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.81.0");
			}
		}

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x06005040 RID: 20544 RVA: 0x0026D104 File Offset: 0x0026B304
		internal bool SupportsChangeLogRecursiveAll
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.98.0");
			}
		}

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06005041 RID: 20545 RVA: 0x0026D11C File Offset: 0x0026B31C
		internal bool SupportsEventUrlUse
		{
			get
			{
				bool flag = this.SchemaVersion >= new Version("16.0.82.0");
				bool flag2 = this.StoredProceduresSchemaVersion >= new Version("16.0.103.0");
				return flag && flag2;
			}
		}

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x06005042 RID: 20546 RVA: 0x0026D15B File Offset: 0x0026B35B
		internal bool Supports_proc_DelayedSiteDeletion
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.74.0");
			}
		}

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x06005043 RID: 20547 RVA: 0x0026D172 File Offset: 0x0026B372
		internal bool SupportsExtraETagChecks
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.17.0");
			}
		}

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x06005044 RID: 20548 RVA: 0x0026D18C File Offset: 0x0026B38C
		internal bool SupportsRestoreSiteAsDeleted
		{
			get
			{
				bool flag = this.StoredProceduresSchemaVersion >= new Version("16.0.24.0");
				if (!flag)
				{
					ULS.SendTraceTag(23369563U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Unexpected, "SupportsRestoreSiteAsDeleted is false on DB {0}", new object[] { base.Id });
				}
				return flag;
			}
		}

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x06005045 RID: 20549 RVA: 0x0026D1DF File Offset: 0x0026B3DF
		internal bool SupportsReturnActualChangeTokenForChanges
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.28.0");
			}
		}

		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x06005046 RID: 20550 RVA: 0x0026D1F6 File Offset: 0x0026B3F6
		internal bool SupportsReturningActualChangeNumber
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.107.0");
			}
		}

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x06005047 RID: 20551 RVA: 0x0026D20D File Offset: 0x0026B40D
		internal bool SupportsDocProcessTimerJobStorProcs
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.8.0");
			}
		}

		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x06005048 RID: 20552 RVA: 0x0026D224 File Offset: 0x0026B424
		internal bool SupportsDocProcessTimerJobTVFs
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.21.0");
			}
		}

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x06005049 RID: 20553 RVA: 0x0026D23B File Offset: 0x0026B43B
		internal bool SupportsGetRunnableWorkItemsForUser
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.26.0");
			}
		}

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x0600504A RID: 20554 RVA: 0x0026D252 File Offset: 0x0026B452
		internal bool SupportsGetFutureDatedRunnableWorkItems
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.119.0");
			}
		}

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x0600504B RID: 20555 RVA: 0x0026D269 File Offset: 0x0026B469
		internal bool SupportsGetTopLanguagesForSiteMasterCreation
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.124.0");
			}
		}

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x0600504C RID: 20556 RVA: 0x0026D280 File Offset: 0x0026B480
		internal bool SupportsGetWorkItemsWithPayload
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.72.0");
			}
		}

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x0600504D RID: 20557 RVA: 0x0026D297 File Offset: 0x0026B497
		internal bool SupportsSiteIdInWorkItemsSProc
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.46.0");
			}
		}

		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x0600504E RID: 20558 RVA: 0x0026D2B0 File Offset: 0x0026B4B0
		internal bool SupportsMUIDataInSPWebInfo
		{
			get
			{
				bool flag = this.SchemaVersion >= new Version("16.0.62.0");
				bool flag2 = this.StoredProceduresSchemaVersion >= new Version("16.0.51.0");
				return flag && flag2;
			}
		}

		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x0600504F RID: 20559 RVA: 0x0026D2EF File Offset: 0x0026B4EF
		internal bool SupportsPagedCopySite
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.58.0");
			}
		}

		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x06005050 RID: 20560 RVA: 0x0026D306 File Offset: 0x0026B506
		internal bool SupportsGetListWnsSubscriptions
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.97.0");
			}
		}

		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x06005051 RID: 20561 RVA: 0x0026D31D File Offset: 0x0026B51D
		internal bool SupportsDefaultValueForAbsLocator
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.102.0");
			}
		}

		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x06005052 RID: 20562 RVA: 0x0026D334 File Offset: 0x0026B534
		internal SPSiteMasterManager SiteMasterManager
		{
			get
			{
				if (this.m_SiteMasterManager == null)
				{
					this.m_SiteMasterManager = new SPSiteMasterManager(this);
				}
				return this.m_SiteMasterManager;
			}
		}

		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x06005053 RID: 20563 RVA: 0x0026D350 File Offset: 0x0026B550
		internal bool SupportsAppRecycleBin
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version(16, 0, 6, 0);
			}
		}

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x06005054 RID: 20564 RVA: 0x0026D367 File Offset: 0x0026B567
		internal bool SupportsRuntimeFeatureUpgrade
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.9.0");
			}
		}

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x06005055 RID: 20565 RVA: 0x0026D37E File Offset: 0x0026B57E
		internal bool SupportsABSForDocStreams
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.13.0");
			}
		}

		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x06005056 RID: 20566 RVA: 0x0026D395 File Offset: 0x0026B595
		internal bool SupportsBITSStubFileCleanUp
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.31.0");
			}
		}

		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x06005057 RID: 20567 RVA: 0x0026D3AC File Offset: 0x0026B5AC
		internal bool SupportsPermMaskGroupId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.15.0");
			}
		}

		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x06005058 RID: 20568 RVA: 0x0026D3C3 File Offset: 0x0026B5C3
		internal bool SupportsSubSettingsCache
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.38.0");
			}
		}

		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x06005059 RID: 20569 RVA: 0x0026D3DA File Offset: 0x0026B5DA
		internal bool SupportsAllListsFlags2
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.48.0");
			}
		}

		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x0600505A RID: 20570 RVA: 0x0026D3F1 File Offset: 0x0026B5F1
		internal bool SupportsSiteUpgradeRetry
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.13.0");
			}
		}

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x0600505B RID: 20571 RVA: 0x0026D408 File Offset: 0x0026B608
		internal bool SupportsSQLFeatureUpgrade
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.12.0");
			}
		}

		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x0600505C RID: 20572 RVA: 0x0026D41F File Offset: 0x0026B61F
		internal bool SupportsUserIdInSiteUpgradeSessions
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.14.0");
			}
		}

		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x0600505D RID: 20573 RVA: 0x0026D436 File Offset: 0x0026B636
		internal bool SupportsFixSortBehavior
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.117.0");
			}
		}

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x0600505E RID: 20574 RVA: 0x0026D44D File Offset: 0x0026B64D
		internal bool SupportsHostHeaderConversion
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.16.0");
			}
		}

		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x0600505F RID: 20575 RVA: 0x0026D464 File Offset: 0x0026B664
		internal bool SupportsReadDeleteIsForMigration
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.20.0");
			}
		}

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x06005060 RID: 20576 RVA: 0x0026D47C File Offset: 0x0026B67C
		internal bool SupportsGetTablesWithNonEmptyPartitionIdRows
		{
			get
			{
				bool flag = this.SchemaVersion >= new Version("16.0.42.0");
				bool flag2 = this.StoredProceduresSchemaVersion >= new Version("16.0.27.0");
				return flag && flag2;
			}
		}

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x06005061 RID: 20577 RVA: 0x0026D4BB File Offset: 0x0026B6BB
		internal bool SupportsVerificationForABSDraining
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.22.0");
			}
		}

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x06005062 RID: 20578 RVA: 0x0026D4D2 File Offset: 0x0026B6D2
		internal bool SupportsWholeDBForABSDraining
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.29.0");
			}
		}

		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x06005063 RID: 20579 RVA: 0x0026D4E9 File Offset: 0x0026B6E9
		internal bool SupportsAclPropagation
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.45.0");
			}
		}

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x06005064 RID: 20580 RVA: 0x0026D500 File Offset: 0x0026B700
		internal bool SupportsGetOwnerAsBinary
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.104.0");
			}
		}

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x06005065 RID: 20581 RVA: 0x0026D517 File Offset: 0x0026B717
		internal bool SupportsAuditSettings
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.40.0");
			}
		}

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x06005066 RID: 20582 RVA: 0x0026D52E File Offset: 0x0026B72E
		internal bool SupportsRecalculateThickets
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.116.0");
			}
		}

		// Token: 0x17001621 RID: 5665
		// (get) Token: 0x06005067 RID: 20583 RVA: 0x0026D545 File Offset: 0x0026B745
		internal bool SupportsSiteMasterInvalidationTimerJob
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.53.0");
			}
		}

		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x06005068 RID: 20584 RVA: 0x0026D55C File Offset: 0x0026B75C
		internal bool SupportsDirectWriteToAzure
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.54.0");
			}
		}

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x06005069 RID: 20585 RVA: 0x0026D573 File Offset: 0x0026B773
		internal bool SupportsFastReadRootWebProperties
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.61.0");
			}
		}

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x0600506A RID: 20586 RVA: 0x0026D58A File Offset: 0x0026B78A
		internal bool SupportsNonContentDirectWriteToAzure
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.65.0");
			}
		}

		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x0600506B RID: 20587 RVA: 0x0026D5A1 File Offset: 0x0026B7A1
		internal bool SupportsRootWebTemplateId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.63.0");
			}
		}

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x0600506C RID: 20588 RVA: 0x0026D5B8 File Offset: 0x0026B7B8
		internal bool SupportsGetOldWorkItemAndCountInTypes
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.64.0");
			}
		}

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x0600506D RID: 20589 RVA: 0x0026D5CF File Offset: 0x0026B7CF
		internal bool SupportsAllSitesFlags2
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.65.0");
			}
		}

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x0600506E RID: 20590 RVA: 0x0026D5E6 File Offset: 0x0026B7E6
		internal bool SupportsComplianceAttribute
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.204.0");
			}
		}

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x0600506F RID: 20591 RVA: 0x0026D5FD File Offset: 0x0026B7FD
		internal bool SupportsAadPassThroughPolicyId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.70.0");
			}
		}

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x06005070 RID: 20592 RVA: 0x0026D614 File Offset: 0x0026B814
		internal bool SupportsUpdateAllSitesDateRowAdded
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.68.0");
			}
		}

		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x06005071 RID: 20593 RVA: 0x0026D62B File Offset: 0x0026B82B
		internal bool SupportsDeferredAclUpdates
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.69.0");
			}
		}

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x06005072 RID: 20594 RVA: 0x0026D642 File Offset: 0x0026B842
		internal bool SupportsOriginatorId
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.77.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.85.0");
			}
		}

		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x06005073 RID: 20595 RVA: 0x0026D672 File Offset: 0x0026B872
		internal bool SupportsStorageAutomaticMode
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.73.0");
			}
		}

		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x06005074 RID: 20596 RVA: 0x0026D689 File Offset: 0x0026B889
		internal bool SupportsSetQuotaWarningOnAuto
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.77.0");
			}
		}

		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x06005075 RID: 20597 RVA: 0x0026D6A0 File Offset: 0x0026B8A0
		internal bool SupportsGetWnsCount
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.136.0");
			}
		}

		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x06005076 RID: 20598 RVA: 0x0026D6B7 File Offset: 0x0026B8B7
		internal bool SupportsProcessStorageMetricsChangesV2
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.80.0");
			}
		}

		// Token: 0x17001631 RID: 5681
		// (get) Token: 0x06005077 RID: 20599 RVA: 0x0026D6CE File Offset: 0x0026B8CE
		internal bool SupportsProcessStorageMetricsChangesV3
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.109.0");
			}
		}

		// Token: 0x17001632 RID: 5682
		// (get) Token: 0x06005078 RID: 20600 RVA: 0x0026D6E5 File Offset: 0x0026B8E5
		internal bool SupportsCleanupExpiredStreamsLastExpireTime
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.82.0");
			}
		}

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x06005079 RID: 20601 RVA: 0x0026D6FC File Offset: 0x0026B8FC
		internal bool SupportsGetSecondaryOwnerForSites
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.86.0");
			}
		}

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x0600507A RID: 20602 RVA: 0x0026D713 File Offset: 0x0026B913
		internal bool SupportsAlertImportExport
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.88.0");
			}
		}

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x0600507B RID: 20603 RVA: 0x0026D72A File Offset: 0x0026B92A
		internal bool SupportsRecycleBin3Functions
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.90.0");
			}
		}

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x0600507C RID: 20604 RVA: 0x0026D741 File Offset: 0x0026B941
		internal bool SupportsRecycleBin3Sprocs
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.92.0");
			}
		}

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x0600507D RID: 20605 RVA: 0x0026D758 File Offset: 0x0026B958
		internal bool SupportsNewStorageMetricsColumns
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.80.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.94.0");
			}
		}

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x0600507E RID: 20606 RVA: 0x0026D788 File Offset: 0x0026B988
		internal bool SupportsPagedGroupQueries
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.83.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.106.0");
			}
		}

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x0600507F RID: 20607 RVA: 0x0026D7B8 File Offset: 0x0026B9B8
		internal bool SupportsGetResourceUsageAndDeletedSites
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.99.0");
			}
		}

		// Token: 0x1700163A RID: 5690
		// (get) Token: 0x06005080 RID: 20608 RVA: 0x0026D7CF File Offset: 0x0026B9CF
		internal bool SupportsMaxTimeLastWrittenCheck
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.101.0");
			}
		}

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x06005081 RID: 20609 RVA: 0x0026D7E6 File Offset: 0x0026B9E6
		internal bool SupportsEnumLevelsMaxTimeLastWrittenCheck
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.105.0");
			}
		}

		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x06005082 RID: 20610 RVA: 0x0026D7FD File Offset: 0x0026B9FD
		internal bool SupportsDeleteRecycleBinItemV2
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.108.0");
			}
		}

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x06005083 RID: 20611 RVA: 0x0026D814 File Offset: 0x0026BA14
		internal bool Supports2SecondWnsCoalescePeriod
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.110.0");
			}
		}

		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x06005084 RID: 20612 RVA: 0x0026D82B File Offset: 0x0026BA2B
		internal bool SupportsFeaturesToActivateAsync
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.86.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.111.0");
			}
		}

		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x06005085 RID: 20613 RVA: 0x0026D85B File Offset: 0x0026BA5B
		internal bool SupportsFeatureLock
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.85.0");
			}
		}

		// Token: 0x17001640 RID: 5696
		// (get) Token: 0x06005086 RID: 20614 RVA: 0x0026D872 File Offset: 0x0026BA72
		internal bool SupportsOnDemandFeatureActivation
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.87.0");
			}
		}

		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x06005087 RID: 20615 RVA: 0x0026D889 File Offset: 0x0026BA89
		internal bool SupportsGetWorkItemForType
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.112.0");
			}
		}

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x06005088 RID: 20616 RVA: 0x0026D8A0 File Offset: 0x0026BAA0
		internal bool SupportsNoExecuteFlag
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.115.0");
			}
		}

		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x06005089 RID: 20617 RVA: 0x0026D8B7 File Offset: 0x0026BAB7
		internal bool SupportsAppWebCloudDns
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.126.0");
			}
		}

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x0600508A RID: 20618 RVA: 0x0026D8CE File Offset: 0x0026BACE
		internal bool SupportsDatabaseAppWebDomainNames
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.145.0");
			}
		}

		// Token: 0x17001645 RID: 5701
		// (get) Token: 0x0600508B RID: 20619 RVA: 0x0026D8E5 File Offset: 0x0026BAE5
		internal bool SupportsMigrationClaimsTitleUpdate
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.140.0");
			}
		}

		// Token: 0x17001646 RID: 5702
		// (get) Token: 0x0600508C RID: 20620 RVA: 0x0026D8FC File Offset: 0x0026BAFC
		internal bool SupportsMigrationIdentityMappingEmail
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.197.0");
			}
		}

		// Token: 0x17001647 RID: 5703
		// (get) Token: 0x0600508D RID: 20621 RVA: 0x0026D913 File Offset: 0x0026BB13
		internal bool SupportsSiteSubscriptionItems
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.121.0");
			}
		}

		// Token: 0x17001648 RID: 5704
		// (get) Token: 0x0600508E RID: 20622 RVA: 0x0026D92A File Offset: 0x0026BB2A
		internal bool SupportsGetSiteInfoRootWebLanguageAndProvisionConfig
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.122.0");
			}
		}

		// Token: 0x17001649 RID: 5705
		// (get) Token: 0x0600508F RID: 20623 RVA: 0x0026D941 File Offset: 0x0026BB41
		internal bool SupportsGetSiteInfoLifeCycleFlagsAndDenyPermMask
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.123.0");
			}
		}

		// Token: 0x1700164A RID: 5706
		// (get) Token: 0x06005090 RID: 20624 RVA: 0x0026D958 File Offset: 0x0026BB58
		internal bool SupportsThemingInSPWebInfo
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.125.0");
			}
		}

		// Token: 0x1700164B RID: 5707
		// (get) Token: 0x06005091 RID: 20625 RVA: 0x0026D96F File Offset: 0x0026BB6F
		internal bool SupportsComplianceTag
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.93.0");
			}
		}

		// Token: 0x1700164C RID: 5708
		// (get) Token: 0x06005092 RID: 20626 RVA: 0x0026D986 File Offset: 0x0026BB86
		internal bool SupportsPrimeForComplianceTag
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.127.0");
			}
		}

		// Token: 0x1700164D RID: 5709
		// (get) Token: 0x06005093 RID: 20627 RVA: 0x0026D99D File Offset: 0x0026BB9D
		internal bool SupportsGetNumberOfChangedSites
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.128.0");
			}
		}

		// Token: 0x1700164E RID: 5710
		// (get) Token: 0x06005094 RID: 20628 RVA: 0x0026D9B4 File Offset: 0x0026BBB4
		internal bool SupportsAvoidTableScanOfScheduledWorkItems
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.131.0");
			}
		}

		// Token: 0x1700164F RID: 5711
		// (get) Token: 0x06005095 RID: 20629 RVA: 0x0026D9CB File Offset: 0x0026BBCB
		internal bool SupportsDeleteSiteCoreAsyncTimeout
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.157.0");
			}
		}

		// Token: 0x17001650 RID: 5712
		// (get) Token: 0x06005096 RID: 20630 RVA: 0x0026D9E2 File Offset: 0x0026BBE2
		internal bool SupportsAllowDenyList
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.99.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.133.0");
			}
		}

		// Token: 0x17001651 RID: 5713
		// (get) Token: 0x06005097 RID: 20631 RVA: 0x0026DA12 File Offset: 0x0026BC12
		internal bool SupportsProcessingIdParamForAddAndGetRunnableWorkItems
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.134.0");
			}
		}

		// Token: 0x17001652 RID: 5714
		// (get) Token: 0x06005098 RID: 20632 RVA: 0x0026DA29 File Offset: 0x0026BC29
		internal bool SupportsLogChangeExWithLogACL
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.135.0");
			}
		}

		// Token: 0x17001653 RID: 5715
		// (get) Token: 0x06005099 RID: 20633 RVA: 0x0026DA40 File Offset: 0x0026BC40
		internal bool SupportsOutputNewActivity
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.172.0");
			}
		}

		// Token: 0x17001654 RID: 5716
		// (get) Token: 0x0600509A RID: 20634 RVA: 0x0026DA57 File Offset: 0x0026BC57
		internal bool SupportsOutputActivitiesProperties
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.236.0");
			}
		}

		// Token: 0x17001655 RID: 5717
		// (get) Token: 0x0600509B RID: 20635 RVA: 0x0026DA6E File Offset: 0x0026BC6E
		internal bool SupportsAttributionForMultiAuthEditActivity
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.154.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.282.0");
			}
		}

		// Token: 0x17001656 RID: 5718
		// (get) Token: 0x0600509C RID: 20636 RVA: 0x0026DA9E File Offset: 0x0026BC9E
		internal bool SupportsSiteGroupIdAndClassification
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.138.0");
			}
		}

		// Token: 0x17001657 RID: 5719
		// (get) Token: 0x0600509D RID: 20637 RVA: 0x0026DAB5 File Offset: 0x0026BCB5
		internal bool SupportsGetSiteInfoSiteUrls
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.139.0");
			}
		}

		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x0600509E RID: 20638 RVA: 0x0026DACC File Offset: 0x0026BCCC
		internal bool SupportsSyncPermissionChanges
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.141.0");
			}
		}

		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x0600509F RID: 20639 RVA: 0x0026DAE3 File Offset: 0x0026BCE3
		internal bool SupportsQueryingByProvisionConfigId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.142.0");
			}
		}

		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x060050A0 RID: 20640 RVA: 0x0026DAFA File Offset: 0x0026BCFA
		internal bool SupportsActivities
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.161.0");
			}
		}

		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x060050A1 RID: 20641 RVA: 0x0026DB11 File Offset: 0x0026BD11
		internal bool SupportsLogActivityWrapper
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.175.0");
			}
		}

		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x060050A2 RID: 20642 RVA: 0x0026DB28 File Offset: 0x0026BD28
		internal bool SupportsActivitiesUserInfoFields
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.180.0");
			}
		}

		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x060050A3 RID: 20643 RVA: 0x0026DB3F File Offset: 0x0026BD3F
		internal bool SupportsProcessStorageMetricsChangesV4
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.103.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.143.0");
			}
		}

		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x060050A4 RID: 20644 RVA: 0x0026DB6F File Offset: 0x0026BD6F
		internal bool SupportsManagingRecyclebinItemsSecurityTrim
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.144.0");
			}
		}

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x060050A5 RID: 20645 RVA: 0x0026DB86 File Offset: 0x0026BD86
		internal bool SupportsNavNodeListTemplateTypeUpgrade
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.243.0");
			}
		}

		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x060050A6 RID: 20646 RVA: 0x0026DB9D File Offset: 0x0026BD9D
		internal bool Supports400CharFileNames
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.112.99") && this.StoredProceduresSchemaVersion >= new Version("16.0.166.0");
			}
		}

		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x060050A7 RID: 20647 RVA: 0x0026DBCD File Offset: 0x0026BDCD
		internal bool SupportsExcludePathFilterInGetSiteInfo
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.146.0");
			}
		}

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x060050A8 RID: 20648 RVA: 0x0026DBE4 File Offset: 0x0026BDE4
		internal bool SupportsGetNonEmptyListsWithTemplate
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.258.0");
			}
		}

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x060050A9 RID: 20649 RVA: 0x0026DBFB File Offset: 0x0026BDFB
		internal bool SupportsGetListsWithFlags
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.260.0");
			}
		}

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x060050AA RID: 20650 RVA: 0x0026DC12 File Offset: 0x0026BE12
		internal bool SupportsGetListItemCount
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.263.0");
			}
		}

		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x060050AB RID: 20651 RVA: 0x0026DC29 File Offset: 0x0026BE29
		internal bool SupportsGetItemIdsForUniqueIds
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.259.0");
			}
		}

		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x060050AC RID: 20652 RVA: 0x0026DC40 File Offset: 0x0026BE40
		internal bool SupportsGetGroupId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.147.0");
			}
		}

		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x060050AD RID: 20653 RVA: 0x0026DC57 File Offset: 0x0026BE57
		internal bool SupportsOrphanCleanup2
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.252.0");
			}
		}

		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x060050AE RID: 20654 RVA: 0x0026DC6E File Offset: 0x0026BE6E
		internal bool SupportsBulkOperationDetection
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.266.0") && this.SchemaVersion >= new Version("16.0.147.0");
			}
		}

		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x060050AF RID: 20655 RVA: 0x0026DC9E File Offset: 0x0026BE9E
		internal bool SupportsLimitedPermsCleanup
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.183.0");
			}
		}

		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x060050B0 RID: 20656 RVA: 0x0026DCB5 File Offset: 0x0026BEB5
		internal bool SupportsLimitedPermsCleanup3
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.200.0");
			}
		}

		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x060050B1 RID: 20657 RVA: 0x0026DCCC File Offset: 0x0026BECC
		internal bool SupportsGetRoleDefWebId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.188.0");
			}
		}

		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x060050B2 RID: 20658 RVA: 0x0026DCE3 File Offset: 0x0026BEE3
		internal bool SupportsIsPrincipalAssignedToRole
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.148.0");
			}
		}

		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x060050B3 RID: 20659 RVA: 0x0026DCFA File Offset: 0x0026BEFA
		internal bool SupportsSyncPermissionRoleChanges
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.149.0");
			}
		}

		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x060050B4 RID: 20660 RVA: 0x0026DD11 File Offset: 0x0026BF11
		internal bool SupportsUpdateDatabaseDefaultOptions
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.150.0");
			}
		}

		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x060050B5 RID: 20661 RVA: 0x0026DD28 File Offset: 0x0026BF28
		internal bool SupportsLastPropertiesChange
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.104.0");
			}
		}

		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x060050B6 RID: 20662 RVA: 0x0026DD3F File Offset: 0x0026BF3F
		internal bool SupportsAllListAuxUserModified
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.151.0");
			}
		}

		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x060050B7 RID: 20663 RVA: 0x0026DD56 File Offset: 0x0026BF56
		internal bool SupportsEmitListItemsInGroupCrawl
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.227.0");
			}
		}

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x060050B8 RID: 20664 RVA: 0x0026DD6D File Offset: 0x0026BF6D
		internal bool SupportsItemsWithParentIdsInGroupCrawl
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.253.0");
			}
		}

		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x060050B9 RID: 20665 RVA: 0x0026DD84 File Offset: 0x0026BF84
		internal bool SupportsSPDocumentLibraryRestore
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.242.0");
			}
		}

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x060050BA RID: 20666 RVA: 0x0026DD9B File Offset: 0x0026BF9B
		internal bool SupportsCreateTvpForPreBlobDrain
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.106.0");
			}
		}

		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x060050BB RID: 20667 RVA: 0x0026DDB2 File Offset: 0x0026BFB2
		internal bool SupportsIsProjectEnabled
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.152.0");
			}
		}

		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x060050BC RID: 20668 RVA: 0x0026DDC9 File Offset: 0x0026BFC9
		internal bool SupportsAlertsBulkDelete
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.176.0");
			}
		}

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x060050BD RID: 20669 RVA: 0x0026DDE0 File Offset: 0x0026BFE0
		internal bool SupportsNavigationIDInActivities
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.121.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.207.0");
			}
		}

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x060050BE RID: 20670 RVA: 0x0026DE10 File Offset: 0x0026C010
		internal bool SupportsSyncOptimizedGetChanges
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.153.0");
			}
		}

		// Token: 0x17001679 RID: 5753
		// (get) Token: 0x060050BF RID: 20671 RVA: 0x0026DE27 File Offset: 0x0026C027
		internal bool SupportsSyncFileCopy
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.193.0");
			}
		}

		// Token: 0x1700167A RID: 5754
		// (get) Token: 0x060050C0 RID: 20672 RVA: 0x0026DE3E File Offset: 0x0026C03E
		internal bool SupportsSyncOptimizedGetParents
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.177.0");
			}
		}

		// Token: 0x1700167B RID: 5755
		// (get) Token: 0x060050C1 RID: 20673 RVA: 0x0026DE55 File Offset: 0x0026C055
		internal bool SupportsListSchemaVersion
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.170.0");
			}
		}

		// Token: 0x1700167C RID: 5756
		// (get) Token: 0x060050C2 RID: 20674 RVA: 0x0026DE6C File Offset: 0x0026C06C
		internal bool SupportsScopeChangeFlag
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.192.0");
			}
		}

		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x060050C3 RID: 20675 RVA: 0x0026DE83 File Offset: 0x0026C083
		internal bool SupportsAclCache
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.135.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.233.0");
			}
		}

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x060050C4 RID: 20676 RVA: 0x0026DEB3 File Offset: 0x0026C0B3
		internal bool SupportsSubscriptionModificationFlags
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.267.0");
			}
		}

		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x060050C5 RID: 20677 RVA: 0x0026DECA File Offset: 0x0026C0CA
		internal bool SupportsExtendedPropertiesForDeletedItems
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.278.0");
			}
		}

		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x060050C6 RID: 20678 RVA: 0x0026DEE1 File Offset: 0x0026C0E1
		internal bool SupportsEventModifiedById
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.156.0");
			}
		}

		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x060050C7 RID: 20679 RVA: 0x0026DEF8 File Offset: 0x0026C0F8
		internal bool SupportsAbsSiteKeyConfig
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.108.0");
			}
		}

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x060050C8 RID: 20680 RVA: 0x0026DF0F File Offset: 0x0026C10F
		internal bool SupportsSiteAdminUpdateOnUserInfoMigration
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.162.0");
			}
		}

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x060050C9 RID: 20681 RVA: 0x0026DF26 File Offset: 0x0026C126
		internal bool SupportsGetSitePropertiesChanged
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.163.0");
			}
		}

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x060050CA RID: 20682 RVA: 0x0026DF3D File Offset: 0x0026C13D
		internal bool SupportsReplaceSiteSubscriptionId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.174.0");
			}
		}

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x060050CB RID: 20683 RVA: 0x0026DF54 File Offset: 0x0026C154
		internal bool SupportsUseContentDBToFetchSiteSubscription
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.179.0");
			}
		}

		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x060050CC RID: 20684 RVA: 0x0026DF6B File Offset: 0x0026C16B
		internal bool SupportsUseContentDBToFetchSiteNames
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.181.0");
			}
		}

		// Token: 0x17001687 RID: 5767
		// (get) Token: 0x060050CD RID: 20685 RVA: 0x0026DF82 File Offset: 0x0026C182
		internal bool SupportsUseContentDBToFetchSiteIdsForSiteSubscription
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.182.0");
			}
		}

		// Token: 0x17001688 RID: 5768
		// (get) Token: 0x060050CE RID: 20686 RVA: 0x0026DF99 File Offset: 0x0026C199
		internal bool SupportsRootWebIdInGetSitesFromSIDs
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.167.0");
			}
		}

		// Token: 0x17001689 RID: 5769
		// (get) Token: 0x060050CF RID: 20687 RVA: 0x0026DFB0 File Offset: 0x0026C1B0
		internal bool SupportsUpdateSiteHostHeader
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.169.0");
			}
		}

		// Token: 0x1700168A RID: 5770
		// (get) Token: 0x060050D0 RID: 20688 RVA: 0x0026DFC7 File Offset: 0x0026C1C7
		internal bool SupportsAuditRecycleBinDelete
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.173.0");
			}
		}

		// Token: 0x1700168B RID: 5771
		// (get) Token: 0x060050D1 RID: 20689 RVA: 0x0026DFDE File Offset: 0x0026C1DE
		internal bool SupportsWebDesignPackageId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.186.0");
			}
		}

		// Token: 0x1700168C RID: 5772
		// (get) Token: 0x060050D2 RID: 20690 RVA: 0x0026DFF5 File Offset: 0x0026C1F5
		internal bool SupportsSiteRedirect
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.191.0");
			}
		}

		// Token: 0x1700168D RID: 5773
		// (get) Token: 0x060050D3 RID: 20691 RVA: 0x0026E00C File Offset: 0x0026C20C
		internal bool SupportsBSNAllocatorsTable
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.126.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.206.0");
			}
		}

		// Token: 0x1700168E RID: 5774
		// (get) Token: 0x060050D4 RID: 20692 RVA: 0x0026E03C File Offset: 0x0026C23C
		internal bool SupportsSiteClassification
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.211.0");
			}
		}

		// Token: 0x1700168F RID: 5775
		// (get) Token: 0x060050D5 RID: 20693 RVA: 0x0026E053 File Offset: 0x0026C253
		internal bool SupportsSiteOwnerEmail
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.214.0");
			}
		}

		// Token: 0x17001690 RID: 5776
		// (get) Token: 0x060050D6 RID: 20694 RVA: 0x0026E06A File Offset: 0x0026C26A
		internal bool SupportsSiteSession
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.215.0");
			}
		}

		// Token: 0x17001691 RID: 5777
		// (get) Token: 0x060050D7 RID: 20695 RVA: 0x0026E081 File Offset: 0x0026C281
		internal bool SupportsPreviewAlloc
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.229.0");
			}
		}

		// Token: 0x17001692 RID: 5778
		// (get) Token: 0x060050D8 RID: 20696 RVA: 0x0026E098 File Offset: 0x0026C298
		internal bool SupportsCoauthPartition
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.287.0");
			}
		}

		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x060050D9 RID: 20697 RVA: 0x0026E0AF File Offset: 0x0026C2AF
		internal bool SupportsSiteDepartmentId
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPContentDatabase.SupportsSiteDepartmentIdKillSwitch, "6/23/2017", "SupportsSiteDepartmentId") && this.StoredProceduresSchemaVersion >= new Version("16.0.224.0");
			}
		}

		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x060050DA RID: 20698 RVA: 0x0026E0DE File Offset: 0x0026C2DE
		internal bool SupportsWebFlags2
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPContentDatabase.SupportsWebFlags2KillSwitch, "6/23/2017", "SupportsWebFlags2") && this.StoredProceduresSchemaVersion >= new Version("16.0.223.0");
			}
		}

		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x060050DB RID: 20699 RVA: 0x0026E10D File Offset: 0x0026C30D
		internal bool SupportsHighVolumeWriteSites
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.234.0");
			}
		}

		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x060050DC RID: 20700 RVA: 0x0026E124 File Offset: 0x0026C324
		internal bool SupportsEnumLevelVirusScanKillSwitch
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.251.0");
			}
		}

		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x060050DD RID: 20701 RVA: 0x0026E13B File Offset: 0x0026C33B
		internal bool SupportsBlobRecompressionJob
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.144.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.261.0");
			}
		}

		// Token: 0x17001698 RID: 5784
		// (get) Token: 0x060050DE RID: 20702 RVA: 0x0026E16B File Offset: 0x0026C36B
		internal bool SupportsFilteringDocsForCompressionByMinSize
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.291.0");
			}
		}

		// Token: 0x17001699 RID: 5785
		// (get) Token: 0x060050DF RID: 20703 RVA: 0x0026E182 File Offset: 0x0026C382
		internal bool SupportsActionTimeInAddDocUserAction
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.255.0");
			}
		}

		// Token: 0x1700169A RID: 5786
		// (get) Token: 0x060050E0 RID: 20704 RVA: 0x0026E199 File Offset: 0x0026C399
		internal bool SupportsUpdateInDocUserAction
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.271.0");
			}
		}

		// Token: 0x060050E1 RID: 20705 RVA: 0x0026E1B0 File Offset: 0x0026C3B0
		internal SPSiteCollection GetSites(SPUrlZone urlZone)
		{
			return new SPSiteCollection(this, urlZone);
		}

		// Token: 0x1700169B RID: 5787
		// (get) Token: 0x060050E2 RID: 20706 RVA: 0x0026E1B9 File Offset: 0x0026C3B9
		internal bool SupportsWebsToParentWebs
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.111.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.165.0");
			}
		}

		// Token: 0x1700169C RID: 5788
		// (get) Token: 0x060050E3 RID: 20707 RVA: 0x0026E1E9 File Offset: 0x0026C3E9
		internal bool SupportsListTemplateTypeColumnInNavNodesTable
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.116.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.187.0");
			}
		}

		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x060050E4 RID: 20708 RVA: 0x0026E219 File Offset: 0x0026C419
		internal bool SupportsGetItemsWithUniquePermissionsPaged
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.119.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.195.0");
			}
		}

		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x060050E5 RID: 20709 RVA: 0x0026E249 File Offset: 0x0026C449
		internal bool SupportsScheduledWorkItemsUniquePayloadId
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.120.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.196.0");
			}
		}

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x060050E6 RID: 20710 RVA: 0x0026E279 File Offset: 0x0026C479
		internal bool SupportsManagingRecyclebinItemsSecurityTrimV2
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.199.0");
			}
		}

		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x060050E7 RID: 20711 RVA: 0x0026E290 File Offset: 0x0026C490
		internal bool SupportsGetSubscriptionIdInFilePostProcessing
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.201.0");
			}
		}

		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x060050E8 RID: 20712 RVA: 0x0026E2A7 File Offset: 0x0026C4A7
		internal bool SupportsDrainWithAbsLocationId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.202.0");
			}
		}

		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x060050E9 RID: 20713 RVA: 0x0026E2BE File Offset: 0x0026C4BE
		internal bool SupportsTenantKeyId
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.123.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.203.0");
			}
		}

		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x060050EA RID: 20714 RVA: 0x0026E2EE File Offset: 0x0026C4EE
		internal bool SupportsAbsDirectWriteWithAbsLocator
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.122.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.202.0");
			}
		}

		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x060050EB RID: 20715 RVA: 0x0026E31E File Offset: 0x0026C51E
		internal bool SupportsProjectServerStatsUpdate
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.208.0");
			}
		}

		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x060050EC RID: 20716 RVA: 0x0026E335 File Offset: 0x0026C535
		internal bool SupportsAbsSiteKeyUpdate
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.125.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.205.0");
			}
		}

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x060050ED RID: 20717 RVA: 0x0026E365 File Offset: 0x0026C565
		internal bool SupportsBYOKLocatorSearchSproc
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.209.0");
			}
		}

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x060050EE RID: 20718 RVA: 0x0026E37C File Offset: 0x0026C57C
		internal bool SupportsIgnoreFilePostProcessingFlag
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.210.0");
			}
		}

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x060050EF RID: 20719 RVA: 0x0026E393 File Offset: 0x0026C593
		internal bool SupportsManagingRecyclebinItemsSecurityTrimV3
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.212.0");
			}
		}

		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x060050F0 RID: 20720 RVA: 0x0026E3AA File Offset: 0x0026C5AA
		internal bool SupportsMigrationCopyJobNewSproc
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.213.0");
			}
		}

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x060050F1 RID: 20721 RVA: 0x0026E3C1 File Offset: 0x0026C5C1
		internal bool SupportsGetSecureUrlForDocId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.293.0");
			}
		}

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x060050F2 RID: 20722 RVA: 0x0026E3D8 File Offset: 0x0026C5D8
		internal bool SupportsAddUrlColumnToActivities
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.128.0");
			}
		}

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x060050F3 RID: 20723 RVA: 0x0026E3EF File Offset: 0x0026C5EF
		internal bool SupportsAbSValidationInDrainPut
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.130.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.216.0");
			}
		}

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x060050F4 RID: 20724 RVA: 0x0026E41F File Offset: 0x0026C61F
		internal bool SupportsQuerySelectedExportUsers
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.218.0");
			}
		}

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x060050F5 RID: 20725 RVA: 0x0026E436 File Offset: 0x0026C636
		internal bool SupportsSiteDeleteBatchExtraCols
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.237.0");
			}
		}

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x060050F6 RID: 20726 RVA: 0x0026E44D File Offset: 0x0026C64D
		internal bool SupportsNewSiteKeyNotification
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.249.0");
			}
		}

		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x060050F7 RID: 20727 RVA: 0x0026E464 File Offset: 0x0026C664
		internal bool SupportsActivitiesPeople
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.221.0");
			}
		}

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x060050F8 RID: 20728 RVA: 0x0026E47B File Offset: 0x0026C67B
		internal bool SupportsGetListItemAndReserveIdV2Sproc
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.232.0");
			}
		}

		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x060050F9 RID: 20729 RVA: 0x0026E492 File Offset: 0x0026C692
		internal bool SupportsManagingRecyclebinItemsSecurityTrimV4
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.235.0");
			}
		}

		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x060050FA RID: 20730 RVA: 0x0026E4A9 File Offset: 0x0026C6A9
		internal bool SupportsSetSitesHVFlag
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.239.0");
			}
		}

		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x060050FB RID: 20731 RVA: 0x0026E4C0 File Offset: 0x0026C6C0
		internal bool SupportsFolderComplianceTag
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.138.0");
			}
		}

		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x060050FC RID: 20732 RVA: 0x0026E4D7 File Offset: 0x0026C6D7
		internal bool SupportsGetListItemAndReserveIdV2WantFlags
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.244.0");
			}
		}

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x060050FD RID: 20733 RVA: 0x0026E4EE File Offset: 0x0026C6EE
		internal bool SupportsExportListItemETagVersion
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.247.0");
			}
		}

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x060050FE RID: 20734 RVA: 0x0026E505 File Offset: 0x0026C705
		internal bool SupportsSetHVSitesStartEndTime
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.250.0");
			}
		}

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x060050FF RID: 20735 RVA: 0x0026E51C File Offset: 0x0026C71C
		internal bool SupportsNewSiteKeyLocatorSprocs
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.256.0");
			}
		}

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x06005100 RID: 20736 RVA: 0x0026E533 File Offset: 0x0026C733
		internal bool SupportsPartitionInDeadAbsBlobs
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.257.0");
			}
		}

		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x06005101 RID: 20737 RVA: 0x0026E54A File Offset: 0x0026C74A
		internal bool SupportsQueryActivities
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.264.0");
			}
		}

		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x06005102 RID: 20738 RVA: 0x0026E561 File Offset: 0x0026C761
		internal bool SupportsScanLimitActivities
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.285.0");
			}
		}

		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x06005103 RID: 20739 RVA: 0x0026E578 File Offset: 0x0026C778
		internal bool SupportFileExtendedActivities
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.268.0") && this.SchemaVersion >= new Version("16.0.148.0");
			}
		}

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x06005104 RID: 20740 RVA: 0x0026E5A8 File Offset: 0x0026C7A8
		internal bool SupportsAddWorkItemFlags
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.149.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.269.0");
			}
		}

		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x06005105 RID: 20741 RVA: 0x0026E5D8 File Offset: 0x0026C7D8
		internal bool SupportsAVMaxFileSize
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.273.0");
			}
		}

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x06005106 RID: 20742 RVA: 0x0026E5EF File Offset: 0x0026C7EF
		internal bool SupportsAddOrphanDeletedAbsBlobs
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.276.0");
			}
		}

		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x06005107 RID: 20743 RVA: 0x0026E606 File Offset: 0x0026C806
		internal bool SupportsActivitiesImportExport
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.151.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.277.0");
			}
		}

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x06005108 RID: 20744 RVA: 0x0026E636 File Offset: 0x0026C836
		internal bool SupportsDropWorkItemByItemGuid
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.280.0");
			}
		}

		// Token: 0x170016C2 RID: 5826
		// (get) Token: 0x06005109 RID: 20745 RVA: 0x0026E64D File Offset: 0x0026C84D
		internal bool SupportsStatsUpdateForContent
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.281.0");
			}
		}

		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x0600510A RID: 20746 RVA: 0x0026E664 File Offset: 0x0026C864
		internal bool SupportsDeferDiskUsageUpdateInWorkflowCleanup
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.283.0");
			}
		}

		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x0600510B RID: 20747 RVA: 0x0026E67B File Offset: 0x0026C87B
		internal bool SupportsAVLargeFileSize
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.284.0");
			}
		}

		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x0600510C RID: 20748 RVA: 0x0026E692 File Offset: 0x0026C892
		internal bool SupportsSiteSharingProperties
		{
			get
			{
				return this.SchemaVersion >= new Version("16.0.155.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.289.0");
			}
		}

		// Token: 0x170016C6 RID: 5830
		// (get) Token: 0x0600510D RID: 20749 RVA: 0x0026E6C2 File Offset: 0x0026C8C2
		internal bool SupportsGetObjectsWithUniquePermissionsPaged
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.290.0");
			}
		}

		// Token: 0x170016C7 RID: 5831
		// (get) Token: 0x0600510E RID: 20750 RVA: 0x0026E6D9 File Offset: 0x0026C8D9
		internal bool SupportsDontDropAllInWorkflowCleanup
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.294.1");
			}
		}

		// Token: 0x170016C8 RID: 5832
		// (get) Token: 0x0600510F RID: 20751 RVA: 0x0026E6F0 File Offset: 0x0026C8F0
		// (set) Token: 0x06005110 RID: 20752 RVA: 0x0026E6F8 File Offset: 0x0026C8F8
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual bool IsPaired { get; set; }

		// Token: 0x170016C9 RID: 5833
		// (get) Token: 0x06005111 RID: 20753 RVA: 0x0026E701 File Offset: 0x0026C901
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual bool CanMigrate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016CA RID: 5834
		// (get) Token: 0x06005112 RID: 20754 RVA: 0x0026E704 File Offset: 0x0026C904
		public SPRemoteBlobStorageSettings RemoteBlobStorageSettings
		{
			get
			{
				if (this.m_rbsSettings == null)
				{
					this.m_rbsSettings = new SPRemoteBlobStorageSettings();
				}
				this.m_rbsSettings.SetContentDatabase(this);
				return this.m_rbsSettings;
			}
		}

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x06005113 RID: 20755 RVA: 0x0026E72B File Offset: 0x0026C92B
		public SPSiteSubscriptionCollection SiteSubscriptions
		{
			get
			{
				return new SPSiteSubscriptionCollection(this);
			}
		}

		// Token: 0x06005114 RID: 20756 RVA: 0x0026E73C File Offset: 0x0026C93C
		public SPContentDatabase()
		{
			((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade = true;
		}

		// Token: 0x06005115 RID: 20757 RVA: 0x0026E840 File Offset: 0x0026CA40
		public override void Provision()
		{
			bool flag = (this.AddFlags & 128) != 0;
			this.BaseProvision(flag);
		}

		// Token: 0x06005116 RID: 20758 RVA: 0x0026E868 File Offset: 0x0026CA68
		internal void BaseProvision(bool fromScratch)
		{
			if (!fromScratch && base.Exists)
			{
				ULS.SendTraceTag(3408157U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database already exists. Not restoring over it.");
				fromScratch = true;
			}
			if (!fromScratch)
			{
				Dictionary<SPDatabase.DatabaseOptions, bool> dictionary = new Dictionary<SPDatabase.DatabaseOptions, bool>(1);
				dictionary.Add(SPDatabase.DatabaseOptions.AutoClose, false);
				SPDatabase.Provision(this, base.ConnectionString, SqlFile.ContentDatabasePreBake, dictionary);
				this.Invalidate();
			}
			else
			{
				Dictionary<SPDatabase.DatabaseOptions, bool> dictionary2 = new Dictionary<SPDatabase.DatabaseOptions, bool>(1);
				dictionary2.Add(SPDatabase.DatabaseOptions.AutoClose, false);
				SPDatabase.Provision(this, base.ConnectionString, SqlFile.ContentDatabase, dictionary2);
			}
			SqlConnection.ClearAllPools();
			IEnumerable<Type> registeredDatabaseExtensionTypes = SPWebService.ContentService.RegisteredDatabaseExtensionTypes;
			SPContentDatabaseExtensionCollection databaseExtensions = this.DatabaseExtensions;
			ULS.SendTraceTag(5841603U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Fetched extensions from content service.");
			foreach (Type type in registeredDatabaseExtensionTypes)
			{
				ULS.SendTraceTag(5841604U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Adding extension {0} to database.", new object[] { type.Name });
				SPContentDatabaseExtension spcontentDatabaseExtension = (SPContentDatabaseExtension)Activator.CreateInstance(type);
				databaseExtensions.Add(spcontentDatabaseExtension);
			}
			ULS.SendTraceTag(5841605U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database has {0} extensions.", new object[] { this.DatabaseExtensions.Count<SPContentDatabaseExtension>() });
			ULS.SendTraceTag(3731481U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Provisioning extensions with fromScratch = {0}.", new object[] { fromScratch });
			if (fromScratch)
			{
				databaseExtensions.ProvisionAllLatestSchemas(this);
			}
			else
			{
				databaseExtensions.ProvisionAllPrebakedCompatibleSchemas(this);
			}
			Guid databaseId = this.DatabaseId;
			if (databaseId != Guid.Empty)
			{
				base.Id = this.DatabaseId;
			}
		}

		// Token: 0x06005117 RID: 20759 RVA: 0x0026EA1C File Offset: 0x0026CC1C
		public SPChangeCollection GetChanges()
		{
			return this.GetChanges(new SPChangeQuery(true, true));
		}

		// Token: 0x06005118 RID: 20760 RVA: 0x0026EA2C File Offset: 0x0026CC2C
		public SortedList<Guid, SortedList<int, byte[]>> GetSitesFromSids(List<byte[]> UserSids, bool includeInactiveUsers)
		{
			SortedList<Guid, SortedList<int, byte[]>> sortedList = new SortedList<Guid, SortedList<int, byte[]>>();
			SPStoredProceduresContent.tvpArrayOfBinary tvpArrayOfBinary;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSitesFromSIDs(out tvpArrayOfBinary, new bool?(includeInactiveUsers)))
			{
				foreach (byte[] array in UserSids)
				{
					tvpArrayOfBinary.Add(array);
				}
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = (Guid)sqlDataReader["tp_SiteID"];
						byte[] array2 = (byte[])sqlDataReader["tp_SystemID"];
						int num = (int)sqlDataReader["tp_ID"];
						if (!sortedList.ContainsKey(guid))
						{
							sortedList.Add(guid, new SortedList<int, byte[]>());
						}
						sortedList[guid].Add(num, array2);
					}
				}
			}
			return sortedList;
		}

		// Token: 0x06005119 RID: 20761 RVA: 0x0026EB44 File Offset: 0x0026CD44
		public IReadOnlyList<SiteIdAndUserIds> GetSitesAndUsersFromUserSIDs(IEnumerable<byte[]> userSids, bool includeInactiveUsers)
		{
			List<SiteIdAndUserIds> list = new List<SiteIdAndUserIds>();
			SPStoredProceduresContent.tvpArrayOfBinary tvpArrayOfBinary;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSitesFromSIDs(out tvpArrayOfBinary, new bool?(includeInactiveUsers)))
			{
				foreach (byte[] array in userSids)
				{
					tvpArrayOfBinary.Add(array);
				}
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
				{
					int ordinal = sqlDataReader.GetOrdinal("tp_SiteID");
					bool supportsRootWebIdInGetSitesFromSIDs = this.SupportsRootWebIdInGetSitesFromSIDs;
					int num;
					if (supportsRootWebIdInGetSitesFromSIDs)
					{
						num = sqlDataReader.GetOrdinal("RootWebId");
					}
					else
					{
						num = -1;
					}
					int ordinal2 = sqlDataReader.GetOrdinal("tp_SystemID");
					int ordinal3 = sqlDataReader.GetOrdinal("tp_ID");
					Guid guid = Guid.Empty;
					List<UserIdAndSid> list2 = null;
					while (sqlDataReader.Read())
					{
						Guid guid2 = sqlDataReader.GetGuid(ordinal);
						Guid? guid3;
						if (supportsRootWebIdInGetSitesFromSIDs)
						{
							guid3 = new Guid?(sqlDataReader.GetGuid(num));
						}
						else
						{
							guid3 = null;
						}
						if (list2 == null || guid != guid2)
						{
							list2 = new List<UserIdAndSid>();
							list.Add(new SiteIdAndUserIds(guid2, guid3, list2));
							guid = guid2;
						}
						byte[] value = sqlDataReader.GetSqlBinary(ordinal2).Value;
						int @int = sqlDataReader.GetInt32(ordinal3);
						list2.Add(new UserIdAndSid(@int, value));
					}
				}
			}
			return list;
		}

		// Token: 0x0600511A RID: 20762 RVA: 0x0026ECF8 File Offset: 0x0026CEF8
		public SPChangeCollection GetChanges(SPChangeToken changeToken)
		{
			return new SPChangeCollection(this, new SPChangeQuery(true, true)
			{
				ChangeTokenStart = changeToken
			});
		}

		// Token: 0x0600511B RID: 20763 RVA: 0x0026ED1B File Offset: 0x0026CF1B
		public SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd)
		{
			return this.GetChanges(changeToken, changeTokenEnd, false, 1000L, false, false);
		}

		// Token: 0x0600511C RID: 20764 RVA: 0x0026ED30 File Offset: 0x0026CF30
		internal SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, bool ignoreStartNotFoundError, long fetchLimit, bool includeInternalSecurityPolicyChanges, bool readOnlyIntent)
		{
			return new SPChangeCollection(this, new SPChangeQuery(true, true)
			{
				ChangeTokenStart = changeToken,
				ChangeTokenEnd = changeTokenEnd,
				IgnoreStartTokenNotFoundError = ignoreStartNotFoundError,
				FetchLimit = fetchLimit,
				IncludeInternalSecurityPolicyChanges = includeInternalSecurityPolicyChanges,
				ReadOnlyIntent = readOnlyIntent
			});
		}

		// Token: 0x0600511D RID: 20765 RVA: 0x0026ED7C File Offset: 0x0026CF7C
		internal void Search_GetXml(XmlTextWriter w, bool fEnumerate, SPUrlZone urlZone, SPChangeToken changeToken)
		{
			ULS.SendTraceTag(36491419U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Start Search_GetXml for database {0}.", new object[] { this.Name });
			w.WriteStartElement("ContentDatabase");
			w.WriteStartElement("Metadata");
			w.WriteAttributeString("ChangeId", (changeToken != null) ? changeToken.ToString() : this.CurrentChangeToken.ToString());
			w.WriteAttributeString("ID", base.Id.ToString("B"));
			w.WriteEndElement();
			if (fEnumerate)
			{
				w.WriteStartElement("Sites");
				SPSiteQuery spsiteQuery = new SPSiteQuery(this);
				SPSiteInfoCollection spsiteInfoCollection = spsiteQuery.Execute();
				if (spsiteInfoCollection != null)
				{
					ULS.SendTraceTag(36491420U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Start enumerating sites for database {0}.", new object[] { this.Name });
					using (IEnumerator<SPSiteInfo> enumerator = spsiteInfoCollection.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SPSiteInfo spsiteInfo = enumerator.Current;
							try
							{
								string path = spsiteInfo.Path;
								string text = spsiteInfo.SiteId.ToString("B");
								ULS.SendTraceTag(36491421U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Discovered site {0}.", new object[] { path });
								w.WriteStartElement("Site");
								w.WriteAttributeString("URL", path);
								w.WriteAttributeString("ID", text);
								w.WriteAttributeString("SiteSubscriptionId", spsiteInfo.SiteSubscriptionId.ToString());
								w.WriteEndElement();
								ULS.SendTraceTag(36491422U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Wrote site {0} in xml.", new object[] { path });
							}
							catch (OutOfMemoryException)
							{
								throw;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(18216916U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception writing XML in GetContentDatabaseXml for ContentDB {0}. {1}", new object[] { this.Name, ex });
							}
						}
						goto IL_0220;
					}
				}
				ULS.SendTraceTag(18216917U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "No Sites returned from SiteQuery for ContentDB {0}", new object[] { this.Name });
				IL_0220:
				w.WriteEndElement();
			}
			w.WriteEndElement();
			ULS.SendTraceTag(36491423U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Finished Search_GetXml for database {0}.", new object[] { this.Name });
		}

		// Token: 0x0600511E RID: 20766 RVA: 0x0026F02C File Offset: 0x0026D22C
		private Dictionary<Tuple<Guid, Guid>, Guid> GetWebToParentWebDictionary(SPChangeCollection changes)
		{
			Dictionary<Tuple<Guid, Guid>, Guid> dictionary = new Dictionary<Tuple<Guid, Guid>, Guid>();
			for (int i = 0; i < changes.Count; i++)
			{
				SPChange spchange = changes[i];
				if (spchange is SPChangeWeb)
				{
					SPChangeWeb spchangeWeb = (SPChangeWeb)spchange;
					Tuple<Guid, Guid> tuple = Tuple.Create<Guid, Guid>(spchangeWeb.Id, spchangeWeb.SiteId);
					if (!dictionary.ContainsKey(tuple))
					{
						dictionary[tuple] = Guid.Empty;
					}
				}
			}
			if (dictionary.Count > 0)
			{
				SPStoredProceduresContent.tvpArrayOfWebs tvpArrayOfWebs;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetParentWebList(out tvpArrayOfWebs))
				{
					foreach (Tuple<Guid, Guid> tuple2 in dictionary.Keys)
					{
						tvpArrayOfWebs.Add(tuple2.Item1, tuple2.Item2);
					}
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
							Guid guid2 = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
							Guid guid3 = (sqlDataReader.IsDBNull(2) ? Guid.Empty : sqlDataReader.GetGuid(2));
							Tuple<Guid, Guid> tuple3 = Tuple.Create<Guid, Guid>(guid, guid2);
							dictionary[tuple3] = guid3;
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600511F RID: 20767 RVA: 0x0026F1B8 File Offset: 0x0026D3B8
		internal void Search_GetChangesXml(XmlTextWriter w, string startChangeId, string endChangeId, int maxItemSizeInKB, long maxChangesToFetch)
		{
			bool flag = true;
			if (SPKillSwitch.IsActivated(new Guid("2026708B-C5BA-43A9-871B-E75E0EC0000C"), "2018/03/05", "CheckReadOnlyIntentForSearch"))
			{
				flag = false;
			}
			ULS.SendTraceTag(36499485U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetChanges will be called with readonlyintent ({0})", new object[] { flag });
			SPChangeToken spchangeToken = new SPChangeToken(startChangeId);
			SPChangeToken spchangeToken2 = ((endChangeId == null || endChangeId.Trim().Length == 0) ? this.LatestChangeToken(flag) : new SPChangeToken(endChangeId));
			SPChangeCollection changes = this.GetChanges(spchangeToken, spchangeToken2, true, maxChangesToFetch, false, false);
			bool flag2 = true;
			if (flag)
			{
				if (!SPKillSwitch.IsActivated(new Guid("58F99B3A-1BEF-4639-92F2-24B479A7D6D8"), "2018/04/02", "CheckChangeTokenForSearch"))
				{
					SPChangeToken spchangeToken3 = ((endChangeId == null || endChangeId.Trim().Length == 0) ? this.CurrentChangeToken : new SPChangeToken(endChangeId));
					int num = 30;
					if ((spchangeToken3.ChangeTime - spchangeToken2.ChangeTime).TotalMinutes > (double)num)
					{
						ULS.SendTraceTag(36762275U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Database : {0} is {1} minues behind in replay", new object[]
						{
							this.DatabaseId,
							(spchangeToken3.ChangeTime - spchangeToken2.ChangeTime).TotalMinutes
						});
					}
				}
				if (changes.Count != 0)
				{
					SPChangeCollection changes2 = this.GetChanges(spchangeToken, spchangeToken2, true, maxChangesToFetch, false, true);
					flag2 = this.CheckConsistencyWithRODB(changes, changes2);
					if (!flag2)
					{
						spchangeToken2 = spchangeToken;
					}
				}
			}
			w.WriteStartElement("GetChangesResult");
			if (changes.Count != 0 && flag2)
			{
				Dictionary<Tuple<Guid, Guid>, Guid> dictionary = null;
				if (this.SupportsWebsToParentWebs)
				{
					dictionary = this.GetWebToParentWebDictionary(changes);
				}
				int i = 0;
				while (i < changes.Count)
				{
					SPChange spchange = changes[i];
					spchangeToken = spchange.ChangeToken;
					SPChangeType spchangeType = spchange.ChangeType;
					int internalModifiedById = spchange.InternalModifiedById;
					Guid guid = Guid.Empty;
					SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(spchange.SiteId, this.WebApplication.Farm);
					if (spsiteLookupInfo != null)
					{
						guid = spsiteLookupInfo.SiteSubscriptionId;
					}
					if (spchange is SPChangeSite)
					{
						SPChangeSite spchangeSite = (SPChangeSite)spchange;
						w.WriteStartElement("Site");
						w.WriteAttributeString("ObjectId", spchangeSite.SiteId.ToString("B"));
						w.WriteAttributeString("ParentId", this.DatabaseId.ToString("B"));
						if (spchangeType == SPChangeType.Delete && spchangeSite.IsDeletedForMigration != null)
						{
							w.WriteAttributeString("IsDeletedForMigration", spchangeSite.IsDeletedForMigration.ToString());
							goto IL_0779;
						}
						goto IL_0779;
					}
					else if (spchange is SPChangeWeb)
					{
						SPChangeWeb spchangeWeb = (SPChangeWeb)spchange;
						w.WriteStartElement("Web");
						w.WriteAttributeString("ObjectId", spchangeWeb.Id.ToString("B"));
						if (!this.SupportsWebsToParentWebs || dictionary == null)
						{
							goto IL_0779;
						}
						Tuple<Guid, Guid> tuple = Tuple.Create<Guid, Guid>(spchangeWeb.Id, spchangeWeb.SiteId);
						Guid guid2 = dictionary[tuple];
						if (guid2 == Guid.Empty)
						{
							w.WriteAttributeString("ParentId", spchangeWeb.SiteId.ToString("B"));
							goto IL_0779;
						}
						w.WriteAttributeString("ParentId", guid2.ToString("B"));
						goto IL_0779;
					}
					else
					{
						if (spchange is SPChangeList)
						{
							SPChangeList spchangeList = (SPChangeList)spchange;
							w.WriteStartElement("List");
							w.WriteAttributeString("ObjectId", spchangeList.Id.ToString("B"));
							w.WriteAttributeString("ParentId", spchangeList.WebId.ToString("B"));
							goto IL_0779;
						}
						if (spchange is SPChangeView)
						{
							SPChangeView spchangeView = (SPChangeView)spchange;
							w.WriteStartElement("View");
							w.WriteAttributeString("ObjectId", spchangeView.Id.ToString("B"));
							w.WriteAttributeString("ParentId", spchangeView.ListId.ToString("B"));
							w.WriteAttributeString("WebId", spchangeView.WebId.ToString("B"));
							goto IL_0779;
						}
						if (spchange is SPChangeItem)
						{
							if (!SPKillSwitch.IsActivated(SPContentDatabase.SPChangeItemKillSwitch, "7/17/2017", "SPChangeItemKillSwitch"))
							{
								SPChangeItem spchangeItem = (SPChangeItem)spchange;
								Guid uniqueId = spchangeItem.UniqueId;
								if (spchangeItem.DocsType == SPFileSystemObjectType.Folder)
								{
									w.WriteStartElement("Folder");
								}
								else
								{
									w.WriteStartElement("Item");
								}
								w.WriteAttributeString("ObjectId", spchangeItem.UniqueId.ToString("B"));
								w.WriteAttributeString("ParentId", ((spchangeItem.ParentDocId != null) ? spchangeItem.ParentDocId.Value : Guid.Empty).ToString("B"));
								w.WriteAttributeString("WebId", spchangeItem.WebId.ToString("B"));
								w.WriteAttributeString("ListId", spchangeItem.ListId.ToString("B"));
								if (spchangeItem.DeepChange && !SPKillSwitch.IsActivated(SPContentDatabase.SerializeDeepChangeKillSwitch, "11/13/2017", "SPChangeItemKillSwitch"))
								{
									w.WriteAttributeString("IsDeepChange", spchangeItem.DeepChange.ToString().ToLowerInvariant());
									goto IL_0779;
								}
								goto IL_0779;
							}
							else
							{
								SPChangeItem spchangeItem2 = (SPChangeItem)spchange;
								Guid uniqueId2 = spchangeItem2.UniqueId;
								w.WriteStartElement("Item");
								w.WriteAttributeString("ObjectId", spchangeItem2.UniqueId.ToString("B"));
								w.WriteAttributeString("ParentId", spchangeItem2.ListId.ToString("B"));
								w.WriteAttributeString("WebId", spchangeItem2.WebId.ToString("B"));
								if (spchangeItem2.DeepChange && !SPKillSwitch.IsActivated(SPContentDatabase.SerializeDeepChangeKillSwitch, "11/13/2017", "SPChangeItemKillSwitch"))
								{
									w.WriteAttributeString("IsDeepChange", spchangeItem2.DeepChange.ToString().ToLowerInvariant());
									goto IL_0779;
								}
								goto IL_0779;
							}
						}
						else if (spchange is SPChangeUser)
						{
							SPChangeUser spchangeUser = (SPChangeUser)spchange;
							if ((spchangeType == SPChangeType.Update && spchangeUser.IsSiteAdminChange) || (spchangeType == SPChangeType.Delete && spchangeUser.RequiresSiteLevelSecurityUpdate))
							{
								spchangeType = SPChangeType.AssignmentDelete;
								w.WriteStartElement("Site");
								w.WriteAttributeString("ObjectId", spchangeUser.SiteId.ToString("B"));
								w.WriteAttributeString("ParentId", this.DatabaseId.ToString("B"));
								goto IL_0779;
							}
						}
						else if (spchange is SPChangeGroup)
						{
							SPChangeGroup spchangeGroup = (SPChangeGroup)spchange;
							if (spchangeType == SPChangeType.Delete && spchangeGroup.RequiresSiteLevelSecurityUpdate)
							{
								spchangeType = SPChangeType.AssignmentDelete;
								w.WriteStartElement("Site");
								w.WriteAttributeString("ObjectId", spchangeGroup.SiteId.ToString("B"));
								w.WriteAttributeString("ParentId", this.DatabaseId.ToString("B"));
								goto IL_0779;
							}
							if (spchangeType == SPChangeType.MemberAdd || spchangeType == SPChangeType.MemberDelete)
							{
								w.WriteStartElement("Group");
								w.WriteAttributeString("ObjectId", spchangeGroup.Id.ToString());
								goto IL_0779;
							}
						}
					}
					IL_0864:
					i++;
					continue;
					IL_0779:
					w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
					w.WriteAttributeString("SiteId", spchange.SiteId.ToString("B"));
					w.WriteAttributeString("ChangeTime", (spchange.ChangeToken != null) ? spchange.ChangeToken.ChangeTime.ToString("u") : spchange.Time.ToString("u"));
					w.WriteAttributeString("ChangeType", spchangeType.ToString());
					w.WriteAttributeString("EventId", spchange.ChangeNumber.ToString());
					w.WriteAttributeString("IsUserChange", (internalModifiedById != 1073741823 && internalModifiedById != 1073741822).ToString().ToLowerInvariant());
					w.WriteEndElement();
					goto IL_0864;
				}
			}
			else
			{
				spchangeToken = spchangeToken2;
			}
			bool flag3 = spchangeToken != spchangeToken2;
			w.WriteStartElement("MoreChanges");
			w.WriteString(flag3.ToString());
			w.WriteEndElement();
			w.WriteStartElement("StartChangeId");
			w.WriteString(spchangeToken.ToString());
			w.WriteEndElement();
			w.WriteStartElement("EndChangeId");
			w.WriteString(spchangeToken2.ToString());
			w.WriteEndElement();
			w.WriteEndElement();
		}

		// Token: 0x06005120 RID: 20768 RVA: 0x0026FAA8 File Offset: 0x0026DCA8
		private bool CheckConsistencyWithRODB(SPChangeCollection spChangeCollection, SPChangeCollection spChangeCollectionRO)
		{
			bool flag = true;
			if (spChangeCollection.Count > spChangeCollectionRO.Count)
			{
				ULS.SendTraceTag(36499486U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ChangeCount : {0}  > ChangeCountRO : {1} in database : {2}, returning no changes", new object[] { spChangeCollection.Count, spChangeCollectionRO.Count, this.DatabaseId });
				flag = false;
			}
			int i = 0;
			if (flag)
			{
				for (i = 0; i < spChangeCollection.Count; i++)
				{
					if (spChangeCollection[i].ChangeNumber != spChangeCollectionRO[i].ChangeNumber)
					{
						ULS.SendTraceTag(36499487U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ChangeNumber : {0}  != ChangeNumberRO : {1} in database : {2}, returning no changes", new object[]
						{
							spChangeCollection[i].ChangeNumber,
							spChangeCollectionRO[i].ChangeNumber,
							this.DatabaseId
						});
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				int num = 30;
				if ((DateTime.UtcNow - spChangeCollection[i].ChangeTime).TotalMinutes > (double)num)
				{
					ULS.SendTraceTag(36499488U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Database : {0} is {1} minues behind in replay", new object[]
					{
						this.DatabaseId,
						(DateTime.UtcNow - spChangeCollection[i].ChangeTime).TotalMinutes
					});
				}
				return false;
			}
			return true;
		}

		// Token: 0x06005121 RID: 20769 RVA: 0x0026FC25 File Offset: 0x0026DE25
		private bool EnableEmitItemsInGroupCrawl()
		{
			return this.SupportsItemsWithParentIdsInGroupCrawl && !SPKillSwitch.IsActivated(SPContentDatabase.EnableEmitItemsInGroupCrawlKillSwitchId, "10/03/2017", "EnableEmitItemsInGroupCrawl");
		}

		// Token: 0x06005122 RID: 20770 RVA: 0x0026FC48 File Offset: 0x0026DE48
		private List<SPContentDatabase.ScopeInfoWithItems> GetScopeInfoForPrincipal(Guid siteId, int groupId, long maxToReturn, ref bool hasRoleAssignmentAtRootWeb)
		{
			List<SPContentDatabase.ScopeInfoWithItems> list = new List<SPContentDatabase.ScopeInfoWithItems>();
			using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_SecGetWebListAndItemIdsForPrincipal(new Guid?(siteId), new int?(groupId), new long?(maxToReturn)))
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						hasRoleAssignmentAtRootWeb = sqlDataReader.GetBoolean(0);
					}
					if (!hasRoleAssignmentAtRootWeb && sqlDataReader.NextResult())
					{
						while (sqlDataReader.Read())
						{
							SPContentDatabase.ScopeInfoWithItems scopeInfoWithItems = new SPContentDatabase.ScopeInfoWithItems();
							scopeInfoWithItems.WebId = sqlDataReader.GetGuid(0);
							if (sqlDataReader[1] != DBNull.Value)
							{
								scopeInfoWithItems.ListId = new Guid?(sqlDataReader.GetGuid(1));
							}
							if (sqlDataReader[2] != DBNull.Value)
							{
								scopeInfoWithItems.ItemId = new Guid?(sqlDataReader.GetGuid(2));
							}
							if (sqlDataReader[3] != DBNull.Value)
							{
								scopeInfoWithItems.ParentId = new Guid?(sqlDataReader.GetGuid(3));
							}
							list.Add(scopeInfoWithItems);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06005123 RID: 20771 RVA: 0x0026FD68 File Offset: 0x0026DF68
		internal void Search_GetChangesFromPartialChangeXml(XmlTextWriter w, Guid guidSiteId, string strGroupId)
		{
			int num = int.Parse(strGroupId);
			Guid guid = Guid.Empty;
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(guidSiteId, this.WebApplication.Farm);
			if (spsiteLookupInfo != null)
			{
				guid = spsiteLookupInfo.SiteSubscriptionId;
			}
			if (this.EnableEmitItemsInGroupCrawl())
			{
				bool flag = false;
				List<SPContentDatabase.ScopeInfoWithItems> scopeInfoForPrincipal = this.GetScopeInfoForPrincipal(guidSiteId, num, 50L, ref flag);
				w.WriteStartElement("GetChangesFromPartialChangeResult");
				if (flag || (long)scopeInfoForPrincipal.Count >= 50L)
				{
					ULS.SendTraceTag(25003016U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Search_GetChangesFromPartialChangeXml: Too many items: {0} returned. Max is {1}. Recrawling the Site {2}.", new object[]
					{
						scopeInfoForPrincipal.Count.ToString(),
						50U.ToString(),
						guidSiteId.ToString("B")
					});
					w.WriteStartElement("Site");
					w.WriteAttributeString("ObjectId", guidSiteId.ToString("B"));
					w.WriteAttributeString("ParentId", this.DatabaseId.ToString("B"));
					w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
					w.WriteAttributeString("SiteId", guidSiteId.ToString("B"));
					w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
					w.WriteEndElement();
					goto IL_077C;
				}
				using (SPSite spsite = new SPSite(guidSiteId))
				{
					if (!SPKillSwitch.IsActivated(SPContentDatabase.ThrowForNoIndexableContent, "9/25/2017", "CPS - ignore non-indexable content in Search_GetChangesFromPartialChangeXml") && spsite.IsSiteMaster)
					{
						ULS.SendTraceTag(25003017U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Search_GetChangesFromPartialChangeXml: Ingoring site ID {0} which is a sitemaster.", new object[] { spsite.ID.ToString("B") });
						w.WriteEndElement();
						return;
					}
					foreach (SPContentDatabase.ScopeInfoWithItems scopeInfoWithItems in scopeInfoForPrincipal)
					{
						using (SPWeb spweb = spsite.OpenWeb(scopeInfoWithItems.WebId))
						{
							if (!spweb.NoCrawl)
							{
								if (scopeInfoWithItems.ListId == null)
								{
									w.WriteStartElement("Web");
									w.WriteAttributeString("ObjectId", scopeInfoWithItems.WebId.ToString("B"));
									w.WriteAttributeString("ParentId", guidSiteId.ToString("B"));
									w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
								}
								else
								{
									SPList list = spweb.Lists.GetList(new Guid(scopeInfoWithItems.ListId.Value.ToString("B")), true, false);
									if (list == null || list.NoCrawl || list.Hidden)
									{
										continue;
									}
									if (scopeInfoWithItems.ItemId != null && scopeInfoWithItems.ParentId != null)
									{
										w.WriteStartElement("Item");
										w.WriteAttributeString("ObjectId", scopeInfoWithItems.ItemId.Value.ToString("B"));
										w.WriteAttributeString("ParentId", scopeInfoWithItems.ParentId.Value.ToString("B"));
										w.WriteAttributeString("WebId", scopeInfoWithItems.WebId.ToString("B"));
										w.WriteAttributeString("ListId", scopeInfoWithItems.ListId.Value.ToString("B"));
										w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
									}
									else
									{
										w.WriteStartElement("List");
										w.WriteAttributeString("ObjectId", scopeInfoWithItems.ListId.Value.ToString("B"));
										w.WriteAttributeString("ParentId", scopeInfoWithItems.WebId.ToString("B"));
										w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
									}
								}
								w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
								w.WriteAttributeString("SiteId", guidSiteId.ToString("B"));
								w.WriteEndElement();
							}
						}
					}
					goto IL_077C;
				}
			}
			bool flag2 = false;
			List<SPSite.ScopeInfo> webAndListIdsForPrincipal = SPSite.GetWebAndListIdsForPrincipal(guidSiteId, num, base.SqlSession, ref flag2);
			w.WriteStartElement("GetChangesFromPartialChangeResult");
			if (flag2 || (long)webAndListIdsForPrincipal.Count >= 50L)
			{
				ULS.SendTraceTag(25003018U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Search_GetChangesFromPartialChangeXml: Too many items: {0} returned. Max is {1}. Recrawling the Site {2}.", new object[]
				{
					webAndListIdsForPrincipal.Count.ToString(),
					50U.ToString(),
					guidSiteId.ToString("B")
				});
				w.WriteStartElement("Site");
				w.WriteAttributeString("ObjectId", guidSiteId.ToString("B"));
				w.WriteAttributeString("ParentId", this.DatabaseId.ToString("B"));
				w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
				w.WriteAttributeString("SiteId", guidSiteId.ToString("B"));
				w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
				w.WriteEndElement();
			}
			else
			{
				using (SPSite spsite2 = new SPSite(guidSiteId))
				{
					if (!SPKillSwitch.IsActivated(SPContentDatabase.ThrowForNoIndexableContent, "9/25/2017", "CPS - ignore non-indexable content in Search_GetChangesFromPartialChangeXml") && spsite2.IsSiteMaster)
					{
						ULS.SendTraceTag(25003019U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Search_GetChangesFromPartialChangeXml: Ingoring site ID {0} which is a sitemaster.", new object[] { spsite2.ID.ToString("B") });
						w.WriteEndElement();
						return;
					}
					foreach (SPSite.ScopeInfo scopeInfo in webAndListIdsForPrincipal)
					{
						using (SPWeb spweb2 = spsite2.OpenWeb(scopeInfo.WebId))
						{
							if (!spweb2.NoCrawl)
							{
								if (scopeInfo.ListId == null)
								{
									w.WriteStartElement("Web");
									w.WriteAttributeString("ObjectId", scopeInfo.WebId.ToString("B"));
									w.WriteAttributeString("ParentId", guidSiteId.ToString("B"));
									w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
								}
								else
								{
									SPList list2 = spweb2.Lists.GetList(new Guid(scopeInfo.ListId.Value.ToString("B")), true, false);
									if (list2 == null || list2.NoCrawl || list2.Hidden)
									{
										continue;
									}
									w.WriteStartElement("List");
									w.WriteAttributeString("ObjectId", scopeInfo.ListId.Value.ToString("B"));
									w.WriteAttributeString("ParentId", scopeInfo.WebId.ToString("B"));
									w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
								}
								w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
								w.WriteAttributeString("SiteId", guidSiteId.ToString("B"));
								w.WriteEndElement();
							}
						}
					}
				}
			}
			IL_077C:
			w.WriteEndElement();
		}

		// Token: 0x06005124 RID: 20772 RVA: 0x0027058C File Offset: 0x0026E78C
		public SPChangeCollection GetChanges(SPChangeQuery query)
		{
			return new SPChangeCollection(this, query);
		}

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06005125 RID: 20773 RVA: 0x00270595 File Offset: 0x0026E795
		public SPFollowableListCollection FollowableLists
		{
			get
			{
				return new SPFollowableListCollection(this);
			}
		}

		// Token: 0x06005126 RID: 20774 RVA: 0x002705A0 File Offset: 0x0026E7A0
		public bool IsSiteScheduledForDeletion(Guid siteId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_IsSiteScheduledForDeletion(new Guid?(siteId)))
			{
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x06005127 RID: 20775 RVA: 0x002705F8 File Offset: 0x0026E7F8
		public SPCorruptionChecker CorruptionChecker
		{
			get
			{
				return new SPCorruptionChecker(this);
			}
		}

		// Token: 0x06005128 RID: 20776 RVA: 0x00270600 File Offset: 0x0026E800
		public string Repair(bool DeleteCorruption)
		{
			uint num;
			return this.RepairCore(DeleteCorruption, true, out num);
		}

		// Token: 0x06005129 RID: 20777 RVA: 0x00270618 File Offset: 0x0026E818
		internal string RepairCore(bool DeleteCorruption, bool collectResults, out uint orphanCount)
		{
			StringBuilder stringBuilder = new StringBuilder();
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			uint num3 = 0U;
			object obj2 = null;
			uint num4 = 0U;
			object obj3 = null;
			uint num5 = 0U;
			object obj4 = null;
			bool[] array = null;
			object obj5;
			object obj6;
			if (!DeleteCorruption)
			{
				SPFarm.Request.DetectOrphans(base.Id, out obj5, out num, out obj6, out num2, out obj, out num3, out obj2, out num4, out obj3, out num5);
			}
			else
			{
				SPFarm.Request.RepairOrphans(base.Id, out obj5, out num, out obj6, out num2, out obj, out num3, out obj2, out num4, out obj3, out num5, out obj4);
				if (obj4 != null)
				{
					array = (bool[])obj4;
				}
			}
			List<SPMissingSecurityScope> list = this.CorruptionChecker.CheckForMissingSecurityScopesCore(DeleteCorruption);
			orphanCount = num + num2 + num3 + num4 + num5 + (uint)list.Count;
			if (!collectResults)
			{
				return string.Empty;
			}
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("OrphanedObjects");
			xmlTextWriter.WriteAttributeString("Count", orphanCount.ToString(CultureInfo.InvariantCulture));
			xmlTextWriter.Formatting = Formatting.Indented;
			SPConfigurationDatabase configurationDatabase = SPFarm.Local.ConfigurationDatabase;
			object[,] array2 = (object[,])obj5;
			for (uint num6 = 0U; num6 < num; num6 += 1U)
			{
				Guid guid = new Guid((byte[])array2[(int)((UIntPtr)0), (int)((UIntPtr)num6)]);
				xmlTextWriter.WriteStartElement("Orphan");
				xmlTextWriter.WriteAttributeString("Type", "SPSite");
				xmlTextWriter.WriteAttributeString("Id", guid.ToString("B").ToUpper(CultureInfo.InvariantCulture));
				if (obj4 != null)
				{
					xmlTextWriter.WriteAttributeString("Deleted", array[(int)((UIntPtr)num6)] ? "Yes" : "No");
					if (array[(int)((UIntPtr)num6)])
					{
						configurationDatabase.RemoveSite(guid, base.Id);
					}
				}
				xmlTextWriter.WriteEndElement();
			}
			array2 = (object[,])obj6;
			for (uint num6 = 0U; num6 < num2; num6 += 1U)
			{
				xmlTextWriter.WriteStartElement("Orphan");
				xmlTextWriter.WriteAttributeString("Type", "SPWeb");
				xmlTextWriter.WriteAttributeString("Name", (string)array2[(int)((UIntPtr)1), (int)((UIntPtr)num6)]);
				xmlTextWriter.WriteAttributeString("Id", new Guid((byte[])array2[(int)((UIntPtr)0), (int)((UIntPtr)num6)]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
				if (obj4 != null)
				{
					xmlTextWriter.WriteAttributeString("Deleted", array[(int)((UIntPtr)(num6 + num))] ? "Yes" : "No");
				}
				xmlTextWriter.WriteEndElement();
			}
			array2 = (object[,])obj;
			for (uint num6 = 0U; num6 < num3; num6 += 1U)
			{
				xmlTextWriter.WriteStartElement("Orphan");
				xmlTextWriter.WriteAttributeString("Type", "SPWeb");
				xmlTextWriter.WriteAttributeString("Name", (string)array2[(int)((UIntPtr)1), (int)((UIntPtr)num6)]);
				xmlTextWriter.WriteAttributeString("Id", new Guid((byte[])array2[(int)((UIntPtr)0), (int)((UIntPtr)num6)]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
				if (obj4 != null)
				{
					xmlTextWriter.WriteAttributeString("Deleted", array[(int)((UIntPtr)(num6 + num + num2))] ? "Yes" : "No");
				}
				xmlTextWriter.WriteEndElement();
			}
			if (obj2 != null)
			{
				array2 = (object[,])obj2;
				for (uint num6 = 0U; num6 < num4; num6 += 1U)
				{
					xmlTextWriter.WriteStartElement("Orphan");
					xmlTextWriter.WriteAttributeString("Type", "SPWeb");
					xmlTextWriter.WriteAttributeString("Id", new Guid((byte[])array2[(int)((UIntPtr)0), (int)((UIntPtr)num6)]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteAttributeString("SiteId", new Guid((byte[])array2[(int)((UIntPtr)1), (int)((UIntPtr)num6)]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
					if (obj4 != null)
					{
						xmlTextWriter.WriteAttributeString("Deleted", array[(int)((UIntPtr)(num6 + num + num2 + num3))] ? "Yes" : "No");
					}
					xmlTextWriter.WriteEndElement();
				}
			}
			array2 = (object[,])obj3;
			for (uint num6 = 0U; num6 < num5; num6 += 1U)
			{
				xmlTextWriter.WriteStartElement("Orphan");
				xmlTextWriter.WriteAttributeString("Type", "SPList");
				if (array2[(int)((UIntPtr)1), (int)((UIntPtr)num6)] != null)
				{
					xmlTextWriter.WriteAttributeString("Name", (string)array2[(int)((UIntPtr)1), (int)((UIntPtr)num6)]);
				}
				xmlTextWriter.WriteAttributeString("Id", new Guid((byte[])array2[(int)((UIntPtr)0), (int)((UIntPtr)num6)]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
				if (array2[(int)((UIntPtr)3), (int)((UIntPtr)num6)] != null)
				{
					xmlTextWriter.WriteAttributeString("SiteId", new Guid((byte[])array2[(int)((UIntPtr)3), (int)((UIntPtr)num6)]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
				}
				if (array2[(int)((UIntPtr)2), (int)((UIntPtr)num6)] != null)
				{
					xmlTextWriter.WriteAttributeString("WebId", new Guid((byte[])array2[(int)((UIntPtr)2), (int)((UIntPtr)num6)]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
				}
				if (obj4 != null)
				{
					xmlTextWriter.WriteAttributeString("Deleted", array[(int)((UIntPtr)(num6 + num + num2 + num3 + num4))] ? "Yes" : "No");
				}
				xmlTextWriter.WriteEndElement();
			}
			foreach (SPMissingSecurityScope spmissingSecurityScope in list)
			{
				xmlTextWriter.WriteStartElement("Orphan");
				xmlTextWriter.WriteAttributeString("Type", "SecurityScope");
				xmlTextWriter.WriteAttributeString("SiteId", spmissingSecurityScope.SiteId.ToString("B").ToUpper(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteAttributeString("Name", spmissingSecurityScope.ScopeUrl);
				xmlTextWriter.WriteAttributeString("InRecycleBin", spmissingSecurityScope.InRecycleBin ? "Yes" : "No");
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x0600512A RID: 20778 RVA: 0x00270C88 File Offset: 0x0026EE88
		public string RepairSiteOrphans(bool repair, bool force, bool noRetention = false)
		{
			SPContentDatabaseIntegrity spcontentDatabaseIntegrity = new SPContentDatabaseIntegrity(this.WebApplication, this, true, SPManager.Instance.Log);
			spcontentDatabaseIntegrity.CheckSiteOrphans();
			if (repair)
			{
				spcontentDatabaseIntegrity.RepairSiteOrphans(force, noRetention);
			}
			if (spcontentDatabaseIntegrity.TestResults.Count > 0)
			{
				return spcontentDatabaseIntegrity.GetResult();
			}
			return string.Empty;
		}

		// Token: 0x0600512B RID: 20779 RVA: 0x00270CD8 File Offset: 0x0026EED8
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual void Migrate()
		{
		}

		// Token: 0x0600512C RID: 20780 RVA: 0x00270CDA File Offset: 0x0026EEDA
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual void Migrate(bool includeChildren)
		{
		}

		// Token: 0x0600512D RID: 20781 RVA: 0x00270D18 File Offset: 0x0026EF18
		public override void Upgrade(bool recursively)
		{
			SPWebApplication spwebApplication = (SPWebApplication)this.UpgradeContext[typeof(SPWebApplication)];
			try
			{
				Version version;
				bool flag;
				bool flag2;
				bool flag3;
				bool flag4;
				SPDatabase.GetSqlVersion(base.SqlSession, out version, out flag, out flag2, out flag3, out flag4);
			}
			catch (SqlException)
			{
				base.UpgradeManager.Log.ErrorTag(2461980U, string.Format(CultureInfo.InvariantCulture, "Database [{0}] isn't responding. Skip upgrading", new object[] { this }));
				return;
			}
			if (spwebApplication == null)
			{
				spwebApplication = this.WebApplication;
			}
			if (spwebApplication == null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Fail to find the parent SPWebApplication when upgrading Content Database {0}", new object[] { this }));
			}
			bool flag5 = SPFarm.Local.CurrentUserIsAdministrator();
			try
			{
				base.RunWithConcurrencyRetries(delegate
				{
					this.InUpgradeSession = true;
					this.Update();
				});
				if (flag5)
				{
					SPSecurity.RunAsUser(SPUserToken.SystemAccount, delegate
					{
						this.<>n__FabricatedMethod19(recursively);
					});
				}
				else
				{
					base.Upgrade(recursively);
				}
			}
			finally
			{
				base.RunWithConcurrencyRetries(delegate
				{
					this.InUpgradeSession = false;
					this.Update();
				});
				this.Invalidate();
				base.UpgradeManager.UpgradeContext[typeof(SPWebApplication)] = null;
			}
		}

		// Token: 0x0600512E RID: 20782 RVA: 0x00270EA0 File Offset: 0x0026F0A0
		public void Move(SPContentDatabase destinationDb, List<SPSite> sitesToMove, out Dictionary<SPSite, string> failedSites)
		{
			this.Move(destinationDb, sitesToMove, null, out failedSites);
		}

		// Token: 0x0600512F RID: 20783 RVA: 0x00270EAC File Offset: 0x0026F0AC
		public void Move(SPContentDatabase destinationDb, List<SPSite> sitesToMove, Dictionary<string, string> rbsProviderMap, out Dictionary<SPSite, string> failedSites)
		{
			Dictionary<SPDeletedSite, string> dictionary = null;
			this.Move(destinationDb, sitesToMove, null, rbsProviderMap, out failedSites, out dictionary, false);
		}

		// Token: 0x06005130 RID: 20784 RVA: 0x00270ECC File Offset: 0x0026F0CC
		internal void Move(SPContentDatabase destinationDb, List<SPSite> sitesToMove, List<SPDeletedSite> deletedSitesToMove, Dictionary<string, string> rbsProviderMap, out Dictionary<SPSite, string> failedSites, out Dictionary<SPDeletedSite, string> failedDeletedSites, bool copyEvents = false)
		{
			using (new SPMonitoredScope("SPContentDatabase Move SPSites", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				Dictionary<int, int> dictionary = null;
				if (destinationDb == null)
				{
					throw new ArgumentNullException("destinationDb");
				}
				if (this.WebApplication == null || destinationDb.WebApplication == null || this.WebApplication.Id != destinationDb.WebApplication.Id)
				{
					throw new SPException(SPResource.GetString("DBMergeDifferentWebApplication", new object[0]));
				}
				if (destinationDb.MaximumSiteCount == destinationDb.CurrentSiteCount)
				{
					throw new SPException(SPResource.GetString("ContentDatabaseMaxQuota", new object[] { destinationDb.Name }));
				}
				if (rbsProviderMap != null)
				{
					SPRemoteBlobStorageSettings remoteBlobStorageSettings = this.RemoteBlobStorageSettings;
					SPRemoteBlobStorageSettings remoteBlobStorageSettings2 = destinationDb.RemoteBlobStorageSettings;
					if (!remoteBlobStorageSettings.Enabled)
					{
						ULS.SendTraceTag(1832347761U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Shallow site move: Source database is not RBS-enabled.");
						throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("rbsProviderMap");
					}
					if (!remoteBlobStorageSettings2.Enabled)
					{
						ULS.SendTraceTag(1832347762U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Shallow site move: Target database is not RBS-enabled.");
						throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("rbsProviderMap");
					}
					SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(base.SqlSession);
					Dictionary<string, int> dictionary2 = sqlRemoteBlobSession.ListProvidersWithIds();
					SqlRemoteBlobSession sqlRemoteBlobSession2 = new SqlRemoteBlobSession(destinationDb.SqlSession);
					Dictionary<string, int> dictionary3 = sqlRemoteBlobSession2.ListProvidersWithIds();
					dictionary = new Dictionary<int, int>(rbsProviderMap.Count);
					foreach (KeyValuePair<string, string> keyValuePair in rbsProviderMap)
					{
						int num;
						if (!dictionary2.TryGetValue(keyValuePair.Key, out num))
						{
							ULS.SendTraceTag(1832347763U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Shallow site move: Provider {0} not registered in source database {1}.", new object[] { keyValuePair.Key, this.Name });
							throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("rbsProviderMap");
						}
						int num2;
						if (!dictionary3.TryGetValue(keyValuePair.Value, out num2))
						{
							ULS.SendTraceTag(1832347764U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Shallow site move: Provider {0} not registered in target database {1}.", new object[] { keyValuePair.Value, destinationDb.Name });
							throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("rbsProviderMap");
						}
						dictionary.Add(num, num2);
					}
				}
				SPSiteCollectionCopier spsiteCollectionCopier = new SPSiteCollectionCopier(this, destinationDb, sitesToMove, deletedSitesToMove);
				spsiteCollectionCopier.MoveInternal(SiteLockModifier.NoChange, dictionary, out failedSites, out failedDeletedSites, copyEvents);
			}
		}

		// Token: 0x06005131 RID: 20785 RVA: 0x00271160 File Offset: 0x0026F360
		public bool DoesSiteMasterExist(string templateName, uint language, int compatibilityLevel)
		{
			return this.SiteMasterManager.DoesSiteMasterExist(templateName, language, compatibilityLevel, false);
		}

		// Token: 0x06005132 RID: 20786 RVA: 0x00271171 File Offset: 0x0026F371
		public bool DoesSiteMasterExist(string templateName, uint language, int compatibilityLevel, bool honorSoftLock)
		{
			return this.SiteMasterManager.DoesSiteMasterExist(templateName, language, compatibilityLevel, honorSoftLock);
		}

		// Token: 0x06005133 RID: 20787 RVA: 0x00271183 File Offset: 0x0026F383
		public void EnsureSiteMasterExists(string templateName, uint language, int compatibilityLevel)
		{
			this.SiteMasterManager.EnsureSiteMaster(templateName, language, compatibilityLevel, false);
		}

		// Token: 0x06005134 RID: 20788 RVA: 0x00271198 File Offset: 0x0026F398
		public SPWorkItemCollection GetActiveWorkItems(Guid workItemType)
		{
			return new SPWorkItemCollection(this, workItemType);
		}

		// Token: 0x06005135 RID: 20789 RVA: 0x002711B0 File Offset: 0x0026F3B0
		public void GetWorkItems(SPWorkItemCollection workItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			this.GetWorkItems(workItems, null, null, out dwColCount, out dwRowCount, out varWorkItems);
		}

		// Token: 0x06005136 RID: 20790 RVA: 0x002711DC File Offset: 0x0026F3DC
		private void GetWorkItems(SPWorkItemCollection workItems, Guid? siteId, int? userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			this.GetWorkItems(workItems, siteId, userId, null, null, false, out dwColCount, out dwRowCount, out varWorkItems);
		}

		// Token: 0x06005137 RID: 20791 RVA: 0x00271204 File Offset: 0x0026F404
		private void GetWorkItems(SPWorkItemCollection workItems, Guid? siteId, int? userId, bool getFutureWorkitems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			this.GetWorkItems(workItems, siteId, userId, null, null, getFutureWorkitems, out dwColCount, out dwRowCount, out varWorkItems);
		}

		// Token: 0x06005138 RID: 20792 RVA: 0x0027122C File Offset: 0x0026F42C
		private SPSqlCommand GetRunnableWorkItemsSproc(bool getFutureWorkitems, SPWorkItemCollection workItems, Guid? siteId, int? userId, Guid? subType, string textPayload)
		{
			if (userId != null && siteId == null)
			{
				throw new ArgumentException(null, "siteId");
			}
			Guid workItemType = workItems.WorkItemType;
			if (this.SupportsGetFutureDatedRunnableWorkItems && getFutureWorkitems)
			{
				Guid? guid = new Guid?(workItems.ProcessingId);
				Guid? guid2 = siteId;
				Guid? guid3 = ((guid2 != null) ? new Guid?(guid2.GetValueOrDefault()) : null);
				Guid? guid4 = new Guid?(workItemType);
				Guid? guid5 = null;
				int? num = new int?(workItems.ProcessingBatchSize);
				int? num2 = new int?(workItems.ProcessingThrottle);
				int? num3 = userId;
				int? num4 = ((num3 != null) ? new int?(num3.GetValueOrDefault()) : null);
				Guid? guid6 = subType;
				return SPStoredProceduresContent.proc_GetRunnableWorkItems(guid, guid3, guid4, guid5, num, num2, num4, (guid6 != null) ? new Guid?(guid6.GetValueOrDefault()) : null, textPayload ?? null, new bool?(getFutureWorkitems));
			}
			Guid? guid7 = new Guid?(workItems.ProcessingId);
			Guid? guid8 = siteId;
			Guid? guid9 = ((guid8 != null) ? new Guid?(guid8.GetValueOrDefault()) : null);
			Guid? guid10 = new Guid?(workItemType);
			Guid? guid11 = null;
			int? num5 = new int?(workItems.ProcessingBatchSize);
			int? num6 = new int?(workItems.ProcessingThrottle);
			int? num7 = userId;
			int? num8 = ((num7 != null) ? new int?(num7.GetValueOrDefault()) : null);
			Guid? guid12 = subType;
			return SPStoredProceduresContent.proc_GetRunnableWorkItems(guid7, guid9, guid10, guid11, num5, num6, num8, (guid12 != null) ? new Guid?(guid12.GetValueOrDefault()) : null, textPayload ?? null, null);
		}

		// Token: 0x06005139 RID: 20793 RVA: 0x002713D4 File Offset: 0x0026F5D4
		private void GetWorkItems(SPWorkItemCollection workItems, Guid? siteId, int? userId, Guid? subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			this.GetWorkItems(workItems, siteId, userId, subType, textPayload, false, out dwColCount, out dwRowCount, out varWorkItems);
		}

		// Token: 0x0600513A RID: 20794 RVA: 0x002713F8 File Offset: 0x0026F5F8
		private void GetWorkItems(SPWorkItemCollection workItems, Guid? siteId, int? userId, Guid? subType, string textPayload, bool getFutureWorkitems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			if (userId != null && siteId == null)
			{
				throw new ArgumentException(null, "siteId");
			}
			dwColCount = 0U;
			dwRowCount = 0U;
			varWorkItems = null;
			try
			{
				uint num = 0U;
				int num2 = 16;
				object[,] array = null;
				Guid workItemType = workItems.WorkItemType;
				using (SPSqlCommand runnableWorkItemsSproc = this.GetRunnableWorkItemsSproc(getFutureWorkitems, workItems, siteId, userId, subType, textPayload))
				{
					if (!this.SupportsGetRunnableWorkItemsForUser && userId != null)
					{
						runnableWorkItemsSproc.Parameters.RemoveAt("@UserId");
					}
					runnableWorkItemsSproc.CommandTimeout = 300;
					SqlSession sqlSession = base.SqlSession;
					if (sqlSession.MinimumCommandTimeout == 0 || sqlSession.MinimumCommandTimeout > runnableWorkItemsSproc.CommandTimeout)
					{
						sqlSession = new SqlSession(sqlSession);
						sqlSession.MinimumCommandTimeout = runnableWorkItemsSproc.CommandTimeout;
					}
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(runnableWorkItemsSproc, CommandBehavior.CloseConnection))
					{
						int num3 = 0;
						ArrayList arrayList = new ArrayList();
						num = 0U;
						while (sqlDataReader.Read())
						{
							object[] array2 = new object[num2];
							sqlDataReader.GetValues(array2);
							arrayList.Add(array2);
							num += 1U;
						}
						array = new object[num2, (int)((UIntPtr)num)];
						foreach (object obj in arrayList)
						{
							object[] array3 = (object[])obj;
							for (int i = 0; i < num2; i++)
							{
								array[i, num3] = array3[i];
							}
							num3++;
						}
					}
					varWorkItems = array;
					dwColCount = (uint)num2;
					dwRowCount = num;
					if (dwRowCount > 0U)
					{
						try
						{
							ULS.SendTraceTag(959657571U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "WorkItems: Type {0}: Dequeued {1} work items by database work item host", new object[]
							{
								workItemType.ToString(),
								dwRowCount
							});
						}
						catch
						{
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943208564U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x0600513B RID: 20795 RVA: 0x00271654 File Offset: 0x0026F854
		void ISPWorkItemHost.GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600513C RID: 20796 RVA: 0x0027165C File Offset: 0x0026F85C
		internal void GetWorkItemsForUser(SPWorkItemCollection workItems, Guid siteId, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException(null, "siteId");
			}
			if (userId < 0)
			{
				throw new ArgumentException(null, "userId");
			}
			dwColCount = 0U;
			dwRowCount = 0U;
			varWorkItems = null;
			if (this.SupportsGetRunnableWorkItemsForUser)
			{
				this.GetWorkItems(workItems, new Guid?(siteId), new int?(userId), out dwColCount, out dwRowCount, out varWorkItems);
			}
		}

		// Token: 0x0600513D RID: 20797 RVA: 0x002716C0 File Offset: 0x0026F8C0
		internal void GetWorkItemsForUser(SPWorkItemCollection workItems, Guid siteId, int userId, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException(null, "siteId");
			}
			if (userId < 0)
			{
				throw new ArgumentException(null, "userId");
			}
			dwColCount = 0U;
			dwRowCount = 0U;
			varWorkItems = null;
			if (this.SupportsGetRunnableWorkItemsForUser)
			{
				if (getFutureWorkItems)
				{
					this.GetWorkItems(workItems, new Guid?(siteId), new int?(userId), getFutureWorkItems, out dwColCount, out dwRowCount, out varWorkItems);
					return;
				}
				this.GetWorkItems(workItems, new Guid?(siteId), new int?(userId), out dwColCount, out dwRowCount, out varWorkItems);
			}
		}

		// Token: 0x0600513E RID: 20798 RVA: 0x00271743 File Offset: 0x0026F943
		void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600513F RID: 20799 RVA: 0x0027174A File Offset: 0x0026F94A
		void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005140 RID: 20800 RVA: 0x00271754 File Offset: 0x0026F954
		internal void GetWorkItemsWithPayload(SPWorkItemCollection workItems, Guid siteId, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException(null, "siteId");
			}
			if (userId < 0)
			{
				throw new ArgumentException(null, "userId");
			}
			if (string.IsNullOrEmpty(textPayload))
			{
				throw new ArgumentNullException("textPayload");
			}
			dwColCount = 0U;
			dwRowCount = 0U;
			varWorkItems = null;
			if (this.SupportsGetWorkItemsWithPayload)
			{
				this.GetWorkItems(workItems, new Guid?(siteId), new int?(userId), new Guid?(subType), textPayload, out dwColCount, out dwRowCount, out varWorkItems);
			}
		}

		// Token: 0x06005141 RID: 20801 RVA: 0x002717D4 File Offset: 0x0026F9D4
		internal void GetWorkItemsWithPayload(SPWorkItemCollection workItems, Guid siteId, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException(null, "siteId");
			}
			if (userId < 0)
			{
				throw new ArgumentException(null, "userId");
			}
			if (string.IsNullOrEmpty(textPayload))
			{
				throw new ArgumentNullException("textPayload");
			}
			dwColCount = 0U;
			dwRowCount = 0U;
			varWorkItems = null;
			if (this.SupportsGetWorkItemsWithPayload)
			{
				this.GetWorkItems(workItems, new Guid?(siteId), new int?(userId), new Guid?(subType), textPayload, getFutureWorkItems, out dwColCount, out dwRowCount, out varWorkItems);
			}
		}

		// Token: 0x06005142 RID: 20802 RVA: 0x00271858 File Offset: 0x0026FA58
		internal SPWorkItem GetWorkItem(Guid siteId, Guid workItemId)
		{
			SPWorkItem spworkItem = null;
			try
			{
				object[,] array = null;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetWorkItems(new Guid?(siteId), null, null, null, new Guid?(workItemId)))
				{
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							if (array != null)
							{
								ULS.SendTraceTag(35787484U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Unexpected data retrieved for work item ID '{0}'", new object[] { workItemId });
								break;
							}
							int num = 16;
							int num2 = Math.Min(num, sqlDataReader.FieldCount);
							array = new object[num, 1];
							int i;
							for (i = 0; i < num2; i++)
							{
								array[i, 0] = sqlDataReader.GetValue(i);
							}
							while (i < num)
							{
								array[i, 0] = null;
								i++;
							}
						}
					}
				}
				if (array != null)
				{
					SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(this, Guid.Empty);
					spworkItem = new SPWorkItem(spworkItemCollection, array, 0U);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35787485U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Exception from query to get work item '{0}': {1}", new object[] { workItemId, ex });
			}
			return spworkItem;
		}

		// Token: 0x06005143 RID: 20803 RVA: 0x00271A00 File Offset: 0x0026FC00
		internal SPContentDatabase(SPDatabaseServiceInstance serviceInstance, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int nWarningSiteCount, int nMaximumSiteCount, SPObjectStatus status)
			: base(strDatabaseName, serviceInstance)
		{
			base.Username = strDatabaseUsername;
			this.Details["Username"] = strDatabaseUsername;
			base.Password = strDatabasePassword;
			this.Status = status;
			this.WarningSiteCount = nWarningSiteCount;
			this.MaximumSiteCount = nMaximumSiteCount;
			((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade = true;
			this.Details["SupportsSnapshotUpgrade"] = "true";
		}

		// Token: 0x06005144 RID: 20804 RVA: 0x00271B58 File Offset: 0x0026FD58
		internal SPContentDatabase(SPDatabaseServiceInstance serviceInstance, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, string strDatabaseFailOverServer, int nWarningSiteCount, int nMaximumSiteCount, SPObjectStatus status, bool bIsSqlAzure)
			: base(strDatabaseName, serviceInstance)
		{
			base.SetIsSqlAzure(bIsSqlAzure);
			if (!string.IsNullOrEmpty(strDatabaseUsername))
			{
				base.Username = strDatabaseUsername;
				this.Details["Username"] = strDatabaseUsername;
				base.Password = strDatabasePassword;
			}
			this.Status = status;
			this.WarningSiteCount = nWarningSiteCount;
			this.MaximumSiteCount = nMaximumSiteCount;
			((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade = true;
			this.Details["SupportsSnapshotUpgrade"] = "true";
			if (!string.IsNullOrEmpty(strDatabaseFailOverServer))
			{
				base.AddFailoverServiceInstance(strDatabaseFailOverServer);
				this.Details["FailoverServiceInstance"] = strDatabaseFailOverServer;
			}
			this.m_IsUpdate = false;
		}

		// Token: 0x06005145 RID: 20805 RVA: 0x00271CE4 File Offset: 0x0026FEE4
		protected override void Validate()
		{
			base.Validate();
			if (this.m_nWarningSiteCount < 0 || this.m_nMaximumSiteCount < 0 || this.m_nMaximumSiteCount <= this.m_nWarningSiteCount || this.m_nMaximumSiteCount < this.m_nCurrentSiteCount)
			{
				throw new SPException(SPResource.GetString("CapacitySettingsOutOfRange", new object[0]));
			}
		}

		// Token: 0x06005146 RID: 20806 RVA: 0x00271D3C File Offset: 0x0026FF3C
		public static bool AreContentDatabasesCompatibleForCopy(SPContentDatabase sourceContentDatabase, SPContentDatabase targetContentDatabase)
		{
			if (sourceContentDatabase == null)
			{
				throw new ArgumentNullException("sourceContentDatabase");
			}
			if (targetContentDatabase == null)
			{
				throw new ArgumentNullException("targetContentDatabase");
			}
			if (!targetContentDatabase.IsValidSchemaForRestore(sourceContentDatabase.SchemaVersion))
			{
				ULS.SendTraceTag(5018322U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Schema version of source database {0} is not compatible with the target DB version {1}", new object[] { sourceContentDatabase.SchemaVersion, targetContentDatabase.SchemaVersion });
				return false;
			}
			bool flag;
			try
			{
				Dictionary<Type, Version> dictionary = new Dictionary<Type, Version>();
				foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)sourceContentDatabase.DatabaseExtensions))
				{
					dictionary.Add(spcontentDatabaseExtension.GetType(), spcontentDatabaseExtension.Version);
				}
				SPSqlPartitionManager spsqlPartitionManager = new SPSqlPartitionManager(targetContentDatabase.GetSchemasIncludingExtensions(), new SPLog("BACKUP"));
				spsqlPartitionManager.VerifyExtensionVersions(targetContentDatabase, dictionary);
				flag = true;
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(5018323U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Exception while checking extension versions: {0}", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x06005147 RID: 20807 RVA: 0x00271E68 File Offset: 0x00270068
		internal bool IsValidSchemaForRestore(Version restoreVer)
		{
			if (restoreVer > this.SchemaVersion)
			{
				return false;
			}
			foreach (SPContentDatabaseAction spcontentDatabaseAction in Microsoft.SharePoint.Upgrade.SPUtility.GetActionsBySequence<SPContentDatabaseSequence, SPContentDatabaseAction>())
			{
				TargetSchemaVersionAttribute versionAttribute = spcontentDatabaseAction.VersionAttribute;
				if (restoreVer < versionAttribute.TargetSchemaVersion && versionAttribute.TargetSchemaVersion <= this.SchemaVersion && versionAttribute.BreaksSerialization)
				{
					ULS.SendTraceTag(4468953U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Content Database Upgrade Action {0} is unsafe because it breaks serialization.", new object[] { versionAttribute.TargetSchemaVersion });
					return false;
				}
			}
			return true;
		}

		// Token: 0x06005148 RID: 20808 RVA: 0x00271F24 File Offset: 0x00270124
		internal void RenameHostHeaderSite(Guid siteId, string newHostHeader)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RenameHostHeaderSite(new Guid?(siteId), newHostHeader))
			{
				try
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { "http://" + newHostHeader }), ex);
					}
					throw;
				}
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x06005149 RID: 20809 RVA: 0x00271FBC File Offset: 0x002701BC
		internal void RenameHostHeaderSites(Uri currentHostHeader, Uri newHostHeader, Guid subscriptionID, bool skipSiteMapUpdate)
		{
			this.RenameHostHeaderSites(currentHostHeader, newHostHeader, subscriptionID, skipSiteMapUpdate, false);
		}

		// Token: 0x0600514A RID: 20810 RVA: 0x00271FCC File Offset: 0x002701CC
		internal void RenameHostHeaderSites(Uri currentHostHeader, Uri newHostHeader, Guid subscriptionID, bool skipSiteMapUpdate, bool skipFailures)
		{
			if (currentHostHeader == null)
			{
				throw new ArgumentNullException("currentHostHeader");
			}
			if (newHostHeader == null)
			{
				throw new ArgumentNullException("newHostHeader");
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RenameSiteHostHeaderBulk(currentHostHeader.AbsoluteUri, newHostHeader.AbsoluteUri, new Guid?(subscriptionID)))
			{
				ULS.SendTraceTag(25264970U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Start bulk updating host headers in database {0} for site subscription {1}, old value '{2}', new value '{3}'.", new object[] { this.Name, subscriptionID, currentHostHeader.AbsoluteUri, newHostHeader.AbsoluteUri });
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					if (!skipFailures)
					{
						ULS.SendTraceTag(36262538U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "FAILED renaming host headers in database {0} for site subscription {1}, old value '{2}', new value '{3}'. Error code - {4}", new object[]
						{
							this.Name,
							subscriptionID,
							currentHostHeader.AbsoluteUri,
							newHostHeader.AbsoluteUri,
							(int)SPWin32ErrorHelper.HresultFromWin32((uint)spsqlCommand.ReturnValue)
						});
						throw new SPException(string.Format(CultureInfo.InvariantCulture, "Failed renaming host header site {0}", new object[] { currentHostHeader.AbsoluteUri }), (int)SPWin32ErrorHelper.HresultFromWin32((uint)spsqlCommand.ReturnValue));
					}
					ULS.SendTraceTag(36262537U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "IGNORING failure during renaming of host headers in database {0} for site subscription {1}, old value '{2}', new value '{3}'. Error code - {4}. Continuing with other DB renames...", new object[]
					{
						this.Name,
						subscriptionID,
						currentHostHeader.AbsoluteUri,
						newHostHeader.AbsoluteUri,
						(int)SPWin32ErrorHelper.HresultFromWin32((uint)spsqlCommand.ReturnValue)
					});
				}
				else
				{
					ULS.SendTraceTag(20755091U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Successfully updated host headers in database {0} for site subscription {1}, old value '{2}', new value '{3}'.", new object[] { this.Name, subscriptionID, currentHostHeader.AbsoluteUri, newHostHeader.AbsoluteUri });
				}
			}
			if (!skipSiteMapUpdate)
			{
				Guid guid = new Guid("a1239ac7-f414-40e5-a291-5a41044d8ae2");
				if (!SPKillSwitch.IsActivated(guid, "1/6/2017", "SkipContentDBUpdateDuringHostHeaderRename"))
				{
					this.RefreshSitesInConfigurationDatabase(null, false, true);
					return;
				}
				this.RefreshSitesInConfigurationDatabase();
			}
		}

		// Token: 0x0600514B RID: 20811 RVA: 0x00272208 File Offset: 0x00270408
		internal void SetZoneForHostHeaderSiteUrl(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone)
		{
			string authority = hostHeaderSiteUri.Authority;
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetZoneForUrl(new Guid?(siteId), authority, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone)))
			{
				try
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { "http://" + authority }), ex);
					}
					throw;
				}
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x0600514C RID: 20812 RVA: 0x002722C8 File Offset: 0x002704C8
		internal void AddUrlToHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, bool overwrite)
		{
			string authority = hostHeaderSiteUri.Authority;
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddUrlToSite(new Guid?(siteId), authority, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone), appSiteDomainId, new bool?(overwrite)))
			{
				try
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { "http://" + authority }), ex);
					}
					throw;
				}
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x0600514D RID: 20813 RVA: 0x00272390 File Offset: 0x00270590
		internal void RemoveUrlFromHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri)
		{
			string authority = hostHeaderSiteUri.Authority;
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RemoveUrlFromSite(new Guid?(siteId), authority, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme))))
			{
				try
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { "http://" + authority }), ex);
					}
					throw;
				}
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x0600514E RID: 20814 RVA: 0x00272448 File Offset: 0x00270648
		private void RestoreInclusions(SPWebApplication application)
		{
			if (!this.m_IsAttachedToFarm)
			{
				throw new NotSupportedException();
			}
			ULS.SendTraceTag(1920625525U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Restoring inclusions to web application {0} based on the sites in the content database {1}.", new object[] { application.Name, this.Name });
			try
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
				Dictionary<string, int> dictionary4 = new Dictionary<string, int>();
				ULS.SendTraceTag(1920625526U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Checking the database for typical and host header sites.");
				using (SqlCommand sqlCommand = new SqlCommand("SELECT Webs.FullUrl, Sites.HostHeader FROM Webs INNER JOIN Sites ON Webs.SiteId = Sites.Id WHERE ParentWebId IS NULL"))
				{
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							bool flag = !sqlDataReader.IsDBNull(1);
							int num = @string.LastIndexOf('/');
							if (num != -1)
							{
								string text = @string.Substring(0, num);
								int num2 = 0;
								if (flag)
								{
									dictionary3.TryGetValue(text, out num2);
									num2 = (dictionary3[text] = num2 + 1);
								}
								else
								{
									dictionary.TryGetValue(text, out num2);
									num2 = (dictionary[text] = num2 + 1);
								}
							}
							if (flag)
							{
								dictionary4[@string] = 1;
							}
							else
							{
								dictionary2[@string] = 1;
							}
						}
					}
				}
				ULS.SendTraceTag(1920625527U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Restoring inclusions to the web applcation {0}, based on the sites in the content database {1}.", new object[] { application.Name, this.Name });
				this.RestoreInclusions(application.Prefixes, dictionary, dictionary2);
				ULS.SendTraceTag(1920625528U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Restoring global host header inclusions, based on the sites in the content database {0}.", new object[] { application.Name, this.Name });
				this.RestoreInclusions(application.WebService.HostHeaderPrefixes, dictionary3, dictionary4);
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS5765.Send(SPResource.GetString("UnableToRestoreInclusions", new object[] { application.Name, this.Name }));
				ULS.SendTraceTag(929445430U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Inclusion restoration failed with the following error: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600514F RID: 20815 RVA: 0x002726D8 File Offset: 0x002708D8
		private void RestoreInclusions(SPPrefixCollection prefixes, Dictionary<string, int> possibleWildcards, Dictionary<string, int> siteNames)
		{
			ULS.SendTraceTag(929445428U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Restoring wildcard inclusions.");
			bool flag = false;
			foreach (KeyValuePair<string, int> keyValuePair in possibleWildcards)
			{
				if (keyValuePair.Value > 1)
				{
					string key = keyValuePair.Key;
					if (!prefixes.Contains(key) && !siteNames.ContainsKey(key))
					{
						prefixes.AddInternal(key, SPPrefixType.WildcardInclusion);
						flag = true;
					}
				}
			}
			ULS.SendTraceTag(929445429U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Restoring explicit inclusions.");
			foreach (KeyValuePair<string, int> keyValuePair2 in siteNames)
			{
				string key2 = keyValuePair2.Key;
				int num = key2.LastIndexOf('/');
				if (num != -1)
				{
					string text = key2.Substring(0, num);
					if (prefixes.Contains(text) && prefixes.GetPrefixType(text) == SPPrefixType.WildcardInclusion)
					{
						continue;
					}
				}
				if (!prefixes.Contains(key2) && (!prefixes.Contains(string.Empty) || prefixes.GetPrefixType(string.Empty) != SPPrefixType.WildcardInclusion))
				{
					prefixes.AddInternal(key2, SPPrefixType.ExplicitInclusion);
					flag = true;
				}
			}
			if (flag)
			{
				prefixes.UpdateParent();
			}
		}

		// Token: 0x06005150 RID: 20816 RVA: 0x00272828 File Offset: 0x00270A28
		public void RefreshSitesInConfigurationDatabase()
		{
			this.RefreshSitesInConfigurationDatabase(null, true, false);
		}

		// Token: 0x06005151 RID: 20817 RVA: 0x00272834 File Offset: 0x00270A34
		internal void RefreshSitesInConfigurationDatabase(SPDatabase sitemapProviderDb, bool updateSubscriptionSettings = true, bool updateWithoutConcurrencyException = false)
		{
			ULS.SendTraceTag(25264971U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Refreshing sites in sitemap");
			if (this.SkipOrphanCheck)
			{
				return;
			}
			if (this.WebApplication != null && this.m_IsAttachedToFarm)
			{
				this.RegisterDatabaseToSiteMapDatabase(SPFarm.Local.Id, this.WebApplication.Id, sitemapProviderDb);
			}
			this.CleanupSiteMap(sitemapProviderDb);
			this.RestoreSiteMap(this.WebApplication, true, Guid.Empty, sitemapProviderDb, updateSubscriptionSettings, updateWithoutConcurrencyException);
			if (this.PromoteProperties())
			{
				if (updateWithoutConcurrencyException)
				{
					this.UpdateWithoutConcurrencyException();
				}
				else
				{
					this.Update();
				}
			}
			ULS.SendTraceTag(25264972U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully refreshed sites in sitemap");
		}

		// Token: 0x06005152 RID: 20818 RVA: 0x002728DD File Offset: 0x00270ADD
		internal void RestoreSiteMap(SPWebApplication application)
		{
			this.RestoreSiteMap(application, false);
		}

		// Token: 0x06005153 RID: 20819 RVA: 0x002728E7 File Offset: 0x00270AE7
		internal void RestoreSiteMap(SPWebApplication application, bool resyncMode)
		{
			this.RestoreSiteMap(application, resyncMode, Guid.Empty);
		}

		// Token: 0x06005154 RID: 20820 RVA: 0x002728F8 File Offset: 0x00270AF8
		public void RestoreSiteMap(SPWebApplication application, bool resyncMode, Guid restoreSiteId)
		{
			if (application.IsAdministrationWebApplication)
			{
				SPConfigurationDatabase configurationDatabase = SPWebService.ContentService.ConfigurationDatabase;
				this.RestoreSiteMap(application, resyncMode, restoreSiteId, configurationDatabase, true, false);
				return;
			}
			this.RestoreSiteMap(application, resyncMode, restoreSiteId, null, true, false);
		}

		// Token: 0x06005155 RID: 20821 RVA: 0x00272934 File Offset: 0x00270B34
		internal void RestoreSiteMap(SPWebApplication application, bool resyncMode, Guid restoreSiteId, SPDatabase sitemapProviderDb, bool updateSubscriptionSettings, bool updateWithoutConcurrencyException = false)
		{
			if (!this.m_IsAttachedToFarm)
			{
				throw new NotSupportedException();
			}
			string text = null;
			new List<AppSiteInfo>();
			ULS.SendTraceTag(929445431U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Restoring the site map from the content database {0}.", new object[] { this.Name });
			if (restoreSiteId == Guid.Empty)
			{
				this.RestoreInclusions(application);
			}
			bool isSiteRestoreCapable = this.IsSiteRestoreCapable;
			string text2;
			if (isSiteRestoreCapable)
			{
				text2 = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[AllSites]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='AppHostHeader'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, S.AppHostHeader, NULL, NULL, NULL, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, S.AppHostHeader, NULL, NULL, NULL, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam                    \r\n                    END\r\n                END\r\n                ELSE IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='RedirectUrl'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, S.RedirectUrl FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, S.RedirectUrl FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                    END\r\n                END\r\n                ELSE IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SubscriptionName'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SiteUrls'))\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                        END\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SiteUrls'))\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                        END\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, NULL, NULL, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'\r\n                END\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END                    \r\n            ";
			}
			else
			{
				text2 = "\r\n            IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]') AND\r\n                    name='SubscriptionId'))\r\n            BEGIN            \r\n                exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ELSE IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]') AND\r\n                    name='SiteGroupId'))\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, S.SiteGroupId, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, NULL, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ";
			}
			List<SPSqlRowset> list = null;
			using (SqlCommand sqlCommand = new SqlCommand(text2))
			{
				if (restoreSiteId != Guid.Empty)
				{
					sqlCommand.Parameters.Add("@SiteIdParam", SqlDbType.UniqueIdentifier).Value = restoreSiteId;
				}
				else
				{
					sqlCommand.Parameters.Add("@SiteIdParam", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				sqlCommand.CommandType = CommandType.Text;
				list = base.SqlSession.ExecuteReaderWithValues(sqlCommand, CommandBehavior.SequentialAccess);
			}
			int num = 0;
			int maximumSiteCount = this.MaximumSiteCount;
			int warningSiteCount = this.WarningSiteCount;
			bool flag = false;
			int num2 = 0;
			int num3 = 100;
			for (int i = 0; i < list[0].RowCount; i++)
			{
				text = null;
				object[] row = list[0].GetRow(i);
				Guid guid = (Guid)row[0];
				if (!(restoreSiteId != Guid.Empty) || !(restoreSiteId != guid))
				{
					Guid empty;
					if (!(row[1] is DBNull))
					{
						byte[] array = (byte[])row[1];
						empty = new Guid(array);
					}
					else
					{
						empty = Guid.Empty;
					}
					bool flag2;
					string text3;
					if (!(row[2] is DBNull))
					{
						flag2 = true;
						uint num4 = 0U;
						if (!(row[4] is DBNull))
						{
							num4 = (uint)((int)row[4]);
						}
						SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromSiteFlags(num4);
						string schemeString = SPHostHeaderSiteUri.GetSchemeString(sphostHeaderSiteUriScheme);
						text3 = string.Concat(new object[]
						{
							schemeString,
							Uri.SchemeDelimiter,
							(string)row[2],
							'/',
							(string)row[3]
						});
					}
					else
					{
						flag2 = false;
						text3 = '/' + (string)row[3];
					}
					bool flag3 = false;
					DateTime dateTime = DateTime.MinValue;
					if (isSiteRestoreCapable && !(row[5] is DBNull))
					{
						flag3 = true;
						bool flag4 = (bool)row[5];
						dateTime = (DateTime)row[6];
						if (!flag4)
						{
							goto IL_0632;
						}
					}
					string text4 = null;
					string text5 = null;
					bool flag5 = false;
					if (isSiteRestoreCapable && !(row[7] is DBNull))
					{
						string text6 = (string)row[7];
						if (!string.IsNullOrEmpty(text6))
						{
							flag5 = true;
							if (!Microsoft.SharePoint.Utilities.SPUtility.SplitAppSiteDomainPrefix(text6, ref text4, ref text5))
							{
								ULS.SendTraceTag(1628126U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Splitting the AppSiteDomainPrefix using {0} failed.", new object[] { text6 });
								Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1628127U, ULSCat.msoulscat_WSS_Topology, "InvalidArgumentText", new object[] { "AppSiteDomainPrefix" });
							}
						}
					}
					if (isSiteRestoreCapable && !(row[8] is DBNull))
					{
						if (flag5)
						{
							ULS.SendTraceTag(1628128U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The AppSiteDomainPrefix column and the SubscriptionName column exist at the same time. This content db schema is unexpected");
							Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1628129U, ULSCat.msoulscat_WSS_Topology, "InvalidArgumentText", new object[] { "SubscriptionName" });
						}
						text4 = (string)row[8];
					}
					if (isSiteRestoreCapable && !(row[9] is DBNull))
					{
						if (flag5)
						{
							ULS.SendTraceTag(1628130U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The AppSiteDomainPrefix column and the AppSiteDomainId column exist at the same time. This content db schema is unexpected");
							Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1628131U, ULSCat.msoulscat_WSS_Topology, "InvalidArgumentText", new object[] { "AppSiteDomainId" });
						}
						text5 = (string)row[9];
					}
					List<SPSiteUrl> list2 = null;
					if (isSiteRestoreCapable && !(row[10] is DBNull))
					{
						list2 = SPContentDatabase.SiteUrlsStr2Lst((string)row[10], (string)row[3]);
					}
					Guid? guid2 = null;
					string text7 = null;
					if (isSiteRestoreCapable)
					{
						if (!(row[11] is DBNull))
						{
							guid2 = new Guid?((Guid)row[11]);
						}
						if (!(row[12] is DBNull))
						{
							text7 = (string)row[12];
						}
					}
					if (!flag3)
					{
						num++;
					}
					if (this.MaximumSiteCount <= num || this.WarningSiteCount <= num)
					{
						flag = true;
						this.MaximumSiteCount = Math.Max(this.MaximumSiteCount, num + 1000);
						this.WarningSiteCount = Math.Max(this.WarningSiteCount, num + 500);
						if (updateWithoutConcurrencyException)
						{
							this.UpdateWithoutConcurrencyException();
						}
						else
						{
							this.Update();
						}
					}
					try
					{
						if (flag3 && ((this.WebApplication != null) ? (base.ConfigurationDatabase.GetDeletedSite(this, guid, sitemapProviderDb) != null) : (base.ConfigurationDatabase.GetDeletedSite(this, guid, sitemapProviderDb, application) != null)))
						{
							goto IL_0632;
						}
						if (!SPKillSwitch.IsActivated(new Guid("9209e5d4-9245-47f3-87db-a59c61153410"), "10/30/2017", "Remove site in sitemap before adding for single site restore.") && restoreSiteId != Guid.Empty)
						{
							ULS.SendTraceTag(25260097U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Trying to remove site [{0}] from sitemap.", new object[] { guid });
							base.ConfigurationDatabase.RemoveSite(guid, base.Id);
						}
						base.ConfigurationDatabase.CreateSite(application, this, text3, guid, empty, flag2, flag3, dateTime, text4, text5, list2, text7, resyncMode, sitemapProviderDb, out text);
						if (guid2 != null)
						{
							base.ConfigurationDatabase.SetSourceSiteId(guid, guid2.Value, sitemapProviderDb);
						}
					}
					catch (Exception ex)
					{
						ULSEvent.eventULS5435.Send(SPResource.GetString(CultureInfo.InvariantCulture, "UnableToRestoreSiteDuringReattach", new object[]
						{
							text3,
							guid,
							this.Name,
							base.ServiceInstance.NormalizedDataSource,
							ex.Message
						}));
						if (restoreSiteId != Guid.Empty)
						{
							throw;
						}
					}
					num2++;
					if (num2 % num3 == 0 || num2 == list[0].RowCount)
					{
						ULS.SendTraceTag(25264973U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Restoring sitemap from content DB {0}, total sites: {1}, finished sites: {2}, batch size {3}", new object[]
						{
							this.Name,
							list[0].RowCount,
							num2,
							num3
						});
					}
				}
				IL_0632:;
			}
			if (flag)
			{
				this.MaximumSiteCount = maximumSiteCount;
				this.WarningSiteCount = warningSiteCount;
				if (updateWithoutConcurrencyException)
				{
					this.UpdateWithoutConcurrencyException();
				}
				else
				{
					this.Update();
				}
			}
			if (updateSubscriptionSettings)
			{
				this.UpdateSiteSubscriptionSettings();
			}
		}

		// Token: 0x06005156 RID: 20822 RVA: 0x00272FD8 File Offset: 0x002711D8
		private void UpdateWithoutConcurrencyException()
		{
			try
			{
				this.Update();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				ULS.SendTraceTag(21599184U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPUpdatedConcurrencyException happened when trying to Update content database. exception details: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06005157 RID: 20823 RVA: 0x00273028 File Offset: 0x00271228
		private void UpdateSiteSubscriptionSettings()
		{
			if (SPSiteSubscriptionSettingsManager.Local == null)
			{
				return;
			}
			List<Guid> list = new List<Guid>();
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(SPContentDatabase.sqlGetTenantAdminSites))
				{
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = sqlDataReader.GetGuid(0);
							if (guid != Guid.Empty)
							{
								list.Add(guid);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2402134U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error querying content db (id:{0}) to get tenant admin sites. Exception details: {1}", new object[]
				{
					this.DatabaseId,
					ex.ToString()
				});
				throw ex;
			}
			foreach (Guid guid2 in list)
			{
				try
				{
					using (SPSite spsite = new SPSite(guid2))
					{
						SPTenantAdmin.SetTenantAdministrationSiteId(spsite.SiteSubscription, guid2);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(2402135U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot update the site subscription property 'TenantAdministrationSiteId for tenant admin site (id:{0}), Exception details: {1}.", new object[]
					{
						guid2,
						ex2.ToString()
					});
					if (Microsoft.SharePoint.Utilities.SPUtility.FIsFatalException(ex2))
					{
						throw ex2;
					}
				}
			}
		}

		// Token: 0x06005158 RID: 20824 RVA: 0x002731C8 File Offset: 0x002713C8
		internal static List<SPSiteUrl> SiteUrlsStr2Lst(string siteUrls, string path)
		{
			if (string.IsNullOrWhiteSpace(siteUrls))
			{
				return null;
			}
			List<SPSiteUrl> list = new List<SPSiteUrl>();
			foreach (string text in siteUrls.Split(new char[] { ';' }))
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					string[] array2 = text.Split(new char[] { ',' });
					if (array2.Length == 4)
					{
						byte b = byte.Parse(array2[0].Trim());
						string text2 = array2[1].Trim();
						if (!text2.Equals(Uri.UriSchemeHttp) && !text2.Equals(Uri.UriSchemeHttps))
						{
							throw new ArgumentException("Invalid Uri scheme in SiteUrls column");
						}
						string text3 = array2[2].Trim();
						string text4 = array2[3].Trim();
						list.Add(new SPSiteUrl
						{
							Url = new Uri(string.Concat(new object[]
							{
								text2,
								Uri.SchemeDelimiter,
								text3,
								'/',
								path
							})),
							Zone = SPSiteUrl.GetZoneFromByte(b),
							AppSiteDomainId = text4
						});
					}
				}
			}
			return list;
		}

		// Token: 0x06005159 RID: 20825 RVA: 0x00273300 File Offset: 0x00271500
		internal void CleanupSiteMap()
		{
			this.CleanupSiteMap(null);
		}

		// Token: 0x0600515A RID: 20826 RVA: 0x0027330C File Offset: 0x0027150C
		internal void CleanupSiteMap(SPDatabase sitemapProviderDb)
		{
			if (!this.m_IsAttachedToFarm)
			{
				throw new NotSupportedException();
			}
			ULS.SendTraceTag(862400873U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting sites from the site maps table that are not in content database {0}.", new object[] { this.Name });
			Guid id = this.WebApplication.Id;
			Guid id2 = base.Id;
			SPDatabase spdatabase;
			if (sitemapProviderDb != null)
			{
				spdatabase = sitemapProviderDb;
			}
			else
			{
				spdatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
			}
			string text = "\r\nSELECT \r\n    SM.Id, SM.Path, SM.DeleteTransactionId\r\nFROM \r\n    dbo.DatabaseRegistration AS DR WITH (FORCESEEK,INDEX=IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId)\r\nINNER JOIN \r\n    dbo.SiteMap AS SM WITH (FORCESEEK,INDEX=IX_SiteMap_DatabaseId_DeletionTime)\r\nON \r\n    SM.DatabaseId = DR.DatabaseId\r\nWHERE \r\n    DR.DatabaseId=@DatabaseId AND DR.FarmId=@FarmId AND DR.ApplicationId=@ApplicationId\r\nOPTION (FORCE ORDER)\r\n";
			string text2 = "\r\nSELECT \r\n    SiteMap.Id, SiteMap.Path, SiteMap.DeleteTransactionId \r\nFROM \r\n    SiteMap \r\nWHERE \r\n    SiteMap.ApplicationId=@ApplicationId AND SiteMap.DatabaseId=@DatabaseId AND @FarmId=@FarmId\r\n";
			SPSqlRowset spsqlRowset = null;
			using (SqlCommand sqlCommand = ((spdatabase is SPSiteMapDatabase) ? new SqlCommand(text) : new SqlCommand(text2)))
			{
				sqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = id;
				sqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = base.Id;
				sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = SPFarm.Local.Id;
				sqlCommand.CommandType = CommandType.Text;
				spsqlRowset = spdatabase.SqlSession.ExecuteReaderWithValues(sqlCommand, CommandBehavior.SequentialAccess)[0];
				ULS.SendTraceTag(25264974U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CleanupSiteMap: SiteMap has {0} sites in DB {1}", new object[] { spsqlRowset.RowCount, this.Name });
			}
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			for (int i = 0; i < spsqlRowset.RowCount; i++)
			{
				object[] row = spsqlRowset.GetRow(i);
				Guid guid = (Guid)row[0];
				string text3 = (string)row[1];
				byte[] array = (byte[])row[2];
				long num = 0L;
				foreach (byte b in array)
				{
					num = (num << 8) | (long)((ulong)b);
				}
				if (!this.SiteExists(guid, new bool?(num != 0L)))
				{
					ULS.SendTraceTag(862400877U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, SPResource.GetString("SyncDeleteSite", new object[] { text3 }));
					if (!dictionary.ContainsKey(guid))
					{
						dictionary.Add(guid, text3);
					}
				}
			}
			ULS.SendTraceTag(25264975U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CleanupSiteMap: Removing {0} sites from SiteMap", new object[] { dictionary.Count });
			foreach (Guid guid2 in dictionary.Keys)
			{
				try
				{
					base.ConfigurationDatabase.RemoveSite(guid2, base.Id, sitemapProviderDb);
				}
				catch (Exception ex)
				{
					ULSEvent.eventULS8055.Send(SPResource.GetString("UnableToDeleteSiteDuringResync", new object[]
					{
						dictionary[guid2],
						guid2,
						this.Name,
						base.ServiceInstance.NormalizedDataSource,
						ex.Message
					}));
				}
			}
			ULS.SendTraceTag(25264976U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully delete sites from the site maps table that are not in content database {0}.", new object[] { this.Name });
		}

		// Token: 0x0600515B RID: 20827 RVA: 0x00273674 File Offset: 0x00271874
		public void ForceDeleteSite(Guid siteId, bool gradualDelete, bool restorable)
		{
			this.ForceDeleteSite(siteId, gradualDelete, restorable, true, false);
		}

		// Token: 0x0600515C RID: 20828 RVA: 0x00273681 File Offset: 0x00271881
		public void ForceDeleteSite(Guid siteId, bool gradualDelete, bool restorable, bool updateSiteMap)
		{
			this.ForceDeleteSite(siteId, gradualDelete, restorable, updateSiteMap, false);
		}

		// Token: 0x0600515D RID: 20829 RVA: 0x0027368F File Offset: 0x0027188F
		public void ForceDeleteSite(Guid siteId, bool gradualDelete, bool restorable, bool updateSiteMap, bool deleteIsForMigration)
		{
			this.ForceDeleteSite(siteId, gradualDelete, restorable, updateSiteMap, deleteIsForMigration, false);
		}

		// Token: 0x0600515E RID: 20830 RVA: 0x002736DC File Offset: 0x002718DC
		public void ForceDeleteSite(Guid siteId, bool gradualDelete, bool restorable, bool updateSiteMap, bool deleteIsForMigration, bool executeImmediately)
		{
			if (restorable && (!this.IsSiteRestoreCapable || !gradualDelete))
			{
				throw new NotSupportedException();
			}
			if (executeImmediately && (!gradualDelete || restorable || !this.SupportsSiteDeleteBatchExtraCols))
			{
				throw new NotSupportedException();
			}
			if (this.WebApplication != null)
			{
				this.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
				{
					extension.PreSiteDelete(siteId, this.Id, this.WebApplication.Id, gradualDelete, deleteIsForMigration);
				}, false);
			}
			ULS.SendTraceTag(18643024U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Trying to Deleting of the app site (ID = {0}) without check compliance settings .", new object[] { siteId.ToString() });
			if (gradualDelete)
			{
				Guid? guid = new Guid?(siteId);
				bool? flag = new bool?(restorable);
				bool? flag2 = new bool?(deleteIsForMigration);
				int? num = null;
				bool? flag3 = new bool?(false);
				SPStoredProceduresContent.tvpArrayOfStrings tvpArrayOfStrings;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteSiteAsync(guid, flag, flag2, out tvpArrayOfStrings, null, num, flag3))
				{
					if (!this.SupportsDeferSiteDeleteEvent)
					{
						spsqlCommand.Parameters.RemoveAt("@DeferSiteDeleteEvent");
					}
					if (!this.SupportsComplianceTag && spsqlCommand.Parameters.Contains("@CheckComplianceFlags"))
					{
						spsqlCommand.Parameters.RemoveAt("@CheckComplianceFlags");
					}
					foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)this.DatabaseExtensions))
					{
						if (!string.IsNullOrEmpty(spcontentDatabaseExtension.SiteDeletionStoredProcedureName))
						{
							tvpArrayOfStrings.Add(spcontentDatabaseExtension.SiteDeletionStoredProcedureName);
						}
					}
					spsqlCommand.CommandTimeout = 0;
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
					goto IL_029D;
				}
			}
			SPStoredProceduresContent.tvpArrayOfStrings tvpArrayOfStrings2;
			using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_DeleteSite(new Guid?(siteId), new int?(0), new bool?(deleteIsForMigration), out tvpArrayOfStrings2, null))
			{
				if (!this.SupportsComplianceTag && spsqlCommand2.Parameters.Contains("@CheckComplianceFlags"))
				{
					spsqlCommand2.Parameters.RemoveAt("@CheckComplianceFlags");
				}
				foreach (SPContentDatabaseExtension spcontentDatabaseExtension2 in ((IEnumerable<SPContentDatabaseExtension>)this.DatabaseExtensions))
				{
					if (!string.IsNullOrEmpty(spcontentDatabaseExtension2.SiteDeletionStoredProcedureName))
					{
						tvpArrayOfStrings2.Add(spcontentDatabaseExtension2.SiteDeletionStoredProcedureName);
					}
				}
				spsqlCommand2.CommandTimeout = 0;
				base.SqlSession.ExecuteNonQuery(spsqlCommand2);
			}
			IL_029D:
			if (this.IsAttachedToFarm && updateSiteMap)
			{
				if (restorable)
				{
					base.ConfigurationDatabase.RecycleSite(siteId, base.Id);
				}
				else
				{
					base.ConfigurationDatabase.RemoveSite(siteId, base.Id);
				}
			}
			if (executeImmediately)
			{
				this.ProcessSiteDeleteRequestImmediately(siteId, restorable, deleteIsForMigration);
			}
		}

		// Token: 0x0600515F RID: 20831 RVA: 0x00273A18 File Offset: 0x00271C18
		private void ProcessSiteDeleteRequestImmediately(Guid siteId, bool restorable, bool deleteIsForMigration)
		{
			if (!this.SupportsSiteDeleteBatchExtraCols || restorable)
			{
				return;
			}
			long num = -1L;
			Guid guid = Guid.Empty;
			string text = null;
			string text2 = null;
			uint num2 = 0U;
			ULS.SendTraceTag(24143383U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ProcessSiteDeleteRequestImmediately processing Database = {0} SiteId = {1} restorable: {2} deleteIsForMigration: {3}.", new object[]
			{
				base.Id.ToString(),
				siteId.ToString(),
				restorable,
				deleteIsForMigration
			});
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteDeletionRequest(new Guid?(siteId), new bool?(restorable), new bool?(deleteIsForMigration)))
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.Read())
					{
						num = sqlDataReader.GetInt64(0);
						if (!sqlDataReader.IsDBNull(1))
						{
							guid = sqlDataReader.GetGuid(1);
						}
						if (!sqlDataReader.IsDBNull(2))
						{
							text = sqlDataReader.GetString(2);
						}
						if (!sqlDataReader.IsDBNull(3))
						{
							text2 = sqlDataReader.GetString(3);
						}
						if (!sqlDataReader.IsDBNull(4))
						{
							num2 = (uint)sqlDataReader.GetInt32(4);
						}
					}
				}
			}
			if (num != -1L)
			{
				SPContentDatabase.ProcessDeleteSiteAsyncRequest(this, null, num, siteId, guid, text2, text, num2, deleteIsForMigration, 86400);
			}
			if (this.IsSiteScheduledForDeletion(siteId))
			{
				ULS.SendTraceTag(24412507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ProcessSiteDeleteRequestImmediately failed to completely remove the site from the database. Database = {0} SiteId = {1} restorable: {2} deleteIsForMigration: {3}.", new object[]
				{
					base.Id.ToString(),
					siteId.ToString(),
					restorable,
					deleteIsForMigration
				});
				throw new SPException(SPResource.GetString("ErrorSiteStillInDeletionQueue", new object[0]), -2130575128);
			}
		}

		// Token: 0x06005160 RID: 20832 RVA: 0x00273C00 File Offset: 0x00271E00
		internal void ForceGradualDeleteAllSitesExcept(Guid[] siteIds, int daysToRetain = 0)
		{
			if (!this.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			int siteDeletionDateOffset = this.GetSiteDeletionDateOffset(daysToRetain);
			SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteAllSitesBut(out tvpArrayOfGuids, new int?(siteDeletionDateOffset)))
			{
				foreach (Guid guid in siteIds)
				{
					tvpArrayOfGuids.Add(guid);
				}
				bool bindRequestGuid = base.SqlSession.BindRequestGuid;
				try
				{
					if (!this.Supports_proc_DeleteAllSitesButV2)
					{
						base.SqlSession.BindRequestGuid = false;
					}
					if (!this.Supports_proc_DeleteAllSitesButV3)
					{
						spsqlCommand.Parameters.RemoveAt("@DateOffset");
					}
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				finally
				{
					base.SqlSession.BindRequestGuid = bindRequestGuid;
				}
			}
		}

		// Token: 0x06005161 RID: 20833 RVA: 0x00273CFC File Offset: 0x00271EFC
		public void ForceGradualDeleteSites(Guid[] siteIds)
		{
			if (!this.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (this.Supports_proc_GradualDeleteSites)
			{
				SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
				SPStoredProceduresContent.tvpArrayOfStrings tvpArrayOfStrings;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GradualDeleteSites(out tvpArrayOfGuids, out tvpArrayOfStrings, null))
				{
					foreach (Guid guid in siteIds)
					{
						tvpArrayOfGuids.Add(guid);
					}
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
					return;
				}
			}
			using (SPSqlCommand spsqlCommand2 = new SPSqlCommand())
			{
				spsqlCommand2.SetQuery("\r\n            DECLARE Delete_Sites_Cursor CURSOR LOCAL FAST_FORWARD READ_ONLY FOR\r\n            SELECT\r\n                GuidValue\r\n            FROM\r\n                @SiteIds\r\n            DECLARE @siteId UNIQUEIDENTIFIER\r\n            OPEN Delete_Sites_Cursor\r\n            FETCH NEXT FROM Delete_Sites_Cursor INTO @siteId;\r\n            WHILE @@FETCH_STATUS = 0\r\n            BEGIN\r\n                EXEC proc_DeleteSiteAsync @siteId, 0, 1\r\n                FETCH NEXT FROM Delete_Sites_Cursor INTO @siteId\r\n            END\r\n            CLOSE Delete_Sites_Cursor\r\n            DEALLOCATE Delete_Sites_Cursor");
				SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids2 = new SPStoredProceduresContent.tvpArrayOfGuids(spsqlCommand2, "@SiteIds");
				foreach (Guid guid2 in siteIds)
				{
					tvpArrayOfGuids2.Add(guid2);
				}
				base.SqlSession.ExecuteNonQuery(spsqlCommand2);
			}
		}

		// Token: 0x06005162 RID: 20834 RVA: 0x00273E24 File Offset: 0x00272024
		public void ForceGradualDeleteSites(Guid[] siteIds, int daysToRetain)
		{
			if (!this.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (this.Supports_proc_DelayedSiteDeletion)
			{
				int siteDeletionDateOffset = this.GetSiteDeletionDateOffset(daysToRetain);
				SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
				SPStoredProceduresContent.tvpArrayOfStrings tvpArrayOfStrings;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GradualDeleteSites(out tvpArrayOfGuids, out tvpArrayOfStrings, new int?(siteDeletionDateOffset)))
				{
					foreach (Guid guid in siteIds)
					{
						tvpArrayOfGuids.Add(guid);
					}
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
					return;
				}
			}
			this.ForceGradualDeleteSites(siteIds);
		}

		// Token: 0x06005163 RID: 20835 RVA: 0x00273EDC File Offset: 0x002720DC
		private int GetSiteDeletionDateOffset(int daysToRetain)
		{
			int num = this.WebApplication.RecycleBinRetentionPeriod - daysToRetain;
			if (num <= 0)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x06005164 RID: 20836 RVA: 0x00273F00 File Offset: 0x00272100
		internal bool SiteExists(Guid id, bool? bDeleted)
		{
			bool flag;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SiteCollectionExists(new Guid?(id), bDeleted))
			{
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue == 1)
				{
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06005165 RID: 20837 RVA: 0x00273F5C File Offset: 0x0027215C
		internal static bool ProcessDeleteSiteAsyncRequest(SPContentDatabase db, SPJobState js, long deletionId, Guid siteId, Guid subscriptionId, string strHostHeader, string strWebsFullUrl, uint siteFlags, bool deleteIsForMigration, int secDeleteSiteCoreAsyncTimeOut)
		{
			int num = 0;
			bool flag = false;
			while (!SPContentDatabase.ShouldStop(js) && !flag)
			{
				num++;
				flag = SPContentDatabase.CallAsyncDeleteSiteSproc(db, siteId, deletionId, deleteIsForMigration, secDeleteSiteCoreAsyncTimeOut);
			}
			if (num > 240)
			{
				ULS.SendTraceTag(24143384U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 240 batches.", new object[] { siteId.ToString() });
			}
			else if (num > 120)
			{
				ULS.SendTraceTag(24143385U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 120 batches.", new object[] { siteId.ToString() });
			}
			else if (num > 60)
			{
				ULS.SendTraceTag(24143386U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 60 batches.", new object[] { siteId.ToString() });
			}
			else if (num > 30)
			{
				ULS.SendTraceTag(24143387U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 30 batches.", new object[] { siteId.ToString() });
			}
			else if (num > 1)
			{
				ULS.SendTraceTag(24143388U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 1 batch.", new object[] { siteId.ToString() });
			}
			ULS.SendTraceTag(24143389U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required {1} batch(es).", new object[]
			{
				siteId.ToString(),
				num.ToString(CultureInfo.InvariantCulture)
			});
			if (SPContentDatabase.ShouldStop(js))
			{
				if (!flag)
				{
					ULS.SendTraceTag(24143391U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Should stop set on SiteId = {0}. Delete Not Finished. Exit now.", new object[] { siteId.ToString() });
					return true;
				}
				ULS.SendTraceTag(24143390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Should stop set on SiteId = {0}. Delete Finished.", new object[] { siteId.ToString() });
			}
			SPApp.SuperuserUninstallEntireSite(siteId, db.SqlSession, db.Id);
			return SPContentDatabase.ShouldStop(js);
		}

		// Token: 0x06005166 RID: 20838 RVA: 0x00274172 File Offset: 0x00272372
		private static bool ShouldStop(SPJobState js)
		{
			return js != null && js.ShouldStop;
		}

		// Token: 0x06005167 RID: 20839 RVA: 0x002741B8 File Offset: 0x002723B8
		private static bool CallAsyncDeleteSiteSproc(SPContentDatabase db, Guid siteId, long deletionId, bool deleteIsForMigration, int secDeleteSiteCoreAsyncTimeOut)
		{
			ULS.SendTraceTag(24143395U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Currently deleting the site (ID = {0}) that was scheduled for deletion.", new object[] { siteId.ToString() });
			if (db.WebApplication != null)
			{
				db.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
				{
					extension.PreSiteDelete(siteId, db.Id, db.WebApplication.Id, true, deleteIsForMigration);
				}, false);
			}
			SPStoredProceduresContent.tvpArrayOfStrings tvpArrayOfStrings;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteSiteCoreAsync(new Guid?(siteId), new long?(deletionId), out tvpArrayOfStrings, new int?(secDeleteSiteCoreAsyncTimeOut)))
			{
				SqlParameterCollection parameters = spsqlCommand.Parameters;
				foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)db.DatabaseExtensions))
				{
					if (!string.IsNullOrEmpty(spcontentDatabaseExtension.SiteDeletionStoredProcedureName))
					{
						tvpArrayOfStrings.Add(spcontentDatabaseExtension.SiteDeletionStoredProcedureName);
					}
				}
				if (!db.SupportsDeleteSiteCoreAsyncTimeout && parameters.Contains("@TimeoutSeconds"))
				{
					parameters.RemoveAt("@TimeoutSeconds");
				}
				bool bindRequestGuid = db.SqlSession.BindRequestGuid;
				try
				{
					db.SqlSession.BindRequestGuid = db.SupportsDeferSiteDeleteEvent;
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				finally
				{
					db.SqlSession.BindRequestGuid = bindRequestGuid;
				}
				int returnValue = spsqlCommand.ReturnValue;
				switch (returnValue)
				{
				case 0:
				case 1:
					break;
				case 2:
					return true;
				default:
					if (returnValue == 212)
					{
						return true;
					}
					if (returnValue == 1237)
					{
						return false;
					}
					break;
				}
			}
			db.ConfigurationDatabase.RemoveSite(siteId, db.Id);
			return true;
		}

		// Token: 0x06005168 RID: 20840 RVA: 0x00274410 File Offset: 0x00272610
		internal void LogChange(Guid siteId, SPChangeCollection.SPChangeTypeSQL type, SPChangeCollection.SPChangeObjectType o, int? Int0 = null)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_LogChange(new Guid?(siteId), null, null, null, null, null, Int0, null, new int?((int)type), new int?((int)o), null, null, null, null, null, SPSecurity.GetCurrentThreadUserLoginFallbackToEnvironment(), new bool?(false)))
			{
				if (!this.SupportsActivities && spsqlCommand.Parameters.Contains("@bLogActivity"))
				{
					spsqlCommand.Parameters.RemoveAt("@bLogActivity");
				}
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06005169 RID: 20841 RVA: 0x002744EC File Offset: 0x002726EC
		internal void LogRestoreEvent()
		{
			if (!this.m_IsAttachedToFarm)
			{
				throw new NotSupportedException();
			}
			try
			{
				this.LogChange(Guid.Empty, SPChangeCollection.SPChangeTypeSQL.Restore, SPChangeCollection.SPChangeObjectType.Site, null);
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(3543266U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Fail to log a restore event in database {0} with error {1}", new object[] { this, ex.Number });
				if (ex == null || (ex.Number != 3906 && ex.Number != 40682))
				{
					throw;
				}
				ULS.SendTraceTag(1667445862U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Fail to log a restore event in a read-only database {0}", new object[] { this });
			}
		}

		// Token: 0x0600516A RID: 20842 RVA: 0x002745AC File Offset: 0x002727AC
		internal void FlushChangeLog()
		{
			if (base.Exists)
			{
				string text = null;
				Version version = new Version(15, 0, 55, 0);
				if (this.SchemaVersion < version)
				{
					text = "\r\n                        DECLARE @ChangesDeleted int\r\n                        SET @ChangesDeleted = -1\r\n\r\n                        WHILE (@ChangesDeleted <> 0)\r\n                        BEGIN\r\n                            EXEC dbo.proc_DeleteChanges -1, NULL, @ChangesDeleted OUTPUT\r\n                        END\r\n                    \r\n                        DELETE FROM [TimerLock]";
				}
				using (SqlCommand sqlCommand = ((this.SchemaVersion < version) ? new SqlCommand(text) : SPStoredProceduresContent.proc_FlushChangeLog()))
				{
					try
					{
						base.SqlSession.ExecuteNonQuery(sqlCommand);
					}
					catch (SqlException ex)
					{
						if (ex == null || ex.Number != 3906)
						{
							throw;
						}
						ULS.SendTraceTag(1667445863U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Fail to flush change logs in a read-only database {0} on {1}", new object[] { this.Name, this.Server });
					}
				}
			}
		}

		// Token: 0x0600516B RID: 20843 RVA: 0x0027468C File Offset: 0x0027288C
		internal void DemoteProperties()
		{
			XmlDocument stateXml = base.GetStateXml(true);
			if (stateXml.DocumentElement.ChildNodes.Count > 0)
			{
				this.SetDatabaseInformation("SPObject", stateXml.DocumentElement.OuterXml);
			}
		}

		// Token: 0x0600516C RID: 20844 RVA: 0x002746CC File Offset: 0x002728CC
		internal bool PromoteProperties()
		{
			string databaseInformation = this.GetDatabaseInformation("SPObject");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(databaseInformation)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				base.SetStateXml(xmlDocument);
				return true;
			}
			return false;
		}

		// Token: 0x0600516D RID: 20845 RVA: 0x00274734 File Offset: 0x00272934
		internal void SetDatabaseInformation(string name, string value)
		{
			this.EnsureAttachedToFarm();
			try
			{
				SqlSession sqlSession = base.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetDatabaseInformation(name, value))
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(22582405U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to set database information {0} for database {1}. Exception : {2}", new object[]
				{
					name,
					base.Id,
					ex.ToString()
				});
			}
		}

		// Token: 0x0600516E RID: 20846 RVA: 0x002747D0 File Offset: 0x002729D0
		internal string GetDatabaseInformation(string name)
		{
			string text = null;
			int num = 6;
			do
			{
				try
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDatabaseInformation(name))
					{
						using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
						{
							if (sqlDataReader.Read())
							{
								if (sqlDataReader.FieldCount == 1 && !sqlDataReader.IsDBNull(0))
								{
									text = sqlDataReader.GetString(0);
								}
								else if (sqlDataReader.FieldCount == 2 && !sqlDataReader.IsDBNull(0))
								{
									string @string = sqlDataReader.GetString(0);
									text = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
									if (string.Compare(name, @string, StringComparison.OrdinalIgnoreCase) != 0)
									{
										while (sqlDataReader.Read())
										{
											string text2 = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
											text = ((text == null) ? text2 : (text + text2));
										}
									}
								}
							}
							num = 0;
						}
					}
				}
				catch (SqlException ex)
				{
					if (num == 0)
					{
						ULS.SendTraceTag(4302977U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to retrieve the database information {0} for database {1} after retries.  The last exception is: {2}", new object[]
						{
							name,
							base.Id,
							ex.ToString()
						});
					}
					else
					{
						Thread.Sleep(10000);
					}
				}
				catch (InvalidOperationException ex2)
				{
					ULS.SendTraceTag(6959305U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to retrieve the database information {0} for database {1}. Exception is: {2}", new object[]
					{
						name,
						base.Id,
						ex2.ToString()
					});
					break;
				}
			}
			while (num-- > 0);
			return text;
		}

		// Token: 0x0600516F RID: 20847 RVA: 0x00274990 File Offset: 0x00272B90
		internal void UpdateSiteCount(int newValue)
		{
			this.m_nCurrentSiteCount = newValue;
		}

		// Token: 0x06005170 RID: 20848 RVA: 0x00274999 File Offset: 0x00272B99
		internal void RegisterDatabaseToSiteMapDatabase(Guid farmId, Guid applicationId)
		{
			this.RegisterDatabaseToSiteMapDatabase(farmId, applicationId, null);
		}

		// Token: 0x06005171 RID: 20849 RVA: 0x002749A4 File Offset: 0x00272BA4
		internal void RegisterDatabaseToSiteMapDatabase(Guid farmId, Guid applicationId, SPDatabase sitemapProviderDb)
		{
			SPSiteLookupProvider spsiteLookupProvider = base.ConfigurationDatabase.SiteLookupProvider;
			if (sitemapProviderDb != null)
			{
				if (sitemapProviderDb is SPSiteMapDatabase)
				{
					spsiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(sitemapProviderDb as SPSiteMapDatabase);
				}
				else if (sitemapProviderDb is SPConfigurationDatabase)
				{
					spsiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(sitemapProviderDb as SPConfigurationDatabase);
				}
			}
			ISPSiteLookupProviderSiteMapDatabase ispsiteLookupProviderSiteMapDatabase = spsiteLookupProvider as ISPSiteLookupProviderSiteMapDatabase;
			if (ispsiteLookupProviderSiteMapDatabase != null)
			{
				ULS.SendTraceTag(4071621U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Registering database {0} of web apllication {1} in farm {2} to sitemap db", new object[] { base.Id, applicationId, farmId });
				ispsiteLookupProviderSiteMapDatabase.RegisterContentDatabase(base.Id, farmId, applicationId);
				ULS.SendTraceTag(4071622U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Registered database {0} successfully", new object[] { base.Id });
			}
		}

		// Token: 0x06005172 RID: 20850 RVA: 0x00274A72 File Offset: 0x00272C72
		internal void UnregisterDatabaseFromSiteMapDatabase(Guid farmId, Guid applicationId)
		{
			this.UnregisterDatabaseFromSiteMapDatabase(farmId, applicationId, null);
		}

		// Token: 0x06005173 RID: 20851 RVA: 0x00274A80 File Offset: 0x00272C80
		internal void UnregisterDatabaseFromSiteMapDatabase(Guid farmId, Guid applicationId, SPDatabase sitemapProviderDb)
		{
			SPSiteLookupProvider spsiteLookupProvider = base.ConfigurationDatabase.SiteLookupProvider;
			if (sitemapProviderDb != null)
			{
				if (sitemapProviderDb is SPSiteMapDatabase)
				{
					spsiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(sitemapProviderDb as SPSiteMapDatabase);
				}
				else if (sitemapProviderDb is SPConfigurationDatabase)
				{
					spsiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(sitemapProviderDb as SPConfigurationDatabase);
				}
			}
			ISPSiteLookupProviderSiteMapDatabase ispsiteLookupProviderSiteMapDatabase = spsiteLookupProvider as ISPSiteLookupProviderSiteMapDatabase;
			if (ispsiteLookupProviderSiteMapDatabase != null)
			{
				ULS.SendTraceTag(4071623U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Unregistering database {0} of web apllication {1} in farm {2} from sitemap db", new object[] { base.Id, applicationId, farmId });
				ispsiteLookupProviderSiteMapDatabase.UnregisterContentDatabase(base.Id, farmId, applicationId);
				ULS.SendTraceTag(4071624U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Unregistering database {0} successfully", new object[] { base.Id });
			}
		}

		// Token: 0x06005174 RID: 20852 RVA: 0x00274B50 File Offset: 0x00272D50
		internal bool NeedsRefreshSiteMapOnAttach(Guid farmId, Guid applicationId)
		{
			bool flag = true;
			ISPSiteLookupProviderSiteMapDatabase ispsiteLookupProviderSiteMapDatabase = base.Farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteMapDatabase;
			if (ispsiteLookupProviderSiteMapDatabase != null)
			{
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				if (!ispsiteLookupProviderSiteMapDatabase.IsContentDatabaseRegistered(base.Id, farmId, applicationId, out empty, out empty2))
				{
					ULS.SendTraceTag(4301144U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database {0} is not registered to SiteMap database during mount.  Register it first ...", new object[] { base.Id });
					this.RegisterDatabaseToSiteMapDatabase(farmId, applicationId);
				}
				if (empty != Guid.Empty)
				{
					ULS.SendTraceTag(4301145U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is registered to the local farm and also another farm {1} and web application {2}", new object[] { base.Id, empty, empty2 });
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06005175 RID: 20853 RVA: 0x00274C2C File Offset: 0x00272E2C
		private bool NeedsCleanupSiteMapOnDelete(Guid farmId, Guid applicationId)
		{
			bool flag = false;
			ISPSiteLookupProviderSiteMapDatabase ispsiteLookupProviderSiteMapDatabase = SPConfigurationDatabase.Local.SiteLookupProvider as ISPSiteLookupProviderSiteMapDatabase;
			if (ispsiteLookupProviderSiteMapDatabase != null)
			{
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				if (!ispsiteLookupProviderSiteMapDatabase.IsContentDatabaseRegistered(base.Id, farmId, applicationId, out empty, out empty2))
				{
					ULS.SendTraceTag(4301146U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database {0} is not registered to SiteMap database.  No need to clean up site map data", new object[] { base.Id });
					flag = false;
				}
				else if (empty != Guid.Empty)
				{
					ULS.SendTraceTag(4301147U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is registered to the local farm and also another farm {1} and web application {2}.  No need to clean up site map data", new object[] { base.Id, empty, empty2 });
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(4301148U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is only registered to the local farm.  Need to clean up site map data on DB delete", new object[] { base.Id });
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x00274D34 File Offset: 0x00272F34
		private void CleanupExtensionMapOnDelete(SPDatabase sitemapProviderDatabase)
		{
			ULS.SendTraceTag(6571349U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "CleanupExtensionMapOnDelete called on database [{0}]", new object[] { this.ToString() });
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandText = "proc_DeleteExtensionMap";
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = base.Id;
				sitemapProviderDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x00274DCC File Offset: 0x00272FCC
		internal virtual void RestoreExtensionMap()
		{
			ULS.SendTraceTag(6571350U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "RestoreExtensionMap called on database [{0}]", new object[] { this.ToString() });
			ISPSiteLookupProviderExtensionMap ispsiteLookupProviderExtensionMap = base.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
			List<Guid> list = new List<Guid>();
			int num = 0;
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			int extensionMapFromGlobalSchema = SPServiceDataMap.GetExtensionMapFromGlobalSchema(base.SqlSession, dictionary);
			if (dictionary.Count > 0)
			{
				using (SqlCommand sqlCommand = new SqlCommand(SPServiceDsnSqlstr.QuerySites))
				{
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							list.Add(sqlDataReader.GetGuid(0));
						}
						sqlDataReader.NextResult();
						if (sqlDataReader.Read())
						{
							num = sqlDataReader.GetInt32(0);
						}
					}
				}
				ispsiteLookupProviderExtensionMap.RestoreExtensionMap(dictionary, base.Id, extensionMapFromGlobalSchema, num);
			}
		}

		// Token: 0x06005178 RID: 20856 RVA: 0x00274EDC File Offset: 0x002730DC
		private void CleanupSiteMapDataOnDelete(SPDatabase sitemapProviderDatabase)
		{
			if (sitemapProviderDatabase is SPSiteMapDatabase)
			{
				using (SqlCommand sqlCommand = new SqlCommand("\r\n                    BEGIN TRANSACTION\r\n                    DELETE FROM dbo.SiteMap WHERE DatabaseId=@DatabaseId\r\n                    DELETE FROM dbo.SiteCounts WHERE DatabaseId=@DatabaseId\r\n                    COMMIT TRANSACTION"))
				{
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = base.Id;
					sitemapProviderDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
					return;
				}
			}
			using (SqlCommand sqlCommand2 = new SqlCommand("DELETE FROM dbo.SiteCounts WHERE DatabaseId=@DatabaseId"))
			{
				sqlCommand2.CommandType = CommandType.Text;
				sqlCommand2.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = base.Id;
				sitemapProviderDatabase.SqlSession.ExecuteNonQuery(sqlCommand2);
			}
		}

		// Token: 0x06005179 RID: 20857 RVA: 0x00274FA8 File Offset: 0x002731A8
		internal bool ContainsSite(Guid siteId)
		{
			string text = "IF EXISTS(SELECT * FROM AllSites WHERE Id = @SiteId) BEGIN SET @ReturnValue = 1; RETURN; END;";
			bool flag;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = text + "SET @ReturnValue = 0;";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
				base.SqlSession.ExecuteNonQuery(sqlCommand);
				switch ((int)sqlParameter.Value)
				{
				case 0:
					flag = false;
					break;
				case 1:
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600517A RID: 20858 RVA: 0x00275064 File Offset: 0x00273264
		internal bool ContainsSiteOrWeb(Guid siteId, Guid webId)
		{
			string text;
			string text2;
			if (this.IsSiteRestoreCapable)
			{
				text = "IF EXISTS(SELECT * FROM AllSites WHERE Id = @SiteId) BEGIN SET @ReturnValue = 1; RETURN; END;";
				text2 = "IF EXISTS(SELECT * FROM AllWebs WHERE Id = @WebId) BEGIN SET @ReturnValue = 2; RETURN; END;";
			}
			else
			{
				text = "IF EXISTS(SELECT * FROM Sites WHERE Id = @SiteId) BEGIN SET @ReturnValue = 1; RETURN; END;";
				text2 = "IF EXISTS(SELECT * FROM Webs WHERE Id = @WebId) BEGIN SET @ReturnValue = 2; RETURN; END;";
			}
			bool flag;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = text + text2 + "SET @ReturnValue = 0;";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
				sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = webId;
				base.SqlSession.ExecuteNonQuery(sqlCommand);
				switch ((int)sqlParameter.Value)
				{
				case 0:
					flag = false;
					break;
				case 1:
					flag = true;
					break;
				case 2:
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600517B RID: 20859 RVA: 0x00275164 File Offset: 0x00273364
		public override void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("ContentDatabaseDescription", new object[0]));
			spbackupRestoreObject.AddSPPersistedChildren();
		}

		// Token: 0x0600517C RID: 20860 RVA: 0x002751B0 File Offset: 0x002733B0
		public override bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			bool flag = base.OnPrepareBackup(sender, info);
			SPWebApplication spwebApplication = null;
			if (info.Parent != null)
			{
				spwebApplication = info.Parent.IBackupRestore as SPWebApplication;
			}
			if (spwebApplication != null)
			{
				info.SetParameter("Url", spwebApplication.GetResponseUri(SPUrlZone.Default).ToString());
			}
			if (spwebApplication != null && spwebApplication is SPAdministrationWebApplication)
			{
				info.SetParameter("IsAdministrationContentDatabase", "true");
				this.CanSelectForRestore = false;
			}
			return flag;
		}

		// Token: 0x0600517D RID: 20861 RVA: 0x00275238 File Offset: 0x00273438
		private bool RestoreConfigDbOnly(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			bool flag = true;
			SPRestore sprestore = (SPRestore)info.BackupRestore;
			SPRestoreSettings restoreSettings = sprestore.RestoreSettings;
			string parameter = info.GetParameter("ServerId");
			string parameter2 = info.GetParameter("InstanceId");
			if (!restoreSettings.RestoreConfigurationDatabaseOnly || string.IsNullOrEmpty(parameter) || string.IsNullOrEmpty(parameter2))
			{
				throw new SPException(SPResource.GetString("RestoreConfigurationDatabaseValidationFailed", new object[0]));
			}
			string name = this.Name;
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(base.SqlBackupRestoreHelper.Server, out text, out text2);
			SqlConnection.ClearAllPools();
			flag = base.SqlBackupRestoreHelper.Run(info);
			if (!base.VerifyRestoreStatus(info))
			{
				SPSqlRestoreHelper spsqlRestoreHelper = base.SqlBackupRestoreHelper as SPSqlRestoreHelper;
				spsqlRestoreHelper.RemoveSingleUserMode();
			}
			base.VerifyRestoreStatus(info);
			string text3 = base.SqlBackupRestoreHelper.Server;
			if (base.SqlBackupRestoreHelper.HasNewServer)
			{
				text3 = base.SqlBackupRestoreHelper.NewServer;
			}
			if (info.RestoreMethod == SPRestoreMethodType.New)
			{
				info.Rename();
			}
			string text4;
			string text5;
			SPSqlConnectionString.SplitServerAndInstance(text3, out text4, out text5);
			SPBackupRestoreObject spbackupRestoreObject = null;
			foreach (object obj in info.BackupRestoreRoot.Children)
			{
				SPBackupRestoreObject spbackupRestoreObject2 = (SPBackupRestoreObject)obj;
				if (spbackupRestoreObject2.IBackupRestore is SPConfigurationDatabase)
				{
					spbackupRestoreObject = spbackupRestoreObject2;
					break;
				}
			}
			if (spbackupRestoreObject == null)
			{
				throw new SPException("Cannot find ConfigDb");
			}
			SPRestore sprestore2 = info.BackupRestore as SPRestore;
			string normalizedDataSource = SPSqlConnectionString.GetNormalizedDataSource(sprestore2.ConnectionConfigDatabase.Server, sprestore2.ConnectionConfigDatabase.Instance);
			sprestore2.ConnectionAdminDatabase = new SPSqlConnectionString(text4, text5, this.Name, base.Username, base.Password);
			SPConfigurationDatabase spconfigurationDatabase = (SPConfigurationDatabase)spbackupRestoreObject.IBackupRestore;
			SPSqlBackupRestoreConnection spsqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(normalizedDataSource, spconfigurationDatabase.Name, spconfigurationDatabase.Username, spconfigurationDatabase.Password);
			spsqlBackupRestoreConnection.ConnectDatabase();
			bool flag2;
			using (SqlCommand sqlCommand = SPSqlHelper.RenameAdminDatabase(name, this.Name))
			{
				info.Log(sqlCommand);
				sqlCommand.Connection = spsqlBackupRestoreConnection.Connection;
				SqlDataReader sqlDataReader = null;
				try
				{
					sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
					if (!sqlDataReader.HasRows || !sqlDataReader.Read())
					{
						throw new SPException("Read failed");
					}
					int @int = sqlDataReader.GetInt32(0);
					if (@int != 1)
					{
						throw new SPException("Rename failed");
					}
				}
				finally
				{
					if (sqlDataReader != null)
					{
						sqlDataReader.Close();
					}
				}
				flag2 = flag;
			}
			return flag2;
		}

		// Token: 0x0600517E RID: 20862 RVA: 0x002754E4 File Offset: 0x002736E4
		public override bool OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (info.BackupRestore == null)
			{
				throw new ArgumentNullException("info.BackupRestore");
			}
			SPPersistedObject @object = SPFarm.Local.GetObject(base.Id);
			if ((@object != null && info.RestoreMethod != SPRestoreMethodType.Overwrite) || (@object == null && info.RestoreMethod == SPRestoreMethodType.Overwrite))
			{
				if (@object != null)
				{
					info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RestoreContentDatabaseIdExist", new object[0]));
				}
				info.SetParameter("ChangeDatabaseInformation", "true");
			}
			else
			{
				info.ChangeIdOnRename = false;
			}
			SPRestoreSettings sprestoreSettings = (SPRestoreSettings)info.BackupRestore.Settings;
			string parameter = info.GetParameter("IsAdministrationContentDatabase");
			if (string.IsNullOrEmpty(parameter) || !(parameter == "true"))
			{
				return base.OnRestore(sender, info);
			}
			SqlConnection.ClearAllPools();
			if (sprestoreSettings.RestoreConfigurationDatabaseOnly)
			{
				return this.RestoreConfigDbOnly(sender, info);
			}
			return base.OnRestore(sender, info);
		}

		// Token: 0x0600517F RID: 20863 RVA: 0x002755DC File Offset: 0x002737DC
		public override bool OnPostRestore(object sender, SPRestoreInformation args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (args.BackupRestore == null)
			{
				throw new ArgumentNullException("args.BackupRestore");
			}
			bool flag = base.OnPostRestore(sender, args);
			SPWebApplication spwebApplication = this.m_WebApplication;
			if (!base.VerifyRestoreStatus(args))
			{
				args.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RestoreCannotAttachDatabase", new object[0]));
				SPSqlRestoreHelper spsqlRestoreHelper = base.SqlBackupRestoreHelper as SPSqlRestoreHelper;
				spsqlRestoreHelper.RemoveSingleUserMode();
			}
			bool parameterAsBool = args.GetParameterAsBool("ChangeDatabaseInformation", false);
			if (parameterAsBool)
			{
				try
				{
					this.DatabaseId = base.Id;
				}
				catch
				{
				}
			}
			SPRestoreSettings sprestoreSettings = (SPRestoreSettings)args.BackupRestore.Settings;
			string parameter = args.GetParameter("IsAdministrationContentDatabase");
			bool flag2 = !string.IsNullOrEmpty(parameter) && parameter == "true";
			if (flag2 && sprestoreSettings.RestoreConfigurationDatabaseOnly)
			{
				return true;
			}
			if (args.Parent != null && !args.Parent.CanRestore && args.RestoreMethod == SPRestoreMethodType.New)
			{
				try
				{
					this.Delete();
				}
				catch
				{
				}
				throw new SPException(SPResource.GetString("RestoreCannotAttachDatabase", new object[0]));
			}
			if (spwebApplication == null)
			{
				SPContentDatabase.SPDependantWebApplications spdependantWebApplications = new SPContentDatabase.SPDependantWebApplications(this);
				using (IEnumerator<SPWebApplication> enumerator = spdependantWebApplications.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						SPWebApplication spwebApplication2 = enumerator.Current;
						spwebApplication = spwebApplication2;
					}
				}
			}
			if (spwebApplication == null)
			{
				string parameter2 = args.GetParameter("Url");
				Uri uri = new Uri(parameter2);
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreFindingWebApplication", new object[] { parameter2 }));
				SPWebApplication spwebApplication3 = SPWebApplication.Lookup(uri);
				spwebApplication = spwebApplication3;
			}
			if (!(spwebApplication != null))
			{
				throw new SPException(SPResource.GetString("RestoreCannotAttachDatabase", new object[0]));
			}
			args.SetParameter("Url", spwebApplication.GetResponseUri(SPUrlZone.Default).ToString());
			if (spwebApplication.ContentDatabases[base.Id] != null)
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("DeletingContentDatabase", new object[0]));
				spwebApplication.ContentDatabases.Delete(base.Id);
				base.InvalidateRowVersion();
				this.Update(true);
			}
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("AttachContentDatabase", new object[0]));
			if (flag2 && !(spwebApplication is SPAdministrationWebApplication))
			{
				throw new SPException(SPResource.GetString("RestoreCentralAdminMisMatch", new object[0]));
			}
			try
			{
				int num = 2;
				spwebApplication.ContentDatabases.Add(this, true, Guid.Empty, num);
			}
			catch
			{
				args.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("ContentDatabaseAttachFailed", new object[0]));
				throw;
			}
			return flag;
		}

		// Token: 0x06005180 RID: 20864 RVA: 0x002758AC File Offset: 0x00273AAC
		public void OnPreRestore(SPDatabaseSnapshotRestoreEvent args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			try
			{
				this.Status = SPObjectStatus.Offline;
				this.Update();
			}
			catch
			{
				this.Status = SPObjectStatus.Offline;
				this.Update();
			}
			Thread.Sleep(this.g_WaitOfflineStatus);
		}

		// Token: 0x06005181 RID: 20865 RVA: 0x00275904 File Offset: 0x00273B04
		public void OnPostRestore(SPDatabaseSnapshotRestoreEvent args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			SPWebApplication spwebApplication = this.WebApplication;
			if (spwebApplication == null)
			{
				SPContentDatabase.SPDependantWebApplications spdependantWebApplications = new SPContentDatabase.SPDependantWebApplications(this);
				using (IEnumerator<SPWebApplication> enumerator = spdependantWebApplications.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						SPWebApplication spwebApplication2 = enumerator.Current;
						spwebApplication = spwebApplication2;
					}
				}
			}
			if (spwebApplication == null)
			{
				throw new SPException(SPResource.GetString("RestoreCannotAttachDatabase", new object[0]));
			}
			this.RefreshSitesInConfigurationDatabase();
			this.Status = SPObjectStatus.Online;
			this.LastModifiedTimeForSync = DateTime.Now;
			this.RestoredTime = DateTime.UtcNow;
			this.Update(true);
		}

		// Token: 0x06005182 RID: 20866 RVA: 0x002759B8 File Offset: 0x00273BB8
		public override void Update()
		{
			if (this.Status == SPObjectStatus.Online)
			{
				string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
				ULS.SendTraceTag(6348992U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Update to online SPContentDatabase object will cause brief perf degradation. Callstack: {0}", new object[] { text });
				ULSEvent.eventSPContentDatabaseUpdate.Send(SPSecurity.ProcessName, Process.GetCurrentProcess().Id, text);
			}
			this.EnsureAttachedToFarm();
			bool skipObjectCallbackCheck = this.m_SkipObjectCallbackCheck;
			base.Update();
			if (!this.m_SkipObjectCallbackCheck)
			{
				this.DemoteProperties();
			}
			if (this.m_IsUpdate)
			{
				if (this.Details.Count != 0)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.Set", this.DisplayName, this.Details);
					return;
				}
			}
			else
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.New", this.DisplayName, this.Details);
				this.m_IsUpdate = true;
			}
		}

		// Token: 0x06005183 RID: 20867 RVA: 0x00275A8C File Offset: 0x00273C8C
		public override void Delete()
		{
			try
			{
				this.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
				{
					extension.PreDatabaseDelete(this);
				}, true);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(4584034U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Failed to execute PreDatabaseDelete on database extensions with exception: {1}", new object[] { ex.ToString() });
			}
			this.Details.Clear();
			if (this.WebApplication != null)
			{
				this.Details["WebApplication"] = this.WebApplication.DisplayName;
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.Remove", this.DisplayName, this.Details);
			if (base.ConfigurationDatabase.SiteLookupProvider is SPSiteMapDatabaseSiteLookupProvider)
			{
				try
				{
					if (this.NeedsCleanupSiteMapOnDelete(SPFarm.Local.Id, (this.WebApplication == null) ? Guid.Empty : this.WebApplication.Id))
					{
						this.CleanupSiteMapDataOnDelete(SPWebService.ContentService.InternalSiteMapProviderDatabase);
						this.CleanupExtensionMapOnDelete(SPWebService.ContentService.InternalSiteMapProviderDatabase);
					}
					goto IL_015A;
				}
				catch (SqlException ex2)
				{
					ULS.SendTraceTag(4301149U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to clean up sitemap data for Database {0} with exception: {1}", new object[]
					{
						base.Id,
						ex2.ToString()
					});
					goto IL_015A;
				}
			}
			this.CleanupSiteMapDataOnDelete(SPWebService.ContentService.InternalSiteMapProviderDatabase);
			this.CleanupExtensionMapOnDelete(SPWebService.ContentService.InternalSiteMapProviderDatabase);
			IL_015A:
			this.UnregisterDatabaseFromSiteMapDatabase(SPFarm.Local.Id, (this.WebApplication == null) ? Guid.Empty : this.WebApplication.Id);
			base.Delete();
			SPSiteCache.ClearAllLookupCaches();
			SPTimerStore.DeleteTargetInstance(base.Id);
		}

		// Token: 0x06005184 RID: 20868 RVA: 0x00275C58 File Offset: 0x00273E58
		private SPFeatureScope GetFeatureScope(Guid featureId)
		{
			SPFeatureDefinition spfeatureDefinition = this.WebApplication.Farm.FeatureDefinitions[featureId];
			if (null == spfeatureDefinition)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("FeatureNotFound", new object[] { featureId.ToString() }));
			}
			SPFeatureScope scope = spfeatureDefinition.Scope;
			if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope)
			{
				throw new SPException(SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported", new object[0]));
			}
			return scope;
		}

		// Token: 0x06005185 RID: 20869 RVA: 0x00275CD3 File Offset: 0x00273ED3
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId)
		{
			return this.QueryFeatures(featureId, -1L);
		}

		// Token: 0x06005186 RID: 20870 RVA: 0x00275CE0 File Offset: 0x00273EE0
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, Version featureVersion)
		{
			SPFeatureScope featureScope = this.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
			IEnumerator<SPFeature> enumerator = new SPContentDatabaseFeatureEnumerator(getFeaturesState, this, -1L);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06005187 RID: 20871 RVA: 0x00275D10 File Offset: 0x00273F10
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, bool needsUpgrade)
		{
			SPFeatureScope featureScope = this.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPContentDatabaseFeatureEnumerator(getFeaturesState, this, -1L);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06005188 RID: 20872 RVA: 0x00275D40 File Offset: 0x00273F40
		public SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, bool needsUpgrade)
		{
			if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope)
			{
				throw new SPException(SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported", new object[0]));
			}
			GetFeaturesState getFeaturesState = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPContentDatabaseFeatureEnumerator(getFeaturesState, this, -1L);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x00275D84 File Offset: 0x00273F84
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, long pageNumber)
		{
			if (pageNumber != -1L)
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.QueryFeaturesPagingSupport))
				{
					ULS.SendTraceTag(7455169U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "QueryFeatures Paging Support is not flighted. PageNumber {0} -> {1}.", new object[] { pageNumber, -1 });
					pageNumber = -1L;
				}
				else
				{
					ULS.SendTraceTag(7455170U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "QueryFeatures Paging Support active with PageNumber {0}", new object[] { pageNumber });
				}
			}
			SPFeatureScope featureScope = this.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
			IEnumerator<SPFeature> enumerator = new SPContentDatabaseFeatureEnumerator(getFeaturesState, this, pageNumber);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x00275E24 File Offset: 0x00274024
		private void FixPreconfiguredDatabasePermissions()
		{
			string initialCatalog = base.ConnectionString.InitialCatalog;
			StringBuilder stringBuilder = new StringBuilder();
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			string name = current.Name;
			ULS.SendTraceTag(3518557U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Changing dbo of {0} to {1}", new object[] { initialCatalog, name });
			stringBuilder.AppendFormat("\nALTER AUTHORIZATION ON DATABASE::{0} TO {1}\n", SqlSession.QuoteIdentifier(initialCatalog), SqlSession.QuoteIdentifier(name));
			ULS.SendTraceTag(3437336U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Locking down access to database {0}", new object[] { initialCatalog });
			stringBuilder.Append("\nEXEC sp_droprolemember N'db_owner', N'guest'\n");
			using (SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString()))
			{
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.Text;
				base.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(3224840U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Giving database {0} to the farm account", new object[] { initialCatalog });
			SPDatabase.FarmAccountTakeOwnership(this);
			this.ValidateLockedDownPreconfiguredDatabase();
			this.ValidateRoleMemberships();
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x00275F44 File Offset: 0x00274144
		private void ValidateLockedDownPreconfiguredDatabase()
		{
			ULS.SendTraceTag(3437337U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Look up list of DB owners");
			string text = "SELECT m.name FROM sys.database_role_members AS i \r\nJOIN sys.database_principals AS n ON i.role_principal_id = n.principal_id\r\nJOIN sys.database_principals AS m ON i.member_principal_id = m.principal_id\r\nWHERE n.name = 'db_owner'";
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.Text;
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						ULS.SendTraceTag(3437338U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found owner {0}", new object[] { @string });
						if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(@string, "guest"))
						{
							ULS.SendTraceTag(3437339U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0} is not a valid owner", new object[] { @string });
							throw new InvalidOperationException(SPResource.GetString("AccessDenied", new object[0]));
						}
					}
				}
			}
		}

		// Token: 0x0600518C RID: 20876 RVA: 0x00276044 File Offset: 0x00274244
		private void ValidateRoleMemberships()
		{
			SecurityIdentifier adminAppPoolSID = SPDatabase.GetAdminAppPoolSID(this);
			string text = adminAppPoolSID.ToString();
			ULS.SendTraceTag(3518558U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found admin SID {0}", new object[] { text });
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			string text2 = current.User.ToString();
			ULS.SendTraceTag(3518559U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Current user SID {0}", new object[] { text2 });
			ULS.SendTraceTag(3518560U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Look up role memberships");
			string text3 = "SELECT n.name, m.sid FROM sys.database_role_members AS i \r\nJOIN sys.database_principals AS n ON i.role_principal_id = n.principal_id\r\nJOIN sys.database_principals AS m ON i.member_principal_id = m.principal_id";
			using (SqlCommand sqlCommand = new SqlCommand(text3))
			{
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.Text;
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						SqlBinary sqlBinary = sqlDataReader.GetSqlBinary(1);
						string text4 = this.SqlBinaryToSidString(sqlBinary);
						if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings("1", text4))
						{
							ULS.SendTraceTag(3518561U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "sa {0} allowed in role {1}", new object[] { text4, @string });
						}
						else if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, text4))
						{
							ULS.SendTraceTag(3518562U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Admin {0} allowed in role {1}", new object[] { text4, @string });
						}
						else if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text2, text4))
						{
							ULS.SendTraceTag(3518563U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Current user {0} allowed in role {1}", new object[] { text4, @string });
						}
						else
						{
							ULS.SendTraceTag(3518592U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Unexpected member {0} found in role {1}. Review this with your SQL and Group Policy admins.", new object[] { text4, @string });
						}
					}
				}
			}
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x0027625C File Offset: 0x0027445C
		private string SqlBinaryToSidString(SqlBinary sqlBin)
		{
			byte[] value = sqlBin.Value;
			string text = "";
			try
			{
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(value, 0);
				text = securityIdentifier.ToString();
			}
			catch (ArgumentOutOfRangeException)
			{
				for (int i = 0; i < sqlBin.Length; i++)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += " ";
					}
					text += sqlBin[i];
				}
				ULS.SendTraceTag(3518593U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found non-standard SQL SID. Translated to raw data {0}", new object[] { text });
			}
			return text;
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x002762FC File Offset: 0x002744FC
		public static void CreateFromPreconfiguredDatabase(SqlConnectionStringBuilder connBuilder, string strDatabaseName)
		{
			string text = Microsoft.SharePoint.Utilities.SPUtility.GetTemplatesSetupPath() + "\\SQL\\EmptyContentDB.bak";
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			string text2 = current.Name;
			ULS.SendTraceTag(3224844U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Replacing placeholder UserName in Versions table with {0}", new object[] { text2 });
			text2 = SqlSession.QuoteString(text2);
			string text3 = string.Concat(new string[]
			{
				"\r\nUPDATE ",
				SqlSession.QuoteIdentifier(strDatabaseName),
				".[dbo].[Versions] SET UserName='",
				text2,
				"'"
			});
			SPDatabase.CreateFromFilePath(connBuilder, strDatabaseName, text, true, text3);
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x00276396 File Offset: 0x00274596
		public static SPContentDatabase CreateUnattachedContentDatabase(SqlConnectionStringBuilder connection)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			return SPContentDatabase.CreateUnattachedContentDatabase(connection.DataSource, connection.InitialCatalog, connection.UserID, connection.Password);
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x002763C4 File Offset: 0x002745C4
		public static SPContentDatabase CreateUnattachedContentDatabase(string databaseInstanceServer, string databaseName, string username, string password)
		{
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(databaseInstanceServer, out text, out text2);
			SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = new SafeSqlConnectionStringBuilder();
			safeSqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(text, text2);
			safeSqlConnectionStringBuilder.InitialCatalog = databaseName;
			safeSqlConnectionStringBuilder.Enlist = false;
			if (string.IsNullOrEmpty(username))
			{
				safeSqlConnectionStringBuilder.IntegratedSecurity = true;
			}
			else
			{
				safeSqlConnectionStringBuilder.IntegratedSecurity = false;
				safeSqlConnectionStringBuilder.UserID = username;
				safeSqlConnectionStringBuilder.Password = ((password == null) ? string.Empty : password);
			}
			SPFarm local = SPFarm.Local;
			SPServer spserver = new SPServer(text, local, Guid.NewGuid());
			SPFarm.Local.Servers.Ensure(spserver);
			bool flag = false;
			SPDatabaseServiceInstance spdatabaseServiceInstance = spserver.ServiceInstances.GetValue<SPDatabaseServiceInstance>(text2);
			if (spdatabaseServiceInstance == null)
			{
				spdatabaseServiceInstance = new SPDatabaseServiceInstance(text2, spserver, local.Services.GetValue<SPDatabaseService>());
				if (!string.IsNullOrEmpty(username))
				{
					spdatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
				}
				spserver.ServiceInstances.Ensure(spdatabaseServiceInstance);
			}
			else
			{
				foreach (SPDatabase spdatabase in spdatabaseServiceInstance.Databases)
				{
					if (spdatabase is SPContentDatabase && spdatabase.Name == databaseName)
					{
						flag = true;
					}
				}
			}
			SPWebApplication local2 = SPAdministrationWebApplication.Local;
			ULS.SendTraceTag(1633773362U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Connecting to unattached content database. Connection string acquired: {0}. On Thread {1}.", new object[]
			{
				SqlSession.GetConnectionStringForLogging(safeSqlConnectionStringBuilder.ToString()),
				Thread.CurrentThread.ManagedThreadId
			});
			SPContentDatabase spcontentDatabase = new SPContentDatabase(spdatabaseServiceInstance, databaseName, username, password, 10000, 10000, SPObjectStatus.Online);
			spcontentDatabase.ConnectionString = safeSqlConnectionStringBuilder;
			spcontentDatabase.WebApplication = local2;
			spcontentDatabase.m_ExistsInFarm = flag;
			spcontentDatabase.m_IsAttachedToFarm = false;
			spcontentDatabase.Details["ExistsInFarm"] = Convert.ToString(flag);
			spcontentDatabase.Details["IsAttachedToFarm"] = "false";
			spcontentDatabase.Invalidate();
			spcontentDatabase.SetUnattachedDatabase(false);
			spcontentDatabase.PromoteProperties();
			SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.New", spcontentDatabase.DisplayName, spcontentDatabase.Details);
			return spcontentDatabase;
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x002765E0 File Offset: 0x002747E0
		internal void SetUnattachedDatabase(bool isUI)
		{
			Guid id = base.Id;
			Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
			if (hashtable == null)
			{
				hashtable = new Hashtable();
				SPThreadContext.Set("unattachedDatabases", hashtable);
			}
			if (hashtable != null && !hashtable.ContainsKey(id))
			{
				hashtable.Add(id, this);
				if (isUI)
				{
					SPThreadContext.Items["UnattachedUI"] = "true";
					return;
				}
				SPThreadContext.Items["UnattachedDatabase"] = "true";
			}
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x00276664 File Offset: 0x00274864
		internal void RemoveUnattachedDatabase(bool isUI)
		{
			Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
			Guid id = base.Id;
			if (hashtable == null)
			{
				throw new InvalidOperationException();
			}
			if (hashtable.ContainsKey(id))
			{
				hashtable.Remove(id);
				if (hashtable.Count == 0)
				{
					if (isUI)
					{
						SPThreadContext.Items["UnattachedUI"] = "false";
						return;
					}
					SPThreadContext.Items["UnattachedDatabase"] = "false";
				}
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06005193 RID: 20883 RVA: 0x002766E8 File Offset: 0x002748E8
		internal void UpdateAlternateAccessMapping(SPAlternateUrlCollection collection)
		{
			try
			{
				if (this.AlternateAccessMappingXml == null || collection.HasMissingUrl(this.AlternateAccessMappingXml))
				{
					this.DirtyDocumentWithForwardLinks();
				}
			}
			catch (Exception)
			{
			}
			this.AlternateAccessMappingXml = collection.Xml;
		}

		// Token: 0x06005194 RID: 20884 RVA: 0x00276734 File Offset: 0x00274934
		internal void DirtyDocumentWithForwardLinks()
		{
			ULS.SendTraceTag(1652044914U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "All documents with forward links in content database [{0}] is being dirtied.", new object[] { this }));
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DirtyDocWithForwardLinks())
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			catch (SqlException ex)
			{
				if (ex.Number != 3906)
				{
					throw;
				}
			}
		}

		// Token: 0x06005195 RID: 20885 RVA: 0x002767C4 File Offset: 0x002749C4
		internal HashSet<Guid> GetSiteNeedsFeatureUpgrade()
		{
			Dictionary<Guid, bool> dictionary = null;
			Dictionary<Guid, bool> dictionary2 = null;
			SPContentDatabaseSequence.GetSiteNeedsUpgrade(SPManager.Instance.Session, this, out dictionary, out dictionary2);
			HashSet<Guid> hashSet = new HashSet<Guid>();
			foreach (KeyValuePair<Guid, bool> keyValuePair in dictionary)
			{
				hashSet.Add(keyValuePair.Key);
			}
			foreach (KeyValuePair<Guid, bool> keyValuePair2 in dictionary2)
			{
				hashSet.Add(keyValuePair2.Key);
			}
			return hashSet;
		}

		// Token: 0x06005196 RID: 20886 RVA: 0x00276880 File Offset: 0x00274A80
		internal void GetAppSiteDomainPrefix(Guid siteId, out string subscriptionName, out string appSiteDomainId)
		{
			SqlParameter sqlParameter = null;
			SqlParameter sqlParameter2 = null;
			subscriptionName = null;
			appSiteDomainId = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAppSiteDomainPrefix(new Guid?(siteId), out sqlParameter, out sqlParameter2))
			{
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
				switch (spsqlCommand.ReturnValue)
				{
				case 0:
					goto IL_00AA;
				case 2:
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2461981U, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteWithIdCouldNotBeFound", new object[] { siteId.ToString() });
					goto IL_00AA;
				}
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_GetAppSiteDomainPrefix", spsqlCommand.ReturnValue }));
				IL_00AA:
				if (sqlParameter != null && DBNull.Value != sqlParameter.Value)
				{
					subscriptionName = (string)sqlParameter.Value;
				}
				if (sqlParameter2 != null && DBNull.Value != sqlParameter2.Value)
				{
					appSiteDomainId = (string)sqlParameter2.Value;
				}
			}
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x00276990 File Offset: 0x00274B90
		internal void GetSiteUrls(Guid siteId, out List<SPSiteUrl> siteUrls)
		{
			siteUrls = null;
			SqlParameter sqlParameter = null;
			SqlParameter sqlParameter2 = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteUrls(new Guid?(siteId), out sqlParameter2, out sqlParameter))
			{
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
				switch (spsqlCommand.ReturnValue)
				{
				case 0:
					goto IL_00A9;
				case 2:
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2461982U, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteWithIdCouldNotBeFound", new object[] { siteId.ToString() });
					goto IL_00A9;
				}
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_GetSiteUrls", spsqlCommand.ReturnValue }));
				IL_00A9:
				if (sqlParameter != null && DBNull.Value != sqlParameter.Value)
				{
					string text = (string)sqlParameter.Value;
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = null;
						if (sqlParameter2 != null && DBNull.Value != sqlParameter2.Value)
						{
							text2 = (string)sqlParameter2.Value;
						}
						siteUrls = SPContentDatabase.SiteUrlsStr2Lst(text, text2);
					}
				}
			}
		}

		// Token: 0x06005198 RID: 20888 RVA: 0x00276AB0 File Offset: 0x00274CB0
		internal void SetAppSiteDomainPrefix(Guid siteId, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrls)
		{
			if (string.IsNullOrEmpty(subscriptionName))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2461983U, ULSCat.msoulscat_WSS_AppDeployment, "subscriptionName", typeof(ArgumentNullException));
			}
			if (string.IsNullOrEmpty(appSiteDomainId))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2461984U, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainId", typeof(ArgumentNullException));
			}
			ULS.SendTraceTag(2461985U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to set app site domain prefix in content db. Site Id {0}. SubscriptionName is {1}. AppSiteDomaindId is {2}.", new object[] { siteId, subscriptionName, appSiteDomainId });
			if (string.IsNullOrEmpty(appSiteDomainId))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2461986U, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainId", typeof(ArgumentNullException));
			}
			SPStoredProceduresContent.tvpSiteUrls2 tvpSiteUrls;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetAppSiteDomainPrefixInContentDb(new Guid?(siteId), subscriptionName, appSiteDomainId, out tvpSiteUrls))
			{
				SPContentDatabase.SiteUrlsToTvpSiteUrls2(siteUrls, ref tvpSiteUrls);
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
				switch (spsqlCommand.ReturnValue)
				{
				case 0:
					goto IL_0172;
				case 2:
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2461987U, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteWithIdCouldNotBeFound", new object[] { siteId });
					goto IL_0172;
				}
				ULS.SendTraceTag(2462016U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Invalid return code {0} from store proc proc_SetAppSiteDomainPrefixInContentDb", new object[] { spsqlCommand.ReturnValue });
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_SetAppSiteDomainPrefixInContentDb", spsqlCommand.ReturnValue }));
				IL_0172:;
			}
			ULS.SendTraceTag(2462017U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Set app site domain prefix in content db. Site Id {0}. SubscriptionName is {1}. AppSiteDomaindId is {2}.", new object[] { siteId, subscriptionName, appSiteDomainId });
		}

		// Token: 0x06005199 RID: 20889 RVA: 0x00276C80 File Offset: 0x00274E80
		internal static void SiteUrlsToTvpSiteUrls2(List<SPSiteUrl> siteUrls, ref SPStoredProceduresContent.tvpSiteUrls2 tvpSiteUrls)
		{
			if (siteUrls != null && siteUrls.Count != 0)
			{
				foreach (SPSiteUrl spsiteUrl in siteUrls)
				{
					Uri url = spsiteUrl.Url;
					tvpSiteUrls.Add(SPHttpUtility.UrlPathDecode(url.Authority, false), url.Scheme, (byte)spsiteUrl.Zone, spsiteUrl.AppSiteDomainId);
				}
			}
		}

		// Token: 0x0600519A RID: 20890 RVA: 0x00276D00 File Offset: 0x00274F00
		protected internal override void CleanupAfterMount()
		{
			this.CleanupAfterMount("dbo");
		}

		// Token: 0x0600519B RID: 20891 RVA: 0x00276D0D File Offset: 0x00274F0D
		internal override void CleanupAfterMount(string schemaName)
		{
			base.CleanupAfterMount(schemaName);
			this.ConcurrentSiteUpgradeSessionLimit = 10U;
		}

		// Token: 0x0600519C RID: 20892 RVA: 0x00276D1E File Offset: 0x00274F1E
		internal bool IsPostRegisterFixupFlagSet(SPContentDatabasePostRegisterFixupFlag flag)
		{
			return 0 != (this.PostRegisterFixupFlags & (int)flag);
		}

		// Token: 0x0600519D RID: 20893 RVA: 0x00276D30 File Offset: 0x00274F30
		internal void SetPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag flag)
		{
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				this.PostRegisterFixupFlags |= (int)flag;
			}
		}

		// Token: 0x0600519E RID: 20894 RVA: 0x00276D70 File Offset: 0x00274F70
		internal void ClearPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag flag)
		{
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				this.PostRegisterFixupFlags &= (int)(~(int)flag);
			}
		}

		// Token: 0x0600519F RID: 20895 RVA: 0x00276DB0 File Offset: 0x00274FB0
		internal bool AcquireUnsafeHighActivityLock(string activityName, string lockName = "HighActivityLock")
		{
			string empty = string.Empty;
			return this.AcquireUnsafeHighActivityLock(activityName, out empty, lockName);
		}

		// Token: 0x060051A0 RID: 20896 RVA: 0x00276DD0 File Offset: 0x00274FD0
		internal bool AcquireUnsafeHighActivityLock(string activityName, out string lockingInfo, string lockName = "HighActivityLock")
		{
			lockingInfo = string.Empty;
			try
			{
				string text = this.GetDatabaseInformation(lockName);
				lockingInfo = text;
				if (text != null)
				{
					string[] array = text.Split(new char[] { ',' });
					if (array.Length != 4)
					{
						ULS.SendTraceTag(5326921U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Invalid HighActivityLock format for ContentDB [{0}]: [{1}]", new object[] { this.Name, text });
					}
					else
					{
						DateTime minValue = DateTime.MinValue;
						if (!DateTime.TryParse(array[1], CultureInfo.InvariantCulture, DateTimeStyles.None, out minValue))
						{
							ULS.SendTraceTag(5326922U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Invalid HighActivityLock date format for ContentDB [{0}]: [{1}]", new object[] { this.Name, text });
						}
						else if (DateTime.UtcNow.Subtract(minValue).TotalHours > 12.0)
						{
							ULS.SendTraceTag(5326923U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock expired for ContentDB [{0}]: [{1}]", new object[] { this.Name, text });
						}
						else
						{
							bool flag = true;
							if (!SPKillSwitch.IsActivated(new Guid("946434b7-c21f-4ccd-8e95-48f28c02a6bb"), "5/18/2017", "HighActivityLockExcemptSameActivity") && string.Equals(array[0], activityName, StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(23081036U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock currently locked for ContentDB [{0}] for Activity [{1}] but will be ignored due to matching activity: [{2}]", new object[] { this.Name, activityName, text });
								flag = false;
							}
							if (flag)
							{
								ULS.SendTraceTag(5326924U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock currently locked for ContentDB [{0}] for Activity [{1}]: [{2}]", new object[] { this.Name, activityName, text });
								return false;
							}
						}
					}
				}
				text = string.Format("{0},{1},{2},{3}", new object[]
				{
					activityName,
					DateTime.UtcNow.ToString(CultureInfo.InvariantCulture),
					Environment.MachineName,
					Process.GetCurrentProcess().Id
				});
				this.SetDatabaseInformation(lockName, text);
				string databaseInformation = this.GetDatabaseInformation(lockName);
				lockingInfo = databaseInformation;
				if (databaseInformation == text)
				{
					ULS.SendTraceTag(5326925U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock successfully locked for ContentDB [{0}]: [{1}]", new object[] { this.Name, text });
					return true;
				}
				ULS.SendTraceTag(5326926U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "HighActivityLock lock failed due to another lock for ContentDB [{0}]: expected [{1}], found [{2}]", new object[] { this.Name, text, databaseInformation });
				return false;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5326927U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Exception inside HighActivityLock.AcquireUnsafeHighActivityLock for ContentDB [{0}]: [{1}]", new object[]
				{
					this.Name,
					ex.ToString()
				});
			}
			return true;
		}

		// Token: 0x060051A1 RID: 20897 RVA: 0x002770BC File Offset: 0x002752BC
		internal void ReleaseUnsafeHighActivityLock(string activityName, string lockName = "HighActivityLock")
		{
			try
			{
				string databaseInformation = this.GetDatabaseInformation(lockName);
				if (databaseInformation != null)
				{
					string[] array = databaseInformation.Split(new char[] { ',' });
					if (array.Length != 4)
					{
						ULS.SendTraceTag(5326928U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Invalid HighActivityLock format for ContentDB [{0}]: [{1}]", new object[] { this.Name, databaseInformation });
					}
					else if (array[0] != activityName)
					{
						ULS.SendTraceTag(5326929U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "HighActivityLock name mismatch for ContentDB [{0}]: [{1}]", new object[] { this.Name, databaseInformation });
					}
					else
					{
						this.SetDatabaseInformation(lockName, null);
						ULS.SendTraceTag(5326930U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock successfully unlocked for ContentDB [{0}]: [{1}]", new object[] { this.Name, databaseInformation });
					}
				}
				else
				{
					ULS.SendTraceTag(5326931U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "HighActivityLock does not exist even though expected for ContentDB [{0}]", new object[] { this.Name });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5326932U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Exception inside HighActivityLock.ReleaseUnsafeHighActivityLock for ContentDB [{0}]: [{1}]", new object[]
				{
					this.Name,
					ex.ToString()
				});
			}
		}

		// Token: 0x060051A2 RID: 20898 RVA: 0x00277210 File Offset: 0x00275410
		private void EnsureAttachedToFarm()
		{
			if (this.IsAttachedToFarm)
			{
				return;
			}
			string text = this.UpgradeContext["AllowUnattached"];
			bool flag = text != null && 0 == string.Compare(text, "true", StringComparison.OrdinalIgnoreCase);
			if (flag)
			{
				ULS.SendTraceTag(4760387U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Allow unattached content db because of the UpgradeContext[AllowUnattached] is true");
				return;
			}
			throw new NotSupportedException();
		}

		// Token: 0x060051A3 RID: 20899 RVA: 0x0027726C File Offset: 0x0027546C
		internal virtual void ValidateAsMigrationTarget(ServiceExtensionType serviceType, Guid partitionId, SPDatabaseMigrationOptions migrationOptions, ref bool isSubscription)
		{
			ULS.SendTraceTag(5309514U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Validating content database '{0}' for migration of partition ID '{1}' and service type '{2}'.", new object[] { this.DisplayName, partitionId, serviceType });
			try
			{
				if (this.Status != SPObjectStatus.Online)
				{
					throw new InvalidOperationException(SPResource.GetString("ContentDatabaseNotOnline", new object[] { this.DisplayName, this.Status }));
				}
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(SPResource.GetString("ContentDatabaseCannotBeUsedForMigration", new object[] { this.DisplayName, "IsReadOnly" }));
				}
				isSubscription = this.SiteSubscriptions[partitionId] != null;
				if (!isSubscription)
				{
					if (!this.SiteExists(partitionId, new bool?(false)))
					{
						throw new InvalidOperationException(SPResource.GetString("SiteCollectionNotFoundInDestinationDatabase", new object[] { partitionId, this.DisplayName }));
					}
				}
				else if ((migrationOptions & SPDatabaseMigrationOptions.Overwrite) == SPDatabaseMigrationOptions.None && SPServiceDataMap.GetServiceDataSubscription(serviceType, this).Contains(partitionId))
				{
					throw new InvalidOperationException(SPResource.GetString("SiteSubscriptionDuplicateSubscriptionMapping", new object[] { base.Id, serviceType }));
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(5309515U, ULSCat.msoulscat_WSS_Database, ex, "Could not validate content database '{0}' for migration of partition ID '{1}' and service type '{2}'.", new object[] { this.DisplayName, partitionId, serviceType });
				throw;
			}
		}

		// Token: 0x060051A4 RID: 20900 RVA: 0x00277418 File Offset: 0x00275618
		internal virtual bool RemoveOneSubscriptionMap(Guid siteSubscriptionId)
		{
			bool flag = true;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", siteSubscriptionId);
				foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)this.DatabaseExtensions))
				{
					if (!string.IsNullOrEmpty(spcontentDatabaseExtension.SiteSubscriptionDeletionStoredProcedureName))
					{
						int i = 5;
						while (i > 0)
						{
							try
							{
								string text = string.Format(CultureInfo.InvariantCulture, "EXEC {0} @SiteSubscriptionId;", new object[] { spcontentDatabaseExtension.SiteSubscriptionDeletionStoredProcedureName });
								spsqlCommand.SetQuery(text);
								spsqlCommand.CommandTimeout = 0;
								base.SqlSession.ExecuteNonQuery(spsqlCommand);
								i = 0;
							}
							catch (Exception ex)
							{
								i--;
								if (i == 0)
								{
									flag = false;
								}
								ULS.SendTraceTag(5611737U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error executing [{0}] (retry {1}) on content database extention[{2}:{3}:{4}] : {5}", new object[]
								{
									spcontentDatabaseExtension.SiteSubscriptionDeletionStoredProcedureName,
									i,
									this.ToString(),
									siteSubscriptionId,
									spcontentDatabaseExtension.ToString(),
									ex.ToString()
								});
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060051A5 RID: 20901 RVA: 0x002775A4 File Offset: 0x002757A4
		internal virtual bool HasFundamentalSite(Guid subscriptionId)
		{
			ULS.SendTraceTag(7984709U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HasFundamentalSite called on subscription {0}", new object[] { subscriptionId });
			ISPSiteLookupProviderExtensionMap ispsiteLookupProviderExtensionMap = base.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
			Guid defaultExtensionDataHost = ispsiteLookupProviderExtensionMap.GetDefaultExtensionDataHost(subscriptionId);
			ULS.SendTraceTag(7984710U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HasFundamentalSite found funsite database {0} for subscription {1}", new object[] { defaultExtensionDataHost, subscriptionId });
			return defaultExtensionDataHost == base.Id;
		}

		// Token: 0x060051A6 RID: 20902 RVA: 0x00277630 File Offset: 0x00275830
		public void RemoveSubscriptionMaps(Guid[] sourceSiteSubscriptionIds, Guid[] targetSiteSubscriptionIds, bool isMitosisSource, bool isExtraLargeTenant)
		{
			Guid[] array = (isMitosisSource ? targetSiteSubscriptionIds : sourceSiteSubscriptionIds);
			bool flag = true;
			ULS.SendTraceTag(5611734U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Remove [{0}] subscription maps from db [{1}]. IsMitosisSource [{2}]. IsExtraLargeTenant [{3}].", new object[] { array.Length, this.DisplayName, isMitosisSource, isExtraLargeTenant });
			if (isExtraLargeTenant && targetSiteSubscriptionIds.Length != 1)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Dedicated content database must belong to one and only one subscription id. {0}", new object[] { targetSiteSubscriptionIds.Length }));
			}
			Guid guid = targetSiteSubscriptionIds[0];
			if (isExtraLargeTenant && isMitosisSource)
			{
				ULS.SendTraceTag(7984711U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Processing extra large subscription {0} as the mitosis source.", new object[] { guid });
				if (!this.HasFundamentalSite(guid))
				{
					ULS.SendTraceTag(7984712U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Extra Large Tenant [{0}] is splitting from db [{1}]. Removing service DSN from it since it does not contain the fundamental site.", new object[] { guid, this.DisplayName });
					flag = this.RemoveOneSubscriptionMap(guid);
					this.ResetServiceData(guid);
				}
				if (!flag)
				{
					throw new InvalidOperationException("One or more RemoveOneSubscriptionMap call has failed. Read ULS logs for more details.");
				}
				return;
			}
			else
			{
				foreach (Guid guid2 in array)
				{
					flag = this.RemoveOneSubscriptionMap(guid2) && flag;
					this.ResetServiceData(guid2);
				}
				if (isExtraLargeTenant && !isMitosisSource)
				{
					ULS.SendTraceTag(7984713U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Processing extra large subscription {0} as the mitosis target.", new object[] { guid });
					if (!this.HasFundamentalSite(guid))
					{
						ULS.SendTraceTag(7984714U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Extra Large Tenant [{0}] is splitting to db [{1}]. Removing service DSN from it since it does not contain the fundamental site.", new object[] { guid, this.DisplayName });
						flag = this.RemoveOneSubscriptionMap(guid) && flag;
						this.ResetServiceData(guid);
					}
				}
				if (!isMitosisSource)
				{
					this.RestoreExtensionMap();
				}
				if (!flag)
				{
					throw new InvalidOperationException("One or more RemoveOneSubscriptionMap call has failed. Read ULS logs for more details.");
				}
				return;
			}
		}

		// Token: 0x060051A7 RID: 20903 RVA: 0x0027783A File Offset: 0x00275A3A
		internal virtual void ResetServiceData(Guid tenantId)
		{
			SPServiceDataMap.ResetServiceDataDsn(tenantId, ServiceExtensionType.All, this);
		}

		// Token: 0x060051A8 RID: 20904 RVA: 0x00277848 File Offset: 0x00275A48
		internal long ValidateABSLocationOnBlobs(int BatchLimit, SPJobState jobState)
		{
			long num = 0L;
			long num2 = 0L;
			bool flag = false;
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(this))
			{
				return 0L;
			}
			if (!this.AbsLocatorPopulationEnabled)
			{
				return 0L;
			}
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				ULS.SendTraceTag(19714704U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "ABS is not deployed on this farm, so we can't validate the ABS Locator.");
				return 0L;
			}
			if (DateTime.UtcNow < this.SkipAbsLocatorValidationStreamExpires)
			{
				ULS.SendTraceTag(19714705U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Currently {0} database is locked from doing another validation. The Expiration is {1}", new object[] { this.Name, this.SkipAbsLocatorValidationStreamExpires });
				return 0L;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AbsValidateLocators", TaggingUtilities.ReserveTag(19714706U), TaggingUtilities.ReserveTag(19714707U), TaggingUtilities.ReserveTag(19714708U), SPLogType.Engagement, null))
			{
				try
				{
					this.LockForAbsLocatorValidation(true, num);
					using (new SPMonitoredScope("ABS Locator Repair for Database : " + this.Name))
					{
						this.RemoteBlobStorageSettings.ValidateABSLocators(currentContentAbsStore, this, 300, BatchLimit, jobState, out num, out num2, out flag);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19714709U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "There was an exception during the ABS Locator validation on database {0} . {1}", new object[] { this.Name, ex });
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19714710U), ex, new Dictionary<string, object> { { "DatabaseName", this.Name } });
					throw;
				}
				finally
				{
					if (flag && num == 0L)
					{
						DateTime dateTime = DateTime.UtcNow.AddHours(7.0);
						this.LockForAbsLocatorValidationUntilTime(dateTime, num);
					}
					else
					{
						this.LockForAbsLocatorValidation(false, num);
					}
				}
				spreliabilityMonitor.Success(new Dictionary<string, object>
				{
					{ "DatabaseName", this.Name },
					{ "BlobsProcessed", num },
					{ "BlobsFailedVerification", num2 }
				});
			}
			return num;
		}

		// Token: 0x060051A9 RID: 20905 RVA: 0x00277AAC File Offset: 0x00275CAC
		internal long DrainStreamstoAzure()
		{
			long num = 0L;
			using (SPABSHashChecker spabshashChecker = new SPABSHashChecker())
			{
				num = this.DrainStreamsToABSStore(spabshashChecker, 5000L, null);
			}
			return num;
		}

		// Token: 0x060051AA RID: 20906 RVA: 0x00277AF0 File Offset: 0x00275CF0
		internal long DrainStreamsToABSStore(SPABSHashChecker absHashChecker, long BatchLimit, SPJobState jobState)
		{
			long num = 0L;
			long num2 = 0L;
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(this) || !this.SupportsWholeDBForABSDraining)
			{
				return num;
			}
			if (!this.DrainingToAbsTimerJobEnabled)
			{
				return num;
			}
			if (absHashChecker == null)
			{
				return num;
			}
			if (SPFarm.Local.ServerDebugFlags.Contains(6015) && (jobState == null || !(bool)jobState["PreDrain"]))
			{
				ULS.SendTraceTag(19994440U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "We don't support the LeaveContentInline flag if its not for pre-drain timerjob.");
				return num;
			}
			if (!SPRemoteBlobStorageSettings.AbsEnabled)
			{
				ULS.SendTraceTag(5624012U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "ABS Draining job enabled, but we are unable to get an AbsBlobStore.");
				return num;
			}
			string name = this.Name;
			if (this.SkipDrainInlineStreamUntilTomorrow)
			{
				string databaseInformation = this.GetDatabaseInformation("_SkipDrainStreamUntilTomorrow");
				ULS.SendTraceTag(5624013U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "There is another DrainInLineStream timer job runs for this DB " + name + " Time and Server: " + databaseInformation);
				return num;
			}
			this.LockForDrain(true, num);
			try
			{
				ULS.SendTraceTag(5849816U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Start the  DrainInLineStream timer job runs for this DB " + name);
				using (new SPMonitoredScope("ABS Draining for db : " + name))
				{
					BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
					if (currentContentAbsStore != null)
					{
						this.RemoteBlobStorageSettings.MigrateSiteToAbsStorage(currentContentAbsStore, this, Guid.Empty, absHashChecker, BatchLimit, jobState, out num, out num2);
					}
				}
				ULS.SendTraceTag(5624014U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining for DB {0} Drained {1} bytes. Orphaned {2} bytes. ", new object[]
				{
					name,
					num.ToString(CultureInfo.InvariantCulture),
					num2.ToString(CultureInfo.InvariantCulture)
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5624015U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining for DB {0} throw exceptions {1}, Drained {2} bytes. Orphaned {3} bytes.", new object[]
				{
					name,
					ex.ToString(),
					num.ToString(CultureInfo.InvariantCulture),
					num2.ToString(CultureInfo.InvariantCulture)
				});
				throw;
			}
			finally
			{
				this.LockForDrain(false, num);
			}
			return num;
		}

		// Token: 0x060051AB RID: 20907 RVA: 0x00277D00 File Offset: 0x00275F00
		internal List<RawSiteKeyInfo> GetSiteKeyInfoForTenant(Guid siteSubscriptionId)
		{
			if (!this.SupportsTenantKeyId)
			{
				throw new NotImplementedException("Database is not upgraded to correct schema to run this.");
			}
			List<RawSiteKeyInfo> list;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAbsSiteKeyInfoForSitesInSiteSubscription(new Guid?(siteSubscriptionId)))
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					list = this.ProcessSiteKeyInfoReader(sqlDataReader);
				}
			}
			return list;
		}

		// Token: 0x060051AC RID: 20908 RVA: 0x00277D7C File Offset: 0x00275F7C
		internal List<RawSiteKeyInfo> GetSiteKeyInfoForTenantWithIncorrectKey(Guid siteSubscriptionId)
		{
			if (!this.SupportsTenantKeyId)
			{
				throw new NotImplementedException("Database is not upgraded to correct schema to run this.");
			}
			SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, true);
			SPSite fundamentalSite = sptenantStore.FundamentalSite;
			RawSiteKeyInfo rawSiteKeyInfo = fundamentalSite.ContentDatabase.GetSiteKeyInfoForSite(fundamentalSite.SiteId).First<RawSiteKeyInfo>();
			if (rawSiteKeyInfo == null)
			{
				ULS.SendTraceTag(22344392U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "We could not find a RawSiteKeyInfo for site [{0}]", new object[] { fundamentalSite.SiteId });
				return null;
			}
			if (rawSiteKeyInfo.TenantKeyId == Guid.Empty)
			{
				ULS.SendTraceTag(22344393U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Site key is not enabled on site [{0}]", new object[] { fundamentalSite.SiteId });
				return null;
			}
			List<RawSiteKeyInfo> list;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAbsSiteKeyInfoForSitesInSubscriptionWithWrongTenantKeyId(new Guid?(siteSubscriptionId), new Guid?(rawSiteKeyInfo.TenantKeyId)))
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					list = this.ProcessSiteKeyInfoReader(sqlDataReader);
				}
			}
			return list;
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x00277EA8 File Offset: 0x002760A8
		internal List<RawSiteKeyInfo> GetSiteKeyInfoForSite(Guid siteId)
		{
			if (!this.SupportsTenantKeyId)
			{
				throw new NotImplementedException("Database is not upgraded to correct schema to run this.");
			}
			List<RawSiteKeyInfo> list;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAbsSiteKeyInfoForSite(new Guid?(siteId)))
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					list = this.ProcessSiteKeyInfoReader(sqlDataReader);
				}
			}
			return list;
		}

		// Token: 0x060051AE RID: 20910 RVA: 0x00277F24 File Offset: 0x00276124
		private List<RawSiteKeyInfo> ProcessSiteKeyInfoReader(SqlDataReader reader)
		{
			List<RawSiteKeyInfo> list = new List<RawSiteKeyInfo>();
			while (reader.Read())
			{
				Guid guid = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
				byte[] array = (reader.IsDBNull(1) ? null : ((byte[])reader.GetValue(1)));
				Guid guid2 = (reader.IsDBNull(2) ? Guid.Empty : reader.GetGuid(2));
				list.Add(new RawSiteKeyInfo(guid, array, guid2));
			}
			return list;
		}

		// Token: 0x060051AF RID: 20911 RVA: 0x00277F9C File Offset: 0x0027619C
		internal string ShrinkDrainedDB()
		{
			if (!this.DrainingToAbsTimerJobEnabled)
			{
				return null;
			}
			if (!SPKillSwitch.IsActivated(SPContentDatabase.shrinkHarderForSqlAzure, "3/12/2018", "shrink harder for sql azure") && base.IsSqlAzure)
			{
				return this.ShrinkDBInternal(int.MaxValue, 10240, 2048, 50, 2);
			}
			return this.ShrinkDBInternal(int.MaxValue, 10240, 2048, 50, 5);
		}

		// Token: 0x060051B0 RID: 20912 RVA: 0x00278004 File Offset: 0x00276204
		internal void RemoveComplianceTagsMarkForDeletion()
		{
			string name = this.Name;
			ULS.SendTraceTag(18425743U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Start to remove ComplianceTag Marked for Deletion For this DB " + name);
			using (new SPMonitoredScope("Reset Disabled ComplianceTags : " + name))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ResetComplianceTagMarkForDeletion())
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						ULS.SendTraceTag(18425744U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not Completed remove ComplianceTag Marked for Deletion For this db  {1} in time, need to run it later with return code {0} .", new object[] { spsqlCommand.ReturnValue, name });
					}
				}
			}
			ULS.SendTraceTag(18425745U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "finished calling remove ComplianceTag Marked for Deletion For this db " + name);
		}

		// Token: 0x060051B1 RID: 20913 RVA: 0x002780E8 File Offset: 0x002762E8
		internal void UpdateComplianceTagsMarkForUpdate()
		{
			string name = this.Name;
			ULS.SendTraceTag(25298241U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Start to update ComplianceTag marked for update for this DB " + name);
			using (new SPMonitoredScope("Update ComplianceTags : " + name))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateComplianceTagMarkForUpdate())
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						ULS.SendTraceTag(25298242U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not Completed update ComplianceTag Marked for update For this db  {1} in time, need to run it later with return code {0} .", new object[] { spsqlCommand.ReturnValue, name });
					}
				}
			}
			ULS.SendTraceTag(25298243U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "finished calling update ComplianceTag Marked for Update For this db " + name);
		}

		// Token: 0x060051B2 RID: 20914 RVA: 0x002781CC File Offset: 0x002763CC
		public void ShrinkDB(int shrinkDeltaMB, int iterationCount)
		{
			this.ShrinkDBMessage(shrinkDeltaMB, iterationCount);
		}

		// Token: 0x060051B3 RID: 20915 RVA: 0x002781D8 File Offset: 0x002763D8
		internal string ShrinkDBMessage(int shrinkDeltaMB, int iterationCount)
		{
			string text = null;
			if (!this.AcquireUnsafeHighActivityLock("SPContentDatabase.ShrinkDB", "HighActivityLock"))
			{
				ULS.SendTraceTag(7373700U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Skipping shrink of the database because it was unable to acquire HighActivityLock.", new object[] { this.Name });
				return null;
			}
			try
			{
				text = this.ShrinkDBInternal(int.MaxValue, 0, shrinkDeltaMB, iterationCount, 0);
			}
			finally
			{
				this.ReleaseUnsafeHighActivityLock("SPContentDatabase.ShrinkDB", "HighActivityLock");
			}
			return text;
		}

		// Token: 0x060051B4 RID: 20916 RVA: 0x00278258 File Offset: 0x00276458
		internal string ShrinkDBInternal(int maxTargetSizeMB = 2147483647, int minDBFreeSizeMB = 51200, int shrinkDeltaMB = 10000, int iterationCount = 50, int minFreeUsedRatio = 5)
		{
			string text = null;
			if (SPKillSwitch.IsActivated(SPContentDatabase.shrinkForSqlAzure, "3/12/2018", "shrink for sql azure") && base.IsSqlAzure)
			{
				return null;
			}
			try
			{
				string text2 = string.Format("\r\n                    DECLARE @DBSizeMB int\r\n                    DECLARE @DBFreeSize int\r\n                    DECLARE @DBTargetSizeMB int \r\n                    DECLARE @MaxShrinkSizeMB int        \r\n                    SET @MaxShrinkSizeMB = {0}\r\n                    DECLARE @Shrinkcount int \r\n                    SET @Shrinkcount = 0\r\n                    \r\n                    SELECT \r\n                        @DBSizeMB =   convert(decimal(12,2),round(datafile.size/128.000,2)) ,\r\n                        @DBTargetSizeMB = convert(decimal(12,2),round(fileproperty(datafile.name,'SpaceUsed')/128.000,2)),\r\n                        @DBFreeSize =convert(decimal(12,2),round((datafile.size-fileproperty(datafile.name,'SpaceUsed'))/128.000,2)) \r\n                    FROM  dbo.sysfiles as datafile\r\n                    WHERE fileid = 1\r\n                    PRINT 'DB size ' + convert(nvarchar(1000), @DBSizeMB, 127) + 'MB, used size ' + convert(nvarchar(1000), @DBTargetSizeMB, 127) + 'MB, free ratio ' + convert(nvarchar(1000), @DBSizeMB / @DBTargetSizeMB, 127)\r\n\r\n                    IF (@DBFreeSize > {2} AND @DBTargetSizeMB < {3} AND @DBSizeMB / @DBTargetSizeMB >= {4})\r\n                    BEGIN\r\n                        PRINT 'Shrinking database'\r\n                        SET @DBFreeSize = @MaxShrinkSizeMB + 1\r\n                        WHILE (@DBFreeSize  IS NOT NULL AND @DBFreeSize > @MaxShrinkSizeMB  AND @Shrinkcount < {1})\r\n                        BEGIN            \r\n                            SELECT \r\n                                @DBSizeMB =   convert(decimal(12,2),round(datafile.size/128.000,2)) ,\r\n                                @DBTargetSizeMB = convert(decimal(12,2),round(fileproperty(datafile.name,'SpaceUsed')/128.000,2)),\r\n                                @DBFreeSize =convert(decimal(12,2),round((datafile.size-fileproperty(datafile.name,'SpaceUsed'))/128.000,2)) \r\n                            FROM  dbo.sysfiles as datafile\r\n                            WHERE fileid = 1\r\n                            \r\n                            IF (@DBFreeSize  IS NOT NULL AND @DBFreeSize > @MaxShrinkSizeMB)\r\n                            BEGIN\r\n                                SET @DBTargetSizeMB = @DBSizeMB - @MaxShrinkSizeMB\r\n                            END\r\n                            IF (@DBTargetSizeMB IS NULL OR @DBTargetSizeMB < 10000)\r\n                            BEGIN\r\n                                SET @DBTargetSizeMB = 10000\r\n                            END\r\n                            SET @Shrinkcount = @Shrinkcount + 1\r\n                            PRINT 'Calling DBCC SHRINKFILE with target size ' + convert(nvarchar(1000), @DBTargetSizeMB, 127) + 'MB'\r\n                            DBCC SHRINKFILE(1, @DBTargetSizeMB)\r\n                            PRINT 'DBCC SHRINKFILE completed'\r\n                        END\r\n                    END \r\n                    ELSE\r\n                    BEGIN\r\n                        PRINT 'Database does not meet shrink criteria, skipping'\r\n                    END\r\n                    ", new object[] { shrinkDeltaMB, iterationCount, minDBFreeSizeMB, maxTargetSizeMB, minFreeUsedRatio });
				using (SqlCommand sqlCommand = new SqlCommand(text2))
				{
					sqlCommand.CommandType = CommandType.Text;
					SPThreadContext.Items["SPThreadContext.ShrinkMessageKey"] = null;
					base.SqlSession.ExecuteNonQuery(sqlCommand, new SqlInfoMessageEventHandler(this.HandleInfoMessage));
					text = SPThreadContext.Items["SPThreadContext.ShrinkMessageKey"] as string;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6094997U, ULSCat.msoulscat_WSS_Health, ex, "An error occured while shrink  the database, {0}, for shrink ", new object[]
				{
					this.Name,
					ex.ToString()
				});
				throw ex;
			}
			return text;
		}

		// Token: 0x060051B5 RID: 20917 RVA: 0x00278380 File Offset: 0x00276580
		private void HandleInfoMessage(object sender, SqlInfoMessageEventArgs ea)
		{
			try
			{
				string text = "[unknown]";
				string text2 = "[unknown]";
				SqlConnection sqlConnection = sender as SqlConnection;
				if (sqlConnection != null)
				{
					text = sqlConnection.DataSource;
					text2 = sqlConnection.Database;
				}
				string text3 = SPThreadContext.Items["SPThreadContext.ShrinkMessageKey"] as string;
				if (text3 == null)
				{
					text3 = string.Empty;
				}
				else
				{
					text3 += Environment.NewLine;
				}
				ULS.SendTraceTag(16867851U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPContentDatabase.ShrinkDBInternal for {0} on {1}: Message: {2}", new object[] { text2, text, ea.Message });
				text3 += ea.Message;
				foreach (object obj in ea.Errors)
				{
					SqlError sqlError = (SqlError)obj;
					ULS.SendTraceTag(16867852U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPContentDatabase.ShrinkDBInternal for {0} on {1}: Error Number {2}: {3}", new object[] { text2, text, sqlError.Number, sqlError.Message });
				}
				SPThreadContext.Items["SPThreadContext.ShrinkMessageKey"] = text3;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16867853U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Exception thrown inside SPContentDatabase.HandleInfoMessage: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060051B6 RID: 20918 RVA: 0x00278518 File Offset: 0x00276718
		internal int GetNumberOfChangedSites(SPSiteSubscriptionIdentifier siteSubscriptionId, int lookBackTimeWindowInSeconds, IEnumerable<int> excludeRootWebTemplates)
		{
			if (lookBackTimeWindowInSeconds <= 0)
			{
				throw new ArgumentException(null, "lookBackTimeWindowInSeconds");
			}
			if (!this.SupportsGetNumberOfChangedSites)
			{
				throw new NotSupportedException();
			}
			int num3;
			try
			{
				Guid? guid = null;
				if (siteSubscriptionId != null)
				{
					guid = new Guid?(siteSubscriptionId.Id);
				}
				SPStoredProceduresContent.tvpArrayOfInts tvpArrayOfInts;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetNumberOfChangedSites(guid, new int?(lookBackTimeWindowInSeconds), out tvpArrayOfInts))
				{
					if (excludeRootWebTemplates != null)
					{
						foreach (int num in excludeRootWebTemplates)
						{
							tvpArrayOfInts.Add(new int?(num));
						}
					}
					int num2 = (int)base.SqlSession.ExecuteScalar(spsqlCommand);
					num3 = num2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(18474903U, ULSCat.msoulscat_WSS_Database, ex, "Failed to get number of changed sites from SPContentDatabase [ID={0}, Name={1}].", new object[] { base.Id, this.Name });
				throw;
			}
			return num3;
		}

		// Token: 0x060051B7 RID: 20919 RVA: 0x00278638 File Offset: 0x00276838
		private List<AppSiteInfo> GetAppSiteInfoList()
		{
			List<AppSiteInfo> list = null;
			if (this.SupportsDatabaseAppWebDomainNames)
			{
				try
				{
					list = new List<AppSiteInfo>();
					Guid guid = Guid.Empty;
					using (new SPMonitoredScope("SPStoredProceduresContent.proc_App_GetAppSiteInfo"))
					{
						SqlParameter sqlParameter = new SqlParameter("@MinSiteId", guid);
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppSiteInfo(new int?(5000), out sqlParameter))
						{
							sqlParameter.Direction = ParameterDirection.InputOutput;
							do
							{
								sqlParameter.Value = guid;
								using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
								{
									while (sqlDataReader.Read())
									{
										Guid guid2 = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
										string text = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
										string text2 = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
										if (guid2 != Guid.Empty && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
										{
											list.Add(new AppSiteInfo(guid2, text, text2));
										}
										else
										{
											ULS.SendTraceTag(19759755U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Invalid app site info. siteId = {0}, subscriptionName = [{1}], appSiteDomainId = [{2}]", new object[]
											{
												guid2,
												(text == null) ? "(null)" : text,
												(text2 == null) ? "(null)" : text2
											});
										}
									}
								}
								guid = (((SqlGuid)sqlParameter.SqlValue).IsNull ? Guid.Empty : ((Guid)sqlParameter.Value));
							}
							while (guid != Guid.Empty);
						}
					}
					return list;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19759756U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to read app site info. ex = {0}", new object[] { ex.ToString() });
					return null;
				}
			}
			ULS.SendTraceTag(19759757U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Content database {0} does not support reading app site info.", new object[] { this.DatabaseId });
			return list;
		}

		// Token: 0x060051B8 RID: 20920 RVA: 0x002788B8 File Offset: 0x00276AB8
		private List<string> GetSiteAppWebDomainIds(Guid siteId)
		{
			ULS.SendTraceTag(19759758U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Content Database ID = {0}, Site ID = {1}", new object[] { this.DatabaseId, siteId });
			List<string> list = null;
			if (this.SupportsAppWebCloudDns)
			{
				try
				{
					list = new List<string>();
					using (new SPMonitoredScope("SPStoredProceduresContent.proc_App_GetSiteAppWebDomainIds"))
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetSiteAppWebDomainIds(new Guid?(siteId)))
						{
							using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
							{
								while (sqlDataReader.Read())
								{
									string text = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
									if (!string.IsNullOrEmpty(text))
									{
										list.Add(text);
									}
								}
							}
						}
					}
					return list;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19759759U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to read site app web info. ex = {0}", new object[] { ex.ToString() });
					return null;
				}
			}
			ULS.SendTraceTag(19759760U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Content database {0} does not support reading site app web info.", new object[] { this.DatabaseId });
			return list;
		}

		// Token: 0x060051B9 RID: 20921 RVA: 0x00278A28 File Offset: 0x00276C28
		internal List<string> GetAppDomains()
		{
			ULS.SendTraceTag(19759761U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Content Database ID = {0}", new object[] { this.DatabaseId });
			List<string> list = new List<string>();
			try
			{
				List<AppSiteInfo> appSiteInfoList = this.GetAppSiteInfoList();
				if (appSiteInfoList != null)
				{
					foreach (AppSiteInfo appSiteInfo in appSiteInfoList)
					{
						List<string> siteAppWebDomainIds = this.GetSiteAppWebDomainIds(appSiteInfo.SiteId);
						if (siteAppWebDomainIds != null)
						{
							foreach (string text in siteAppWebDomainIds)
							{
								string cnameName = Microsoft.SharePoint.Utilities.SPUtility.GetCnameName(appSiteInfo.SubscriptionName, appSiteInfo.AppSiteDomainId, text);
								list.Add(cnameName);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19759762U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to make app web domains. ex = {0}", new object[] { ex.ToString() });
				list = null;
			}
			return list;
		}

		// Token: 0x060051BA RID: 20922 RVA: 0x00278B58 File Offset: 0x00276D58
		internal void GetAppDomains(Guid siteId, List<string> appWebDomains, out string subscriptionName)
		{
			ULS.SendTraceTag(18990365U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "GetAppDomains:  siteId = {0}, SupportsAppWebCloudDns = {1}", new object[] { siteId, this.SupportsAppWebCloudDns });
			subscriptionName = null;
			string text = null;
			try
			{
				if (this.SupportsAppWebCloudDns)
				{
					using (new SPMonitoredScope("SPStoredProceduresContent.proc_App_GetAppSiteInfoAndWebDomainIds"))
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppSiteInfoAndWebDomainIds(new Guid?(siteId)))
						{
							using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
							{
								if (sqlDataReader.Read())
								{
									subscriptionName = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
									text = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
								}
								if (!string.IsNullOrEmpty(subscriptionName) && !string.IsNullOrEmpty(text) && sqlDataReader.NextResult())
								{
									while (sqlDataReader.Read())
									{
										string text2 = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
										string cnameName = Microsoft.SharePoint.Utilities.SPUtility.GetCnameName(subscriptionName, text, text2);
										appWebDomains.Add(cnameName);
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18990366U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to get app web domains. siteId = {0}, ex = {1}", new object[]
				{
					siteId,
					ex.ToString()
				});
				throw;
			}
			ULS.SendTraceTag(18990367U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Return from GetAppDomains:  subscriptionName = {0}, appWebDomains.Count = {1}.", new object[] { subscriptionName, appWebDomains.Count });
		}

		// Token: 0x060051BB RID: 20923 RVA: 0x00278D1C File Offset: 0x00276F1C
		internal List<string> GetAppDomains(List<Guid> siteIdsInScope)
		{
			List<string> list = new List<string>();
			foreach (Guid guid in siteIdsInScope)
			{
				ULS.SendTraceTag(18449761U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Get app domains of site ID = {0}", new object[] { guid });
				string text = null;
				this.GetAppDomains(guid, list, out text);
			}
			return list;
		}

		// Token: 0x060051BC RID: 20924 RVA: 0x00278DA0 File Offset: 0x00276FA0
		internal List<string> GetAppDomains(SPSiteSubscription subscription)
		{
			ULS.SendTraceTag(18449762U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Content Database ID = {0}, subscription.Id.Id = {1}", new object[]
			{
				this.DatabaseId,
				(subscription == null) ? Guid.Empty : subscription.Id.Id
			});
			List<string> list = null;
			if (this.SupportsAppWebCloudDns)
			{
				try
				{
					List<Guid> siteIDsInScope = SPSiteSubscriptionSiteCollection.GetSiteIDsInScope(this, subscription.Id.Id);
					if (siteIDsInScope != null)
					{
						list = this.GetAppDomains(siteIDsInScope);
					}
					else
					{
						ULS.SendTraceTag(18449763U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Subscription ID = {0} has no site collections in content database ID = {1}.", new object[]
						{
							subscription.Id.Id,
							this.DatabaseId
						});
						list = new List<string>();
					}
					return list;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18449792U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to make app web domains. ex = {0}", new object[] { ex.ToString() });
					throw;
				}
			}
			ULS.SendTraceTag(18449793U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Content database {0} does not support app Cloud DNS.", new object[] { this.DatabaseId });
			return list;
		}

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x060051BD RID: 20925 RVA: 0x00278EDC File Offset: 0x002770DC
		private bool UseContentDBToFetchSiteSubscription
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteSubscription) && this.SupportsUseContentDBToFetchSiteSubscription && SPGlobal.IsSPO;
			}
		}

		// Token: 0x060051BE RID: 20926 RVA: 0x00278EFC File Offset: 0x002770FC
		internal List<Guid> GetSiteSubscriptionsInContentDB(bool onlySubsWithFunSites)
		{
			List<Guid> list = null;
			if (this.UseContentDBToFetchSiteSubscription)
			{
				list = new List<Guid>();
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteSubscriptionsInContentDB(new bool?(onlySubsWithFunSites)))
				{
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							list.Add(sqlDataReader.GetGuid(0));
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_GetSiteSubscriptionsInContentDB", spsqlCommand.ReturnValue }));
					}
					return list;
				}
			}
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = base.Farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				list = ispsiteLookupProviderSiteSubscription.GetSiteSubscriptionsInContentDB(base.Id, onlySubsWithFunSites);
			}
			else
			{
				list = new List<Guid>();
			}
			return list;
		}

		// Token: 0x060051BF RID: 20927 RVA: 0x00278FF4 File Offset: 0x002771F4
		internal bool DoesSubscriptionExistInDB(Guid subscriptionId)
		{
			if (this.UseContentDBToFetchSiteSubscription)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CheckSubscriptionIdExistsInContentDB(new Guid?(subscriptionId)))
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
					return spsqlCommand.ReturnValue == 1;
				}
			}
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = base.Farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				return ispsiteLookupProviderSiteSubscription.DoesSubscriptionExist(subscriptionId, base.Farm.Id, null, new Guid?(base.Id));
			}
			throw new NotSupportedException();
		}

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x060051C0 RID: 20928 RVA: 0x00279094 File Offset: 0x00277294
		private bool UseContentDBToFetchSiteNames
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteNames) && this.SupportsUseContentDBToFetchSiteNames && SPGlobal.IsSPO;
			}
		}

		// Token: 0x060051C1 RID: 20929 RVA: 0x002790B4 File Offset: 0x002772B4
		internal IList<string> GetSiteNames(SPSiteCollection.CollectionType type = SPSiteCollection.CollectionType.NonRedirected)
		{
			IList<string> list = new List<string>();
			if (this.UseContentDBToFetchSiteNames)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteNames())
				{
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							bool boolean = sqlDataReader.GetBoolean(1);
							string schemeString = SPHostHeaderSiteUri.GetSchemeString((SPHostHeaderSiteUriScheme)sqlDataReader.GetInt32(2));
							string text;
							if (boolean)
							{
								text = schemeString + "://" + @string;
							}
							else
							{
								text = @string.Substring(@string.IndexOf('/') + 1);
							}
							list.Add(text);
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_GetSiteNames", spsqlCommand.ReturnValue }));
					}
					return list;
				}
			}
			SPSiteLookupProvider siteLookupProvider = base.ConfigurationDatabase.SiteLookupProvider;
			SPConfigurationDatabaseSiteLookupProvider spconfigurationDatabaseSiteLookupProvider = siteLookupProvider as SPConfigurationDatabaseSiteLookupProvider;
			SPSiteMapDatabaseSiteLookupProvider spsiteMapDatabaseSiteLookupProvider = siteLookupProvider as SPSiteMapDatabaseSiteLookupProvider;
			if (spconfigurationDatabaseSiteLookupProvider == null && spsiteMapDatabaseSiteLookupProvider == null)
			{
				list = siteLookupProvider.GetSiteNames(this);
			}
			else if (spconfigurationDatabaseSiteLookupProvider != null)
			{
				list = spconfigurationDatabaseSiteLookupProvider.GetSiteNames(this, SPSiteCollection.Scope.ContentDatabase, type);
			}
			else if (spsiteMapDatabaseSiteLookupProvider != null)
			{
				list = spsiteMapDatabaseSiteLookupProvider.GetSiteNames(this, SPSiteCollection.Scope.ContentDatabase, type);
			}
			return list;
		}

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x060051C2 RID: 20930 RVA: 0x00279208 File Offset: 0x00277408
		private bool UseContentDBToFetchSiteIdsForSiteSubscription
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteIdsForSiteSubscription) && this.SupportsUseContentDBToFetchSiteIdsForSiteSubscription && SPGlobal.IsSPO;
			}
		}

		// Token: 0x060051C3 RID: 20931 RVA: 0x00279228 File Offset: 0x00277428
		internal List<Guid> GetSiteIdsForSiteSubscriptionInContentDB(Guid siteSubscriptionId)
		{
			if (Guid.Empty == siteSubscriptionId)
			{
				throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", new object[] { siteSubscriptionId }), "siteSubscriptionId");
			}
			List<Guid> list = new List<Guid>();
			if (this.UseContentDBToFetchSiteIdsForSiteSubscription)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteSubscriptionSiteIdsInContentDatabase(new Guid?(siteSubscriptionId)))
				{
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							list.Add(sqlDataReader.GetGuid(0));
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_GetSiteSubscriptionSiteIdsInContentDatabase", spsqlCommand.ReturnValue }));
					}
					return list;
				}
			}
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = base.Farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				list = ispsiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInContentDatabase(base.Id, siteSubscriptionId);
			}
			return list;
		}

		// Token: 0x060051C4 RID: 20932 RVA: 0x0027934C File Offset: 0x0027754C
		internal bool ResetSkippedDeadAbsBlobs(int batchSize)
		{
			bool flag = false;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ResetSkippedDeadAbsBlobs(new int?(batchSize)))
			{
				using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
				{
					if (sqlDataReader.Read())
					{
						flag = sqlDataReader.GetBoolean(0);
					}
				}
			}
			return flag;
		}

		// Token: 0x060051C5 RID: 20933 RVA: 0x002793C0 File Offset: 0x002775C0
		internal void ProvisionNewCollation()
		{
			lock (this.m_provision_lock)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CreateGB180302022NvpObjects())
				{
					base.SqlSession.ExecuteReader(spsqlCommand);
				}
			}
			ULS.SendTraceTag(507364819U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Add new collation support to database {0}", new object[] { this.Name });
		}

		// Token: 0x04003223 RID: 12835
		internal const int DefaultWarningSiteCount = 2000;

		// Token: 0x04003224 RID: 12836
		internal const int DefaultMaxSiteCount = 5000;

		// Token: 0x04003225 RID: 12837
		internal const int DefaultConcurrentSiteUpgradeSessionLimit = 10;

		// Token: 0x04003226 RID: 12838
		internal const int PagingFeaturesNotUsed = -1;

		// Token: 0x04003227 RID: 12839
		internal const int m_DatabaseCacheValidityPeriod = 60;

		// Token: 0x04003228 RID: 12840
		internal const int m_CacheBackoffRange = 30;

		// Token: 0x04003229 RID: 12841
		private const string c_sweepSyncChangeTokenKey = "_System_LastSweepSyncChangeToken";

		// Token: 0x0400322A RID: 12842
		private const string c_profileSyncChangeTokenKey = "_System_LastProfileSyncChangeToken";

		// Token: 0x0400322B RID: 12843
		private const string c_MembershipSyncChangeTokenKey = "_System_LastMembershipSyncChangeToken";

		// Token: 0x0400322C RID: 12844
		private const string c_SkipOrphanCheckTimeKey = "_SkipOrphanCheck_Until_Time";

		// Token: 0x0400322D RID: 12845
		private const string c_LogicalReadOnlyKey = "_LogicalReadOnly";

		// Token: 0x0400322E RID: 12846
		private const string c_SkipDrainStreamUntilTomorrow = "_SkipDrainStreamUntilTomorrow";

		// Token: 0x0400322F RID: 12847
		private const string c_SkipAbsLocatorValidationUntilTomorrow = "_SkipAbsLocatorValidationStreamUntilTomorrow";

		// Token: 0x04003230 RID: 12848
		private const string c_UseNonClusterIndexForABSLocatorValidation = "_UseClusterIndexForABSLocatorDate";

		// Token: 0x04003231 RID: 12849
		private const string c_groupSyncTimeKey = "_System_LastGroupSyncTime";

		// Token: 0x04003232 RID: 12850
		private const string c_profileSyncTimeKey = "_System_LastProfileSyncTime";

		// Token: 0x04003233 RID: 12851
		private const string c_languageAndRegionSyncTimeKey = "_System_LastLanguageAndRegionSyncTime";

		// Token: 0x04003234 RID: 12852
		private const string c_AbsLocatorPopulationEnabled = "_AbsLocatorPopulationEnabled";

		// Token: 0x04003235 RID: 12853
		private const string c_StartDrainingtoAbs = "_start_draintoabs_TimerJob";

		// Token: 0x04003236 RID: 12854
		private const string c_EnableCompressionJob = "_EnableCompressionJob";

		// Token: 0x04003237 RID: 12855
		private const string c_EnableDirectWriteToAbs = "_EnableDirectWriteToAbs";

		// Token: 0x04003238 RID: 12856
		private const string c_EnableNonContentDirectWriteToAbs = "_EnableDirectNonContentWriteToAbs";

		// Token: 0x04003239 RID: 12857
		private const string c_IncrementalBlobDeleteEnablePopulateDeadBlobs = "IncrementalBlobDelete_EnablePopulateDeadBlobs";

		// Token: 0x0400323A RID: 12858
		private const string c_IncrementalBlobDeleteEnableTimerJob = "IncrementalBlobDelete_EnableTimerJob";

		// Token: 0x0400323B RID: 12859
		private const string c_IncrementalBlobDeleteEnableDeadBlobDeletion = "IncrementalBlobDelete_EnableDeadBlobDeletion";

		// Token: 0x0400323C RID: 12860
		private const string c_IncrementalBlobDeleteBatchSize = "IncrementalBlobDelete_BatchSize";

		// Token: 0x0400323D RID: 12861
		private const string c_IncrementalBlobDeleteEval1PeriodDays = "IncrementalBlobDelete_Eval1PeriodDays";

		// Token: 0x0400323E RID: 12862
		private const string c_IncrementalBlobDeleteKeepSkippedBlobs = "IncrementalBlobDelete_KeepSkippedBlobs";

		// Token: 0x0400323F RID: 12863
		private const string c_IncrementalBlobDeleteIncludeSiteIds = "IncrementalBlobDelete_IncludeSiteIds";

		// Token: 0x04003240 RID: 12864
		private const string c_IncrementalBlobDeleteExcludeSiteIds = "IncrementalBlobDelete_ExcludeSiteIds";

		// Token: 0x04003241 RID: 12865
		private const string c_absAltCredSourceLocator = "_AbsAltCredSourceLocator";

		// Token: 0x04003242 RID: 12866
		private const string c_ReadFromDatabaseAbsCredentialsExpiration = "_ReadFromDatabaseAbsCredentialsExpiration";

		// Token: 0x04003243 RID: 12867
		private const char c_AbsCredUrisDelimiter = ';';

		// Token: 0x04003244 RID: 12868
		private const string c_OdbMoveExpiration = "_OdbExp";

		// Token: 0x04003245 RID: 12869
		private const string c_OdbMoveUris = "_OdbUri";

		// Token: 0x04003246 RID: 12870
		private const string c_AbsAltCredUriKeyDelimiter = ";";

		// Token: 0x04003247 RID: 12871
		private const string c_AbsAltCredUriKeyPrefix = "_AbsAltCred";

		// Token: 0x04003248 RID: 12872
		private const string c_AbsAltCredMappingKeyPrefix = "_AbsAltMappedCred";

		// Token: 0x04003249 RID: 12873
		private const int c_WaitCopyBlobJobFinished = 8;

		// Token: 0x0400324A RID: 12874
		private const int AbsAlternateCredsExpiryBufferHours = 1;

		// Token: 0x0400324B RID: 12875
		private const string c_AbsValidateBlobsFixModeKey = "_AbsLocatorValidationFixMode";

		// Token: 0x0400324C RID: 12876
		private const string c_AbsLastCleanRunForValidateBlobs = "_AbsLastCleanRunForValidateBlobs";

		// Token: 0x0400324D RID: 12877
		private const string c_AbsValidateBlobsDeleteModeKey = "_AbsLocatorValidationDeleteMode";

		// Token: 0x0400324E RID: 12878
		private const string SavedCrawlTimeProperty = "_System_LastCrawlTime";

		// Token: 0x0400324F RID: 12879
		private const string SavedChangeTokenProperty = "_System_LastChangeToken";

		// Token: 0x04003250 RID: 12880
		private const string c_sDatabaseInformationCollectionId = "RbsCollectionId";

		// Token: 0x04003251 RID: 12881
		private const string c_sDatabaseInformationProvider = "RbsProvider";

		// Token: 0x04003252 RID: 12882
		private const string c_sDatabaseInformationRbsEnabled = "RbsEnabled";

		// Token: 0x04003253 RID: 12883
		private const string sqlstrGetSites = "\r\n            IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]') AND\r\n                    name='SubscriptionId'))\r\n            BEGIN            \r\n                exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ELSE IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]') AND\r\n                    name='SiteGroupId'))\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, S.SiteGroupId, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, NULL, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ";

		// Token: 0x04003254 RID: 12884
		private const string sqlstrGetSitesRB = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[AllSites]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='AppHostHeader'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, S.AppHostHeader, NULL, NULL, NULL, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, S.AppHostHeader, NULL, NULL, NULL, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam                    \r\n                    END\r\n                END\r\n                ELSE IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='RedirectUrl'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, S.RedirectUrl FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, S.RedirectUrl FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                    END\r\n                END\r\n                ELSE IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SubscriptionName'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SiteUrls'))\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                        END\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SiteUrls'))\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                        END\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, NULL, NULL, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'\r\n                END\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END                    \r\n            ";

		// Token: 0x04003255 RID: 12885
		private const string sqlGradualDeleteSitesStr = "\r\n            DECLARE Delete_Sites_Cursor CURSOR LOCAL FAST_FORWARD READ_ONLY FOR\r\n            SELECT\r\n                GuidValue\r\n            FROM\r\n                @SiteIds\r\n            DECLARE @siteId UNIQUEIDENTIFIER\r\n            OPEN Delete_Sites_Cursor\r\n            FETCH NEXT FROM Delete_Sites_Cursor INTO @siteId;\r\n            WHILE @@FETCH_STATUS = 0\r\n            BEGIN\r\n                EXEC proc_DeleteSiteAsync @siteId, 0, 1\r\n                FETCH NEXT FROM Delete_Sites_Cursor INTO @siteId\r\n            END\r\n            CLOSE Delete_Sites_Cursor\r\n            DEALLOCATE Delete_Sites_Cursor";

		// Token: 0x04003256 RID: 12886
		private const string cs_HighActivityLockName = "HighActivityLock";

		// Token: 0x04003257 RID: 12887
		private SPReaderWriterLock m_cache_lock = new SPReaderWriterLock("SPContentDatabase DatabaseInfo Cache");

		// Token: 0x04003258 RID: 12888
		private SPReaderWriterLock m_provision_lock = new SPReaderWriterLock("SPContentDatabase New SQL Collation Provisioning Lock");

		// Token: 0x04003259 RID: 12889
		private DateTime m_LastCacheTime = DateTime.UtcNow.AddSeconds((double)(new Random().Next(30) - 60));

		// Token: 0x0400325A RID: 12890
		private bool m_CachedResult;

		// Token: 0x0400325B RID: 12891
		private int m_nCurrentSiteCount = -1;

		// Token: 0x0400325C RID: 12892
		private SPWebApplication m_WebApplication;

		// Token: 0x0400325D RID: 12893
		private Guid m_DatabaseId = Guid.Empty;

		// Token: 0x0400325E RID: 12894
		private int m_PartitionBucketId = -1;

		// Token: 0x0400325F RID: 12895
		private string m_AlternateAccessMappingXml;

		// Token: 0x04003260 RID: 12896
		private uint? m_ConcurrentSiteUpgradeSessionLimit;

		// Token: 0x04003261 RID: 12897
		[Persisted(PersistedAttributeDemoteType.Demote)]
		private int m_nWarningSiteCount;

		// Token: 0x04003262 RID: 12898
		[Persisted(PersistedAttributeDemoteType.Demote)]
		private int m_nMaximumSiteCount;

		// Token: 0x04003263 RID: 12899
		[Persisted]
		private SPServiceInstance m_SearchServiceInstance;

		// Token: 0x04003264 RID: 12900
		[Persisted]
		private SPTimerServiceInstance m_preferredTimerServiceInstance;

		// Token: 0x04003265 RID: 12901
		[Persisted]
		private SPRemoteBlobStorageSettings m_rbsSettings;

		// Token: 0x04003266 RID: 12902
		[Persisted]
		private DateTime m_restoredTimeForReplicaId;

		// Token: 0x04003267 RID: 12903
		[Persisted]
		private DateTime m_restoredTime = DateTime.MinValue;

		// Token: 0x04003268 RID: 12904
		[Persisted]
		private List<SPMaintenanceWindow> m_maintenanceWindows;

		// Token: 0x04003269 RID: 12905
		[Persisted(PersistedAttributeDemoteType.Demote)]
		private SPContentDatabaseExtensionCollection m_databaseExtensions;

		// Token: 0x0400326A RID: 12906
		[Persisted]
		private int m_PostRegisterFixupFlags;

		// Token: 0x0400326B RID: 12907
		[Persisted]
		private bool m_InUpgradeSession;

		// Token: 0x0400326C RID: 12908
		private bool m_IsAttachedToFarm = true;

		// Token: 0x0400326D RID: 12909
		private bool m_ExistsInFarm = true;

		// Token: 0x0400326E RID: 12910
		private int m_addFlags;

		// Token: 0x0400326F RID: 12911
		private static bool? m_ShouldUseDboAccount = null;

		// Token: 0x04003270 RID: 12912
		private bool m_IsUpdate = true;

		// Token: 0x04003271 RID: 12913
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

		// Token: 0x04003272 RID: 12914
		private bool? _enableDirectWriteToAbs;

		// Token: 0x04003273 RID: 12915
		private bool? _enableNonContentDirectWriteToAbs;

		// Token: 0x04003274 RID: 12916
		internal static readonly Guid AbsAltCredTouchSourceKillSwitch = new Guid("b705cfa8-5f7e-42e4-bebd-7aba6c170a25");

		// Token: 0x04003275 RID: 12917
		private DateTime? _ReadFromDatabaseAbsCredentialsExpiration;

		// Token: 0x04003276 RID: 12918
		private ConcurrentDictionary<string, DateTime> readAbsCredentialsExpirationBySiteIdCache = new ConcurrentDictionary<string, DateTime>();

		// Token: 0x04003277 RID: 12919
		private ConcurrentDictionary<string, List<Uri>> _absAltCredUriLocatorMap = new ConcurrentDictionary<string, List<Uri>>();

		// Token: 0x04003278 RID: 12920
		private ConcurrentDictionary<string, string> _absAltCredSourceDestinationMap = new ConcurrentDictionary<string, string>();

		// Token: 0x04003279 RID: 12921
		private ConcurrentDictionary<string, List<Uri>> readAbsCredentialsUrisBySiteIdCache = new ConcurrentDictionary<string, List<Uri>>();

		// Token: 0x0400327A RID: 12922
		private string _absValidateBlobsFixModeValue;

		// Token: 0x0400327B RID: 12923
		private DateTime? _absLastCleanRunForValidateBlobs = null;

		// Token: 0x0400327C RID: 12924
		private string _absValidateBlobsDeleteModeValue;

		// Token: 0x0400327D RID: 12925
		private SPSiteMasterManager m_SiteMasterManager;

		// Token: 0x0400327E RID: 12926
		private static readonly Guid SupportsSiteDepartmentIdKillSwitch = new Guid("CFFCFBEA-4825-48A8-AC30-D68C2F041341");

		// Token: 0x0400327F RID: 12927
		private static readonly Guid SupportsWebFlags2KillSwitch = new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B");

		// Token: 0x04003280 RID: 12928
		private static readonly Guid SPChangeItemKillSwitch = new Guid("93d27ab1-4e50-450a-a2c8-980f15fb0bac");

		// Token: 0x04003281 RID: 12929
		private static readonly Guid SerializeDeepChangeKillSwitch = new Guid("9CE52362-EA53-4E33-8CCF-23602F5BBEC7");

		// Token: 0x04003282 RID: 12930
		private static Guid ThrowForNoIndexableContent = new Guid("a9f299fc-36a0-4e63-b279-d2c0a65ec85f");

		// Token: 0x04003283 RID: 12931
		private static Guid EnableEmitItemsInGroupCrawlKillSwitchId = new Guid("636c70ff-b636-4286-b4a0-fc10a61fd072");

		// Token: 0x04003284 RID: 12932
		private static string sqlGetTenantAdminSites = "\r\n            IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]')))\r\n            BEGIN            \r\n                exec sp_executesql N'SELECT S.Id, S.BitFlags FROM Sites AS S WHERE S.BitFlags & " + 134217728U + " > 0'\r\n            END\r\n            ";

		// Token: 0x04003285 RID: 12933
		private int g_WaitOfflineStatus = 5000;

		// Token: 0x04003286 RID: 12934
		private static Guid shrinkHarderForSqlAzure = new Guid("8c651020-0650-40cd-b7b6-387d2fcbe24d");

		// Token: 0x04003287 RID: 12935
		private static readonly Guid shrinkForSqlAzure = new Guid("e1a04d71-2135-42bd-be9d-f082d6d6458a");

		// Token: 0x020007EF RID: 2031
		private class SPDependantWebApplications : SPPersistedDependencyCollection<SPWebApplication>
		{
			// Token: 0x060051D7 RID: 20951 RVA: 0x00279688 File Offset: 0x00277888
			public SPDependantWebApplications(SPContentDatabase database)
				: base(database)
			{
			}
		}

		// Token: 0x02000809 RID: 2057
		private class ScopeInfoWithItems : SPSite.ScopeInfo
		{
			// Token: 0x040033FE RID: 13310
			public Guid? ItemId;

			// Token: 0x040033FF RID: 13311
			public Guid? ParentId;
		}

		// Token: 0x0200080A RID: 2058
		private enum RowSetColumns
		{
			// Token: 0x04003401 RID: 13313
			Id,
			// Token: 0x04003402 RID: 13314
			SubscriptionId,
			// Token: 0x04003403 RID: 13315
			HostHeader,
			// Token: 0x04003404 RID: 13316
			FullUrl,
			// Token: 0x04003405 RID: 13317
			BitFlags,
			// Token: 0x04003406 RID: 13318
			Restorable,
			// Token: 0x04003407 RID: 13319
			DeletionTime,
			// Token: 0x04003408 RID: 13320
			AppSiteDomainPrefix,
			// Token: 0x04003409 RID: 13321
			SubscriptionName,
			// Token: 0x0400340A RID: 13322
			AppSiteDomainId,
			// Token: 0x0400340B RID: 13323
			SiteUrls,
			// Token: 0x0400340C RID: 13324
			SourceSiteId,
			// Token: 0x0400340D RID: 13325
			RedirectUrl
		}

		// Token: 0x0200080B RID: 2059
		private enum SiteDeletionRequestFields
		{
			// Token: 0x0400340F RID: 13327
			Min,
			// Token: 0x04003410 RID: 13328
			DeletionId = 0,
			// Token: 0x04003411 RID: 13329
			SubscriptionId,
			// Token: 0x04003412 RID: 13330
			FullUrl,
			// Token: 0x04003413 RID: 13331
			HostHeader,
			// Token: 0x04003414 RID: 13332
			BitFlags,
			// Token: 0x04003415 RID: 13333
			Max
		}
	}
}
