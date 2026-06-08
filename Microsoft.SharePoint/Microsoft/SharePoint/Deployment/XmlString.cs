using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018B8 RID: 6328
	internal class XmlString
	{
		// Token: 0x0601001C RID: 65564 RVA: 0x00650652 File Offset: 0x0064E852
		private XmlString()
		{
		}

		// Token: 0x0601001D RID: 65565 RVA: 0x0065065A File Offset: 0x0064E85A
		public XmlString(string innerString, XmlStringType type)
		{
			this.m_innerString = innerString;
			this.m_type = type;
		}

		// Token: 0x17004E75 RID: 20085
		// (get) Token: 0x0601001E RID: 65566 RVA: 0x00650670 File Offset: 0x0064E870
		public string InnerString
		{
			get
			{
				return this.m_innerString;
			}
		}

		// Token: 0x17004E76 RID: 20086
		// (get) Token: 0x0601001F RID: 65567 RVA: 0x00650678 File Offset: 0x0064E878
		public XmlStringType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x0400A0E8 RID: 41192
		private string m_innerString;

		// Token: 0x0400A0E9 RID: 41193
		private XmlStringType m_type;
	}
}
