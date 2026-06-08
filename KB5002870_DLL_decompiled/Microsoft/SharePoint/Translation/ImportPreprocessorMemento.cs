namespace Microsoft.SharePoint.Translation;

internal class ImportPreprocessorMemento : PreprocessorMemento
{
	internal new ImportPreprocessor.State State => base.State as ImportPreprocessor.State;

	internal override JobPreprocessor CreatePreprocessor()
	{
		return new ImportPreprocessor(this);
	}

	internal ImportPreprocessorMemento(ImportPreprocessor.State state)
		: base(state)
	{
	}
}
