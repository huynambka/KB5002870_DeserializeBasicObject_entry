using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace Microsoft.Spatial;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml", Justification = "Gml is the accepted name in the industry")]
internal class GmlFormatterImplementation : GmlFormatter
{
	internal GmlFormatterImplementation(SpatialImplementation creator)
		: base(creator)
	{
	}

	public override SpatialPipeline CreateWriter(XmlWriter target)
	{
		return new ForwardingSegment(new GmlWriter(target));
	}

	protected override void ReadGeography(XmlReader readerStream, SpatialPipeline pipeline)
	{
		new GmlReader(pipeline).ReadGeography(readerStream);
	}

	protected override void ReadGeometry(XmlReader readerStream, SpatialPipeline pipeline)
	{
		new GmlReader(pipeline).ReadGeometry(readerStream);
	}
}
