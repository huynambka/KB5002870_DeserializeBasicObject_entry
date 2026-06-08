using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022F7 RID: 8951
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class PostCacheSubstitutionText : Control
	{
		// Token: 0x170068DC RID: 26844
		// (get) Token: 0x06015FA8 RID: 90024 RVA: 0x00868521 File Offset: 0x00866721
		protected bool IsForPostCacheSubstitution
		{
			get
			{
				return this.isForPostCacheSubstitution;
			}
		}

		// Token: 0x170068DD RID: 26845
		// (get) Token: 0x06015FA9 RID: 90025 RVA: 0x00868529 File Offset: 0x00866729
		// (set) Token: 0x06015FAA RID: 90026 RVA: 0x00868531 File Offset: 0x00866731
		public PostCacheSubstitutionTextType TextType
		{
			get
			{
				return this.textType;
			}
			set
			{
				this.textType = value;
				if (!this.isForPostCacheSubstitution)
				{
					this.ViewState["TextType"] = value;
				}
			}
		}

		// Token: 0x170068DE RID: 26846
		// (get) Token: 0x06015FAB RID: 90027 RVA: 0x00868558 File Offset: 0x00866758
		// (set) Token: 0x06015FAC RID: 90028 RVA: 0x00868560 File Offset: 0x00866760
		public PostCacheSubstitutionMarkupType MarkupType
		{
			get
			{
				return this.markupType;
			}
			set
			{
				this.markupType = value;
				if (!this.isForPostCacheSubstitution)
				{
					this.ViewState["MarkupType"] = value;
				}
			}
		}

		// Token: 0x170068DF RID: 26847
		// (get) Token: 0x06015FAD RID: 90029 RVA: 0x00868587 File Offset: 0x00866787
		// (set) Token: 0x06015FAE RID: 90030 RVA: 0x0086858F File Offset: 0x0086678F
		public int MaximumLength
		{
			get
			{
				return this.maximumLength;
			}
			set
			{
				this.maximumLength = value;
				if (!this.isForPostCacheSubstitution)
				{
					this.ViewState["MaximumLength"] = value;
				}
			}
		}

		// Token: 0x170068E0 RID: 26848
		// (get) Token: 0x06015FAF RID: 90031 RVA: 0x008685B6 File Offset: 0x008667B6
		// (set) Token: 0x06015FB0 RID: 90032 RVA: 0x008685BE File Offset: 0x008667BE
		public string PrefixHtml
		{
			get
			{
				return this.prefixHtml;
			}
			set
			{
				this.prefixHtml = value;
				if (!this.isForPostCacheSubstitution)
				{
					this.ViewState["PrefixHtml"] = value;
				}
			}
		}

		// Token: 0x170068E1 RID: 26849
		// (get) Token: 0x06015FB1 RID: 90033 RVA: 0x008685E0 File Offset: 0x008667E0
		// (set) Token: 0x06015FB2 RID: 90034 RVA: 0x008685E8 File Offset: 0x008667E8
		public string SuffixHtml
		{
			get
			{
				return this.suffixHtml;
			}
			set
			{
				this.suffixHtml = value;
				if (!this.isForPostCacheSubstitution)
				{
					this.ViewState["SuffixHtml"] = value;
				}
			}
		}

		// Token: 0x06015FB3 RID: 90035 RVA: 0x0086860A File Offset: 0x0086680A
		public PostCacheSubstitutionText()
		{
		}

		// Token: 0x06015FB4 RID: 90036 RVA: 0x00868614 File Offset: 0x00866814
		public PostCacheSubstitutionText(PostCacheSubstitutionText copyFrom, bool isForPostCacheSubstitution)
		{
			if (copyFrom == null)
			{
				throw new ArgumentNullException("copyFrom");
			}
			this.isForPostCacheSubstitution = isForPostCacheSubstitution;
			this.textType = copyFrom.textType;
			this.markupType = copyFrom.markupType;
			this.maximumLength = copyFrom.maximumLength;
			this.prefixHtml = copyFrom.prefixHtml;
			this.suffixHtml = copyFrom.suffixHtml;
		}

		// Token: 0x06015FB5 RID: 90037 RVA: 0x00868678 File Offset: 0x00866878
		protected override void LoadViewState(object savedState)
		{
			base.LoadViewState(savedState);
			object obj = this.ViewState["TextType"];
			if (obj != null)
			{
				this.textType = (PostCacheSubstitutionTextType)obj;
			}
			obj = this.ViewState["MarkupType"];
			if (obj != null)
			{
				this.markupType = (PostCacheSubstitutionMarkupType)obj;
			}
			obj = this.ViewState["MaximumLength"];
			if (obj != null)
			{
				this.maximumLength = (int)obj;
			}
			obj = this.ViewState["PrefixHtml"];
			if (obj != null)
			{
				this.prefixHtml = (string)obj;
			}
			obj = this.ViewState["SuffixHtml"];
			if (obj != null)
			{
				this.suffixHtml = (string)obj;
			}
		}

		// Token: 0x06015FB6 RID: 90038 RVA: 0x0086872C File Offset: 0x0086692C
		protected override void Render(HtmlTextWriter output)
		{
			DeltaPage deltaPage = this.Page as DeltaPage;
			bool flag = false;
			if (deltaPage != null && deltaPage.RenderDelta)
			{
				flag = true;
			}
			if (this.IsForPostCacheSubstitution || base.DesignMode)
			{
				ULS.SendTraceTag(946173810U, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "PostCacheSubstitutionText::Render() - Was called.");
				string text = null;
				string text2 = "...";
				HttpContext httpContext = HttpContext.Current;
				SPWeb spweb = null;
				if (httpContext.Items["cacheWeb"] != null)
				{
					spweb = httpContext.Items["cacheWeb"] as SPWeb;
				}
				if (spweb == null)
				{
					spweb = SPContext.Current.Web;
				}
				switch (this.TextType)
				{
				case PostCacheSubstitutionTextType.UserName:
				case PostCacheSubstitutionTextType.WelcomeUser:
				{
					string text3 = string.Empty;
					string userAgent = httpContext.Request.UserAgent;
					if (string.IsNullOrEmpty(userAgent) || userAgent.ToUpper(CultureInfo.InvariantCulture).IndexOf(PostCacheSubstitutionText.UserAgentRobot) <= -1)
					{
						if (spweb != null && spweb.CurrentUser != null && !string.IsNullOrEmpty(spweb.CurrentUser.Name))
						{
							text3 = spweb.CurrentUser.Name;
						}
						if (text3 == string.Empty && httpContext.User != null && httpContext.User.Identity != null && !string.IsNullOrEmpty(httpContext.User.Identity.Name))
						{
							ULS.SendTraceTag(18986192U, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "PostCacheSubstitutionText::Render() SPUser object null or username missing. Using UPN for display name");
							text3 = httpContext.User.Identity.Name;
						}
						ULS.SendTraceTag(18986193U, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "PostCacheSubstitutionText::Render() Username set to '<name>{0}</name>'", new object[] { text3 });
					}
					if (this.textType == PostCacheSubstitutionTextType.WelcomeUser)
					{
						text = SPResource.GetString("WelcomeUser", new object[] { text3 });
						text2 = SPResource.GetString("WelcomeUserMore", new object[0]);
					}
					else
					{
						text = text3;
					}
					break;
				}
				case PostCacheSubstitutionTextType.UserLoginName:
					if (spweb != null && spweb.CurrentUser != null && !string.IsNullOrEmpty(spweb.CurrentUser.LoginName))
					{
						text = spweb.CurrentUser.LoginName;
					}
					if (text == null && httpContext.User != null && httpContext.User.Identity != null && !string.IsNullOrEmpty(HttpContext.Current.User.Identity.Name))
					{
						text = httpContext.User.Identity.Name;
					}
					break;
				case PostCacheSubstitutionTextType.UserEmail:
					if (spweb.CurrentUser != null && !string.IsNullOrEmpty(spweb.CurrentUser.Email))
					{
						text = spweb.CurrentUser.Email;
					}
					break;
				case PostCacheSubstitutionTextType.WebTitle:
					if (spweb != null && !string.IsNullOrEmpty(spweb.Title))
					{
						text = spweb.Title;
					}
					break;
				case PostCacheSubstitutionTextType.UserId:
					if (spweb.CurrentUser != null && spweb.CurrentUser.ID != 0)
					{
						text = spweb.CurrentUser.ID.ToString(CultureInfo.InvariantCulture);
					}
					break;
				}
				if (this.MaximumLength > 0 && text.Length > this.MaximumLength)
				{
					text = SPStringUtility.SubstringSurrogateAware(text, 0, this.MaximumLength) + text2;
				}
				if (!string.IsNullOrEmpty(text))
				{
					if (!string.IsNullOrEmpty(this.PrefixHtml))
					{
						output.Write(this.PrefixHtml);
					}
					output.Write(SPHttpUtility.HtmlEncode(text));
					if (!string.IsNullOrEmpty(this.SuffixHtml))
					{
						output.Write(this.SuffixHtml);
					}
				}
				return;
			}
			if (!flag || this.MarkupType != PostCacheSubstitutionMarkupType.Script)
			{
				if (this.markupType == PostCacheSubstitutionMarkupType.Script)
				{
					output.Write("<script type=\"text/javascript\">\n//<![CDATA[\n");
				}
				PostCacheSubstitutionTextHelper postCacheSubstitutionTextHelper = new PostCacheSubstitutionTextHelper(this);
				postCacheSubstitutionTextHelper.RenderAndRegisterSubstitutionCallbackHandler(HttpContext.Current);
				if (this.markupType == PostCacheSubstitutionMarkupType.Script)
				{
					output.Write("\n//]]>\n</script>");
				}
				return;
			}
			if (deltaPage.PostChildrenRender)
			{
				PostCacheSubstitutionTextHelper postCacheSubstitutionTextHelper2 = new PostCacheSubstitutionTextHelper(this);
				postCacheSubstitutionTextHelper2.RenderAndRegisterSubstitutionCallbackHandler(HttpContext.Current);
				return;
			}
			deltaPage.AddScriptSubstitutionControl(this);
		}

		// Token: 0x0400E159 RID: 57689
		public static readonly bool IsUsedForPostCacheSubstitution = true;

		// Token: 0x0400E15A RID: 57690
		public static readonly bool IsNotUsedForPostCacheSubstitution;

		// Token: 0x0400E15B RID: 57691
		private bool isForPostCacheSubstitution;

		// Token: 0x0400E15C RID: 57692
		private PostCacheSubstitutionTextType textType;

		// Token: 0x0400E15D RID: 57693
		private PostCacheSubstitutionMarkupType markupType;

		// Token: 0x0400E15E RID: 57694
		private int maximumLength;

		// Token: 0x0400E15F RID: 57695
		private string prefixHtml;

		// Token: 0x0400E160 RID: 57696
		private string suffixHtml;

		// Token: 0x0400E161 RID: 57697
		private static string UserAgentRobot = "ROBOT";
	}
}
