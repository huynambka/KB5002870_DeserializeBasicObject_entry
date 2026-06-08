using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ImageRenditionsRTEAction : ConsoleAction
{
	[DataContract]
	internal class JsonImageRendition
	{
		[DataMember]
		internal string Name;

		[DataMember]
		internal int Id;
	}

	[DataContract]
	internal class JsonImageRenditions
	{
		[DataMember]
		internal JsonImageRendition[] Renditions;
	}

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.Image.Image" };
	}

	public override void RegisterClientData()
	{
		SPContext current = SPContext.Current;
		if (current != null && current.Site != null && SiteImageRenditions.IsGeneratingRenditions)
		{
			ImageRenditionCollection renditionsCached = SiteImageRenditions.GetRenditionsCached(current.Site.ID);
			if (renditionsCached != null && renditionsCached.Count > 0)
			{
				JsonImageRenditions jsonImageRenditions = new JsonImageRenditions();
				List<JsonImageRendition> list = new List<JsonImageRendition>();
				list.Add(new JsonImageRendition
				{
					Id = -1,
					Name = (HttpContext.GetGlobalResourceObject("cms", "asseteditimage_rendition_default", CultureInfo.CurrentUICulture) as string)
				});
				list.AddRange(renditionsCached.Select((ImageRendition r) => new JsonImageRendition
				{
					Id = r.Id,
					Name = r.DisplayFullName
				}));
				jsonImageRenditions.Renditions = list.ToArray();
				jsonImageRenditions.OutputJson(Page, "imageRenditions");
				return;
			}
		}
		((Ribbon)(object)SPRibbon.GetCurrent(Page))?.TrimById("Ribbon.Image.Image.Renditions.PickRendition");
		RegisterDefaultScript();
	}

	protected override bool ShouldRenderWithoutTabs()
	{
		return RTEV4Action.IsRteRenderingInEditMode();
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		if (RTEV4Action.SkipRteRegistration(Page))
		{
			return false;
		}
		return base.IsCurrentlyEnabled(currentState);
	}
}
