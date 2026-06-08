using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal abstract class ODataSerializer
{
	protected readonly IWriterValidator WriterValidator;

	private readonly ODataOutputContext outputContext;

	internal ODataMessageWriterSettings MessageWriterSettings => outputContext.MessageWriterSettings;

	internal IODataPayloadUriConverter PayloadUriConverter => outputContext.PayloadUriConverter;

	internal bool WritingResponse => outputContext.WritingResponse;

	internal IEdmModel Model => outputContext.Model;

	protected ODataSerializer(ODataOutputContext outputContext)
	{
		this.outputContext = outputContext;
		WriterValidator = outputContext.WriterValidator;
	}

	internal IDuplicatePropertyNameChecker CreateDuplicatePropertyNameChecker()
	{
		return MessageWriterSettings.Validator.CreateDuplicatePropertyNameChecker();
	}
}
