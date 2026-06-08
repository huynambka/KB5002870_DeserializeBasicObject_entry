using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class NavigationTermSetAttachedWeb
{
	internal const string TagTimestamp = "Timestamp";

	internal const string TagSiteId = "SiteId";

	internal const string TagWebId = "WebId";

	internal const string TagOriginalUrl = "OriginalUrl";

	private readonly Guid siteId;

	private readonly Guid webId;

	private readonly string originalUrl;

	private DateTime timestamp;

	internal DateTime Timestamp => timestamp;

	internal Guid SiteId => siteId;

	internal Guid WebId => webId;

	internal string OriginalUrl => originalUrl;

	internal bool IsEquivalentTo(NavigationTermSetAttachedWeb other)
	{
		CommonUtilities.ConfirmNotNull(other, "other");
		if (SiteId == other.SiteId)
		{
			return WebId == other.WebId;
		}
		return false;
	}

	internal int CalculateEstimatedSize()
	{
		int num = 0;
		checked
		{
			num += CachedObjectUtils.EstimateSize(siteId);
			num += CachedObjectUtils.EstimateSize(webId);
			num += CachedObjectUtils.EstimateSize(originalUrl);
			return num + CachedObjectUtils.EstimateSize(timestamp);
		}
	}

	internal NavigationTermSetAttachedWeb GetWithUpdatedTimestamp()
	{
		return new NavigationTermSetAttachedWeb(siteId, webId, originalUrl, DateTime.UtcNow);
	}

	internal void WriteToAccessor(PropertyBagAccessor accessor)
	{
		accessor.SetGuid("SiteId", SiteId);
		accessor.SetGuid("WebId", WebId);
		accessor.SetString("OriginalUrl", OriginalUrl, string.Empty);
		accessor.SetDateTime("Timestamp", Timestamp);
	}

	internal static void WriteToAccessorWithNull(PropertyBagAccessor accessor, NavigationTermSetAttachedWeb attachedWeb)
	{
		if (attachedWeb == null)
		{
			accessor.SetGuid("SiteId", null);
			accessor.SetGuid("WebId", null);
			accessor.SetString("OriginalUrl", null);
			accessor.SetDateTime("Timestamp", null);
		}
		else
		{
			attachedWeb.WriteToAccessor(accessor);
		}
	}

	internal static NavigationTermSetAttachedWeb ReadFromAccessorWithNull(PropertyBagAccessor accessor)
	{
		if (!accessor.GetGuid("WebId").HasValue)
		{
			return null;
		}
		Guid requiredGuid = accessor.GetRequiredGuid("SiteId");
		Guid requiredGuid2 = accessor.GetRequiredGuid("WebId");
		string text = accessor.GetString("OriginalUrl") ?? string.Empty;
		DateTime requiredDateTime = accessor.GetRequiredDateTime("Timestamp");
		return new NavigationTermSetAttachedWeb(requiredGuid, requiredGuid2, text, requiredDateTime);
	}

	internal NavigationTermSetAttachedWeb()
		: this(Guid.Empty, Guid.Empty, string.Empty, default(DateTime))
	{
	}

	internal NavigationTermSetAttachedWeb(SPWeb web)
		: this(web.Site.ID, web.ID, web.Url, DateTime.UtcNow)
	{
	}

	internal NavigationTermSetAttachedWeb(Guid siteId, Guid webId, string originalUrl, DateTime timestamp)
	{
		CommonUtilities.ConfirmNotNull(originalUrl, "originalUrl");
		this.siteId = siteId;
		this.webId = webId;
		this.originalUrl = originalUrl;
		this.timestamp = timestamp;
	}
}
