using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public sealed class SecureStoreCredentialCollection : ReadOnlyCollection<ISecureStoreCredential>, IDisposable
{
	private bool disposed;

	public SecureStoreCredentialCollection(IList<ISecureStoreCredential> creds)
		: base(creds)
	{
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		using (IEnumerator<ISecureStoreCredential> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ISecureStoreCredential current = enumerator.Current;
				current.Dispose();
			}
		}
		disposed = true;
	}
}
