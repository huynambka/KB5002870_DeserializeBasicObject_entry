using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F6B RID: 3947
	internal sealed class LinkSectionHyperlinkedImageTemplate : ITemplate, IDisposable
	{
		// Token: 0x170030F3 RID: 12531
		// (get) Token: 0x0600A092 RID: 41106 RVA: 0x00413147 File Offset: 0x00411347
		// (set) Token: 0x0600A093 RID: 41107 RVA: 0x0041314F File Offset: 0x0041134F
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

		// Token: 0x170030F4 RID: 12532
		// (get) Token: 0x0600A094 RID: 41108 RVA: 0x00413158 File Offset: 0x00411358
		// (set) Token: 0x0600A095 RID: 41109 RVA: 0x00413160 File Offset: 0x00411360
		public HyperLink Link
		{
			get
			{
				return this._Link;
			}
			set
			{
				this._Link = value;
			}
		}

		// Token: 0x0600A096 RID: 41110 RVA: 0x00413169 File Offset: 0x00411369
		public LinkSectionHyperlinkedImageTemplate()
		{
			this._Image = new Image();
			this._Link = new HyperLink();
		}

		// Token: 0x0600A097 RID: 41111 RVA: 0x00413188 File Offset: 0x00411388
		public void InstantiateIn(Control container)
		{
			if (container != null && container.Controls != null && this._Link != null && this._Link.Controls != null && this._Image != null)
			{
				this._Link.Controls.Add(this._Image);
				container.Controls.Add(this._Link);
			}
		}

		// Token: 0x0600A098 RID: 41112 RVA: 0x004131E4 File Offset: 0x004113E4
		public void Dispose()
		{
			this._Image.Dispose();
			this._Link.Dispose();
		}

		// Token: 0x04005C4B RID: 23627
		private Image _Image;

		// Token: 0x04005C4C RID: 23628
		private HyperLink _Link;
	}
}
