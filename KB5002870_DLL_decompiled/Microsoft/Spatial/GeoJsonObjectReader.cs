using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Spatial;

internal class GeoJsonObjectReader : SpatialReader<IDictionary<string, object>>
{
	private class SendToTypeWashedPipeline
	{
		private TypeWashedPipeline pipeline;

		internal SendToTypeWashedPipeline(TypeWashedPipeline pipeline)
		{
			this.pipeline = pipeline;
		}

		internal void SendToPipeline(IDictionary<string, object> members, bool requireSetCoordinates)
		{
			SpatialType spatialType = GetSpatialType(members);
			if (!TryGetCoordinateSystemId(members, out var epsgId))
			{
				epsgId = null;
			}
			if (requireSetCoordinates || epsgId.HasValue)
			{
				pipeline.SetCoordinateSystem(epsgId);
			}
			string memberName = ((spatialType != SpatialType.Collection) ? "coordinates" : "geometries");
			IEnumerable memberValueAsJsonArray = GetMemberValueAsJsonArray(members, memberName);
			SendShape(spatialType, memberValueAsJsonArray);
		}

		private static void SendArrayOfArray(IEnumerable array, Action<IEnumerable> send)
		{
			foreach (object item in array)
			{
				IEnumerable obj = ValueAsJsonArray(item);
				send(obj);
			}
		}

		private static double? ValueAsNullableDouble(object value)
		{
			if (value != null)
			{
				return ValueAsDouble(value);
			}
			return null;
		}

		private static double ValueAsDouble(object value)
		{
			if (value == null)
			{
				throw new FormatException(Strings.GeoJsonReader_InvalidNullElement);
			}
			if (value is string || value is IDictionary<string, object> || value is IEnumerable || value is bool)
			{
				throw new FormatException(Strings.GeoJsonReader_ExpectedNumeric);
			}
			return Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}

		private static IEnumerable ValueAsJsonArray(object value)
		{
			if (value == null)
			{
				return null;
			}
			if (value is string)
			{
				throw new FormatException(Strings.GeoJsonReader_ExpectedArray);
			}
			if (value is IDictionary || value is IDictionary<string, object>)
			{
				throw new FormatException(Strings.GeoJsonReader_ExpectedArray);
			}
			if (value is IEnumerable result)
			{
				return result;
			}
			throw new FormatException(Strings.GeoJsonReader_ExpectedArray);
		}

		private static IDictionary<string, object> ValueAsJsonObject(object value)
		{
			if (value == null)
			{
				return null;
			}
			if (value is IDictionary<string, object> result)
			{
				return result;
			}
			throw new FormatException(Strings.JsonReaderExtensions_CannotReadValueAsJsonObject(value));
		}

		private static string ValueAsString(string propertyName, object value)
		{
			if (value == null)
			{
				return null;
			}
			if (value is string result)
			{
				return result;
			}
			throw new FormatException(Strings.JsonReaderExtensions_CannotReadPropertyValueAsString(value, propertyName));
		}

		private static SpatialType GetSpatialType(IDictionary<string, object> geoJsonObject)
		{
			if (geoJsonObject.TryGetValue("type", out var value))
			{
				return ReadTypeName(ValueAsString("type", value));
			}
			throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember("type"));
		}

		private static bool TryGetCoordinateSystemId(IDictionary<string, object> geoJsonObject, out int? epsgId)
		{
			if (!geoJsonObject.TryGetValue("crs", out var value))
			{
				epsgId = null;
				return false;
			}
			IDictionary<string, object> crsJsonObject = ValueAsJsonObject(value);
			epsgId = GetCoordinateSystemIdFromCrs(crsJsonObject);
			return true;
		}

		private static int GetCoordinateSystemIdFromCrs(IDictionary<string, object> crsJsonObject)
		{
			if (!crsJsonObject.TryGetValue("type", out var value))
			{
				throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember("type"));
			}
			string text = ValueAsString("type", value);
			if (!string.Equals(text, "name", StringComparison.Ordinal))
			{
				throw new FormatException(Strings.GeoJsonReader_InvalidCrsType(text));
			}
			if (!crsJsonObject.TryGetValue("properties", out var value2))
			{
				throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember("properties"));
			}
			IDictionary<string, object> dictionary = ValueAsJsonObject(value2);
			if (!dictionary.TryGetValue("name", out var value3))
			{
				throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember("name"));
			}
			string text2 = ValueAsString("name", value3);
			int length = "EPSG".Length;
			if (text2 == null || !text2.StartsWith("EPSG", StringComparison.Ordinal) || text2.Length == length || text2[length] != ':' || !int.TryParse(text2.Substring(length + 1), out var result))
			{
				throw new FormatException(Strings.GeoJsonReader_InvalidCrsName(text2));
			}
			return result;
		}

		private static IEnumerable GetMemberValueAsJsonArray(IDictionary<string, object> geoJsonObject, string memberName)
		{
			if (geoJsonObject.TryGetValue(memberName, out var value))
			{
				return ValueAsJsonArray(value);
			}
			throw new FormatException(Strings.GeoJsonReader_MissingRequiredMember(memberName));
		}

		private static bool EnumerableAny(IEnumerable enumerable)
		{
			IEnumerator enumerator = enumerable.GetEnumerator();
			return enumerator.MoveNext();
		}

		private static SpatialType ReadTypeName(string typeName)
		{
			return typeName switch
			{
				"Point" => SpatialType.Point, 
				"LineString" => SpatialType.LineString, 
				"Polygon" => SpatialType.Polygon, 
				"MultiPoint" => SpatialType.MultiPoint, 
				"MultiLineString" => SpatialType.MultiLineString, 
				"MultiPolygon" => SpatialType.MultiPolygon, 
				"GeometryCollection" => SpatialType.Collection, 
				_ => throw new FormatException(Strings.GeoJsonReader_InvalidTypeName(typeName)), 
			};
		}

		private void SendShape(SpatialType spatialType, IEnumerable contentMembers)
		{
			pipeline.BeginGeo(spatialType);
			SendCoordinates(spatialType, contentMembers);
			pipeline.EndGeo();
		}

		private void SendCoordinates(SpatialType spatialType, IEnumerable contentMembers)
		{
			if (!EnumerableAny(contentMembers))
			{
				return;
			}
			switch (spatialType)
			{
			case SpatialType.Point:
				SendPoint(contentMembers);
				break;
			case SpatialType.LineString:
				SendLineString(contentMembers);
				break;
			case SpatialType.Polygon:
				SendPolygon(contentMembers);
				break;
			case SpatialType.MultiPoint:
				SendMultiShape(SpatialType.Point, contentMembers);
				break;
			case SpatialType.MultiLineString:
				SendMultiShape(SpatialType.LineString, contentMembers);
				break;
			case SpatialType.MultiPolygon:
				SendMultiShape(SpatialType.Polygon, contentMembers);
				break;
			case SpatialType.Collection:
			{
				foreach (IDictionary<string, object> contentMember in contentMembers)
				{
					SendToPipeline(contentMember, requireSetCoordinates: false);
				}
				break;
			}
			}
		}

		private void SendPoint(IEnumerable coordinates)
		{
			SendPosition(coordinates, first: true);
			pipeline.EndFigure();
		}

		private void SendLineString(IEnumerable coordinates)
		{
			SendPositionArray(coordinates);
		}

		private void SendPolygon(IEnumerable coordinates)
		{
			SendArrayOfArray(coordinates, delegate(IEnumerable positionArray)
			{
				SendPositionArray(positionArray);
			});
		}

		private void SendMultiShape(SpatialType containedSpatialType, IEnumerable coordinates)
		{
			SendArrayOfArray(coordinates, delegate(IEnumerable containedShapeCoordinates)
			{
				SendShape(containedSpatialType, containedShapeCoordinates);
			});
		}

		private void SendPositionArray(IEnumerable positionArray)
		{
			bool first = true;
			SendArrayOfArray(positionArray, delegate(IEnumerable array)
			{
				SendPosition(array, first);
				if (first)
				{
					first = false;
				}
			});
			pipeline.EndFigure();
		}

		private void SendPosition(IEnumerable positionElements, bool first)
		{
			int num = 0;
			double coordinate = 0.0;
			double coordinate2 = 0.0;
			double? coordinate3 = null;
			double? coordinate4 = null;
			foreach (object positionElement in positionElements)
			{
				num++;
				switch (num)
				{
				case 1:
					coordinate = ValueAsDouble(positionElement);
					break;
				case 2:
					coordinate2 = ValueAsDouble(positionElement);
					break;
				case 3:
					coordinate3 = ValueAsNullableDouble(positionElement);
					break;
				case 4:
					coordinate4 = ValueAsNullableDouble(positionElement);
					break;
				}
			}
			if (num < 2 || num > 4)
			{
				throw new FormatException(Strings.GeoJsonReader_InvalidPosition);
			}
			if (first)
			{
				pipeline.BeginFigure(coordinate, coordinate2, coordinate3, coordinate4);
			}
			else
			{
				pipeline.LineTo(coordinate, coordinate2, coordinate3, coordinate4);
			}
		}
	}

	internal GeoJsonObjectReader(SpatialPipeline destination)
		: base(destination)
	{
	}

	protected override void ReadGeographyImplementation(IDictionary<string, object> input)
	{
		TypeWashedPipeline pipeline = new TypeWashedToGeographyLongLatPipeline(base.Destination);
		new SendToTypeWashedPipeline(pipeline).SendToPipeline(input, requireSetCoordinates: true);
	}

	protected override void ReadGeometryImplementation(IDictionary<string, object> input)
	{
		TypeWashedPipeline pipeline = new TypeWashedToGeometryPipeline(base.Destination);
		new SendToTypeWashedPipeline(pipeline).SendToPipeline(input, requireSetCoordinates: true);
	}
}
