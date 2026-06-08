using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200240B RID: 9227
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SaveBeforeNavigateHandler : SPRibbonCommandHandler, ICallbackEventHandler
	{
		// Token: 0x06016ADF RID: 92895 RVA: 0x008A98A5 File Offset: 0x008A7AA5
		public SaveBeforeNavigateHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CBA RID: 27834
		// (get) Token: 0x06016AE0 RID: 92896 RVA: 0x008A98AE File Offset: 0x008A7AAE
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateSaveBeforeNavigate";
			}
		}

		// Token: 0x17006CBB RID: 27835
		// (get) Token: 0x06016AE1 RID: 92897 RVA: 0x008A98B8 File Offset: 0x008A7AB8
		public override string HandlerCommand
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("__theFormPostData = \"\";__theFormPostCollection=new Array(); WebForm_OnSubmit();");
				stringBuilder.Append("WebForm_InitCallback();_spResetFormOnSubmitCalledFlag();");
				stringBuilder.Append(this.Page.ClientScript.GetCallbackEventReference(this, "'" + this.ClientSideCommandId + "'", "SP.Ribbon.PageState.PageStateHandler.SaveBeforeNavigateCallback", "SP.Ribbon.PageState.SaveBeforeNavigateCallback", true));
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06016AE2 RID: 92898 RVA: 0x008A9921 File Offset: 0x008A7B21
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ICallbackEventHandler.RaiseCallbackEvent(string inputEventArgument)
		{
		}

		// Token: 0x06016AE3 RID: 92899 RVA: 0x008A9924 File Offset: 0x008A7B24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		string ICallbackEventHandler.GetCallbackResult()
		{
			WikiEditPage wikiEditPage = this.Page as WikiEditPage;
			if (wikiEditPage != null)
			{
				try
				{
					((WikiEditPage)this.Page).SaveBeforeNavigate();
					goto IL_0038;
				}
				catch (Exception ex)
				{
					base.SetGenericErrorMessage(ex);
					goto IL_0038;
				}
			}
			this.parentStateControl.EnsureItemSavedIfEditMode(false);
			IL_0038:
			this.parentStateControl.PopulateStates();
			return base.BuildReturnValue(SPResource.GetString("PageStateNotificationSave", new object[0]));
		}
	}
}
