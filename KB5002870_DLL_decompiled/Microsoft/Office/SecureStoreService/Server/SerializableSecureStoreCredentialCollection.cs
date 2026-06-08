using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SerializableSecureStoreCredentialCollection : List<SerializableSecureStoreCredential>, IDisposable
{
	private const int maxCredentialsCount = 10;

	[NonSerialized]
	private bool disposed;

	public static int MaxCredentialsCount => 10;

	public SerializableSecureStoreCredentialCollection()
		: base(10)
	{
	}

	public SecureStoreCredentialCollection ToSecureStoreCredentialCollection()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		List<ISecureStoreCredential> list = new List<ISecureStoreCredential>(base.Count);
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SerializableSecureStoreCredential current = enumerator.Current;
				list.Add((ISecureStoreCredential)(object)new SecureStoreCredential(current.GetSecureStringCredential(), current.CredentialType));
			}
		}
		return new SecureStoreCredentialCollection((IList<ISecureStoreCredential>)list);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	internal static SerializableSecureStoreCredentialCollection FromSecureStoreCredentialCollection(SecureStoreCredentialCollection creds)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (creds == null)
		{
			return null;
		}
		SerializableSecureStoreCredentialCollection serializableSecureStoreCredentialCollection = new SerializableSecureStoreCredentialCollection();
		foreach (SecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)creds)
		{
			serializableSecureStoreCredentialCollection.Add(new SerializableSecureStoreCredential(item.Credential, item.CredentialType));
		}
		return serializableSecureStoreCredentialCollection;
	}

	internal void DeflateCertificateCredentials(out SerializableSecureStoreCredentialCollection removedCertificateCredentials)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		removedCertificateCredentials = new SerializableSecureStoreCredentialCollection();
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SerializableSecureStoreCredential current = enumerator.Current;
			if ((int)current.CredentialType == 7)
			{
				SerializableSecureStoreCredential item = current.Copy();
				removedCertificateCredentials.Add(item);
				current.Credential = new byte[0];
			}
		}
	}

	internal void InflateCertificateCredentials(SerializableSecureStoreCredentialCollection certificateCredentials)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		IEnumerator<SerializableSecureStoreCredential> enumerator = certificateCredentials.GetEnumerator();
		enumerator.MoveNext();
		using Enumerator enumerator2 = GetEnumerator();
		while (enumerator2.MoveNext())
		{
			SerializableSecureStoreCredential current = enumerator2.Current;
			if ((int)current.CredentialType == 7)
			{
				SerializableSecureStoreCredential current2 = enumerator.Current;
				current.Credential = current2.Credential;
				enumerator.MoveNext();
			}
		}
	}

	internal SerializableSecureStoreCredentialCollection CopyDeep()
	{
		SerializableSecureStoreCredentialCollection serializableSecureStoreCredentialCollection = new SerializableSecureStoreCredentialCollection();
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SerializableSecureStoreCredential current = enumerator.Current;
			serializableSecureStoreCredentialCollection.Add(current.Copy());
		}
		return serializableSecureStoreCredentialCollection;
	}

	private void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SerializableSecureStoreCredential current = enumerator.Current;
				current.Dispose();
			}
		}
		disposed = true;
	}
}
