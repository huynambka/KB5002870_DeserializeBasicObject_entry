using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025D3 RID: 9683
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileWebTemplateSelector : SPMobileTemplateSelector
	{
		// Token: 0x17007165 RID: 29029
		// (get) Token: 0x060179B5 RID: 96693 RVA: 0x008FB25C File Offset: 0x008F945C
		public virtual string WebTypeTemplate
		{
			get
			{
				if (this.Web == null)
				{
					return string.Empty;
				}
				string text = "Default";
				string webTemplate = this.Web.WebTemplate;
				return this.DefaultTemplateName.Replace(text, webTemplate);
			}
		}

		// Token: 0x17007166 RID: 29030
		// (get) Token: 0x060179B6 RID: 96694 RVA: 0x008FB298 File Offset: 0x008F9498
		public virtual string WebIdTemplate
		{
			get
			{
				if (this.Web == null)
				{
					return string.Empty;
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = "Default";
				string text2 = Convert.ToString(this.Web.WebTemplateId, invariantCulture);
				return this.DefaultTemplateName.Replace(text, text2);
			}
		}

		// Token: 0x17007167 RID: 29031
		// (get) Token: 0x060179B7 RID: 96695 RVA: 0x008FB2E0 File Offset: 0x008F94E0
		public override string TemplateName
		{
			get
			{
				string text = this.DefaultTemplateName;
				if (SPMobileUtility.IsValidTemplateName(this.WebTypeTemplate))
				{
					text = this.WebTypeTemplate;
				}
				else if (SPMobileUtility.IsValidTemplateName(this.WebIdTemplate))
				{
					text = this.WebIdTemplate;
				}
				return text;
			}
		}
	}
}
