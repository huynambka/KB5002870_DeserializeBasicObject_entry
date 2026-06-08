using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002692 RID: 9874
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSelectStandardFormButton : SPMobileButtonNavigation
	{
		// Token: 0x17007340 RID: 29504
		// (get) Token: 0x06017DD9 RID: 97753 RVA: 0x00909558 File Offset: 0x00907758
		protected override bool DisplayNavigation
		{
			get
			{
				SPMobilePeoplePickerForm spmobilePeoplePickerForm = base.Form as SPMobilePeoplePickerForm;
				return spmobilePeoplePickerForm != null && this.MobileStandardForm != null;
			}
		}

		// Token: 0x06017DDA RID: 97754 RVA: 0x00909580 File Offset: 0x00907780
		protected override void OnClick(object sender, EventArgs e)
		{
			if (this.MobileStandardForm == null)
			{
				ULS.SendTraceTag(926430305U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileSelectStandardFormButton: Cannot activate {0}.", new object[] { typeof(SPMobileForm) });
				throw new SPException(SPResource.GetString("MobileCannotActivateStandardFormMessage", new object[0]));
			}
			string text = "PeopleSearchResult";
			base.MobilePage.HiddenVariables.Remove(text);
			string text2 = "IsPeopleOnlyField";
			base.MobilePage.HiddenVariables.Remove(text2);
			string text3 = "SelectionGroup";
			base.MobilePage.HiddenVariables.Remove(text3);
			base.MobilePage.ActiveForm = this.MobileStandardForm;
		}

		// Token: 0x17007341 RID: 29505
		// (get) Token: 0x06017DDB RID: 97755 RVA: 0x0090962C File Offset: 0x0090782C
		private SPMobileForm MobileStandardForm
		{
			get
			{
				if (base.MobilePage.Forms != null && base.MobilePage.Forms.Count > 0)
				{
					foreach (object obj in base.MobilePage.Forms)
					{
						Form form = (Form)obj;
						if (form != null)
						{
							SPMobileForm spmobileForm = form as SPMobileForm;
							if (spmobileForm != null && spmobileForm.ID == "__Mobile_StandardForm")
							{
								return spmobileForm;
							}
						}
					}
				}
				ULS.SendTraceTag(926430311U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMobileSelectStandardFormButton: {0} does not contain {1}.", new object[]
				{
					base.MobilePage,
					typeof(SPMobileForm)
				});
				return null;
			}
		}
	}
}
