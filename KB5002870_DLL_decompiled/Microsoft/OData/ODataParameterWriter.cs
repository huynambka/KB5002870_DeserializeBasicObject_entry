using System.Threading.Tasks;

namespace Microsoft.OData;

public abstract class ODataParameterWriter
{
	public abstract void WriteStart();

	public abstract Task WriteStartAsync();

	public abstract void WriteValue(string parameterName, object parameterValue);

	public abstract Task WriteValueAsync(string parameterName, object parameterValue);

	public abstract ODataCollectionWriter CreateCollectionWriter(string parameterName);

	public abstract Task<ODataCollectionWriter> CreateCollectionWriterAsync(string parameterName);

	public abstract ODataWriter CreateResourceWriter(string parameterName);

	public abstract Task<ODataWriter> CreateResourceWriterAsync(string parameterName);

	public abstract ODataWriter CreateResourceSetWriter(string parameterName);

	public abstract Task<ODataWriter> CreateResourceSetWriterAsync(string parameterName);

	public abstract void WriteEnd();

	public abstract Task WriteEndAsync();

	public abstract void Flush();

	public abstract Task FlushAsync();
}
