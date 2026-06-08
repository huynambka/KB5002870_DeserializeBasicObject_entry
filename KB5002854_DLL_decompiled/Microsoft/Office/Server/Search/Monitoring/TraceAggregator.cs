using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal abstract class TraceAggregator<TParser, TBuffer> : ITraceAggregator where TParser : TraceEventParser where TBuffer : DataBuffer, new()
{
	protected delegate void BuffersDelegate(Dictionary<Guid, TBuffer> activeBuffers);

	private TParser parser;

	private Dictionary<Guid, TBuffer> activeBuffers;

	private List<TBuffer> readyBuffers;

	private object bufferLock = new object();

	private DateTime activeBuffersMinuteTimestamp = DateTime.MinValue;

	public TraceAggregator()
	{
		readyBuffers = new List<TBuffer>();
		activeBuffers = new Dictionary<Guid, TBuffer>();
	}

	public void SetEventParser(TraceEventParser parser)
	{
		if (parser == null)
		{
			throw new ArgumentNullException("parser");
		}
		TParser val = (TParser)(object)((parser is TParser) ? parser : null);
		if (val == null)
		{
			throw new ArgumentException("parser");
		}
		this.parser = val;
		AttachParserEventHandlers(this.parser);
	}

	protected TBuffer PopNextReadyBuffer()
	{
		TBuffer result = null;
		lock (bufferLock)
		{
			LokEnsureFreshActiveBuffers();
			if (readyBuffers.Count > 0)
			{
				result = readyBuffers[0];
				readyBuffers.RemoveAt(0);
			}
		}
		return result;
	}

	protected void PushBackReadyBuffer(TBuffer buffer)
	{
		lock (bufferLock)
		{
			readyBuffers.Add(buffer);
		}
	}

	public abstract void ProvisionSchema(ILoggingProvider persist);

	public abstract void Flush(ILoggingProvider persist);

	public virtual void UpdateSettings(ILoggingProvider persist)
	{
	}

	protected void AccessActiveBuffers(BuffersDelegate bufferDelegate)
	{
		lock (bufferLock)
		{
			LokEnsureFreshActiveBuffers();
			bufferDelegate(activeBuffers);
		}
	}

	protected void AccessActiveBuffersNoRefresh(BuffersDelegate bufferDelegate)
	{
		lock (bufferLock)
		{
			bufferDelegate(activeBuffers);
		}
	}

	protected abstract void AttachParserEventHandlers(TParser parser);

	protected void CreateIndex(ILoggingProvider loggingProvider, string tableName, IList<LoggingTableIndex> loggingIndexes)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (tableName == null)
		{
			throw new ArgumentNullException("tableName");
		}
		if (loggingIndexes == null)
		{
			throw new ArgumentNullException("loggingIndexes");
		}
		foreach (LoggingTableIndex loggingIndex in loggingIndexes)
		{
			string indexName = loggingIndex.IndexName;
			IList<SPColumnDefinition> indexColumns = loggingIndex.IndexColumns;
			if (indexName == null || indexColumns == null || indexColumns.Count == 0)
			{
				ULS.SendTraceTag(906383u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not create index for {0}.", tableName);
			}
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "dbo.prc_EnsureIndexHelper";
			sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 128)).Value = tableName;
			sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPColumnDefinition item in indexColumns)
			{
				SPColumnDefinition current2 = item;
				stringBuilder.Append(((SPColumnDefinition)(ref current2)).Name);
				stringBuilder.Append(" ASC,");
			}
			sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3000)).Value = stringBuilder.ToString();
			ULS.SendTraceTag(906384u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating Index for Usage DB with name ({0}) columns ({1}) table {2}.", indexName, stringBuilder.ToString(), tableName);
			try
			{
				loggingProvider.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(906385u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Create Index failed with {0}.", ex.Message);
			}
		}
	}

	private void LokEnsureFreshActiveBuffers()
	{
		DateTime utcNow = DateTime.UtcNow;
		if (!(activeBuffersMinuteTimestamp == DateTime.MinValue) && (activeBuffersMinuteTimestamp.Minute != utcNow.Minute || activeBuffersMinuteTimestamp.Subtract(utcNow).Minutes != 0))
		{
			MoveActiveBuffersToReadyBuffers();
		}
		else
		{
			MoveActiveBuffersToReadyBufferIfBigBuffersPresent();
		}
		activeBuffersMinuteTimestamp = utcNow;
	}

	protected virtual void MoveActiveBuffersToReadyBuffers()
	{
		foreach (TBuffer value in activeBuffers.Values)
		{
			readyBuffers.Add(value);
		}
		activeBuffers.Clear();
	}

	private void MoveActiveBuffersToReadyBufferIfBigBuffersPresent()
	{
		bool flag = false;
		foreach (TBuffer value in activeBuffers.Values)
		{
			TBuffer current = value;
			if (current.IsSizeGreaterThanThreshold)
			{
				flag = true;
			}
		}
		if (flag)
		{
			MoveActiveBuffersToReadyBuffers();
		}
	}
}
