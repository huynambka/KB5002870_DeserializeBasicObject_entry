using System;
using System.Web.UI.HtmlControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003593 RID: 13715
	internal class TimeCardEventContext
	{
		// Token: 0x0601FE40 RID: 130624 RVA: 0x00B0D315 File Offset: 0x00B0B515
		public TimeCardEventContext(TimeCardInputContainer container, string id, string field)
		{
			this.container = container;
			this.id = id;
			this.field = field;
		}

		// Token: 0x0601FE41 RID: 130625 RVA: 0x00B0D350 File Offset: 0x00B0B550
		public void RegisterHiddenEventHandler()
		{
			if (this.container != null)
			{
				HtmlInputHidden control = this.container.GetControl<HtmlInputHidden>(this.id);
				if (control != null)
				{
					control.ServerChange += delegate(object o, EventArgs e)
					{
						this.container.OnChangeHidden(o, e, this.field, this.id);
					};
				}
			}
		}

		// Token: 0x0601FE42 RID: 130626 RVA: 0x00B0D3B0 File Offset: 0x00B0B5B0
		public void RegisterTextEventHandler()
		{
			if (this.container != null)
			{
				HtmlInputText control = this.container.GetControl<HtmlInputText>(this.id);
				if (control != null)
				{
					control.ServerChange += delegate(object o, EventArgs e)
					{
						this.container.OnChangeText(o, e, this.field, this.id);
					};
				}
			}
		}

		// Token: 0x0601FE43 RID: 130627 RVA: 0x00B0D410 File Offset: 0x00B0B610
		public void RegisterSelectEventHandler()
		{
			if (this.container != null)
			{
				HtmlSelect control = this.container.GetControl<HtmlSelect>(this.id);
				if (control != null)
				{
					control.ServerChange += delegate(object o, EventArgs e)
					{
						this.container.OnChangeSelect(o, e, this.field, this.id);
					};
				}
			}
		}

		// Token: 0x04019FF7 RID: 106487
		private TimeCardInputContainer container;

		// Token: 0x04019FF8 RID: 106488
		private string id;

		// Token: 0x04019FF9 RID: 106489
		private string field;
	}
}
