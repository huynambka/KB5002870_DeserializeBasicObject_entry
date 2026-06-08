using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PostCacheSubstitutionText : Control
{
	public static readonly bool IsUsedForPostCacheSubstitution = true;

	public static readonly bool IsNotUsedForPostCacheSubstitution;

	private bool isForPostCacheSubstitution;

	private PostCacheSubstitutionTextType textType;

	private PostCacheSubstitutionMarkupType markupType;

	private int maximumLength;

	private string prefixHtml;

	private string suffixHtml;

	private static string UserAgentRobot = "ROBOT";

	protected bool IsForPostCacheSubstitution => isForPostCacheSubstitution;

	public PostCacheSubstitutionTextType TextType
	{
		get
		{
			return textType;
		}
		set
		{
			textType = value;
			if (!isForPostCacheSubstitution)
			{
				ViewState["TextType"] = value;
			}
		}
	}

	public PostCacheSubstitutionMarkupType MarkupType
	{
		get
		{
			return markupType;
		}
		set
		{
			markupType = value;
			if (!isForPostCacheSubstitution)
			{
				ViewState["MarkupType"] = value;
			}
		}
	}

	public int MaximumLength
	{
		get
		{
			return maximumLength;
		}
		set
		{
			maximumLength = value;
			if (!isForPostCacheSubstitution)
			{
				ViewState["MaximumLength"] = value;
			}
		}
	}

	public string PrefixHtml
	{
		get
		{
			return prefixHtml;
		}
		set
		{
			prefixHtml = value;
			if (!isForPostCacheSubstitution)
			{
				ViewState["PrefixHtml"] = value;
			}
		}
	}

	public string SuffixHtml
	{
		get
		{
			return suffixHtml;
		}
		set
		{
			suffixHtml = value;
			if (!isForPostCacheSubstitution)
			{
				ViewState["SuffixHtml"] = value;
			}
		}
	}

	public PostCacheSubstitutionText()
	{
	}

	public PostCacheSubstitutionText(PostCacheSubstitutionText copyFrom, bool isForPostCacheSubstitution)
	{
		if (copyFrom == null)
		{
			throw new ArgumentNullException("copyFrom");
		}
		this.isForPostCacheSubstitution = isForPostCacheSubstitution;
		textType = copyFrom.textType;
		markupType = copyFrom.markupType;
		maximumLength = copyFrom.maximumLength;
		prefixHtml = copyFrom.prefixHtml;
		suffixHtml = copyFrom.suffixHtml;
	}

	protected override void LoadViewState(object savedState)
	{
		base.LoadViewState(savedState);
		object obj = ViewState["TextType"];
		if (obj != null)
		{
			textType = (PostCacheSubstitutionTextType)obj;
		}
		obj = ViewState["MarkupType"];
		if (obj != null)
		{
			markupType = (PostCacheSubstitutionMarkupType)obj;
		}
		obj = ViewState["MaximumLength"];
		if (obj != null)
		{
			maximumLength = (int)obj;
		}
		obj = ViewState["PrefixHtml"];
		if (obj != null)
		{
			prefixHtml = (string)obj;
		}
		obj = ViewState["SuffixHtml"];
		if (obj != null)
		{
			suffixHtml = (string)obj;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		DeltaPage deltaPage = Page as DeltaPage;
		bool flag = false;
		if (deltaPage != null && deltaPage.RenderDelta)
		{
			flag = true;
		}
		if (!IsForPostCacheSubstitution && !base.DesignMode)
		{
			if (flag && MarkupType == PostCacheSubstitutionMarkupType.Script)
			{
				if (deltaPage.PostChildrenRender)
				{
					PostCacheSubstitutionTextHelper postCacheSubstitutionTextHelper = new PostCacheSubstitutionTextHelper(this);
					postCacheSubstitutionTextHelper.RenderAndRegisterSubstitutionCallbackHandler(HttpContext.Current);
				}
				else
				{
					deltaPage.AddScriptSubstitutionControl(this);
				}
				return;
			}
			if (markupType == PostCacheSubstitutionMarkupType.Script)
			{
				output.Write("<script type=\"text/javascript\">\n//<![CDATA[\n");
			}
			PostCacheSubstitutionTextHelper postCacheSubstitutionTextHelper2 = new PostCacheSubstitutionTextHelper(this);
			postCacheSubstitutionTextHelper2.RenderAndRegisterSubstitutionCallbackHandler(HttpContext.Current);
			if (markupType == PostCacheSubstitutionMarkupType.Script)
			{
				output.Write("\n//]]>\n</script>");
			}
			return;
		}
		ULS.SendTraceTag(946173810u, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "PostCacheSubstitutionText::Render() - Was called.");
		string text = null;
		string text2 = "...";
		HttpContext current = HttpContext.Current;
		SPWeb sPWeb = null;
		if (current.Items["cacheWeb"] != null)
		{
			sPWeb = current.Items["cacheWeb"] as SPWeb;
		}
		if (sPWeb == null)
		{
			sPWeb = SPContext.Current.Web;
		}
		switch (TextType)
		{
		case PostCacheSubstitutionTextType.UserName:
		case PostCacheSubstitutionTextType.WelcomeUser:
		{
			string text3 = string.Empty;
			string userAgent = current.Request.UserAgent;
			if (string.IsNullOrEmpty(userAgent) || userAgent.ToUpper(CultureInfo.InvariantCulture).IndexOf(UserAgentRobot) <= -1)
			{
				if (sPWeb != null && sPWeb.CurrentUser != null && !string.IsNullOrEmpty(sPWeb.CurrentUser.Name))
				{
					text3 = sPWeb.CurrentUser.Name;
				}
				if (text3 == string.Empty && current.User != null && current.User.Identity != null && !string.IsNullOrEmpty(current.User.Identity.Name))
				{
					ULS.SendTraceTag(18986192u, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "PostCacheSubstitutionText::Render() SPUser object null or username missing. Using UPN for display name");
					text3 = current.User.Identity.Name;
				}
				ULS.SendTraceTag(18986193u, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "PostCacheSubstitutionText::Render() Username set to '<name>{0}</name>'", text3);
			}
			if (textType == PostCacheSubstitutionTextType.WelcomeUser)
			{
				text = SPResource.GetString("WelcomeUser", text3);
				text2 = SPResource.GetString("WelcomeUserMore");
			}
			else
			{
				text = text3;
			}
			break;
		}
		case PostCacheSubstitutionTextType.UserLoginName:
			if (sPWeb != null && sPWeb.CurrentUser != null && !string.IsNullOrEmpty(sPWeb.CurrentUser.LoginName))
			{
				text = sPWeb.CurrentUser.LoginName;
			}
			if (text == null && current.User != null && current.User.Identity != null && !string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name))
			{
				text = current.User.Identity.Name;
			}
			break;
		case PostCacheSubstitutionTextType.UserEmail:
			if (sPWeb.CurrentUser != null && !string.IsNullOrEmpty(sPWeb.CurrentUser.Email))
			{
				text = sPWeb.CurrentUser.Email;
			}
			break;
		case PostCacheSubstitutionTextType.WebTitle:
			if (sPWeb != null && !string.IsNullOrEmpty(sPWeb.Title))
			{
				text = sPWeb.Title;
			}
			break;
		case PostCacheSubstitutionTextType.UserId:
			if (sPWeb.CurrentUser != null && sPWeb.CurrentUser.ID != 0)
			{
				text = sPWeb.CurrentUser.ID.ToString(CultureInfo.InvariantCulture);
			}
			break;
		}
		if (MaximumLength > 0 && text.Length > MaximumLength)
		{
			text = SPStringUtility.SubstringSurrogateAware(text, 0, MaximumLength) + text2;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (!string.IsNullOrEmpty(PrefixHtml))
			{
				output.Write(PrefixHtml);
			}
			output.Write(SPHttpUtility.HtmlEncode(text));
			if (!string.IsNullOrEmpty(SuffixHtml))
			{
				output.Write(SuffixHtml);
			}
		}
	}
}
