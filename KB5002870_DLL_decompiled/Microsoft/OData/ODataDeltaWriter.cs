using System.Threading.Tasks;

namespace Microsoft.OData;

public abstract class ODataDeltaWriter
{
	public abstract void WriteStart(ODataDeltaResourceSet deltaResourceSet);

	public abstract Task WriteStartAsync(ODataDeltaResourceSet deltaResourceSet);

	public abstract void WriteEnd();

	public abstract Task WriteEndAsync();

	public abstract void WriteStart(ODataNestedResourceInfo nestedResourceInfo);

	public abstract Task WriteStartAsync(ODataNestedResourceInfo nestedResourceInfo);

	public abstract void WriteStart(ODataResourceSet expandedResourceSet);

	public abstract Task WriteStartAsync(ODataResourceSet expandedResourceSet);

	public abstract void WriteStart(ODataResource deltaResource);

	public abstract Task WriteStartAsync(ODataResource deltaResource);

	public abstract void WriteDeltaDeletedEntry(ODataDeltaDeletedEntry deltaDeletedEntry);

	public abstract Task WriteDeltaDeletedEntryAsync(ODataDeltaDeletedEntry deltaDeletedEntry);

	public abstract void WriteDeltaLink(ODataDeltaLink deltaLink);

	public abstract Task WriteDeltaLinkAsync(ODataDeltaLink deltaLink);

	public abstract void WriteDeltaDeletedLink(ODataDeltaDeletedLink deltaDeletedLink);

	public abstract Task WriteDeltaDeletedLinkAsync(ODataDeltaDeletedLink deltaDeletedLink);

	public abstract void Flush();

	public abstract Task FlushAsync();
}
