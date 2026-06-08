using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002297 RID: 8855
	[PersistChildren(false)]
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FieldLabel : FieldMetadata
	{
		// Token: 0x1700675C RID: 26460
		// (get) Token: 0x06015BE8 RID: 89064 RVA: 0x00854209 File Offset: 0x00852409
		protected override string DefaultTemplateName
		{
			get
			{
				if (SPKillSwitch.IsActivated(FieldLabel.DipMinTemplateKillSwitchId, "03/24/2017", "InfoPath_DipReplacement"))
				{
					return "FieldLabelDefault";
				}
				if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
				{
					return "FieldLabelDefaultMin";
				}
				return "FieldLabelDefault";
			}
		}

		// Token: 0x1700675D RID: 26461
		// (get) Token: 0x06015BE9 RID: 89065 RVA: 0x00854248 File Offset: 0x00852448
		protected override string DefaultAlternateTemplateName
		{
			get
			{
				if (SPKillSwitch.IsActivated(FieldLabel.DipMinTemplateKillSwitchId, "03/24/2017", "InfoPath_DipReplacement"))
				{
					return "FieldLabelRequired";
				}
				if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
				{
					return "FieldLabelRequiredMin";
				}
				return "FieldLabelRequired";
			}
		}

		// Token: 0x1700675E RID: 26462
		// (get) Token: 0x06015BEA RID: 89066 RVA: 0x00854287 File Offset: 0x00852487
		protected virtual string DefaultDisplayTemplateName
		{
			get
			{
				return "FieldLabelForDisplay";
			}
		}

		// Token: 0x1700675F RID: 26463
		// (get) Token: 0x06015BEB RID: 89067 RVA: 0x0085428E File Offset: 0x0085248E
		// (set) Token: 0x06015BEC RID: 89068 RVA: 0x008542AA File Offset: 0x008524AA
		public string DisplayTemplateName
		{
			get
			{
				if (this.m_displayTemplateName == null)
				{
					this.m_displayTemplateName = this.DefaultDisplayTemplateName;
				}
				return this.m_displayTemplateName;
			}
			set
			{
				this.m_displayTemplateName = value;
			}
		}

		// Token: 0x17006760 RID: 26464
		// (get) Token: 0x06015BED RID: 89069 RVA: 0x008542B3 File Offset: 0x008524B3
		// (set) Token: 0x06015BEE RID: 89070 RVA: 0x008542DC File Offset: 0x008524DC
		[TemplateContainer(typeof(FormComponent))]
		public ITemplate DisplayTemplate
		{
			get
			{
				if (this.m_displayTemplate == null && this.DisplayTemplateName != null)
				{
					this.m_displayTemplate = SPControlTemplateManager.GetTemplateByName(this.DisplayTemplateName);
				}
				return this.m_displayTemplate;
			}
			set
			{
				this.m_displayTemplate = value;
			}
		}

		// Token: 0x17006761 RID: 26465
		// (get) Token: 0x06015BEF RID: 89071 RVA: 0x008542E5 File Offset: 0x008524E5
		protected override ITemplate ControlTemplate
		{
			get
			{
				if (this.Field == null)
				{
					return null;
				}
				if (base.ControlMode == SPControlMode.Display)
				{
					return this.DisplayTemplate;
				}
				if (this.Field.Required)
				{
					return base.AlternateTemplate;
				}
				return base.Template;
			}
		}

		// Token: 0x0400E004 RID: 57348
		private static readonly Guid DipMinTemplateKillSwitchId = new Guid("e6adafb9-cfed-42f9-97fb-9395cd09402c");

		// Token: 0x0400E005 RID: 57349
		private string m_displayTemplateName;

		// Token: 0x0400E006 RID: 57350
		private ITemplate m_displayTemplate;
	}
}
