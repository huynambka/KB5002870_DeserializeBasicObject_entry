using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200091F RID: 2335
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPJobHistoryEnumerator : IEnumerator<SPJobHistory>, IDisposable, IEnumerator
	{
		// Token: 0x060060F6 RID: 24822 RVA: 0x002DD5A4 File Offset: 0x002DB7A4
		internal SPJobHistoryEnumerator(SPFarm farm, SPJobHistoryEnumerator.HistoryScope scope, Guid scopeId)
			: this(farm, scope, scopeId, 100U)
		{
		}

		// Token: 0x060060F7 RID: 24823 RVA: 0x002DD5B1 File Offset: 0x002DB7B1
		internal SPJobHistoryEnumerator(SPFarm farm, SPJobHistoryEnumerator.HistoryScope scope, Guid scopeId, string dbName)
			: this(farm, scope, scopeId)
		{
			this.m_databasename = dbName;
		}

		// Token: 0x060060F8 RID: 24824 RVA: 0x002DD5C4 File Offset: 0x002DB7C4
		internal SPJobHistoryEnumerator(SPFarm farm, SPJobHistoryEnumerator.HistoryScope scope, Guid scopeId, uint rowsPerFetch)
			: this(farm, scope, scopeId, -1L, -1L, rowsPerFetch)
		{
		}

		// Token: 0x060060F9 RID: 24825 RVA: 0x002DD5D5 File Offset: 0x002DB7D5
		internal SPJobHistoryEnumerator(SPFarm farm, SPRunningJobStatus jobStatus, long startMinId, long startMaxId, uint rowsPerFetch)
			: this(farm, SPJobHistoryEnumerator.HistoryScope.Farm, farm.Id, startMinId, startMaxId, rowsPerFetch)
		{
			this.m_jobStatus = new SPRunningJobStatus?(jobStatus);
		}

		// Token: 0x060060FA RID: 24826 RVA: 0x002DD5F8 File Offset: 0x002DB7F8
		internal SPJobHistoryEnumerator(SPFarm farm, SPJobHistoryEnumerator.HistoryScope scope, Guid scopeId, long startMinId, long startMaxId, uint rowsPerFetch)
		{
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			if (rowsPerFetch == 0U)
			{
				throw new ArgumentOutOfRangeException("rowsPerFetch");
			}
			this.m_farm = farm;
			this.m_scope = scope;
			this.m_scopeId = scopeId;
			this.m_startMaxId = startMaxId;
			this.m_startMinId = startMinId;
			this.m_rowsPerFetch = rowsPerFetch;
		}

		// Token: 0x17001B58 RID: 7000
		// (get) Token: 0x060060FB RID: 24827 RVA: 0x002DD672 File Offset: 0x002DB872
		SPJobHistory IEnumerator<SPJobHistory>.Current
		{
			get
			{
				return this.m_queue.Peek();
			}
		}

		// Token: 0x17001B59 RID: 7001
		// (get) Token: 0x060060FC RID: 24828 RVA: 0x002DD67F File Offset: 0x002DB87F
		object IEnumerator.Current
		{
			get
			{
				return this.m_queue.Peek();
			}
		}

		// Token: 0x060060FD RID: 24829 RVA: 0x002DD68C File Offset: 0x002DB88C
		bool IEnumerator.MoveNext()
		{
			if (this.m_queue.Count > 1)
			{
				this.m_queue.Dequeue();
				return true;
			}
			long num = this.m_startMaxId;
			if (this.m_queue.Count == 1)
			{
				num = this.m_queue.Dequeue().HistoryId - 1L;
				if (num <= 0L)
				{
					return false;
				}
			}
			this.FillQueue(num);
			return this.m_queue.Count > 0;
		}

		// Token: 0x060060FE RID: 24830 RVA: 0x002DD6FA File Offset: 0x002DB8FA
		void IEnumerator.Reset()
		{
			this.m_queue.Clear();
		}

		// Token: 0x060060FF RID: 24831 RVA: 0x002DD707 File Offset: 0x002DB907
		void IDisposable.Dispose()
		{
		}

		// Token: 0x06006100 RID: 24832 RVA: 0x002DD709 File Offset: 0x002DB909
		internal static SPJobHistoryEnumerator.HistoryScope GetHistoryScope(SPPersistedObject parent)
		{
			if (parent is SPFarm)
			{
				return SPJobHistoryEnumerator.HistoryScope.Farm;
			}
			if (parent is SPService)
			{
				return SPJobHistoryEnumerator.HistoryScope.Service;
			}
			if (parent is SPServer)
			{
				return SPJobHistoryEnumerator.HistoryScope.Server;
			}
			if (parent is SPWebApplication)
			{
				return SPJobHistoryEnumerator.HistoryScope.WebApplication;
			}
			if (parent is SPJobDefinition)
			{
				return SPJobHistoryEnumerator.HistoryScope.Job;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06006101 RID: 24833 RVA: 0x002DD744 File Offset: 0x002DB944
		private void FillQueue(long maximumId)
		{
			Guid? guid = ((this.m_scope == SPJobHistoryEnumerator.HistoryScope.Service) ? new Guid?(this.m_scopeId) : null);
			Guid? guid2 = ((this.m_scope == SPJobHistoryEnumerator.HistoryScope.WebApplication) ? new Guid?(this.m_scopeId) : null);
			Guid? guid3 = ((this.m_scope == SPJobHistoryEnumerator.HistoryScope.Server) ? new Guid?(this.m_scopeId) : null);
			Guid? guid4 = ((this.m_scope == SPJobHistoryEnumerator.HistoryScope.Job) ? new Guid?(this.m_scopeId) : null);
			SPRunningJobStatus? jobStatus = this.m_jobStatus;
			int? num = ((jobStatus != null) ? new int?((int)jobStatus.GetValueOrDefault()) : null);
			long? num2 = new long?((maximumId < 0L) ? this.m_startMinId : (-1L));
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_GetTimerJobHistoryEx(guid, guid2, guid3, guid4, num, new long?(maximumId), num2, new int?((int)this.m_rowsPerFetch), (this.m_scope == SPJobHistoryEnumerator.HistoryScope.Job) ? this.m_databasename : null))
			{
				using (SqlDataReader sqlDataReader = this.m_farm.ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						Guid guid5 = (sqlDataReader.IsDBNull(3) ? Guid.Empty : sqlDataReader.GetGuid(3));
						this.m_queue.Enqueue(new SPJobHistory(sqlDataReader.GetInt64(0), sqlDataReader.GetGuid(1), sqlDataReader.GetString(2), guid5, sqlDataReader.GetString(4), sqlDataReader.GetGuid(5), sqlDataReader.GetGuid(6), sqlDataReader.GetString(7), (SPRunningJobStatus)sqlDataReader.GetInt32(8), sqlDataReader.GetDateTime(9), sqlDataReader.GetDateTime(10), sqlDataReader.GetString(11), sqlDataReader.GetString(12)));
					}
				}
			}
		}

		// Token: 0x040039FA RID: 14842
		private Queue<SPJobHistory> m_queue = new Queue<SPJobHistory>();

		// Token: 0x040039FB RID: 14843
		private SPFarm m_farm;

		// Token: 0x040039FC RID: 14844
		private Guid m_scopeId;

		// Token: 0x040039FD RID: 14845
		private SPJobHistoryEnumerator.HistoryScope m_scope;

		// Token: 0x040039FE RID: 14846
		private SPRunningJobStatus? m_jobStatus = null;

		// Token: 0x040039FF RID: 14847
		private long m_startMaxId;

		// Token: 0x04003A00 RID: 14848
		private long m_startMinId;

		// Token: 0x04003A01 RID: 14849
		private uint m_rowsPerFetch;

		// Token: 0x04003A02 RID: 14850
		private string m_databasename;

		// Token: 0x02000920 RID: 2336
		private enum JobHistoryFields
		{
			// Token: 0x04003A04 RID: 14852
			Id,
			// Token: 0x04003A05 RID: 14853
			JobId,
			// Token: 0x04003A06 RID: 14854
			JobTitle,
			// Token: 0x04003A07 RID: 14855
			WebApplicationId,
			// Token: 0x04003A08 RID: 14856
			WebApplicationName,
			// Token: 0x04003A09 RID: 14857
			ServiceId,
			// Token: 0x04003A0A RID: 14858
			ServerId,
			// Token: 0x04003A0B RID: 14859
			ServerName,
			// Token: 0x04003A0C RID: 14860
			Status,
			// Token: 0x04003A0D RID: 14861
			StartTime,
			// Token: 0x04003A0E RID: 14862
			EndTime,
			// Token: 0x04003A0F RID: 14863
			DatabaseName,
			// Token: 0x04003A10 RID: 14864
			ErrorMessage
		}

		// Token: 0x02000921 RID: 2337
		internal enum HistoryScope
		{
			// Token: 0x04003A12 RID: 14866
			Job,
			// Token: 0x04003A13 RID: 14867
			Server,
			// Token: 0x04003A14 RID: 14868
			WebApplication,
			// Token: 0x04003A15 RID: 14869
			Service,
			// Token: 0x04003A16 RID: 14870
			Farm
		}
	}
}
