using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034D1 RID: 13521
	internal sealed class HolidayView
	{
		// Token: 0x1700A232 RID: 41522
		// (get) Token: 0x0601F883 RID: 129155 RVA: 0x00AF4B78 File Offset: 0x00AF2D78
		// (set) Token: 0x0601F884 RID: 129156 RVA: 0x00AF4B80 File Offset: 0x00AF2D80
		public string Title
		{
			get
			{
				return this.m_title;
			}
			set
			{
				this.m_title = value;
			}
		}

		// Token: 0x1700A233 RID: 41523
		// (get) Token: 0x0601F885 RID: 129157 RVA: 0x00AF4B89 File Offset: 0x00AF2D89
		// (set) Token: 0x0601F886 RID: 129158 RVA: 0x00AF4B91 File Offset: 0x00AF2D91
		public string Id
		{
			get
			{
				return this.m_id;
			}
			set
			{
				this.m_id = value;
			}
		}

		// Token: 0x0601F887 RID: 129159 RVA: 0x00AF4B9A File Offset: 0x00AF2D9A
		public HolidayView(string id, string title)
		{
			this.m_id = id;
			this.m_title = title;
		}

		// Token: 0x04019DDA RID: 105946
		private string m_title;

		// Token: 0x04019DDB RID: 105947
		private string m_id;
	}
}
