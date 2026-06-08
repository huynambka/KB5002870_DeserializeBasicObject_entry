using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.Json;

internal class OutputContent
{
	internal string FormatId { get; set; }

	internal string FormatName { get; set; }

	internal string Content { get; set; }

	internal string FileExtension { get; set; }

	internal long ContentLength { get; set; }

	internal long FileSize { get; set; }

	internal string MimeType { get; set; }

	internal string Encoding { get; set; }

	internal string DocumentClass { get; set; }

	internal string FormatHandlerType { get; set; }

	internal string ErrorMessage { get; set; }

	internal string ErrorCode { get; set; }

	internal string Status { get; set; }

	internal long ParsingTime { get; set; }

	internal bool IsPartiallyProcessed { get; set; }

	internal string VerificationResult { get; set; }

	internal IDictionary<string, object> DocumentProperties { get; set; }

	internal IDictionary<string, object> CrawledProperties { get; set; }

	internal IDictionary<string, object> MetadataProperties { get; set; }

	internal List<Annotation> AnnotationsList { get; set; }

	internal OutputContent()
	{
		FormatId = string.Empty;
		FormatName = string.Empty;
		FileExtension = string.Empty;
		Content = string.Empty;
		MimeType = string.Empty;
		Encoding = string.Empty;
		DocumentClass = string.Empty;
		FormatHandlerType = string.Empty;
		ErrorMessage = string.Empty;
		ErrorCode = string.Empty;
		Status = string.Empty;
		VerificationResult = string.Empty;
		DocumentProperties = new Dictionary<string, object>();
		CrawledProperties = new Dictionary<string, object>();
		MetadataProperties = new Dictionary<string, object>();
	}
}
