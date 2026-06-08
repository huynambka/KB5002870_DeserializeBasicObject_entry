using System;

namespace Microsoft.Office.Server.Search.Connector;

public interface IDocument : IIndexableItem, IDisposable
{
	IDocumentContent GetContent();
}
