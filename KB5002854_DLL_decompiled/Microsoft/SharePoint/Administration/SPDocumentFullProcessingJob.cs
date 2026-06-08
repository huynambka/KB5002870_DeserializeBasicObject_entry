using System;
using System.Collections.Generic;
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

namespace Microsoft.SharePoint.Administration;

[Guid("cf0b9306-e8c0-40d2-ad1e-faf3767d0a91")]
internal abstract class SPDocumentFullProcessingJob : SPContentDatabaseJobDefinition
{
	[Serializable]
	private class SPDocTablePageToken
	{
		private string m_tblName;

		private List<object> m_values = new List<object>();

		public string TableName => m_tblName;

		public IList<object> Values => m_values;

		private SPDocTablePageToken()
		{
		}

		public SPDocTablePageToken(string tableName)
		{
			m_tblName = tableName;
		}

		public SPDocTablePageToken(string tableName, object[] cols)
		{
			m_tblName = tableName;
			m_values.AddRange(cols);
		}

		public static SPDocTablePageToken Parse(string str)
		{
			if (str == null)
			{
				return new SPDocTablePageToken();
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(str));
			memoryStream.Position = 0L;
			return (SPDocTablePageToken)binaryFormatter.Deserialize(memoryStream);
		}

		public string ToProgressString(SPContentDatabase db)
		{
			if (TableName == null)
			{
				return string.Format(CultureInfo.InvariantCulture, "[CorrelationId={0}][DB={1}]STARTING", new object[2]
				{
					ULS.CorrelationGetVisibleID(),
					db.Name
				});
			}
			StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
			Table value = null;
			if (!s_schemaCache.GetSchemaForVersion(db.SchemaVersion).Tables.TryGetValue(TableName, out value))
			{
				throw new NotSupportedException();
			}
			Index index = null;
			index = ((!invariantCultureIgnoreCase.Equals(TableName, "AllDocVersions")) ? value.Indicies["AllDocs_ParentId"] : value.Indicies["AllDocVersions_PK"]);
			string text = string.Empty;
			if (m_values.Count > 0)
			{
				if (m_values.Count < index.Columns.Count)
				{
					throw new ArgumentOutOfRangeException(index.Name);
				}
				for (int i = 0; i < index.Columns.Count; i++)
				{
					text += string.Format(CultureInfo.InvariantCulture, "({0} = {1})", new object[2]
					{
						index.Columns[i].Name,
						m_values[i].ToString()
					});
				}
			}
			return string.Format(CultureInfo.InvariantCulture, "[CorrelationId={0}][DB={4}][Table={1}][Index={2}][Cols={3}]", ULS.CorrelationGetVisibleID(), value.Name, index.Name, text, db.Name);
		}

		public override string ToString()
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, this);
			return Convert.ToBase64String(memoryStream.ToArray());
		}
	}

	private static SPContentDatabaseSchemaCache s_schemaCache = new SPContentDatabaseSchemaCache();

	[Persisted]
	private string m_uniqueTokenName;

	private string m_lastFullScanCompletionTimeTokenName;

	public sealed override bool EnableBackup => true;

	public override string DisplayName => null;

	protected virtual bool GuaranteeReadOnly => false;

	private string LastFullScanCompletionTimeTokenName
	{
		get
		{
			if (string.IsNullOrEmpty(m_lastFullScanCompletionTimeTokenName))
			{
				m_lastFullScanCompletionTimeTokenName = GetType().Name + "_LastFullScanCompletionTime";
			}
			return m_lastFullScanCompletionTimeTokenName;
		}
	}

	protected SPDocumentFullProcessingJob()
	{
	}

	protected SPDocumentFullProcessingJob(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
		m_uniqueTokenName = GetType().Name + "_Token";
		m_lastFullScanCompletionTimeTokenName = LastFullScanCompletionTimeTokenName;
	}

	protected abstract void Process(SPFileSlim doc, SPContentDatabase database);

	protected abstract SPSqlCommand CreateFilterQuery(SPContentDatabase database, string tableName, IList<object> nextValues);

	internal abstract void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex);

	internal abstract void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex);

	private bool CanExecute(SPContentDatabase db, SPJobState jobState)
	{
		if (SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) && db.SupportsDocProcessTimerJobStorProcs && db.SupportsDocProcessTimerJobTVFs)
		{
			return !jobState.ShouldStop;
		}
		return false;
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!CanExecute(db, jobState))
		{
			return;
		}
		SPDocTablePageToken token = null;
		int scannedFileCount = 0;
		DateTime now = DateTime.Now;
		try
		{
			token = SPDocTablePageToken.Parse(db.GetDatabaseInformation(m_uniqueTokenName));
			DateTime dateTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
			bool hasMoreWork;
			do
			{
				hasMoreWork = false;
				ProcessNextBatch(db, ref token, out hasMoreWork, ref scannedFileCount);
			}
			while (DateTime.Now < dateTime && hasMoreWork && CanExecute(db, jobState));
			db.SetDatabaseInformation(m_uniqueTokenName, token.ToString());
			if (!hasMoreWork || SPFarm.CheckFlag((ServerDebugFlags)25027))
			{
				string databaseInformation = db.GetDatabaseInformation(LastFullScanCompletionTimeTokenName);
				DateTime dateTime2 = DateTime.UtcNow;
				if (!string.IsNullOrEmpty(databaseInformation))
				{
					dateTime2 = DateTime.Parse(databaseInformation, CultureInfo.InvariantCulture);
				}
				if (!hasMoreWork)
				{
					db.SetDatabaseInformation(LastFullScanCompletionTimeTokenName, DateTime.UtcNow.ToString("u", CultureInfo.InvariantCulture));
				}
				ULS.SendTraceTag(7608408u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[Type={0}] [Database={1}] [HoursSinceLastFullScanCompleted={2}] [HasMoreWork={3}]", GetType().FullName, db.Name, (DateTime.UtcNow - dateTime2.ToUniversalTime()).TotalHours, hasMoreWork);
			}
		}
		finally
		{
			ULS.SendTraceTag(4257678u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[{0}] [ProcessedFileCount={1}] [DurationInSeconds={2}] Progress: {3}", GetType().FullName, scannedFileCount, (DateTime.Now - now).TotalSeconds, token.ToProgressString(db));
		}
	}

	private void ProcessNextBatch(SPContentDatabase database, ref SPDocTablePageToken token, out bool hasMoreWork, ref int scannedFileCount)
	{
		if (token.TableName == null)
		{
			token = new SPDocTablePageToken("AllDocs");
		}
		StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
		Table table = s_schemaCache.GetSchemaForVersion(database.SchemaVersion).Tables[token.TableName];
		Index index = null;
		index = ((!invariantCultureIgnoreCase.Equals(token.TableName, "AllDocVersions")) ? table.Indicies["AllDocs_ParentId"] : table.Indicies["AllDocVersions_PK"]);
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SnapReadOnlyIntentForSPDocumentFullProcessingJob) && GuaranteeReadOnly;
		List<SPSqlRowset> list = null;
		try
		{
			using SPSqlCommand sPSqlCommand = CreateFilterQuery(database, table.Name, token.Values);
			list = (flag ? database.ReadOnlyIntentSqlSession.ExecuteReaderWithValues(sPSqlCommand) : database.SqlSession.ExecuteReaderWithValues(sPSqlCommand));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24512130u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "We hit a sql exception while gathering next batch. ReadOnlyIntent {0} and Exception {1}", flag, ex);
			throw ex;
		}
		if (list[0].RowCount == 0)
		{
			if (invariantCultureIgnoreCase.Equals(token.TableName, "AllDocs"))
			{
				token = new SPDocTablePageToken("AllDocVersions");
				hasMoreWork = true;
				return;
			}
			token = new SPDocTablePageToken("AllDocs");
			hasMoreWork = false;
			ULS.SendTraceTag(4257680u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[{0}] Up to date on all documents in {1}", GetType().FullName, database.Name);
		}
		else
		{
			if (invariantCultureIgnoreCase.Equals(token.TableName, "AllDocVersions"))
			{
				ProcessADVStreams(database, index, list[0], ref scannedFileCount);
			}
			else
			{
				ProcessADStreams(database, index, list[0], ref scannedFileCount);
			}
			token = new SPDocTablePageToken(token.TableName, list[0].GetRow(list[0].RowCount - 1));
			hasMoreWork = true;
		}
	}

	private void ProcessADVStreams(SPContentDatabase database, Index idx, SPSqlRowset rows, ref int scannedFileCount)
	{
		StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
		if (!invariantCultureIgnoreCase.Equals(idx.Name, "AllDocVersions_PK") || !invariantCultureIgnoreCase.Equals(idx.Columns[0].Name, "SiteId") || !invariantCultureIgnoreCase.Equals(idx.Columns[1].Name, "Id") || !invariantCultureIgnoreCase.Equals(idx.Columns[2].Name, "UIVersion"))
		{
			throw new NotSupportedException();
		}
		for (int i = 0; i < rows.RowCount; i++)
		{
			Guid siteId = Guid.Empty;
			Guid docId = Guid.Empty;
			int histVersion = -1;
			string text = null;
			try
			{
				object[] row = rows.GetRow(i);
				siteId = (Guid)row[0];
				docId = (Guid)row[1];
				histVersion = (int)row[2];
				text = "/" + (string)row[3];
				SPFileSlim doc = new SPFileSlim(database.Name, siteId, docId, text, (SPFileLevel)0, histVersion);
				scannedFileCount++;
				Process(doc, database);
			}
			catch (Exception ex)
			{
				OnError(database, siteId, docId, histVersion, ex);
			}
		}
	}

	private void ProcessADStreams(SPContentDatabase database, Index idx, SPSqlRowset rows, ref int scannedFileCount)
	{
		StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
		if (!invariantCultureIgnoreCase.Equals(idx.Name, "AllDocs_ParentId") || !invariantCultureIgnoreCase.Equals(idx.Columns[0].Name, "SiteId") || !invariantCultureIgnoreCase.Equals(idx.Columns[1].Name, "DeleteTransactionId") || !invariantCultureIgnoreCase.Equals(idx.Columns[2].Name, "ParentId") || !invariantCultureIgnoreCase.Equals(idx.Columns[3].Name, "Id") || !invariantCultureIgnoreCase.Equals(idx.Columns[4].Name, "Level"))
		{
			throw new NotSupportedException();
		}
		for (int i = 0; i < rows.RowCount; i++)
		{
			Guid siteId = Guid.Empty;
			Guid docId = Guid.Empty;
			byte level = 0;
			string text = null;
			try
			{
				object[] row = rows.GetRow(i);
				siteId = (Guid)row[0];
				docId = (Guid)row[3];
				level = (byte)row[4];
				text = "/" + (string)row[5];
				SPFileSlim doc = new SPFileSlim(database.Name, siteId, docId, text, (SPFileLevel)level, 0);
				scannedFileCount++;
				Process(doc, database);
			}
			catch (Exception ex)
			{
				OnError(database, siteId, docId, (SPFileLevel)level, ex);
			}
		}
	}
}
