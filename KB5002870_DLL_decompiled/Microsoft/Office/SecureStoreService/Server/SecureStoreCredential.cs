using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SecureStoreCredential : ISecureStoreCredential, IDisposable
{
	private SecureString credential;

	private SecureStoreCredentialType credentialType;

	private bool disposed;

	public static int MaxCredentialsLength => 512;

	public SecureString Credential => credential;

	public SecureStoreCredentialType CredentialType => credentialType;

	public SecureStoreCredential(SecureString credential, SecureStoreCredentialType credentialType)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (credential == null)
		{
			string message = Resources.ResourceManager.GetString("Cred_CredentialsNull");
			throw new SecureStoreServiceException(message);
		}
		int clientSideMaxCredentialLength = SecureStoreThrottler.GetClientSideMaxCredentialLength(credentialType);
		if (credential.Length > clientSideMaxCredentialLength)
		{
			string message2 = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Cred_CredentialLengthTooLong"), new object[2] { MaxCredentialsLength, credential.Length });
			throw new SecureStoreServiceException(message2);
		}
		this.credential = credential;
		this.credentialType = credentialType;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (credential != null)
			{
				credential.Dispose();
			}
			disposed = true;
		}
	}
}
