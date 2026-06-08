using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ContactCardWebPart : WebPartLoc
{
	private UserProfile pageProfile;

	private EditProfileButton m_editButton;

	private FollowOrStopFollowingButton m_followButton;

	private ProfilePropertyImage m_profilePropertyImage;

	protected override void OnPreRender(object sender, EventArgs e)
	{
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			ULS.SendTraceTag(4297367u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ContactCardWebPart: UserProfileApplicationProxy is not available, setting Visible property to false.");
			((Control)(object)this).Visible = false;
			return;
		}
		ScriptLink.EnableScriptGlobalization = true;
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "clienttemplates.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.init.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "portal.js", false);
		CssRegistration.Register("Themable/portal.css");
		pageProfile = ProfilePropertyLoader.GetPageProfile(((Control)(object)this).Page);
		((WebPart)this).OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		string text = "\r\n                            var contactCardRenderCtx = new ContextInfo();\r\n                            contactCardRenderCtx.Templates = {};\r\n                            contactCardRenderCtx.Templates['Fields'] = {};";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ContactCardContextInfo", text);
		((WebPart)this).Render(writer);
	}

	protected override void CreateChildControls()
	{
		m_editButton = new EditProfileButton
		{
			Page = ((Control)(object)this).Page
		};
		m_editButton.ID = m_editButton.ClientID + "_editButton";
		((Control)(object)this).Controls.Add(m_editButton);
		m_followButton = new FollowOrStopFollowingButton
		{
			CssClass = "ms-my-addcolleague",
			Page = ((Control)(object)this).Page
		};
		m_followButton.ID = m_followButton.ClientID + "_followButton";
		((Control)(object)this).Controls.Add(m_followButton);
		m_profilePropertyImage = new ProfilePropertyImage
		{
			ImageSize = ProfilePropertyImage.ProfileImageSize.Large,
			PropertyName = "PictureURL",
			RenderProfileLinks = false,
			ShowPlaceholder = true
		};
		m_profilePropertyImage.ID += "_profileImage";
		((Control)(object)this).Controls.Add(m_profilePropertyImage);
		base.CreateChildControls();
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		string attributeToEncode = string.Format(CultureInfo.CurrentCulture, SPUtility.GetLocalizedString("$Resources:spscore,ContactCard_SectionTitle;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)), new object[1] { pageProfile.DisplayName });
		writer.AddAttribute("role", "region");
		writer.AddAttribute("aria-label", HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode));
		writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-floatLeft ms-contactCard-person");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		RenderPresence(writer);
		RenderProfilePhoto(writer);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profile");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		RenderProfileInfo(writer);
		if (!pageProfile.IsSelf)
		{
			RenderContactActions(writer);
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
		RenderSideArea(writer);
		writer.RenderEndTag();
	}

	private void RenderProfilePhoto(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-floatLeft ms-contactCard-personPicture");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		m_profilePropertyImage.RenderChangePhotoLink(writer);
		m_profilePropertyImage.Attributes.Add(HtmlConstants.OnLoad, "var element = (event.srcElement ? event.srcElement : event.target); element.style.visibility = 'visible'; ExecuteOrDelayUntilScriptLoaded(function() {SP.ScriptHelpers.resizeImageToSquareLength(element, " + 160 + ");}, 'sp.init.js')");
		m_profilePropertyImage.RenderControl(writer);
		writer.RenderEndTag();
	}

	private void RenderProfileInfo(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profileInfo");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profileDisplayName");
		writer.AddAttribute(HtmlTextWriterAttribute.Title, HttpEncodingUtility.HtmlAttributeEncode(pageProfile.DisplayName));
		writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.Write(SPHttpUtility.HtmlEncode(pageProfile.DisplayName));
		writer.RenderEndTag();
		string text = string.Empty;
		string text2 = pageProfile["Title"].Value as string;
		string text3 = pageProfile["Department"].Value as string;
		checked
		{
			if (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(text3))
			{
				text = string.Format(CultureInfo.CurrentCulture, SPUtility.GetLocalizedString("$Resources:spscore,ContactCard_JobTitle_Department;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[2] { text2, text3 });
			}
			else if (!string.IsNullOrWhiteSpace(text2))
			{
				text = text2;
			}
			else if (!string.IsNullOrWhiteSpace(text3))
			{
				text = text3;
			}
			string attributeToEncode = string.Format(CultureInfo.CurrentCulture, SPUtility.GetLocalizedString("$Resources:spscore,ContactCard_JobTitle_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { text });
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profileProperties ms-contactCard-profileJobTitle ms-soften ms-textSmall");
			writer.AddAttribute(HtmlTextWriterAttribute.Title, HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode));
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncode(text));
			writer.RenderEndTag();
			string text4 = pageProfile["Office"].Value as string;
			if (!string.IsNullOrWhiteSpace(text4))
			{
				string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,ProfileProperties_Office;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string attributeToEncode2 = string.Format(CultureInfo.CurrentCulture, SPUtility.GetLocalizedString("$Resources:spscore,ContactCard_Office_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { text4 });
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profileProperties ms-contactCard-profileLocation ms-soften ms-textSmall");
				writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profilePropertyName");
				writer.AddAttribute(HtmlTextWriterAttribute.Title, HttpEncodingUtility.HtmlAttributeEncode(localizedString));
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write(SPHttpUtility.HtmlEncode(localizedString));
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Title, HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode2));
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write(SPHttpUtility.HtmlEncode(text4));
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profileProperties ms-contactCard-profileStatus ms-soften ms-textSmall");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, ((Control)(object)this).ClientID + "_profileStatus");
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
			string text5 = "\r\n                            SP.SOD.executeFunc('init.js', 'IMN_RenderPresenceStatusText', function () {\r\n                                IMN_RenderPresenceStatusText('" + SPHttpUtility.EcmaScriptStringLiteralEncode(MySiteUserControlHelpers.GetPropertyValue(pageProfile, "SPS-SipAddress")) + "', '" + ((Control)(object)this).ClientID + "_profileStatus');});";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RenderUserPresenceText_" + ((Control)(object)this).ClientID, text5);
			writer.RenderEndTag();
		}
	}

	private void RenderPresence(HtmlTextWriter writer)
	{
		if (pageProfile != null)
		{
			string text = ((Control)(object)this).ClientID + "_userPresence";
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-floatLeft ms-contactCard-userPresence");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
			string personaJSON = MySiteUserControlHelpers.GetPersonaJSON(pageProfile, "User");
			string text2 = "\r\n                            var userSchema = {\r\n                                'Field': [\r\n                                    {\r\n                                    'Name': 'User',\r\n                                    'FieldType': 'User',\r\n                                    'Type': 'User',\r\n                                    'PresenceOnly' : '1',\r\n                                    'PictureSize' : 'Size_72px'\r\n                                    }\r\n                                ],\r\n                                'EffectivePresenceEnabled': '1',\r\n                            };\r\n                            var userData = " + personaJSON + ";\r\n\r\n                            SP.SOD.executeFunc('portal.js', 'ContactCard_RenderUser', function () {\r\n                                ContactCard_RenderUser(contactCardRenderCtx, 'User', userSchema, userData, '" + text + "');});";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RenderUserPresence_" + ((Control)(object)this).ClientID, text2);
		}
	}

	private void RenderSideArea(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-sideArea ms-floatRight");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		RenderEditOrFollowButton(writer);
		RenderContactInfo(writer);
		RenderManager(writer);
		writer.RenderEndTag();
	}

	private void RenderContactInfo(HtmlTextWriter writer)
	{
		string text = ((Control)(object)this).ClientID + "_contactInfo";
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profileProperties ms-contactCard-contactInfo ms-soften ms-textSmall");
		writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
		writer.RenderBeginTag(HtmlTextWriterTag.Ul);
		checked
		{
			RenderProfileProperty(writer, "WorkPhone", SPUtility.GetLocalizedString("$Resources:spscore,ProfileProperties_Phone;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), isHyperLinkProperty: true, text, SPUtility.GetLocalizedString("$Resources:spscore,ContactCard_Phone_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			RenderProfileProperty(writer, "WorkEmail", SPUtility.GetLocalizedString("$Resources:spscore,ProfileProperties_Email;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), isHyperLinkProperty: true, text, SPUtility.GetLocalizedString("$Resources:spscore,ContactCard_Email_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			writer.RenderEndTag();
		}
	}

	private void RenderProfileProperty(HtmlTextWriter writer, string propertyName, string propertyTitle, bool isHyperLinkProperty, string containerId, string title)
	{
		string text = (isHyperLinkProperty ? (containerId + "_list_" + propertyName) : string.Empty);
		ProfileValueCollectionBase profileValueCollection = pageProfile.GetProfileValueCollection(propertyName);
		if (profileValueCollection == null)
		{
			return;
		}
		string text2 = profileValueCollection.Value as string;
		if (!string.IsNullOrWhiteSpace(text2))
		{
			if (!isHyperLinkProperty)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Li);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profilePropertyName");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPHttpUtility.HtmlEncode(propertyTitle));
			writer.RenderEndTag();
			if (isHyperLinkProperty)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.HtmlEncode(text));
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			string text3 = SPHttpUtility.HtmlEncode(text2);
			if (isHyperLinkProperty)
			{
				string text4 = string.Format(CultureInfo.CurrentCulture, title, new object[1] { text2 });
				string text5 = " \r\n                            SP.SOD.executeFunc('portal.js', 'ContactCard_RenderProfileHyperLink', function () {\r\n                                ContactCard_RenderProfileHyperLink('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(propertyName) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "');});";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RenderProfileHyperLink_" + propertyName + ((Control)(object)this).ClientID, text5);
			}
			else
			{
				writer.Write(text3);
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	private void RenderContactActions(HtmlTextWriter writer)
	{
		string text = ((Control)(object)this).ClientID + "_contactActions";
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-actions");
		writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		string text2 = pageProfile["WorkEmail"].Value as string;
		checked
		{
			if (!string.IsNullOrWhiteSpace(text2))
			{
				string text3 = "mailto:" + HttpEncodingUtility.HtmlAttributeEncode(text2);
				string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,ContactCard_SendEmail_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text4 = " \r\n                            SP.SOD.executeFunc('portal.js', 'ContactCard_RenderActionButton', function () {\r\n                                ContactCard_RenderActionButton('" + text + "', 'Email', '" + text3 + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(localizedString) + "');});";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RenderEmailIcon_" + ((Control)(object)this).ClientID, text4);
			}
			string text5 = pageProfile["SPS-SipAddress"].Value as string;
			if (!string.IsNullOrWhiteSpace(text5))
			{
				string text6 = "sip:" + HttpEncodingUtility.HtmlAttributeEncode(text5);
				string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,ContactCard_SendIM_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text7 = " \r\n                            SP.SOD.executeFunc('portal.js', 'ContactCard_RenderActionButton', function () {\r\n                                ContactCard_RenderActionButton('" + text + "', 'IM', '" + text6 + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(localizedString2) + "');});";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RenderIMIcon_" + ((Control)(object)this).ClientID, text7);
			}
			writer.RenderEndTag();
		}
	}

	private void RenderEditOrFollowButton(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-followEditButton");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		if (pageProfile.IsSelf)
		{
			m_editButton.RenderControl(writer);
		}
		else
		{
			m_followButton.RenderControl(writer);
		}
		writer.RenderEndTag();
	}

	private void RenderManager(HtmlTextWriter writer)
	{
		UserProfile manager = pageProfile.GetManager();
		if (manager != null)
		{
			string text = ((Control)(object)this).ClientID + "_manager";
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profileProperties ms-contactCard-manager ms-soften ms-textSmall");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-contactCard-profilePropertyName");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1964)));
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.RenderEndTag();
			writer.RenderEndTag();
			string personaJSON = MySiteUserControlHelpers.GetPersonaJSON(manager, "Manager");
			string text2 = "\r\n                            var managerSchema = {\r\n                                'Field': [\r\n                                    {\r\n                                    'Name': 'Manager',\r\n                                    'FieldType': 'User',\r\n                                    'HasUserLink': '1',\r\n                                    'Type': 'User',\r\n                                    'DefaultRender' : '1',\r\n                                    }\r\n                                ],\r\n                                'EffectivePresenceEnabled': '1',\r\n                                'UserDispUrl': '" + WCUtil.EcmaText(UserProfileGlobal.GetMySitePortalUrl(pageProfile, "PersonImmersive.aspx", layouts: false)) + "',\r\n                                'UserDispParam': '" + WCUtil.EcmaText("AccountName") + "'\r\n                            };\r\n                            var managerData = " + personaJSON + ";\r\n\r\n                            SP.SOD.executeFunc('portal.js', 'ContactCard_RenderUser', function () {\r\n                                if (typeof(ContactCard_RenderUser) != 'undefined') \r\n                                    ContactCard_RenderUser(contactCardRenderCtx, 'Manager', managerSchema, managerData, '" + text + "');});";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RenderManager_" + ((Control)(object)this).ClientID, text2);
		}
	}
}
