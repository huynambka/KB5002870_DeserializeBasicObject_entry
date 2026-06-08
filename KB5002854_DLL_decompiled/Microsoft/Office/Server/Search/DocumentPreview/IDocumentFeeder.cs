using System;
using Microsoft.Ceres.External.ContentApi;

namespace Microsoft.Office.Server.Search.DocumentPreview;

internal interface IDocumentFeeder : IDisposable
{
	event EventHandler<DocumentFeederEventArgs> DocumentCompleted;

	event EventHandler<DocumentFeederEventArgs> DocumentFailed;

	void SubmitDocument(Document document);
}
