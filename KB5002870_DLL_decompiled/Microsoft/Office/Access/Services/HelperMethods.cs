using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class HelperMethods
{
	internal delegate T Transform<S, T>(S s);

	internal class ExcelServerStackTracer
	{
		private StackTrace m_stack;

		private string m_originalStackTrace;

		internal ExcelServerStackTracer(StackTrace stack)
		{
			m_stack = stack;
		}

		public override string ToString()
		{
			if (string.IsNullOrEmpty(m_originalStackTrace) && m_stack != null)
			{
				m_originalStackTrace = m_stack.ToString();
			}
			return m_originalStackTrace;
		}
	}

	internal const string SaveAsNavigatePattern = "{0}?id={1}&edit=1";

	private const char EncodingCharacter = '.';

	public static readonly string WatsonErrorMessage = "The server encountered a very serious error but will continue to function. Please log this as a bug. If there is a CAB file in <windowsdir>\\PCHealth\\ERRORREP\\QSIGNOFF, please attach it to the bug. Exception was: ({0}).";

	private static readonly string InvalidFileNameCharsPattern = Regex.Escape("\\/:*?\"<>|#{}%~&");

	private static readonly Regex InvalidFileNameCharsRegex = new Regex("[" + InvalidFileNameCharsPattern + "]");

	private static readonly Process s_currentProcess = Process.GetCurrentProcess();

	private static readonly Regex s_decodeRegularExpression = new Regex("^(\\d+)(\\" + '.' + ")");

	internal static string GetFileName(Uri uri)
	{
		if (uri.IsUnc || uri.IsFile)
		{
			return Path.GetFileName(uri.LocalPath);
		}
		string components = uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
		int num = components.LastIndexOf('/');
		return components.Substring(num + 1);
	}

	internal static bool CompareFileNames(string fileName1, string fileName2)
	{
		Uri uri = new Uri("http://localhost/" + fileName1, UriKind.Absolute);
		Uri uri2 = new Uri("http://localhost/" + fileName2, UriKind.Absolute);
		return Uri.Compare(uri, uri2, UriComponents.Path, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal static bool WorkbookExtensionSupported(Uri uri)
	{
		if (UriSafeHasExtension(uri))
		{
			string text = UriSafeGetExtension(uri);
			string[] supportedWorkbookExtensions = ExcelConstants.SupportedWorkbookExtensions;
			foreach (string value in supportedWorkbookExtensions)
			{
				if (text.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static string UriSafeGetExtension(Uri uri)
	{
		string localPath = uri.LocalPath;
		if (localPath == null)
		{
			return null;
		}
		int length = localPath.Length;
		int num = length;
		while (--num >= 0)
		{
			char c = localPath[num];
			if (c == '.')
			{
				if (num != length - 1)
				{
					return localPath.Substring(num, length - num);
				}
				return string.Empty;
			}
			if (c == '/' || c == ':')
			{
				break;
			}
		}
		return string.Empty;
	}

	internal static bool UriSafeHasExtension(Uri uri)
	{
		string localPath = uri.LocalPath;
		if (localPath != null)
		{
			int num = localPath.Length;
			while (--num >= 0)
			{
				char c = localPath[num];
				if (c == '.')
				{
					return num != localPath.Length - 1;
				}
				if (c == '/' || c == ':')
				{
					break;
				}
			}
		}
		return false;
	}

	internal static bool HasInvalidFileNameCharacters(string fileName)
	{
		return InvalidFileNameCharsRegex.IsMatch(fileName);
	}

	internal static string LengthEncodeStrings(string[] elementsToEncode)
	{
		ExceptionHelper.VerifyArgumentNonNull(elementsToEncode, "elementsToEncode");
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string text in elementsToEncode)
		{
			string text2 = string.Empty;
			if (text != null)
			{
				text2 = text;
			}
			stringBuilder.Append(text2.Length.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append('.');
			stringBuilder.Append(text2);
		}
		return stringBuilder.ToString();
	}

	internal static bool IsProtocolClientId(string protocolClientIdFromParameter, string protcolClientIdToCheck)
	{
		return protocolClientIdFromParameter == protcolClientIdToCheck;
	}

	internal static void SendWatsonOnInvalidAssertionTag(uint tagId, ULSCat categoryId, bool assertion, string output)
	{
		if (!assertion)
		{
			TryBlock tryBlock = delegate
			{
				throw new InvalidOperationException(output);
			};
			ULS.SendWatsonOnExceptionTag(tagId, categoryId, output, fRethrowException: false, tryBlock, null, null);
		}
	}

	internal static bool TryDecodeLengthEncodedString(string encodedString, out string[] decodedElements)
	{
		return TryDecodeLengthEncodedString(encodedString, allowEmpty: false, out decodedElements);
	}

	internal static bool TryDecodeLengthEncodedString(string encodedString, int numberOfDecodedElements, out string[] decodedElements)
	{
		return TryDecodeLengthEncodedString(encodedString, allowEmpty: false, numberOfDecodedElements, out decodedElements);
	}

	internal static bool TryDecodeLengthEncodedString(string encodedString, bool allowEmpty, out string[] decodedElements)
	{
		return TryDecodeLengthEncodedString(encodedString, allowEmpty, -1, out decodedElements);
	}

	internal static bool TryDecodeLengthEncodedString(string encodedString, bool allowEmpty, int numberOfDecodedElements, out string[] decodedElements)
	{
		List<string> list = new List<string>();
		string restString = encodedString;
		if (!allowEmpty && string.IsNullOrEmpty(encodedString))
		{
			decodedElements = null;
			return false;
		}
		while (!string.IsNullOrEmpty(restString))
		{
			if (list.Count == numberOfDecodedElements)
			{
				decodedElements = null;
				return false;
			}
			if (!TryDecodeString(restString, allowEmpty, out var parsedString, out restString))
			{
				decodedElements = null;
				return false;
			}
			list.Add(parsedString);
		}
		if (list.Count < numberOfDecodedElements)
		{
			decodedElements = null;
			return false;
		}
		decodedElements = list.ToArray();
		return true;
	}

	internal static bool DoesBelongToTrustedDataConnectionLibrary(Uri locationUri, Uri uri)
	{
		string components = uri.GetComponents(UriComponents.Scheme, UriFormat.Unescaped);
		string components2 = locationUri.GetComponents(UriComponents.Scheme, UriFormat.Unescaped);
		string components3 = uri.GetComponents(UriComponents.StrongAuthority, UriFormat.Unescaped);
		string components4 = locationUri.GetComponents(UriComponents.StrongAuthority, UriFormat.Unescaped);
		if (string.Equals(components, components2, StringComparison.OrdinalIgnoreCase) && string.Equals(components3, components4, StringComparison.OrdinalIgnoreCase))
		{
			string components5 = uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
			string components6 = locationUri.GetComponents(UriComponents.Path, UriFormat.Unescaped);
			bool flag = string.IsNullOrEmpty(components6);
			if (components6.Length < components5.Length && (flag || components5.StartsWith(components6, StringComparison.OrdinalIgnoreCase)) && components5.IndexOf("/", components6.Length, StringComparison.OrdinalIgnoreCase) < 0)
			{
				return true;
			}
		}
		return false;
	}

	internal static void HandleShutdown(Exception ex)
	{
		HandleShutdown(ex, alreadyCalledWatson: false);
	}

	internal static string DateTimeToRfc3339(DateTime dateTime)
	{
		string text = dateTime.ToUniversalTime().ToString("s");
		return text + "Z";
	}

	internal static void HandleShutdown(Exception ex, bool alreadyCalledWatson)
	{
		try
		{
			ULS.SendTraceTag(77850u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "HandleShutdown: Initiating shutdown sequence - if there's enough memory, the logs will now contain information about what went wrong.");
			ULS.SendTraceTag(77851u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "HandleShutdown: Shutdown was initiated due to an error. Exception was: {0}", ex);
			try
			{
				StackTrace stack = new StackTrace(1, fNeedFileInfo: true);
				ULS.SendTraceTag(77852u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "HandleShutdown: HandleShutdown was called from: {0}", new ExcelServerStackTracer(stack));
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(77853u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "HandleShutdown: Unable to get HandleShutdown caller. Exception was: {0}", ex2);
			}
			ULSEvent.eventESExcelServerInternalError_s.Send(ex.StackTrace);
			if (!alreadyCalledWatson)
			{
				ULS.SendExceptionTag(77854u, UlsInformation.CalculationServer, ex, "HandleShutdown: Shutdown was initiated due to an error. Exception was: {0}", ex);
			}
		}
		catch
		{
		}
		KillProcess();
	}

	internal static void ReturnHttpCodeAndQuit(HttpContext context, HttpStatusCode code)
	{
		context.Response.ClearHeaders();
		context.Response.StatusCode = (int)code;
		context.Response.ContentType = "text/html";
		context.Response.End();
	}

	internal static void KillProcess()
	{
		Environment.FailFast(null);
	}

	internal static void SafeDispose<T>(ref T dispose) where T : class, IDisposable
	{
		if (dispose != null)
		{
			IDisposable disposable = dispose;
			disposable.Dispose();
			dispose = null;
		}
	}

	internal static string ParseQueryStringParameterHelper(HttpContext context, string parameterName)
	{
		string[] values = context.Request.QueryString.GetValues(parameterName);
		string result = string.Empty;
		if (values != null && values.Length > 0)
		{
			result = values[0];
		}
		return result;
	}

	internal static bool ParseQueryStringParameterBool(HttpContext context, string parameterName)
	{
		string text = ParseQueryStringParameterHelper(context, parameterName);
		return text.Equals("1", StringComparison.Ordinal) || text.Equals("true", StringComparison.OrdinalIgnoreCase);
	}

	internal static string ReadToEndLimited(StreamReader reader, int limit)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		char[] array = new char[1024];
		while (num < limit)
		{
			int num2 = reader.ReadBlock(array, 0, array.Length);
			if (num2 == 0)
			{
				break;
			}
			num += num2;
			stringBuilder.Append(array, 0, num2);
		}
		if (num > limit)
		{
			throw new InvalidOperationException();
		}
		return stringBuilder.ToString();
	}

	internal static List<T> TransformList<S, T>(IEnumerable<S> source, Transform<S, T> handler)
	{
		List<T> list = new List<T>();
		foreach (S item in source)
		{
			list.Add(handler(item));
		}
		return list;
	}

	internal static void GetListOfStaticMembers<T>(out List<T> list)
	{
		list = new List<T>();
		Type typeFromHandle = typeof(T);
		MemberInfo[] members = typeFromHandle.GetMembers(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetField);
		MemberInfo[] array = members;
		foreach (MemberInfo memberInfo in array)
		{
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (fieldInfo != null && fieldInfo.MemberType == MemberTypes.Field && fieldInfo.FieldType == typeof(T))
			{
				object value = fieldInfo.GetValue(null);
				T item = (T)value;
				list.Add(item);
			}
		}
	}

	internal static T Find<T>(T[] array, Predicate<T> match)
	{
		foreach (T val in array)
		{
			if (match(val))
			{
				return val;
			}
		}
		return default(T);
	}

	internal static WindowsIdentity CloneWindowsIdentity(WindowsIdentity identity)
	{
		return new WindowsIdentity(identity.Token, identity.AuthenticationType, WindowsAccountType.Normal, identity.IsAuthenticated);
	}

	private static bool TryDecodeString(string input, bool allowEmpty, out string parsedString, out string restString)
	{
		parsedString = null;
		restString = null;
		Match match = s_decodeRegularExpression.Match(input);
		if (match.Success && match.Groups.Count == 3)
		{
			Group obj = match.Groups[1];
			Group obj2 = match.Groups[2];
			Capture capture = obj2.Captures[0];
			int result = 0;
			if (!int.TryParse(obj.Value, out result))
			{
				return false;
			}
			if (result < 0 || (!allowEmpty && result == 0))
			{
				return false;
			}
			int num = capture.Index + 1;
			if (input.Length >= num + result)
			{
				parsedString = input.Substring(num, result);
				if (input.Length > num + result)
				{
					restString = input.Substring(num + result);
				}
			}
		}
		return parsedString != null;
	}

	public static string ReplaceInvalidCharacters(string sourceString, string invalidChars, string replacement)
	{
		string pattern = "[" + Regex.Escape(invalidChars) + "]";
		return new Regex(pattern).Replace(sourceString, replacement);
	}
}
