using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
public interface IPPTServerDoc
{
	bool EditRender(InEditRenderParams inParams, string outputDir, out OutEditRenderParams outParams);

	bool EditRenderOnDocumentCopy(InEditRenderParams inParams, string outputDir, out OutEditRenderParams outParams, uint renderCopyIndex);

	bool EditRenderOnSlideCopy(InEditRenderParams inParams, string outputDir, out OutEditRenderParams outParams, uint renderCopyIndex);

	bool Render(InCommandRenderParams inParams, string outputDir, out OutCommandRenderParams outParams);

	bool RenderOnDocumentCopy(InCommandRenderParams inParams, string outputDir, out OutCommandRenderParams outParams, uint renderCopyIndex);

	bool RenderOnSlideCopy(InCommandRenderParams inParams, string outputDir, out OutCommandRenderParams outParams, uint renderCopyIndex);

	bool EditRenderResources(InEditResourcesParams inParams, string outputDir, out OutEditResourcesParams outParams);

	bool EditRenderResourcesOnDocumentCopy(InEditResourcesParams inParams, string outputDir, out OutEditResourcesParams outParams, uint renderCopyIndex);

	bool UpdateRenderDocumentCopy(uint renderCopyCount);

	bool CopyAllSlides(uint renderCopyCount);

	bool CopySlidesAfterEdit(uint renderCopyIndex, OutEditParams editResultParams, bool fBatch);

	bool Edit(InEditParams inParams, string outputDir, out OutEditParams outParams);

	bool Save(InSaveParams inParams, out OutSaveParams outParams);

	bool EditMerge(InEditMergeParams inParams, string outputDir, out OutEditMergeParams outParams);

	bool EditCleanup(Guid clientId);

	void Close();
}
