using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SerializableSecureStoreCredential : IDisposable
{
	private byte[] credential;

	private SecureStoreCredentialType credentialType;

	[NonSerialized]
	private bool disposed;

	public byte[] Credential
	{
		get
		{
			return credential;
		}
		internal set
		{
			credential = value;
		}
	}

	public SecureStoreCredentialType CredentialType => credentialType;

	public SerializableSecureStoreCredential(SecureString credential, SecureStoreCredentialType credentialType)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (credential == null)
		{
			string message = Resources.ResourceManager.GetString("Cred_CredentialsNull");
			throw new SecureStoreServiceException(message);
		}
		int clientSideMaxCredentialLength = SecureStoreThrottler.GetClientSideMaxCredentialLength(credentialType);
		if (credential.Length > clientSideMaxCredentialLength)
		{
			string message2 = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Cred_CredentialLengthTooLong"), new object[2] { clientSideMaxCredentialLength, credential.Length });
			throw new SecureStoreServiceException(message2);
		}
		this.credential = SecureStringHelper.GetBytes(credential);
		this.credentialType = credentialType;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	internal SecureString GetSecureStringCredential()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)CredentialType == 7)
		{
			return SecureStringHelper.MakeFastSecureString(credential);
		}
		return SecureStringHelper.MakeSecureString(credential);
	}

	private SerializableSecureStoreCredential()
	{
	}

	internal SerializableSecureStoreCredential Copy()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SerializableSecureStoreCredential serializableSecureStoreCredential = new SerializableSecureStoreCredential();
		serializableSecureStoreCredential.credential = credential;
		serializableSecureStoreCredential.credentialType = credentialType;
		return serializableSecureStoreCredential;
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (credential != null)
			{
				SecureStringHelper.ClearBytes(credential);
			}
			disposed = true;
		}
	}
}
