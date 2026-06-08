using System.Diagnostics.CodeAnalysis;

namespace Microsoft.OData;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Edm", Justification = "Camel-casing in class name.")]
public sealed class ODataEdmPropertyAnnotation
{
	public ODataNullValueBehaviorKind NullValueReadBehaviorKind { get; set; }
}
