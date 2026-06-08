using System;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal class UrlUtility : SPUrlUtility
{
	private UrlUtility()
	{
	}

	public static string GetImageUrl(string imageName)
	{
		return "/" + SPUtility.ContextLayoutsFolder + "/images/" + imageName;
	}

	public static bool EquivalentUris(Uri uri1, Uri uri2)
	{
		uri1 = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri1, (SPUrlZone?)(SPUrlZone)0);
		uri2 = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri2, (SPUrlZone?)(SPUrlZone)0);
		return uri1.Equals(uri2);
	}

	internal static string EnsureTrailingSlash(string strUrl)
	{
		if (!strUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			strUrl += "/";
		}
		return strUrl;
	}

	internal static string EnsureNoTrailingSlash(string strUrl)
	{
		char[] trimChars = new char[1] { '/' };
		return strUrl.TrimEnd(trimChars);
	}

	internal static string ConvertToLegalFileName(string inputName, char replacementChar)
	{
		int length = inputName.Length;
		StringBuilder stringBuilder = new StringBuilder(inputName);
		bool flag = false;
		checked
		{
			for (int num = length - 1; num >= 0; num--)
			{
				char c = inputName[num];
				bool flag2 = c == '.';
				if (!SPUrlUtility.IsLegalCharInUrl(c) || (flag2 && (num == 0 || num == length - 1 || flag)))
				{
					stringBuilder[num] = replacementChar;
				}
				flag = flag2;
			}
			return stringBuilder.ToString();
		}
	}

	internal static string SafeAppendQueryStringParameter(string strUrl, string strKey, string strValue)
	{
		if (strUrl.IndexOf("&" + strKey + "=", StringComparison.OrdinalIgnoreCase) < 0 && strUrl.IndexOf("?" + strKey + "=", StringComparison.OrdinalIgnoreCase) < 0)
		{
			string text = SPHttpUtility.UrlKeyValueEncode(strKey, strValue);
			strUrl = ((strUrl.IndexOf("?") <= 0) ? (strUrl.Trim() + "?" + text) : (strUrl.Trim() + "&" + text));
		}
		return strUrl;
	}

	internal static string GetUniqueObjectUrl(SPSite site, string desiredServerRelativeUrl, string fileExtension, int maxRetry)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		string uniqueUrl = null;
		if (!SPManager.PeekIsUpgradeRunning())
		{
			ULS.SendTraceTag(942880632u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Not running upgrade, need to elevate user privileges");
			Guid siteId = site.ID;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val = new SPSite(siteId);
				try
				{
					uniqueUrl = GetUniqueObjectUrlHelper(val, desiredServerRelativeUrl, fileExtension, maxRetry);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
		}
		else
		{
			uniqueUrl = GetUniqueObjectUrlHelper(site, desiredServerRelativeUrl, fileExtension, maxRetry);
		}
		return uniqueUrl;
	}

	private static string GetUniqueObjectUrlHelper(SPSite site, string desiredServerRelativeUrl, string fileExtension, int maxRetry)
	{
		if (desiredServerRelativeUrl == null)
		{
			throw new ArgumentNullException("desiredServerRelativeUrl");
		}
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		desiredServerRelativeUrl = desiredServerRelativeUrl.Trim();
		if (desiredServerRelativeUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString("ErrorParameterCanNotEndInSlash"), new object[1] { "desiredServerRelativeUrl" }));
		}
		int num = 0;
		string text = desiredServerRelativeUrl;
		bool flag = false;
		checked
		{
			if (!string.IsNullOrEmpty(fileExtension))
			{
				flag = true;
				if (text.EndsWith(fileExtension, StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - fileExtension.Length);
				}
				desiredServerRelativeUrl = text + fileExtension;
			}
			do
			{
				try
				{
					SPWeb val = site.OpenWeb();
					try
					{
						ULS.SendTraceTag(942880633u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Testing url \"{0}\" for conflict", desiredServerRelativeUrl);
						if (val.GetObject(desiredServerRelativeUrl) != null)
						{
							desiredServerRelativeUrl = text + num.ToString(CultureInfo.InvariantCulture);
							if (flag)
							{
								desiredServerRelativeUrl += fileExtension;
							}
							num++;
							continue;
						}
						ULS.SendTraceTag(942880634u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Found unique url \"{0}\"", desiredServerRelativeUrl);
						return desiredServerRelativeUrl;
					}
					finally
					{
						if (val != null)
						{
							val.Close();
						}
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(942880865u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Found unique url \"{0}\"", desiredServerRelativeUrl);
					return desiredServerRelativeUrl;
				}
			}
			while (maxRetry < 0 || num <= maxRetry);
			ULS.SendTraceTag(942880866u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Exceeded maximum retry count of {0}", maxRetry);
			return null;
		}
	}
}
