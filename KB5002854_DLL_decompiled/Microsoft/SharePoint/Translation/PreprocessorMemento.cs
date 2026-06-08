namespace Microsoft.SharePoint.Translation;

internal abstract class PreprocessorMemento
{
	protected internal JobPreprocessor.State State { get; protected set; }

	internal abstract JobPreprocessor CreatePreprocessor();

	protected PreprocessorMemento(JobPreprocessor.State state)
	{
		State = state;
	}
}
