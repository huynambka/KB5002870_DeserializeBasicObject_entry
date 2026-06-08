using System;

namespace Microsoft.Office.Server.Search.Connector;

public interface IIndexableItem : IDisposable
{
	Guid? PropertySet { get; }

	string Title { get; }

	string Author { get; }

	Uri DisplayUri { get; }

	DateTime? LastModifiedTime { get; }

	bool UsesPluggableAuthentication { get; }

	byte[] GetSecurityDescriptor();
}
