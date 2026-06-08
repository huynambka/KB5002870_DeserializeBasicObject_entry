using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021E0 RID: 8672
	internal class AttributeCollection
	{
		// Token: 0x17006527 RID: 25895
		// (get) Token: 0x06015490 RID: 87184 RVA: 0x00833254 File Offset: 0x00831454
		public bool IsCommited
		{
			get
			{
				return this.m_Commited;
			}
		}

		// Token: 0x17006528 RID: 25896
		// (get) Token: 0x06015491 RID: 87185 RVA: 0x0083325C File Offset: 0x0083145C
		// (set) Token: 0x06015492 RID: 87186 RVA: 0x0083326E File Offset: 0x0083146E
		public ThemingAnnotations.RecolorImageAttribute RecolorImageAttribute
		{
			get
			{
				if (!this.m_Commited)
				{
					return null;
				}
				return this.m_RIA;
			}
			set
			{
				this.m_RIA = value;
			}
		}

		// Token: 0x17006529 RID: 25897
		// (get) Token: 0x06015493 RID: 87187 RVA: 0x00833277 File Offset: 0x00831477
		// (set) Token: 0x06015494 RID: 87188 RVA: 0x00833289 File Offset: 0x00831489
		public ThemingAnnotations.ReplaceColorAttribute ReplaceColorAttribute
		{
			get
			{
				if (!this.m_Commited)
				{
					return null;
				}
				return this.m_RCA;
			}
			set
			{
				this.m_RCA = value;
			}
		}

		// Token: 0x1700652A RID: 25898
		// (get) Token: 0x06015495 RID: 87189 RVA: 0x00833292 File Offset: 0x00831492
		// (set) Token: 0x06015496 RID: 87190 RVA: 0x008332A4 File Offset: 0x008314A4
		public ThemingAnnotations.ReplaceTwoColorsAttribute ReplaceTwoColorsAttribute
		{
			get
			{
				if (!this.m_Commited)
				{
					return null;
				}
				return this.m_RTCA;
			}
			set
			{
				this.m_RTCA = value;
			}
		}

		// Token: 0x1700652B RID: 25899
		// (get) Token: 0x06015497 RID: 87191 RVA: 0x008332AD File Offset: 0x008314AD
		// (set) Token: 0x06015498 RID: 87192 RVA: 0x008332BF File Offset: 0x008314BF
		public ThemingAnnotations.ReplaceFontAttribute ReplaceFontAttribute
		{
			get
			{
				if (!this.m_Commited)
				{
					return null;
				}
				return this.m_RFA;
			}
			set
			{
				this.m_RFA = value;
			}
		}

		// Token: 0x1700652C RID: 25900
		// (get) Token: 0x06015499 RID: 87193 RVA: 0x008332C8 File Offset: 0x008314C8
		// (set) Token: 0x0601549A RID: 87194 RVA: 0x008332DA File Offset: 0x008314DA
		public ThemingAnnotations.ReplaceBGImageAttribute ReplaceBGImageAttribute
		{
			get
			{
				if (!this.m_Commited)
				{
					return null;
				}
				return this.m_RBGIA;
			}
			set
			{
				this.m_RBGIA = value;
			}
		}

		// Token: 0x1700652D RID: 25901
		// (get) Token: 0x0601549B RID: 87195 RVA: 0x008332E3 File Offset: 0x008314E3
		// (set) Token: 0x0601549C RID: 87196 RVA: 0x008332F5 File Offset: 0x008314F5
		public bool ColorNameAttribute
		{
			get
			{
				return this.m_Commited && this.m_CNA;
			}
			set
			{
				this.m_CNA = value;
			}
		}

		// Token: 0x0601549D RID: 87197 RVA: 0x008332FE File Offset: 0x008314FE
		public void Clear()
		{
			this.m_RIA = null;
			this.m_RCA = null;
			this.m_RTCA = null;
			this.m_RFA = null;
			this.m_RBGIA = null;
			this.m_CNA = false;
			this.m_Commited = false;
		}

		// Token: 0x0601549E RID: 87198 RVA: 0x00833331 File Offset: 0x00831531
		public void Commit()
		{
			this.m_Commited = true;
		}

		// Token: 0x0400DD23 RID: 56611
		private bool m_Commited;

		// Token: 0x0400DD24 RID: 56612
		private ThemingAnnotations.RecolorImageAttribute m_RIA;

		// Token: 0x0400DD25 RID: 56613
		private ThemingAnnotations.ReplaceColorAttribute m_RCA;

		// Token: 0x0400DD26 RID: 56614
		private ThemingAnnotations.ReplaceTwoColorsAttribute m_RTCA;

		// Token: 0x0400DD27 RID: 56615
		private ThemingAnnotations.ReplaceFontAttribute m_RFA;

		// Token: 0x0400DD28 RID: 56616
		private ThemingAnnotations.ReplaceBGImageAttribute m_RBGIA;

		// Token: 0x0400DD29 RID: 56617
		private bool m_CNA;
	}
}
