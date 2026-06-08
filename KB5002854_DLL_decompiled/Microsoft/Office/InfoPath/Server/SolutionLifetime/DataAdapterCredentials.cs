using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class DataAdapterCredentials : IDisposable
{
	private string _userName;

	private string _password;

	private string _credentialType;

	private CredentialType _credentialTypeEnum;

	private string _ssoAppId;

	internal string UserName
	{
		get
		{
			if (!string.IsNullOrEmpty(_ssoAppId) && !string.IsNullOrEmpty(_userName) && PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				throw new InvalidOperationException();
			}
			return _userName;
		}
	}

	internal string Password
	{
		get
		{
			if (!string.IsNullOrEmpty(_ssoAppId) && !string.IsNullOrEmpty(_password) && PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				throw new InvalidOperationException();
			}
			return _password;
		}
	}

	internal string CredentialType => _credentialType;

	internal CredentialType CredentialTypeEnum => _credentialTypeEnum;

	internal string SsoAppId => _ssoAppId;

	internal DataAdapterCredentials()
	{
		_userName = string.Empty;
		_password = string.Empty;
		_credentialType = "Ntlm";
		_credentialTypeEnum = Microsoft.Office.InfoPath.Server.SolutionLifetime.CredentialType.Ntlm;
		_ssoAppId = string.Empty;
	}

	internal DataAdapterCredentials(string userName, string password, string credentialType, CredentialType credentialTypeEnum, string ssoAppId)
	{
		_userName = userName;
		_password = password;
		_credentialType = credentialType;
		_credentialTypeEnum = credentialTypeEnum;
		_ssoAppId = ssoAppId;
	}

	private unsafe static void ZeroString(string stringToZero)
	{
		fixed (char* ptr = stringToZero)
		{
			for (int i = 0; i < stringToZero.Length; i++)
			{
				ptr[i] = '\0';
			}
		}
	}

	public void Dispose()
	{
		if (!string.IsNullOrEmpty(SsoAppId))
		{
			if (!string.IsNullOrEmpty(_userName))
			{
				string userName = _userName;
				_userName = null;
				ZeroString(userName);
			}
			if (!string.IsNullOrEmpty(_password))
			{
				string password = _password;
				_password = null;
				ZeroString(password);
			}
		}
	}
}
