using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProfileDetailsViewer : WebControl
{
	private int m_CompatibilityLevel = 14;

	public bool Collapsed
	{
		get
		{
			object obj = ViewState["Collapsed"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["Collapsed"] = value;
		}
	}

	public bool Collapsible { get; set; }

	public bool ShowSections { get; set; }

	private int CompatibilityLevel
	{
		get
		{
			return m_CompatibilityLevel;
		}
		set
		{
			m_CompatibilityLevel = value;
		}
	}

	internal bool UseMoreInformationStringForExpandButton { get; set; }

	private string HiddenFieldName => ClientID + "_hidden";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPSite site = SPContext.Current.Site;
		if (site != null)
		{
			CompatibilityLevel = site.CompatibilityLevel;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, HiddenFieldName, (SPRequestParameterSource)1);
		SPPageContentManager.RegisterHiddenField(Page, HiddenFieldName, value);
		if (!string.IsNullOrEmpty(value))
		{
			Collapsed = value[0] != '0';
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
		if (profilePropertyLoader == null || profilePropertyLoader.LoadedProfile == null)
		{
			return;
		}
		if (CompatibilityLevel < 15)
		{
			string text = "FixRibbonAndWorkspaceDimensions();";
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "FixRibbonAndWorkspaceDimensions" + ClientID, text);
		}
		foreach (ProfileSubtypeProperty property2 in profilePropertyLoader.LoadedProfile.Properties)
		{
			Property property = new Property(property2);
			if (!property.IsSection && IsVisible(profilePropertyLoader, property))
			{
				if (property2.CoreProperty.IsTaxonomic)
				{
					profilePropertyLoader.AddTaxonomyTermsToFetch(profilePropertyLoader.GetProfileValueCollection(property2.Name));
				}
				else if (property2.CoreProperty.DataTypes[property2.CoreProperty.Type].IsPerson)
				{
					profilePropertyLoader.AddPersonPropertyToFetch(property2.Name);
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
		if (profilePropertyLoader == null || profilePropertyLoader.LoadedProfile == null)
		{
			return;
		}
		Property property = null;
		bool flag = false;
		bool allowLinkToSearch = !SPUtility.IsCompatibilityLevel15Up;
		bool allowBooleanCheckbox = !SPUtility.IsCompatibilityLevel15Up;
		foreach (ProfileSubtypeProperty item in profilePropertyLoader.LoadedProfile.ProfileSubtype.PropertiesWithSection)
		{
			Property property2 = new Property(item);
			if (property2.IsSection)
			{
				property = property2;
			}
			else
			{
				if (!IsVisible(profilePropertyLoader, property2))
				{
					continue;
				}
				object[] array = null;
				if (property2.IsTaxonomic)
				{
					ProfileValueCollectionBase profileValueCollection = profilePropertyLoader.GetProfileValueCollection(property2.Name);
					array = profilePropertyLoader.GetTaxonomyTermValues(profileValueCollection);
				}
				else
				{
					array = profilePropertyLoader.ValueEx(property2.Name);
				}
				if (array.Length == 0)
				{
					continue;
				}
				string text = ProfilePropertyLoader.ApplyFormattingEx(profilePropertyLoader.ProfileManager, profilePropertyLoader.HighlightedProfileProperties, property2, array, ignoreFormat: false, allowLinkToSearch, allowBooleanCheckbox);
				if (!string.IsNullOrEmpty(text))
				{
					if (!flag)
					{
						RenderHeader(output);
						flag = true;
					}
					if (property != null && ShowSections)
					{
						RenderSection(output, property);
						property = null;
					}
					RenderProperty(output, property2, text);
				}
			}
		}
		if (flag)
		{
			RenderFooter(output);
		}
	}

	private bool IsVisible(ProfilePropertyLoader loader, Property property)
	{
		if (!property.IsVisibleOnViewer)
		{
			return false;
		}
		if (loader.LoadedProfile.GetProfileValueCollection(property.Name) == null)
		{
			return false;
		}
		Privacy effectivePrivacy = MySitePublicWebPartPage.GetEffectivePrivacy(Page);
		return loader.LoadedProfile.GetProfileValueCollection(property.Name).PrivacyCheck(effectivePrivacy);
	}

	private void RenderHeader(HtmlTextWriter output)
	{
		if (CompatibilityLevel < 15)
		{
			output.Write("<div cellpadding=\"0\" cellspacing=\"0\" class=\"ms-my-profileDetails\"");
			if (Collapsible)
			{
				output.Write(" id=\"");
				output.Write(ClientID);
				output.Write('"');
				if (Collapsed)
				{
					output.Write(" style=\"display:none\"");
				}
			}
			output.Write(">\n");
		}
		else
		{
			output.Write("<div id=\"" + ClientID + "\" class=\"ms-textSmall ms-profile-profileDetails " + (Collapsed ? " ms-profile-hiddenDetails" : "") + "\">");
			output.Write("<div class=\"ms-table\">");
		}
	}

	private void RenderFooter(HtmlTextWriter output)
	{
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		output.Write("</div>\n");
		if (CompatibilityLevel >= 15)
		{
			output.Write("</div>");
		}
		if (Collapsible)
		{
			if (CompatibilityLevel < 15)
			{
				output.Write("<div>");
				output.Write("\r\n                        <script type=\"text/javascript\">\r\n                        function " + ClientID + "_showHideDetails()\r\n                        {\r\n                            var details = document.getElementById('" + ClientID + "');\r\n                            var bShow = details.style.display == 'none';\r\n                            details.style.display = bShow ? '' : 'none';\r\n\r\n                            var link = document.getElementById('" + ClientID + "_showHideLink');\r\n                            link.innerHTML = bShow ? '" + WCUtil.EcmaText(htmlEncode: true, (LocStringId)1927) + "' : '" + WCUtil.EcmaText(htmlEncode: true, (LocStringId)1926) + "';\r\n\r\n                            var hidden = document.getElementById('" + HiddenFieldName + "');\r\n                            hidden.value = bShow ? '0' : '1';\r\n\r\n                            var image = document.getElementById('" + ClientID + "_showImg');\r\n                            image.src = bShow ? '/_layouts/images/uparrow.png' : '/_layouts/images/downarrow.png';\r\n                        }\r\n                        </script>");
				output.Write("<br/><div class=\"ms-contactcardtext2\">\n");
				output.Write("<img alt=\"\" id=\"" + ClientID + "_showImg\" src=\"/_layouts/images/downarrow.png\"/>");
				output.Write("<a href=\"javascript:");
				output.Write(ClientID);
				output.Write("_showHideDetails()\" id=\"");
				output.Write(ClientID);
				output.Write("_showHideLink\">");
				output.Write(WCUtil.Text((LocStringId)(Collapsed ? 1926 : 1927)));
				output.Write("</a>\n</div>\n");
				output.Write("</div>");
			}
			else
			{
				LocStringId val = (LocStringId)(UseMoreInformationStringForExpandButton ? 1927 : 1929);
				LocStringId val2 = (LocStringId)(UseMoreInformationStringForExpandButton ? 1926 : 1928);
				string text = WCUtil.EcmaText(htmlEncode: true, val);
				string text2 = WCUtil.EcmaText(htmlEncode: true, val2);
				string text3 = ClientID + "_showHideLink";
				string text4 = "SP.SOD.executeFunc('portal.js', 'ShowHideProfileInfoDetails', function() {ShowHideProfileInfoDetails('" + ClientID + "', '" + text3 + "', '" + text + "', '" + text2 + "', '" + HiddenFieldName + "');});";
				output.Write("<div class=\"ms-profile-toggleDetails\">");
				output.Write("<a href=\"#\" onclick=\"" + text4 + " return false;\" id=\"" + text3 + "\" class=\"ms-commandLink\">");
				output.Write(WCUtil.Text(Collapsed ? val2 : val));
				output.Write("</a>");
				output.Write("</div>");
			}
		}
	}

	private static void RenderSection(HtmlTextWriter output, Property property)
	{
		output.Write("<div class=\"ms-vb ms-alignleft ms-header\">");
		output.Write(HttpUtility.HtmlEncode(property.DisplayName));
		output.Write("</div>\n");
	}

	private void RenderProperty(HtmlTextWriter output, Property property, string strPropertyVal)
	{
		if (CompatibilityLevel < 15)
		{
			output.Write("<div>");
			output.Write(HttpUtility.HtmlEncode(property.DisplayName) + " " + StringResourceManager.GetString((LocStringId)1745) + " ");
			output.Write(strPropertyVal);
			output.Write("</div>\n<br/>");
			return;
		}
		output.Write("<div class=\"ms-tableRow\" id=\"" + ClientID + "_" + HttpUtility.HtmlAttributeEncode(property.Name) + "\">");
		output.Write("<span class=\"ms-soften ms-tableCell ms-profile-detailsName \">" + HttpUtility.HtmlEncode(property.DisplayName) + "</span>");
		output.Write("<span class=\"ms-tableCell ms-profile-detailsValue\">" + strPropertyVal + "</span>");
		output.Write("</div>");
	}
}
