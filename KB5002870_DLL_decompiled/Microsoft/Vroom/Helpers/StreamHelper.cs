using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;

namespace Microsoft.Vroom.Helpers;

internal class StreamHelper
{
	private const int MaxFragmentNamePlusExtLength = 10;

	private static readonly Regex OfficeBundleFragmentRegex = new Regex("^(?<streamPrefix>content_preview_o)(?<name>[a-z0-9][a-z0-9\\-]{0,9})_?(?<segment>[0-9]{1,6})?_?(?<index>[0-9]{1,5})?\\.?(?<ext>[a-z0-9\\-]{1,9})?$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	public static string ConvertOfficeBundleFragmentNameToStreamName(string fragmentName)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(fragmentName))
		{
			Match match = OfficeBundleFragmentRegex.Match(fragmentName.ToLower(CultureInfo.InvariantCulture));
			if (match.Success)
			{
				string text = match.Groups["name"].Value + match.Groups["ext"].Value;
				if (text.Length > 10)
				{
					throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, $"Total length of fragment '{text}' is {text.Length} which is greater than maximum allowed {10}.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(34928285u));
				}
				uint.TryParse(match.Groups["segment"].Value, out var result);
				uint.TryParse(match.Groups["index"].Value, out var result2);
				string text2 = string.Format(CultureInfo.InvariantCulture, "content_preview_O{0}.{1}.{2}", new object[3] { text, result, result2 });
				ULS.SendTraceTag(34928286u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "StreamNameHelper.cs : Fragment name '{0}' converted to '{1}'", new object[2] { fragmentName, text2 });
				return text2;
			}
		}
		ULS.SendTraceTag(34928287u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "StreamNameHelper.cs : Cannot convert fragment name: '{0}'", new object[1] { fragmentName });
		return fragmentName;
	}

	public static string GetFileExtension(string fragmentName)
	{
		try
		{
			if (!string.IsNullOrEmpty(fragmentName))
			{
				Match match = OfficeBundleFragmentRegex.Match(fragmentName.ToLower(CultureInfo.InvariantCulture));
				if (match.Success)
				{
					return match.Groups["ext"].Value;
				}
			}
		}
		catch (RegexMatchTimeoutException ex)
		{
			ULS.SendTraceTag(34928288u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "StreamNameHelper.cs : Exception from fragment name: '{0}':  {1}", new object[2] { fragmentName, ex });
		}
		return string.Empty;
	}

	public static void ValidateStreamLength(Stream stream)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		try
		{
			_ = stream.Length;
		}
		catch
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The size of the provided stream is not known. Make sure the request is not chunked, and the Content-Length header is specified")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(34928289u));
		}
	}
}
