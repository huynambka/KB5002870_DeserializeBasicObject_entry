using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading;

namespace Microsoft.Spatial;

internal sealed class TextRes
{
	internal const string SpatialImplementation_NoRegisteredOperations = "SpatialImplementation_NoRegisteredOperations";

	internal const string InvalidPointCoordinate = "InvalidPointCoordinate";

	internal const string Point_AccessCoordinateWhenEmpty = "Point_AccessCoordinateWhenEmpty";

	internal const string SpatialBuilder_CannotCreateBeforeDrawn = "SpatialBuilder_CannotCreateBeforeDrawn";

	internal const string GmlReader_UnexpectedElement = "GmlReader_UnexpectedElement";

	internal const string GmlReader_ExpectReaderAtElement = "GmlReader_ExpectReaderAtElement";

	internal const string GmlReader_InvalidSpatialType = "GmlReader_InvalidSpatialType";

	internal const string GmlReader_EmptyRingsNotAllowed = "GmlReader_EmptyRingsNotAllowed";

	internal const string GmlReader_PosNeedTwoNumbers = "GmlReader_PosNeedTwoNumbers";

	internal const string GmlReader_PosListNeedsEvenCount = "GmlReader_PosListNeedsEvenCount";

	internal const string GmlReader_InvalidSrsName = "GmlReader_InvalidSrsName";

	internal const string GmlReader_InvalidAttribute = "GmlReader_InvalidAttribute";

	internal const string WellKnownText_UnexpectedToken = "WellKnownText_UnexpectedToken";

	internal const string WellKnownText_UnexpectedCharacter = "WellKnownText_UnexpectedCharacter";

	internal const string WellKnownText_UnknownTaggedText = "WellKnownText_UnknownTaggedText";

	internal const string WellKnownText_TooManyDimensions = "WellKnownText_TooManyDimensions";

	internal const string Validator_SridMismatch = "Validator_SridMismatch";

	internal const string Validator_InvalidType = "Validator_InvalidType";

	internal const string Validator_FullGlobeInCollection = "Validator_FullGlobeInCollection";

	internal const string Validator_LineStringNeedsTwoPoints = "Validator_LineStringNeedsTwoPoints";

	internal const string Validator_FullGlobeCannotHaveElements = "Validator_FullGlobeCannotHaveElements";

	internal const string Validator_NestingOverflow = "Validator_NestingOverflow";

	internal const string Validator_InvalidPointCoordinate = "Validator_InvalidPointCoordinate";

	internal const string Validator_UnexpectedCall = "Validator_UnexpectedCall";

	internal const string Validator_UnexpectedCall2 = "Validator_UnexpectedCall2";

	internal const string Validator_InvalidPolygonPoints = "Validator_InvalidPolygonPoints";

	internal const string Validator_InvalidLatitudeCoordinate = "Validator_InvalidLatitudeCoordinate";

	internal const string Validator_InvalidLongitudeCoordinate = "Validator_InvalidLongitudeCoordinate";

	internal const string Validator_UnexpectedGeography = "Validator_UnexpectedGeography";

	internal const string Validator_UnexpectedGeometry = "Validator_UnexpectedGeometry";

	internal const string GeoJsonReader_MissingRequiredMember = "GeoJsonReader_MissingRequiredMember";

	internal const string GeoJsonReader_InvalidPosition = "GeoJsonReader_InvalidPosition";

	internal const string GeoJsonReader_InvalidTypeName = "GeoJsonReader_InvalidTypeName";

	internal const string GeoJsonReader_InvalidNullElement = "GeoJsonReader_InvalidNullElement";

	internal const string GeoJsonReader_ExpectedNumeric = "GeoJsonReader_ExpectedNumeric";

	internal const string GeoJsonReader_ExpectedArray = "GeoJsonReader_ExpectedArray";

	internal const string GeoJsonReader_InvalidCrsType = "GeoJsonReader_InvalidCrsType";

	internal const string GeoJsonReader_InvalidCrsName = "GeoJsonReader_InvalidCrsName";

	internal const string JsonReaderExtensions_CannotReadPropertyValueAsString = "JsonReaderExtensions_CannotReadPropertyValueAsString";

	internal const string JsonReaderExtensions_CannotReadValueAsJsonObject = "JsonReaderExtensions_CannotReadValueAsJsonObject";

	internal const string PlatformHelper_DateTimeOffsetMustContainTimeZone = "PlatformHelper_DateTimeOffsetMustContainTimeZone";

	private static TextRes loader;

	private ResourceManager resources;

	private static CultureInfo Culture => null;

	public static ResourceManager Resources => GetLoader().resources;

	internal TextRes()
	{
		resources = new ResourceManager("Microsoft.Spatial", GetType().GetTypeInfo().Assembly);
	}

	private static TextRes GetLoader()
	{
		if (loader == null)
		{
			TextRes value = new TextRes();
			Interlocked.CompareExchange(ref loader, value, null);
		}
		return loader;
	}

	public static string GetString(string name, params object[] args)
	{
		TextRes textRes = GetLoader();
		if (textRes == null)
		{
			return null;
		}
		string text = textRes.resources.GetString(name, Culture);
		if (args != null && args.Length > 0)
		{
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] is string { Length: >1024 } text2)
				{
					args[i] = text2.Substring(0, 1021) + "...";
				}
			}
			return string.Format(CultureInfo.CurrentCulture, text, args);
		}
		return text;
	}

	public static string GetString(string name)
	{
		return GetLoader()?.resources.GetString(name, Culture);
	}

	public static string GetString(string name, out bool usedFallback)
	{
		usedFallback = false;
		return GetString(name);
	}
}
