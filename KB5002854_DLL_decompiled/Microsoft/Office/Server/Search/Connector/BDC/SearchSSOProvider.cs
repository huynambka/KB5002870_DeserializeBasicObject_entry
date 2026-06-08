using System;
using System.Collections.Generic;
using System.Security;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public class SearchSSOProvider : ISecureStoreProvider
{
	private sealed class SecureStoreCredential : ISecureStoreCredential, IDisposable
	{
		private SecureString credential;

		private SecureStoreCredentialType credentialType;

		private bool disposed;

		public SecureString Credential => credential;

		public SecureStoreCredentialType CredentialType => credentialType;

		public void Dispose()
		{
			Dispose(disposing: true);
		}

		private void Dispose(bool disposing)
		{
			if (!disposed)
			{
				disposed = true;
				if (credential != null)
				{
					credential.Dispose();
				}
				if (disposing)
				{
					GC.SuppressFinalize(this);
				}
				disposed = true;
			}
		}

		public SecureStoreCredential(SecureString credential, SecureStoreCredentialType credentialType)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			this.credential = credential;
			this.credentialType = credentialType;
		}

		~SecureStoreCredential()
		{
			Dispose(disposing: false);
		}
	}

	internal const string APPID = "CrawlRule";

	[ThreadStatic]
	private static SecureString threadLocalUserName;

	[ThreadStatic]
	private static SecureString threadLocalPassword;

	public ISecureStoreProviderInformation ProviderInformation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal static void SetCredentials(string userName, string passWord)
	{
		threadLocalUserName = null;
		threadLocalUserName = null;
		if (!string.IsNullOrEmpty(userName))
		{
			threadLocalUserName = new SecureString();
			foreach (char c in userName)
			{
				threadLocalUserName.AppendChar(c);
			}
		}
		if (!string.IsNullOrEmpty(passWord))
		{
			threadLocalPassword = new SecureString();
			foreach (char c2 in passWord)
			{
				threadLocalPassword.AppendChar(c2);
			}
		}
	}

	public SecureStoreCredentialCollection GetCredentials(string appId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		IList<ISecureStoreCredential> list = new List<ISecureStoreCredential>(2);
		list.Add((ISecureStoreCredential)(object)new SecureStoreCredential(threadLocalUserName, (SecureStoreCredentialType)0));
		list.Add((ISecureStoreCredential)(object)new SecureStoreCredential(threadLocalPassword, (SecureStoreCredentialType)1));
		return new SecureStoreCredentialCollection(list);
	}

	public SecureStoreCredentialCollection GetCredentialsUsingTicket(string ticket, string appId)
	{
		throw new NotImplementedException();
	}

	public SecureStoreCredentialCollection GetRestrictedCredentials(string appId)
	{
		return GetCredentials(appId);
	}

	public string IssueTicket()
	{
		throw new NotImplementedException();
	}

	public void DeleteCredentials(string appId)
	{
		throw new NotImplementedException();
	}
}
