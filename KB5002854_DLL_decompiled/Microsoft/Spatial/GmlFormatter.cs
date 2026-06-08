using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace Microsoft.Spatial;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml", Justification = "Gml is the accepted name in the industry")]
public abstract class GmlFormatter : SpatialFormatter<XmlReader, XmlWriter>
{
	protected GmlFormatter(SpatialImplementation creator)
		: base(creator)
	{
	}

	public static GmlFormatter Create()
	{
		return SpatialImplementation.CurrentImplementation.CreateGmlFormatter();
	}
}
