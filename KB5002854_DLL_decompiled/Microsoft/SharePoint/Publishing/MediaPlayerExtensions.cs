using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MediaPlayerExtensions
{
	private const string DefaultMediaPlayerTemplateSourceKey = "__DefaultMediaPlayerTemplateSource";

	public static void SetDefaultMediaPlayerTemplateSource(SPWeb web, string templateSource)
	{
		if (web != null)
		{
			CommonUtilities.SetStringProperty(web.AllProperties, "__DefaultMediaPlayerTemplateSource", templateSource);
		}
	}

	public static string GetDefaultMediaPlayerTemplateSource(SPWeb web)
	{
		if (web != null)
		{
			ICacheManager manager = CacheManagerFactory.GetManager(web.Site);
			ICachedArea cachedArea = manager.ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(web));
			if (cachedArea != null)
			{
				return CommonUtilities.GetStringProperty(cachedArea.Properties, "__DefaultMediaPlayerTemplateSource", null);
			}
			return CommonUtilities.GetStringProperty(web.AllProperties, "__DefaultMediaPlayerTemplateSource", null);
		}
		return null;
	}
}
