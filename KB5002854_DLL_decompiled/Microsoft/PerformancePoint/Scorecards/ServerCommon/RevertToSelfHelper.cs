using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public sealed class RevertToSelfHelper : IDisposable
{
	internal const int ERROR_NO_TOKEN = 1008;

	internal const int TOKEN_IMPERSONATE = 4;

	private IntPtr m_hPriorThreadToken = IntPtr.Zero;

	private bool m_fIsDisposed;

	private bool didRevert;

	public RevertToSelfHelper(bool revert)
	{
		Initialize(revert);
	}

	private void Initialize(bool revert)
	{
		didRevert = revert;
		if (!revert)
		{
			return;
		}
		IntPtr currentThread = NativeMethods.GetCurrentThread();
		if (NativeMethods.OpenThreadToken(currentThread, 4, OpenAsSelf: true, out m_hPriorThreadToken))
		{
			if (!NativeMethods.RevertToSelf())
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				NativeMethods.CloseHandle(m_hPriorThreadToken);
				m_hPriorThreadToken = IntPtr.Zero;
				throw new Win32Exception(lastWin32Error);
			}
		}
		else
		{
			int lastWin32Error2 = Marshal.GetLastWin32Error();
			if (lastWin32Error2 != 1008)
			{
				throw new Win32Exception(lastWin32Error2);
			}
		}
	}

	~RevertToSelfHelper()
	{
		if (didRevert && (!m_fIsDisposed && IntPtr.Zero != m_hPriorThreadToken))
		{
			NativeMethods.CloseHandle(m_hPriorThreadToken);
			m_hPriorThreadToken = IntPtr.Zero;
		}
	}

	public void Dispose()
	{
		if (!didRevert || m_fIsDisposed)
		{
			return;
		}
		m_fIsDisposed = true;
		GC.SuppressFinalize(this);
		if (!NativeMethods.RevertToSelf())
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			NativeMethods.CloseHandle(m_hPriorThreadToken);
			m_hPriorThreadToken = IntPtr.Zero;
			throw new Win32Exception(lastWin32Error);
		}
		if (m_hPriorThreadToken != IntPtr.Zero)
		{
			if (!NativeMethods.SetThreadToken(IntPtr.Zero, m_hPriorThreadToken))
			{
				int lastWin32Error2 = Marshal.GetLastWin32Error();
				NativeMethods.CloseHandle(m_hPriorThreadToken);
				m_hPriorThreadToken = IntPtr.Zero;
				throw new Win32Exception(lastWin32Error2);
			}
			NativeMethods.CloseHandle(m_hPriorThreadToken);
			m_hPriorThreadToken = IntPtr.Zero;
		}
	}
}
