using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200240E RID: 9230
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class PublishCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler, IPostBackEventHandler
	{
		// Token: 0x06016AEF RID: 92911 RVA: 0x008A9AF9 File Offset: 0x008A7CF9
		public PublishCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CC3 RID: 27843
		// (get) Token: 0x06016AF0 RID: 92912 RVA: 0x008A9B02 File Offset: 0x008A7D02
		protected override string WaitForCallbackStringId
		{
			get
			{
				return "PageStateWaitScreenPublishing";
			}
		}

		// Token: 0x17006CC4 RID: 27844
		// (get) Token: 0x06016AF1 RID: 92913 RVA: 0x008A9B09 File Offset: 0x008A7D09
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupPublish";
			}
		}

		// Token: 0x06016AF2 RID: 92914 RVA: 0x008A9B10 File Offset: 0x008A7D10
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string evtHandler)
		{
		}

		// Token: 0x06016AF3 RID: 92915 RVA: 0x008A9B14 File Offset: 0x008A7D14
		internal static void LaunchDefaultApprovalWorkflow(SPListItem item, Guid approvalWorkflowId, string sourceParam)
		{
			SPList parentList = item.ParentList;
			if (parentList.WorkflowAssociations.UpdateAssociationsToLatestVersion())
			{
				parentList.Lists.SetListsStateAsDirty();
				SPList list = parentList.ParentWeb.GetList(SPResourcePath.GetDecodedUrlOrDefault(parentList.RootFolder.ServerRelativePath));
				approvalWorkflowId = list.DefaultContentApprovalWorkflowId;
			}
			string text = (string.IsNullOrEmpty(sourceParam) ? SPPageStateContext.RealCurrentUri.PathAndQuery : sourceParam);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPUtility.DetermineLayoutsUrl(null, HttpContext.Current, false, false));
			stringBuilder.Append("IniWrkflIp.aspx");
			stringBuilder.Append("?List=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(parentList.ID.ToString()));
			stringBuilder.Append("&ID=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(item.ID.ToString(CultureInfo.InvariantCulture)));
			stringBuilder.Append("&TemplateId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(approvalWorkflowId.ToString()));
			stringBuilder.Append("&Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(PageStateUtilities.CleanDisplayModeUrl(text)));
			PageStateUtilities.CleanRedirect(stringBuilder.ToString(), true, true);
		}

		// Token: 0x06016AF4 RID: 92916 RVA: 0x008A9C4C File Offset: 0x008A7E4C
		private void Publish()
		{
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
			if (SPPageStateContext.ContextualFile.CheckOutType != SPFile.SPCheckOutType.None)
			{
				SPPageStateContext.ContextualFile.CheckIn(value);
				ULS.SendTraceTag(909403448U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Checked in current page: {0}", new object[] { this.parentStateControl.ContextUri });
			}
			Guid defaultContentApprovalWorkflowId = SPPageStateContext.ContextualListItem.ParentList.DefaultContentApprovalWorkflowId;
			if (defaultContentApprovalWorkflowId != Guid.Empty)
			{
				PublishCommandHandler.LaunchDefaultApprovalWorkflow(SPPageStateContext.ContextualListItem, defaultContentApprovalWorkflowId, null);
				return;
			}
			if (SPPageStateContext.ContextualList.EnableMinorVersions)
			{
				SPPageStateContext.ContextualFile.Publish(value);
				ULS.SendTraceTag(909403449U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Published current page: {0}", new object[] { this.parentStateControl.ContextUri });
			}
			if (SPPageStateContext.ContextualList.EnableModeration)
			{
				SPPageStateContext.ContextualFile.Approve(value);
				ULS.SendTraceTag(909403489U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Approved current page: {0}", new object[] { this.parentStateControl.ContextUri });
			}
		}

		// Token: 0x06016AF5 RID: 92917 RVA: 0x008A9D68 File Offset: 0x008A7F68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual string GetCallbackResult()
		{
			try
			{
				string workflowPostbackCommand = base.WorkflowPostbackCommand;
				if (!string.IsNullOrEmpty(workflowPostbackCommand))
				{
					return workflowPostbackCommand;
				}
				this.Publish();
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(909403505U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to publish page ({0}) : {1}", new object[]
				{
					this.parentStateControl.ContextUri,
					ex.Message
				});
				base.SetGenericErrorMessage(ex);
			}
			base.RefreshPageState();
			return base.BuildReturnValue(SPResource.GetString("PageStateNotificationFilePublished", new object[0]));
		}

		// Token: 0x06016AF6 RID: 92918 RVA: 0x008A9E00 File Offset: 0x008A8000
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument == this.ClientSideCommandId)
			{
				try
				{
					if (this.parentStateControl.EnsureItemSavedIfEditMode(false))
					{
						this.Publish();
						PageStateUtilities.CleanRedirect(this.parentStateControl.ContextUri, false, true);
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(909403510U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to publish page ({0}) : {1}", new object[]
					{
						this.parentStateControl.ContextUri,
						ex.Message
					});
					base.SetGenericErrorMessage(ex);
				}
			}
		}

		// Token: 0x17006CC5 RID: 27845
		// (get) Token: 0x06016AF7 RID: 92919 RVA: 0x008A9E94 File Offset: 0x008A8094
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultSwitchModeHandlerCommand;
			}
		}

		// Token: 0x17006CC6 RID: 27846
		// (get) Token: 0x06016AF8 RID: 92920 RVA: 0x008A9E9C File Offset: 0x008A809C
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isPublishEnabled();";
			}
		}
	}
}
