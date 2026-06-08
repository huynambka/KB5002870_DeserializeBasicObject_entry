using System;

namespace Microsoft.Office.Web.Common.Util;

public class PiiSanitizerFactory : IPiiSanitizerFactory
{
	private readonly ILogSanitizationSettings _settings;

	public static PiiSanitizerFactory Instance { get; } = new PiiSanitizerFactory(LogSanitizationSettings.Instance);

	public PiiSanitizerFactory(ILogSanitizationSettings settings)
	{
		_settings = settings;
	}

	public SanitizerDelegate GetPiiSanitizer(PiiSearcherType type)
	{
		switch (type)
		{
		case PiiSearcherType.Url:
			if (_settings.IsDebugRedactionEnabled)
			{
				return RedactUrlDebug;
			}
			if (!_settings.IsUrlSha256HashingEnabled)
			{
				return RedactUrlBasic;
			}
			return RedactUrlSha256;
		case PiiSearcherType.Filename:
			if (_settings.IsDebugRedactionEnabled)
			{
				return RedactDocumentNameDebug;
			}
			return RedactDocumentName;
		case PiiSearcherType.Smtp:
			if (_settings.IsDebugRedactionEnabled)
			{
				return RedactSmptAddressDebug;
			}
			return RedactSmptAddress;
		case PiiSearcherType.AccessToken:
			if (_settings.IsDebugRedactionEnabled)
			{
				return RedactAccessTokenDebug;
			}
			return RedactAccessToken;
		case PiiSearcherType.ProofToken:
			if (_settings.IsDebugRedactionEnabled)
			{
				return RedactProofTokenDebug;
			}
			return RedactProofToken;
		case PiiSearcherType.WopiSrc:
			if (_settings.IsDebugRedactionEnabled)
			{
				return RedactWopiUrlSensitivePartDebug;
			}
			return RedactWopiUrlSensitivePart;
		default:
			throw new ArgumentException($"No IPiiSanitizer implementation defined for RequestType.{type}");
		}
	}

	private static string RedactUrlSha256(string input, GenericPiiMatch match)
	{
		string input2 = input.Substring(match.Start, checked(match.End - match.Start));
		if (OptimizedHashGenerator.Instance.TryGenerateSha256Hash(input2, out var hash))
		{
			string arg = Convert.ToBase64String(hash);
			return $"UREDACTED_({arg})";
		}
		return RedactUrlBasic(input, match);
	}

	private static string RedactUrlBasic(string input, GenericPiiMatch match)
	{
		return "UWITHDRAWN";
	}

	private static string RedactDocumentName(string input, GenericPiiMatch match)
	{
		return "DWITHDRAWN";
	}

	private static string RedactSmptAddress(string input, GenericPiiMatch match)
	{
		return "SWITHDRAWN";
	}

	private static string RedactAccessToken(string input, GenericPiiMatch match)
	{
		return "AWITHDRAWN";
	}

	private static string RedactProofToken(string input, GenericPiiMatch match)
	{
		return "PWITHDRAWN";
	}

	private static string RedactWopiUrlSensitivePart(string input, GenericPiiMatch match)
	{
		return "WWITHDRAWN";
	}

	private static string RedactUrlDebug(string input, GenericPiiMatch match)
	{
		return RedactDebug(input, match, '¶');
	}

	private static string RedactDocumentNameDebug(string input, GenericPiiMatch match)
	{
		return RedactDebug(input, match, '¥');
	}

	private static string RedactSmptAddressDebug(string input, GenericPiiMatch match)
	{
		return RedactDebug(input, match, '§');
	}

	private static string RedactAccessTokenDebug(string input, GenericPiiMatch match)
	{
		return RedactDebug(input, match, '€');
	}

	private static string RedactProofTokenDebug(string input, GenericPiiMatch match)
	{
		return RedactDebug(input, match, '®');
	}

	private static string RedactWopiUrlSensitivePartDebug(string input, GenericPiiMatch match)
	{
		return RedactDebug(input, match, 'Ÿ');
	}

	private static string RedactDebug(string input, GenericPiiMatch match, char visualIndicator)
	{
		return $"{visualIndicator}{input.Substring(match.Start, checked(match.End - match.Start))}{visualIndicator}";
	}
}
