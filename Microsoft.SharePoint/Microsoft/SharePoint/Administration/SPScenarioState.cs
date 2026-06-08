using System;
using System.Globalization;
using System.Reflection;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009B2 RID: 2482
	[Serializable]
	internal sealed class SPScenarioState
	{
		// Token: 0x17001D27 RID: 7463
		// (get) Token: 0x0600668D RID: 26253 RVA: 0x00304A28 File Offset: 0x00302C28
		internal string SectionTitle
		{
			get
			{
				return this.m_SectionTitle;
			}
		}

		// Token: 0x17001D28 RID: 7464
		// (get) Token: 0x0600668E RID: 26254 RVA: 0x00304A30 File Offset: 0x00302C30
		internal bool IsEndState
		{
			get
			{
				return this.StateType == SPScenarioStateType.End;
			}
		}

		// Token: 0x17001D29 RID: 7465
		// (get) Token: 0x0600668F RID: 26255 RVA: 0x00304A3E File Offset: 0x00302C3E
		internal bool Visited
		{
			get
			{
				return this.CurrentPage != null;
			}
		}

		// Token: 0x17001D2A RID: 7466
		// (get) Token: 0x06006690 RID: 26256 RVA: 0x00304A4C File Offset: 0x00302C4C
		private string NextPageUrl
		{
			get
			{
				return this.m_NextPageUrl;
			}
		}

		// Token: 0x17001D2B RID: 7467
		// (get) Token: 0x06006691 RID: 26257 RVA: 0x00304A54 File Offset: 0x00302C54
		private string NextPageCallback
		{
			get
			{
				return this.m_NextPageCallback;
			}
		}

		// Token: 0x17001D2C RID: 7468
		// (get) Token: 0x06006692 RID: 26258 RVA: 0x00304A5C File Offset: 0x00302C5C
		private string CurrentPageUrl
		{
			get
			{
				return this.m_CurrentPageUrl;
			}
		}

		// Token: 0x17001D2D RID: 7469
		// (get) Token: 0x06006693 RID: 26259 RVA: 0x00304A64 File Offset: 0x00302C64
		private string CancelPageUrl
		{
			get
			{
				return this.m_CancelPageUrl;
			}
		}

		// Token: 0x17001D2E RID: 7470
		// (get) Token: 0x06006694 RID: 26260 RVA: 0x00304A6C File Offset: 0x00302C6C
		private string CompletionPageUrl
		{
			get
			{
				return this.m_CompletionPageUrl;
			}
		}

		// Token: 0x17001D2F RID: 7471
		// (get) Token: 0x06006695 RID: 26261 RVA: 0x00304A74 File Offset: 0x00302C74
		private SPScenarioStateType StateType
		{
			get
			{
				return this.m_StateType;
			}
		}

		// Token: 0x17001D30 RID: 7472
		// (get) Token: 0x06006696 RID: 26262 RVA: 0x00304A7C File Offset: 0x00302C7C
		// (set) Token: 0x06006697 RID: 26263 RVA: 0x00304A84 File Offset: 0x00302C84
		internal Page CurrentPage
		{
			get
			{
				return this.m_Page;
			}
			set
			{
				this.m_Page = value;
			}
		}

		// Token: 0x17001D31 RID: 7473
		// (get) Token: 0x06006698 RID: 26264 RVA: 0x00304A8D File Offset: 0x00302C8D
		private SPScenarioContext Context
		{
			get
			{
				return this.m_ScenarioContext;
			}
		}

		// Token: 0x06006699 RID: 26265 RVA: 0x00304A98 File Offset: 0x00302C98
		internal SPScenarioState(SPScenarioContext context, string sectionTitle, string currentPageUrl, string nextPageUrl, string nextPageCallback, string cancelPageUrl, string completionPageUrl, SPScenarioStateType stateType)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (string.IsNullOrEmpty(sectionTitle))
			{
				throw new ArgumentNullException("sectionTitle");
			}
			if (string.IsNullOrEmpty(currentPageUrl))
			{
				throw new ArgumentNullException("currentPageUrl");
			}
			if (string.IsNullOrEmpty(cancelPageUrl))
			{
				throw new ArgumentNullException("cancelPageUrl");
			}
			if (string.IsNullOrEmpty(nextPageUrl) && string.IsNullOrEmpty(nextPageCallback) && string.IsNullOrEmpty(completionPageUrl))
			{
				throw new ArgumentException();
			}
			if (string.IsNullOrEmpty(nextPageUrl) && string.IsNullOrEmpty(nextPageCallback) && !string.IsNullOrEmpty(completionPageUrl) && stateType != SPScenarioStateType.End)
			{
				throw new ArgumentException("stateType");
			}
			this.m_ScenarioContext = context;
			this.m_SectionTitle = sectionTitle;
			this.m_CurrentPageUrl = SPScenarioState.GetNormalizedUrlValue(currentPageUrl);
			this.m_CancelPageUrl = SPScenarioState.GetNormalizedUrlValue(cancelPageUrl);
			this.m_CompletionPageUrl = SPScenarioState.GetNormalizedUrlValue(completionPageUrl);
			this.m_NextPageUrl = SPScenarioState.GetNormalizedUrlValue(nextPageUrl);
			this.m_NextPageCallback = nextPageCallback;
			this.m_StateType = stateType;
		}

		// Token: 0x0600669A RID: 26266 RVA: 0x00304B90 File Offset: 0x00302D90
		internal static string GetNormalizedUrlValue(string pageUrl)
		{
			string text = pageUrl;
			if (!string.IsNullOrEmpty(text))
			{
				text = HttpUtility.UrlDecode(text);
				text = text.ToLowerInvariant();
			}
			return text;
		}

		// Token: 0x0600669B RID: 26267 RVA: 0x00304BB8 File Offset: 0x00302DB8
		internal bool IsValid(Page page)
		{
			string normalizedUrlValue = SPScenarioState.GetNormalizedUrlValue(page.Request.Url.LocalPath.Trim(new char[] { '/' }));
			string text = this.CurrentPageUrl.Trim(new char[] { '/' });
			if (!normalizedUrlValue.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1920625763U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The current state '{0}' doesn't match the Page '{1}'", new object[] { text, normalizedUrlValue });
				return false;
			}
			this.CurrentPage = page;
			return true;
		}

		// Token: 0x0600669C RID: 26268 RVA: 0x00304C44 File Offset: 0x00302E44
		internal string ChangeState(bool redirect, bool cancel)
		{
			string text = string.Empty;
			bool flag = false;
			if (cancel)
			{
				text = this.CancelPageUrl;
				this.Context.TearDownSessionContext(this.CurrentPage);
			}
			else if (this.StateType == SPScenarioStateType.End)
			{
				text = this.CompletionPageUrl;
				this.Context.TearDownSessionContext(this.CurrentPage);
			}
			else
			{
				text = this.EvaluateNextPageUrl();
				flag = true;
				this.Context.ChangeState(text);
			}
			string text2 = "scenarioId=" + SPHttpUtility.UrlKeyValueEncode(this.Context.ScenarioId);
			string text3;
			SPUtility.DetermineRedirectUrl(text, SPRedirectFlags.UseSource, HttpContext.Current, flag ? text2 : null, out text3);
			if (redirect)
			{
				SPUtility.Redirect(text, SPRedirectFlags.UseSource, HttpContext.Current, flag ? text2 : null);
			}
			return text3;
		}

		// Token: 0x0600669D RID: 26269 RVA: 0x00304CFC File Offset: 0x00302EFC
		private string EvaluateNextPageUrl()
		{
			string text = string.Empty;
			Type baseType = this.CurrentPage.GetType().BaseType;
			if (!string.IsNullOrEmpty(this.NextPageCallback))
			{
				try
				{
					text = (string)baseType.InvokeMember(this.NextPageCallback, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, this.CurrentPage, null, CultureInfo.CurrentCulture);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1920625771U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Callback to method '{0}' on page '{1}' failed with exception '{2}'.", new object[]
					{
						this.NextPageCallback,
						baseType.ToString(),
						ex.ToString()
					});
					if (string.IsNullOrEmpty(this.NextPageUrl))
					{
						throw;
					}
					ULS.SendTraceTag(1920625772U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The scenario will fallback to NextPageUrl '{0}' specified in xml file.", new object[] { this.NextPageUrl });
					text = this.NextPageUrl;
				}
			}
			if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(this.NextPageUrl))
			{
				text = this.NextPageUrl;
			}
			return SPScenarioState.GetNormalizedUrlValue(text);
		}

		// Token: 0x04003D36 RID: 15670
		private SPScenarioContext m_ScenarioContext;

		// Token: 0x04003D37 RID: 15671
		private SPScenarioStateType m_StateType;

		// Token: 0x04003D38 RID: 15672
		private string m_SectionTitle;

		// Token: 0x04003D39 RID: 15673
		private string m_CurrentPageUrl;

		// Token: 0x04003D3A RID: 15674
		private string m_NextPageUrl;

		// Token: 0x04003D3B RID: 15675
		private string m_NextPageCallback;

		// Token: 0x04003D3C RID: 15676
		private string m_CancelPageUrl;

		// Token: 0x04003D3D RID: 15677
		private string m_CompletionPageUrl;

		// Token: 0x04003D3E RID: 15678
		[NonSerialized]
		private Page m_Page;
	}
}
