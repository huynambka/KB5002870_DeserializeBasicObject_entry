using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DisplayTranslationStatusAction : TranslationConsoleAction
{
	[DataContract]
	internal class JsonTranslationStatusTranslation
	{
		[DataMember]
		internal string url;
	}

	private const string translationStateListName = "Translation Status";

	internal DisplayTranslationStatusAction()
		: base(checkTranslationEnabled: true)
	{
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return TranslationCurrentlyEnabled(currentState, isMachineTranslation: false);
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[5] { "Ribbon.WikiPageTab", "Ribbon.Library", "Ribbon.Document", "Ribbon.ListItem", "Ribbon.List" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonTranslationStatusTranslation jsonTranslationStatusTranslation = new JsonTranslationStatusTranslation();
		jsonTranslationStatusTranslation.url = DisplayTranslationStatusPostBack();
		jsonTranslationStatusTranslation.OutputJson(Page, "displayTranslationStatus");
	}

	internal string DisplayTranslationStatusPostBack()
	{
		return Page.ClientScript.GetPostBackEventReference(this, null);
	}

	public override void RaisePostBackEvent(string eventArgument)
	{
		string text = null;
		SPList list = null;
		CommonUtilities.TryGetListByUrl(SPContext.Current.Site.RootWeb, "Translation Status", out list);
		if (list != null)
		{
			SPFolder val = null;
			SPFolderCollection subFolders = list.RootFolder.SubFolders;
			string folderNameForUser = CommonUtilities.GetFolderNameForUser(SPContext.Current.Web.CurrentUser);
			try
			{
				val = subFolders[folderNameForUser];
			}
			catch (ArgumentException)
			{
			}
			if (val != null)
			{
				text = SPUrlUtility.CombineUrl(SPContext.Current.Site.RootWeb.Url, val.Url);
			}
		}
		if (text == null)
		{
			text = SPUrlUtility.CombineUrl(SPContext.Current.Site.RootWeb.Url, "Translation Status");
		}
		SPUtility.Redirect(text, (SPRedirectFlags)0, Context);
	}
}
