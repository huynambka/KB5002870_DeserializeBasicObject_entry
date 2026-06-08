using System;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle;

internal class TaskContext : IDisposable
{
	[ThreadStatic]
	private static TaskContext currentContext;

	private Task task;

	private bool isDisposed;

	private int threadId;

	private SqlSession session;

	public static TaskContext Current => currentContext;

	public Guid TaskId
	{
		get
		{
			ValidateContext();
			return task.DatabaseTaskId;
		}
	}

	public Guid JobId
	{
		get
		{
			ValidateContext();
			return task.JobId;
		}
	}

	public SqlSession Session => session;

	public SPContentDatabase ContentDatabase { get; private set; }

	public TaskContext(Task t, SPContentDatabase contentDatabase)
		: this(t, contentDatabase.SqlSession)
	{
		ContentDatabase = contentDatabase;
	}

	public TaskContext(Task t, SqlSession session)
	{
		ULS.ShipAssertTag(349637u, ULSCat.msoulscat_WSS_AppDeployment, currentContext == null);
		ULS.ShipAssertTag(349638u, ULSCat.msoulscat_WSS_AppDeployment, t != null);
		ULS.ShipAssertTag(1434143u, ULSCat.msoulscat_WSS_AppDeployment, session != null);
		task = t;
		threadId = Thread.CurrentThread.ManagedThreadId;
		this.session = session;
		ULS.ShipAssertTag(349639u, ULSCat.msoulscat_WSS_AppDeployment, currentContext == null);
		currentContext = this;
		ULS.SendTraceTag(349640u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Setting Task context: Thread id={0} Task Id={1} Job Id={2} ", threadId, TaskId, JobId);
	}

	public void Dispose()
	{
		currentContext = null;
		isDisposed = true;
	}

	private void ValidateContext()
	{
		ULS.ShipAssertTag(349641u, ULSCat.msoulscat_WSS_AppDeployment, currentContext != null);
		ULS.ShipAssertTag(349642u, ULSCat.msoulscat_WSS_AppDeployment, !isDisposed);
		ULS.ShipAssertTag(349643u, ULSCat.msoulscat_WSS_AppDeployment, threadId == Thread.CurrentThread.ManagedThreadId);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "( TaskId = '{0}',", new object[1] { TaskId }));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "JobId = '{0}' )", new object[1] { JobId }));
		return stringBuilder.ToString();
	}
}
