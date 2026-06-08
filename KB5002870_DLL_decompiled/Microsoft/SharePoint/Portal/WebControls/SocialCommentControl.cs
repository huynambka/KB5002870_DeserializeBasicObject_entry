using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SocialCommentControl : WebControl, ICallbackEventHandler
{
	protected enum SocialCommentProperty
	{
		Picture,
		FullName,
		PublicPage,
		IMPawn,
		ModifiedTime,
		Comment
	}

	private uint m_iMaxCommentSize = 3000u;

	private string m_callbackResult;

	internal string m_url;

	private UserProfileServiceHandler m_upaHandler;

	private SocialCommentManager m_manager;

	private UserProfile m_profile;

	private string m_culture = string.Empty;

	private Uri m_uri;

	private int m_displayItems = 5;

	private string m_contentWidth = string.Empty;

	private string m_contentWidthForThoughtPage = "250px";

	private string ScriptObject => ClientID + "scManager";

	private string RootElementId => ClientID + "_SocialComment";

	private string PagingControlContainerId => "CommentPagingControlContainer_" + ClientID;

	private string PagingInfoCurrentPageId => "CommentPagingInfo_CurrentPage_" + ClientID;

	private string PagingInfoHasNextId => "CommentPagingInfo_HasNext_" + ClientID;

	private UserProfileServiceHandler UPAHandler
	{
		get
		{
			if (m_upaHandler == null)
			{
				m_upaHandler = UserProfileServiceHandler.GetHandler(Context);
			}
			return m_upaHandler;
		}
	}

	private bool IsUPAEnabled
	{
		get
		{
			if (!UPAHandler.IsAnonymousAccess)
			{
				return UPAHandler.IsUserProfileServiceAvailable;
			}
			return false;
		}
	}

	private SocialCommentManager Manager
	{
		get
		{
			if (m_manager == null)
			{
				m_manager = new SocialCommentManager();
			}
			return m_manager;
		}
	}

	private UserProfile Profile
	{
		get
		{
			if (m_profile == null)
			{
				try
				{
					m_profile = ProfileLoader.GetProfileLoader().GetUserProfile();
				}
				catch (Exception ex)
				{
					m_profile = null;
					ULS.SendTraceTag(1731277873u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Can't load UserProfile on SocialCommentControl by the error '{0}'.", ex);
				}
			}
			return m_profile;
		}
	}

	private string Culture
	{
		get
		{
			if (string.IsNullOrEmpty(m_culture))
			{
				if (SPContext.Current.Web == null)
				{
					m_culture = SiteContext.Current.SiteUICulture.LCID.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					m_culture = SPContext.Current.Web.Locale.LCID.ToString(CultureInfo.InvariantCulture);
				}
			}
			return m_culture;
		}
	}

	private bool IsShowNewArea => AllowNewComment;

	private bool IsSourceBookmarklet
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "Src");
			if (!string.IsNullOrEmpty(value))
			{
				return value.Equals("bm", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	internal bool IsSiteAdmin
	{
		get
		{
			if (Page is IPersonalPage)
			{
				IPersonalPage personalPage = Page as IPersonalPage;
				if ((personalPage.Profile.IsSelf && personalPage.Profile.CanPersonalize) || (Profile != null && Profile.IsProfileAdmin))
				{
					return true;
				}
			}
			SPWeb web = SPContext.Current.Web;
			if (web == null)
			{
				return false;
			}
			return web.UserIsWebAdmin;
		}
	}

	internal Uri Uri
	{
		get
		{
			if (null == m_uri && !string.IsNullOrEmpty(m_url))
			{
				try
				{
					m_uri = new Uri(m_url);
				}
				catch (UriFormatException)
				{
					return null;
				}
			}
			return m_uri;
		}
		set
		{
			m_uri = value;
		}
	}

	internal virtual bool IsUserSpecifiedURL => false;

	internal int DisplayItems
	{
		get
		{
			return m_displayItems;
		}
		set
		{
			if (value < 1)
			{
				value = 1;
			}
			if (value > 10)
			{
				value = 10;
			}
			m_displayItems = value;
		}
	}

	internal string ContentWidth
	{
		get
		{
			if (Page is TagProfileWebPartPage)
			{
				return m_contentWidthForThoughtPage;
			}
			return m_contentWidth;
		}
		set
		{
			m_contentWidth = value;
		}
	}

	internal bool IsInWebPart { get; set; }

	internal bool NeverSecurityTrim { get; set; }

	internal bool InitScriptOnStartup { get; set; }

	internal bool WorkWithTab { get; set; }

	internal bool AllowNewComment { get; set; }

	internal string CommentTitle { get; set; }

	internal string ContentCss { get; set; }

	public SocialCommentControl()
	{
		InitScriptOnStartup = true;
		WorkWithTab = false;
		AllowNewComment = true;
		ContentCss = "socialcomment-contents";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.DesignMode)
		{
			return;
		}
		if (!IsUPAEnabled || Profile == null || 0 == Profile.RecordId || 0 == (SocialDataGlobal.GetAvailableSocialItemType(Context) & SocialItemType.NoteBoard))
		{
			Visible = false;
			return;
		}
		if (m_url == null)
		{
			m_url = SocialItemUrlNormalizer.GetPageUri(Context).AbsoluteUri;
		}
		try
		{
			RenderScript();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1735288632u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.High, "SocialCommentControl: Error on prerender: {0}.", ex);
			if (!IsInWebPart)
			{
				throw;
			}
			Controls.Clear();
			string text = StringResourceManager.GetString((LocStringId)7673);
			text = string.Format(CultureInfo.InvariantCulture, "<span style='color: red;'>{0}</span>", new object[1] { SPHttpUtility.HtmlEncode(text) });
			Controls.Add(new LiteralControl(text));
			return;
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			CssRegistration.Register("Themable/corev15.css");
		}
		CssRegistration.Register("Themable/portal.css");
		CssRegistration.Register("socialdata.css");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (!IsUPAEnabled)
		{
			string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7637));
			text = string.Format(CultureInfo.InvariantCulture, "<span>{0}</span>", new object[1] { text });
			Controls.Add(new LiteralControl(text));
			return;
		}
		Controls.Add(new LiteralControl("<div class=\"ms-socialCommentContents\" id=\"" + RootElementId + "\">"));
		if (IsShowNewArea)
		{
			RenderNewArea();
		}
		RenderEditArea();
		RenderErrorArea();
		RenderPagingControlContainer();
		Controls.Add(new LiteralControl("<div id=\"" + ClientID + "_PlaceHolder\" >"));
		Controls.Add(new LiteralControl("</div>"));
		Controls.Add(new LiteralControl("</div>"));
	}

	private void RenderNewArea()
	{
		Controls.Add(new LiteralControl("\r\n                <div style=\"padding:12px 0px 0px;\" class=\"ms-socialCommentEdit\">\r\n                    <table style=\"width:100%\">\r\n                        <tr>\r\n                            <td>\r\n                                <div id=\"" + ClientID + "_newCommentField\"></div>\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                <span class=\"ms-errorinl\" id=\"" + ClientID + "_newCommentField_RTEError\" />\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td valign=\"middle\">\r\n                                <div class=\"ms-socialCommentLoading\" style=\"width:100%;\">\r\n                                    <span id=\"" + ClientID + "_newCommentField_process\"></span>&nbsp;\r\n                                    <input id=\"" + ClientID + "_PostBtn\" type=\"button\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7625)) + "\"  title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7625)) + "\"  onclick=\"javaScript:\r\n                                            if (!" + CallScriptObject("CheckPostComment()", fNeedSeparator: false) + ") return false; " + Page.ClientScript.GetCallbackEventReference(this, CallScriptObject("StartPostingRequest()", fNeedSeparator: false), "EndPostingRequest", ScriptObject, "EndWithErrorResult", useAsync: true) + "; return false;\"/>\r\n                                </div>\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                </div>"));
	}

	private void RenderEditArea()
	{
		string text = "\"javaScript:\r\n                if (!" + CallScriptObject("CheckEditComment()", fNeedSeparator: false) + ") return false;" + Page.ClientScript.GetCallbackEventReference(this, CallScriptObject("StartEditingRequest()", fNeedSeparator: false), "Function.createDelegate(" + ScriptObject + ", " + ScriptObject + ".EndEditingRequest)", null, "Function.createDelegate(" + ScriptObject + ", " + ScriptObject + ".EndWithErrorResult)", useAsync: true) + "; return false;\r\n                \"";
		string text2 = "\"javaScript:\r\n                " + CallScriptObject("ExitEditMode()", fNeedSeparator: true) + "\"";
		Controls.Add(new LiteralControl("\r\n                <div class=\"socialcomment-edit\" style=\"display:none;width:100%\" id=\"" + ClientID + "_editCommentArea\">\r\n                    <table style=\"width:100%\">\r\n                        <tr>\r\n                            <td>\r\n                                <div id=\"" + ClientID + "_editCommentField\"></div>\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                <span class=\"ms-errorinl\" id=\"" + ClientID + "_editCommentField_RTEError\" />\r\n                            </td>\r\n                        </tr>\r\n                        <tr>\r\n                            <td>\r\n                                <div class=\"ms-socialCommentLoading\" style=\"width:100%;\">\r\n                                    <div id=\"" + ClientID + "_editCommentField_process\" style=\"padding:3px;\"></div>&nbsp;\r\n                                    <input id=\"" + ClientID + "_EditBtn\" type=\"button\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7625)) + "\"  title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7625)) + "\"  onclick=" + text + "/>\r\n                                    &nbsp;\r\n                                    <input id=\"" + ClientID + "_CancelBtn\" type=\"button\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7627)) + "\"  title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7627)) + "\"  onclick=" + text2 + "/>\r\n                                </div>\r\n                            </td>\r\n                        </tr>\r\n                    </table>\r\n                </div>"));
	}

	private void RenderErrorArea()
	{
		Controls.Add(new LiteralControl("\r\n                <div id=\"" + ClientID + "_Error\" style=\"display:none;\" class=\"ms-errorinl\">\r\n                 " + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7643)) + "\r\n                </div>"));
	}

	private void RenderPagingControlContainer()
	{
		Controls.Add(new LiteralControl("<div id='" + PagingControlContainerId + "' class='ms-socialCommentPaging'></div>"));
	}

	private void RenderScript()
	{
		ScriptLink.Register(Page, "Portal.js", false);
		ScriptLink.RegisterOnDemand(Page, "SocialComment.js", false);
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(Page);
		string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, ScriptObject + ".StartRenderingRequest()", "Function.createDelegate(" + ScriptObject + ", " + ScriptObject + ".EndRenderingRequest)", null, "Function.createDelegate(" + ScriptObject + ", " + ScriptObject + ".EndWithErrorResult)", useAsync: true);
		string callbackEventReference2 = Page.ClientScript.GetCallbackEventReference(this, ScriptObject + ".StartRenderingRequest()", "Function.createDelegate(" + ScriptObject + ", " + ScriptObject + ".{0})", null, "Function.createDelegate(" + ScriptObject + ", " + ScriptObject + ".EndWithErrorResult)", useAsync: true);
		string text = "document.title";
		if (!string.IsNullOrEmpty(CommentTitle))
		{
			text = string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(CommentTitle) });
		}
		string text2 = bool.FalseString.ToLowerInvariant();
		if (SPRegionalSettings.IsRightToLeftLocale(Thread.CurrentThread.CurrentUICulture.LCID))
		{
			text2 = bool.TrueString.ToLowerInvariant();
		}
		string text3 = bool.FalseString.ToLowerInvariant();
		if (SPContext.Current.IsPopUI)
		{
			text3 = bool.TrueString.ToLowerInvariant();
		}
		string text4 = bool.FalseString.ToLowerInvariant();
		if (IsSourceBookmarklet)
		{
			text4 = bool.TrueString.ToLowerInvariant();
		}
		string text5 = "";
		if (SPContext.Current != null)
		{
			text5 = SPContext.Current.Web.Url.TrimEnd('/') + "/_layouts/images";
		}
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder();
		string text6 = "ActivateSocialCommentUI_" + ClientID;
		string text7 = "BuildSocialCommentUIManager_" + ClientID;
		string text8 = "InitializeSocialCommentUI_" + ClientID;
		string text9 = "__initializedSocialCommentUI_" + ClientID;
		string text10 = "__socialCommentInitialData_" + ClientID;
		string text11 = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(text8, "SocialComment.js", "SocialCommentUIManager");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("function " + text6 + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    if (!" + text9 + ")");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        " + text11);
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    if (" + ScriptObject + ")");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        " + ScriptObject + ".SetFocus();");
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("var " + text9 + " = false;");
		debugStringBuilder.AppendLine("function " + text8 + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    var mgr = " + text7 + "();");
		debugStringBuilder.AppendLine("    " + ScriptObject + " = mgr;");
		debugStringBuilder.AppendLine("    noteboardElementToUse = mgr;");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    mgr.InitializeRTE();");
		debugStringBuilder.AppendLine("    if (mgr.IsInDialog)");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        mgr.SetFocus();");
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    if (" + text10 + ")");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        mgr.EndRenderingRequest(" + text10 + ");");
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("    else");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        " + callbackEventReference + ";");
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    " + text9 + " = true;");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("var " + ScriptObject + " = null;");
		debugStringBuilder.AppendLine("var noteboardElementToUse = null;");
		debugStringBuilder.AppendLine("function " + text7 + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    var mgr = new SocialCommentUIManager('" + ClientID + "');");
		debugStringBuilder.AppendLine("    mgr.Title               = " + text + ";");
		debugStringBuilder.AppendLine("    mgr.AccessibleName      = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7623))) + "';");
		debugStringBuilder.AppendLine("    mgr.ProcessingText      = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7642))) + "';");
		debugStringBuilder.AppendLine("    mgr.ProcessingErrorText = '<span class=\"ms-errorinl\">'");
		debugStringBuilder.AppendLine("                            + '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7643))) + "'");
		debugStringBuilder.AppendLine("                            + '</span>';");
		debugStringBuilder.AppendLine("    mgr.OverLengthText      = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7630)), new object[1] { m_iMaxCommentSize }))) + "';");
		debugStringBuilder.AppendLine("    mgr.EmptyNoteErrorText  = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7631))) + "';");
		debugStringBuilder.AppendLine("    mgr.LCID                = '" + SPHttpUtility.HtmlEncode(Culture) + "';");
		debugStringBuilder.AppendLine("    mgr.IsUIRightToLeft     = " + text2 + ";");
		debugStringBuilder.AppendLine("    mgr.UIVersion           = " + SPContext.Current.Web.UIVersion.ToString(CultureInfo.InvariantCulture) + ";");
		debugStringBuilder.AppendLine("    mgr.IsInDialog          = " + text3 + ";");
		debugStringBuilder.AppendLine("    mgr.IsFromBookmarklet   = " + text4 + ";");
		debugStringBuilder.AppendLine("    mgr.DisplayItems        = " + DisplayItems + ";");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    var pagingControl = new SocialCommentPagingControl();");
		debugStringBuilder.AppendLine("    pagingControl.ImagesPath           = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "';");
		debugStringBuilder.AppendLine("    pagingControl.ContainerId          = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(PagingControlContainerId)) + "';");
		debugStringBuilder.AppendLine("    pagingControl.InstanceName         = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(ScriptObject)) + ".PagingControl';");
		debugStringBuilder.AppendLine("    pagingControl.CurrentPageInfoId    = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(PagingInfoCurrentPageId)) + "';");
		debugStringBuilder.AppendLine("    pagingControl.HasNextInfoId        = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(PagingInfoHasNextId)) + "';");
		debugStringBuilder.AppendLine("    pagingControl.ServerControlId      = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(ClientID)) + "';");
		debugStringBuilder.AppendLine("    pagingControl.CallbackMethodFormat = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(callbackEventReference2) + "';");
		debugStringBuilder.AppendLine("    pagingControl.PreviousText         = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7638))) + "';");
		debugStringBuilder.AppendLine("    pagingControl.NextText             = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7639))) + "';");
		debugStringBuilder.AppendLine("    pagingControl.CommentManager       = mgr;");
		debugStringBuilder.AppendLine("    mgr.PagingControl = pagingControl;");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    return mgr;");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		if (WorkWithTab)
		{
			string function = "function(){SocialTabSwitcher.RegisterEventHandler('" + SocialTabControl.CommentTabId + "', '" + Parent.ClientID + "', " + text6 + ");}";
			string scriptFile = "SocialData.js";
			string type = "SocialTabSwitcher";
			string value = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(function, scriptFile, type);
			debugStringBuilder.AppendLine(value);
		}
		if (InitScriptOnStartup)
		{
			debugStringBuilder.AppendLine(text11);
			string eventArgument = "<Item type='Get' Page='1' />";
			StringBuilder stringBuilder = new StringBuilder();
			RenderResultData(stringBuilder, eventArgument);
			debugStringBuilder.AppendLine("var " + text10 + " = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString()) + "';");
		}
		else
		{
			debugStringBuilder.AppendLine("var " + text10 + " = '';");
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "SocialCommentStartup" + ClientID, debugStringBuilder.ToString());
	}

	protected void RenderResultData(StringBuilder builder, string eventArgument)
	{
		if (m_url == null)
		{
			m_url = SocialItemUrlNormalizer.GetPageUri(Context).AbsoluteUri;
		}
		RenderCallbackData(builder, eventArgument);
	}

	private void RenderCallbackData(StringBuilder builder, string eventArgument)
	{
		checked
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(eventArgument)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlElement documentElement = xmlDocument.DocumentElement;
				switch (documentElement.GetAttribute("type"))
				{
				case "Get":
				{
					string attribute4 = documentElement.GetAttribute("Page");
					int iPage = int.Parse(attribute4, CultureInfo.InvariantCulture.NumberFormat);
					RenderComments(builder, iPage);
					break;
				}
				case "Delete":
				{
					string attribute5 = documentElement.GetAttribute("SequenceId");
					int num4 = int.Parse(attribute5, CultureInfo.InvariantCulture.NumberFormat);
					string attribute6 = documentElement.GetAttribute("CurrentPage");
					int num5 = int.Parse(attribute6, CultureInfo.InvariantCulture.NumberFormat);
					string attribute7 = documentElement.GetAttribute("CommentId");
					int num6 = int.Parse(attribute7, CultureInfo.InvariantCulture.NumberFormat);
					SocialComment[] comments2 = Manager.GetComments(Uri, 1, (num5 - 1) * DisplayItems + num4, DateTime.MinValue, !NeverSecurityTrim);
					SocialComment socialComment2 = comments2[0];
					if (IsSiteAdmin)
					{
						if (socialComment2.CommentID != num6)
						{
							throw new UnauthorizedAccessException();
						}
						Manager.DeleteComment(num6);
					}
					else
					{
						socialComment2.Delete();
					}
					RenderComments(builder, 1);
					break;
				}
				case "Add":
				{
					XmlElement xmlElement2 = (XmlElement)documentElement.SelectSingleNode("./Title");
					string title = SPHttpUtility.HtmlDecode(xmlElement2.InnerText);
					XmlElement xmlElement3 = (XmlElement)documentElement.SelectSingleNode("./RTEContents");
					string text = SPHttpUtility.NoEncode(xmlElement3.InnerText);
					Manager.AddComment(Uri, text, isHighPriority: false, title);
					RenderComments(builder, 1);
					if (!(Page is IPersonalPage))
					{
						break;
					}
					UserProfile profile = (Page as IPersonalPage).Profile;
					bool flag = true;
					if (profile["SPS-EmailOptin"].Value != null)
					{
						flag = ((int)profile["SPS-EmailOptin"].Value & 1) == 0;
					}
					if (!flag)
					{
						break;
					}
					UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
					string text2 = userProfile["PreferredName"].Value.ToString();
					string text3 = SPHttpUtility.HtmlUrlAttributeEncode(HttpEncodingUtility.UrlPathEncode(userProfile.PublicUrl.AbsoluteUri));
					string text4 = "<a href='" + text3 + "'>" + SPHttpUtility.HtmlEncode(userProfile.DisplayName) + "</a>";
					string value = (string)profile["WorkEmail"].Value;
					string format = StringResourceManager.GetString((LocStringId)7695);
					format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text2 });
					string editProfileUrl = UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current, null, "Preferences");
					string format2 = StringResourceManager.GetString((LocStringId)7696);
					format2 = string.Format(CultureInfo.InvariantCulture, format2, text4, text, text3, editProfileUrl);
					format2 += MySiteEmailJob.GetMySiteEmailFooterTextV4();
					format2 = "<div style=\"" + UserProfileApplication.MySiteEmailFontStyle + "\">" + format2 + "</div>";
					SPServiceContext current = SPServiceContext.Current;
					UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(current);
					string mySiteEmailSenderName = proxy.GetMySiteEmailSenderName(UserProfileApplicationProxy.GetRawPartitionID(current));
					bool flag2 = false;
					try
					{
						StringDictionary stringDictionary = new StringDictionary();
						stringDictionary.Add("to", value);
						stringDictionary.Add("cc", string.Empty);
						stringDictionary.Add("content-type", "text/html");
						stringDictionary.Add("subject", format);
						if (!string.IsNullOrEmpty(mySiteEmailSenderName))
						{
							stringDictionary.Add("from", mySiteEmailSenderName);
						}
						flag2 = SPUtility.SendEmail(SPContext.Current.Web, stringDictionary, format2);
						break;
					}
					finally
					{
						if (!flag2)
						{
							ULS.SendTraceTag(942961785u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "Noteboard post send mail Failed. EmailSubject:'{0}', EmailBody:'{1}'", format, format2);
						}
					}
				}
				case "Edit":
				{
					XmlElement xmlElement = (XmlElement)documentElement.SelectSingleNode("./RTEContents");
					string comment = SPHttpUtility.NoEncode(xmlElement.InnerText);
					string attribute = documentElement.GetAttribute("SequenceId");
					int num = int.Parse(attribute, CultureInfo.InvariantCulture.NumberFormat);
					string attribute2 = documentElement.GetAttribute("CurrentPage");
					int num2 = int.Parse(attribute2, CultureInfo.InvariantCulture.NumberFormat);
					string attribute3 = documentElement.GetAttribute("CommentId");
					int num3 = int.Parse(attribute3, CultureInfo.InvariantCulture.NumberFormat);
					SocialComment[] comments = Manager.GetComments(Uri, 1, (num2 - 1) * DisplayItems + num, DateTime.MinValue, !NeverSecurityTrim);
					SocialComment socialComment = comments[0];
					socialComment.Comment = comment;
					if (socialComment.CommentID != num3)
					{
						throw new InvalidOperationException();
					}
					socialComment.Update();
					RenderComments(builder, 1);
					break;
				}
				}
			}
			catch (Exception ex)
			{
				string text5 = (string.IsNullOrEmpty(eventArgument) ? "null" : eventArgument);
				ULS.SendTraceTag(2020634736u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "argument:" + eventArgument + ",message:" + ex.Message + ",request:" + text5);
				throw;
			}
		}
	}

	private string CallScriptObject(string method)
	{
		return ScriptObject + "." + method + ";";
	}

	private string CallScriptObject(string method, bool fNeedSeparator)
	{
		if (fNeedSeparator)
		{
			return CallScriptObject(method);
		}
		return ScriptObject + "." + method;
	}

	protected static string _GetProperty(SocialComment item, SocialCommentProperty prop)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		UserProfile owner = item.Owner;
		string result = null;
		switch (prop)
		{
		case SocialCommentProperty.Picture:
		{
			string text = (string)owner["PictureURL"].Value;
			text = ((!string.IsNullOrEmpty(text)) ? UserProfileGlobal.GetSmallThumbnailUrl(text) : "/_layouts/images/O14_person_placeHolder_32.png");
			result = text;
			break;
		}
		case SocialCommentProperty.FullName:
			result = (string)owner["PreferredName"].Value;
			break;
		case SocialCommentProperty.PublicPage:
			if (null != owner.PublicUrl)
			{
				result = owner.PublicUrl.ToString();
			}
			break;
		case SocialCommentProperty.ModifiedTime:
			result = SPUtility.FormatDate(SPContext.Current.Web, item.LastModifiedTime, (SPDateFormat)0);
			break;
		case SocialCommentProperty.Comment:
			result = item.Comment;
			break;
		}
		return result;
	}

	protected virtual void RenderComment(StringBuilder strBuilder, SocialComment comment, int sequence, int page)
	{
		string text = sequence.ToString(CultureInfo.InvariantCulture.NumberFormat);
		string text2 = page.ToString(CultureInfo.InvariantCulture.NumberFormat);
		string text3 = ClientID + "_socomIM_" + text2 + "_" + text + "_" + comment.CommentID;
		string sipAddress = (string)comment.Owner["SPS-SipAddress"].Value;
		string strEmail = (string)comment.Owner["WorkEmail"].Value;
		strBuilder.Append("\r\n                <div id=\"" + ClientID + "_socomHolder_" + text + "\">\r\n                    <div id=\"" + ClientID + "_socomContents_" + text + "\">                                       \r\n                        <table class=\"ms-socialCommentItem\">\r\n                            <tr>\r\n                                <td rowSpan=\"2\" valign=\"left\" class=\"socialcomment-image\">\r\n                                    <img alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7201)) + "\" \r\n                                         src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(_GetProperty(comment, SocialCommentProperty.Picture))) + "\" \r\n                                         id=\"" + ClientID + "_socomImage_" + text + "\"/>\r\n                                </td>\r\n                                <td rowSpan=\"2\" align=\"left\" class=\"socialcomment-IMPawn\">\r\n                                    <div class=\"socialcomment-IMPawn\" id=\"" + text3 + "\"><span>" + SPHttpUtility.NoEncode(AdminUIGlobal.RenderIMPawn(text3, strEmail, sipAddress, fShowOfflinePawn: true, fAlignLeft: false)) + "</span></div>\r\n                                </td>\r\n                                <td valign=\"left\" class=\"socialcomment-top\">\r\n                                    <span class=\"socialcomment-username\">\r\n                                        <a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(_GetProperty(comment, SocialCommentProperty.PublicPage))) + "\" \r\n                                          onclick=\"javaScript:" + CallScriptObject("Navigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_GetProperty(comment, SocialCommentProperty.PublicPage)) + "')", fNeedSeparator: true) + " return false;\" id=\"" + ClientID + "_socomName_" + text + "\">" + SPHttpUtility.HtmlEncode(_GetProperty(comment, SocialCommentProperty.FullName)) + "</a>\r\n                                    </span>\r\n                                    <span class=\"socialcomment-time\" id=\"" + ClientID + "_socomTime_" + text + "\">" + SPHttpUtility.HtmlEncode(_GetProperty(comment, SocialCommentProperty.ModifiedTime)) + "</span>\r\n                                </td>\r\n                                <td valign=\"right\" class=\"socialcomment-top socialcomment-cmdlink\">\r\n                                    <span class=\"socialcomment-cmdlink\">");
		if ((IsSiteAdmin || Profile.Equals(comment.Owner)) && !IsUserSpecifiedURL)
		{
			if (Profile.Equals(comment.Owner))
			{
				string text4 = CallScriptObject("EnterEditMode(\"" + sequence.ToString(CultureInfo.InvariantCulture.NumberFormat) + "\", \"" + comment.CommentID.ToString(CultureInfo.InvariantCulture.NumberFormat) + "\")", fNeedSeparator: false);
				strBuilder.Append("\r\n                        <a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(new Uri(m_url).AbsoluteUri)) + "\" onclick='javaScript:" + text4 + "; return false;' id=\"" + ClientID + "_socomEditBtn" + sequence + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7626)) + "</a><span class=\"separator\">&nbsp|&nbsp</span>");
			}
			string text5 = "\"javaScript:\r\n                    if (window.confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7636)) + "'))\r\n                    {\r\n                    " + CallScriptObject("DeleteRequestItem=" + sequence, fNeedSeparator: true) + CallScriptObject("TargetCommentID=" + comment.CommentID, fNeedSeparator: true) + Page.ClientScript.GetCallbackEventReference(this, CallScriptObject("StartDeletingRequest()", fNeedSeparator: false), "Function.createDelegate(" + ScriptObject + ", " + ScriptObject + ".EndRenderingRequest)", null, "Function.createDelegate(" + ScriptObject + ", " + ScriptObject + ".EndWithErrorResult)", useAsync: true) + "; return false;}else{return false;}\"";
			strBuilder.Append("<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(new Uri(m_url).AbsoluteUri)) + "\" onclick=" + text5 + "id=\"" + ClientID + "_socomDelBtn" + sequence + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7628)) + "</a>");
		}
		string text6 = (string.IsNullOrEmpty(ContentCss) ? string.Empty : ("class=\"" + ContentCss + "\" "));
		string text7 = string.Empty;
		checked
		{
			if (!string.IsNullOrEmpty(ContentWidth))
			{
				string text8 = ContentWidth.Substring(ContentWidth.Length - 2, 2);
				string s = ContentWidth.Substring(0, ContentWidth.Length - 2);
				if (float.TryParse(s, out var result))
				{
					result = text8 switch
					{
						"px" => (result < 250f) ? 188f : (result - 62f), 
						"pt" => (result < 188f) ? 141f : (result - 47f), 
						"mm" => (result < 66.4f) ? 49.8f : (result - 16.6f), 
						"cm" => (result < 6.64f) ? 4.95f : (result - 1.66f), 
						"in" => (result < 2.61f) ? 1.96f : (result - 0.65f), 
						"pc" => (result < 15.69f) ? 14.18f : (result - 3.92f), 
						_ => 0f, 
					};
					if (result != 0f)
					{
						text7 = "style=\"width:" + result.ToString(CultureInfo.InvariantCulture) + text8 + ";\" ";
					}
				}
			}
			strBuilder.Append("\r\n                                    </span>\r\n                                </td>\r\n                            </tr>\r\n                             <tr>\r\n                                <td colSpan=\"3\" valign=\"left\" class=\"socialcomment-bottom\">\r\n                                    <div " + text6 + text7 + "id=\"" + ClientID + "_socomComment_" + text + "\">" + SPHttpUtility.NoEncode(_GetProperty(comment, SocialCommentProperty.Comment)) + "</div>\r\n                                </td>\r\n                            </tr>\r\n                        </table>\r\n                    </div>\r\n                </div>");
		}
	}

	private void RenderComments(StringBuilder strBuilder, int iPage)
	{
		SocialCommentManager manager = Manager;
		checked
		{
			SocialComment[] comments = manager.GetComments(Uri, DisplayItems + 1, (iPage - 1) * DisplayItems, DateTime.MinValue, !NeverSecurityTrim);
			SocialComment[] array = comments;
			bool hasNextPage = false;
			if (comments.Length > DisplayItems)
			{
				hasNextPage = true;
				List<SocialComment> list = new List<SocialComment>(comments);
				list.RemoveAt(DisplayItems);
				array = list.ToArray();
			}
			RenderPagingInfo(strBuilder, iPage, hasNextPage);
			if (array.Length == 0)
			{
				RenderNoData(strBuilder);
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				RenderComment(strBuilder, array[i], i, iPage);
			}
		}
	}

	private void RenderNoData(StringBuilder builder)
	{
		string text = null;
		Uri thoughtsUrl = SocialDataGlobal.GetThoughtsUrl(Context);
		text = ((!(null != thoughtsUrl)) ? SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7749)) : ((!IsSourceBookmarklet) ? ("<a target=\"_parent\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(thoughtsUrl.AbsoluteUri)) + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7749)) + "</a>") : ("<a href='" + HttpEncodingUtility.UrlPathEncode(thoughtsUrl.AbsoluteUri) + "'onclick='javascript:window.open(this.href); return false;'>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7749)) + "</a>")));
		builder.Append("<div style=\"padding-left:5px;padding-right:5px\">");
		builder.Append(string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7635)), new object[1] { text }));
		if (!SocialUIHelper.IsExternalSite(Page))
		{
			builder.Append("<div style=\"padding-top:12px;\">");
			builder.Append(SocialUIHelper.GetBookmarkletLink(StringResourceManager.GetString((LocStringId)7581)));
			builder.Append("</div>");
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			builder.Append("<div style=\"padding-top:12px;\">");
			builder.Append(SocialUIHelper.BuildOnlineHelpLink());
			builder.Append("</div>");
		}
		builder.Append("</div>");
	}

	private void RenderPagingInfo(StringBuilder builder, int iPage, bool hasNextPage)
	{
		string text = bool.FalseString.ToLowerInvariant();
		if (hasNextPage)
		{
			text = bool.TrueString.ToLowerInvariant();
		}
		builder.Append("\r\n            <input type=\"hidden\" \r\n                   id = \"" + PagingInfoCurrentPageId + "\"\r\n                   value = \"" + iPage.ToString(CultureInfo.InvariantCulture.NumberFormat) + "\" />\r\n            <input type=\"hidden\" \r\n                   id = \"" + PagingInfoHasNextId + "\"\r\n                   value = \"" + text + "\" />\r\n            ");
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SocialCommentControl.RaiseCallbackEvent");
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			RenderResultData(stringBuilder, eventArgument);
			m_callbackResult = stringBuilder.ToString();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		return m_callbackResult;
	}
}
