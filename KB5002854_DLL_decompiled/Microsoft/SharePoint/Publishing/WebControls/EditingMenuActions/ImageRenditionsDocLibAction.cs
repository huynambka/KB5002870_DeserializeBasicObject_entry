using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ImageRenditionsDocLibAction : ConsoleAction
{
	[DataContract]
	internal class JsonImageRenditions
	{
		[DataMember]
		internal string[] imageExtensions;
	}

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.Library" };
	}

	public override void RegisterClientData()
	{
		if (SiteImageRenditions.IsGeneratingRenditions)
		{
			JsonImageRenditions jsonImageRenditions = new JsonImageRenditions();
			jsonImageRenditions.imageExtensions = MediaWebPart.ImageFileExtensions.ToArray();
			jsonImageRenditions.OutputJson(Page, "imageRenditionData");
			string text = "\r\nSP.SOD.executeFunc('SP.Ribbon.js', 'SP.Ribbon', function() \r\n{\r\n    SP.SOD.executeFunc('SP.UI.Pub.Ribbon.js', 'Pub.Ribbon', function() \r\n    { \r\n        Pub.Ribbon.ManageImageRenditionsCommands.showImageRenditionTab(); \r\n    });\r\n});";
			SPPageContentManager.RegisterStartupScript(Page, typeof(ImageRenditionsDocLibAction), "renditionRibbonInit", text);
			((Ribbon)(object)SPRibbon.GetCurrent(Page))?.MakeTabAvailable("Ribbon.DocLibImage.Image");
			RegisterDefaultScript();
		}
	}
}
