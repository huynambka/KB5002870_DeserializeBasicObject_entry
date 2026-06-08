using System.ComponentModel;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class SecurityContext
{
	public SecurityHandle Handle;

	public long TimeStamp;

	public SecurityContextMode SecurityContextMode { get; private set; }

	public SecurityContext(SecurityContextMode securityContextMode)
	{
		Handle.Reset();
		SecurityContextMode = securityContextMode;
	}

	~SecurityContext()
	{
		try
		{
			Close();
		}
		catch (Win32Exception)
		{
		}
	}

	internal void Close()
	{
		if (Handle.Initialized)
		{
			int num = UnsafeNclNativeMethods.NativeNTSSPI.DeleteSecurityContext(ref Handle);
			if (num != 0)
			{
				throw new Win32Exception(num);
			}
			Handle.Reset();
		}
	}
}
