namespace Microsoft.SharePoint.Translation;

internal class ExportPreprocessorMemento : PreprocessorMemento
{
	internal new ExportPreprocessor.State State => base.State as ExportPreprocessor.State;

	internal override JobPreprocessor CreatePreprocessor()
	{
		return new ExportPreprocessor(this);
	}

	internal ExportPreprocessorMemento(ExportPreprocessor.State state)
		: base(state)
	{
	}
}
