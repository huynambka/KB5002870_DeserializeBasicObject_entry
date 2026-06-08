using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AAB RID: 2731
	[Guid("B23E0903-54D0-4359-9068-9EE98033CCC8")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPRepairThicketsJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060073F1 RID: 29681 RVA: 0x00355F24 File Offset: 0x00354124
		public SPRepairThicketsJobDefinition()
		{
		}

		// Token: 0x060073F2 RID: 29682 RVA: 0x00355F2C File Offset: 0x0035412C
		public SPRepairThicketsJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17002195 RID: 8597
		// (get) Token: 0x060073F3 RID: 29683 RVA: 0x00355F36 File Offset: 0x00354136
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleRepairThickets", new object[0]);
			}
		}

		// Token: 0x17002196 RID: 8598
		// (get) Token: 0x060073F4 RID: 29684 RVA: 0x00355F48 File Offset: 0x00354148
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionRepairThickets", new object[0]);
			}
		}

		// Token: 0x060073F5 RID: 29685 RVA: 0x00355F5C File Offset: 0x0035415C
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
			{
				return;
			}
			if (!db.AcquireUnsafeHighActivityLock("SPRepairThicketsJobDefinition", "HighActivityLock"))
			{
				ULS.SendTraceTag(19529876U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Skipping SPRepairThicketsJobDefinition job for database {0}, because it was unable to acquire HighActivityLock.", new object[] { db.Name });
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			try
			{
				string databaseInformation = db.GetDatabaseInformation("RepairThicketsJobLastProcessedTime");
				long num7 = 0L;
				long.TryParse(databaseInformation, out num7);
				if (num7 != 0L)
				{
					int num8 = 180;
					SPFarm local = SPFarm.Local;
					if (local != null && local.Properties.ContainsKey("RepairThicketsRefreshInternal"))
					{
						string text = local.Properties["RepairThicketsRefreshInternal"] as string;
						int num9;
						if (text != null && int.TryParse(text, out num9))
						{
							num8 = num9;
						}
					}
					DateTime dateTime = new DateTime(num7, DateTimeKind.Utc);
					if (dateTime.AddDays((double)num8) > DateTime.UtcNow && !SPFarm.CheckFlag(ServerDebugFlags.ForceThicketRepairJob))
					{
						TimeSpan timeSpan = DateTime.UtcNow - dateTime;
						ULS.SendTraceTag(19529877U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: Skipping database {0} Id: {1} because it was processed {2} days ago.", new object[]
						{
							db.Name,
							db.Id.ToString(),
							timeSpan.Days
						});
						return;
					}
				}
				ArrayList orphanFileBatch = this.GetOrphanFileBatch(db);
				ULS.SendTraceTag(19529878U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: QueryResults content database {0} Id: {1} File Count: {2}", new object[]
				{
					db.Name,
					db.Id.ToString(),
					orphanFileBatch.Count
				});
				if ((long)orphanFileBatch.Count >= base.FetchLimit)
				{
					ULS.SendTraceTag(19529879U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.Execute: FetchLimit reached on content database {0} Id: {1} File Count: {2}", new object[]
					{
						db.Name,
						db.Id.ToString(),
						orphanFileBatch.Count
					});
				}
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				bool flag = false;
				Guid guid3 = Guid.Empty;
				Guid guid4 = Guid.Empty;
				Guid guid5 = Guid.Empty;
				Guid guid6 = Guid.Empty;
				SPSite spsite = null;
				SPWeb spweb = null;
				try
				{
					for (int i = 0; i < orphanFileBatch.Count; i++)
					{
						try
						{
							object[] array = (object[])orphanFileBatch[i];
							if (array[(int)((UIntPtr)0)].GetType() == typeof(Guid))
							{
								guid = (Guid)array[(int)((UIntPtr)0)];
							}
							else
							{
								guid = Guid.Empty;
							}
							guid3 = (Guid)array[(int)((UIntPtr)1)];
							guid5 = (Guid)array[(int)((UIntPtr)2)];
							guid6 = (Guid)array[(int)((UIntPtr)3)];
							if (spweb != null && spweb.ID != guid5)
							{
								spweb.Dispose();
								spweb = null;
							}
							if (guid4 != Guid.Empty && guid4 != guid3)
							{
								SPRepairThicketsJobDefinition.LogSiteResults(spsite, guid4, num4, num6);
								num4 = 0;
								num6 = 0;
							}
							if (flag && guid2 != guid)
							{
								SPRepairThicketsJobDefinition.LogTenantResults(spsite, guid2, num5);
								num5 = 0;
							}
							if (spsite != null && spsite.ID != guid3)
							{
								if (spweb != null)
								{
									spweb.Dispose();
									spweb = null;
								}
								spsite.Dispose();
								spsite = null;
							}
							num4++;
							num5++;
							if (this.EnableThicketRepairSubscription(guid))
							{
								string text2 = (string)array[(int)((UIntPtr)4)];
								string text3 = (string)array[(int)((UIntPtr)5)];
								string text4;
								if (text2.Length == 0)
								{
									text4 = "/" + text3;
								}
								else
								{
									text4 = "/" + text2 + "/" + text3;
								}
								try
								{
									if (spsite == null)
									{
										spsite = new SPSite(guid3);
										num++;
									}
									if (spweb == null)
									{
										spweb = spsite.OpenWeb(guid5);
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(19529880U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.Execute. Failure during web initialization. SiteId: {0} WebId: {1} Exception: {2}", new object[]
									{
										guid3.ToString(),
										guid5.ToString(),
										ex.ToString()
									});
								}
								if (spsite != null && spweb != null && this.RepairThicketSupportingFile(spweb, guid6, text4))
								{
									num2++;
								}
								else
								{
									num3++;
									num6++;
								}
							}
							else if (guid != Guid.Empty && guid != guid2)
							{
								ULS.SendTraceTag(19529881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: Tenant being skipped because it is not enabled. SubscriptionId: {0}", new object[] { guid.ToString() });
							}
							if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
							{
								ULS.SendTraceTag(19529882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: System asks for stop on content database {0} Id: {1} Sites Processed: {2} Files Repaired: {3} Errors: {4}", new object[]
								{
									db.Name,
									db.Id.ToString(),
									num,
									num2,
									num3
								});
								if (SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
								{
									this.CommitPagingToken(db, guid, guid3, guid5, guid6);
								}
								return;
							}
							if (i % 25 == 0)
							{
								this.CommitPagingToken(db, guid, guid3, guid5, guid6);
							}
							guid2 = guid;
							flag = true;
							guid4 = guid3;
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(19529883U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.Execute. Failure during orphan repair. SiteId: {0} WebId: {1} UniqueId: {2} Exception: {3}", new object[]
							{
								guid3.ToString(),
								guid5.ToString(),
								guid6.ToString(),
								ex2.ToString()
							});
						}
					}
				}
				finally
				{
					if (spweb != null)
					{
						spweb.Dispose();
						spweb = null;
					}
					SPRepairThicketsJobDefinition.LogSiteResults(spsite, guid3, num4, num6);
					num4 = 0;
					num6 = 0;
					SPRepairThicketsJobDefinition.LogTenantResults(spsite, guid, num5);
					num5 = 0;
					if (spsite != null)
					{
						spsite.Dispose();
						spsite = null;
					}
				}
				if ((long)orphanFileBatch.Count < base.FetchLimit)
				{
					ULS.SendTraceTag(19529884U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: Completed content database {0} Id: {1}", new object[]
					{
						db.Name,
						db.Id.ToString()
					});
					this.ClearPagingToken(db);
					db.SetDatabaseInformation("RepairThicketsJobLastProcessedTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					ULS.SendTraceTag(19529885U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRepairThickets.Execute: Not completed content database {0} Id: {1}", new object[]
					{
						db.Name,
						db.Id.ToString()
					});
					this.CommitPagingToken(db, guid, guid3, guid5, guid6);
				}
				ULS.SendTraceTag(19529886U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.Execute: Finished on content database {0} Id: {1} Sites Processed: {2} Files Repaired: {3} Errors: {4}", new object[]
				{
					db.Name,
					db.Id.ToString(),
					num,
					num2,
					num3
				});
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(19529887U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.Execute: Exception: {0}", new object[] { ex3.ToString() });
			}
			finally
			{
				db.ReleaseUnsafeHighActivityLock("SPRepairThicketsJobDefinition", "HighActivityLock");
			}
		}

		// Token: 0x17002197 RID: 8599
		// (get) Token: 0x060073F6 RID: 29686 RVA: 0x00356754 File Offset: 0x00354954
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060073F7 RID: 29687 RVA: 0x00356758 File Offset: 0x00354958
		private static void LogSiteResults(SPSite site, Guid siteId, int cFilesInSite, int cErrorsInSite)
		{
			if (site != null)
			{
				ULS.SendTraceTag(19529888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.LogSiteResults: Finished repairs on site Id: {0} Url: {1} Files Processed: {2} Errors: {3}", new object[]
				{
					siteId.ToString(),
					site.Url,
					cFilesInSite,
					cErrorsInSite
				});
				return;
			}
			ULS.SendTraceTag(19529889U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.LogSiteResults: Finished scanning on site Id: {0} Files Detected: {1}", new object[]
			{
				siteId.ToString(),
				cFilesInSite
			});
		}

		// Token: 0x060073F8 RID: 29688 RVA: 0x003567EC File Offset: 0x003549EC
		private static void LogTenantResults(SPSite site, Guid subscriptionId, int cFilesInTenant)
		{
			if (site != null)
			{
				ULS.SendTraceTag(19529890U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.LogTenantResults: Finished repairs on tenant Id: {0} Files Processed: {1}", new object[]
				{
					subscriptionId.ToString(),
					cFilesInTenant
				});
				return;
			}
			ULS.SendTraceTag(19529891U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.LogTenantResults: Finished scanning on tenant Id: {0} Files Detected: {1}", new object[]
			{
				subscriptionId.ToString(),
				cFilesInTenant
			});
		}

		// Token: 0x060073F9 RID: 29689 RVA: 0x0035686C File Offset: 0x00354A6C
		private ArrayList GetOrphanFileBatch(SPContentDatabase db)
		{
			bool flag = true;
			ArrayList arrayList = new ArrayList();
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid empty4 = Guid.Empty;
			string databaseInformation = db.GetDatabaseInformation("RepairThicketsJobPaging");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				string[] array = databaseInformation.Split(new char[] { ',' });
				if (array.Length == 4)
				{
					bool flag2 = Guid.TryParse(array[0], out empty);
					if (flag2)
					{
						flag2 = Guid.TryParse(array[1], out empty2);
					}
					if (flag2)
					{
						flag2 = Guid.TryParse(array[2], out empty3);
					}
					if (flag2)
					{
						flag2 = Guid.TryParse(array[3], out empty4);
					}
					flag = !flag2;
				}
			}
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("\r\n            SELECT TOP (@FetchLimit)\r\n                CAST(S.SubscriptionId as uniqueidentifier) AS SubscriptionIdGuid,\r\n                D.SiteId,\r\n                D.WebId,\r\n                D.Id,\r\n                D.DirName,\r\n                D.LeafName\r\n            FROM\r\n                AllDocs AS D WITH(NOLOCK)\r\n            CROSS APPLY\r\n                TVF_Docs_NoLock_Id(D.SiteId, D.ParentId) AS DP\r\n            CROSS APPLY\r\n                TVF_Sites_NoLock_Id(D.SiteId) AS S\r\n            WHERE\r\n                D.IsCurrentVersion = 1 AND D.DoclibRowId IS NULL AND\r\n                D.DeleteTransactionId = 0x AND\r\n                D.ThicketFlag IS NULL AND\r\n                D.Type = 0 AND\r\n                D.ScopeId = DP.ScopeId AND\r\n                DP.IsCurrentVersion = 1 AND\r\n                DP.ThicketFlag = 0 AND\r\n                S.Flags2 & 8 = 8 AND\r\n                (@SubscriptionIdStart IS NULL OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) > @SubscriptionIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId > @SiteIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId = @SiteIdStart AND D.WebId > @WebIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId = @SiteIdStart AND D.WebId = @WebIdStart AND D.Id > @UniqueIdStart))\r\n            ORDER BY\r\n                SubscriptionIdGuid, D.SiteId, D.WebId, D.Id\r\n            "))
				{
					sqlCommand.Parameters.Add("@FetchLimit", SqlDbType.Int).Value = base.FetchLimit;
					if (flag)
					{
						sqlCommand.Parameters.Add("@SubscriptionIdStart", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
					}
					else
					{
						sqlCommand.Parameters.Add("@SubscriptionIdStart", SqlDbType.UniqueIdentifier).Value = empty;
					}
					sqlCommand.Parameters.Add("@SiteIdStart", SqlDbType.UniqueIdentifier).Value = empty2;
					sqlCommand.Parameters.Add("@WebIdStart", SqlDbType.UniqueIdentifier).Value = empty3;
					sqlCommand.Parameters.Add("@UniqueIdStart", SqlDbType.UniqueIdentifier).Value = empty4;
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							object[] array2 = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array2);
							arrayList.Add(array2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19529921U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPRepairThickets.GetOrphanFileBatch: Failure on content database {0} Id: {1}; Exception: {2}", new object[]
				{
					db.Name,
					db.Id.ToString(),
					ex
				});
			}
			return arrayList;
		}

		// Token: 0x060073FA RID: 29690 RVA: 0x00356AD8 File Offset: 0x00354CD8
		private void CommitPagingToken(SPContentDatabase db, Guid subscriptionIdStart, Guid siteIdStart, Guid webIdStart, Guid uniqueIdStart)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", new object[]
			{
				subscriptionIdStart.ToString(),
				siteIdStart.ToString(),
				webIdStart.ToString(),
				uniqueIdStart.ToString()
			});
			db.SetDatabaseInformation("RepairThicketsJobPaging", text);
		}

		// Token: 0x060073FB RID: 29691 RVA: 0x00356B49 File Offset: 0x00354D49
		private void ClearPagingToken(SPContentDatabase db)
		{
			db.SetDatabaseInformation("RepairThicketsJobPaging", null);
		}

		// Token: 0x060073FC RID: 29692 RVA: 0x00356B58 File Offset: 0x00354D58
		[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089", "a87ae0f8-dfb2-4a68-b320-d94a97bd1f34", "7aa0d937-f635-40c3-a0ac-bdc420e1062e", "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		private bool RepairThicketSupportingFile(SPWeb web, Guid uniqueId, string strUrl)
		{
			bool flag = false;
			try
			{
				ULS.SendTraceTag(19529922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPRepairThickets.RepairThicketSupportingFile: Attempting to repair file. SiteId: {0} WebId: {1} UniqueId: {2}", new object[]
				{
					web.Site.ID.ToString(),
					web.ID.ToString(),
					uniqueId.ToString()
				});
				SPFile file = web.GetFile(strUrl);
				SPFolder parentFolder = file.ParentFolder;
				string uniqueFilename = parentFolder.GetUniqueFilename(file.Name, string.Empty, string.Empty);
				SPFile spfile = parentFolder.Files.Add(uniqueFilename, file.OpenBinaryStream());
				string url = spfile.Url;
				try
				{
					spfile.MoveTo(file.Url, true);
					flag = true;
				}
				catch (Exception ex)
				{
					SPFile file2 = web.GetFile(url);
					file2.Recycle();
					ULS.SendTraceTag(19529923U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRepairThickets.RepairThicketSupportingFile: Failure during file rename. SiteId: {0} UniqueId: {1} Url: {2} Exception: {3}", new object[]
					{
						web.Site.ID.ToString(),
						uniqueId.ToString(),
						file.FullUrl,
						ex.ToString()
					});
				}
				if (flag)
				{
					ULS.SendTraceTag(19529924U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRepairThickets.RepairThicketSupportingFile: Repair successful. SiteId: {0} Old UniqueId: {1} New UniqueId: {2} Url: {3}", new object[]
					{
						web.Site.ID.ToString(),
						uniqueId.ToString(),
						spfile.UniqueId.ToString(),
						file.FullUrl
					});
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(19529925U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPRepairThickets.RepairThicketSupportingFile: Failure during orphan repair. SiteId: {0} WebId: {1} UniqueId: {2} Exception: {3}", new object[]
				{
					web.Site.ID.ToString(),
					web.ID.ToString(),
					uniqueId.ToString(),
					ex2.ToString()
				});
			}
			return flag;
		}

		// Token: 0x060073FD RID: 29693 RVA: 0x00356DC4 File Offset: 0x00354FC4
		private bool EnableThicketRepairSubscription(Guid siteSubscriptionId)
		{
			return siteSubscriptionId != Guid.Empty || !SPFarm.IsSPO;
		}

		// Token: 0x04004316 RID: 17174
		internal const string DefaultName = "job-repair-thickets";

		// Token: 0x04004317 RID: 17175
		private const string c_DBInfoLastProcessedTimeField = "RepairThicketsJobLastProcessedTime";

		// Token: 0x04004318 RID: 17176
		private const string c_DBInfoPagingField = "RepairThicketsJobPaging";

		// Token: 0x04004319 RID: 17177
		private const int c_refreshInternalInDays = 180;

		// Token: 0x0400431A RID: 17178
		private const string c_refreshInternalFarmPropertyName = "RepairThicketsRefreshInternal";

		// Token: 0x0400431B RID: 17179
		private const string sqlstrDetectOrphans = "\r\n            SELECT TOP (@FetchLimit)\r\n                CAST(S.SubscriptionId as uniqueidentifier) AS SubscriptionIdGuid,\r\n                D.SiteId,\r\n                D.WebId,\r\n                D.Id,\r\n                D.DirName,\r\n                D.LeafName\r\n            FROM\r\n                AllDocs AS D WITH(NOLOCK)\r\n            CROSS APPLY\r\n                TVF_Docs_NoLock_Id(D.SiteId, D.ParentId) AS DP\r\n            CROSS APPLY\r\n                TVF_Sites_NoLock_Id(D.SiteId) AS S\r\n            WHERE\r\n                D.IsCurrentVersion = 1 AND D.DoclibRowId IS NULL AND\r\n                D.DeleteTransactionId = 0x AND\r\n                D.ThicketFlag IS NULL AND\r\n                D.Type = 0 AND\r\n                D.ScopeId = DP.ScopeId AND\r\n                DP.IsCurrentVersion = 1 AND\r\n                DP.ThicketFlag = 0 AND\r\n                S.Flags2 & 8 = 8 AND\r\n                (@SubscriptionIdStart IS NULL OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) > @SubscriptionIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId > @SiteIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId = @SiteIdStart AND D.WebId > @WebIdStart) OR\r\n                (CAST(S.SubscriptionId as uniqueidentifier) = @SubscriptionIdStart AND\r\n                    D.SiteId = @SiteIdStart AND D.WebId = @WebIdStart AND D.Id > @UniqueIdStart))\r\n            ORDER BY\r\n                SubscriptionIdGuid, D.SiteId, D.WebId, D.Id\r\n            ";

		// Token: 0x02000AAC RID: 2732
		private enum OrphanThicketFields
		{
			// Token: 0x0400431D RID: 17181
			Min,
			// Token: 0x0400431E RID: 17182
			SubscriptionId = 0,
			// Token: 0x0400431F RID: 17183
			SiteId,
			// Token: 0x04004320 RID: 17184
			WebId,
			// Token: 0x04004321 RID: 17185
			UniqueId,
			// Token: 0x04004322 RID: 17186
			DirName,
			// Token: 0x04004323 RID: 17187
			LeafName,
			// Token: 0x04004324 RID: 17188
			Max
		}
	}
}
