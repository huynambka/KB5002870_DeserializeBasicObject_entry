using System;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class UrlFunctions
{
	private static readonly Guid LongUrlKillSwitch = new Guid("ce1d7975-ec68-4162-9f07-43328443312c");

	private static int urlLengthLimit = 961;

	private static char[] escapChars = new char[6] { ' ', '\r', '\n', '\t', '\b', '\0' };

	private static int escapedSegementLength = 64;

	private static int escapedSegementLengthWithAppendix = 65;

	[FunctionInfo("Encodes # in the input data.")]
	[Groups("String")]
	public static string EncodeHash(string arg, bool escapeUri = false)
	{
		if (arg == null)
		{
			return null;
		}
		string text = arg.Replace("#", "%23");
		if (text.Length > urlLengthLimit && !escapeUri)
		{
			text = EscapeUri(text);
		}
		return text;
	}

	[FunctionInfo("Url normalizes the input data.")]
	[Groups("String")]
	public static string NormalizePathUrl(string arg)
	{
		if (arg == null)
		{
			return null;
		}
		try
		{
			string text = UrlNormalizationUtils.NormalizePathUrl(arg);
			if (text.Length > urlLengthLimit)
			{
				text = EscapeUri(text);
			}
			return text;
		}
		catch (UriFormatException)
		{
			return arg;
		}
	}

	[FunctionInfo("Url normalizes the input data.")]
	[Groups("String")]
	public static string NormalizeUrl(string arg)
	{
		if (arg == null)
		{
			return null;
		}
		try
		{
			string text = UrlNormalizationUtils.NormalizeUrl(arg);
			if (text.Length > urlLengthLimit)
			{
				text = EscapeUri(text);
			}
			return text;
		}
		catch (UriFormatException)
		{
			return arg;
		}
	}

	[FunctionInfo("Url normalizes the input data with appened /.")]
	[Groups("String")]
	public static string NormalizePathUrlWithAppendix(string arg)
	{
		if (arg == null)
		{
			return null;
		}
		try
		{
			string text = UrlNormalizationUtils.NormalizePathUrlWithAppendix(arg);
			if (text.Length > urlLengthLimit)
			{
				text = EscapeUri(text);
			}
			return text;
		}
		catch (UriFormatException)
		{
			return arg;
		}
	}

	[FunctionInfo("Url normalizes the input data with appened /.")]
	[Groups("String")]
	public static string NormalizeUrlWithAppendix(string arg)
	{
		if (arg == null)
		{
			return null;
		}
		try
		{
			string text = UrlNormalizationUtils.NormalizeUrlWithAppendix(arg);
			if (text.Length > urlLengthLimit)
			{
				text = EscapeUri(text);
			}
			return text;
		}
		catch (UriFormatException)
		{
			return arg;
		}
	}

	[FunctionInfo("Site Url normalizes the input data.")]
	[Groups("String")]
	public static string[] NormalizeContentSite(string arg, bool isDocument)
	{
		if (arg == null)
		{
			return null;
		}
		try
		{
			string[] array = UrlNormalizationUtils.NormalizeContentSite(arg, isDocument, true);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length > urlLengthLimit)
				{
					array[i] = EscapeUri(array[i]);
				}
			}
			return array;
		}
		catch (UriFormatException)
		{
			return new string[1] { arg };
		}
	}

	[FunctionInfo("Site Url normalizes the input data.")]
	[Groups("String")]
	public static string NormalizeQuerySite(string arg, bool enforceAppendix)
	{
		if (arg == null)
		{
			return null;
		}
		try
		{
			string text = UrlNormalizationUtils.NormalizeQuerySite(arg, enforceAppendix, true);
			if (text.Length > urlLengthLimit)
			{
				text = EscapeUri(text);
			}
			return text;
		}
		catch (UriFormatException)
		{
			return arg;
		}
		catch (ArgumentException)
		{
			return arg;
		}
	}

	public static string EscapeUri(string arg)
	{
		if (arg == null)
		{
			return null;
		}
		if (!KillSwitch.IsActivated(LongUrlKillSwitch, "2017/11/28", "LongUrlKillSwitch") && arg.Length > urlLengthLimit)
		{
			try
			{
				Uri uri = new Uri(arg);
				string components = uri.GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
				string[] segments = uri.Segments;
				string components2 = uri.GetComponents(UriComponents.Query, UriFormat.Unescaped);
				bool flag = arg.EndsWith("/", StringComparison.OrdinalIgnoreCase);
				if (segments == null || components == null)
				{
					return arg;
				}
				int length = arg.Length;
				int num = length;
				int num2 = segments.Length - 1;
				string text = string.Empty;
				if (!string.IsNullOrEmpty(components2) && num > urlLengthLimit)
				{
					string text2 = EscapeSegment(components2);
					if (string.IsNullOrEmpty(text2))
					{
						return arg;
					}
					text = text2;
					num = num - components2.Length + escapedSegementLength;
				}
				while (num > urlLengthLimit && num2 >= 0)
				{
					string text3 = EscapeSegment(segments[num2]);
					if (!string.IsNullOrEmpty(text3))
					{
						if (string.IsNullOrEmpty(text))
						{
							text = text3;
							num = num - segments[num2].Length + escapedSegementLength;
						}
						else
						{
							text = text3 + '/' + text;
							num = num - segments[num2].Length + escapedSegementLengthWithAppendix;
						}
					}
					if (text.Length > urlLengthLimit)
					{
						return arg;
					}
					num2--;
				}
				string text4 = components;
				for (int i = 0; i <= num2; i++)
				{
					text4 += segments[i];
				}
				text4 += text;
				if (flag)
				{
					text4 += "/";
				}
				if (text4.Length > urlLengthLimit)
				{
					return arg;
				}
				return text4;
			}
			catch (ArgumentNullException)
			{
				return arg;
			}
			catch (UriFormatException)
			{
				return arg;
			}
			catch (InvalidOperationException)
			{
				return arg;
			}
			catch (TargetInvocationException)
			{
				return arg;
			}
		}
		return arg;
	}

	public static string EscapeSegment(string arg)
	{
		if (arg == null)
		{
			return null;
		}
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(arg));
		StringBuilder stringBuilder = new StringBuilder(64, 64);
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		string text = stringBuilder.ToString();
		char[] array2 = escapChars;
		foreach (char oldChar in array2)
		{
			text.Replace(oldChar, '\u001f');
		}
		return text;
	}
}
