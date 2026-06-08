using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
internal class CredentialException : Win32Exception
{
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public CredentialException()
		: base(Helper.GetString("CredentialException_CouldNotAcquireCredentialsMessage", Helper.GetCurrentUICulture()))
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public CredentialException(int error)
		: base(error)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public CredentialException(string message)
		: base(message)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public CredentialException(int error, string message)
		: base(error, message)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public CredentialException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	protected CredentialException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
