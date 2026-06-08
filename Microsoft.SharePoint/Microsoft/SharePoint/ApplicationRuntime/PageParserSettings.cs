using System;
using System.Text;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC3 RID: 4035
	internal class PageParserSettings
	{
		// Token: 0x0600A3C0 RID: 41920 RVA: 0x00421A17 File Offset: 0x0041FC17
		internal PageParserSettings(PageParserPathNode pageParserPathNode)
		{
			this.m_compilationMode = pageParserPathNode.CompilationMode;
			this.m_allowServerSideScript = pageParserPathNode.AllowServerSideScript;
			this.m_allowUnsafeControls = pageParserPathNode.AllowUnsafeControls;
		}

		// Token: 0x0600A3C1 RID: 41921 RVA: 0x00421A43 File Offset: 0x0041FC43
		internal PageParserSettings(CompilationMode compilationmode, bool allowServerSideScript, bool allowUnsafeControls)
		{
			this.m_compilationMode = compilationmode;
			this.m_allowServerSideScript = allowServerSideScript;
			this.m_allowUnsafeControls = allowUnsafeControls;
		}

		// Token: 0x170031E6 RID: 12774
		// (get) Token: 0x0600A3C2 RID: 41922 RVA: 0x00421A60 File Offset: 0x0041FC60
		internal CompilationMode CompilationMode
		{
			get
			{
				return this.m_compilationMode;
			}
		}

		// Token: 0x170031E7 RID: 12775
		// (get) Token: 0x0600A3C3 RID: 41923 RVA: 0x00421A68 File Offset: 0x0041FC68
		internal bool AllowServerSideScript
		{
			get
			{
				return this.m_allowServerSideScript;
			}
		}

		// Token: 0x170031E8 RID: 12776
		// (get) Token: 0x0600A3C4 RID: 41924 RVA: 0x00421A70 File Offset: 0x0041FC70
		internal bool AllowUnsafeControls
		{
			get
			{
				return this.m_allowUnsafeControls;
			}
		}

		// Token: 0x170031E9 RID: 12777
		// (get) Token: 0x0600A3C5 RID: 41925 RVA: 0x00421A78 File Offset: 0x0041FC78
		internal string SettingsHash
		{
			get
			{
				if (this.m_settingsHash == null)
				{
					StringBuilder stringBuilder = new StringBuilder(20);
					stringBuilder.Append("c");
					stringBuilder.Append(this.CompilationMode.ToString());
					stringBuilder.Append("s");
					stringBuilder.Append(this.AllowServerSideScript ? "1" : "0");
					stringBuilder.Append("u");
					stringBuilder.Append(this.AllowUnsafeControls ? "1" : "0");
					this.m_settingsHash = stringBuilder.ToString();
				}
				return this.m_settingsHash;
			}
		}

		// Token: 0x170031EA RID: 12778
		// (get) Token: 0x0600A3C6 RID: 41926 RVA: 0x00421B1B File Offset: 0x0041FD1B
		internal static PageParserSettings GhostedPageDefaultSettings
		{
			get
			{
				if (PageParserSettings.s_ghostedPageDefaultSettings == null)
				{
					PageParserSettings.s_ghostedPageDefaultSettings = new PageParserSettings(CompilationMode.Always, true, true);
				}
				return PageParserSettings.s_ghostedPageDefaultSettings;
			}
		}

		// Token: 0x170031EB RID: 12779
		// (get) Token: 0x0600A3C7 RID: 41927 RVA: 0x00421B36 File Offset: 0x0041FD36
		internal static PageParserSettings GhostedPageSafeSettings
		{
			get
			{
				if (PageParserSettings.s_ghostedSafePageDefaultSettings == null)
				{
					PageParserSettings.s_ghostedSafePageDefaultSettings = new PageParserSettings(CompilationMode.Always, false, false);
				}
				return PageParserSettings.s_ghostedSafePageDefaultSettings;
			}
		}

		// Token: 0x170031EC RID: 12780
		// (get) Token: 0x0600A3C8 RID: 41928 RVA: 0x00421B51 File Offset: 0x0041FD51
		internal static PageParserSettings GhostedAppWebPageDefaultSettings
		{
			get
			{
				if (PageParserSettings.s_ghostedAppWebPageDefaultSettings == null)
				{
					PageParserSettings.s_ghostedAppWebPageDefaultSettings = new PageParserSettings(CompilationMode.Always, false, false);
				}
				return PageParserSettings.s_ghostedAppWebPageDefaultSettings;
			}
		}

		// Token: 0x170031ED RID: 12781
		// (get) Token: 0x0600A3C9 RID: 41929 RVA: 0x00421B6C File Offset: 0x0041FD6C
		internal static PageParserSettings DefaultSettings
		{
			get
			{
				if (PageParserSettings.s_defaultSettings == null)
				{
					PageParserSettings.s_defaultSettings = new PageParserSettings(CompilationMode.Never, false, false);
				}
				return PageParserSettings.s_defaultSettings;
			}
		}

		// Token: 0x0600A3CA RID: 41930 RVA: 0x00421B88 File Offset: 0x0041FD88
		internal static PageParserSettings MergeEntries(PageParserSettings entry1, PageParserSettings entry2)
		{
			PageParserSettings pageParserSettings = null;
			if (entry1 != null && entry2 != null && entry1.CompilationMode == entry2.CompilationMode && entry1.AllowServerSideScript == entry2.AllowServerSideScript && entry1.AllowUnsafeControls == entry2.AllowUnsafeControls)
			{
				pageParserSettings = entry1;
			}
			return pageParserSettings;
		}

		// Token: 0x04005E0C RID: 24076
		private CompilationMode m_compilationMode;

		// Token: 0x04005E0D RID: 24077
		private bool m_allowServerSideScript;

		// Token: 0x04005E0E RID: 24078
		private bool m_allowUnsafeControls;

		// Token: 0x04005E0F RID: 24079
		private string m_settingsHash;

		// Token: 0x04005E10 RID: 24080
		private static PageParserSettings s_ghostedPageDefaultSettings;

		// Token: 0x04005E11 RID: 24081
		private static PageParserSettings s_ghostedSafePageDefaultSettings;

		// Token: 0x04005E12 RID: 24082
		private static PageParserSettings s_ghostedAppWebPageDefaultSettings;

		// Token: 0x04005E13 RID: 24083
		private static PageParserSettings s_defaultSettings;
	}
}
