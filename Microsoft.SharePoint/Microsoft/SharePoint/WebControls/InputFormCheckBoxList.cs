using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D52 RID: 3410
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class InputFormCheckBoxList : CheckBoxList
	{
		// Token: 0x06009280 RID: 37504 RVA: 0x003F08C9 File Offset: 0x003EEAC9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter baseWriter)
		{
			base.Render(new InputFormCheckBoxList.SPCheckBoxListHtmlTextWriter(baseWriter));
		}

		// Token: 0x06009282 RID: 37506 RVA: 0x003F08DF File Offset: 0x003EEADF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.RepeatDirection = RepeatDirection.Vertical;
			this.RepeatLayout = RepeatLayout.Table;
		}

		// Token: 0x02000D53 RID: 3411
		private sealed class SPCheckBoxListHtmlTextWriter : HtmlTextWriter
		{
			// Token: 0x06009283 RID: 37507 RVA: 0x003F08F6 File Offset: 0x003EEAF6
			public SPCheckBoxListHtmlTextWriter(HtmlTextWriter baseWriter)
				: base(baseWriter)
			{
			}

			// Token: 0x06009284 RID: 37508 RVA: 0x003F0900 File Offset: 0x003EEB00
			protected override bool OnTagRender(string name, HtmlTextWriterTag key)
			{
				bool flag = true;
				if (key != HtmlTextWriterTag.Input)
				{
					if (key != HtmlTextWriterTag.Label)
					{
						if (key != HtmlTextWriterTag.Td)
						{
							flag = base.OnTagRender(name, key);
						}
						else
						{
							this.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
						}
					}
					else
					{
						this.WriteEndTag(this.GetTagName(HtmlTextWriterTag.Td));
						this.WriteFullBeginTag(this.GetTagName(HtmlTextWriterTag.Td));
					}
				}
				else
				{
					this.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "5px");
				}
				return flag;
			}
		}
	}
}
