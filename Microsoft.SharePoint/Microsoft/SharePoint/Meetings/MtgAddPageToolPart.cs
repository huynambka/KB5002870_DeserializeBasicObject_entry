using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E82 RID: 11906
	internal sealed class MtgAddPageToolPart : MtgPagePropertiesToolPart
	{
		// Token: 0x0601CCD7 RID: 117975 RVA: 0x009D4849 File Offset: 0x009D2A49
		public MtgAddPageToolPart()
		{
			this.ChromeType = PartChromeType.None;
		}

		// Token: 0x0601CCD8 RID: 117976 RVA: 0x009D4858 File Offset: 0x009D2A58
		protected override string GetPageTitle()
		{
			return null;
		}

		// Token: 0x0601CCD9 RID: 117977 RVA: 0x009D485B File Offset: 0x009D2A5B
		protected override string GetPageFileName()
		{
			return null;
		}

		// Token: 0x0601CCDA RID: 117978 RVA: 0x009D485E File Offset: 0x009D2A5E
		protected override string GetID()
		{
			return null;
		}

		// Token: 0x0601CCDB RID: 117979 RVA: 0x009D4861 File Offset: 0x009D2A61
		protected override bool IsPageLocal()
		{
			return false;
		}

		// Token: 0x0601CCDC RID: 117980 RVA: 0x009D4864 File Offset: 0x009D2A64
		protected override bool IsSettingsPane()
		{
			return false;
		}

		// Token: 0x0601CCDD RID: 117981 RVA: 0x009D4868 File Offset: 0x009D2A68
		public override void ApplyChanges()
		{
			SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_Title", SPRequestParameterSource.Form);
			bool flag = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_PageScope", SPRequestParameterSource.Form) == "0";
			string text = homepageLib.RootFolder.Url;
			if (flag)
			{
				text = base.Web.MeetingInformation.MakeInstanceFolder(text);
			}
			SPFolder folder = base.Web.GetFolder(text);
			SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, folder);
			if (pageItems.Count >= 10)
			{
				string text2 = ((flag || base.Web.MeetingCount == 0 || base.Web.MeetingCount == 1) ? "MtgPageLocalScope" : "MtgPageGlobalScope");
				throw new WebPartPageUserException(WebPartPageResource.GetString("MtgPageLimit", new object[] { WebPartPageResource.GetString(text2) }));
			}
			bool flag2 = false;
			string text3 = null;
			try
			{
				base.ValidatePageName(ref value);
				SPMeeting meetingInformation = SPMeeting.GetMeetingInformation(base.Web);
				meetingInformation.AddPage(value, flag ? meetingInformation.InstanceId : 0, out text3);
			}
			catch (SPException ex)
			{
				flag2 = true;
				if (ex.ErrorCode == -2130575257)
				{
					base.ParentToolPane.ErrorText = WebPartPageResource.GetString("MtgPageAlreadyExists");
				}
				else if (ex.ErrorCode == -2130575245 || ex.ErrorCode == -2130575312)
				{
					base.ParentToolPane.ErrorText = WebPartPageResource.GetString("MtgInvalidCharsInPageName");
				}
				else
				{
					base.ParentToolPane.ErrorText = ex.Message;
				}
			}
			catch (WebPartPageUserException ex2)
			{
				flag2 = true;
				base.ParentToolPane.ErrorText = ex2.Message;
			}
			catch
			{
				flag2 = true;
				base.ParentToolPane.ErrorText = WebPartPageResource.GetString("GenericErrorText");
			}
			if (!flag2 && text3 != null)
			{
				SPUtility.Redirect(text3 + "?PageView=Shared&DisplayMode=" + SPWebPartManager.ExtensibleViewDisplayMode.Name + "&ToolPaneState=0&WPID=MtgTlPart_NavBar", SPRedirectFlags.Static, this.Context);
			}
		}
	}
}
