using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ResourcePlansWebPartPage : PJBaseWebPartPage
{
	protected PageProperty idPageProperty;

	public override Guid PageUID => PageGuid.Resource_Plans;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.Ribbon.js", false);
		idPageProperty.Title = GetPageTitle();
	}

	private string GetPageTitle()
	{
		string text = ((Control)(object)this).Page.Request["_projectUID"];
		Guid result = Guid.Empty;
		if (!string.IsNullOrEmpty(text))
		{
			Guid.TryParse(text, out result);
		}
		string text2 = base.PjContext.PSI.PWAWebService.ProjectGetProjectNameFromProjectUid(result, DataStoreEnum.WorkingStore);
		return PJUtility.FormatString(string.IsNullOrEmpty(text2) ? PJUtility.GetLocalizedString("ROOTFILES_RESOURCEPLANS_PAGE_TITLE") : PJUtility.GetLocalizedString("ROOTFILES_RESOURCEPLANS_PAGE_TITLE"), text2);
	}
}
