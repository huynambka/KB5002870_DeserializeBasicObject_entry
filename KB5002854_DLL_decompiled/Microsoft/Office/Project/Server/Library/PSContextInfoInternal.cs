using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library;

internal class PSContextInfoInternal : IPSContextInfoInternal, ITextConvCultureProvider
{
	public Guid SiteGuid { get; set; }

	public int UrlZone { get; set; }

	public Guid RawPWAWebId { get; private set; }

	public Guid PWAWebId
	{
		get
		{
			if (RawPWAWebId == Guid.Empty)
			{
				RawPWAWebId = DeterminePwaWebId(SiteGuid, UrlZone);
			}
			return RawPWAWebId;
		}
	}

	public Guid RequestSiteId { get; private set; }

	public Guid RequestWebId { get; private set; }

	public Guid UlsCorrelationUid { get; set; }

	public Guid TrackingGuid { get; set; }

	public CultureInfo LanguageCulture { get; set; }

	public CultureInfo LocaleCulture { get; set; }

	public bool IsWindowsUser { get; set; }

	public string UserName { get; set; }

	public Guid UserGuid { get; set; }

	public string DelegateName { get; set; }

	public Guid DelegateGuid { get; set; }

	public bool OmitDatasetSchema { get; set; }

	public PSContextInfoInternal()
	{
	}

	public PSContextInfoInternal(bool isWindowsUser, string userName, Guid userGuid, Guid trackingGuid, Guid siteGuid, int urlZone, Guid webGuid, Guid requestSiteId, Guid requestWebId, CultureInfo languageCulture, CultureInfo localeCulture, Guid delegateGuid, string delegateName, bool omitDatasetSchema)
	{
		SiteGuid = siteGuid;
		UrlZone = urlZone;
		RawPWAWebId = webGuid;
		RequestSiteId = requestSiteId;
		RequestWebId = requestWebId;
		TrackingGuid = trackingGuid;
		LanguageCulture = languageCulture;
		LocaleCulture = localeCulture;
		IsWindowsUser = isWindowsUser;
		UserName = userName;
		UserGuid = userGuid;
		DelegateGuid = delegateGuid;
		DelegateName = delegateName;
		OmitDatasetSchema = omitDatasetSchema;
	}

	private static Guid DeterminePwaWebId(Guid siteId, int zone)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string key = "PWAWebId_Site" + siteId.ToString(null, CultureInfo.InvariantCulture);
		Guid? pwaWebId = null;
		if (HttpContext.Current != null)
		{
			pwaWebId = HttpContext.Current.Items[key] as Guid?;
		}
		if (!pwaWebId.HasValue)
		{
			ref Guid? reference = ref pwaWebId;
			reference = Guid.Empty;
			SPSite val = new SPSite(siteId, (SPUrlZone)zone, SPUserToken.SystemAccount);
			try
			{
				SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb pwaweb)
				{
					pwaWebId = pwaweb.ID;
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items[key] = pwaWebId.Value;
			}
		}
		return pwaWebId.Value;
	}

	public PSContextInfo ConvertToPublicPSContextInfo()
	{
		return new PSContextInfo(IsWindowsUser, UserName, UserGuid, TrackingGuid, SiteGuid, UrlZone, LanguageCulture, LocaleCulture, DelegateGuid, DelegateName);
	}
}
