namespace Microsoft.SharePoint.Translation;

internal class TranslationPreprocessorMemento : PreprocessorMemento
{
	internal new TranslationPreprocessor.State State => base.State as TranslationPreprocessor.State;

	internal override JobPreprocessor CreatePreprocessor()
	{
		return new TranslationPreprocessor(this);
	}

	internal TranslationPreprocessorMemento(TranslationPreprocessor.State state)
		: base(state)
	{
	}
}
