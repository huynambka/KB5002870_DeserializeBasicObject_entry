using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002299 RID: 8857
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FieldProperty : FieldMetadata
	{
		// Token: 0x17006763 RID: 26467
		// (get) Token: 0x06015BF6 RID: 89078 RVA: 0x008543E2 File Offset: 0x008525E2
		// (set) Token: 0x06015BF7 RID: 89079 RVA: 0x008543EA File Offset: 0x008525EA
		public string PropertyName
		{
			get
			{
				return this.m_propertyName;
			}
			set
			{
				this.m_propertyName = value;
			}
		}

		// Token: 0x17006764 RID: 26468
		// (get) Token: 0x06015BF8 RID: 89080 RVA: 0x008543F3 File Offset: 0x008525F3
		// (set) Token: 0x06015BF9 RID: 89081 RVA: 0x008543FB File Offset: 0x008525FB
		public string Encode
		{
			get
			{
				return this.m_encode;
			}
			set
			{
				this.m_encode = value;
			}
		}

		// Token: 0x06015BFA RID: 89082 RVA: 0x00854404 File Offset: 0x00852604
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (string.IsNullOrEmpty(this.PropertyName))
			{
				throw new ArgumentException("PropertyName value is not specified.");
			}
			if (this.Encode == "HtmlEncodeAllowSimpleTextFormatting")
			{
				SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(this.Field.GetProperty(this.PropertyName), output);
				return;
			}
			if (base.List != null && base.List.BaseType == SPBaseType.Survey && this.PropertyName == "Title")
			{
				SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(this.Field.GetProperty(this.PropertyName), output, false);
				return;
			}
			SPHttpUtility.HtmlEncode(this.Field.GetProperty(this.PropertyName), output);
		}

		// Token: 0x0400E007 RID: 57351
		private string m_propertyName;

		// Token: 0x0400E008 RID: 57352
		private string m_encode;
	}
}
