using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal class GeographyCollectionImplementation : GeographyCollection
{
	private Geography[] geographyArray;

	public override bool IsEmpty => geographyArray.Length == 0;

	public override ReadOnlyCollection<Geography> Geographies => new ReadOnlyCollection<Geography>(geographyArray);

	internal GeographyCollectionImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, params Geography[] geography)
		: base(coordinateSystem, creator)
	{
		geographyArray = geography ?? new Geography[0];
	}

	internal GeographyCollectionImplementation(SpatialImplementation creator, params Geography[] geography)
		: this(CoordinateSystem.DefaultGeography, creator, geography)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "base does the validation")]
	public override void SendTo(GeographyPipeline pipeline)
	{
		base.SendTo(pipeline);
		pipeline.BeginGeography(SpatialType.Collection);
		for (int i = 0; i < geographyArray.Length; i++)
		{
			geographyArray[i].SendTo(pipeline);
		}
		pipeline.EndGeography();
	}
}
