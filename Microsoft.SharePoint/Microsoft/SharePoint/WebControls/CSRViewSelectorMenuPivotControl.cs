using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200237C RID: 9084
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal sealed class CSRViewSelectorMenuPivotControl : ViewSelectorMenu
	{
		// Token: 0x06016346 RID: 90950 RVA: 0x00882860 File Offset: 0x00880A60
		public CSRViewSelectorMenuPivotControl()
		{
			this.m_pivotControl = new ClientPivotControl();
		}

		// Token: 0x170069F9 RID: 27129
		// (get) Token: 0x06016347 RID: 90951 RVA: 0x00882873 File Offset: 0x00880A73
		internal ClientPivotControl PivotControl
		{
			get
			{
				return this.m_pivotControl;
			}
		}

		// Token: 0x170069FA RID: 27130
		// (get) Token: 0x06016348 RID: 90952 RVA: 0x0088287B File Offset: 0x00880A7B
		internal ArrayList ViewPivotOptions
		{
			get
			{
				this.EnsureViewOptions();
				return this.PivotControl.AllOptions;
			}
		}

		// Token: 0x06016349 RID: 90953 RVA: 0x00882890 File Offset: 0x00880A90
		private void EnsureViewOptions()
		{
			if (this.m_optionsSet)
			{
				return;
			}
			this.EnsureChildControls();
			if (base.MenuTemplateControl != null)
			{
				ControlCollection controls = base.MenuTemplateControl.Controls;
				foreach (object obj in controls)
				{
					Control control = (Control)obj;
					MenuItemTemplate menuItemTemplate = control as MenuItemTemplate;
					if (menuItemTemplate != null)
					{
						if (!menuItemTemplate.MenuItemTemplateHidden)
						{
							ClientPivotControlMenuOption clientPivotControlMenuOption = new ClientPivotControlMenuOption();
							clientPivotControlMenuOption.DisplayText = menuItemTemplate.Text;
							clientPivotControlMenuOption.Description = menuItemTemplate.Description;
							clientPivotControlMenuOption.OnClickAction = menuItemTemplate.ClientOnClickScript;
							if (!string.IsNullOrEmpty(menuItemTemplate.ImageUrl))
							{
								clientPivotControlMenuOption.ImageUrl = new Uri(menuItemTemplate.ImageUrl, UriKind.Relative);
							}
							this.PivotControl.AddMenuOption(clientPivotControlMenuOption);
						}
					}
					else if (control is MenuSeparatorTemplate)
					{
						this.PivotControl.AddMenuSeparator();
					}
				}
			}
			this.m_optionsSet = true;
		}

		// Token: 0x0601634A RID: 90954 RVA: 0x00882994 File Offset: 0x00880B94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
		}

		// Token: 0x0400E384 RID: 58244
		private bool m_optionsSet;

		// Token: 0x0400E385 RID: 58245
		private ClientPivotControl m_pivotControl;
	}
}
