using System;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal sealed class MtgPageSettingsToolPart : MtgPagePropertiesToolPart
{
	private const long V_DOC_ALREADY_EXISTS = -2130245374L;

	private const long V_BAD_CHARS_IN_URL = -2130245264L;

	private string m_pageTitle;

	private string m_pageFileName;

	private string m_id;

	private bool m_initedProps;

	private bool m_isLocal;

	public MtgPageSettingsToolPart()
	{
		ChromeType = PartChromeType.None;
	}

	private void InitProps()
	{
		if (m_initedProps)
		{
			return;
		}
		SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
		string serverRelativeUrlFromUrl = base.Web.GetServerRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(Page.Request, base.Web.Request).ToString(), includeQueryString: false, canonicalizeUrl: false);
		Utility.SplitUrl(serverRelativeUrlFromUrl, out var dirName, out var leafName);
		m_isLocal = SPUtility.StsCompareStrings("/" + dirName, base.Web.MeetingInformation.MakeInstanceFolder(homepageLib.RootFolder.ServerRelativeUrl));
		int num = leafName.LastIndexOf('.');
		if (num > 0)
		{
			m_pageFileName = leafName.Substring(0, num);
		}
		string text = homepageLib.RootFolder.Url;
		if (m_isLocal)
		{
			text = base.Web.MeetingInformation.MakeInstanceFolder(text);
		}
		SPFolder folder = base.Web.GetFolder(text);
		SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, folder);
		string text2 = null;
		foreach (SPListItem item in pageItems)
		{
			text2 = item.GetValue("FileRef").ToString();
			if (SPUtility.StsCompareStrings(text2, serverRelativeUrlFromUrl))
			{
				m_pageTitle = MtgUtility.GetLeafName(item);
				m_id = item.ID.ToString(CultureInfo.InvariantCulture);
			}
		}
		m_initedProps = true;
	}

	protected override bool IsSettingsPane()
	{
		return true;
	}

	protected override string GetPageTitle()
	{
		InitProps();
		return m_pageTitle;
	}

	protected override string GetPageFileName()
	{
		InitProps();
		return m_pageFileName;
	}

	protected override string GetID()
	{
		InitProps();
		return m_id;
	}

	protected override bool IsPageLocal()
	{
		InitProps();
		return m_isLocal;
	}

	private void SetStateAsDirty()
	{
		m_initedProps = false;
	}

	public void OnApplyButtonClick()
	{
		ApplyChangesCore(fApply: true);
	}

	public override void ApplyChanges()
	{
		ApplyChangesCore(fApply: false);
	}

	internal void ApplyChangesCore(bool fApply)
	{
		if (MtgUtility.IsDefaultHomepage(base.Web, Page.Request))
		{
			return;
		}
		try
		{
			string strPageName = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_Title", SPRequestParameterSource.Form);
			ValidatePageName(ref strPageName);
			SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
			if (homepageLib == null)
			{
				return;
			}
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_ID", SPRequestParameterSource.Form);
			string webRelativeUrlFromUrl = base.Web.GetWebRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(Page.Request, base.Web.Request).ToString(), includeQueryString: false, canonicalizeUrl: false);
			Utility.SplitUrl(webRelativeUrlFromUrl, out var dirName, out var leafName);
			bool flag = SPUtility.StsCompareStrings(dirName, base.Web.MeetingInformation.MakeInstanceFolder(homepageLib.RootFolder.Url));
			string text = homepageLib.RootFolder.Url;
			if (flag)
			{
				text = base.Web.MeetingInformation.MakeInstanceFolder(text);
			}
			bool flag2 = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_PageScope", SPRequestParameterSource.Form) == "0";
			string text2 = string.Empty;
			if (fApply)
			{
				text2 = MtgUtility.GetOpenToolPaneQuery(Page);
			}
			if (flag != flag2)
			{
				int num = leafName.IndexOf('?');
				if (num >= 0)
				{
					leafName = leafName.Substring(0, num);
				}
				SPFile file = base.Web.GetFile(SPResourcePath.FromDecodedUrlUnsafe(text + "/" + leafName));
				string text3 = homepageLib.RootFolder.Url;
				if (flag2)
				{
					text3 = base.Web.MeetingInformation.MakeInstanceFolder(text3);
				}
				SPFolder folder = base.Web.GetFolder(text3);
				SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, folder);
				string text4 = text3 + "/" + strPageName + ".aspx";
				if (pageItems.Count < 10)
				{
					file.MoveTo(text4);
					SPUtility.Redirect(MtgUtility.GetServerRelativeUrl(base.Web) + text4 + text2, SPRedirectFlags.Static, Context);
					return;
				}
				string name = ((flag2 || base.Web.MeetingCount == 0 || base.Web.MeetingCount == 1) ? "MtgPageLocalScope" : "MtgPageGlobalScope");
				throw new WebPartPageUserException(WebPartPageResource.GetString("MtgPageLimit", WebPartPageResource.GetString(name)));
			}
			SPFolder folder2 = base.Web.GetFolder(text);
			SPListItemCollection pageItems2 = MtgUtility.GetPageItems(homepageLib, folder2);
			for (int i = 0; i < pageItems2.Count; i++)
			{
				SPListItem sPListItem = pageItems2[i];
				if (sPListItem.ID == Convert.ToInt32(value))
				{
					sPListItem.SetValue("BaseName", strPageName, protectFields: true);
					sPListItem.Update();
					SetStateAsDirty();
					break;
				}
			}
			SPUtility.Redirect(MtgUtility.GetServerRelativeUrl(base.Web) + text + "/" + strPageName + ".aspx" + text2, SPRedirectFlags.Static, Context);
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode == -2130575257 || (long)ex.ErrorCode == -2130245374)
			{
				base.ParentToolPane.ErrorText = WebPartPageResource.GetString("MtgPageAlreadyExists");
			}
			else if (ex.ErrorCode == -2130575245 || ex.ErrorCode == -2130575312 || (long)ex.ErrorCode == -2130245264)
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
			base.ParentToolPane.ErrorText = ex2.Message;
		}
		catch
		{
			base.ParentToolPane.ErrorText = WebPartPageResource.GetString("MtgSettingsGenericError");
		}
	}
}
