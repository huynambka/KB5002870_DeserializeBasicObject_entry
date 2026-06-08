namespace Microsoft.AnalysisServices.Tabular;

public class SerializeOptions
{
	public bool IgnoreInferredProperties { get; set; }

	public bool IgnoreInferredObjects { get; set; }

	public bool IgnoreChildren { get; set; }

	public bool IgnoreChildrenExceptAnnotations { get; set; }

	public bool IgnoreTimestamps { get; set; }

	public bool PartitionsMergedWithTable { get; set; }

	public bool SplitMultilineStrings { get; set; }

	public bool IncludeTranslatablePropertiesOnly { get; set; }
}
