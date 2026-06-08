using System.Threading;

namespace Microsoft.SharePoint.Administration.Backup;

internal sealed class BackupThread
{
	private SPBackupRestore m_Backup;

	private Thread m_Thread;

	private string m_Function;

	private SPBackupRestoreObject m_Node;

	private int m_Index;

	private BackupThreadPool m_ThreadPool;

	internal string FunctionName => m_Function;

	internal SPBackupRestore BackupRestore => m_Backup;

	internal SPBackupRestoreObject Node => m_Node;

	internal int Index
	{
		get
		{
			return m_Index;
		}
		set
		{
			m_Index = value;
		}
	}

	internal BackupThreadPool ThreadPool
	{
		get
		{
			return m_ThreadPool;
		}
		set
		{
			m_ThreadPool = value;
		}
	}

	public BackupThread(SPBackupRestore backup, SPBackupRestoreObject brObject, string functionName)
	{
		m_Backup = backup;
		m_Node = brObject;
		m_Function = functionName;
	}

	public void Start()
	{
		if (SPBackupRestoreJobDefinition.IsRunningOnCurrentThread)
		{
			SPAdministrationServiceJobDefinition.StartBackupRestoreThread(Run);
			return;
		}
		m_Thread = new Thread(Run);
		m_Thread.Start();
	}

	private void Run()
	{
		if (!BackupRestore.RunFunction(Node, FunctionName))
		{
			ThreadPool.HasFailure = true;
		}
		ThreadPool.Threads[Index] = null;
		ThreadPool = null;
	}
}
