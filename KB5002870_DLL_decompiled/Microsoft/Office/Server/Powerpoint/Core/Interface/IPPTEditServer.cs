using System;
using System.IO;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
public interface IPPTEditServer
{
	ServerResult EditInitialize(IEditServerCallBack callback);

	ServerResult OpenDocument(string sourceFile);

	ServerResult OpenDocumentFromStream(Stream sourceStream, bool fIncremental, string outputDir);

	ServerResult EditRender(InEditRenderParams inParams, out OutEditRenderParams outParams);

	ServerResult EditRenderOnDocumentCopy(InEditRenderParams inParams, out OutEditRenderParams outParams, uint renderCopyIndex);

	ServerResult EditRenderOnSlideCopy(InEditRenderParams inParams, out OutEditRenderParams outParams, uint renderCopyIndex);

	ServerResult Render(InCommandRenderParams inParams, out OutCommandRenderParams outParams);

	ServerResult RenderOnDocumentCopy(InCommandRenderParams inParams, out OutCommandRenderParams outParams, uint renderCopyIndex);

	ServerResult RenderOnSlideCopy(InCommandRenderParams inParams, out OutCommandRenderParams outParams, uint renderCopyIndex);

	ServerResult EditRenderResources(InEditResourcesParams inParams, out OutEditResourcesParams outParams);

	ServerResult EditRenderResourcesOnDocumentCopy(InEditResourcesParams inParams, out OutEditResourcesParams outParams, uint renderCopyIndex);

	ServerResult UpdateRenderDocumentCopy(uint renderCopyCount);

	ServerResult CopyAllSlides(uint renderCopyCount);

	ServerResult CopySlidesAfterEdit(uint renderCopyIndex, OutEditParams editResultParams, bool fBatch);

	ServerResult Edit(InEditParams inParams, out OutEditParams outParams);

	ServerResult EditMerge(InEditMergeParams inParams, out OutEditMergeParams outParams);

	ServerResult EditCleanup(Guid clientId);

	ServerResult Save(string destFile, bool fIncremental);

	void CloseDocument();
}
