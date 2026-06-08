using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal abstract class ODataDeserializer
{
	protected IReaderValidator ReaderValidator;

	private readonly ODataInputContext inputContext;

	internal ODataMessageReaderSettings MessageReaderSettings => inputContext.MessageReaderSettings;

	internal bool ReadingResponse => inputContext.ReadingResponse;

	internal IEdmModel Model => inputContext.Model;

	protected ODataDeserializer(ODataInputContext inputContext)
	{
		this.inputContext = inputContext;
		ReaderValidator = this.inputContext.MessageReaderSettings.Validator;
	}

	internal PropertyAndAnnotationCollector CreatePropertyAndAnnotationCollector()
	{
		return inputContext.CreatePropertyAndAnnotationCollector();
	}
}
