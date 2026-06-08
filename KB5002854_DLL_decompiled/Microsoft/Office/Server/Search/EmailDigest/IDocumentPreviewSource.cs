namespace Microsoft.Office.Server.Search.EmailDigest;

internal interface IDocumentPreviewSource
{
	DocumentPreview GetDocumentPreview(EmailDigestDocument document);
}
