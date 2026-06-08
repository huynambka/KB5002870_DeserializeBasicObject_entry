using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Portal.Project;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:ProjectSearchBrowseWebpart")]
public class ProjectSearchBrowseWebpart : WebPart
{
	[DefaultValue(ProjectDisplayMode.TopRecommendations)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public ProjectDisplayMode Mode { get; set; }

	[DefaultValue("Documents")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string CategoryString { get; set; }

	protected ProjectSearchBrowseUserControl ProjectSearchBrowseControl { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		string virtualPath = "~/" + SPUtility.ContextControlTemplatesFolder + "/ProjectSearchBrowseUserControl.ascx";
		Control control = Page.LoadControl(virtualPath);
		ProjectSearchBrowseUserControl projectSearchBrowseUserControl = control as ProjectSearchBrowseUserControl;
		if (projectSearchBrowseUserControl != null)
		{
			projectSearchBrowseUserControl.Mode = Mode;
			projectSearchBrowseUserControl.CategoryString = CategoryString;
			projectSearchBrowseUserControl.Title = Title;
			projectSearchBrowseUserControl.Description = Description;
		}
		ProjectSearchBrowseControl = projectSearchBrowseUserControl;
		Controls.Add(control);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!SocialUtility.CanUseSocialFeatures(SPContext.Current))
		{
			Hidden = true;
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ChromeType = PartChromeType.None;
		base.Attributes.Add("style", "display:none");
	}
}
