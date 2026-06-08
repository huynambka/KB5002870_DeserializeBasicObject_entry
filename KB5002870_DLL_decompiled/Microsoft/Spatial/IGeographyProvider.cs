using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

public interface IGeographyProvider
{
	Geography ConstructedGeography { get; }

	[SuppressMessage("Microsoft.Design", "CA1009:DeclareEventHandlersCorrectly", Justification = "Not following the event-handler pattern")]
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Not following the event-handler pattern")]
	event Action<Geography> ProduceGeography;
}
