using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal abstract class GeoJsonWriterBase : DrawBoth
{
	private readonly Stack<SpatialType> stack;

	private CoordinateSystem currentCoordinateSystem;

	private bool figureDrawn;

	private bool ShapeHasObjectScope
	{
		get
		{
			if (!IsTopLevel)
			{
				return stack.Peek() == SpatialType.Collection;
			}
			return true;
		}
	}

	private bool IsTopLevel => stack.Count == 0;

	private bool FigureHasArrayScope => stack.Peek() != SpatialType.Point;

	public GeoJsonWriterBase()
	{
		stack = new Stack<SpatialType>();
	}

	protected override GeographyPosition OnLineTo(GeographyPosition position)
	{
		WriteControlPoint(position.Longitude, position.Latitude, position.Z, position.M);
		return position;
	}

	protected override GeometryPosition OnLineTo(GeometryPosition position)
	{
		WriteControlPoint(position.X, position.Y, position.Z, position.M);
		return position;
	}

	protected override SpatialType OnBeginGeography(SpatialType type)
	{
		BeginShape(type, CoordinateSystem.DefaultGeography);
		return type;
	}

	protected override SpatialType OnBeginGeometry(SpatialType type)
	{
		BeginShape(type, CoordinateSystem.DefaultGeometry);
		return type;
	}

	protected override GeographyPosition OnBeginFigure(GeographyPosition position)
	{
		BeginFigure();
		WriteControlPoint(position.Longitude, position.Latitude, position.Z, position.M);
		return position;
	}

	protected override GeometryPosition OnBeginFigure(GeometryPosition position)
	{
		BeginFigure();
		WriteControlPoint(position.X, position.Y, position.Z, position.M);
		return position;
	}

	protected override void OnEndFigure()
	{
		EndFigure();
	}

	protected override void OnEndGeography()
	{
		EndShape();
	}

	protected override void OnEndGeometry()
	{
		EndShape();
	}

	protected override CoordinateSystem OnSetCoordinateSystem(CoordinateSystem coordinateSystem)
	{
		SetCoordinateSystem(coordinateSystem);
		return coordinateSystem;
	}

	protected override void OnReset()
	{
		Reset();
	}

	protected abstract void AddPropertyName(string name);

	protected abstract void AddValue(string value);

	protected abstract void AddValue(double value);

	protected abstract void StartObjectScope();

	protected abstract void StartArrayScope();

	protected abstract void EndObjectScope();

	protected abstract void EndArrayScope();

	protected virtual void Reset()
	{
		stack.Clear();
		currentCoordinateSystem = null;
	}

	private static string GetSpatialTypeName(SpatialType type)
	{
		return type switch
		{
			SpatialType.Point => "Point", 
			SpatialType.LineString => "LineString", 
			SpatialType.Polygon => "Polygon", 
			SpatialType.MultiPoint => "MultiPoint", 
			SpatialType.MultiLineString => "MultiLineString", 
			SpatialType.MultiPolygon => "MultiPolygon", 
			SpatialType.Collection => "GeometryCollection", 
			_ => throw new NotImplementedException(), 
		};
	}

	private static string GetDataName(SpatialType type)
	{
		switch (type)
		{
		case SpatialType.Point:
		case SpatialType.LineString:
		case SpatialType.Polygon:
		case SpatialType.MultiPoint:
		case SpatialType.MultiLineString:
		case SpatialType.MultiPolygon:
			return "coordinates";
		case SpatialType.Collection:
			return "geometries";
		default:
			throw new NotImplementedException();
		}
	}

	private static bool TypeHasArrayScope(SpatialType type)
	{
		if (type != SpatialType.Point)
		{
			return type != SpatialType.LineString;
		}
		return false;
	}

	private void SetCoordinateSystem(CoordinateSystem coordinateSystem)
	{
		currentCoordinateSystem = coordinateSystem;
	}

	private void BeginShape(SpatialType type, CoordinateSystem defaultCoordinateSystem)
	{
		if (currentCoordinateSystem == null)
		{
			currentCoordinateSystem = defaultCoordinateSystem;
		}
		if (ShapeHasObjectScope)
		{
			WriteShapeHeader(type);
		}
		if (TypeHasArrayScope(type))
		{
			StartArrayScope();
		}
		stack.Push(type);
		figureDrawn = false;
	}

	private void WriteShapeHeader(SpatialType type)
	{
		StartObjectScope();
		AddPropertyName("type");
		AddValue(GetSpatialTypeName(type));
		AddPropertyName(GetDataName(type));
	}

	private void BeginFigure()
	{
		if (FigureHasArrayScope)
		{
			StartArrayScope();
		}
		figureDrawn = true;
	}

	private void WriteControlPoint(double first, double second, double? z, double? m)
	{
		StartArrayScope();
		AddValue(first);
		AddValue(second);
		if (z.HasValue)
		{
			AddValue(z.Value);
			if (m.HasValue)
			{
				AddValue(m.Value);
			}
		}
		else if (m.HasValue)
		{
			AddValue(null);
			AddValue(m.Value);
		}
		EndArrayScope();
	}

	private void EndFigure()
	{
		if (FigureHasArrayScope)
		{
			EndArrayScope();
		}
	}

	private void EndShape()
	{
		SpatialType type = stack.Pop();
		if (TypeHasArrayScope(type))
		{
			EndArrayScope();
		}
		else if (!figureDrawn)
		{
			StartArrayScope();
			EndArrayScope();
		}
		if (IsTopLevel)
		{
			WriteCrs();
		}
		if (ShapeHasObjectScope)
		{
			EndObjectScope();
		}
	}

	[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "Microsoft.Spatial.JsonWriter.WriteQuotedString(System.String)", Justification = "Values have no localized content.")]
	private void WriteCrs()
	{
		AddPropertyName("crs");
		StartObjectScope();
		AddPropertyName("type");
		AddValue("name");
		AddPropertyName("properties");
		StartObjectScope();
		AddPropertyName("name");
		AddValue("EPSG" + ':' + currentCoordinateSystem.Id);
		EndObjectScope();
		EndObjectScope();
	}
}
