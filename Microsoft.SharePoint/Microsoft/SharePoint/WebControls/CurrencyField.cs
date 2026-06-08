using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022A4 RID: 8868
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CurrencyField : BaseNumberField
	{
		// Token: 0x17006790 RID: 26512
		// (get) Token: 0x06015C6A RID: 89194 RVA: 0x00856F89 File Offset: 0x00855189
		protected override string DefaultTemplateName
		{
			get
			{
				return "CurrencyField";
			}
		}

		// Token: 0x06015C6B RID: 89195 RVA: 0x00856F90 File Offset: 0x00855190
		protected override double ParseValue()
		{
			return double.Parse(this.Text, NumberStyles.Currency, Thread.CurrentThread.CurrentCulture);
		}
	}
}
