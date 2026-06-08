using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class KeyPropertyValue
{
	public IEdmProperty KeyProperty { get; set; }

	public SingleValueNode KeyValue { get; set; }
}
