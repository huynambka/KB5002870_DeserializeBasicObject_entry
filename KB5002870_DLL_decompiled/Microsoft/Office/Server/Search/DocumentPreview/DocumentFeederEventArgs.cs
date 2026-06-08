using System;
using System.Collections.Generic;
using Microsoft.Ceres.External.ContentApi;

namespace Microsoft.Office.Server.Search.DocumentPreview;

internal sealed class DocumentFeederEventArgs : EventArgs
{
	public string DocumentID { get; private set; }

	public IEnumerable<Message> Messages { get; private set; }

	public DocumentFeederEventArgs(string documentId, IEnumerable<Message> messages)
	{
		DocumentID = documentId;
		Messages = messages;
	}
}
