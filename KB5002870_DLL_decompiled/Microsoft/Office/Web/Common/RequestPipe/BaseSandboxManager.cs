using System;
using System.Security.Principal;
using Microsoft.Office.Web.Security;

namespace Microsoft.Office.Web.Common.RequestPipe;

public abstract class BaseSandboxManager : IDisposable
{
	private JobCompletionPort _jobCompletionPort = new JobCompletionPort();

	public string UserName { get; protected set; }

	public string UserDomain { get; protected set; }

	public JobCompletionPort JobCompletionPort => _jobCompletionPort;

	protected BaseSandboxManager(LogCategory category)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Sandbox.Log = new SandBoxLog(category);
		string[] array = WindowsIdentity.GetCurrent(ifImpersonating: false).Name.Split('\\');
		UserDomain = ((array.Length > 1) ? array[0] : string.Empty);
		UserName = ((array.Length > 1) ? array[1] : array[0]);
	}

	~BaseSandboxManager()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			_jobCompletionPort.Dispose();
			_jobCompletionPort = null;
		}
	}
}
