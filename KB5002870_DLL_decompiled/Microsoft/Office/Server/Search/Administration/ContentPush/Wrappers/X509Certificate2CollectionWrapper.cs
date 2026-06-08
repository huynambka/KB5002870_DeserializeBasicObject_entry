using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal class X509Certificate2CollectionWrapper : ICertificateCollectionWrapper, IEnumerable<ICertificateWrapper>, IEnumerable
{
	private readonly X509Certificate2Collection certs;

	internal X509Certificate2CollectionWrapper(X509Certificate2Collection certificates)
	{
		certs = certificates;
	}

	public IEnumerator<ICertificateWrapper> GetEnumerator()
	{
		List<ICertificateWrapper> list = new List<ICertificateWrapper>(certs.Count);
		X509Certificate2Enumerator enumerator = certs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			X509Certificate2 current = enumerator.Current;
			list.Add(new X509Certificate2Wrapper(current));
		}
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
