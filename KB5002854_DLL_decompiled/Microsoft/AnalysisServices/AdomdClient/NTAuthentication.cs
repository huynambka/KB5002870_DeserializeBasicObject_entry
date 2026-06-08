using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class NTAuthentication
{
	private const int ERROR_BUFFER_OVERFLOW = 111;

	private const int ERROR_INVALID_PARAMETER = 87;

	private const string ServiceClassName = "MSOLAPSvc.3";

	private const string SqlBrowserClassName = "MSOLAPDisco.3";

	private static SecurityPackageInfoClass[] m_SupportedSecurityPackages = SSPIWrapper.EnumerateSecurityPackages();

	private CredentialsContext m_CredentialsHandle;

	private SecurityContext m_SecurityContext;

	private Endianness m_Endianness;

	private string m_RemotePeerId;

	private int m_TokenSize;

	private int m_Capabilities;

	private int m_ContextFlags;

	private ContextFlags m_RequestedFlags;

	private bool m_isSchannel;

	internal SecurityContext SecurityContext => m_SecurityContext;

	public bool IsSchannel => m_isSchannel;

	internal NTAuthentication(ConnectionInfo connectionInfo, SecurityContextMode securityContextMode)
	{
		m_isSchannel = connectionInfo.IsSchannelSspi();
		InitializeSPN(connectionInfo);
		InitializePackageSpecificMembers(connectionInfo.Sspi);
		InitializeFlags(connectionInfo, securityContextMode);
		InitializeCredentialsHandle(connectionInfo);
		m_Endianness = Endianness.Network;
		m_SecurityContext = new SecurityContext(securityContextMode);
	}

	private void InitializeSPN(ConnectionInfo connectionInfo)
	{
		if (m_isSchannel)
		{
			m_RemotePeerId = connectionInfo.Server;
			return;
		}
		if (connectionInfo.InstanceName != null)
		{
			string server = connectionInfo.Server;
			if (string.Compare(server, "localhost", StringComparison.OrdinalIgnoreCase) == 0 || connectionInfo.IsServerLocal || string.Compare(server, Environment.MachineName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				m_RemotePeerId = null;
			}
			else
			{
				m_RemotePeerId = "MSOLAPSvc.3/" + server + ":" + connectionInfo.InstanceName;
			}
			return;
		}
		string strName = (connectionInfo.IsServerLocal ? Environment.MachineName : connectionInfo.Server);
		uint cchSPN = 0u;
		string strClass;
		ushort iPort;
		if (connectionInfo.IsForSqlBrowser)
		{
			strClass = "MSOLAPDisco.3";
			iPort = 0;
		}
		else
		{
			strClass = "MSOLAPSvc.3";
			iPort = (ushort)((connectionInfo.Port != null) ? ushort.Parse(connectionInfo.Port, CultureInfo.InvariantCulture) : 0);
		}
		int num = UnsafeNclNativeMethods.NativeNTSSPI.DsMakeSpnW(strClass, strName, null, iPort, null, ref cchSPN, null);
		switch (num)
		{
		case 87:
			m_RemotePeerId = string.Empty;
			break;
		case 111:
		{
			StringBuilder stringBuilder = new StringBuilder((int)cchSPN, (int)cchSPN);
			num = UnsafeNclNativeMethods.NativeNTSSPI.DsMakeSpnW(strClass, strName, null, iPort, null, ref cchSPN, stringBuilder);
			if (num != 0)
			{
				throw new Win32Exception(num);
			}
			m_RemotePeerId = stringBuilder.ToString();
			break;
		}
		default:
			throw new Win32Exception(num);
		}
	}

	private void InitializePackageSpecificMembers(string packageName)
	{
		if (m_SupportedSecurityPackages != null)
		{
			int i = 0;
			for (int num = m_SupportedSecurityPackages.Length; i < num; i++)
			{
				if (string.Compare(m_SupportedSecurityPackages[i].Name, packageName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					m_TokenSize = m_SupportedSecurityPackages[i].MaxToken;
					m_Capabilities = m_SupportedSecurityPackages[i].Capabilities;
					return;
				}
			}
		}
		throw new AdomdConnectionException(XmlaSR.Authentication_Sspi_PackageNotFound(packageName), null, ConnectionExceptionCause.AuthenticationFailed);
	}

	private void InitializeFlags(ConnectionInfo connectionInfo, SecurityContextMode securityContextMode)
	{
		string sspi = connectionInfo.Sspi;
		ImpersonationLevel impersonationLevel = connectionInfo.ImpersonationLevel;
		if (m_isSchannel)
		{
			switch (securityContextMode)
			{
			case SecurityContextMode.block:
				CheckIfCapabilityIsSupported(sspi, PackageCapabilities.Connection);
				m_RequestedFlags = ContextFlags.Connection;
				break;
			case SecurityContextMode.stream:
				CheckIfCapabilityIsSupported(sspi, PackageCapabilities.Stream);
				m_RequestedFlags = ContextFlags.Stream;
				break;
			default:
				throw new AdomdConnectionException("Unsupported TLS mode " + securityContextMode, null, ConnectionExceptionCause.AuthenticationFailed);
			}
			switch (impersonationLevel)
			{
			case ImpersonationLevel.Delegate:
				throw new AdomdConnectionException(XmlaSR.Authentication_Sspi_SchannelCantDelegate, null, ConnectionExceptionCause.AuthenticationFailed);
			default:
				throw new AdomdConnectionException(XmlaSR.Authentication_Sspi_SchannelUnsupportedImpersonationLevel, null, ConnectionExceptionCause.AuthenticationFailed);
			case ImpersonationLevel.Anonymous:
			case ImpersonationLevel.Identify:
			case ImpersonationLevel.Impersonate:
				switch (connectionInfo.ProtectionLevel)
				{
				case ProtectionLevel.None:
				case ProtectionLevel.Connection:
				case ProtectionLevel.Integrity:
					throw new AdomdConnectionException(XmlaSR.Authentication_Sspi_SchannelSupportsOnlyPrivacyLevel, null, ConnectionExceptionCause.AuthenticationFailed);
				default:
					throw new AdomdConnectionException(XmlaSR.Authentication_Sspi_SchannelUnsupportedProtectionLevel, null, ConnectionExceptionCause.AuthenticationFailed);
				case ProtectionLevel.Privacy:
					m_RequestedFlags |= ContextFlags.ReplayDetect | ContextFlags.SequenceDetect | ContextFlags.Confidentiality | ContextFlags.UseSuppliedCreds | ContextFlags.Integrity;
					break;
				}
				break;
			}
		}
		else
		{
			m_RequestedFlags = ContextFlags.MutualAuth | ContextFlags.Connection;
			switch (impersonationLevel)
			{
			case ImpersonationLevel.Identify:
				m_RequestedFlags |= ContextFlags.Identify;
				break;
			case ImpersonationLevel.Impersonate:
				CheckIfCapabilityIsSupported(sspi, PackageCapabilities.Impersonation);
				break;
			case ImpersonationLevel.Delegate:
				m_RequestedFlags |= ContextFlags.Delegate;
				break;
			}
			switch (connectionInfo.ProtectionLevel)
			{
			case ProtectionLevel.Connection:
				m_RequestedFlags |= ContextFlags.NoIntegrity;
				break;
			case ProtectionLevel.Integrity:
				CheckIfCapabilityIsSupported(sspi, PackageCapabilities.Integrity);
				m_RequestedFlags |= ContextFlags.ReplayDetect | ContextFlags.SequenceDetect | ContextFlags.Integrity;
				break;
			case ProtectionLevel.Privacy:
				CheckIfCapabilityIsSupported(sspi, PackageCapabilities.Privacy);
				m_RequestedFlags |= ContextFlags.ReplayDetect | ContextFlags.SequenceDetect | ContextFlags.Confidentiality | ContextFlags.Integrity;
				break;
			}
		}
	}

	private void InitializeCredentialsHandle(ConnectionInfo connectionInfo)
	{
		string sspi = connectionInfo.Sspi;
		if (connectionInfo.ImpersonationLevel == ImpersonationLevel.Anonymous)
		{
			if (!m_isSchannel)
			{
				IntPtr currentThread = UnsafeNclNativeMethods.GetCurrentThread();
				if (!UnsafeNclNativeMethods.ImpersonateAnonymousToken(currentThread))
				{
					uint lastError = UnsafeNclNativeMethods.GetLastError();
					throw new Win32Exception((int)lastError);
				}
				try
				{
					m_CredentialsHandle = new CredentialsContext(sspi, CredentialUse.Outgoing);
					return;
				}
				finally
				{
					if (!UnsafeNclNativeMethods.RevertToSelf())
					{
						Process.GetCurrentProcess().Kill();
					}
				}
			}
			if (!string.IsNullOrEmpty(connectionInfo.Certificate))
			{
				throw new AdomdConnectionException(XmlaSR.Authentication_Sspi_SchannelAnonymousAmbiguity, null, ConnectionExceptionCause.AuthenticationFailed);
			}
			m_CredentialsHandle = new CredentialsContext(null);
		}
		else if (m_isSchannel)
		{
			string certificate = connectionInfo.Certificate;
			if (string.IsNullOrEmpty(certificate))
			{
				m_CredentialsHandle = new CredentialsContext(null);
			}
			else
			{
				m_CredentialsHandle = new CredentialsContext(CertUtils.LoadCertificateByThumbprint(certificate, requirePrivateKey: true));
			}
		}
		else
		{
			m_CredentialsHandle = new CredentialsContext(sspi, CredentialUse.Outgoing);
		}
	}

	public byte[] GetOutgoingBlob(byte[] incomingBlob, out bool handshakeComplete)
	{
		handshakeComplete = true;
		if (m_SecurityContext.Handle.Initialized && incomingBlob == null)
		{
			return null;
		}
		SecurityBufferClass inputBuffer = null;
		if (incomingBlob != null)
		{
			inputBuffer = new SecurityBufferClass(incomingBlob, BufferType.Token);
		}
		SecurityBufferClass securityBufferClass = new SecurityBufferClass(m_TokenSize, BufferType.Token);
		int num = SSPIWrapper.InitializeSecurityContext(ref m_CredentialsHandle.Handle, ref m_SecurityContext.Handle, m_RemotePeerId, (int)m_RequestedFlags, m_Endianness, inputBuffer, ref m_SecurityContext.Handle, securityBufferClass, ref m_ContextFlags, ref m_SecurityContext.TimeStamp);
		if ((num & int.MinValue) != 0)
		{
			throw new Win32Exception(num);
		}
		if (num != 0 && m_SecurityContext.Handle.Initialized)
		{
			handshakeComplete = false;
		}
		else
		{
			switch (m_SecurityContext.SecurityContextMode)
			{
			case SecurityContextMode.stream:
				CheckIfFlagWasObtainedIfRequested(ContextFlags.Stream);
				break;
			}
			CheckIfFlagWasObtainedIfRequested(ContextFlags.MutualAuth);
			CheckIfFlagWasObtainedIfRequested(ContextFlags.ReplayDetect);
			CheckIfFlagWasObtainedIfRequested(ContextFlags.SequenceDetect);
			CheckIfFlagWasObtainedIfRequested(ContextFlags.Confidentiality);
		}
		return securityBufferClass.token;
	}

	private void CheckIfCapabilityIsSupported(string packageName, PackageCapabilities capability)
	{
		if (((uint)m_Capabilities & (uint)capability) == 0)
		{
			throw new AdomdConnectionException(XmlaSR.Authentication_Sspi_PackageDoesntSupportCapability(packageName, capability.ToString()), null, ConnectionExceptionCause.AuthenticationFailed);
		}
	}

	private void CheckIfFlagWasObtainedIfRequested(ContextFlags flag)
	{
		if ((m_RequestedFlags & flag) != 0 && ((uint)m_ContextFlags & (uint)flag) == 0)
		{
			throw new AdomdConnectionException(XmlaSR.Authentication_Sspi_FlagNotEstablished(flag.ToString()), null, ConnectionExceptionCause.AuthenticationFailed);
		}
	}
}
