using System;
using Microsoft.Ceres.External.ContentApi;
using Microsoft.Ceres.External.ContentApi.DocumentFeeder;

namespace Microsoft.Office.Server.Search.TenantMapping.TenantMove;

internal interface IDocumentFeeder
{
	void SetCallbackHandlers(EventHandler<DocumentCallback> success, EventHandler<DocumentCallback> failure);

	void Submit(Document document);
}
