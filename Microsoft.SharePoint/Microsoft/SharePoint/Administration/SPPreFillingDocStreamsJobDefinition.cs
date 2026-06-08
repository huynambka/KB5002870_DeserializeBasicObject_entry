using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006F9 RID: 1785
	[Guid("d77a0ee2-c351-4c70-b913-25d7fb04ed3f")]
	internal class SPPreFillingDocStreamsJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06004596 RID: 17814 RVA: 0x00229613 File Offset: 0x00227813
		public SPPreFillingDocStreamsJobDefinition()
		{
		}

		// Token: 0x06004597 RID: 17815 RVA: 0x00229626 File Offset: 0x00227826
		public SPPreFillingDocStreamsJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x06004598 RID: 17816 RVA: 0x0022963B File Offset: 0x0022783B
		// (set) Token: 0x06004599 RID: 17817 RVA: 0x00229643 File Offset: 0x00227843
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

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x0600459A RID: 17818 RVA: 0x0022964C File Offset: 0x0022784C
		// (set) Token: 0x0600459B RID: 17819 RVA: 0x00229654 File Offset: 0x00227854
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

		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x0600459C RID: 17820 RVA: 0x0022965D File Offset: 0x0022785D
		// (set) Token: 0x0600459D RID: 17821 RVA: 0x00229665 File Offset: 0x00227865
		public int MaxThreads
		{
			get
			{
				return this._maxThreads;
			}
			set
			{
				this._maxThreads = value;
			}
		}

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x0600459E RID: 17822 RVA: 0x0022966E File Offset: 0x0022786E
		// (set) Token: 0x0600459F RID: 17823 RVA: 0x00229676 File Offset: 0x00227876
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

		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x060045A0 RID: 17824 RVA: 0x0022967F File Offset: 0x0022787F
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

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x060045A1 RID: 17825 RVA: 0x002296AB File Offset: 0x002278AB
		// (set) Token: 0x060045A2 RID: 17826 RVA: 0x002296D0 File Offset: 0x002278D0
		public string SqlMetadataDatabaseConnectionString
		{
			get
			{
				if (this._SqlMetadataDatabaseConnectionString != null)
				{
					return SPSecureString.ToString(this._SqlMetadataDatabaseConnectionString.SecureStringValue);
				}
				return null;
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

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x060045A3 RID: 17827 RVA: 0x00229722 File Offset: 0x00227922
		public override string DisplayName
		{
			get
			{
				return "Pre-Filling Process for Abs for DvNext Migrations";
			}
		}

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x060045A4 RID: 17828 RVA: 0x00229729 File Offset: 0x00227929
		public override string Description
		{
			get
			{
				return "job to fill ABSInfo without talking to azure blob";
			}
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x002297BC File Offset: 0x002279BC
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			ULS.SendTraceTag(19994398U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Starting the execution of Replay Drain job ");
			if (jobState.ShouldStop)
			{
				ULS.SendTraceTag(19994399U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Timer job is returning because it was asked to stop");
				return;
			}
			if (!SPRemoteBlobStorageSettings.AbsEnabled)
			{
				ULS.SendTraceTag(19994400U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "ABS Pre-Draining job enabled, but we are unable to get an AbsBlobStore.");
				throw new SPException("Abs is not enabled on this farm.");
			}
			if (!SPFarm.Local.ServerDebugFlags.Contains(6014))
			{
				ULS.SendTraceTag(19994401U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "The Server Debug Flag for Pre-Drain is not enabled.");
				throw new SPException("Pre-Drain server debug flag is not enabled");
			}
			if (SPFarm.Local.ServerDebugFlags.Contains(6015))
			{
				ULS.SendTraceTag(19994402U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Debug Flag to leave content inline has to be disabled.");
				throw new SPException("Debug Flag to leave content inline has to be disabled.");
			}
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase) || !contentDatabase.SupportsWholeDBForABSDraining)
			{
				ULS.SendTraceTag(19994403U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Current content database doesn't support ABS Draining");
				throw new SPException("Current content database doesn't support ABS Draining");
			}
			if (!contentDatabase.DrainingToAbsTimerJobEnabled)
			{
				ULS.SendTraceTag(19994432U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "drain product job is enabled on thsi content db");
				throw new SPException("drain product job is enabled on thsi content db");
			}
			if (this.DbMode == MetadataDbMode.DedicatedDb)
			{
				ULS.SendTraceTag(20063938U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Update the connection string as we need to store ABS in its dedicated SQL Azure DB ");
				this.SqlMetadataDatabaseConnectionString = PreDrainHelper.BuildSqlConnectionString(this.SqlAzureServers, contentDatabase.Id.ToString(), contentDatabase.Name, this.CustomerName, this.SqlMetadataDatabaseConnectionString);
			}
			int num = 100;
			if (this.MaxThreads != 0)
			{
				num = this.MaxThreads;
			}
			SPSiteCollection sites = contentDatabase.Sites;
			Parallel.ForEach<SPSite>(sites, new ParallelOptions
			{
				MaxDegreeOfParallelism = num
			}, delegate(SPSite site)
			{
				ULS.SendTraceTag(20526624U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Writing rows for Site {0}", new object[] { site.SiteId });
				this.FillDatabaseFromAzure(contentDatabase, jobState, site.SiteId);
				ULS.SendTraceTag(20526625U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Writing rows for Site {0} done", new object[] { site.SiteId });
			});
		}

		// Token: 0x060045A6 RID: 17830 RVA: 0x002299C0 File Offset: 0x00227BC0
		internal bool FillDatabaseFromAzure(SPContentDatabase contentDatabase, SPJobState jobState, Guid site)
		{
			int num = 0;
			int num2 = 0;
			string text = string.Format("c_PreFillAbsJobStatus_{0}", site);
			ULS.SendTraceTag(20526626U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Getting last poistion for using name {0}", new object[] { text });
			SPPreFillingDocStreamsJobDefinition.CurrentPositionOnDocStreams currentPositionOnDocStreams = this.GenerateCurrentPositionOnContentDatabase(contentDatabase, text, site);
			int num3 = 0;
			while ((long)num3 < base.FetchLimit && !jobState.ShouldStop)
			{
				try
				{
					ULS.SendTraceTag(19994433U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Current position from the content database is siteId [{0}] docId [{1}] partition [{2}] bsn [{3}]", new object[] { currentPositionOnDocStreams.SiteId, currentPositionOnDocStreams.DocId, currentPositionOnDocStreams.Partition, currentPositionOnDocStreams.Bsn });
					using (SqlCommand sqlCommand = this.GenerateGetBlobsCommandForMetadataDatabase(contentDatabase, currentPositionOnDocStreams))
					{
						SPStoredProceduresContent.tvpABSPreDrainStreamData tvpABSPreDrainStreamData;
						using (SqlCommand sqlCommand2 = SPStoredProceduresContent.proc_PutDocStreamsForABSPreDrain(out tvpABSPreDrainStreamData))
						{
							SPPreFillingDocStreamsJobDefinition.CurrentPositionOnDocStreams currentPositionOnDocStreams2 = SPPreFillingDocStreamsJobDefinition.CurrentPositionOnDocStreams.Empty();
							using (SqlDataReader sqlDataReader = this.SqlMetadataDatabaseSession.ExecuteReader(sqlCommand))
							{
								while (sqlDataReader.Read())
								{
									tvpABSPreDrainStreamData.Add((Guid)sqlDataReader["SiteId"], (Guid)sqlDataReader["DocId"], (long)sqlDataReader["Bsn"], (byte)sqlDataReader["Partition"], (int)sqlDataReader["Size"], (byte)sqlDataReader["Type"], (Guid)sqlDataReader["AbsId"], (byte[])sqlDataReader["AbsInfo"], (byte[])sqlDataReader["HashValue"]);
									currentPositionOnDocStreams2.SiteId = (Guid)sqlDataReader["SiteId"];
									currentPositionOnDocStreams2.DocId = (Guid)sqlDataReader["DocId"];
									currentPositionOnDocStreams2.Bsn = (long)sqlDataReader["Bsn"];
									currentPositionOnDocStreams2.Partition = (byte)sqlDataReader["Partition"];
									num2++;
								}
							}
							if (currentPositionOnDocStreams2.SiteId == Guid.Empty)
							{
								ULS.SendTraceTag(19994434U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We finished filling the database");
								return true;
							}
							contentDatabase.SqlSession.ExecuteNonQuery(sqlCommand2);
							currentPositionOnDocStreams = currentPositionOnDocStreams2;
						}
					}
				}
				catch (Exception ex)
				{
					num++;
					ULS.SendTraceTag(19994435U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We had {0} failures and exception {1}", new object[] { num, ex });
					if (num > 5)
					{
						throw ex;
					}
				}
				num3++;
			}
			ULS.SendTraceTag(19994436U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We had processed {0} blobs", new object[] { num2 });
			return false;
		}

		// Token: 0x060045A7 RID: 17831 RVA: 0x00229D18 File Offset: 0x00227F18
		internal SPPreFillingDocStreamsJobDefinition.CurrentPositionOnDocStreams GenerateCurrentPositionOnContentDatabase(SPContentDatabase contentDatabase, string dbInformationString, Guid site)
		{
			string databaseInformation = contentDatabase.GetDatabaseInformation(dbInformationString);
			if (databaseInformation == null)
			{
				return new SPPreFillingDocStreamsJobDefinition.CurrentPositionOnDocStreams
				{
					SiteId = site,
					DocId = Guid.Empty,
					Partition = 0,
					Bsn = 0L
				};
			}
			ULS.SendTraceTag(19994437U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "The Last Updated postion was {0}", new object[] { databaseInformation });
			string[] array = databaseInformation.Split(new char[] { ';' });
			return new SPPreFillingDocStreamsJobDefinition.CurrentPositionOnDocStreams
			{
				SiteId = Guid.Parse(array[0]),
				DocId = Guid.Parse(array[1]),
				Partition = byte.Parse(array[2]),
				Bsn = long.Parse(array[3])
			};
		}

		// Token: 0x060045A8 RID: 17832 RVA: 0x00229DE0 File Offset: 0x00227FE0
		internal SqlCommand GenerateGetBlobsCommandForMetadataDatabase(SPContentDatabase contentDatabase, SPPreFillingDocStreamsJobDefinition.CurrentPositionOnDocStreams currentPostion)
		{
			SqlCommand sqlCommand = new SqlCommand("proc_GetDocStreamsAbsInfoForABSPreDrain");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@BatchSize", SqlDbType.Int);
			sqlCommand.Parameters.Add("@FromSiteId", SqlDbType.UniqueIdentifier);
			sqlCommand.Parameters.Add("@FromDocId", SqlDbType.UniqueIdentifier);
			sqlCommand.Parameters.Add("@FromPartition", SqlDbType.TinyInt);
			sqlCommand.Parameters.Add("@FromBSN", SqlDbType.BigInt);
			sqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier);
			sqlCommand.Parameters["@BatchSize"].Value = base.FetchLimit;
			sqlCommand.Parameters["@FromSiteId"].Value = currentPostion.SiteId;
			sqlCommand.Parameters["@FromDocId"].Value = currentPostion.DocId;
			sqlCommand.Parameters["@FromPartition"].Value = currentPostion.Partition;
			sqlCommand.Parameters["@FromBSN"].Value = currentPostion.Bsn;
			sqlCommand.Parameters["@DatabaseId"].Value = contentDatabase.Id;
			ULS.SendTraceTag(19994438U, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Batch size [{0}], FromSiteId [{1}], FromDocId [{2}], FromPartition [{3}], FromBSN [{4}], DatabaseId [{5}]", new object[] { base.FetchLimit, currentPostion.SiteId, currentPostion.DocId, currentPostion.Partition, currentPostion.Bsn, contentDatabase.Id });
			return sqlCommand;
		}

		// Token: 0x04002C2E RID: 11310
		internal const string DefaultName = "job-replaydrain-docstreams-abs";

		// Token: 0x04002C2F RID: 11311
		internal const string DatabaseInformationString = "c_PreFillAbsJobStatus_{0}";

		// Token: 0x04002C30 RID: 11312
		internal SqlSession _SqlMetadataDatabaseSession;

		// Token: 0x04002C31 RID: 11313
		[Persisted]
		internal SPEncryptedString _SqlMetadataDatabaseConnectionString;

		// Token: 0x04002C32 RID: 11314
		[Persisted]
		public Guid CurrentRunId = Guid.Empty;

		// Token: 0x04002C33 RID: 11315
		[Persisted]
		internal MetadataDbMode _DbMode;

		// Token: 0x04002C34 RID: 11316
		[Persisted]
		internal string _sqlAzureServers;

		// Token: 0x04002C35 RID: 11317
		[Persisted]
		internal string _customerName;

		// Token: 0x04002C36 RID: 11318
		[Persisted]
		internal int _maxThreads;

		// Token: 0x020006FA RID: 1786
		internal struct CurrentPositionOnDocStreams
		{
			// Token: 0x060045A9 RID: 17833 RVA: 0x00229FAC File Offset: 0x002281AC
			public static SPPreFillingDocStreamsJobDefinition.CurrentPositionOnDocStreams Empty()
			{
				return new SPPreFillingDocStreamsJobDefinition.CurrentPositionOnDocStreams
				{
					SiteId = Guid.Empty,
					DocId = Guid.Empty,
					Partition = 0,
					Bsn = 0L
				};
			}

			// Token: 0x04002C37 RID: 11319
			public Guid SiteId;

			// Token: 0x04002C38 RID: 11320
			public Guid DocId;

			// Token: 0x04002C39 RID: 11321
			public byte Partition;

			// Token: 0x04002C3A RID: 11322
			public long Bsn;
		}
	}
}
