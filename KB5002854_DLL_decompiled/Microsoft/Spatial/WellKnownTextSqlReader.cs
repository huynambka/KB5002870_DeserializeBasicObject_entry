using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Spatial;

internal class WellKnownTextSqlReader : SpatialReader<TextReader>
{
	private class Parser
	{
		private readonly bool allowOnlyTwoDimensions;

		private readonly TextLexerBase lexer;

		private readonly TypeWashedPipeline pipeline;

		public Parser(TextReader reader, TypeWashedPipeline pipeline, bool allowOnlyTwoDimensions)
		{
			lexer = new WellKnownTextLexer(reader);
			this.pipeline = pipeline;
			this.allowOnlyTwoDimensions = allowOnlyTwoDimensions;
		}

		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", Justification = "Literals should not be localized")]
		public void Read()
		{
			ParseSRID();
			ParseTaggedText();
		}

		private bool IsTokenMatch(WellKnownTextTokenType type, string text)
		{
			return lexer.CurrentToken.MatchToken((int)type, text, StringComparison.OrdinalIgnoreCase);
		}

		private bool NextToken()
		{
			while (lexer.Next())
			{
				if (!lexer.CurrentToken.MatchToken(8, string.Empty, StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}

		private void ParseCollectionText()
		{
			if (!ReadEmptySet())
			{
				ReadToken(WellKnownTextTokenType.LeftParen, null);
				ParseTaggedText();
				while (ReadOptionalToken(WellKnownTextTokenType.Comma, null))
				{
					ParseTaggedText();
				}
				ReadToken(WellKnownTextTokenType.RightParen, null);
			}
		}

		private void ParseLineStringText()
		{
			if (!ReadEmptySet())
			{
				ReadToken(WellKnownTextTokenType.LeftParen, null);
				ParsePoint(firstFigure: true);
				while (ReadOptionalToken(WellKnownTextTokenType.Comma, null))
				{
					ParsePoint(firstFigure: false);
				}
				ReadToken(WellKnownTextTokenType.RightParen, null);
				pipeline.EndFigure();
			}
		}

		private void ParseMultiGeoText(SpatialType innerType, Action innerReader)
		{
			if (!ReadEmptySet())
			{
				ReadToken(WellKnownTextTokenType.LeftParen, null);
				pipeline.BeginGeo(innerType);
				innerReader();
				pipeline.EndGeo();
				while (ReadOptionalToken(WellKnownTextTokenType.Comma, null))
				{
					pipeline.BeginGeo(innerType);
					innerReader();
					pipeline.EndGeo();
				}
				ReadToken(WellKnownTextTokenType.RightParen, null);
			}
		}

		private void ParsePoint(bool firstFigure)
		{
			double coordinate = ReadDouble();
			double coordinate2 = ReadDouble();
			if (TryReadOptionalNullableDouble(out var value) && allowOnlyTwoDimensions)
			{
				throw new FormatException(Strings.WellKnownText_TooManyDimensions);
			}
			if (TryReadOptionalNullableDouble(out var value2) && allowOnlyTwoDimensions)
			{
				throw new FormatException(Strings.WellKnownText_TooManyDimensions);
			}
			if (firstFigure)
			{
				pipeline.BeginFigure(coordinate, coordinate2, value, value2);
			}
			else
			{
				pipeline.LineTo(coordinate, coordinate2, value, value2);
			}
		}

		private void ParsePointText()
		{
			if (!ReadEmptySet())
			{
				ReadToken(WellKnownTextTokenType.LeftParen, null);
				ParsePoint(firstFigure: true);
				ReadToken(WellKnownTextTokenType.RightParen, null);
				pipeline.EndFigure();
			}
		}

		private void ParsePolygonText()
		{
			if (!ReadEmptySet())
			{
				ReadToken(WellKnownTextTokenType.LeftParen, null);
				ParseLineStringText();
				while (ReadOptionalToken(WellKnownTextTokenType.Comma, null))
				{
					ParseLineStringText();
				}
				ReadToken(WellKnownTextTokenType.RightParen, null);
			}
		}

		private void ParseSRID()
		{
			if (ReadOptionalToken(WellKnownTextTokenType.Text, "SRID"))
			{
				ReadToken(WellKnownTextTokenType.Equals, null);
				pipeline.SetCoordinateSystem(ReadInteger());
				ReadToken(WellKnownTextTokenType.Semicolon, null);
			}
			else
			{
				pipeline.SetCoordinateSystem(null);
			}
		}

		private void ParseTaggedText()
		{
			if (!NextToken())
			{
				throw new FormatException(Strings.WellKnownText_UnknownTaggedText(string.Empty));
			}
			switch (lexer.CurrentToken.Text.ToUpperInvariant())
			{
			case "POINT":
				pipeline.BeginGeo(SpatialType.Point);
				ParsePointText();
				pipeline.EndGeo();
				break;
			case "LINESTRING":
				pipeline.BeginGeo(SpatialType.LineString);
				ParseLineStringText();
				pipeline.EndGeo();
				break;
			case "POLYGON":
				pipeline.BeginGeo(SpatialType.Polygon);
				ParsePolygonText();
				pipeline.EndGeo();
				break;
			case "MULTIPOINT":
				pipeline.BeginGeo(SpatialType.MultiPoint);
				ParseMultiGeoText(SpatialType.Point, ParsePointText);
				pipeline.EndGeo();
				break;
			case "MULTILINESTRING":
				pipeline.BeginGeo(SpatialType.MultiLineString);
				ParseMultiGeoText(SpatialType.LineString, ParseLineStringText);
				pipeline.EndGeo();
				break;
			case "MULTIPOLYGON":
				pipeline.BeginGeo(SpatialType.MultiPolygon);
				ParseMultiGeoText(SpatialType.Polygon, ParsePolygonText);
				pipeline.EndGeo();
				break;
			case "GEOMETRYCOLLECTION":
				pipeline.BeginGeo(SpatialType.Collection);
				ParseCollectionText();
				pipeline.EndGeo();
				break;
			case "FULLGLOBE":
				pipeline.BeginGeo(SpatialType.FullGlobe);
				pipeline.EndGeo();
				break;
			default:
				throw new FormatException(Strings.WellKnownText_UnknownTaggedText(lexer.CurrentToken.Text));
			}
		}

		private double ReadDouble()
		{
			StringBuilder stringBuilder = new StringBuilder();
			ReadToken(WellKnownTextTokenType.Number, null);
			stringBuilder.Append(lexer.CurrentToken.Text);
			if (ReadOptionalToken(WellKnownTextTokenType.Period, null))
			{
				stringBuilder.Append(".");
				ReadToken(WellKnownTextTokenType.Number, null);
				stringBuilder.Append(lexer.CurrentToken.Text);
			}
			return double.Parse(stringBuilder.ToString(), CultureInfo.InvariantCulture);
		}

		private bool ReadEmptySet()
		{
			return ReadOptionalToken(WellKnownTextTokenType.Text, "EMPTY");
		}

		private int ReadInteger()
		{
			ReadToken(WellKnownTextTokenType.Number, null);
			return XmlConvert.ToInt32(lexer.CurrentToken.Text);
		}

		private bool TryReadOptionalNullableDouble(out double? value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (ReadOptionalToken(WellKnownTextTokenType.Number, null))
			{
				stringBuilder.Append(lexer.CurrentToken.Text);
				if (ReadOptionalToken(WellKnownTextTokenType.Period, null))
				{
					stringBuilder.Append(".");
					ReadToken(WellKnownTextTokenType.Number, null);
					stringBuilder.Append(lexer.CurrentToken.Text);
				}
				value = double.Parse(stringBuilder.ToString(), CultureInfo.InvariantCulture);
				return true;
			}
			value = null;
			return ReadOptionalToken(WellKnownTextTokenType.Text, "NULL");
		}

		private bool ReadOptionalToken(WellKnownTextTokenType expectedTokenType, string expectedTokenText)
		{
			LexerToken token;
			while (lexer.Peek(out token))
			{
				if (token.MatchToken(8, null, StringComparison.OrdinalIgnoreCase))
				{
					lexer.Next();
					continue;
				}
				if (token.MatchToken((int)expectedTokenType, expectedTokenText, StringComparison.OrdinalIgnoreCase))
				{
					lexer.Next();
					return true;
				}
				return false;
			}
			return false;
		}

		private void ReadToken(WellKnownTextTokenType type, string text)
		{
			if (!NextToken() || !IsTokenMatch(type, text))
			{
				throw new FormatException(Strings.WellKnownText_UnexpectedToken(type, text, lexer.CurrentToken));
			}
		}
	}

	private bool allowOnlyTwoDimensions;

	public WellKnownTextSqlReader(SpatialPipeline destination)
		: this(destination, allowOnlyTwoDimensions: false)
	{
	}

	public WellKnownTextSqlReader(SpatialPipeline destination, bool allowOnlyTwoDimensions)
		: base(destination)
	{
		this.allowOnlyTwoDimensions = allowOnlyTwoDimensions;
	}

	protected override void ReadGeographyImplementation(TextReader input)
	{
		new Parser(input, new TypeWashedToGeographyLongLatPipeline(base.Destination), allowOnlyTwoDimensions).Read();
	}

	protected override void ReadGeometryImplementation(TextReader input)
	{
		new Parser(input, new TypeWashedToGeometryPipeline(base.Destination), allowOnlyTwoDimensions).Read();
	}
}
