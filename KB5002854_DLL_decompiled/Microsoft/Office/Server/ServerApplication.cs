using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server;

internal sealed class ServerApplication
{
	private const string s_PortalSRPCacheKey = "SharePoint:PortalSRP";

	internal static string[] rgsCollationNames = new string[50]
	{
		"Albanian_CI_AI", "Arabic_CI_AI", "Chinese_Simplified_Pinyin_100_CI_AS", "Chinese_PRC_Stroke_CI_AI", "Chinese_Taiwan_Bopomofo_CI_AI", "Chinese_Taiwan_Stroke_CI_AI", "Croatian_CI_AI", "Cyrillic_General_CI_AI", "Czech_CI_AI", "Danish_Norwegian_CI_AI",
		"Estonian_CI_AI", "Finnish_Swedish_CI_AI", "French_CI_AI", "Georgian_Modern_Sort_CI_AI", "German_PhoneBook_CI_AI", "Greek_CI_AI", "Hebrew_CI_AI", "Hindi_CI_AI", "Hungarian_CI_AI", "Hungarian_Technical_CI_AI",
		"Icelandic_CI_AI", "Japanese_CI_AI", "Japanese_Unicode_CI_AI", "Korean_Wansung_CI_AI", "Korean_Wansung_Unicode_CI_AI", "Latin1_General_CI_AI", "Latvian_CI_AI", "Lithuanian_CI_AI", "Lithuanian_Classic_CI_AI", "Traditional_Spanish_CI_AI",
		"Modern_Spanish_CI_AI", "Polish_CI_AI", "Romanian_CI_AI", "Slovak_CI_AI", "Slovenian_CI_AI", "Thai_CI_AI", "Turkish_CI_AI", "Ukrainian_CI_AI", "Vietnamese_CI_AI", "Azeri_Cyrillic_90_CI_AI",
		"Azeri_Latin_90_CI_AI", "Chinese_Hong_Kong_Stroke_90_CI_AI", "Divehi_90_CI_AI", "Indic_General_90_CI_AI", "Kazakh_90_CI_AI", "Macedonian_FYROM_90_CI_AI", "Syriac_90_CI_AI", "Tatar_90_CI_AI", "Uzbek_Latin_90_CI_AI", "Chinese_Simplified_Pinyin_160_CI_AI_SC_UTF8"
	};

	internal static int[] rgpLCIDs = new int[50]
	{
		1052, 1025, 2052, 133124, 197636, 1028, 1050, 1026, 1029, 1030,
		1061, 1035, 1036, 66615, 66567, 1032, 1037, 1081, 1038, 4174,
		1039, 1041, 66577, 1042, 1042, 2070, 1062, 1063, 2087, 1034,
		3082, 1045, 1048, 1051, 1060, 1054, 1055, 1058, 1066, 2092,
		1068, 3076, 1125, 1081, 1087, 1071, 1114, 1092, 1091, 2052
	};

	internal static CultureInfo CurrentSiteCulture
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return CultureInfo.CurrentCulture;
			}
			return SPControl.GetContextWeb(current).Locale;
		}
	}

	internal static SPUrlZone CurrentUrlZone
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				try
				{
					SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
					return contextSite.Zone;
				}
				catch
				{
					ULS.ShipAssertTag(913339234u, ULSCat.msoulscat_OSRV_General, condition: false);
				}
			}
			return (SPUrlZone)0;
		}
	}

	internal static bool IsSPO => SPFarm.IsSPO;

	private ServerApplication()
	{
	}

	internal static string GetCanonicalUrl(string url)
	{
		return SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(url);
	}

	internal static string GetMappedUrl(string canonicalUrl, SPUrlZone zone)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return SPFarm.Local.AlternateUrlCollections.DeserializeUrlFromStorage(canonicalUrl, zone);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal static string GetMappedUrl(string canonicalUrl)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return SPFarm.Local.AlternateUrlCollections.DeserializeUrlFromStorage(canonicalUrl, CurrentUrlZone);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static Microsoft.Office.Server.Security.SecurityContext BeginSecurityContext()
	{
		return Microsoft.Office.Server.Security.SecurityContext.RevertToSelf();
	}

	internal static SPWeb CurrentWeb()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("Exception_ServerApplication_cs0"));
		}
		return SPControl.GetContextWeb(current);
	}
}
