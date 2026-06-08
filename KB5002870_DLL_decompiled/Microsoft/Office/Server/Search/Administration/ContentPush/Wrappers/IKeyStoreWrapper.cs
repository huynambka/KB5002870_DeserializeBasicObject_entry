using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal interface IKeyStoreWrapper
{
	ICertificateCollectionWrapper Certificates { get; }

	void Open(OpenFlags flags);

	void Close();

	void Add(ICertificateWrapper cert);

	void Remove(ICertificateWrapper cert);
}
