using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Microsoft.Spatial;

internal sealed class WellKnownTextSqlWriter : DrawBoth
{
	private bool allowOnlyTwoDimensions;

	private TextWriter writer;

	private Stack<SpatialType> parentStack;

	private bool coordinateSystemWritten;

	private bool figureWritten;

	private bool shapeWritten;

	public WellKnownTextSqlWriter(TextWriter writer)
		: this(writer, allowOnlyTwoDimensions: false)
	{
	}

	public WellKnownTextSqlWriter(TextWriter writer, bool allowOnlyTwoDimensions)
	{
		this.allowOnlyTwoDimensions = allowOnlyTwoDimensions;
		this.writer = writer;
		parentStack = new Stack<SpatialType>();
		Reset();
	}

	protected override GeographyPosition OnLineTo(GeographyPosition position)
	{
		AddLineTo(position.Longitude, position.Latitude, position.Z, position.M);
		return position;
	}

	protected override GeometryPosition OnLineTo(GeometryPosition position)
	{
		AddLineTo(position.X, position.Y, position.Z, position.M);
		return position;
	}

	protected override SpatialType OnBeginGeography(SpatialType type)
	{
		BeginGeo(type);
		return type;
	}

	protected override SpatialType OnBeginGeometry(SpatialType type)
	{
		BeginGeo(type);
		return type;
	}

	protected override GeographyPosition OnBeginFigure(GeographyPosition position)
	{
		WriteFigureScope(position.Longitude, position.Latitude, position.Z, position.M);
		return position;
	}

	protected override GeometryPosition OnBeginFigure(GeometryPosition position)
	{
		WriteFigureScope(position.X, position.Y, position.Z, position.M);
		return position;
	}

	protected override void OnEndFigure()
	{
		EndFigure();
	}

	protected override void OnEndGeography()
	{
		EndGeo();
	}

	protected override void OnEndGeometry()
	{
		EndGeo();
	}

	protected override CoordinateSystem OnSetCoordinateSystem(CoordinateSystem coordinateSystem)
	{
		WriteCoordinateSystem(coordinateSystem);
		return coordinateSystem;
	}

	protected override void OnReset()
	{
		Reset();
	}

	private void WriteCoordinateSystem(CoordinateSystem coordinateSystem)
	{
		if (!coordinateSystemWritten)
		{
			writer.Write("SRID");
			writer.Write("=");
			writer.Write(coordinateSystem.Id);
			writer.Write(";");
			coordinateSystemWritten = true;
		}
	}

	private void Reset()
	{
		figureWritten = false;
		parentStack.Clear();
		shapeWritten = false;
		coordinateSystemWritten = false;
	}

	private void BeginGeo(SpatialType type)
	{
		SpatialType spatialType = ((parentStack.Count != 0) ? parentStack.Peek() : SpatialType.Unknown);
		if (spatialType == SpatialType.MultiPoint || spatialType == SpatialType.MultiLineString || spatialType == SpatialType.MultiPolygon || spatialType == SpatialType.Collection)
		{
			writer.Write(shapeWritten ? ", " : "(");
		}
		if (spatialType == SpatialType.Unknown || spatialType == SpatialType.Collection)
		{
			WriteTaggedText(type);
		}
		figureWritten = false;
		parentStack.Push(type);
	}

	private void AddLineTo(double x, double y, double? z, double? m)
	{
		writer.Write(", ");
		WritePoint(x, y, z, m);
	}

	private void EndFigure()
	{
		writer.Write(")");
	}

	private void WriteTaggedText(SpatialType type)
	{
		switch (type)
		{
		case SpatialType.Point:
			writer.Write("POINT");
			break;
		case SpatialType.LineString:
			writer.Write("LINESTRING");
			break;
		case SpatialType.Polygon:
			writer.Write("POLYGON");
			break;
		case SpatialType.Collection:
			shapeWritten = false;
			writer.Write("GEOMETRYCOLLECTION");
			break;
		case SpatialType.MultiPoint:
			shapeWritten = false;
			writer.Write("MULTIPOINT");
			break;
		case SpatialType.MultiLineString:
			shapeWritten = false;
			writer.Write("MULTILINESTRING");
			break;
		case SpatialType.MultiPolygon:
			shapeWritten = false;
			writer.Write("MULTIPOLYGON");
			break;
		case SpatialType.FullGlobe:
			writer.Write("FULLGLOBE");
			break;
		}
		if (type != SpatialType.FullGlobe)
		{
			writer.Write(" ");
		}
	}

	private void WriteFigureScope(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
	{
		if (figureWritten)
		{
			writer.Write(", ");
		}
		else if (parentStack.Peek() == SpatialType.Polygon)
		{
			writer.Write("(");
		}
		writer.Write("(");
		figureWritten = true;
		WritePoint(coordinate1, coordinate2, coordinate3, coordinate4);
	}

	private void EndGeo()
	{
		switch (parentStack.Pop())
		{
		case SpatialType.Point:
		case SpatialType.LineString:
			if (!figureWritten)
			{
				writer.Write("EMPTY");
			}
			break;
		case SpatialType.Polygon:
			writer.Write(figureWritten ? ")" : "EMPTY");
			break;
		case SpatialType.MultiPoint:
		case SpatialType.MultiLineString:
		case SpatialType.MultiPolygon:
		case SpatialType.Collection:
			writer.Write(shapeWritten ? ")" : "EMPTY");
			break;
		case SpatialType.FullGlobe:
			writer.Write(")");
			break;
		}
		shapeWritten = true;
		writer.Flush();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z, m are meaningful")]
	private void WritePoint(double x, double y, double? z, double? m)
	{
		writer.WriteRoundtrippable(x);
		writer.Write(" ");
		writer.WriteRoundtrippable(y);
		if (!allowOnlyTwoDimensions && z.HasValue)
		{
			writer.Write(" ");
			writer.WriteRoundtrippable(z.Value);
			if (!allowOnlyTwoDimensions && m.HasValue)
			{
				writer.Write(" ");
				writer.WriteRoundtrippable(m.Value);
			}
		}
		else if (!allowOnlyTwoDimensions && m.HasValue)
		{
			writer.Write(" ");
			writer.Write("NULL");
			writer.Write(" ");
			writer.Write(m.Value);
		}
	}
}
