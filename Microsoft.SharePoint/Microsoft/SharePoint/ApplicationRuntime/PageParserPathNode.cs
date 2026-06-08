using System;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC8 RID: 4040
	internal class PageParserPathNode
	{
		// Token: 0x0600A3F3 RID: 41971 RVA: 0x004231D6 File Offset: 0x004213D6
		internal PageParserPathNode(string virtualPath, string physicalPath, CompilationMode compilationMode, bool allowServerSideScript, bool allowUnsafeControls, bool includeSubFolders, bool includeSubFoldersAttributeSet)
		{
			this.m_virtualPath = virtualPath;
			this.m_physicalPath = physicalPath;
			this.m_compilationMode = compilationMode;
			this.m_allowServerSideScript = allowServerSideScript;
			this.m_allowUnsafeControls = allowUnsafeControls;
			this.m_includeSubFolders = includeSubFolders;
			this.m_includeSubFoldersAttributeSet = includeSubFoldersAttributeSet;
		}

		// Token: 0x170031FC RID: 12796
		// (get) Token: 0x0600A3F4 RID: 41972 RVA: 0x00423213 File Offset: 0x00421413
		internal string VirtualPath
		{
			get
			{
				return this.m_virtualPath;
			}
		}

		// Token: 0x170031FD RID: 12797
		// (get) Token: 0x0600A3F5 RID: 41973 RVA: 0x0042321B File Offset: 0x0042141B
		internal string PhysicalPath
		{
			get
			{
				return this.m_physicalPath;
			}
		}

		// Token: 0x170031FE RID: 12798
		// (get) Token: 0x0600A3F6 RID: 41974 RVA: 0x00423223 File Offset: 0x00421423
		internal CompilationMode CompilationMode
		{
			get
			{
				return this.m_compilationMode;
			}
		}

		// Token: 0x170031FF RID: 12799
		// (get) Token: 0x0600A3F7 RID: 41975 RVA: 0x0042322B File Offset: 0x0042142B
		internal bool AllowServerSideScript
		{
			get
			{
				return this.m_allowServerSideScript;
			}
		}

		// Token: 0x17003200 RID: 12800
		// (get) Token: 0x0600A3F8 RID: 41976 RVA: 0x00423233 File Offset: 0x00421433
		internal bool AllowUnsafeControls
		{
			get
			{
				return this.m_allowUnsafeControls;
			}
		}

		// Token: 0x17003201 RID: 12801
		// (get) Token: 0x0600A3F9 RID: 41977 RVA: 0x0042323B File Offset: 0x0042143B
		internal bool IncludeSubFolders
		{
			get
			{
				return this.m_includeSubFolders;
			}
		}

		// Token: 0x17003202 RID: 12802
		// (get) Token: 0x0600A3FA RID: 41978 RVA: 0x00423243 File Offset: 0x00421443
		internal bool IncludeSubFoldersAttributeSet
		{
			get
			{
				return this.m_includeSubFoldersAttributeSet;
			}
		}

		// Token: 0x04005E27 RID: 24103
		internal const string TagName = "PageParserPath";

		// Token: 0x04005E28 RID: 24104
		internal const string VirtualPathAttributeName = "VirtualPath";

		// Token: 0x04005E29 RID: 24105
		internal const string PhysicalPathAttributeName = "PhysicalPath";

		// Token: 0x04005E2A RID: 24106
		internal const string CompilationModeAttributeName = "CompilationMode";

		// Token: 0x04005E2B RID: 24107
		internal const string AllowServerSideScriptAttributeName = "AllowServerSideScript";

		// Token: 0x04005E2C RID: 24108
		internal const string AllowUnsafeControlsAttributeName = "AllowUnsafeControls";

		// Token: 0x04005E2D RID: 24109
		internal const string IncludeSubFoldersAttributeName = "IncludeSubFolders";

		// Token: 0x04005E2E RID: 24110
		private string m_virtualPath;

		// Token: 0x04005E2F RID: 24111
		private string m_physicalPath;

		// Token: 0x04005E30 RID: 24112
		private bool m_includeSubFoldersAttributeSet;

		// Token: 0x04005E31 RID: 24113
		private bool m_includeSubFolders;

		// Token: 0x04005E32 RID: 24114
		private CompilationMode m_compilationMode;

		// Token: 0x04005E33 RID: 24115
		private bool m_allowServerSideScript;

		// Token: 0x04005E34 RID: 24116
		private bool m_allowUnsafeControls;
	}
}
