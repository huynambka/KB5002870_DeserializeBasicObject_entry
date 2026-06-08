using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(PublishingInformationControlDesigner))]
[MdsCompliant(IsCompliant = true)]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:PublishingInformationControl runat=server></{0}:PublishingInformationControl>")]
public sealed class PublishingInformationControl : WebControl
{
	private const string IncludeEffectiveMobileChannelDictionaryKey = "PublishingInformationControlIncludeEffectiveDeviceChannel";

	private const string EffectiveMobileChannelScriptTemplate = "effectiveDeviceChannel='{0}';";

	internal static bool IncludeEffectiveMobileChannel
	{
		get
		{
			bool result = false;
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
				ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
				ICachedArea tryGetRootArea = objectFactory.TryGetRootArea;
				if (tryGetRootArea != null)
				{
					result = tryGetRootArea.Properties["PublishingInformationControlIncludeEffectiveDeviceChannel"] is string strA && string.Compare(strA, "true", StringComparison.OrdinalIgnoreCase) == 0;
				}
				else
				{
					ULS.SendTraceTag(804739u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Cached root web could not be created. Url = '{0}'.", CommonUtilities.CurrentUri.AbsoluteUri);
				}
			}
			return result;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		if (IncludeEffectiveMobileChannel && SPContext.Current.Site != null && Microsoft.SharePoint.Publishing.Mobile.Utilities.IsPublishingMobileFeatureEnabled(SPContext.Current.Site))
		{
			string effectiveDeviceChannelSafely = DeviceChannel.GetEffectiveDeviceChannelSafely();
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "effectiveMobileChannelEmittingScript", string.Format(CultureInfo.InvariantCulture, "effectiveDeviceChannel='{0}';", new object[1] { effectiveDeviceChannelSafely }));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderBeginTag(HtmlTextWriter writer)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderEndTag(HtmlTextWriter writer)
	{
	}
}
