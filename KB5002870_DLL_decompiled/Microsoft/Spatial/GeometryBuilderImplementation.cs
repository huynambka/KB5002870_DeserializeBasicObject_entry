using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

internal class GeometryBuilderImplementation : GeometryPipeline, IGeometryProvider
{
	private class GeometryTreeBuilder : SpatialTreeBuilder<Geometry>
	{
		private readonly SpatialImplementation creator;

		private CoordinateSystem buildCoordinateSystem;

		public GeometryTreeBuilder(SpatialImplementation creator)
		{
			Util.CheckArgumentNull(creator, "creator");
			this.creator = creator;
		}

		internal override void SetCoordinateSystem(int? epsgId)
		{
			buildCoordinateSystem = CoordinateSystem.Geometry(epsgId);
		}

		protected override Geometry CreatePoint(bool isEmpty, double x, double y, double? z, double? m)
		{
			if (!isEmpty)
			{
				return new GeometryPointImplementation(buildCoordinateSystem, creator, x, y, z, m);
			}
			return new GeometryPointImplementation(buildCoordinateSystem, creator);
		}

		protected override Geometry CreateShapeInstance(SpatialType type, IEnumerable<Geometry> spatialData)
		{
			return type switch
			{
				SpatialType.LineString => new GeometryLineStringImplementation(buildCoordinateSystem, creator, spatialData.Cast<GeometryPoint>().ToArray()), 
				SpatialType.Polygon => new GeometryPolygonImplementation(buildCoordinateSystem, creator, spatialData.Cast<GeometryLineString>().ToArray()), 
				SpatialType.MultiPoint => new GeometryMultiPointImplementation(buildCoordinateSystem, creator, spatialData.Cast<GeometryPoint>().ToArray()), 
				SpatialType.MultiLineString => new GeometryMultiLineStringImplementation(buildCoordinateSystem, creator, spatialData.Cast<GeometryLineString>().ToArray()), 
				SpatialType.MultiPolygon => new GeometryMultiPolygonImplementation(buildCoordinateSystem, creator, spatialData.Cast<GeometryPolygon>().ToArray()), 
				SpatialType.Collection => new GeometryCollectionImplementation(buildCoordinateSystem, creator, spatialData.ToArray()), 
				_ => null, 
			};
		}
	}

	private readonly SpatialTreeBuilder<Geometry> builder;

	public Geometry ConstructedGeometry => builder.ConstructedInstance;

	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Not following the event-handler pattern")]
	public event Action<Geometry> ProduceGeometry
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

	public GeometryBuilderImplementation(SpatialImplementation creator)
	{
		builder = new GeometryTreeBuilder(creator);
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "ForwardingSegment does the validation")]
	public override void LineTo(GeometryPosition position)
	{
		builder.LineTo(position.X, position.Y, position.Z, position.M);
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "ForwardingSegment does the validation")]
	public override void BeginFigure(GeometryPosition position)
	{
		builder.BeginFigure(position.X, position.Y, position.Z, position.M);
	}

	public override void BeginGeometry(SpatialType type)
	{
		builder.BeginGeo(type);
	}

	public override void EndFigure()
	{
		builder.EndFigure();
	}

	public override void EndGeometry()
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
