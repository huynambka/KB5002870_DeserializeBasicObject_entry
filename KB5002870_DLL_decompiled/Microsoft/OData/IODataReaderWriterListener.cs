namespace Microsoft.OData;

internal interface IODataReaderWriterListener
{
	void OnException();

	void OnCompleted();
}
