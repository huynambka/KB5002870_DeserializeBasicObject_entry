using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002295 RID: 8853
	[ParseChildren(ChildrenAsProperties = false)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MenuTemplate : Control, IPreRenderOverride
	{
		// Token: 0x17006750 RID: 26448
		// (get) Token: 0x06015BC5 RID: 89029 RVA: 0x0085385D File Offset: 0x00851A5D
		// (set) Token: 0x06015BC6 RID: 89030 RVA: 0x00853865 File Offset: 0x00851A65
		[DefaultValue("")]
		[Category("Appearance")]
		public bool LargeIconMode
		{
			get
			{
				return this.largeiconmode;
			}
			set
			{
				this.largeiconmode = value;
			}
		}

		// Token: 0x17006751 RID: 26449
		// (get) Token: 0x06015BC7 RID: 89031 RVA: 0x0085386E File Offset: 0x00851A6E
		// (set) Token: 0x06015BC8 RID: 89032 RVA: 0x00853876 File Offset: 0x00851A76
		public bool HideIcons
		{
			get
			{
				return this.m_hideIcons;
			}
			set
			{
				this.m_hideIcons = value;
			}
		}

		// Token: 0x17006752 RID: 26450
		// (get) Token: 0x06015BC9 RID: 89033 RVA: 0x0085387F File Offset: 0x00851A7F
		// (set) Token: 0x06015BCA RID: 89034 RVA: 0x00853887 File Offset: 0x00851A87
		[DefaultValue("")]
		[Category("Appearance")]
		public bool CompactMode
		{
			get
			{
				return this.compactMode;
			}
			set
			{
				this.compactMode = value;
			}
		}

		// Token: 0x17006753 RID: 26451
		// (get) Token: 0x06015BCB RID: 89035 RVA: 0x00853890 File Offset: 0x00851A90
		// (set) Token: 0x06015BCC RID: 89036 RVA: 0x00853898 File Offset: 0x00851A98
		public bool EnableSorting
		{
			get
			{
				return this.m_enableSorting;
			}
			set
			{
				this.m_enableSorting = value;
			}
		}

		// Token: 0x17006754 RID: 26452
		// (get) Token: 0x06015BCD RID: 89037 RVA: 0x008538A1 File Offset: 0x00851AA1
		// (set) Token: 0x06015BCE RID: 89038 RVA: 0x008538A9 File Offset: 0x00851AA9
		public bool UseShortId
		{
			get
			{
				return this.m_useShortId;
			}
			set
			{
				this.m_useShortId = value;
			}
		}

		// Token: 0x17006755 RID: 26453
		// (get) Token: 0x06015BCF RID: 89039 RVA: 0x008538B2 File Offset: 0x00851AB2
		public override string ClientID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.UseShortId)
				{
					if (this.m_idPrefix == null)
					{
						this.m_idPrefix = SPUtility.GetNewIdPrefix(this.Context);
					}
					return SPUtility.GetShortId(this.m_idPrefix, this);
				}
				return base.ClientID;
			}
		}

		// Token: 0x17006756 RID: 26454
		// (get) Token: 0x06015BD0 RID: 89040 RVA: 0x008538E8 File Offset: 0x00851AE8
		// (set) Token: 0x06015BD1 RID: 89041 RVA: 0x008538F0 File Offset: 0x00851AF0
		[Category("Appearance")]
		public bool RenderChildrenOnly
		{
			get
			{
				return this.m_renderChildrenOnly;
			}
			set
			{
				this.m_renderChildrenOnly = value;
			}
		}

		// Token: 0x06015BD2 RID: 89042 RVA: 0x008538F9 File Offset: 0x00851AF9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs args)
		{
			base.OnLoad(args);
			this.EnsureChildControls();
		}

		// Token: 0x06015BD3 RID: 89043 RVA: 0x00853908 File Offset: 0x00851B08
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (!this.RenderChildrenOnly)
			{
				output.Write("<span style=\"display:none\"><menu type='ServerMenu' id=\"");
				output.Write(HttpUtility.HtmlEncode(this.ClientID));
				output.Write("\"");
				if (this.LargeIconMode)
				{
					output.Write(" largeiconmode=\"true\"");
				}
				if (this.HideIcons)
				{
					output.Write(" hideicons=\"true\"");
				}
				if (this.CompactMode)
				{
					output.Write(" compactmode=\"true\"");
				}
				output.Write(">");
			}
			if (this.EnableSorting)
			{
				List<long> list = new List<long>();
				List<Control> list2 = new List<Control>();
				this.AddMenuItemsToList(this.Controls, list, list2);
				if (this.m_needSort)
				{
					long[] array = list.ToArray();
					Control[] array2 = list2.ToArray();
					SPUtility.StableSort<long, Control>(array, array2, Comparer<long>.Default);
					foreach (Control control in array2)
					{
						if (control.Visible)
						{
							control.RenderControl(output);
						}
					}
				}
				else
				{
					this.RenderChildren(output);
				}
			}
			else
			{
				this.RenderChildren(output);
			}
			if (!this.RenderChildrenOnly)
			{
				output.Write("</menu></span>");
			}
		}

		// Token: 0x06015BD4 RID: 89044 RVA: 0x00853A20 File Offset: 0x00851C20
		private void AddMenuItemsToList(ControlCollection controls, List<long> menuItemSeqs, List<Control> menuItems)
		{
			foreach (object obj in controls)
			{
				Control control = (Control)obj;
				if (control.Visible)
				{
					if (control is MenuItemTemplate || control is MenuSeparatorTemplate || control is SubMenuTemplate)
					{
						int num;
						int num2;
						if (control is MenuItemTemplate)
						{
							num = ((MenuItemTemplate)control).MenuGroupId;
							num2 = ((MenuItemTemplate)control).Sequence;
						}
						else if (control is MenuSeparatorTemplate)
						{
							num = ((MenuSeparatorTemplate)control).MenuGroupId;
							num2 = ((MenuSeparatorTemplate)control).Sequence;
						}
						else
						{
							num = ((SubMenuTemplate)control).MenuGroupId;
							num2 = ((SubMenuTemplate)control).Sequence;
						}
						if (num != 2147483647 || num2 != 2147483647)
						{
							this.m_needSort = true;
						}
						menuItemSeqs.Add((long)num * 2147483647L + (long)num2);
						menuItems.Add(control);
					}
					else
					{
						this.AddMenuItemsToList(control.Controls, menuItemSeqs, menuItems);
					}
				}
			}
		}

		// Token: 0x06015BD5 RID: 89045 RVA: 0x00853B38 File Offset: 0x00851D38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void OnPreRenderOverride(EventArgs arguments)
		{
			this.OnPreRender(arguments);
		}

		// Token: 0x0400DFF5 RID: 57333
		private bool largeiconmode;

		// Token: 0x0400DFF6 RID: 57334
		private bool m_hideIcons;

		// Token: 0x0400DFF7 RID: 57335
		private bool compactMode;

		// Token: 0x0400DFF8 RID: 57336
		[Category("Appearance")]
		private bool m_enableSorting = true;

		// Token: 0x0400DFF9 RID: 57337
		private string m_idPrefix;

		// Token: 0x0400DFFA RID: 57338
		private bool m_useShortId;

		// Token: 0x0400DFFB RID: 57339
		private bool m_renderChildrenOnly;

		// Token: 0x0400DFFC RID: 57340
		private bool m_needSort;
	}
}
