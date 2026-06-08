using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class HashTagProfile : PersonalAdminPage
{
	protected const int RELATEDTAGSINCR = 5;

	private const string CBSClientType = "ContentSearchMySite";

	private const string OOBCBSClientTypePropertyName = "OOBCBSClientType";

	protected Literal PageTitle;

	protected Literal PageTitleInTitle;

	protected ContentBySearchWebPart TagFeed;

	protected ContentBySearchWebPart TaggedItems;

	protected Literal TagDescription;

	protected HyperLink EditTag;

	protected Literal FollowTagPre;

	protected Literal FollowTagPost;

	protected Literal UnfollowTag;

	protected bool isFollowed;

	protected HyperLink TaggedItems_SeeAll;

	protected PlaceHolder RelatedTags;

	protected TaxonomyWebTaggingControl RelatedTags_TagControl;

	protected Literal RelatedTags_AddLink;

	protected UpdatePanel RelatedTags_UpdatePanel;

	protected ImageButton RelatedTags_AddBtn;

	protected ImageButton RelatedTags_CancelBtn;

	protected Button RelatedTags_ShowMoreBtn;

	protected HiddenField RelatedTags_TagsShownField;

	protected TaxonomySession currentSession;

	protected TermStore currentTermStore;

	protected Term currentTerm;

	protected Dictionary<Guid, string> currentAssociatedTerms;

	protected override void OnInit(EventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit(e);
		if (((Page)(object)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		ConfigureTermInfo();
		PageTitle.Text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8330), new object[1] { currentTerm.GetDefaultLabel(currentTermStore.DefaultLanguage) });
		PageTitleInTitle.Text = PageTitle.Text;
		InitTagFollowLink();
		InitTagFeed();
		InitTagHeaderArea();
		InitTaggedItems();
	}

	protected override void OnLoad(EventArgs e)
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "hashtagprofile.js", false);
		string text = "SP.SOD.executeFunc('hashtagprofile.js', 'HashTagProfile_Init', function(){HashTagProfile_Init()});";
		SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "HashTagProfileStartupScript", text);
		InitRelatedTags();
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void ConfigureTermInfo()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "TermID")))
		{
			ULS.SendTraceTag(2476129u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "HashTagProfilePage.OnInit: No TermID query parameter supplied.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "MissingRequiredQueryString", new object[1] { "TermID" }));
		}
		currentSession = new TaxonomySession(base.HostSite);
		currentTermStore = currentSession.DefaultKeywordsTermStore;
		currentTerm = currentTermStore.GetTerm(SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, "TermID").Value);
		if (currentTerm == null)
		{
			ULS.SendTraceTag(2476130u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "HashTagProfilePage.OnInit: specified TermID is not a valid term in the HashTags TermSet.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "InvalidQueryString", new object[1] { "TermID" }));
		}
		currentAssociatedTerms = currentTerm.GetAssociations();
	}

	protected static string BuildTermPath(Term currentTerm)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(currentTerm.Id.ToString());
		while (currentTerm.Parent != null)
		{
			currentTerm = currentTerm.Parent;
			stringBuilder.Insert(0, '|');
			stringBuilder.Insert(0, currentTerm.Id.ToString());
		}
		stringBuilder.Insert(0, '|');
		stringBuilder.Insert(0, currentTerm.TermSet.Id.ToString());
		stringBuilder.Insert(0, '|');
		stringBuilder.Insert(0, currentTerm.ParentGroup.Id.ToString());
		return stringBuilder.ToString();
	}

	protected void InitTagFollowLink()
	{
		SPSocialActorInfo sPSocialActorInfo = new SPSocialActorInfo();
		sPSocialActorInfo.TagGuid = currentTerm.Id;
		sPSocialActorInfo.ActorType = SPSocialActorType.Tag;
		SPSocialFollowingManager sPSocialFollowingManager = new SPSocialFollowingManager(base.MyProfile);
		isFollowed = sPSocialFollowingManager.IsFollowed(sPSocialActorInfo);
		UnfollowTag.Text = "<a isFollowed=\"" + isFollowed + "\" id=\"HashTagProfile_UnfollowTagLinkOption\" class=\"ms-hashTagProfile-followTagLink ms-commandLink\" title=\"" + SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8345), new object[2] { "", "" })) + "\" href=\"javascript:(function(){} ());\" onclick=\"SP.SOD.executeFunc('hashtagprofile.js', 'unfollowHashTag', function(){unfollowHashTag();});\">" + SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8345), new object[2] { "", "" })) + "</a>";
		FollowTagPre.Text = "<a isFollowed=\"" + isFollowed + "\" id=\"HashTagProfile_FollowTagLinkOption1\" class=\"ms-hashTagProfile-followTagLink ms-heroCommandLink\" title=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8344)) + "\" href=\"javascript:(function(){} ());\" onclick=\"SP.SOD.executeFunc('hashtagprofile.js', 'followHashTag', function(){followHashTag();});\">";
		FollowTagPost.Text = "</a>" + string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8343)), new object[2]
		{
			"<a isFollowed=\"" + isFollowed + "\" id=\"HashTagProfile_FollowTagLinkOption2\" class=\"ms-hashTagProfile-followTagLink ms-heroCommandLink\" title=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8344)) + "\" href=\"javascript:(function(){} ());\" onclick=\"SP.SOD.executeFunc('hashtagprofile.js', 'followHashTag', function(){followHashTag();});\">",
			"</a>"
		});
	}

	protected void InitTagFeed()
	{
		if (TagFeed == null || ((ResultScriptWebPart)TagFeed).DataProvider == null)
		{
			return;
		}
		string text = "owstaxIdHashTags:#0" + currentTerm.Id;
		foreach (Guid key in currentAssociatedTerms.Keys)
		{
			text = text + " OR owstaxIdHashTags:#0" + key;
		}
		((ResultScriptWebPart)TagFeed).DataProvider.QueryTemplate = text;
		((ResultScriptWebPart)TagFeed).DataProvider.Properties["OOBCBSClientType"] = "ContentSearchMySite";
		TagFeed.BypassCBSFeatureCheck = true;
		((ResultScriptWebPart)TagFeed).DataProvider.SourceID = "459dd1b7-216f-4386-9709-287d5d22f568";
	}

	protected void InitTagHeaderArea()
	{
		EditTag.Visible = false;
		string text = base.HostSite.MakeFullUrl(UrlUtility.EnsureTrailingSlash(SPUtility.ContextLayoutsFolder) + "termstoremanager.aspx?termPath=" + SPHttpUtility.UrlKeyValueEncode(BuildTermPath(currentTerm)));
		TagDescription.Text = "<div class=\"ms-hashTagProfile-tagDescription ms-soften\">";
		if (string.IsNullOrEmpty(currentTerm.GetDescription()))
		{
			if (currentTermStore.DoesUserHavePermissions(TaxonomyRights.TermStoreAdministrator))
			{
				TagDescription.Text += string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8347), new object[2]
				{
					"<a class=\"ms-hashTagProfile-addDescriptionLink ms-heroCommandLink\" title=\"" + StringResourceManager.GetString((LocStringId)8348) + "\" href=\"" + text + "\">",
					"</a>"
				});
				TagDescription.Text += "</div>";
			}
			else
			{
				TagDescription.Text = string.Empty;
				TagDescription.Visible = false;
			}
		}
		else
		{
			TagDescription.Text += currentTerm.GetDescription();
			TagDescription.Text += "</div>";
		}
		if (currentTermStore.DoesUserHavePermissions(TaxonomyRights.TermStoreAdministrator))
		{
			EditTag.Text = StringResourceManager.GetString((LocStringId)8350);
			EditTag.NavigateUrl = text;
			EditTag.Visible = true;
		}
	}

	protected void InitTaggedItems()
	{
		string text = "NOT(MicroBlogType:2 OR MicroBlogType:4 OR ContentTypeId:0x012002* OR ContentTypeId:0x0107* OR WebTemplate=COMMUNITY)owstaxIdMetadataAllTagsInfo:#0" + currentTerm.Id;
		foreach (Guid key in currentAssociatedTerms.Keys)
		{
			text = text + " OR owstaxidmetadataalltagsinfo:#0" + key;
		}
		if (TaggedItems != null && ((ResultScriptWebPart)TaggedItems).DataProvider != null)
		{
			((ResultScriptWebPart)TaggedItems).DataProvider.QueryTemplate = text;
			((ResultScriptWebPart)TaggedItems).DataProvider.SourceID = "8413CD39-2156-4E00-B54D-11EFD9ABDB89";
			TaggedItems.BypassCBSFeatureCheck = true;
		}
		string searchCenterUrl = SearchCommon.GetSearchCenterUrl();
		searchCenterUrl = ((!string.IsNullOrEmpty(searchCenterUrl)) ? (UrlUtility.EnsureTrailingSlash(searchCenterUrl) + "Results.aspx?k=" + SPHttpUtility.UrlKeyValueEncode(text)) : (UrlUtility.EnsureTrailingSlash(base.HostSite.Url) + UrlUtility.EnsureTrailingSlash(SPUtility.ContextLayoutsFolder) + "OSSSearchResults.aspx?k=" + SPHttpUtility.UrlKeyValueEncode(text)));
		TaggedItems_SeeAll.NavigateUrl = searchCenterUrl;
		TaggedItems_SeeAll.Text = StringResourceManager.GetString((LocStringId)8333);
		TaggedItems_SeeAll.Attributes.Add("title", StringResourceManager.GetString((LocStringId)8334));
	}

	protected void InitRelatedTags()
	{
		currentAssociatedTerms = currentTerm.GetAssociations();
		TermCollection terms = currentTermStore.GetTerms(currentAssociatedTerms.Keys.ToArray());
		if (!int.TryParse(RelatedTags_TagsShownField.Value, out var result))
		{
			result = 5;
			RelatedTags_TagsShownField.Value = result.ToString(CultureInfo.InvariantCulture);
		}
		RelatedTags_AddLink.Text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8336), new object[2]
		{
			"<a href=\"javascript:showAddAssociatedHashTags()\" class=\"ms-heroCommandLink\" title=\"" + StringResourceManager.GetString((LocStringId)8337) + "\">",
			"</a>"
		});
		RelatedTags_AddBtn.ImageUrl = "/" + UrlUtility.EnsureTrailingSlash(SPUtility.ContextLayoutsFolder) + "images/UpdateLink.16x16x32.png";
		RelatedTags_AddBtn.OnClientClick = "javascript:saveTag('" + RelatedTags_TagControl.ContainerId + "')";
		RelatedTags_CancelBtn.ImageUrl = "/" + UrlUtility.EnsureTrailingSlash(SPUtility.ContextLayoutsFolder) + "images/CancelGlyph.16x16x32.png";
		RelatedTags_CancelBtn.OnClientClick = "javascript:cancelTag('" + RelatedTags_TagControl.ContainerId + "')";
		RelatedTags_ShowMoreBtn.Text = StringResourceManager.GetString((LocStringId)8341);
		RelatedTags_ShowMoreBtn.Attributes.Add("title", StringResourceManager.GetString((LocStringId)8342));
		RelatedTags_ShowMoreBtn.OnClientClick = "javascript:showMoreTags('" + RelatedTags_TagControl.ContainerId + "')";
		if (result >= terms.Count)
		{
			RelatedTags_ShowMoreBtn.Style["display"] = "none";
		}
		else
		{
			RelatedTags_ShowMoreBtn.Style["display"] = "block";
		}
		RelatedTags.Controls.Clear();
		Literal literal = new Literal();
		literal.Text = "<table class=\"ms-hashTagProfile-relatedTags\"><tbody>";
		RelatedTags.Controls.Add(literal);
		int num = 0;
		foreach (Term item in terms)
		{
			Literal literal2 = new Literal();
			literal2.Text = "<tr><td>" + item.Name + "</td><td>";
			ImageButton imageButton = new ImageButton();
			imageButton.CssClass = "ms-hashTagProfile-tagFeed-delete";
			imageButton.Attributes.Add("termID", item.Id.ToString());
			imageButton.Click += RelatedTags_RemoveTag_Click;
			imageButton.ImageUrl = "/" + UrlUtility.EnsureTrailingSlash(SPUtility.ContextLayoutsFolder) + "images/CancelGlyph.16x16x32.png";
			imageButton.ID = "RelatedTags_RemoveTag_" + item.Id.ToString();
			imageButton.OnClientClick = "javascript:removeTag('" + RelatedTags_TagControl.ContainerId + "')";
			imageButton.ToolTip = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8340), new object[1] { item.Name });
			Literal literal3 = new Literal();
			literal3.Text = "</td></tr>";
			RelatedTags.Controls.Add(literal2);
			RelatedTags.Controls.Add(imageButton);
			RelatedTags.Controls.Add(literal3);
			if ((num = checked(num + 1)) >= result)
			{
				break;
			}
		}
		Literal literal4 = new Literal();
		literal4.Text = "</tbody></table>";
		RelatedTags.Controls.Add(literal4);
		RelatedTags_TagControl.SSPList = currentSession.DefaultKeywordsTermStore.Id.ToString();
	}

	protected void RelatedTags_AddBtn_Click(object sender, EventArgs e)
	{
		RelatedTags_TagControl.SSPList = currentSession.DefaultKeywordsTermStore.Id.ToString();
		if (RelatedTags_TagControl.Validate(out var _))
		{
			List<Term> validatedTerms = RelatedTags_TagControl.GetValidatedTerms();
			using (currentTermStore.BeginTermSetElevation(currentTermStore.HashTagsTermSet.Id))
			{
				foreach (Term item in validatedTerms)
				{
					currentTerm.AddAssociation(item.Id, ((Page)(object)this).User.Identity.Name);
				}
				currentTermStore.CommitAll();
			}
			RelatedTags_TagControl.Text = "";
			ULS.SendTraceTag(3539655u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, string.Format("FeatureUsageEvent: {0} Related Tags added to {1}: {2}", validatedTerms.Count, currentTerm.Id, string.Join(", ", validatedTerms.Select((Term t) => t.Id))));
		}
		InitRelatedTags();
	}

	protected void RelatedTags_CancelBtn_Click(object sender, EventArgs e)
	{
		RelatedTags_TagControl.Text = "";
	}

	protected void RelatedTags_ShowMoreBtn_Click(object sender, EventArgs e)
	{
		RelatedTags_TagsShownField.Value = checked(int.Parse(RelatedTags_TagsShownField.Value, CultureInfo.InvariantCulture) + 5).ToString(CultureInfo.InvariantCulture);
		InitRelatedTags();
	}

	protected void RelatedTags_RemoveTag_Click(object sender, ImageClickEventArgs e)
	{
		ImageButton imageButton = (ImageButton)sender;
		using (currentTermStore.BeginTermSetElevation(currentTermStore.HashTagsTermSet.Id))
		{
			currentTerm.RemoveAssociation(new Guid(imageButton.Attributes["termID"]));
		}
		currentTermStore.CommitAll();
		InitRelatedTags();
		ULS.SendTraceTag(3539656u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, string.Format("FeatureUsageEvent: Related Tag removed from {0}: {1}", currentTerm.Id, imageButton.Attributes["termID"]));
	}
}
