using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaskDetailsPart : PWAPart
{
	protected override Guid? HomePageUID => PageGuid.Details;

	protected override string SPRibbonScript => PJUtility.FormatString("\r\n                   taskDetailsComponent = new ProjectServer.Ribbon.TaskDetailsComponent('{0}');\r\n                   ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addPageComponent(taskDetailsComponent);\r\n            ", PJUtility.PJEscape(PsiUrl));

	protected override bool HideBrowseTab => true;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_TaskDetails_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_TaskDetails_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_TaskDetails, RibbonContextualGroupCommand.TaskDetailsGroup)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	protected override void PWA_OnPreRender(EventArgs e)
	{
		base.PWA_OnPreRender(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.teammembers.js"), false);
		CssRegistration.Register("Themable/layouts.css");
		LogUserEngagement("TaskDetails");
	}

	protected override void PWA_CreateChildControls()
	{
		base.PWA_CreateChildControls();
		((Control)(object)this).Controls.Clear();
		TaskDetails taskDetails = (TaskDetails)((Control)(object)this).Page.LoadControl(PJUtility.PWALibraryPathFromRoot("TaskDetails.ascx"));
		taskDetails.PjContext = PjContext;
		((Control)(object)this).Controls.Add(taskDetails);
	}
}
