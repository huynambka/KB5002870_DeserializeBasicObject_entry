using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F6C RID: 3948
	internal sealed class LinkSectionImageTemplate : ITemplate, IDisposable
	{
		// Token: 0x170030F5 RID: 12533
		// (get) Token: 0x0600A099 RID: 41113 RVA: 0x004131FC File Offset: 0x004113FC
		// (set) Token: 0x0600A09A RID: 41114 RVA: 0x00413204 File Offset: 0x00411404
		public Image Image
		{
			get
			{
				return this._Image;
			}
			set
			{
				this._Image = value;
			}
		}

		// Token: 0x0600A09B RID: 41115 RVA: 0x0041320D File Offset: 0x0041140D
		public LinkSectionImageTemplate()
		{
			this._Image = new Image();
		}

		// Token: 0x0600A09C RID: 41116 RVA: 0x00413220 File Offset: 0x00411420
		public void InstantiateIn(Control container)
		{
			if (container != null && container.Controls != null && this._Image != null)
			{
				container.Controls.Add(this._Image);
			}
		}

		// Token: 0x0600A09D RID: 41117 RVA: 0x00413246 File Offset: 0x00411446
		public void Dispose()
		{
			this._Image.Dispose();
		}

		// Token: 0x04005C4D RID: 23629
		private Image _Image;
	}
}
