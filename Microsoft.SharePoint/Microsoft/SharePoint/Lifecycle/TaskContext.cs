using System;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006D6 RID: 1750
	internal class TaskContext : IDisposable
	{
		// Token: 0x0600447E RID: 17534 RVA: 0x0021BDED File Offset: 0x00219FED
		public TaskContext(Task t, SPContentDatabase contentDatabase)
			: this(t, contentDatabase.SqlSession)
		{
			this.ContentDatabase = contentDatabase;
		}

		// Token: 0x0600447F RID: 17535 RVA: 0x0021BE04 File Offset: 0x0021A004
		public TaskContext(Task t, SqlSession session)
		{
			ULS.ShipAssertTag(349637U, ULSCat.msoulscat_WSS_AppDeployment, TaskContext.currentContext == null);
			ULS.ShipAssertTag(349638U, ULSCat.msoulscat_WSS_AppDeployment, t != null);
			ULS.ShipAssertTag(1434143U, ULSCat.msoulscat_WSS_AppDeployment, session != null);
			this.task = t;
			this.threadId = Thread.CurrentThread.ManagedThreadId;
			this.session = session;
			ULS.ShipAssertTag(349639U, ULSCat.msoulscat_WSS_AppDeployment, TaskContext.currentContext == null);
			TaskContext.currentContext = this;
			ULS.SendTraceTag(349640U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Setting Task context: Thread id={0} Task Id={1} Job Id={2} ", new object[] { this.threadId, this.TaskId, this.JobId });
		}

		// Token: 0x06004480 RID: 17536 RVA: 0x0021BEDD File Offset: 0x0021A0DD
		public void Dispose()
		{
			TaskContext.currentContext = null;
			this.isDisposed = true;
		}

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x06004481 RID: 17537 RVA: 0x0021BEEC File Offset: 0x0021A0EC
		public static TaskContext Current
		{
			get
			{
				return TaskContext.currentContext;
			}
		}

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x06004482 RID: 17538 RVA: 0x0021BEF3 File Offset: 0x0021A0F3
		public Guid TaskId
		{
			get
			{
				this.ValidateContext();
				return this.task.DatabaseTaskId;
			}
		}

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x06004483 RID: 17539 RVA: 0x0021BF06 File Offset: 0x0021A106
		public Guid JobId
		{
			get
			{
				this.ValidateContext();
				return this.task.JobId;
			}
		}

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x06004484 RID: 17540 RVA: 0x0021BF19 File Offset: 0x0021A119
		public SqlSession Session
		{
			get
			{
				return this.session;
			}
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x06004485 RID: 17541 RVA: 0x0021BF21 File Offset: 0x0021A121
		// (set) Token: 0x06004486 RID: 17542 RVA: 0x0021BF29 File Offset: 0x0021A129
		public SPContentDatabase ContentDatabase { get; private set; }

		// Token: 0x06004487 RID: 17543 RVA: 0x0021BF34 File Offset: 0x0021A134
		private void ValidateContext()
		{
			ULS.ShipAssertTag(349641U, ULSCat.msoulscat_WSS_AppDeployment, TaskContext.currentContext != null);
			ULS.ShipAssertTag(349642U, ULSCat.msoulscat_WSS_AppDeployment, !this.isDisposed);
			ULS.ShipAssertTag(349643U, ULSCat.msoulscat_WSS_AppDeployment, this.threadId == Thread.CurrentThread.ManagedThreadId);
		}

		// Token: 0x06004488 RID: 17544 RVA: 0x0021BF94 File Offset: 0x0021A194
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "( TaskId = '{0}',", new object[] { this.TaskId }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "JobId = '{0}' )", new object[] { this.JobId }));
			return stringBuilder.ToString();
		}

		// Token: 0x04002B7B RID: 11131
		[ThreadStatic]
		private static TaskContext currentContext;

		// Token: 0x04002B7C RID: 11132
		private Task task;

		// Token: 0x04002B7D RID: 11133
		private bool isDisposed;

		// Token: 0x04002B7E RID: 11134
		private int threadId;

		// Token: 0x04002B7F RID: 11135
		private SqlSession session;
	}
}
