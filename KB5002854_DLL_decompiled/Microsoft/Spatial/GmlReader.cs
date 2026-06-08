using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Spatial;

internal class GmlReader : SpatialReader<XmlReader>
{
	private class Parser
	{
		private static readonly char[] coordinateDelimiter = new char[4] { ' ', '\t', '\r', '\n' };

		private static readonly Dictionary<string, string> skippableElements = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			{ "name", "name" },
			{ "description", "description" },
			{ "metaDataProperty", "metaDataProperty" },
			{ "descriptionReference", "descriptionReference" },
			{ "identifier", "identifier" }
		};

		private readonly string gmlNamespace;

		private readonly string fullGlobeNamespace;

		private readonly TypeWashedPipeline pipeline;

		private readonly XmlReader reader;

		private int points;

		internal Parser(XmlReader reader, TypeWashedPipeline pipeline)
		{
			this.reader = reader;
			this.pipeline = pipeline;
			XmlNameTable nameTable = this.reader.NameTable;
			gmlNamespace = nameTable.Add("http://www.opengis.net/gml");
			fullGlobeNamespace = nameTable.Add("http://schemas.microsoft.com/sqlserver/2011/geography");
		}

		public void Read()
		{
			ParseGmlGeometry(readCoordinateSystem: true);
		}

		private void ParseGmlGeometry(bool readCoordinateSystem)
		{
			if (!reader.IsStartElement())
			{
				throw new FormatException(Strings.GmlReader_ExpectReaderAtElement);
			}
			if (object.ReferenceEquals(reader.NamespaceURI, gmlNamespace))
			{
				ReadAttributes(readCoordinateSystem);
				switch (reader.LocalName)
				{
				case "Point":
					ParseGmlPointShape();
					break;
				case "LineString":
					ParseGmlLineStringShape();
					break;
				case "Polygon":
					ParseGmlPolygonShape();
					break;
				case "MultiPoint":
					ParseGmlMultiPointShape();
					break;
				case "MultiCurve":
					ParseGmlMultiCurveShape();
					break;
				case "MultiSurface":
					ParseGmlMultiSurfaceShape();
					break;
				case "MultiGeometry":
					ParseGmlMultiGeometryShape();
					break;
				default:
					throw new FormatException(Strings.GmlReader_InvalidSpatialType(reader.LocalName));
				}
			}
			else
			{
				if (!object.ReferenceEquals(reader.NamespaceURI, fullGlobeNamespace) || !reader.LocalName.Equals("FullGlobe"))
				{
					throw new FormatException(Strings.GmlReader_ExpectReaderAtElement);
				}
				ReadAttributes(readCoordinateSystem);
				ParseGmlFullGlobeElement();
			}
		}

		private void ReadAttributes(bool expectSrsName)
		{
			bool flag = false;
			reader.MoveToContent();
			if (reader.MoveToFirstAttribute())
			{
				do
				{
					if (reader.NamespaceURI.Equals("http://www.w3.org/2000/xmlns/", StringComparison.Ordinal))
					{
						continue;
					}
					string localName = reader.LocalName;
					switch (localName)
					{
					case "srsName":
					{
						if (!expectSrsName)
						{
							reader.MoveToElement();
							throw new FormatException(Strings.GmlReader_InvalidAttribute(localName, reader.Name));
						}
						string value = reader.Value;
						if (value.StartsWith("http://www.opengis.net/def/crs/EPSG/0/", StringComparison.Ordinal))
						{
							int value2 = XmlConvert.ToInt32(value.Substring("http://www.opengis.net/def/crs/EPSG/0/".Length));
							pipeline.SetCoordinateSystem(value2);
							flag = true;
							break;
						}
						throw new FormatException(Strings.GmlReader_InvalidSrsName("http://www.opengis.net/def/crs/EPSG/0/"));
					}
					default:
						reader.MoveToElement();
						throw new FormatException(Strings.GmlReader_InvalidAttribute(localName, reader.Name));
					case "axisLabels":
					case "uomLabels":
					case "count":
					case "id":
						break;
					}
				}
				while (reader.MoveToNextAttribute());
				reader.MoveToElement();
			}
			if (expectSrsName && !flag)
			{
				pipeline.SetCoordinateSystem(null);
			}
		}

		private void ParseGmlPointShape()
		{
			pipeline.BeginGeo(SpatialType.Point);
			PrepareFigure();
			ParseGmlPointElement(allowEmpty: true);
			EndFigure();
			pipeline.EndGeo();
		}

		private void ParseGmlLineStringShape()
		{
			pipeline.BeginGeo(SpatialType.LineString);
			PrepareFigure();
			ParseGmlLineString();
			EndFigure();
			pipeline.EndGeo();
		}

		private void ParseGmlPolygonShape()
		{
			pipeline.BeginGeo(SpatialType.Polygon);
			if (ReadStartOrEmptyElement("Polygon"))
			{
				ReadSkippableElements();
				if (!IsEndElement("Polygon"))
				{
					PrepareFigure();
					ParseGmlRingElement("exterior");
					EndFigure();
					ReadSkippableElements();
					while (IsStartElement("interior"))
					{
						PrepareFigure();
						ParseGmlRingElement("interior");
						EndFigure();
						ReadSkippableElements();
					}
				}
				ReadSkippableElements();
				ReadEndElement();
			}
			pipeline.EndGeo();
		}

		private void ParseGmlMultiPointShape()
		{
			pipeline.BeginGeo(SpatialType.MultiPoint);
			ParseMultiItemElement("MultiPoint", "pointMember", "pointMembers", ParseGmlPointShape);
			pipeline.EndGeo();
		}

		private void ParseGmlMultiCurveShape()
		{
			pipeline.BeginGeo(SpatialType.MultiLineString);
			ParseMultiItemElement("MultiCurve", "curveMember", "curveMembers", ParseGmlLineStringShape);
			pipeline.EndGeo();
		}

		private void ParseGmlMultiSurfaceShape()
		{
			pipeline.BeginGeo(SpatialType.MultiPolygon);
			ParseMultiItemElement("MultiSurface", "surfaceMember", "surfaceMembers", ParseGmlPolygonShape);
			pipeline.EndGeo();
		}

		private void ParseGmlMultiGeometryShape()
		{
			pipeline.BeginGeo(SpatialType.Collection);
			ParseMultiItemElement("MultiGeometry", "geometryMember", "geometryMembers", delegate
			{
				ParseGmlGeometry(readCoordinateSystem: false);
			});
			pipeline.EndGeo();
		}

		private void ParseGmlFullGlobeElement()
		{
			pipeline.BeginGeo(SpatialType.FullGlobe);
			if (ReadStartOrEmptyElement("FullGlobe") && IsEndElement("FullGlobe"))
			{
				ReadEndElement();
			}
			pipeline.EndGeo();
		}

		private void ParseGmlPointElement(bool allowEmpty)
		{
			if (ReadStartOrEmptyElement("Point"))
			{
				ReadSkippableElements();
				ParseGmlPosElement(allowEmpty);
				ReadSkippableElements();
				ReadEndElement();
			}
		}

		private void ParseGmlLineString()
		{
			if (ReadStartOrEmptyElement("LineString"))
			{
				ReadSkippableElements();
				if (IsPosListStart())
				{
					ParsePosList(allowEmpty: false);
				}
				else
				{
					ParseGmlPosListElement(allowEmpty: true);
				}
				ReadSkippableElements();
				ReadEndElement();
			}
		}

		private void ParseGmlRingElement(string ringTag)
		{
			if (ReadStartOrEmptyElement(ringTag))
			{
				if (!IsEndElement(ringTag))
				{
					ParseGmlLinearRingElement();
				}
				ReadEndElement();
			}
		}

		private void ParseGmlLinearRingElement()
		{
			if (ReadStartOrEmptyElement("LinearRing"))
			{
				if (IsEndElement("LinearRing"))
				{
					throw new FormatException(Strings.GmlReader_EmptyRingsNotAllowed);
				}
				if (IsPosListStart())
				{
					ParsePosList(allowEmpty: false);
				}
				else
				{
					ParseGmlPosListElement(allowEmpty: false);
				}
				ReadEndElement();
			}
		}

		private void ParseMultiItemElement(string header, string member, string members, Action parseItem)
		{
			if (!ReadStartOrEmptyElement(header))
			{
				return;
			}
			ReadSkippableElements();
			if (!IsEndElement(header))
			{
				while (IsStartElement(member))
				{
					if (ReadStartOrEmptyElement(member) && !IsEndElement(member))
					{
						parseItem();
						ReadEndElement();
						ReadSkippableElements();
					}
				}
				if (IsStartElement(members) && ReadStartOrEmptyElement(members))
				{
					while (reader.IsStartElement())
					{
						parseItem();
					}
					ReadEndElement();
				}
			}
			ReadSkippableElements();
			ReadEndElement();
		}

		private void ParseGmlPosElement(bool allowEmpty)
		{
			ReadAttributes(expectSrsName: false);
			if (ReadStartOrEmptyElement("pos"))
			{
				double[] array = ReadContentAsDoubleArray();
				if (array.Length != 0)
				{
					if (array.Length < 2)
					{
						throw new FormatException(Strings.GmlReader_PosNeedTwoNumbers);
					}
					AddPoint(array[0], array[1], (array.Length > 2) ? new double?(array[2]) : ((double?)null), (array.Length > 3) ? new double?(array[3]) : ((double?)null));
				}
				else if (!allowEmpty)
				{
					throw new FormatException(Strings.GmlReader_PosNeedTwoNumbers);
				}
				ReadEndElement();
			}
			else if (!allowEmpty)
			{
				throw new FormatException(Strings.GmlReader_PosNeedTwoNumbers);
			}
		}

		private void ParsePosList(bool allowEmpty)
		{
			do
			{
				if (IsStartElement("pos"))
				{
					ParseGmlPosElement(allowEmpty);
				}
				else
				{
					ParseGmlPointPropertyElement(allowEmpty);
				}
			}
			while (IsPosListStart());
		}

		private void ParseGmlPointPropertyElement(bool allowEmpty)
		{
			if (ReadStartOrEmptyElement("pointProperty"))
			{
				ParseGmlPointElement(allowEmpty);
				ReadEndElement();
			}
		}

		private void ParseGmlPosListElement(bool allowEmpty)
		{
			if (ReadStartOrEmptyElement("posList"))
			{
				if (!IsEndElement("posList"))
				{
					double[] array = ReadContentAsDoubleArray();
					if (array.Length == 0)
					{
						throw new FormatException(Strings.GmlReader_PosListNeedsEvenCount);
					}
					if (array.Length % 2 != 0)
					{
						throw new FormatException(Strings.GmlReader_PosListNeedsEvenCount);
					}
					for (int i = 0; i < array.Length; i += 2)
					{
						AddPoint(array[i], array[i + 1], null, null);
					}
				}
				else if (!allowEmpty)
				{
					throw new FormatException(Strings.GmlReader_PosListNeedsEvenCount);
				}
				ReadEndElement();
			}
			else if (!allowEmpty)
			{
				throw new FormatException(Strings.GmlReader_PosListNeedsEvenCount);
			}
		}

		private double[] ReadContentAsDoubleArray()
		{
			string[] array = reader.ReadContentAsString().Split(coordinateDelimiter, StringSplitOptions.RemoveEmptyEntries);
			double[] array2 = new double[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = XmlConvert.ToDouble(array[i]);
			}
			return array2;
		}

		private bool ReadStartOrEmptyElement(string element)
		{
			bool isEmptyElement = reader.IsEmptyElement;
			if (element != "FullGlobe")
			{
				reader.ReadStartElement(element, gmlNamespace);
			}
			else
			{
				reader.ReadStartElement(element, "http://schemas.microsoft.com/sqlserver/2011/geography");
			}
			return !isEmptyElement;
		}

		private bool IsStartElement(string element)
		{
			return reader.IsStartElement(element, gmlNamespace);
		}

		private bool IsEndElement(string element)
		{
			reader.MoveToContent();
			if (reader.NodeType == XmlNodeType.EndElement)
			{
				return reader.LocalName.Equals(element, StringComparison.Ordinal);
			}
			return false;
		}

		private void ReadEndElement()
		{
			reader.MoveToContent();
			if (reader.NodeType != XmlNodeType.EndElement)
			{
				throw new FormatException(Strings.GmlReader_UnexpectedElement(reader.Name));
			}
			reader.ReadEndElement();
		}

		private void ReadSkippableElements()
		{
			bool flag = true;
			while (flag)
			{
				reader.MoveToContent();
				if (reader.NodeType == XmlNodeType.Element && object.ReferenceEquals(reader.NamespaceURI, gmlNamespace))
				{
					string localName = reader.LocalName;
					flag = skippableElements.ContainsKey(localName);
				}
				else
				{
					flag = false;
				}
				if (flag)
				{
					reader.Skip();
				}
			}
		}

		private bool IsPosListStart()
		{
			if (!IsStartElement("pos"))
			{
				return IsStartElement("pointProperty");
			}
			return true;
		}

		private void PrepareFigure()
		{
			points = 0;
		}

		private void AddPoint(double x, double y, double? z, double? m)
		{
			if (z.HasValue && double.IsNaN(z.Value))
			{
				z = null;
			}
			if (m.HasValue && double.IsNaN(m.Value))
			{
				m = null;
			}
			if (points == 0)
			{
				pipeline.BeginFigure(x, y, z, m);
			}
			else
			{
				pipeline.LineTo(x, y, z, m);
			}
			points++;
		}

		private void EndFigure()
		{
			if (points > 0)
			{
				pipeline.EndFigure();
			}
		}
	}

	public GmlReader(SpatialPipeline destination)
		: base(destination)
	{
	}

	protected override void ReadGeographyImplementation(XmlReader input)
	{
		new Parser(input, new TypeWashedToGeographyLatLongPipeline(base.Destination)).Read();
	}

	protected override void ReadGeometryImplementation(XmlReader input)
	{
		new Parser(input, new TypeWashedToGeometryPipeline(base.Destination)).Read();
	}
}
