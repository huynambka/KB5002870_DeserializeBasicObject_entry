using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200229C RID: 8860
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TextField : BaseTextField
	{
		// Token: 0x1700676C RID: 26476
		// (get) Token: 0x06015C0E RID: 89102 RVA: 0x008548CA File Offset: 0x00852ACA
		protected override string DefaultTemplateName
		{
			get
			{
				return "TextField";
			}
		}

		// Token: 0x06015C0F RID: 89103 RVA: 0x008548D4 File Offset: 0x00852AD4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			SPFieldText spfieldText = (SPFieldText)this.Field;
			if (spfieldText == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			this.textBox.MaxLength = spfieldText.MaxLength;
			if (!string.IsNullOrEmpty(spfieldText.Direction) && !spfieldText.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				this.textBox.Attributes["dir"] = SPHttpUtility.HtmlEncode(spfieldText.Direction);
			}
		}

		// Token: 0x1700676D RID: 26477
		// (get) Token: 0x06015C10 RID: 89104 RVA: 0x00854961 File Offset: 0x00852B61
		// (set) Token: 0x06015C11 RID: 89105 RVA: 0x0085499B File Offset: 0x00852B9B
		public override string CssClass
		{
			get
			{
				if (base.CssClass == null)
				{
					return "ms-spellcheck-true";
				}
				if (base.CssClass.IndexOf("ms-spellcheck-true") != -1)
				{
					return base.CssClass;
				}
				return base.CssClass + " ms-spellcheck-true";
			}
			set
			{
				base.CssClass = value;
			}
		}
	}
}
