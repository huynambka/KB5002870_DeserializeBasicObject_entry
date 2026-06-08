using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal sealed class MtgAddPageToolPart : MtgPagePropertiesToolPart
{
	public MtgAddPageToolPart()
	{
		ChromeType = PartChromeType.None;
	}

	protected override string GetPageTitle()
	{
		return null;
	}

	protected override string GetPageFileName()
	{
		return null;
	}

	protected override string GetID()
	{
		return null;
	}

	protected override bool IsPageLocal()
	{
		return false;
	}

	protected override bool IsSettingsPane()
	{
		return false;
	}

	public override void ApplyChanges()
	{
		SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
		string strPageName = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_Title", SPRequestParameterSource.Form);
		bool flag = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_PageScope", SPRequestParameterSource.Form) == "0";
		string text = homepageLib.RootFolder.Url;
		if (flag)
		{
			text = base.Web.MeetingInformation.MakeInstanceFolder(text);
		}
		SPFolder folder = base.Web.GetFolder(text);
		SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, folder);
		if (pageItems.Count >= 10)
		{
			string name = ((flag || base.Web.MeetingCount == 0 || base.Web.MeetingCount == 1) ? "MtgPageLocalScope" : "MtgPageGlobalScope");
			throw new WebPartPageUserException(WebPartPageResource.GetString("MtgPageLimit", WebPartPageResource.GetString(name)));
		}
		bool flag2 = false;
		string newPageUrl = null;
		try
		{
			ValidatePageName(ref strPageName);
			SPMeeting meetingInformation = SPMeeting.GetMeetingInformation(base.Web);
			meetingInformation.AddPage(strPageName, flag ? meetingInformation.InstanceId : 0, out newPageUrl);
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
		if (!flag2 && newPageUrl != null)
		{
			SPUtility.Redirect(newPageUrl + "?PageView=Shared&DisplayMode=" + SPWebPartManager.ExtensibleViewDisplayMode.Name + "&ToolPaneState=0&WPID=MtgTlPart_NavBar", SPRedirectFlags.Static, Context);
		}
	}
}
