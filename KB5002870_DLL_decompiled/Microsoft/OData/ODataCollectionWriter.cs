using System.Threading.Tasks;

namespace Microsoft.OData;

public abstract class ODataCollectionWriter
{
	public abstract void WriteStart(ODataCollectionStart collectionStart);

	public abstract Task WriteStartAsync(ODataCollectionStart collectionStart);

	public abstract void WriteItem(object item);

	public abstract Task WriteItemAsync(object item);

	public abstract void WriteEnd();

	public abstract Task WriteEndAsync();

	public abstract void Flush();

	public abstract Task FlushAsync();
}
