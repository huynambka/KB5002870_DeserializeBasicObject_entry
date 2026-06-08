using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class WSRPUtility
{
	internal static string[] wsrpParameterTypes;

	internal static Dictionary<string, string> wsrpReplacements;

	internal static void LogException(Exception e, string methodName)
	{
		if (e != null)
		{
			ULSEvent.eventSpsWSRP_Runtime_Error.Send(methodName, e.GetType().FullName, e.ToString());
		}
	}

	static WSRPUtility()
	{
		wsrpParameterTypes = new string[9] { "wsrp-urlType", "wsrp-mode", "wsrp-navigationalState", "wsrp-url", "wsrp-interactionState", "wsrp-windowState", "wsrp-secureURL", "wsrp-requiresRewrite", "wsrp-fragmentID" };
		wsrpReplacements = new Dictionary<string, string>();
		for (int i = 0; i < wsrpParameterTypes.Length; i = checked(i + 1))
		{
			wsrpReplacements.Add(Format("[{0}]", i), wsrpParameterTypes[i]);
		}
	}

	internal static IWebProxy GetProxy(string proxyAddress)
	{
		IWebProxy result = WebProxy.GetDefaultProxy();
		if (!string.IsNullOrEmpty(proxyAddress))
		{
			result = new WebProxy(proxyAddress);
		}
		return result;
	}

	internal static string Format(string format, params object[] args)
	{
		return string.Format(CultureInfo.InvariantCulture, format, args);
	}

	internal static Dictionary<string, string> ParseWSRPParameters(string rewriteUrl)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		checked
		{
			if (!string.IsNullOrEmpty(rewriteUrl))
			{
				string text = rewriteUrl.Trim();
				if (IsWsrpRewrite(text))
				{
					text = text.Substring("wsrp_rewrite?".Length);
					text = text.Substring(0, text.Length - "/wsrp_rewrite".Length);
					List<string> list = new List<string>();
					for (int i = 0; i < wsrpParameterTypes.Length; i++)
					{
						string text2 = Format("[{0}]", i);
						text = text.Replace(wsrpParameterTypes[i], text2);
						list.Add(text2);
					}
					while (list.Count > 0)
					{
						string text3 = list[0];
						int num = text.Length;
						int num2 = text.IndexOf(text3);
						if (num2 > -1)
						{
							foreach (string item in list)
							{
								if (!item.Equals(text3))
								{
									int num3 = text.IndexOf(item);
									if (num3 < num && num3 > num2)
									{
										num = num3;
									}
								}
							}
							int num4 = num2 + text3.Length;
							string text4 = text.Substring(num4, num - num4);
							text4 = text4.Trim();
							if (text4.StartsWith("=") && text4.Length > 1)
							{
								text4 = text4.Substring(1);
								if (text4.EndsWith("&"))
								{
									text4 = ((text4.Length <= 1) ? string.Empty : text4.Substring(0, text4.Length - 1));
								}
								text4 = text4.Trim();
								if (text4.Length > 0 && (!text4.StartsWith("{") || !text4.EndsWith("}")))
								{
									dictionary.Add(wsrpReplacements[text3], text4);
								}
							}
						}
						list.Remove(text3);
					}
				}
			}
			return dictionary;
		}
	}

	internal static bool IsWsrpRewrite(string url)
	{
		if (url.StartsWith("wsrp_rewrite?"))
		{
			return url.EndsWith("/wsrp_rewrite");
		}
		return false;
	}

	internal static string ConstructMessage(string message)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		string value = Format("<{0} {1}=\"{2}\">", HtmlConstants.Div, HtmlConstants.Align, HtmlConstants.Center);
		stringBuilder.Append(value);
		stringBuilder.Append(HtmlConstants.BRTag);
		stringBuilder.Append(HtmlConstants.BTagStart);
		stringBuilder.Append(message);
		stringBuilder.Append(HtmlConstants.BTagEnd);
		stringBuilder.Append(HtmlConstants.BRTag);
		string value2 = Format("</{0}>", HtmlConstants.Div);
		stringBuilder.Append(value2);
		return stringBuilder.ToString();
	}

	internal static string ConstructErrorMarkup(string message)
	{
		string text = "<link rel=\"stylesheet\" type=\"text/css\" href=\"/_layouts/" + CultureInfo.CurrentCulture.LCID + "/styles/core.css\"/>";
		string format = "<html>\n{0}\n<body class=\"ms-WPBody\">\n<table>\n<tr>\n<td class=\"ms-vb\">\n<span class=\"ms-error\">{1}</span>\n</td>\n</tr>\n</table>\n</body>\n</html>";
		return Format(format, text, message);
	}

	internal static string ConvertToString(byte[] bytes)
	{
		if (bytes != null && bytes.Length > 0)
		{
			StringBuilder stringBuilder = new StringBuilder(bytes.Length);
			foreach (byte value in bytes)
			{
				stringBuilder.Append((char)value);
			}
			string text = stringBuilder.ToString();
			return SPEncode.UrlEncode(text);
		}
		return null;
	}

	internal static byte[] GetBytes(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return null;
		}
		input = SPEncode.UrlDecodeAsUrl(input);
		byte[] array = new byte[input.Length];
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (byte)input[i];
			}
			return array;
		}
	}

	internal static ICredentials GetCredentials(string ssoApplication)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected I4, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		string text2 = null;
		ISecureStoreProvider val = SecureStoreProviderFactory.Create();
		SecureStoreCredentialCollection credentials = val.GetCredentials(ssoApplication);
		try
		{
			SecureString secureString = null;
			SecureStoreCredentialType val2 = (SecureStoreCredentialType)4;
			SecureString secureString2 = null;
			if (credentials != null)
			{
				foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)credentials)
				{
					if (item == null)
					{
						continue;
					}
					SecureStoreCredentialType credentialType = item.CredentialType;
					switch ((int)credentialType)
					{
					case 0:
					case 5:
						if (secureString == null)
						{
							secureString = item.Credential;
							val2 = item.CredentialType;
						}
						break;
					case 1:
					case 6:
						if (secureString2 == null)
						{
							secureString2 = item.Credential;
						}
						break;
					}
					if (secureString2 != null && secureString != null)
					{
						break;
					}
				}
			}
			if (secureString == null || secureString2 == null)
			{
				return null;
			}
			text = GetStringFromSecureString(secureString);
			text2 = GetStringFromSecureString(secureString2);
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				return null;
			}
			NetworkCredential networkCredential = new NetworkCredential();
			networkCredential.UserName = text;
			networkCredential.Password = text2;
			if ((int)val2 == 5)
			{
				string[] array = text.Split(new string[1] { "\\" }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2)
				{
					networkCredential.UserName = array[1];
					networkCredential.Domain = array[0];
				}
			}
			return networkCredential;
		}
		finally
		{
			((IDisposable)credentials)?.Dispose();
		}
	}

	private static string GetStringFromSecureString(SecureString secureStr)
	{
		IntPtr ptr = (IntPtr)0;
		try
		{
			ptr = Marshal.SecureStringToBSTR(secureStr);
			return Marshal.PtrToStringBSTR(ptr);
		}
		finally
		{
			Marshal.FreeBSTR(ptr);
		}
	}

	internal static string GetMappedUrl(string url)
	{
		url = ServerApplication.GetCanonicalUrl(url);
		return ServerApplication.GetMappedUrl(url, (SPUrlZone)2);
	}
}
