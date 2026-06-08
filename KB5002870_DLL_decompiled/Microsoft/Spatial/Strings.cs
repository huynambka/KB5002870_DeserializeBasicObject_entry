namespace Microsoft.Spatial;

internal static class Strings
{
	internal static string SpatialImplementation_NoRegisteredOperations => TextRes.GetString("SpatialImplementation_NoRegisteredOperations");

	internal static string Point_AccessCoordinateWhenEmpty => TextRes.GetString("Point_AccessCoordinateWhenEmpty");

	internal static string SpatialBuilder_CannotCreateBeforeDrawn => TextRes.GetString("SpatialBuilder_CannotCreateBeforeDrawn");

	internal static string GmlReader_ExpectReaderAtElement => TextRes.GetString("GmlReader_ExpectReaderAtElement");

	internal static string GmlReader_EmptyRingsNotAllowed => TextRes.GetString("GmlReader_EmptyRingsNotAllowed");

	internal static string GmlReader_PosNeedTwoNumbers => TextRes.GetString("GmlReader_PosNeedTwoNumbers");

	internal static string GmlReader_PosListNeedsEvenCount => TextRes.GetString("GmlReader_PosListNeedsEvenCount");

	internal static string WellKnownText_TooManyDimensions => TextRes.GetString("WellKnownText_TooManyDimensions");

	internal static string Validator_SridMismatch => TextRes.GetString("Validator_SridMismatch");

	internal static string Validator_FullGlobeInCollection => TextRes.GetString("Validator_FullGlobeInCollection");

	internal static string Validator_LineStringNeedsTwoPoints => TextRes.GetString("Validator_LineStringNeedsTwoPoints");

	internal static string Validator_FullGlobeCannotHaveElements => TextRes.GetString("Validator_FullGlobeCannotHaveElements");

	internal static string Validator_InvalidPolygonPoints => TextRes.GetString("Validator_InvalidPolygonPoints");

	internal static string Validator_UnexpectedGeography => TextRes.GetString("Validator_UnexpectedGeography");

	internal static string Validator_UnexpectedGeometry => TextRes.GetString("Validator_UnexpectedGeometry");

	internal static string GeoJsonReader_InvalidPosition => TextRes.GetString("GeoJsonReader_InvalidPosition");

	internal static string GeoJsonReader_InvalidNullElement => TextRes.GetString("GeoJsonReader_InvalidNullElement");

	internal static string GeoJsonReader_ExpectedNumeric => TextRes.GetString("GeoJsonReader_ExpectedNumeric");

	internal static string GeoJsonReader_ExpectedArray => TextRes.GetString("GeoJsonReader_ExpectedArray");

	internal static string InvalidPointCoordinate(object p0, object p1)
	{
		return TextRes.GetString("InvalidPointCoordinate", p0, p1);
	}

	internal static string GmlReader_UnexpectedElement(object p0)
	{
		return TextRes.GetString("GmlReader_UnexpectedElement", p0);
	}

	internal static string GmlReader_InvalidSpatialType(object p0)
	{
		return TextRes.GetString("GmlReader_InvalidSpatialType", p0);
	}

	internal static string GmlReader_InvalidSrsName(object p0)
	{
		return TextRes.GetString("GmlReader_InvalidSrsName", p0);
	}

	internal static string GmlReader_InvalidAttribute(object p0, object p1)
	{
		return TextRes.GetString("GmlReader_InvalidAttribute", p0, p1);
	}

	internal static string WellKnownText_UnexpectedToken(object p0, object p1, object p2)
	{
		return TextRes.GetString("WellKnownText_UnexpectedToken", p0, p1, p2);
	}

	internal static string WellKnownText_UnexpectedCharacter(object p0)
	{
		return TextRes.GetString("WellKnownText_UnexpectedCharacter", p0);
	}

	internal static string WellKnownText_UnknownTaggedText(object p0)
	{
		return TextRes.GetString("WellKnownText_UnknownTaggedText", p0);
	}

	internal static string Validator_InvalidType(object p0)
	{
		return TextRes.GetString("Validator_InvalidType", p0);
	}

	internal static string Validator_NestingOverflow(object p0)
	{
		return TextRes.GetString("Validator_NestingOverflow", p0);
	}

	internal static string Validator_InvalidPointCoordinate(object p0, object p1, object p2, object p3)
	{
		return TextRes.GetString("Validator_InvalidPointCoordinate", p0, p1, p2, p3);
	}

	internal static string Validator_UnexpectedCall(object p0, object p1)
	{
		return TextRes.GetString("Validator_UnexpectedCall", p0, p1);
	}

	internal static string Validator_UnexpectedCall2(object p0, object p1, object p2)
	{
		return TextRes.GetString("Validator_UnexpectedCall2", p0, p1, p2);
	}

	internal static string Validator_InvalidLatitudeCoordinate(object p0)
	{
		return TextRes.GetString("Validator_InvalidLatitudeCoordinate", p0);
	}

	internal static string Validator_InvalidLongitudeCoordinate(object p0)
	{
		return TextRes.GetString("Validator_InvalidLongitudeCoordinate", p0);
	}

	internal static string GeoJsonReader_MissingRequiredMember(object p0)
	{
		return TextRes.GetString("GeoJsonReader_MissingRequiredMember", p0);
	}

	internal static string GeoJsonReader_InvalidTypeName(object p0)
	{
		return TextRes.GetString("GeoJsonReader_InvalidTypeName", p0);
	}

	internal static string GeoJsonReader_InvalidCrsType(object p0)
	{
		return TextRes.GetString("GeoJsonReader_InvalidCrsType", p0);
	}

	internal static string GeoJsonReader_InvalidCrsName(object p0)
	{
		return TextRes.GetString("GeoJsonReader_InvalidCrsName", p0);
	}

	internal static string JsonReaderExtensions_CannotReadPropertyValueAsString(object p0, object p1)
	{
		return TextRes.GetString("JsonReaderExtensions_CannotReadPropertyValueAsString", p0, p1);
	}

	internal static string JsonReaderExtensions_CannotReadValueAsJsonObject(object p0)
	{
		return TextRes.GetString("JsonReaderExtensions_CannotReadValueAsJsonObject", p0);
	}

	internal static string PlatformHelper_DateTimeOffsetMustContainTimeZone(object p0)
	{
		return TextRes.GetString("PlatformHelper_DateTimeOffsetMustContainTimeZone", p0);
	}
}
