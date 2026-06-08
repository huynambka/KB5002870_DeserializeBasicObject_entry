using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200076B RID: 1899
	[Guid("cf0b9306-e8c0-40d2-ad1e-faf3767d0a91")]
	internal abstract class SPDocumentFullProcessingJob : SPContentDatabaseJobDefinition
	{
		// Token: 0x06004A03 RID: 18947 RVA: 0x00242A82 File Offset: 0x00240C82
		protected SPDocumentFullProcessingJob()
		{
		}

		// Token: 0x06004A04 RID: 18948 RVA: 0x00242A8A File Offset: 0x00240C8A
		protected SPDocumentFullProcessingJob(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
			this.m_uniqueTokenName = base.GetType().Name + "_Token";
			this.m_lastFullScanCompletionTimeTokenName = this.LastFullScanCompletionTimeTokenName;
		}

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x06004A05 RID: 18949 RVA: 0x00242ABB File Offset: 0x00240CBB
		public sealed override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x06004A06 RID: 18950 RVA: 0x00242ABE File Offset: 0x00240CBE
		public override string DisplayName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x06004A07 RID: 18951 RVA: 0x00242AC1 File Offset: 0x00240CC1
		protected virtual bool GuaranteeReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004A08 RID: 18952
		protected abstract void Process(SPFileSlim doc, SPContentDatabase database);

		// Token: 0x06004A09 RID: 18953
		protected abstract SPSqlCommand CreateFilterQuery(SPContentDatabase database, string tableName, IList<object> nextValues);

		// Token: 0x06004A0A RID: 18954
		internal abstract void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex);

		// Token: 0x06004A0B RID: 18955
		internal abstract void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex);

		// Token: 0x06004A0C RID: 18956 RVA: 0x00242AC4 File Offset: 0x00240CC4
		private bool CanExecute(SPContentDatabase db, SPJobState jobState)
		{
			return SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) && db.SupportsDocProcessTimerJobStorProcs && db.SupportsDocProcessTimerJobTVFs && !jobState.ShouldStop;
		}

		// Token: 0x06004A0D RID: 18957 RVA: 0x00242AEC File Offset: 0x00240CEC
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!this.CanExecute(db, jobState))
			{
				return;
			}
			SPDocumentFullProcessingJob.SPDocTablePageToken spdocTablePageToken = null;
			int num = 0;
			DateTime now = DateTime.Now;
			try
			{
				spdocTablePageToken = SPDocumentFullProcessingJob.SPDocTablePageToken.Parse(db.GetDatabaseInformation(this.m_uniqueTokenName));
				DateTime dateTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
				bool flag;
				do
				{
					flag = false;
					this.ProcessNextBatch(db, ref spdocTablePageToken, out flag, ref num);
				}
				while (DateTime.Now < dateTime && flag && this.CanExecute(db, jobState));
				db.SetDatabaseInformation(this.m_uniqueTokenName, spdocTablePageToken.ToString());
				if (!flag || SPFarm.CheckFlag(ServerDebugFlags.EnableAVScanProgressVerboseLogs))
				{
					string databaseInformation = db.GetDatabaseInformation(this.LastFullScanCompletionTimeTokenName);
					DateTime dateTime2 = DateTime.UtcNow;
					if (!string.IsNullOrEmpty(databaseInformation))
					{
						dateTime2 = DateTime.Parse(databaseInformation, CultureInfo.InvariantCulture);
					}
					if (!flag)
					{
						db.SetDatabaseInformation(this.LastFullScanCompletionTimeTokenName, DateTime.UtcNow.ToString("u", CultureInfo.InvariantCulture));
					}
					ULS.SendTraceTag(7608408U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[Type={0}] [Database={1}] [HoursSinceLastFullScanCompleted={2}] [HasMoreWork={3}]", new object[]
					{
						base.GetType().FullName,
						db.Name,
						(DateTime.UtcNow - dateTime2.ToUniversalTime()).TotalHours,
						flag
					});
				}
			}
			finally
			{
				ULS.SendTraceTag(4257678U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[{0}] [ProcessedFileCount={1}] [DurationInSeconds={2}] Progress: {3}", new object[]
				{
					base.GetType().FullName,
					num,
					(DateTime.Now - now).TotalSeconds,
					spdocTablePageToken.ToProgressString(db)
				});
			}
		}

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x06004A0E RID: 18958 RVA: 0x00242CC4 File Offset: 0x00240EC4
		private string LastFullScanCompletionTimeTokenName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_lastFullScanCompletionTimeTokenName))
				{
					this.m_lastFullScanCompletionTimeTokenName = base.GetType().Name + "_LastFullScanCompletionTime";
				}
				return this.m_lastFullScanCompletionTimeTokenName;
			}
		}

		// Token: 0x06004A0F RID: 18959 RVA: 0x00242CF4 File Offset: 0x00240EF4
		private void ProcessNextBatch(SPContentDatabase database, ref SPDocumentFullProcessingJob.SPDocTablePageToken token, out bool hasMoreWork, ref int scannedFileCount)
		{
			if (token.TableName == null)
			{
				token = new SPDocumentFullProcessingJob.SPDocTablePageToken("AllDocs");
			}
			StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
			Table table = SPDocumentFullProcessingJob.s_schemaCache.GetSchemaForVersion(database.SchemaVersion).Tables[token.TableName];
			Index index = null;
			if (invariantCultureIgnoreCase.Equals(token.TableName, "AllDocVersions"))
			{
				index = table.Indicies["AllDocVersions_PK"];
			}
			else
			{
				index = table.Indicies["AllDocs_ParentId"];
			}
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SnapReadOnlyIntentForSPDocumentFullProcessingJob) && this.GuaranteeReadOnly;
			List<SPSqlRowset> list = null;
			try
			{
				using (SPSqlCommand spsqlCommand = this.CreateFilterQuery(database, table.Name, token.Values))
				{
					list = (flag ? database.ReadOnlyIntentSqlSession.ExecuteReaderWithValues(spsqlCommand, CommandBehavior.SequentialAccess) : database.SqlSession.ExecuteReaderWithValues(spsqlCommand, CommandBehavior.SequentialAccess));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24512130U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "We hit a sql exception while gathering next batch. ReadOnlyIntent {0} and Exception {1}", new object[] { flag, ex });
				throw ex;
			}
			if (list[0].RowCount != 0)
			{
				if (invariantCultureIgnoreCase.Equals(token.TableName, "AllDocVersions"))
				{
					this.ProcessADVStreams(database, index, list[0], ref scannedFileCount);
				}
				else
				{
					this.ProcessADStreams(database, index, list[0], ref scannedFileCount);
				}
				token = new SPDocumentFullProcessingJob.SPDocTablePageToken(token.TableName, list[0].GetRow(list[0].RowCount - 1));
				hasMoreWork = true;
				return;
			}
			if (invariantCultureIgnoreCase.Equals(token.TableName, "AllDocs"))
			{
				token = new SPDocumentFullProcessingJob.SPDocTablePageToken("AllDocVersions");
				hasMoreWork = true;
				return;
			}
			token = new SPDocumentFullProcessingJob.SPDocTablePageToken("AllDocs");
			hasMoreWork = false;
			ULS.SendTraceTag(4257680U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[{0}] Up to date on all documents in {1}", new object[]
			{
				base.GetType().FullName,
				database.Name
			});
		}

		// Token: 0x06004A10 RID: 18960 RVA: 0x00242F1C File Offset: 0x0024111C
		private void ProcessADVStreams(SPContentDatabase database, Index idx, SPSqlRowset rows, ref int scannedFileCount)
		{
			StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
			if (!invariantCultureIgnoreCase.Equals(idx.Name, "AllDocVersions_PK") || !invariantCultureIgnoreCase.Equals(idx.Columns[0].Name, "SiteId") || !invariantCultureIgnoreCase.Equals(idx.Columns[1].Name, "Id") || !invariantCultureIgnoreCase.Equals(idx.Columns[2].Name, "UIVersion"))
			{
				throw new NotSupportedException();
			}
			for (int i = 0; i < rows.RowCount; i++)
			{
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				int num = -1;
				try
				{
					object[] row = rows.GetRow(i);
					guid = (Guid)row[0];
					guid2 = (Guid)row[1];
					num = (int)row[2];
					string text = "/" + (string)row[3];
					SPFileSlim spfileSlim = new SPFileSlim(database.Name, guid, guid2, text, (SPFileLevel)0, num);
					scannedFileCount++;
					this.Process(spfileSlim, database);
				}
				catch (Exception ex)
				{
					this.OnError(database, guid, guid2, num, ex);
				}
			}
		}

		// Token: 0x06004A11 RID: 18961 RVA: 0x00243050 File Offset: 0x00241250
		private void ProcessADStreams(SPContentDatabase database, Index idx, SPSqlRowset rows, ref int scannedFileCount)
		{
			StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
			if (!invariantCultureIgnoreCase.Equals(idx.Name, "AllDocs_ParentId") || !invariantCultureIgnoreCase.Equals(idx.Columns[0].Name, "SiteId") || !invariantCultureIgnoreCase.Equals(idx.Columns[1].Name, "DeleteTransactionId") || !invariantCultureIgnoreCase.Equals(idx.Columns[2].Name, "ParentId") || !invariantCultureIgnoreCase.Equals(idx.Columns[3].Name, "Id") || !invariantCultureIgnoreCase.Equals(idx.Columns[4].Name, "Level"))
			{
				throw new NotSupportedException();
			}
			for (int i = 0; i < rows.RowCount; i++)
			{
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				byte b = 0;
				try
				{
					object[] row = rows.GetRow(i);
					guid = (Guid)row[0];
					guid2 = (Guid)row[3];
					b = (byte)row[4];
					string text = "/" + (string)row[5];
					SPFileSlim spfileSlim = new SPFileSlim(database.Name, guid, guid2, text, (SPFileLevel)b, 0);
					scannedFileCount++;
					this.Process(spfileSlim, database);
				}
				catch (Exception ex)
				{
					this.OnError(database, guid, guid2, (SPFileLevel)b, ex);
				}
			}
		}

		// Token: 0x04002E14 RID: 11796
		private static SPContentDatabaseSchemaCache s_schemaCache = new SPContentDatabaseSchemaCache();

		// Token: 0x04002E15 RID: 11797
		[Persisted]
		private string m_uniqueTokenName;

		// Token: 0x04002E16 RID: 11798
		private string m_lastFullScanCompletionTimeTokenName;

		// Token: 0x0200076C RID: 1900
		[Serializable]
		private class SPDocTablePageToken
		{
			// Token: 0x1700143D RID: 5181
			// (get) Token: 0x06004A13 RID: 18963 RVA: 0x002431D0 File Offset: 0x002413D0
			public string TableName
			{
				get
				{
					return this.m_tblName;
				}
			}

			// Token: 0x1700143E RID: 5182
			// (get) Token: 0x06004A14 RID: 18964 RVA: 0x002431D8 File Offset: 0x002413D8
			public IList<object> Values
			{
				get
				{
					return this.m_values;
				}
			}

			// Token: 0x06004A15 RID: 18965 RVA: 0x002431E0 File Offset: 0x002413E0
			private SPDocTablePageToken()
			{
			}

			// Token: 0x06004A16 RID: 18966 RVA: 0x002431F3 File Offset: 0x002413F3
			public SPDocTablePageToken(string tableName)
			{
				this.m_tblName = tableName;
			}

			// Token: 0x06004A17 RID: 18967 RVA: 0x0024320D File Offset: 0x0024140D
			public SPDocTablePageToken(string tableName, object[] cols)
			{
				this.m_tblName = tableName;
				this.m_values.AddRange(cols);
			}

			// Token: 0x06004A18 RID: 18968 RVA: 0x00243234 File Offset: 0x00241434
			public static SPDocumentFullProcessingJob.SPDocTablePageToken Parse(string str)
			{
				if (str == null)
				{
					return new SPDocumentFullProcessingJob.SPDocTablePageToken();
				}
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				SPDocumentFullProcessingJob.SPDocTablePageToken spdocTablePageToken;
				using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(str)))
				{
					memoryStream.Position = 0L;
					spdocTablePageToken = (SPDocumentFullProcessingJob.SPDocTablePageToken)binaryFormatter.Deserialize(memoryStream);
				}
				return spdocTablePageToken;
			}

			// Token: 0x06004A19 RID: 18969 RVA: 0x00243290 File Offset: 0x00241490
			public string ToProgressString(SPContentDatabase db)
			{
				if (this.TableName == null)
				{
					return string.Format(CultureInfo.InvariantCulture, "[CorrelationId={0}][DB={1}]STARTING", new object[]
					{
						ULS.CorrelationGetVisibleID(),
						db.Name
					});
				}
				StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
				Table table = null;
				if (!SPDocumentFullProcessingJob.s_schemaCache.GetSchemaForVersion(db.SchemaVersion).Tables.TryGetValue(this.TableName, out table))
				{
					throw new NotSupportedException();
				}
				Index index;
				if (invariantCultureIgnoreCase.Equals(this.TableName, "AllDocVersions"))
				{
					index = table.Indicies["AllDocVersions_PK"];
				}
				else
				{
					index = table.Indicies["AllDocs_ParentId"];
				}
				string text = string.Empty;
				if (this.m_values.Count > 0)
				{
					if (this.m_values.Count < index.Columns.Count)
					{
						throw new ArgumentOutOfRangeException(index.Name);
					}
					for (int i = 0; i < index.Columns.Count; i++)
					{
						text += string.Format(CultureInfo.InvariantCulture, "({0} = {1})", new object[]
						{
							index.Columns[i].Name,
							this.m_values[i].ToString()
						});
					}
				}
				return string.Format(CultureInfo.InvariantCulture, "[CorrelationId={0}][DB={4}][Table={1}][Index={2}][Cols={3}]", new object[]
				{
					ULS.CorrelationGetVisibleID(),
					table.Name,
					index.Name,
					text,
					db.Name
				});
			}

			// Token: 0x06004A1A RID: 18970 RVA: 0x00243430 File Offset: 0x00241630
			public override string ToString()
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				string text;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					binaryFormatter.Serialize(memoryStream, this);
					text = Convert.ToBase64String(memoryStream.ToArray());
				}
				return text;
			}

			// Token: 0x04002E17 RID: 11799
			private string m_tblName;

			// Token: 0x04002E18 RID: 11800
			private List<object> m_values = new List<object>();
		}
	}
}
