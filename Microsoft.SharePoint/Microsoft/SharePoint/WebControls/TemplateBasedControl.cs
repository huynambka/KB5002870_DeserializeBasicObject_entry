using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020021FF RID: 8703
	[PersistChildren(false)]
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TemplateBasedControl : SPControl, INamingContainer
	{
		// Token: 0x17006564 RID: 25956
		// (get) Token: 0x060155A1 RID: 87457 RVA: 0x00838728 File Offset: 0x00836928
		// (set) Token: 0x060155A2 RID: 87458 RVA: 0x00838766 File Offset: 0x00836966
		public SPContext RenderContext
		{
			get
			{
				if (this.m_renderContext == null)
				{
					TemplateBasedControl parentTemplateBasedControl = TemplateBasedControl.GetParentTemplateBasedControl(this);
					if (parentTemplateBasedControl != null)
					{
						this.m_renderContext = parentTemplateBasedControl.RenderContext;
					}
					else
					{
						this.m_renderContext = SPContext.Current;
					}
				}
				return this.m_renderContext;
			}
			set
			{
				this.m_renderContext = value;
			}
		}

		// Token: 0x17006565 RID: 25957
		// (get) Token: 0x060155A3 RID: 87459 RVA: 0x0083876F File Offset: 0x0083696F
		public virtual SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					if (this.m_renderContext != null)
					{
						this.m_web = this.m_renderContext.Web;
					}
					else
					{
						this.m_web = SPControl.GetContextWeb(this.Context);
					}
				}
				return this.m_web;
			}
		}

		// Token: 0x17006566 RID: 25958
		// (get) Token: 0x060155A4 RID: 87460 RVA: 0x008387AB File Offset: 0x008369AB
		// (set) Token: 0x060155A5 RID: 87461 RVA: 0x008387B8 File Offset: 0x008369B8
		public override int Version
		{
			get
			{
				return this.Web.UIVersion;
			}
			set
			{
			}
		}

		// Token: 0x17006567 RID: 25959
		// (get) Token: 0x060155A6 RID: 87462 RVA: 0x008387BA File Offset: 0x008369BA
		protected virtual string DefaultTemplateName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17006568 RID: 25960
		// (get) Token: 0x060155A7 RID: 87463 RVA: 0x008387BD File Offset: 0x008369BD
		protected virtual string DefaultAlternateTemplateName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17006569 RID: 25961
		// (get) Token: 0x060155A8 RID: 87464 RVA: 0x008387C0 File Offset: 0x008369C0
		// (set) Token: 0x060155A9 RID: 87465 RVA: 0x008387DC File Offset: 0x008369DC
		public string TemplateName
		{
			get
			{
				if (this.m_templateName == null)
				{
					this.m_templateName = this.DefaultTemplateName;
				}
				return this.m_templateName;
			}
			set
			{
				this.m_templateName = value;
			}
		}

		// Token: 0x1700656A RID: 25962
		// (get) Token: 0x060155AA RID: 87466 RVA: 0x008387E5 File Offset: 0x008369E5
		// (set) Token: 0x060155AB RID: 87467 RVA: 0x00838801 File Offset: 0x00836A01
		public string AlternateTemplateName
		{
			get
			{
				if (this.m_alternateTemplateName == null)
				{
					this.m_alternateTemplateName = this.DefaultAlternateTemplateName;
				}
				return this.m_alternateTemplateName;
			}
			set
			{
				this.m_alternateTemplateName = value;
			}
		}

		// Token: 0x1700656B RID: 25963
		// (get) Token: 0x060155AC RID: 87468 RVA: 0x0083880A File Offset: 0x00836A0A
		// (set) Token: 0x060155AD RID: 87469 RVA: 0x00838833 File Offset: 0x00836A33
		[TemplateContainer(typeof(TemplateBasedControl))]
		public ITemplate Template
		{
			get
			{
				if (this.m_template == null && this.TemplateName != null)
				{
					this.m_template = SPControlTemplateManager.GetTemplateByName(this.TemplateName);
				}
				return this.m_template;
			}
			set
			{
				this.m_template = value;
			}
		}

		// Token: 0x1700656C RID: 25964
		// (get) Token: 0x060155AE RID: 87470 RVA: 0x0083883C File Offset: 0x00836A3C
		// (set) Token: 0x060155AF RID: 87471 RVA: 0x00838844 File Offset: 0x00836A44
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(TemplateBasedControl))]
		public ITemplate CustomTemplate
		{
			get
			{
				return this.m_customTemplate;
			}
			set
			{
				this.m_customTemplate = value;
				this.m_template = value;
			}
		}

		// Token: 0x1700656D RID: 25965
		// (get) Token: 0x060155B0 RID: 87472 RVA: 0x00838854 File Offset: 0x00836A54
		// (set) Token: 0x060155B1 RID: 87473 RVA: 0x0083887D File Offset: 0x00836A7D
		[TemplateContainer(typeof(TemplateContainer))]
		public ITemplate AlternateTemplate
		{
			get
			{
				if (this.m_alternateTemplate == null && this.AlternateTemplateName != null)
				{
					this.m_alternateTemplate = SPControlTemplateManager.GetTemplateByName(this.AlternateTemplateName);
				}
				return this.m_alternateTemplate;
			}
			set
			{
				this.m_alternateTemplate = value;
			}
		}

		// Token: 0x1700656E RID: 25966
		// (get) Token: 0x060155B2 RID: 87474 RVA: 0x00838886 File Offset: 0x00836A86
		// (set) Token: 0x060155B3 RID: 87475 RVA: 0x0083888E File Offset: 0x00836A8E
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(TemplateContainer))]
		public ITemplate CustomAlternateTemplate
		{
			get
			{
				return this.m_customAlternateTemplate;
			}
			set
			{
				this.m_customAlternateTemplate = value;
				this.m_alternateTemplate = value;
			}
		}

		// Token: 0x1700656F RID: 25967
		// (get) Token: 0x060155B4 RID: 87476 RVA: 0x0083889E File Offset: 0x00836A9E
		protected virtual ITemplate ControlTemplate
		{
			get
			{
				return this.Template;
			}
		}

		// Token: 0x17006570 RID: 25968
		// (get) Token: 0x060155B5 RID: 87477 RVA: 0x008388A6 File Offset: 0x00836AA6
		public virtual TemplateContainer TemplateContainer
		{
			get
			{
				if (this.m_templateContainer == null)
				{
					this.m_templateContainer = new TemplateContainer();
				}
				return this.m_templateContainer;
			}
		}

		// Token: 0x17006571 RID: 25969
		// (get) Token: 0x060155B6 RID: 87478 RVA: 0x008388C1 File Offset: 0x00836AC1
		// (set) Token: 0x060155B7 RID: 87479 RVA: 0x008388C9 File Offset: 0x00836AC9
		protected TemplateOverride TemplateOverride
		{
			get
			{
				return this.m_templateOverride;
			}
			set
			{
				this.m_templateOverride = value;
			}
		}

		// Token: 0x060155B8 RID: 87480 RVA: 0x008388D4 File Offset: 0x00836AD4
		public static TemplateBasedControl GetParentTemplateBasedControl(Control control)
		{
			if (control != null)
			{
				Control control2 = control.Parent;
				while (control2 != null && !(control2 is HtmlForm))
				{
					if (control2 is TemplateBasedControl)
					{
						return (TemplateBasedControl)control2;
					}
					control2 = control2.Parent;
				}
			}
			return null;
		}

		// Token: 0x17006572 RID: 25970
		// (get) Token: 0x060155B9 RID: 87481 RVA: 0x0083890F File Offset: 0x00836B0F
		public override ControlCollection Controls
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x060155BA RID: 87482 RVA: 0x0083891D File Offset: 0x00836B1D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.EnsureChildControls();
		}

		// Token: 0x060155BB RID: 87483 RVA: 0x0083892C File Offset: 0x00836B2C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			List<ITemplate> list = new List<ITemplate>();
			if (this.TemplateOverride == TemplateOverride.None && this.ControlTemplate != null)
			{
				list.Add(this.ControlTemplate);
			}
			else if (this.TemplateOverride == TemplateOverride.Template || (this.TemplateOverride == TemplateOverride.Both && this.Template != null))
			{
				list.Add(this.Template);
			}
			else if (this.TemplateOverride == TemplateOverride.AlternateTemplate || (this.TemplateOverride == TemplateOverride.Both && this.AlternateTemplate != null))
			{
				list.Add(this.AlternateTemplate);
			}
			if (list.Count > 0)
			{
				this.Controls.Clear();
				foreach (ITemplate template in list)
				{
					if (template != null && this.TemplateContainer != null)
					{
						template.InstantiateIn(this.TemplateContainer);
					}
				}
				this.Controls.Add(this.TemplateContainer);
				return;
			}
			base.CreateChildControls();
		}

		// Token: 0x060155BC RID: 87484 RVA: 0x00838A28 File Offset: 0x00836C28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.EnsureChildControls();
			base.Render(output);
		}

		// Token: 0x0400DDC2 RID: 56770
		private SPContext m_renderContext;

		// Token: 0x0400DDC3 RID: 56771
		private SPWeb m_web;

		// Token: 0x0400DDC4 RID: 56772
		private string m_templateName;

		// Token: 0x0400DDC5 RID: 56773
		private string m_alternateTemplateName;

		// Token: 0x0400DDC6 RID: 56774
		private ITemplate m_template;

		// Token: 0x0400DDC7 RID: 56775
		private ITemplate m_customTemplate;

		// Token: 0x0400DDC8 RID: 56776
		private ITemplate m_alternateTemplate;

		// Token: 0x0400DDC9 RID: 56777
		private ITemplate m_customAlternateTemplate;

		// Token: 0x0400DDCA RID: 56778
		private TemplateContainer m_templateContainer;

		// Token: 0x0400DDCB RID: 56779
		private TemplateOverride m_templateOverride;
	}
}
