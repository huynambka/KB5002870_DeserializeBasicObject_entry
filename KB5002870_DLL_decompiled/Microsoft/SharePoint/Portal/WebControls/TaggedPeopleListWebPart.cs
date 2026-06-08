using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:TaggedPeopleListWebPart")]
public sealed class TaggedPeopleListWebPart : WebPartLoc
{
	private UserProfile m_userProfile;

	private Term m_term;

	private bool? m_isInterestedIn;

	private bool? m_isExpert;

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("TaggedPeopleWP_DisplayOn_Interests_Text", "SocialTagging_DisplayTypes_Text", "TaggedPeopleWP_DisplayOn_Interests_Text")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowInterests { get; set; }

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("TaggedPeopleWP_DisplayOn_Experts_Text", "SocialTagging_DisplayTypes_Text", "TaggedPeopleWP_DisplayOn_Experts_Text")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowExperts { get; set; }

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("TaggedPeopleWP_DisplayOn_FrequentUsers_Text", "SocialTagging_DisplayTypes_Text", "TaggedPeopleWP_DisplayOn_FrequentUsers_Text")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowFrequentUsers { get; set; }

	private UserProfile UserProfile
	{
		get
		{
			if (m_userProfile == null)
			{
				m_userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
			}
			return m_userProfile;
		}
	}

	private Term Term
	{
		get
		{
			if (m_term == null)
			{
				Guid guid = Guid.Empty;
				try
				{
					guid = new Guid(((Control)(object)this).Page.Request[SocialTagUtility.TermIDQueryString]);
				}
				catch (ArgumentNullException)
				{
				}
				catch (FormatException)
				{
				}
				if (guid != Guid.Empty)
				{
					m_term = SocialTagUtility.GetTerm(guid);
				}
			}
			return m_term;
		}
	}

	private bool IsInterestedIn
	{
		get
		{
			if (!m_isInterestedIn.HasValue)
			{
				m_isInterestedIn = false;
				List<Guid?> taxonomyTermIds = UserProfile["SPS-Interests"].GetTaxonomyTermIds();
				if (taxonomyTermIds != null && taxonomyTermIds.Contains(Term.Id))
				{
					m_isInterestedIn = true;
				}
			}
			return m_isInterestedIn.Value;
		}
	}

	private bool IsExpert
	{
		get
		{
			if (!m_isExpert.HasValue)
			{
				m_isExpert = false;
				List<Guid?> taxonomyTermIds = UserProfile["SPS-Responsibility"].GetTaxonomyTermIds();
				if (taxonomyTermIds != null && taxonomyTermIds.Contains(Term.Id))
				{
					m_isExpert = true;
				}
			}
			return m_isExpert.Value;
		}
	}

	public TaggedPeopleListWebPart()
	{
		ShowExperts = true;
		ShowInterests = true;
		ShowFrequentUsers = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).OnLoad(e);
		if (!(((Control)(object)this).Page is TagProfileWebPartPage))
		{
			((WebControl)(object)this).Enabled = false;
		}
		else if (Term == null)
		{
			((WebControl)(object)this).Enabled = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		_ = ((WebControl)(object)this).Enabled;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (!((WebControl)(object)this).Enabled)
		{
			((Control)(object)this).Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7572))));
			return;
		}
		if (ShowInterests)
		{
			EnsureInterestsAdder();
		}
		if (ShowExperts)
		{
			EnsureExpertsAdder();
		}
		if (ShowFrequentUsers)
		{
			EnsureUsers();
		}
	}

	private void EnsureInterestsAdder()
	{
		WebControl webControl = null;
		webControl = ((!IsInterestedIn) ? BuildTermAdder(StringResourceManager.GetString((LocStringId)7560), StringResourceManager.GetString((LocStringId)7561), "SPS-Interests") : BuildMessageControl(StringResourceManager.GetString((LocStringId)7561)));
		((Control)(object)this).Controls.Add(webControl);
	}

	private void EnsureExpertsAdder()
	{
		WebControl webControl = null;
		webControl = ((!IsExpert) ? BuildTermAdder(StringResourceManager.GetString((LocStringId)7558), StringResourceManager.GetString((LocStringId)7559), "SPS-Responsibility") : BuildMessageControl(StringResourceManager.GetString((LocStringId)7559)));
		((Control)(object)this).Controls.Add(webControl);
	}

	private WebControl BuildTermAdder(string linkText, string linkedText, string propertyName)
	{
		Panel container = new Panel();
		container.CssClass = "ms-socialGetConnectedTermAdder";
		Image image = new Image();
		image.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "caladd.gif");
		container.Controls.Add(image);
		LinkButton linkButton = new LinkButton();
		linkButton.ID = propertyName + "_Updater";
		linkButton.Text = SPHttpUtility.HtmlEncode(linkText);
		linkButton.Click += delegate
		{
			string message = linkedText;
			try
			{
				AddTermToProfile(propertyName);
			}
			catch (Exception)
			{
				message = StringResourceManager.GetString((LocStringId)7553);
			}
			WebControl child = BuildMessageControl(message);
			container.Controls.Clear();
			container.Controls.Add(child);
		};
		container.Controls.Add(linkButton);
		return container;
	}

	private static WebControl BuildMessageControl(string message)
	{
		Panel panel = new Panel();
		panel.CssClass = "ms-socialGetConnectedTermAdder";
		Image image = new Image();
		image.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "blank.gif");
		image.Height = 10;
		image.Width = 10;
		panel.Controls.Add(image);
		string format = "<span>{0}</span>";
		LiteralControl child = new LiteralControl(string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPHttpUtility.HtmlEncode(message) }));
		panel.Controls.Add(child);
		return panel;
	}

	private void AddTermToProfile(string propertyName)
	{
		UserProfile[propertyName].AddTaxonomyTerm(Term);
		UserProfile.Commit();
	}

	private void EnsureUsers()
	{
		Panel panel = new Panel();
		panel.CssClass = "ms-socialGetConnectedPeopleSearch";
		((Control)(object)this).Controls.Add(panel);
		Image image = new Image();
		image.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "allusr.gif");
		panel.Controls.Add(image);
		string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7565));
		string keyword = string.Format(CultureInfo.InvariantCulture, "Responsibilities:\"{0}\" OR Interests:\"{0}\"", new object[1] { Term.Name });
		string navigateUrl = SearchUrlHandler.BuildPeopleSearchUrlWithKeyWord(keyword);
		HyperLink hyperLink = new HyperLink();
		hyperLink.Text = text;
		hyperLink.NavigateUrl = navigateUrl;
		panel.Controls.Add(hyperLink);
	}
}
