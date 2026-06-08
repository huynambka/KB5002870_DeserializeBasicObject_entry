using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public class ConnectionContextHelper : IDisposable
{
	private const string callContextString = "ConnectionContextIsSet";

	private WindowsIdentity windowsIdentity;

	private WindowsImpersonationContext impersonationContext;

	private bool isAsConnection;

	private bool useASEffectiveUser
	{
		get
		{
			if (isAsConnection)
			{
				return AppSettings.GetValueAsBool("UseEffectiveUserName");
			}
			return false;
		}
	}

	public ConnectionContextHelper(ConnectionContext context, ICredentialProvider credentials)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetContext(context, credentials);
	}

	internal ConnectionContextHelper(ConnectionContext context, ICredentialProvider credentials, bool ASConnection)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		isAsConnection = ASConnection;
		SetContext(context, credentials);
	}

	private void SetContext(ConnectionContext connectionContext, ICredentialProvider credentials)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		switch ((int)connectionContext)
		{
		case 1:
			if (!isContextSet())
			{
				if (string.IsNullOrEmpty(credentials.Username))
				{
					ULSEvent.eventPpsSharedAccountMisconfigured.Send();
					BpmException ex3 = new BpmException(ServerCommonResources.GetString("ErrorCode_SharedAccountMisconfigured"), (ErrorCode)23000);
					ex3.EventLogged = true;
					throw ex3;
				}
				try
				{
					windowsIdentity = Logon(credentials);
					impersonationContext = windowsIdentity.Impersonate();
					setContextSetFlag(value: true);
					break;
				}
				catch (Exception ex4)
				{
					ULSEvent.eventPpsUnexpectedError_ds.Send(ServerUtils.CreateStackTraceId(ex4), ex4.ToString());
					BpmException ex5 = new BpmException(ServerCommonResources.GetString("ErrorCode_SharedAccountMisconfigured"), ex4, (ErrorCode)23000);
					ex5.EventLogged = true;
					throw ex5;
				}
			}
			break;
		case 2:
			if (!isContextSet())
			{
				if (string.IsNullOrEmpty(credentials.Username))
				{
					ULSEvent.eventPpsSharedAccountMisconfigured.Send();
					BpmException ex6 = new BpmException(ServerCommonResources.GetString("ErrorCode_DataSourceTargetAppMisconfigured"), (ErrorCode)23000);
					ex6.EventLogged = true;
					throw ex6;
				}
				try
				{
					windowsIdentity = Logon(credentials);
					impersonationContext = windowsIdentity.Impersonate();
					setContextSetFlag(value: true);
					break;
				}
				catch (Exception ex7)
				{
					ULSEvent.eventPpsServiceTargetAppCredentialsFailed_s.Send(ex7.Message);
					BpmException ex8 = new BpmException(ServerCommonResources.GetString("ErrorCode_SharedAccountMisconfigured"), ex7, (ErrorCode)23000);
					ex8.EventLogged = true;
					throw ex8;
				}
			}
			break;
		case 0:
			if (isContextSet())
			{
				break;
			}
			try
			{
				windowsIdentity = SPSecurityContext.GetWindowsIdentity();
			}
			catch (Exception ex)
			{
				throw new BpmException(ServerCommonResources.GetString("ErrorCode_CannotGetWindowsIdentity"), ex, (ErrorCode)23001);
			}
			if (windowsIdentity == null)
			{
				throw new BpmException(ServerCommonResources.GetString("ErrorCode_CannotGetWindowsIdentityForNonWindowsClaim"), (ErrorCode)23002);
			}
			try
			{
				if (!useASEffectiveUser)
				{
					impersonationContext = windowsIdentity.Impersonate();
				}
			}
			catch (Exception ex2)
			{
				throw new BpmException(ServerCommonResources.GetString("ErrorCode_CannotGetWindowsIdentity"), ex2, (ErrorCode)23001);
			}
			setContextSetFlag(value: true);
			break;
		}
	}

	private static WindowsIdentity Logon(ICredentialProvider credentials)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		IntPtr phToken = IntPtr.Zero;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			if (credentials != null)
			{
				intPtr = Marshal.SecureStringToGlobalAllocUnicode(credentials.Password);
				if (!NativeMethods.LogonUser(credentials.Username, credentials.Domain, intPtr, 8, 0, ref phToken))
				{
					throw new Win32Exception();
				}
				return new WindowsIdentity(phToken);
			}
			throw new BpmException(ServerCommonResources.GetString("ErrorCode_LoginFailure"), (ErrorCode)21010);
		}
		finally
		{
			Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
			if (phToken != IntPtr.Zero)
			{
				NativeMethods.CloseHandle(phToken);
			}
		}
	}

	private bool isContextSet()
	{
		object data = CallContext.GetData("ConnectionContextIsSet");
		if (data != null)
		{
			return (bool)data;
		}
		return false;
	}

	private void setContextSetFlag(bool value)
	{
		CallContext.SetData("ConnectionContextIsSet", value);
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
			setContextSetFlag(value: false);
			if (impersonationContext != null)
			{
				impersonationContext.Undo();
			}
			if (windowsIdentity != null)
			{
				windowsIdentity.Dispose();
			}
		}
	}
}
