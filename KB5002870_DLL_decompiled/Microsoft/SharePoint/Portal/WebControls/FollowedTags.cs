using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class FollowedTags : PersonalAdminPage
{
	protected Literal FollowTagsPre;

	protected Literal FollowTagsPost;

	protected Literal PageTitle;

	protected Literal PageTitleInTitle;

	protected PlaceHolder FollowedTags_Area;

	protected TaxonomyWebTaggingControl FollowTags_TagControl;

	protected ImageButton FollowTags_AddBtn;

	protected Image FollowTags_CancelBtn_Img;

	protected LinkButton FollowTags_CancelBtn;

	protected System.Web.UI.WebControls.Label FollowTags_ErrorDisplay;

	private PeopleManager objPeopleManager;

	private TaxonomySession currentSession;

	protected override void OnInit(EventArgs e)
	{
		PageTitle.Text = StringResourceManager.GetString((LocStringId)8351);
		PageTitleInTitle.Text = PageTitle.Text;
		base.OnInit(e);
		((Control)(object)this).EnsureChildControls();
		currentSession = new TaxonomySession(base.HostSite);
		objPeopleManager = new PeopleManager();
		InitFollowTags();
		InitFollowedTags();
	}

	protected void InitFollowTags()
	{
		FollowTagsPost.Text = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8352)), new object[2]
		{
			"<a id=\"FollowedTags_FollowTagsLinkOption2\" class=\"ms-followedTags-followTagsLink ms-heroCommandLink\" title=\"" + HttpUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)8353)) + "\" href=\"#\" onclick=\"SP.SOD.executeFunc('followedTags.js', 'showAddFollowHashTags', function(){showAddFollowHashTags();}); return false;\">",
			"</a>"
		});
		FollowTags_CancelBtn_Img.ImageUrl = "/" + UrlUtility.EnsureTrailingSlash(SPUtility.ContextLayoutsFolder) + "images/CancelGlyph.16x16x32.png";
		FollowTags_CancelBtn.OnClientClick = "cancelTags('" + SPHttpUtility.EcmaScriptStringLiteralEncode(FollowTags_TagControl.ContainerId) + "'); return false;";
		FollowTags_CancelBtn_Img.AlternateText = HttpUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)8355));
		FollowTags_CancelBtn.ToolTip = FollowTags_CancelBtn_Img.AlternateText;
		FollowTags_AddBtn.ImageUrl = "/" + UrlUtility.EnsureTrailingSlash(SPUtility.ContextLayoutsFolder) + "images/UpdateLink.16x16x32.png";
		FollowTags_AddBtn.OnClientClick = "saveTags('" + SPHttpUtility.EcmaScriptStringLiteralEncode(FollowTags_TagControl.ContainerId) + "'); return true;";
		FollowTags_AddBtn.AlternateText = HttpUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)8354));
		FollowTags_AddBtn.ToolTip = FollowTags_AddBtn.AlternateText;
		FollowTags_ErrorDisplay.CssClass = "ms-error";
		FollowTags_TagControl.SSPList = currentSession.DefaultKeywordsTermStore.Id.ToString();
		FollowTags_TagControl.TermSetList = currentSession.DefaultKeywordsTermStore.HashTagsTermSet.Id.ToString();
	}

	protected void InitFollowedTags()
	{
		string[] followedTags = objPeopleManager.GetFollowedTags(-1);
		FollowedTags_Area.Controls.Clear();
		if (followedTags.Length == 0)
		{
			System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
			label.Text = StringResourceManager.GetString((LocStringId)8358);
			label.ID = "FollowedTag_NoResults";
			FollowedTags_Area.Controls.Add(label);
			return;
		}
		string linkText = StringResourceManager.GetString((LocStringId)8356);
		string linkText2 = StringResourceManager.GetString((LocStringId)8357);
		string[] array = followedTags;
		foreach (string text in array)
		{
			Panel panel = new Panel();
			panel.ClientIDMode = ClientIDMode.Static;
			panel.ID = HttpUtility.HtmlAttributeEncode("FollowedTagPanel_" + text);
			panel.CssClass = "ms-followedTags-panel";
			panel.Controls.Add(CreateTagActionLinkInSpan(text, text, "FollowedTagLabel", "navigateToHashTagProfile('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'); return false;", "ms-textLarge ms-subtleLink"));
			panel.Controls.Add(CreateTagActionLinkInSpan(text, linkText, "FollowedTagLink", "stopFollowingHashTag('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'); return false;", "ms-secondaryCommandLink"));
			panel.Controls.Add(CreateTagActionLinkInSpan(text, linkText2, "UnfollowedTagLink", "startFollowingHashTag('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'); return false;", "ms-followedTags-unfollowedTagLink ms-secondaryCommandLink"));
			FollowedTags_Area.Controls.Add(panel);
		}
	}

	protected System.Web.UI.WebControls.Label CreateTagActionLinkInSpan(string tag, string linkText, string idFormat, string onClick, string cssClasses = "")
	{
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.ClientIDMode = ClientIDMode.Static;
		label.ID = HttpUtility.HtmlAttributeEncode(idFormat + "Wrapper_" + tag);
		label.CssClass = "ms-followedTags-tagLabel";
		LinkButton linkButton = new LinkButton();
		linkButton.Text = linkText;
		linkButton.ClientIDMode = ClientIDMode.Static;
		linkButton.ID = HttpUtility.HtmlAttributeEncode(idFormat + "_" + tag);
		linkButton.CssClass = "ms-followedTags-tagLink " + cssClasses;
		linkButton.OnClientClick = onClick;
		label.Controls.Add(linkButton);
		return label;
	}

	protected override void OnLoad(EventArgs e)
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "followedtags.js", false);
		string text = "SP.SOD.executeFunc('followedtags.js', 'FollowedTags_Init', function(){FollowedTags_Init()});";
		SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "FollowedTagsStartupScript", text);
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void FollowTags_AddBtn_Click(object sender, EventArgs e)
	{
		FollowTags_TagControl.SSPList = currentSession.DefaultKeywordsTermStore.Id.ToString();
		try
		{
			if (FollowTags_TagControl.Validate(out var _))
			{
				List<Term> validatedTerms = FollowTags_TagControl.GetValidatedTerms();
				foreach (Term item in validatedTerms)
				{
					objPeopleManager.FollowTag(item.Id);
				}
				FollowTags_TagControl.Text = "";
			}
		}
		catch (ArgumentException)
		{
		}
		InitFollowedTags();
	}
}
