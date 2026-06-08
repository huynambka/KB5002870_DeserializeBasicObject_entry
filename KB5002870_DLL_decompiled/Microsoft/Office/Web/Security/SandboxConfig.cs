using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.Web.Security;

public sealed class SandboxConfig
{
	private SecurityIdentifier[] m_capabilityList;

	private WellKnownCapability m_capabilities;

	private SecurityIdentifier m_enabledUserSid;

	private ulong m_memoryLimitInBytes;

	private ulong m_timeLimitInMsec;

	private SafeWaitHandle m_completionPort;

	private IntPtr m_completionKey;

	private bool m_fEnableAppContainer;

	private bool m_fAppContainerUsesCreateProcess;

	private string m_sandboxName;

	public string SandboxName
	{
		get
		{
			return m_sandboxName;
		}
		set
		{
			m_sandboxName = value;
		}
	}

	public bool AppContainerUsesCreateProcess
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_fAppContainerUsesCreateProcess;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			m_fAppContainerUsesCreateProcess = value;
		}
	}

	public bool EnableAppContainer
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_fEnableAppContainer;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			m_fEnableAppContainer = value;
		}
	}

	public ulong TimeLimitInMsec
	{
		get
		{
			return m_timeLimitInMsec;
		}
		set
		{
			m_timeLimitInMsec = value;
		}
	}

	public ulong MemoryLimitInBytes
	{
		get
		{
			return m_memoryLimitInBytes;
		}
		set
		{
			m_memoryLimitInBytes = value;
		}
	}

	public IntPtr CompletionKey => m_completionKey;

	public SafeWaitHandle CompletionPort => m_completionPort;

	public SecurityIdentifier EnabledUserSid
	{
		get
		{
			return m_enabledUserSid;
		}
		set
		{
			m_enabledUserSid = value;
		}
	}

	public WellKnownCapability WellKnownCapabilities
	{
		get
		{
			return m_capabilities;
		}
		set
		{
			m_capabilities = value;
		}
	}

	public SecurityIdentifier[] CapabilityList
	{
		get
		{
			return m_capabilityList;
		}
		set
		{
			m_capabilityList = value;
		}
	}

	public void SetCompletionPort(SafeWaitHandle port, IntPtr key)
	{
		if (port == null)
		{
			throw new ArgumentNullException();
		}
		m_completionPort = port;
		m_completionKey = key;
	}
}
