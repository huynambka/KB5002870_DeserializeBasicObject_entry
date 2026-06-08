using System.Diagnostics.CodeAnalysis;

namespace Microsoft.OData;

internal enum ODataJsonDateTimeFormat
{
	ODataDateTime,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", Justification = "ISO is a standards body and should be represented as all-uppercase in the API.")]
	ISO8601DateTime
}
