using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200147F RID: 5247
	internal class TemplateInfo
	{
		// Token: 0x170040D1 RID: 16593
		// (get) Token: 0x0600D46B RID: 54379 RVA: 0x00543F0A File Offset: 0x0054210A
		// (set) Token: 0x0600D46C RID: 54380 RVA: 0x00543F12 File Offset: 0x00542112
		public string TemplateId
		{
			get
			{
				return this.m_templateId;
			}
			set
			{
				this.m_templateId = value;
			}
		}

		// Token: 0x170040D2 RID: 16594
		// (get) Token: 0x0600D46D RID: 54381 RVA: 0x00543F1B File Offset: 0x0054211B
		// (set) Token: 0x0600D46E RID: 54382 RVA: 0x00543F23 File Offset: 0x00542123
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				this.m_description = value;
			}
		}

		// Token: 0x170040D3 RID: 16595
		// (get) Token: 0x0600D46F RID: 54383 RVA: 0x00543F2C File Offset: 0x0054212C
		// (set) Token: 0x0600D470 RID: 54384 RVA: 0x00543F34 File Offset: 0x00542134
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x0600D471 RID: 54385 RVA: 0x00543F3D File Offset: 0x0054213D
		public TemplateInfo(string templateId, string templateName, string templateDescription)
		{
			this.m_templateId = templateId;
			this.m_name = templateName;
			this.m_description = templateDescription;
		}

		// Token: 0x04008685 RID: 34437
		private string m_templateId;

		// Token: 0x04008686 RID: 34438
		private string m_name;

		// Token: 0x04008687 RID: 34439
		private string m_description;
	}
}
