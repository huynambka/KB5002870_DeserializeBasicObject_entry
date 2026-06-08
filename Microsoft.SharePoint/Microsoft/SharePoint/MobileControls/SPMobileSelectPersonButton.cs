using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002693 RID: 9875
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSelectPersonButton : SPMobileSelectStandardFormButton
	{
		// Token: 0x17007342 RID: 29506
		// (get) Token: 0x06017DDD RID: 97757 RVA: 0x0090970C File Offset: 0x0090790C
		internal string SearchResultListId
		{
			get
			{
				return "__Mobile_PeopleSearchOutput";
			}
		}

		// Token: 0x17007343 RID: 29507
		// (get) Token: 0x06017DDE RID: 97758 RVA: 0x00909714 File Offset: 0x00907914
		internal SPMobilePeopleSearchResultPane SearchResultPane
		{
			get
			{
				if (this.m_searchResultPane == null && !string.IsNullOrEmpty(this.SearchResultListId))
				{
					Control control = SPMobileUtility.FindControl(this.SearchResultListId, base.Form);
					if (control != null)
					{
						this.m_searchResultPane = control as SPMobilePeopleSearchResultPane;
					}
				}
				return this.m_searchResultPane;
			}
		}

		// Token: 0x06017DDF RID: 97759 RVA: 0x0090975D File Offset: 0x0090795D
		protected override void OnClick(object sender, EventArgs e)
		{
			if (this.TrySaveSelectedUserAsHiddenVariable())
			{
				base.OnClick(sender, e);
			}
			this.SearchResultPane.ResultMessageLabel.Text = SPResource.GetString("MobileNoPeopleToSaveMessage", new object[0]);
		}

		// Token: 0x06017DE0 RID: 97760 RVA: 0x00909790 File Offset: 0x00907990
		private bool TrySaveSelectedUserAsHiddenVariable()
		{
			if (this.SearchResultPane != null)
			{
				MobileListItem selection = this.SearchResultPane.SearchResultList.Selection;
				if (selection != null)
				{
					string text = selection.Value + ";#" + selection.Text;
					string text2 = "PickedUpUserValue";
					base.MobilePage.HiddenVariables[text2] = text;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400F331 RID: 62257
		private SPMobilePeopleSearchResultPane m_searchResultPane;
	}
}
