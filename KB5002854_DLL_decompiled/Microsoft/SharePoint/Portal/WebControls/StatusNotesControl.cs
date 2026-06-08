using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class StatusNotesControl : WebControl, ICallbackEventHandler
{
	private const string ERROR_VALIDATECANARY = "ERROR_VALIDATECANARY";

	private UserProfile m_profile;

	private bool m_fDisplayBigNote = true;

	private IdentityControl m_parent;

	private char chSeparator = '<';

	private string m_strNote;

	private string m_strNameEncoded;

	private bool m_bValidationError;

	private UserProfile Profile
	{
		get
		{
			if (m_profile == null)
			{
				m_profile = ((m_parent == null) ? IdentityControl.GetOwnerProfile(Page, SPControl.GetContextWeb(HttpContext.Current)) : m_parent.Profile);
			}
			return m_profile;
		}
	}

	public bool DisplayBigNote
	{
		get
		{
			return m_fDisplayBigNote;
		}
		set
		{
			m_fDisplayBigNote = value;
		}
	}

	public StatusNotesControl(IdentityControl parent)
	{
		m_parent = parent;
	}

	public StatusNotesControl()
	{
	}

	protected override void OnPreRender(EventArgs e)
	{
		string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "args", "RefreshNotes", "clientID", "StatusNotesErrorCallback", useAsync: true);
		string text = "\r\nfunction SaveStatusNotes(clientID, profileID)\r\n{\r\n    if (typeof(CUI) != 'undefined' && typeof(CUI.PMetrics) != 'undefined')\r\n        CUI.PMetrics.perfMark(CUI.PMarker.perfSPSSaveStatusNoteBegin);\r\n\r\n    var args = '';\r\n    var noteEdit = document.getElementById('IdentityStatusEdit_' + clientID);\r\n    var noteSaving = document.getElementById('IdentityStatusSaving_' + clientID);\r\n    if (noteEdit)\r\n    {\r\n       args = profileID + ':' + noteEdit.firstChild.firstChild.value;\r\n       noteEdit.style.display = 'none';\r\n       noteSaving.style.display = '';\r\n    }" + callbackEventReference + "; \r\n}\r\n\r\nfunction RefreshNotes(result, context)\r\n{\r\n    var noteLabel = document.getElementById('IdentityStatus_' + context);\r\n    var noteEdit = document.getElementById('IdentityStatusEdit_' + context);\r\n    var noteSaving = document.getElementById('IdentityStatusSaving_' + context);\r\n\r\n    if (result == 'ERROR_VALIDATECANARY')\r\n    {\r\n        alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)5879)) + "');\r\n    }\r\n    else\r\n    {\r\n        var updateText = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7944)) + "';\r\n        var tooltipText = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)3898)) + "';\r\n        var idx = result.indexOf('" + chSeparator + "');   \r\n       \r\n        if (idx < 0) // empty note\r\n        {\r\n            noteEdit.firstChild.firstChild.value = '';\r\n            noteLabel.title = updateText;\r\n            noteLabel.style.fontStyle = 'italic';\r\n            noteLabel.innerHTML = '<span class=\"ms-identitypiecenoteindent\">' + result + '</span>';\r\n        }\r\n        else\r\n        {\r\n            var idx2 = result.indexOf('" + chSeparator + "', idx+1);\r\n            var encodedName = result.substring(0, idx);\r\n            var encodedString = result.substring(idx+1, idx2);\r\n            var unencodedString = result.substring(idx2+1);\r\n\r\n            noteEdit.firstChild.firstChild.value = unencodedString; \r\n            tooltipText = tooltipText.replace('{0}', encodedName);\r\n            tooltipText = tooltipText.replace('{1}', unencodedString);\r\n            noteLabel.title = tooltipText + '\\r\\n' + updateText;\r\n            noteLabel.style.fontStyle = 'normal';\r\n            noteLabel.innerHTML = '<span class=\"ms-identitypiecenoteindent\">' + encodedString + '</span>';\r\n        } \r\n    } \r\n\r\n    noteLabel.style.display = '';\r\n    noteSaving.style.display = 'none';\r\n    HoverNote(context, false);\r\n\r\n    if (typeof(CUI) != 'undefined' && typeof(CUI.PMetrics) != 'undefined')\r\n        CUI.PMetrics.perfMark(CUI.PMarker.perfSPSSaveStatusNoteEnd);\r\n}\r\n\r\nvar _isErrorCallbackProcessing = false;\r\n\r\nfunction StatusNotesErrorCallback(result, context)\r\n{\r\n    if (typeof(CUI) != 'undefined' && typeof(CUI.PMetrics) != 'undefined')\r\n        CUI.PMetrics.perfMark(CUI.PMarker.perfSPSSaveStatusNoteEnd);\r\n\r\n    if (_isErrorCallbackProcessing) return;\r\n\r\n    _isErrorCallbackProcessing = true;\r\n\r\n    var noteLabel = document.getElementById('IdentityStatus_' + context);\r\n    var noteSaving = document.getElementById('IdentityStatusSaving_' + context);\r\n\r\n    alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7848)) + "');\r\n\r\n    noteSaving.style.display = 'none';\r\n    noteLabel.style.display = '';\r\n\r\n    _isErrorCallbackProcessing = false;\r\n}\r\n";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "StatusNotes", text);
		ScriptLink.Register(Page, "portal.js", false);
		CssRegistration.Register("Themable/portal.css");
		base.OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (Profile == null)
		{
			return;
		}
		string text = (string)Profile["SPS-StatusNotes"].Value;
		long num = Profile["SPS-StatusNotes"].ProfileSubtypeProperty.CoreProperty.Length;
		UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		bool flag = Profile.CheckEditPermission(userProfile);
		string text2 = (DisplayBigNote ? "big" : "small");
		string text3 = "ms-contactcardtext2";
		string text4 = (SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID) ? "rtl" : "");
		string text5 = "ms-identitypiecenote" + text2;
		string format = StringResourceManager.GetString((LocStringId)3898);
		string text6 = (string.IsNullOrEmpty(text) ? string.Empty : string.Format(format, (string)Profile["PreferredName"].Value, text));
		if (string.IsNullOrEmpty(text) && !flag)
		{
			return;
		}
		output.Write("<div class=\"" + text3 + "\" style=\"position:absolute\">");
		if (flag)
		{
			text6 = text6 + (string.IsNullOrEmpty(text) ? string.Empty : "\r\n") + StringResourceManager.GetString((LocStringId)7944);
			string attributeToEncode = text;
			string text7 = string.Empty;
			if (string.IsNullOrEmpty(text))
			{
				text = StringResourceManager.GetString((LocStringId)7846);
				attributeToEncode = string.Empty;
				text7 = " style=\"font-style:italic;\"";
			}
			string text8 = StringResourceManager.GetString((LocStringId)7847);
			string text9 = "ms-identitypiecenote" + text2;
			output.Write("<span class=\"ms-edgebubble ms-identitypieceleftimage" + text4 + text2 + "\" ></span>");
			output.Write("<span class=\"ms-identitypiecenote " + text5 + "\"" + text7 + ">");
			output.Write("<a href=\"javascript:EditNote('" + ClientID + "')\" onmouseover=\"HoverNote('" + ClientID + "', true);\" onmouseout=\"HoverNote('" + ClientID + "', false);\" class=\"ms-identitypiecenotelink\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(text6) + "\" accesskey=\"w\" id=\"IdentityStatus_" + ClientID + "\">");
			output.Write("<span class=\"ms-identitypiecenoteindent\">" + SPHttpUtility.HtmlEncode(text) + "</span>");
			output.Write("</a></span>");
			output.Write("<span id=\"IdentityStatusEdit_" + ClientID + "\" style=\"display:none;\" class=\"ms-identitypiecenote " + text9 + "\">");
			output.Write("<span class=\"ms-identitypiecenoteindent\">");
			output.Write("<input maxlength=\"" + num + "\" type=\"text\" onkeydown=\"OnKeyPress(event, '" + ClientID + "','" + Profile.ID.ToString() + "')\" onblur=\"SaveStatusNotes('" + ClientID + "','" + Profile.ID.ToString() + "')\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode) + "\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(text6) + "\" />");
			output.Write("</span></span>");
			output.Write("<span id=\"IdentityStatusSaving_" + ClientID + "\" style=\"display:none;font-style:italic;\" class=\"ms-identitypiecenote " + text5 + "\">");
			output.Write("<span class=\"ms-identitypiecenotelink\">");
			output.Write("<span class=\"ms-identitypiecenoteindent\">");
			output.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text8));
			output.Write("</span></span></span>");
			output.Write("<span class=\"ms-edgebubble ms-identitypiecerightimage" + text4 + text2 + "\" ></span>");
			output.Write("<span class=\"ms-bottombubble ms-identitypiecebottomimage" + text4 + text2 + "\" ></span>");
		}
		else
		{
			output.Write("<span class=\"ms-edgebubble ms-identitypieceleftimage" + text4 + text2 + "\" ></span>");
			output.Write("<span class=\"ms-identitypiecenote " + text5 + "\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(text6) + "\" id=\"IdentityStatus_" + ClientID + "\"><span class=\"ms-identitypiecenoteindent\">" + SPHttpUtility.HtmlEncode(text) + "</span></span>");
			output.Write("<span class=\"ms-edgebubble ms-identitypiecerightimage" + text4 + text2 + "\" ></span>");
			output.Write("<span class=\"ms-bottombubble ms-identitypiecebottomimage" + text4 + text2 + "\" ></span>");
		}
		output.Write("</div>");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArg)
	{
		try
		{
			SPUtility.ValidateFormDigest();
		}
		catch (SPException)
		{
			m_bValidationError = true;
			return;
		}
		Guid empty = Guid.Empty;
		string empty2 = string.Empty;
		int num = eventArg.IndexOf(':');
		if (num > 0)
		{
			try
			{
				empty = new Guid(eventArg.Substring(0, num));
			}
			catch (FormatException)
			{
				return;
			}
			catch (OverflowException)
			{
				return;
			}
			empty2 = eventArg.Substring(checked(num + 1));
			UserProfile userProfile = Profile;
			if (userProfile == null || !userProfile.ID.Equals(empty))
			{
				UserProfileManager userProfileManager = new UserProfileManager();
				userProfile = userProfileManager.GetUserProfile(empty);
			}
			ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("SPS-StatusNotes");
			profileValueCollection.Value = empty2;
			userProfile.Commit();
			m_strNote = empty2;
			m_strNameEncoded = SPHttpUtility.EcmaScriptStringLiteralEncode((string)userProfile["PreferredName"].Value);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		if (m_bValidationError)
		{
			return "ERROR_VALIDATECANARY";
		}
		string text = SPHttpUtility.HtmlEncode(m_strNote);
		if (string.IsNullOrEmpty(m_strNote))
		{
			m_strNote = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)7846));
		}
		else
		{
			m_strNote = m_strNameEncoded + chSeparator + text + chSeparator + m_strNote;
		}
		return m_strNote;
	}
}
