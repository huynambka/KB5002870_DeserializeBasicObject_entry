using Microsoft.Ceres.DocParsing.Runtime.Client;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

public class DocumentFeatures : IDocumentFeatures
{
	public bool ClassifyRelevantContent { get; set; }

	public bool ClassifyTitle { get; set; }

	public bool ExtractImages { get; set; }

	public DocumentFeatures()
	{
		ClassifyRelevantContent = false;
		ClassifyTitle = false;
		ExtractImages = false;
	}
}
