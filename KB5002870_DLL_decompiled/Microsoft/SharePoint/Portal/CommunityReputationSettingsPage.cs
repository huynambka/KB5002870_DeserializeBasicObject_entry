using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CommunityReputationSettingsPage : LayoutsPageBase
{
	private SPList discussionList;

	private string votingExp;

	private bool votingEnabled;

	private bool achievementPointsEnabled;

	private bool displayAchievementAsImg;

	private int pointsCreateNewPost;

	private int pointsReplyToPost;

	private int pointsVotedUp;

	private int pointsBested;

	private int level1;

	private int level2;

	private int level3;

	private int level4;

	private int level5;

	private string level1Text;

	private string level2Text;

	private string level3Text;

	private string level4Text;

	private string level5Text;

	private RadioButton radBtnYes;

	private RadioButton radBtnNo;

	private RadioButton radBtnLikesExp;

	private RadioButton radBtnRatingsExp;

	private RadioButton radDispLevelAsImg;

	private RadioButton radDispLevelAsTxt;

	private CheckBox chkEnableAchievementPointSystem;

	private TextBox txtPointNewPost;

	private TextBox txtPointReplyToPost;

	private TextBox txtPointVotedUp;

	private TextBox txtPointBested;

	private TextBox txtThresholdLevel1;

	private TextBox txtThresholdLevel2;

	private TextBox txtThresholdLevel3;

	private TextBox txtThresholdLevel4;

	private TextBox txtThresholdLevel5;

	private TextBox txtTitleLevel1;

	private TextBox txtTitleLevel2;

	private TextBox txtTitleLevel3;

	private TextBox txtTitleLevel4;

	private TextBox txtTitleLevel5;

	private Table tblAchievementPoints;

	private Table tblAchievementLevelThresholds;

	private Table tblLevelTitles;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1073741824;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		discussionList = FunctionalityEnablers.GetCommunityList(contextWeb, FunctionalityEnablers.CommunityListType.DiscussionsList);
		if (discussionList == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8100));
		}
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)discussionList;
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		bool allowUnsafeUpdates = contextWeb.AllowUnsafeUpdates;
		contextWeb.AllowUnsafeUpdates = true;
		try
		{
			if (!contextWeb.Site.ReadOnly)
			{
				FunctionalityEnablers.EnsureContentReputationCustomProperties(discussionList);
				SPList communityList = FunctionalityEnablers.GetCommunityList(((UnsecuredLayoutsPageBase)this).Web, FunctionalityEnablers.CommunityListType.MembersList);
				if (communityList == null)
				{
					throw new SPException(StringResourceManager.GetString((LocStringId)8105));
				}
				FunctionalityEnablers.EnsureContentReputationCustomProperties(communityList);
			}
			RefreshControlStates(discussionList.RootFolder.Properties);
			RefreshPoints(discussionList.RootFolder.Properties);
			RefreshLevels(discussionList.RootFolder.Properties);
			RefreshControlValues();
		}
		finally
		{
			contextWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		RetrieveControls();
		UpdateReputationExperience();
		UpdateCustomProperties(discussionList.RootFolder.Properties);
		discussionList.RootFolder.Update();
		SPList communityList = FunctionalityEnablers.GetCommunityList(((UnsecuredLayoutsPageBase)this).Web, FunctionalityEnablers.CommunityListType.MembersList);
		if (communityList == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8105));
		}
		UpdateCustomProperties(communityList.RootFolder.Properties);
		communityList.RootFolder.Update();
		Redirect();
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	private static void Redirect()
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)21, HttpContext.Current);
	}

	private void RefreshControlStates(Hashtable properties)
	{
		votingEnabled = properties.ContainsKey("Ratings_VotingExperience") && (properties["Ratings_VotingExperience"].ToString() == "Likes" || properties["Ratings_VotingExperience"].ToString() == "Ratings");
		if (votingEnabled)
		{
			votingExp = properties["Ratings_VotingExperience"].ToString();
		}
		achievementPointsEnabled = properties.ContainsKey(CommunitiesConstants.achievementPointsEnabled) && properties[CommunitiesConstants.achievementPointsEnabled].ToString() == bool.TrueString;
		displayAchievementAsImg = properties.ContainsKey(CommunitiesConstants.displayAchievementAsImage) && properties[CommunitiesConstants.displayAchievementAsImage].ToString() == bool.TrueString;
	}

	private void RefreshPoints(Hashtable properties)
	{
		if (properties.ContainsKey(CommunitiesConstants.achievementPoints) && properties[CommunitiesConstants.achievementPoints] != null)
		{
			string[] array = properties[CommunitiesConstants.achievementPoints].ToString().Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			if (array != null && array.Length == 4)
			{
				int.TryParse(array[0], out pointsCreateNewPost);
				int.TryParse(array[1], out pointsReplyToPost);
				int.TryParse(array[2], out pointsVotedUp);
				int.TryParse(array[3], out pointsBested);
			}
		}
	}

	private void RefreshLevels(Hashtable properties)
	{
		if (properties.ContainsKey(CommunitiesConstants.levelThresholds) && properties[CommunitiesConstants.levelThresholds] != null)
		{
			string[] array = properties[CommunitiesConstants.levelThresholds].ToString().Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			if (array != null && array.Length == 5)
			{
				int.TryParse(array[0], out level1);
				int.TryParse(array[1], out level2);
				int.TryParse(array[2], out level3);
				int.TryParse(array[3], out level4);
				int.TryParse(array[4], out level5);
			}
		}
		if (properties.ContainsKey(CommunitiesConstants.level1Text) && properties[CommunitiesConstants.level1Text] != null)
		{
			level1Text = properties[CommunitiesConstants.level1Text].ToString();
		}
		if (properties.ContainsKey(CommunitiesConstants.level2Text) && properties[CommunitiesConstants.level2Text] != null)
		{
			level2Text = properties[CommunitiesConstants.level2Text].ToString();
		}
		if (properties.ContainsKey(CommunitiesConstants.level3Text) && properties[CommunitiesConstants.level3Text] != null)
		{
			level3Text = properties[CommunitiesConstants.level3Text].ToString();
		}
		if (properties.ContainsKey(CommunitiesConstants.level4Text) && properties[CommunitiesConstants.level4Text] != null)
		{
			level4Text = properties[CommunitiesConstants.level4Text].ToString();
		}
		if (properties.ContainsKey(CommunitiesConstants.level5Text) && properties[CommunitiesConstants.level5Text] != null)
		{
			level5Text = properties[CommunitiesConstants.level5Text].ToString();
		}
	}

	private void RefreshControlValues()
	{
		RetrieveControls();
		RefreshVotingControls();
		RefreshAchievementPointSystemControls();
		RefreshAchievementLevelControls();
	}

	private void RefreshAchievementLevelControls()
	{
		if (txtThresholdLevel1.Text != level1.ToString(CultureInfo.InvariantCulture))
		{
			txtThresholdLevel1.Text = level1.ToString(CultureInfo.InvariantCulture);
		}
		if (txtThresholdLevel2.Text != level2.ToString(CultureInfo.InvariantCulture))
		{
			txtThresholdLevel2.Text = level2.ToString(CultureInfo.InvariantCulture);
		}
		if (txtThresholdLevel3.Text != level3.ToString(CultureInfo.InvariantCulture))
		{
			txtThresholdLevel3.Text = level3.ToString(CultureInfo.InvariantCulture);
		}
		if (txtThresholdLevel4.Text != level4.ToString(CultureInfo.InvariantCulture))
		{
			txtThresholdLevel4.Text = level4.ToString(CultureInfo.InvariantCulture);
		}
		if (txtThresholdLevel5.Text != level5.ToString(CultureInfo.InvariantCulture))
		{
			txtThresholdLevel5.Text = level5.ToString(CultureInfo.InvariantCulture);
		}
		if (tblAchievementLevelThresholds.Enabled != achievementPointsEnabled)
		{
			tblAchievementLevelThresholds.Enabled = achievementPointsEnabled;
		}
		if (txtTitleLevel1.Text != level1Text)
		{
			txtTitleLevel1.Text = level1Text;
		}
		if (txtTitleLevel2.Text != level2Text)
		{
			txtTitleLevel2.Text = level2Text;
		}
		if (txtTitleLevel3.Text != level3Text)
		{
			txtTitleLevel3.Text = level3Text;
		}
		if (txtTitleLevel4.Text != level4Text)
		{
			txtTitleLevel4.Text = level4Text;
		}
		if (txtTitleLevel5.Text != level5Text)
		{
			txtTitleLevel5.Text = level5Text;
		}
		if (radDispLevelAsImg.Checked != displayAchievementAsImg)
		{
			radDispLevelAsImg.Checked = displayAchievementAsImg;
		}
		if (radDispLevelAsTxt.Checked != !displayAchievementAsImg)
		{
			radDispLevelAsTxt.Checked = !displayAchievementAsImg;
		}
		if (achievementPointsEnabled)
		{
			if (tblLevelTitles.Enabled != !displayAchievementAsImg)
			{
				tblLevelTitles.Enabled = !displayAchievementAsImg;
			}
			return;
		}
		if (radDispLevelAsImg.Enabled != achievementPointsEnabled)
		{
			radDispLevelAsImg.Enabled = achievementPointsEnabled;
		}
		if (radDispLevelAsTxt.Enabled != achievementPointsEnabled)
		{
			radDispLevelAsTxt.Enabled = achievementPointsEnabled;
		}
		if (tblLevelTitles.Enabled != achievementPointsEnabled)
		{
			tblLevelTitles.Enabled = achievementPointsEnabled;
		}
	}

	private void RefreshAchievementPointSystemControls()
	{
		if (txtPointNewPost.Text != pointsCreateNewPost.ToString(CultureInfo.InvariantCulture))
		{
			txtPointNewPost.Text = pointsCreateNewPost.ToString(CultureInfo.InvariantCulture);
		}
		if (txtPointReplyToPost.Text != pointsReplyToPost.ToString(CultureInfo.InvariantCulture))
		{
			txtPointReplyToPost.Text = pointsReplyToPost.ToString(CultureInfo.InvariantCulture);
		}
		if (txtPointVotedUp.Text != pointsVotedUp.ToString(CultureInfo.InvariantCulture))
		{
			txtPointVotedUp.Text = pointsVotedUp.ToString(CultureInfo.InvariantCulture);
		}
		if (txtPointBested.Text != pointsBested.ToString(CultureInfo.InvariantCulture))
		{
			txtPointBested.Text = pointsBested.ToString(CultureInfo.InvariantCulture);
		}
		if (chkEnableAchievementPointSystem.Checked != achievementPointsEnabled)
		{
			chkEnableAchievementPointSystem.Checked = achievementPointsEnabled;
		}
		if (tblAchievementPoints.Enabled != achievementPointsEnabled)
		{
			tblAchievementPoints.Enabled = achievementPointsEnabled;
		}
	}

	private void RefreshVotingControls()
	{
		if (votingEnabled)
		{
			if (!radBtnYes.Checked)
			{
				radBtnYes.Checked = true;
			}
			switch (votingExp)
			{
			case "Likes":
				if (!radBtnLikesExp.Checked)
				{
					radBtnLikesExp.Checked = true;
				}
				break;
			case "Ratings":
				if (!radBtnRatingsExp.Checked)
				{
					radBtnRatingsExp.Checked = true;
				}
				break;
			}
		}
		else
		{
			if (!radBtnNo.Checked)
			{
				radBtnNo.Checked = true;
			}
			if (radBtnRatingsExp.Enabled)
			{
				radBtnRatingsExp.Enabled = false;
			}
			if (radBtnLikesExp.Enabled)
			{
				radBtnLikesExp.Enabled = false;
			}
		}
	}

	private void RetrieveControls()
	{
		radBtnYes = (RadioButton)ReputationHelper.FindNestedControl("RadEnableRatingsYes", ((Control)(object)this).Page);
		radBtnNo = (RadioButton)ReputationHelper.FindNestedControl("RadEnableRatingsNo", ((Control)(object)this).Page);
		radBtnLikesExp = (RadioButton)ReputationHelper.FindNestedControl("RadVotingExpLikes", ((Control)(object)this).Page);
		radBtnRatingsExp = (RadioButton)ReputationHelper.FindNestedControl("RadVotingExpRatings", ((Control)(object)this).Page);
		radDispLevelAsImg = (RadioButton)ReputationHelper.FindNestedControl("RadDispLevelAsImg", ((Control)(object)this).Page);
		radDispLevelAsTxt = (RadioButton)ReputationHelper.FindNestedControl("RadDispLevelAsTxt", ((Control)(object)this).Page);
		chkEnableAchievementPointSystem = (CheckBox)ReputationHelper.FindNestedControl("ChkEnableAchievementPointSystem", ((Control)(object)this).Page);
		txtPointNewPost = (TextBox)ReputationHelper.FindNestedControl("txtPointNewPost", ((Control)(object)this).Page);
		txtPointReplyToPost = (TextBox)ReputationHelper.FindNestedControl("txtPointReplyToPost", ((Control)(object)this).Page);
		txtPointVotedUp = (TextBox)ReputationHelper.FindNestedControl("txtPointVotedUp", ((Control)(object)this).Page);
		txtPointBested = (TextBox)ReputationHelper.FindNestedControl("txtPointBested", ((Control)(object)this).Page);
		txtThresholdLevel1 = (TextBox)ReputationHelper.FindNestedControl("txtThresholdLevel1", ((Control)(object)this).Page);
		txtThresholdLevel2 = (TextBox)ReputationHelper.FindNestedControl("txtThresholdLevel2", ((Control)(object)this).Page);
		txtThresholdLevel3 = (TextBox)ReputationHelper.FindNestedControl("txtThresholdLevel3", ((Control)(object)this).Page);
		txtThresholdLevel4 = (TextBox)ReputationHelper.FindNestedControl("txtThresholdLevel4", ((Control)(object)this).Page);
		txtThresholdLevel5 = (TextBox)ReputationHelper.FindNestedControl("txtThresholdLevel5", ((Control)(object)this).Page);
		txtTitleLevel1 = (TextBox)ReputationHelper.FindNestedControl("txtTitleLevel1", ((Control)(object)this).Page);
		txtTitleLevel2 = (TextBox)ReputationHelper.FindNestedControl("txtTitleLevel2", ((Control)(object)this).Page);
		txtTitleLevel3 = (TextBox)ReputationHelper.FindNestedControl("txtTitleLevel3", ((Control)(object)this).Page);
		txtTitleLevel4 = (TextBox)ReputationHelper.FindNestedControl("txtTitleLevel4", ((Control)(object)this).Page);
		txtTitleLevel5 = (TextBox)ReputationHelper.FindNestedControl("txtTitleLevel5", ((Control)(object)this).Page);
		tblAchievementPoints = (Table)ReputationHelper.FindNestedControl("tblAchievementPoints", ((Control)(object)this).Page);
		tblAchievementLevelThresholds = (Table)ReputationHelper.FindNestedControl("tblAchievementLevelThresholds", ((Control)(object)this).Page);
		tblLevelTitles = (Table)ReputationHelper.FindNestedControl("tblLevelTitles", ((Control)(object)this).Page);
	}

	private void UpdateCustomProperties(Hashtable properties)
	{
		if (properties.ContainsKey("Ratings_VotingExperience") && radBtnYes.Checked)
		{
			properties["Ratings_VotingExperience"] = (radBtnLikesExp.Checked ? "Likes" : "Ratings");
		}
		if (properties.ContainsKey(CommunitiesConstants.achievementPointsEnabled))
		{
			properties[CommunitiesConstants.achievementPointsEnabled] = chkEnableAchievementPointSystem.Checked.ToString(CultureInfo.InvariantCulture);
		}
		if (properties.ContainsKey(CommunitiesConstants.displayAchievementAsImage) && radDispLevelAsImg.Enabled)
		{
			properties[CommunitiesConstants.displayAchievementAsImage] = radDispLevelAsImg.Checked.ToString(CultureInfo.InvariantCulture);
		}
		if (properties.ContainsKey(CommunitiesConstants.achievementPoints) && chkEnableAchievementPointSystem.Checked)
		{
			string value = txtPointNewPost.Text + ";" + txtPointReplyToPost.Text + ";" + txtPointVotedUp.Text + ";" + txtPointBested.Text;
			properties[CommunitiesConstants.achievementPoints] = value;
			CommunityReputationConstants.SetPeopleReputationScores(discussionList, int.Parse(txtPointNewPost.Text, CultureInfo.InvariantCulture), int.Parse(txtPointReplyToPost.Text, CultureInfo.InvariantCulture), int.Parse(txtPointVotedUp.Text, CultureInfo.InvariantCulture), int.Parse(txtPointBested.Text, CultureInfo.InvariantCulture));
			if (properties.ContainsKey(CommunitiesConstants.levelThresholds))
			{
				string value2 = txtThresholdLevel1.Text + ";" + txtThresholdLevel2.Text + ";" + txtThresholdLevel3.Text + ";" + txtThresholdLevel4.Text + ";" + txtThresholdLevel5.Text;
				properties[CommunitiesConstants.levelThresholds] = value2;
			}
		}
		if (radDispLevelAsTxt.Checked)
		{
			if (properties.ContainsKey(CommunitiesConstants.level1Text))
			{
				properties[CommunitiesConstants.level1Text] = txtTitleLevel1.Text;
			}
			if (properties.ContainsKey(CommunitiesConstants.level2Text))
			{
				properties[CommunitiesConstants.level2Text] = txtTitleLevel2.Text;
			}
			if (properties.ContainsKey(CommunitiesConstants.level3Text))
			{
				properties[CommunitiesConstants.level3Text] = txtTitleLevel3.Text;
			}
			if (properties.ContainsKey(CommunitiesConstants.level4Text))
			{
				properties[CommunitiesConstants.level4Text] = txtTitleLevel4.Text;
			}
			if (properties.ContainsKey(CommunitiesConstants.level5Text))
			{
				properties[CommunitiesConstants.level5Text] = txtTitleLevel5.Text;
			}
		}
	}

	private void UpdateReputationExperience()
	{
		if (radBtnYes.Checked)
		{
			string experience = ReputationHelper.GetExperience(discussionList, addProperty: false);
			string text = (radBtnLikesExp.Checked ? "Likes" : "Ratings");
			if (text != experience)
			{
				if (!string.IsNullOrEmpty(experience))
				{
					ReputationHelper.SwitchReputation(discussionList, text, experience);
				}
				else
				{
					ReputationHelper.EnableReputation(discussionList, text);
				}
				discussionList.Update();
			}
		}
		else
		{
			ReputationHelper.DisableReputation(discussionList);
			discussionList.Update();
		}
	}
}
