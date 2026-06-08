using System;
using System.Collections;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AB8 RID: 2744
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("3381C7DC-1549-498A-8FB4-012E0FFD2C00")]
	internal class SPCleanupLimitedPermsJobDefinition : SPSiteQuerySitesJobDefinition
	{
		// Token: 0x06007469 RID: 29801 RVA: 0x00358E57 File Offset: 0x00357057
		public SPCleanupLimitedPermsJobDefinition()
		{
		}

		// Token: 0x0600746A RID: 29802 RVA: 0x00358E5F File Offset: 0x0035705F
		public SPCleanupLimitedPermsJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170021B2 RID: 8626
		// (get) Token: 0x0600746B RID: 29803 RVA: 0x00358E69 File Offset: 0x00357069
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleCleanupLimitedPerms", new object[0]);
			}
		}

		// Token: 0x170021B3 RID: 8627
		// (get) Token: 0x0600746C RID: 29804 RVA: 0x00358E7B File Offset: 0x0035707B
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionCleanupLimitedPerms", new object[0]);
			}
		}

		// Token: 0x0600746D RID: 29805 RVA: 0x00358E90 File Offset: 0x00357090
		public override bool ProcessSite(SPContentDatabase db, Guid siteId, SPJobState jobState)
		{
			if (!db.SupportsLimitedPermsCleanup3)
			{
				return false;
			}
			bool flag = false;
			int num = 1;
			Guid guid = Guid.Empty;
			int num2 = 0;
			while (!flag)
			{
				ArrayList limitedPermissonCleanupBatch = this.GetLimitedPermissonCleanupBatch(db, siteId, guid);
				this.LogCountStats(db, siteId, limitedPermissonCleanupBatch.Count, num);
				if ((long)limitedPermissonCleanupBatch.Count >= base.FetchLimit)
				{
					ULS.SendTraceTag(21361827U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CleanupLimitedPerms.ProcessSite: FetchLimit reached on content database {0} SiteId: {1} Scope Count: {2} Batch: {3}", new object[]
					{
						db.Name,
						siteId.ToString(),
						limitedPermissonCleanupBatch.Count,
						num
					});
				}
				for (int i = 0; i < limitedPermissonCleanupBatch.Count; i++)
				{
					Guid guid2 = Guid.Empty;
					SPFileSystemObjectType spfileSystemObjectType = SPFileSystemObjectType.Invalid;
					try
					{
						object[] array = (object[])limitedPermissonCleanupBatch[i];
						guid2 = (Guid)array[(int)((UIntPtr)0)];
						spfileSystemObjectType = (SPFileSystemObjectType)((byte)array[(int)((UIntPtr)1)]);
						ULS.SendTraceTag(21361857U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite. Attempting to remove limited role assignments from: SiteId: {0} Type: {1} ScopeId: {2}", new object[]
						{
							siteId.ToString(),
							spfileSystemObjectType.ToString(),
							guid2.ToString()
						});
						if (spfileSystemObjectType == SPFileSystemObjectType.File || spfileSystemObjectType == SPFileSystemObjectType.Folder || spfileSystemObjectType == SPFileSystemObjectType.Web)
						{
							int num3;
							if (!this.EnsureNecessaryLimitedPermsOnScope(db, siteId, guid2, spfileSystemObjectType, out num3))
							{
								ULS.SendTraceTag(21361866U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CleanupLimitedPerms.ProcessSite. Failure to remove limited role assignments from: SiteId: {0} Type: {1} ScopeId: {2}", new object[]
								{
									siteId.ToString(),
									spfileSystemObjectType.ToString(),
									guid2.ToString()
								});
							}
							num2 += num3;
						}
						else
						{
							ULS.SendTraceTag(21361859U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CleanupLimitedPerms.ProcessSite. Unexpected Type: SiteId: {0} Type: {1} ScopeId: {2}", new object[]
							{
								siteId.ToString(),
								spfileSystemObjectType.ToString(),
								guid2.ToString()
							});
						}
						if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
						{
							ULS.SendTraceTag(21361867U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: System asks for stop on content database {0} SiteId: {1}", new object[]
							{
								db.Name,
								siteId.ToString()
							});
							return false;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(21361868U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CleanupLimitedPerms.ProcessSite: Failure during perm cleanup. SiteId: {0} Type: {1} ScopeId: {2} Exception: {3}", new object[]
						{
							siteId.ToString(),
							spfileSystemObjectType.ToString(),
							guid2.ToString(),
							ex
						});
					}
				}
				num++;
				if ((long)limitedPermissonCleanupBatch.Count < base.FetchLimit)
				{
					flag = true;
				}
				else
				{
					object[] array2 = (object[])limitedPermissonCleanupBatch[limitedPermissonCleanupBatch.Count - 1];
					guid = (Guid)array2[(int)((UIntPtr)0)];
				}
			}
			if (num2 == 0)
			{
				ULS.SendTraceTag(22163593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: Content database {0} SiteId: {1} Perms Removed: {2} Batches: {3}", new object[]
				{
					db.Name,
					siteId.ToString(),
					num2,
					num - 1
				});
			}
			else
			{
				ULS.SendTraceTag(22163594U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: Content database {0} SiteId: {1} Perms Removed: {2} Batches: {3}", new object[]
				{
					db.Name,
					siteId.ToString(),
					num2,
					num - 1
				});
			}
			return true;
		}

		// Token: 0x0600746E RID: 29806 RVA: 0x0035925C File Offset: 0x0035745C
		private ArrayList GetLimitedPermissonCleanupBatch(SPContentDatabase db, Guid siteId, Guid scopeIdStart)
		{
			ArrayList arrayList = new ArrayList();
			ULS.SendTraceTag(21361869U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.GetBatch: Running detect query on content database {0} SiteId: {1} ScopeIdStart: {2}", new object[]
			{
				db.Name,
				siteId.ToString(),
				scopeIdStart.ToString()
			});
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetUnecessaryLimitedScopesV2(new Guid?(siteId), new Guid?(scopeIdStart), new int?((int)base.FetchLimit)))
				{
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							arrayList.Add(array);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21361871U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CleanupLimitedPerms.GetBatch: Failure on content database {0} SiteId: {1}; Exception: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					ex
				});
			}
			return arrayList;
		}

		// Token: 0x0600746F RID: 29807 RVA: 0x0035939C File Offset: 0x0035759C
		private bool EnsureNecessaryLimitedPermsOnScope(SPContentDatabase db, Guid siteId, Guid scopeId, SPFileSystemObjectType type, out int cPermsRemoved)
		{
			cPermsRemoved = 0;
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecEnsureNecessaryLimitedPermsOnScopeV2(new Guid?(siteId), new Guid?(scopeId)))
				{
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue == 0)
					{
						ULS.SendTraceTag(21361860U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.EnsureNecessaryLimitedPermsOnScope: {0} Perms removed from: SiteId: {1} ScopeId {2} Type: {3}", new object[]
						{
							spsqlCommand.ReturnValue,
							siteId.ToString(),
							scopeId.ToString(),
							type.ToString()
						});
						return true;
					}
					ULS.SendTraceTag(21361856U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.EnsureNecessaryLimitedPermsOnScope: {0} Perms removed from: SiteId: {1} ScopeId {2} Type: {3}", new object[]
					{
						spsqlCommand.ReturnValue,
						siteId.ToString(),
						scopeId.ToString(),
						type.ToString()
					});
					cPermsRemoved = spsqlCommand.ReturnValue;
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21361858U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CleanupLimitedPerms.EnsureNecessaryLimitedPermsOnScope: Failure on content database {0} SiteId: {1}; Exception: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					ex
				});
			}
			return false;
		}

		// Token: 0x06007470 RID: 29808 RVA: 0x00359530 File Offset: 0x00357730
		private void LogCountStats(SPContentDatabase db, Guid siteId, int count, int cBatch)
		{
			if (count == 0)
			{
				ULS.SendTraceTag(21361873U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
				return;
			}
			if (count <= 10)
			{
				ULS.SendTraceTag(21361874U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
				return;
			}
			if (count <= 25)
			{
				ULS.SendTraceTag(21361875U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
				return;
			}
			if (count <= 50)
			{
				ULS.SendTraceTag(21361876U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
				return;
			}
			if (count <= 100)
			{
				ULS.SendTraceTag(21361877U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
				return;
			}
			if (count <= 500)
			{
				ULS.SendTraceTag(21361878U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
				return;
			}
			if (count <= 1000)
			{
				ULS.SendTraceTag(21361879U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
				return;
			}
			if (count <= 2000)
			{
				ULS.SendTraceTag(21361880U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
				return;
			}
			if (count <= 5000)
			{
				ULS.SendTraceTag(21361881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
				return;
			}
			if (count <= 10000)
			{
				ULS.SendTraceTag(21361882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CleanupLimitedPerms.ProcessSite: QueryResults batch {3} content database {0} SiteId: {1} Scope Count: {2}", new object[]
				{
					db.Name,
					siteId.ToString(),
					count,
					cBatch
				});
			}
		}

		// Token: 0x06007471 RID: 29809 RVA: 0x0035988D File Offset: 0x00357A8D
		public override void ModifySiteQuery(SPSiteQuery query)
		{
		}

		// Token: 0x170021B4 RID: 8628
		// (get) Token: 0x06007472 RID: 29810 RVA: 0x0035988F File Offset: 0x00357A8F
		public override string JobName
		{
			get
			{
				return "CleanupLimitedPerms";
			}
		}

		// Token: 0x06007473 RID: 29811 RVA: 0x00359896 File Offset: 0x00357A96
		public override bool FlightEnabled(SPContentDatabase db)
		{
			return db.SupportsLimitedPermsCleanup3;
		}

		// Token: 0x170021B5 RID: 8629
		// (get) Token: 0x06007474 RID: 29812 RVA: 0x003598A3 File Offset: 0x00357AA3
		public override bool UseHighAvailabilityLock
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170021B6 RID: 8630
		// (get) Token: 0x06007475 RID: 29813 RVA: 0x003598A6 File Offset: 0x00357AA6
		public override int RefreshInternalInDays
		{
			get
			{
				if (SPFarm.CheckFlag(ServerDebugFlags.EnableLimitedPermsCleanupJobForce))
				{
					return 0;
				}
				return 90;
			}
		}

		// Token: 0x170021B7 RID: 8631
		// (get) Token: 0x06007476 RID: 29814 RVA: 0x003598B8 File Offset: 0x00357AB8
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400433C RID: 17212
		internal const string DefaultName = "job-cleanup-limited-perms";

		// Token: 0x0400433D RID: 17213
		private const int c_refreshInternalInDays = 90;

		// Token: 0x0400433E RID: 17214
		private const string c_EnableLimitedPermsCleanupJobDatabase = "EnableLimitedPermsCleanupJob";

		// Token: 0x02000AB9 RID: 2745
		private enum CleanupLimitedPermsFields
		{
			// Token: 0x04004340 RID: 17216
			Min,
			// Token: 0x04004341 RID: 17217
			ScopeId = 0,
			// Token: 0x04004342 RID: 17218
			Type,
			// Token: 0x04004343 RID: 17219
			Max
		}
	}
}
