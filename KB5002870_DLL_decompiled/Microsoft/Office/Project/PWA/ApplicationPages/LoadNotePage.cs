using System;
using System.Security.Permissions;
using System.Web.UI;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class LoadNotePage : PJWebPage
{
	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.None;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		if (((Page)(object)this).Request["taskid"].Length > 0)
		{
			Guid taskid = new Guid(((Page)(object)this).Request["taskid"]);
			byte[] array = PJContext.Current.PSI.StatusingWebService.ReadPublishedNoteForTask(taskid);
			if (array != null)
			{
				((Page)(object)this).Response.BinaryWrite(array);
			}
		}
		LogUserEngagement("LoadNote");
	}
}
