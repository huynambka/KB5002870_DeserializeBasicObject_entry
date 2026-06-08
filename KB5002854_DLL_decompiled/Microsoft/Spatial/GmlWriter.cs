using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace Microsoft.Spatial;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml", Justification = "Gml is the common name for this format")]
internal sealed class GmlWriter : DrawBoth
{
	private XmlWriter writer;

	private Stack<SpatialType> parentStack;

	private bool coordinateSystemWritten;

	private CoordinateSystem currentCoordinateSystem;

	private bool figureWritten;

	private bool shouldWriteContainerWrapper;

	public GmlWriter(XmlWriter writer)
	{
		this.writer = writer;
		OnReset();
	}

	protected override SpatialType OnBeginGeography(SpatialType type)
	{
		BeginGeo(type);
		return type;
	}

	protected override GeographyPosition OnLineTo(GeographyPosition position)
	{
		WritePoint(position.Latitude, position.Longitude, position.Z, position.M);
		return position;
	}

	protected override void OnEndGeography()
	{
		EndGeo();
	}

	protected override SpatialType OnBeginGeometry(SpatialType type)
	{
		BeginGeo(type);
		return type;
	}

	protected override GeometryPosition OnLineTo(GeometryPosition position)
	{
		WritePoint(position.X, position.Y, position.Z, position.M);
		return position;
	}

	protected override void OnEndGeometry()
	{
		EndGeo();
	}

	protected override CoordinateSystem OnSetCoordinateSystem(CoordinateSystem coordinateSystem)
	{
		currentCoordinateSystem = coordinateSystem;
		return coordinateSystem;
	}

	protected override GeographyPosition OnBeginFigure(GeographyPosition position)
	{
		BeginFigure(position.Latitude, position.Longitude, position.Z, position.M);
		return position;
	}

	protected override GeometryPosition OnBeginFigure(GeometryPosition position)
	{
		BeginFigure(position.X, position.Y, position.Z, position.M);
		return position;
	}

	protected override void OnEndFigure()
	{
		if (parentStack.Peek() == SpatialType.Polygon)
		{
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}

	protected override void OnReset()
	{
		parentStack = new Stack<SpatialType>();
		coordinateSystemWritten = false;
		currentCoordinateSystem = null;
		figureWritten = false;
		shouldWriteContainerWrapper = false;
	}

	private void BeginFigure(double x, double y, double? z, double? m)
	{
		if (parentStack.Peek() == SpatialType.Polygon)
		{
			WriteStartElement(figureWritten ? "interior" : "exterior");
			WriteStartElement("LinearRing");
		}
		figureWritten = true;
		WritePoint(x, y, z, m);
	}

	private void BeginGeo(SpatialType type)
	{
		if (shouldWriteContainerWrapper)
		{
			switch (parentStack.Peek())
			{
			case SpatialType.MultiPoint:
				WriteStartElement("pointMembers");
				break;
			case SpatialType.MultiLineString:
				WriteStartElement("curveMembers");
				break;
			case SpatialType.MultiPolygon:
				WriteStartElement("surfaceMembers");
				break;
			case SpatialType.Collection:
				WriteStartElement("geometryMembers");
				break;
			}
			shouldWriteContainerWrapper = false;
		}
		figureWritten = false;
		parentStack.Push(type);
		switch (type)
		{
		case SpatialType.Point:
			WriteStartElement("Point");
			break;
		case SpatialType.LineString:
			WriteStartElement("LineString");
			break;
		case SpatialType.Polygon:
			WriteStartElement("Polygon");
			break;
		case SpatialType.MultiPoint:
			shouldWriteContainerWrapper = true;
			WriteStartElement("MultiPoint");
			break;
		case SpatialType.MultiLineString:
			shouldWriteContainerWrapper = true;
			WriteStartElement("MultiCurve");
			break;
		case SpatialType.MultiPolygon:
			shouldWriteContainerWrapper = true;
			WriteStartElement("MultiSurface");
			break;
		case SpatialType.Collection:
			shouldWriteContainerWrapper = true;
			WriteStartElement("MultiGeometry");
			break;
		case SpatialType.FullGlobe:
			writer.WriteStartElement("FullGlobe", "http://schemas.microsoft.com/sqlserver/2011/geography");
			break;
		default:
			throw new NotSupportedException(Strings.Validator_InvalidType(type));
		}
		WriteCoordinateSystem();
	}

	private void WriteStartElement(string elementName)
	{
		writer.WriteStartElement("gml", elementName, "http://www.opengis.net/gml");
	}

	private void WriteCoordinateSystem()
	{
		if (!coordinateSystemWritten && currentCoordinateSystem != null)
		{
			coordinateSystemWritten = true;
			string value = "http://www.opengis.net/def/crs/EPSG/0/" + currentCoordinateSystem.Id;
			writer.WriteAttributeString("gml", "srsName", "http://www.opengis.net/gml", value);
		}
	}

	private void WritePoint(double x, double y, double? z, double? m)
	{
		WriteStartElement("pos");
		writer.WriteValue(x);
		writer.WriteValue(" ");
		writer.WriteValue(y);
		if (z.HasValue)
		{
			writer.WriteValue(" ");
			writer.WriteValue(z.Value);
			if (m.HasValue)
			{
				writer.WriteValue(" ");
				writer.WriteValue(m.Value);
			}
		}
		else if (m.HasValue)
		{
			writer.WriteValue(" ");
			writer.WriteValue(double.NaN);
			writer.WriteValue(" ");
			writer.WriteValue(m.Value);
		}
		writer.WriteEndElement();
	}

	private void EndGeo()
	{
		switch (parentStack.Pop())
		{
		case SpatialType.MultiPoint:
		case SpatialType.MultiLineString:
		case SpatialType.MultiPolygon:
		case SpatialType.Collection:
			if (!shouldWriteContainerWrapper)
			{
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			shouldWriteContainerWrapper = false;
			break;
		case SpatialType.Point:
			if (!figureWritten)
			{
				WriteStartElement("pos");
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			break;
		case SpatialType.LineString:
			if (!figureWritten)
			{
				WriteStartElement("posList");
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			break;
		case SpatialType.Polygon:
		case SpatialType.FullGlobe:
			writer.WriteEndElement();
			break;
		case (SpatialType)8:
		case (SpatialType)9:
		case (SpatialType)10:
			break;
		}
	}
}
