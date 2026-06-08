using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal static class UriUtils
{
	internal static Uri UriToAbsoluteUri(Uri baseUri, Uri relativeUri)
	{
		return new Uri(baseUri, relativeUri);
	}

	[SuppressMessage("DataWeb.Usage", "AC0010", Justification = "Usage of OriginalString is safe in this context")]
	internal static Uri EnsureEscapedRelativeUri(Uri uri)
	{
		string components = uri.GetComponents(UriComponents.SerializationInfoString, UriFormat.UriEscaped);
		if (string.CompareOrdinal(uri.OriginalString, components) == 0)
		{
			return uri;
		}
		return new Uri(components, UriKind.Relative);
	}

	[SuppressMessage("DataWeb.Usage", "AC0018:SystemUriEscapeDataStringRule", Justification = "Values passed to this method are to appear in Uri fragments.")]
	internal static string EnsureEscapedFragment(string fragmentString)
	{
		return '#' + Uri.EscapeDataString(fragmentString.Substring(1));
	}

	[SuppressMessage("DataWeb.Usage", "AC0010", Justification = "Usage of OriginalString is safe in this context")]
	internal static string UriToString(Uri uri)
	{
		if (!uri.IsAbsoluteUri)
		{
			return uri.OriginalString;
		}
		return uri.AbsoluteUri;
	}

	internal static Uri EnsureTaillingSlash(Uri uri)
	{
		if (uri == null)
		{
			return null;
		}
		string text = UriToString(uri);
		if (text[text.Length - 1] != '/')
		{
			return new Uri(text + "/", UriKind.RelativeOrAbsolute);
		}
		return uri;
	}

	internal static bool UriInvariantInsensitiveIsBaseOf(Uri baseUri, Uri uri)
	{
		Uri uri2 = CreateBaseComparableUri(baseUri);
		Uri uri3 = CreateBaseComparableUri(uri);
		return uri2.IsBaseOf(uri3);
	}

	internal static bool TryUriStringToGuid(string text, out Guid targetValue)
	{
		try
		{
			string text2 = text.Trim();
			if (text2.Length != 36 || text2.IndexOf('-') != 8)
			{
				targetValue = default(Guid);
				return false;
			}
			targetValue = XmlConvert.ToGuid(text);
			return true;
		}
		catch (FormatException)
		{
			targetValue = default(Guid);
			return false;
		}
	}

	internal static bool ConvertUriStringToDateTimeOffset(string text, out DateTimeOffset targetValue)
	{
		targetValue = default(DateTimeOffset);
		try
		{
			targetValue = PlatformHelper.ConvertStringToDateTimeOffset(text);
			return true;
		}
		catch (FormatException innerException)
		{
			Match match = PlatformHelper.PotentialDateTimeOffsetValidator.Match(text);
			if (match.Success)
			{
				throw new ODataException(Strings.UriUtils_DateTimeOffsetInvalidFormat(text), innerException);
			}
			return false;
		}
		catch (ArgumentOutOfRangeException innerException2)
		{
			throw new ODataException(Strings.UriUtils_DateTimeOffsetInvalidFormat(text), innerException2);
		}
	}

	internal static bool TryUriStringToDate(string text, out Date targetValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		targetValue = default(Date);
		try
		{
			targetValue = PlatformHelper.ConvertStringToDate(text);
			return true;
		}
		catch (FormatException)
		{
			return false;
		}
	}

	internal static bool TryUriStringToTimeOfDay(string text, out TimeOfDay targetValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		targetValue = default(TimeOfDay);
		try
		{
			targetValue = PlatformHelper.ConvertStringToTimeOfDay(text);
			return true;
		}
		catch (FormatException)
		{
			return false;
		}
	}

	internal static Uri CreateMockAbsoluteUri(Uri uri = null)
	{
		Uri uri2 = new Uri("http://host/");
		if (uri == null)
		{
			return uri2;
		}
		if (uri.IsAbsoluteUri)
		{
			return uri;
		}
		return new Uri(uri2, uri);
	}

	private static Uri CreateBaseComparableUri(Uri uri)
	{
		uri = new Uri(UriToString(uri).ToUpperInvariant(), UriKind.RelativeOrAbsolute);
		UriBuilder uriBuilder = new UriBuilder(uri);
		uriBuilder.Host = "h";
		uriBuilder.Port = 80;
		uriBuilder.Scheme = "http";
		return uriBuilder.Uri;
	}
}
