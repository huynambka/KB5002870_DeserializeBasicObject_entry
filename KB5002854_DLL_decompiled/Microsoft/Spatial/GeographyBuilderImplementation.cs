using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

internal class GeographyBuilderImplementation : GeographyPipeline, IGeographyProvider
{
	private class GeographyTreeBuilder : SpatialTreeBuilder<Geography>
	{
		private readonly SpatialImplementation creator;

		private CoordinateSystem currentCoordinateSystem;

		public GeographyTreeBuilder(SpatialImplementation creator)
		{
			Util.CheckArgumentNull(creator, "creator");
			this.creator = creator;
		}

		internal override void SetCoordinateSystem(int? epsgId)
		{
			currentCoordinateSystem = CoordinateSystem.Geography(epsgId);
		}

		protected override Geography CreatePoint(bool isEmpty, double x, double y, double? z, double? m)
		{
			if (!isEmpty)
			{
				return new GeographyPointImplementation(currentCoordinateSystem, creator, x, y, z, m);
			}
			return new GeographyPointImplementation(currentCoordinateSystem, creator);
		}

		protected override Geography CreateShapeInstance(SpatialType type, IEnumerable<Geography> spatialData)
		{
			return type switch
			{
				SpatialType.LineString => new GeographyLineStringImplementation(currentCoordinateSystem, creator, spatialData.Cast<GeographyPoint>().ToArray()), 
				SpatialType.Polygon => new GeographyPolygonImplementation(currentCoordinateSystem, creator, spatialData.Cast<GeographyLineString>().ToArray()), 
				SpatialType.MultiPoint => new GeographyMultiPointImplementation(currentCoordinateSystem, creator, spatialData.Cast<GeographyPoint>().ToArray()), 
				SpatialType.MultiLineString => new GeographyMultiLineStringImplementation(currentCoordinateSystem, creator, spatialData.Cast<GeographyLineString>().ToArray()), 
				SpatialType.MultiPolygon => new GeographyMultiPolygonImplementation(currentCoordinateSystem, creator, spatialData.Cast<GeographyPolygon>().ToArray()), 
				SpatialType.Collection => new GeographyCollectionImplementation(currentCoordinateSystem, creator, spatialData.ToArray()), 
				SpatialType.FullGlobe => new GeographyFullGlobeImplementation(currentCoordinateSystem, creator), 
				_ => null, 
			};
		}
	}

	private readonly SpatialTreeBuilder<Geography> builder;

	public Geography ConstructedGeography => builder.ConstructedInstance;

	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Not following the event-handler pattern")]
	public event Action<Geography> ProduceGeography
	{
		add
		{
			builder.ProduceInstance += value;
		}
		remove
		{
			builder.ProduceInstance -= value;
		}
	}

	public GeographyBuilderImplementation(SpatialImplementation creator)
	{
		builder = new GeographyTreeBuilder(creator);
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "ForwardingSegment does the validation")]
	public override void LineTo(GeographyPosition position)
	{
		builder.LineTo(position.Latitude, position.Longitude, position.Z, position.M);
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "ForwardingSegment does the validation")]
	public override void BeginFigure(GeographyPosition position)
	{
		builder.BeginFigure(position.Latitude, position.Longitude, position.Z, position.M);
	}

	public override void BeginGeography(SpatialType type)
	{
		builder.BeginGeo(type);
	}

	public override void EndFigure()
	{
		builder.EndFigure();
	}

	public override void EndGeography()
	{
		builder.EndGeo();
	}

	public override void Reset()
	{
		builder.Reset();
	}

	public override void SetCoordinateSystem(CoordinateSystem coordinateSystem)
	{
		Util.CheckArgumentNull(coordinateSystem, "coordinateSystem");
		builder.SetCoordinateSystem(coordinateSystem.EpsgId);
	}
}
