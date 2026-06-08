using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002239 RID: 8761
	[ToolboxData("<{0}:FormDigest runat=\"server\" />")]
	[NonVisualControl]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FormDigest : SPControl
	{
		// Token: 0x060157CC RID: 88012 RVA: 0x0084191C File Offset: 0x0083FB1C
		internal FormDigest(FormDigest copyFrom, bool isForPostCacheSubstitution)
		{
			if (copyFrom == null)
			{
				throw new ArgumentNullException("copyFrom");
			}
			this.isForPostCacheSubstitution = isForPostCacheSubstitution;
			this.m_fRegistered = copyFrom.m_fRegistered;
			this.m_forceRender = copyFrom.m_forceRender;
			this.ForceRender = copyFrom.ForceRender;
		}

		// Token: 0x060157CD RID: 88013 RVA: 0x00841973 File Offset: 0x0083FB73
		public FormDigest()
		{
		}

		// Token: 0x060157CE RID: 88014 RVA: 0x00841986 File Offset: 0x0083FB86
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page.Items[typeof(FormDigest)] == null)
			{
				this.Page.Items[typeof(FormDigest)] = this;
			}
		}

		// Token: 0x060157CF RID: 88015 RVA: 0x008419C6 File Offset: 0x0083FBC6
		internal static FormDigest GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(FormDigest)] as FormDigest;
		}

		// Token: 0x060157D0 RID: 88016 RVA: 0x008419E7 File Offset: 0x0083FBE7
		public static void RegisterDigestUpdateClientScriptBlockIfNeeded(Page page)
		{
			FormDigest.RegisterDigestUpdateClientScriptBlockIfNeeded(null, page);
		}

		// Token: 0x060157D1 RID: 88017 RVA: 0x008419F0 File Offset: 0x0083FBF0
		public static void RegisterDigestUpdateClientScriptBlockIfNeeded(Control ctrl, Page page)
		{
			if (!SPContext.Current.Site.WebApplication.FormDigestSettings.Enabled)
			{
				return;
			}
			double num = SPContext.Current.Site.WebApplication.FormDigestSettings.Timeout.TotalMilliseconds;
			if (num > 2147483647.0)
			{
				num = 2147483647.0;
			}
			int num2 = Convert.ToInt32(num * 0.8);
			if (!SPPageContentManager.IsOnSubmitStatementRegistered(page, typeof(FormDigest), "SPFormDigestUpdaterSubmitHandler"))
			{
				SPPageContentManager.RegisterOnSubmitStatement(page, typeof(FormDigest), "SPFormDigestUpdaterSubmitHandler", string.Concat(new string[]
				{
					"UpdateFormDigest('",
					SPEncode.ScriptEncode(SPContext.Current.Web.ServerRelativeUrl),
					"', ",
					num2.ToString(CultureInfo.InvariantCulture),
					");"
				}));
				ScriptLink.Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15, false);
				SPPageContentManager.RegisterStartupScript(page, typeof(FormDigest), "FormDigestRefreshInterval", "var _spFormDigestRefreshInterval = " + num2.ToString(CultureInfo.InvariantCulture) + ";");
			}
		}

		// Token: 0x060157D2 RID: 88018 RVA: 0x00841B24 File Offset: 0x0083FD24
		internal static void DisableOutputCachingForRequest(HttpContext context)
		{
			context.Items["DontMarkForCache"] = "true";
			SPContext.Current.UseDefaultCachePolicy = true;
			if (context.Items.Contains("CacheDetails"))
			{
				context.Items.Remove("CacheDetails");
			}
		}

		// Token: 0x060157D3 RID: 88019 RVA: 0x00841B74 File Offset: 0x0083FD74
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page.Form != null)
			{
				if (this.Page.Items["FormDigestRegistered"] == null)
				{
					SPPageContentManager.RegisterHiddenField(this.Page, "__REQUESTDIGEST", this.mayBeStoredInOutputCache ? string.Empty : this.DigestValue);
					FormDigest.RegisterDigestUpdateClientScriptBlockIfNeeded(this, this.Page);
					this.Page.Items["FormDigestRegistered"] = true;
				}
				this.m_fRegistered = true;
			}
		}

		// Token: 0x17006612 RID: 26130
		// (get) Token: 0x060157D4 RID: 88020 RVA: 0x00841BFF File Offset: 0x0083FDFF
		// (set) Token: 0x060157D5 RID: 88021 RVA: 0x00841C07 File Offset: 0x0083FE07
		public bool ForceRender
		{
			get
			{
				return this.m_forceRender;
			}
			set
			{
				this.m_forceRender = value;
			}
		}

		// Token: 0x060157D6 RID: 88022 RVA: 0x00841C10 File Offset: 0x0083FE10
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.mayBeStoredInOutputCache && !this.isForPostCacheSubstitution)
			{
				FormDigestPostCacheSubstitution formDigestPostCacheSubstitution = new FormDigestPostCacheSubstitution(this);
				formDigestPostCacheSubstitution.RenderAndRegisterSubstitutionCallbackHandler(this.Context);
				return;
			}
			using (SPControl.NewSPMonitoredScope("FormDigest Control Render"))
			{
				if (this.Context != null)
				{
					if (!this.m_fRegistered || this.ForceRender)
					{
						if (!this.ForceRender)
						{
							SPPageContentManager.RegisterHiddenField(this.Page, "__REQUESTDIGEST", this.mayBeStoredInOutputCache ? string.Empty : this.DigestValue);
						}
						else
						{
							output.Write("<input type=\"hidden\" name=\"");
							output.Write(SPHttpUtility.NoEncode("__REQUESTDIGEST"));
							output.Write("\" value=\"");
							output.Write(this.mayBeStoredInOutputCache ? string.Empty : this.DigestValue);
							output.Write("\" />");
						}
					}
					if (this.mayBeStoredInOutputCache)
					{
						this.m_digestValue = null;
						output.Write(string.Concat(new string[]
						{
							"<script type=\"text/javascript\">//<![CDATA[\r\n        var formDigestElement = document.getElementsByName('",
							SPHttpUtility.NoEncode("__REQUESTDIGEST"),
							"')[0];\r\n        if (!((formDigestElement == null) || (formDigestElement.tagName.toLowerCase() != 'input') || (formDigestElement.type.toLowerCase() != 'hidden') ||\r\n            (formDigestElement.value == null) || (formDigestElement.value.length <= 0)))\r\n        {\r\n            formDigestElement.value = '",
							this.DigestValue,
							"';",
							(SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.UIVersion <= 4) ? "g_updateFormDigestPageLoaded" : "_spPageContextInfo.updateFormDigestPageLoaded",
							" = new Date();\r\n        }\r\n        //]]>\r\n        </script>"
						}));
					}
				}
			}
		}

		// Token: 0x17006613 RID: 26131
		// (get) Token: 0x060157D7 RID: 88023 RVA: 0x00841D9C File Offset: 0x0083FF9C
		internal static bool MayBeStoredInOutputCache
		{
			get
			{
				bool flag = SPContext.Current != null && !SPContext.Current.UseDefaultCachePolicy;
				if (flag)
				{
					ULS.SendTraceTag(3691597U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "The FormDigest may be stored in the output cache.");
					if (SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.ItemId != 0 && SPContext.Current.FileLevel != SPFileLevel.Published)
					{
						if (SPContext.Current.FileLevel == SPFileLevel.Checkout)
						{
							ULS.SendTraceTag(3691598U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "The current item is checked out and form digest will not be stored in the output cache.");
							flag = false;
						}
						else if (SPContext.Current.ContextPageInfo.BasePermissions != null && (SPContext.Current.ContextPageInfo.BasePermissions.Value & SPBasePermissions.EditListItems) != SPBasePermissions.EmptyMask)
						{
							ULS.SendTraceTag(3691599U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "The current user could edit the item and form digest will not be stored in the output cache.");
							flag = false;
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x17006614 RID: 26132
		// (get) Token: 0x060157D8 RID: 88024 RVA: 0x00841E88 File Offset: 0x00840088
		public string DigestValue
		{
			get
			{
				if (this.m_digestValue == null)
				{
					if (this.Context == null)
					{
						return string.Empty;
					}
					SPWeb spweb = null;
					try
					{
						spweb = SPControl.GetContextWeb(this.Context);
					}
					catch
					{
					}
					this.m_digestValue = this.RenderCore(spweb);
				}
				return this.m_digestValue;
			}
		}

		// Token: 0x060157D9 RID: 88025 RVA: 0x00841EE4 File Offset: 0x008400E4
		private string RenderCore(SPWeb web)
		{
			SPRequest sprequest = null;
			bool flag = web == null;
			string stringResult;
			try
			{
				sprequest = ((web == null) ? SPFarm.Request : web.Request);
				SPStringCallback spstringCallback = new SPStringCallback();
				sprequest.RenderFormDigest(base.PageUri.ToString(), spstringCallback);
				stringResult = spstringCallback.StringResult;
			}
			finally
			{
				if (flag && sprequest != null)
				{
					sprequest.Dispose();
				}
			}
			return stringResult;
		}

		// Token: 0x0400DE71 RID: 56945
		internal const string UpdateDigestOnLoadKey = "_UpdateDigestOnLoadKey";

		// Token: 0x0400DE72 RID: 56946
		private bool m_fRegistered;

		// Token: 0x0400DE73 RID: 56947
		private bool m_forceRender;

		// Token: 0x0400DE74 RID: 56948
		private bool isForPostCacheSubstitution;

		// Token: 0x0400DE75 RID: 56949
		private bool mayBeStoredInOutputCache = FormDigest.MayBeStoredInOutputCache;

		// Token: 0x0400DE76 RID: 56950
		private string m_digestValue;
	}
}
