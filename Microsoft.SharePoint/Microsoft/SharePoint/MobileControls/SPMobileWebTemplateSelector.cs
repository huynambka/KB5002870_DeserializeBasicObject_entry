using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026B6 RID: 9910
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileWebTemplateSelector : SPMobileTemplateSelector
	{
		// Token: 0x170073AE RID: 29614
		// (get) Token: 0x06017EAF RID: 97967 RVA: 0x0090C7F4 File Offset: 0x0090A9F4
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

		// Token: 0x170073AF RID: 29615
		// (get) Token: 0x06017EB0 RID: 97968 RVA: 0x0090C830 File Offset: 0x0090AA30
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

		// Token: 0x170073B0 RID: 29616
		// (get) Token: 0x06017EB1 RID: 97969 RVA: 0x0090C878 File Offset: 0x0090AA78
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
