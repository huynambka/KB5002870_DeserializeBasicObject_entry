using System;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F6A RID: 3946
	internal sealed class LinkSectionGenericTemplate : ITemplate
	{
		// Token: 0x0600A090 RID: 41104 RVA: 0x00413112 File Offset: 0x00411312
		public LinkSectionGenericTemplate(Control parentControl)
		{
			this.parentControl = parentControl;
		}

		// Token: 0x0600A091 RID: 41105 RVA: 0x00413121 File Offset: 0x00411321
		public void InstantiateIn(Control container)
		{
			if (container != null && container.Controls != null && this.parentControl != null)
			{
				container.Controls.Add(this.parentControl);
			}
		}

		// Token: 0x04005C4A RID: 23626
		private Control parentControl;
	}
}
