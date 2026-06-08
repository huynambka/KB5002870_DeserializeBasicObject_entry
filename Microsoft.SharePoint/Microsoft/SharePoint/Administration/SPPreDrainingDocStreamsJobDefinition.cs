using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006F7 RID: 1783
	[Guid("001a7ca8-ccdc-435d-9b89-00ce5f885e4f")]
	internal class SPPreDrainingDocStreamsJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06004582 RID: 17794 RVA: 0x002289BC File Offset: 0x00226BBC
		public SPPreDrainingDocStreamsJobDefinition()
		{
		}

		// Token: 0x06004583 RID: 17795 RVA: 0x002289CF File Offset: 0x00226BCF
		public SPPreDrainingDocStreamsJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06004584 RID: 17796 RVA: 0x002289E4 File Offset: 0x00226BE4
		// (set) Token: 0x06004585 RID: 17797 RVA: 0x002289EC File Offset: 0x00226BEC
		public string CustomerName
		{
			get
			{
				return this._customerName;
			}
			set
			{
				this._customerName = value;
			}
		}

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x06004586 RID: 17798 RVA: 0x002289F5 File Offset: 0x00226BF5
		// (set) Token: 0x06004587 RID: 17799 RVA: 0x002289FD File Offset: 0x00226BFD
		public string SqlAzureServers
		{
			get
			{
				return this._sqlAzureServers;
			}
			set
			{
				this._sqlAzureServers = value;
			}
		}

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x06004588 RID: 17800 RVA: 0x00228A06 File Offset: 0x00226C06
		// (set) Token: 0x06004589 RID: 17801 RVA: 0x00228A0E File Offset: 0x00226C0E
		public MetadataDbMode DbMode
		{
			get
			{
				return this._DbMode;
			}
			set
			{
				this._DbMode = value;
			}
		}

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x0600458A RID: 17802 RVA: 0x00228A17 File Offset: 0x00226C17
		public SqlSession SqlMetadataDatabaseSession
		{
			get
			{
				if (this._SqlMetadataDatabaseSession == null)
				{
					this._SqlMetadataDatabaseSession = new SqlSession(SPSecureString.ToString(this._SqlMetadataDatabaseConnectionString.SecureStringValue), null);
				}
				return this._SqlMetadataDatabaseSession;
			}
		}

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x0600458B RID: 17803 RVA: 0x00228A43 File Offset: 0x00226C43
		// (set) Token: 0x0600458C RID: 17804 RVA: 0x00228A68 File Offset: 0x00226C68
		public string SqlMetadataDatabaseConnectionString
		{
			get
			{
				if (!(this._SqlMetadataDatabaseConnectionString != null))
				{
					return null;
				}
				return SPSecureString.ToString(this._SqlMetadataDatabaseConnectionString.SecureStringValue);
			}
			set
			{
				if (this._SqlMetadataDatabaseConnectionString == null)
				{
					this._SqlMetadataDatabaseConnectionString = new SPEncryptedString(null, this);
				}
				if (this._SqlMetadataDatabaseConnectionString != null)
				{
					this._SqlMetadataDatabaseConnectionString.UpdateSecureStringValue(SPSecureString.FromString(value));
					return;
				}
				throw new InvalidOperationException("Failed to create the SPEncryptedString object for connection string");
			}
		}

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x0600458D RID: 17805 RVA: 0x00228ABA File Offset: 0x00226CBA
		public override string DisplayName
		{
			get
			{
				return "Pre-Drain Process for Abs for DvNext Migrations";
			}
		}

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x0600458E RID: 17806 RVA: 0x00228AC1 File Offset: 0x00226CC1
		public override string Description
		{
			get
			{
				return "job to move the inline streams to abs without talking to abs";
			}
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x00228AC8 File Offset: 0x00226CC8
		public override void Execute(SPJobState jobState)
		{
			try
			{
				if (!SPRemoteBlobStorageSettings.AbsEnabled)
				{
					ULS.SendTraceTag(19994382U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "ABS Pre-Draining job enabled, but we are unable to get an AbsBlobStore.");
					throw new SPException("Abs is not enabled on this farm.");
				}
				if (!SPFarm.Local.ServerDebugFlags.Contains(6014))
				{
					ULS.SendTraceTag(19994383U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "The Server Debug Flag for Pre-Drain is not enabled.");
					throw new SPException("Pre-Drain server debug flag is not enabled");
				}
				if (!SPFarm.Local.ServerDebugFlags.Contains(6015))
				{
					ULS.SendTraceTag(19994384U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Debug Flag to leave content inline has to be enabled.");
					throw new SPException("Debug Flag to leave content inline has to be enabled.");
				}
				using (this._absHashChecker = new SPABSHashChecker())
				{
					base.Execute(jobState);
				}
				this._absHashChecker = null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19994385U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "PreDrain failed because of {0}", new object[] { ex });
				throw ex;
			}
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x00228BD8 File Offset: 0x00226DD8
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			ULS.SendTraceTag(19994386U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Starting the execution of pre Drain job");
			if (jobState.ShouldStop)
			{
				ULS.SendTraceTag(20063905U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "pre drain timer job is signaled for stop");
				return;
			}
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase) || !contentDatabase.SupportsWholeDBForABSDraining)
			{
				ULS.SendTraceTag(20063906U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Abs pre draining is disabled on this database");
				return;
			}
			if (!contentDatabase.DrainingToAbsTimerJobEnabled)
			{
				ULS.SendTraceTag(20063907U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Draining to ABS timer job has been disabled on this database");
				return;
			}
			SPDrainingDocStreamsJobDefinition spdrainingDocStreamsJobDefinition = (SPDrainingDocStreamsJobDefinition)contentDatabase.WebApplication.JobDefinitions.GetValue(typeof(SPDrainingDocStreamsJobDefinition), "job-drain-docstreams-abs");
			if (spdrainingDocStreamsJobDefinition != null && !spdrainingDocStreamsJobDefinition.IsDisabled)
			{
				throw new SPException("The draining timerjob is on, so this can't run.");
			}
			jobState["PreDrain"] = true;
			if (this.DbMode == MetadataDbMode.DedicatedDb)
			{
				ULS.SendTraceTag(20063936U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Update the connection string as we need to store ABS in its dedicated SQL Azure DB ");
				this.SqlMetadataDatabaseConnectionString = PreDrainHelper.BuildSqlConnectionString(this.SqlAzureServers, contentDatabase.Id.ToString(), contentDatabase.Name, this.CustomerName, this.SqlMetadataDatabaseConnectionString);
			}
			if (!this.DrainContentDatabase(contentDatabase, jobState))
			{
				ULS.SendTraceTag(19994387U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "DrainContentDatabase returned that it is not complete, so will wait until next run to finish");
				return;
			}
			if (!this.UpdateAzureDatabaseWithAbsInfoFromContentDatabase(contentDatabase, jobState))
			{
				ULS.SendTraceTag(19994388U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "UpdateAzureDatabaseWithAbsInfoFromContentDatabase returned that it is not complete, so will wait until next run to finish");
			}
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x00228D4C File Offset: 0x00226F4C
		internal bool DrainContentDatabase(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			long num = contentDatabase.DrainStreamsToABSStore(this._absHashChecker, base.FetchLimit, jobState);
			ULS.SendTraceTag(19994389U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We drained {0} bytes of blobs", new object[] { num });
			return num < 1073741824L;
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x00228DA0 File Offset: 0x00226FA0
		internal bool UpdateAzureDatabaseWithAbsInfoFromContentDatabase(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (jobState.ShouldStop)
			{
				ULS.SendTraceTag(20063937U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "pre drain timer job is signaled for stop");
				return false;
			}
			SPPreDrainingDocStreamsJobDefinition.CurrentPositionOnDocStreams lastEntryInAzureDatabase = this.GetLastEntryInAzureDatabase(contentDatabase);
			int num = 0;
			int num2 = 0;
			ULS.SendTraceTag(19994390U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Last entry from Azure database is siteid [{0}] docId [{1}] partition [{2}] bsn [{3}]", new object[] { lastEntryInAzureDatabase.SiteId, lastEntryInAzureDatabase.DocId, lastEntryInAzureDatabase.Partition, lastEntryInAzureDatabase.Bsn });
			int num3 = 0;
			while ((long)num3 < base.FetchLimit && !jobState.ShouldStop)
			{
				try
				{
					using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_GetDocStreamsAbsInfoForABSPreDrain(new int?((int)base.FetchLimit), new Guid?(lastEntryInAzureDatabase.SiteId), new Guid?(lastEntryInAzureDatabase.DocId), new byte?(lastEntryInAzureDatabase.Partition), new long?(lastEntryInAzureDatabase.Bsn)))
					{
						DataTable dataTable;
						using (SqlCommand sqlCommand2 = this.GenerateSqlCommandForInsertIntoAzureDatabase(contentDatabase.Id, out dataTable))
						{
							using (SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sqlCommand))
							{
								ULS.SendTraceTag(19994391U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Get Blobs command is Batch size [{0}] FromsiteId [{1}], FromDocId [{2}] FromPartition [{3}] from Bsn [{4}] ", new object[]
								{
									new int?((int)base.FetchLimit),
									lastEntryInAzureDatabase.SiteId,
									lastEntryInAzureDatabase.DocId,
									lastEntryInAzureDatabase.Partition,
									lastEntryInAzureDatabase.Bsn
								});
								ULS.SendTraceTag(19994392U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Put blobs command run for DB [{0}]", new object[] { contentDatabase.Id });
								while (sqlDataReader.Read())
								{
									DataRow dataRow = dataTable.NewRow();
									dataRow["SiteId"] = (Guid)sqlDataReader["SiteId"];
									dataRow["DocId"] = (Guid)sqlDataReader["DocId"];
									dataRow["Partition"] = (byte)sqlDataReader["Partition"];
									dataRow["Bsn"] = (long)sqlDataReader["Bsn"];
									dataRow["Size"] = (int)sqlDataReader["Size"];
									dataRow["Type"] = (byte)sqlDataReader["Type"];
									dataRow["AbsId"] = (Guid)sqlDataReader["AbsId"];
									dataRow["AbsInfo"] = (byte[])sqlDataReader["AbsInfo"];
									dataRow["HashValue"] = (byte[])sqlDataReader["HashValue"];
									dataTable.Rows.Add(dataRow);
									num2++;
								}
								if (dataTable.Rows.Count <= 0)
								{
									ULS.SendTraceTag(19994393U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "No rows were returned by get blob, so we are done");
									return true;
								}
								this.SqlMetadataDatabaseSession.ExecuteNonQuery(sqlCommand2);
								lastEntryInAzureDatabase.SiteId = (Guid)dataTable.Rows[dataTable.Rows.Count - 1]["SiteId"];
								lastEntryInAzureDatabase.DocId = (Guid)dataTable.Rows[dataTable.Rows.Count - 1]["DocId"];
								lastEntryInAzureDatabase.Partition = (byte)dataTable.Rows[dataTable.Rows.Count - 1]["Partition"];
								lastEntryInAzureDatabase.Bsn = (long)dataTable.Rows[dataTable.Rows.Count - 1]["Bsn"];
							}
						}
					}
				}
				catch (Exception ex)
				{
					num++;
					ULS.SendTraceTag(19994394U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We had {0} failures and exception {1}", new object[] { num, ex });
					if (num > 5)
					{
						throw ex;
					}
				}
				num3++;
			}
			return false;
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x00229288 File Offset: 0x00227488
		internal SPPreDrainingDocStreamsJobDefinition.CurrentPositionOnDocStreams GetLastEntryInAzureDatabase(SPContentDatabase contentDatabase)
		{
			SPPreDrainingDocStreamsJobDefinition.CurrentPositionOnDocStreams currentPositionOnDocStreams;
			using (SqlCommand sqlCommand = new SqlCommand("proc_GetLastEntryForDatabase"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@CurrentRunId", this.CurrentRunId);
				sqlCommand.Parameters.AddWithValue("@DatabaseId", contentDatabase.Id);
				using (SqlDataReader sqlDataReader = this.SqlMetadataDatabaseSession.ExecuteReader(sqlCommand))
				{
					if (!sqlDataReader.Read())
					{
						ULS.SendTraceTag(19994395U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "No value back from the SQL Azure table, return empty");
						currentPositionOnDocStreams = SPPreDrainingDocStreamsJobDefinition.CurrentPositionOnDocStreams.Empty();
					}
					else
					{
						Guid guid = (Guid)sqlDataReader["LastScanSiteId"];
						Guid guid2 = (Guid)sqlDataReader["LastScanDocId"];
						byte b = (byte)sqlDataReader["LastScanPartition"];
						long num = (long)sqlDataReader["LastScanBSN"];
						ULS.SendTraceTag(19994396U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Returning siteid [{0}] docId [{1}] partition [{2}] bsn [{3}]", new object[] { guid, guid2, b, num });
						currentPositionOnDocStreams = new SPPreDrainingDocStreamsJobDefinition.CurrentPositionOnDocStreams
						{
							SiteId = guid,
							DocId = guid2,
							Partition = b,
							Bsn = num
						};
					}
				}
			}
			return currentPositionOnDocStreams;
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x00229420 File Offset: 0x00227620
		internal SqlCommand GenerateSqlCommandForInsertIntoAzureDatabase(Guid databaseId, out DataTable tvp_DocStreamsAbsInfo)
		{
			SqlCommand sqlCommand = new SqlCommand("proc_PutAbsInfoInformation");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			tvp_DocStreamsAbsInfo = new DataTable();
			tvp_DocStreamsAbsInfo.Columns.Add("SiteId", typeof(Guid));
			tvp_DocStreamsAbsInfo.Columns.Add("DocId", typeof(Guid));
			tvp_DocStreamsAbsInfo.Columns.Add("Partition", typeof(byte));
			tvp_DocStreamsAbsInfo.Columns.Add("Bsn", typeof(long));
			tvp_DocStreamsAbsInfo.Columns.Add("Size", typeof(int));
			tvp_DocStreamsAbsInfo.Columns.Add("Type", typeof(byte));
			tvp_DocStreamsAbsInfo.Columns.Add("AbsId", typeof(Guid));
			tvp_DocStreamsAbsInfo.Columns.Add("AbsInfo", typeof(byte[]));
			tvp_DocStreamsAbsInfo.Columns.Add("HashValue", typeof(byte[]));
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@newStreams", SqlDbType.Structured);
			sqlParameter.Value = tvp_DocStreamsAbsInfo;
			sqlParameter.TypeName = "dbo.tvp_DocStreamsAbsInfo";
			sqlCommand.Parameters.AddWithValue("@CurrentRunId", this.CurrentRunId);
			sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
			ULS.SendTraceTag(19994397U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "GenerateSqlCommandForInsertIntoAzureDatabase values are CurrentRunId [{0}], Database ID [{1}]", new object[] { this.CurrentRunId, databaseId });
			return sqlCommand;
		}

		// Token: 0x04002C22 RID: 11298
		internal const string DefaultName = "job-predrain-docstreams-abs";

		// Token: 0x04002C23 RID: 11299
		private SPABSHashChecker _absHashChecker;

		// Token: 0x04002C24 RID: 11300
		internal SqlSession _SqlMetadataDatabaseSession;

		// Token: 0x04002C25 RID: 11301
		[Persisted]
		internal SPEncryptedString _SqlMetadataDatabaseConnectionString;

		// Token: 0x04002C26 RID: 11302
		[Persisted]
		public Guid CurrentRunId = Guid.Empty;

		// Token: 0x04002C27 RID: 11303
		[Persisted]
		internal MetadataDbMode _DbMode;

		// Token: 0x04002C28 RID: 11304
		[Persisted]
		internal string _sqlAzureServers;

		// Token: 0x04002C29 RID: 11305
		[Persisted]
		internal string _customerName;

		// Token: 0x020006F8 RID: 1784
		internal struct CurrentPositionOnDocStreams
		{
			// Token: 0x06004595 RID: 17813 RVA: 0x002295D4 File Offset: 0x002277D4
			public static SPPreDrainingDocStreamsJobDefinition.CurrentPositionOnDocStreams Empty()
			{
				return new SPPreDrainingDocStreamsJobDefinition.CurrentPositionOnDocStreams
				{
					SiteId = Guid.Empty,
					DocId = Guid.Empty,
					Partition = 0,
					Bsn = 0L
				};
			}

			// Token: 0x04002C2A RID: 11306
			public Guid SiteId;

			// Token: 0x04002C2B RID: 11307
			public Guid DocId;

			// Token: 0x04002C2C RID: 11308
			public byte Partition;

			// Token: 0x04002C2D RID: 11309
			public long Bsn;
		}
	}
}
