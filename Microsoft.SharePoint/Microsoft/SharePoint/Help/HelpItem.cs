using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AD9 RID: 6873
	internal class HelpItem
	{
		// Token: 0x170053FB RID: 21499
		// (get) Token: 0x06011204 RID: 70148 RVA: 0x006A30C7 File Offset: 0x006A12C7
		// (set) Token: 0x06011205 RID: 70149 RVA: 0x006A30CF File Offset: 0x006A12CF
		public Dictionary<string, int> Children
		{
			get
			{
				return this.m_Children;
			}
			set
			{
				this.m_Children = value;
			}
		}

		// Token: 0x170053FC RID: 21500
		// (get) Token: 0x06011206 RID: 70150 RVA: 0x006A30D8 File Offset: 0x006A12D8
		// (set) Token: 0x06011207 RID: 70151 RVA: 0x006A30E0 File Offset: 0x006A12E0
		public List<string> SeeAlso
		{
			get
			{
				return this.m_SeeAlso;
			}
			set
			{
				this.m_SeeAlso = value;
			}
		}

		// Token: 0x170053FD RID: 21501
		// (get) Token: 0x06011208 RID: 70152 RVA: 0x006A30E9 File Offset: 0x006A12E9
		// (set) Token: 0x06011209 RID: 70153 RVA: 0x006A30F1 File Offset: 0x006A12F1
		public XmlDocument MetadataDoc
		{
			get
			{
				return this.m_MetadataDoc;
			}
			set
			{
				this.m_MetadataDoc = value;
			}
		}

		// Token: 0x170053FE RID: 21502
		// (get) Token: 0x0601120A RID: 70154 RVA: 0x006A30FA File Offset: 0x006A12FA
		// (set) Token: 0x0601120B RID: 70155 RVA: 0x006A3102 File Offset: 0x006A1302
		public string ContextKey
		{
			get
			{
				return this.m_ContextKey;
			}
			set
			{
				this.m_ContextKey = value;
			}
		}

		// Token: 0x0601120C RID: 70156 RVA: 0x006A310B File Offset: 0x006A130B
		public HelpItem()
		{
			this.m_Children = new Dictionary<string, int>();
			this.m_SeeAlso = new List<string>();
			this.m_ContextKey = "";
		}

		// Token: 0x0400B554 RID: 46420
		private Dictionary<string, int> m_Children;

		// Token: 0x0400B555 RID: 46421
		private List<string> m_SeeAlso;

		// Token: 0x0400B556 RID: 46422
		private XmlDocument m_MetadataDoc;

		// Token: 0x0400B557 RID: 46423
		private string m_ContextKey;
	}
}
