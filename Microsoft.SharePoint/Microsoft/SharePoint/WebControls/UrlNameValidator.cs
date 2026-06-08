using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F8E RID: 3982
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class UrlNameValidator : UrlValidator
	{
		// Token: 0x17003187 RID: 12679
		// (get) Token: 0x0600A24E RID: 41550 RVA: 0x0041ABC9 File Offset: 0x00418DC9
		protected override string DefaultClientValidationFunction
		{
			get
			{
				return "UrlLeafNameValidate";
			}
		}

		// Token: 0x17003188 RID: 12680
		// (get) Token: 0x0600A24F RID: 41551 RVA: 0x0041ABD0 File Offset: 0x00418DD0
		protected override string DefaultMessagePrefix
		{
			get
			{
				return SPResource.GetString("URLName", new object[0]);
			}
		}

		// Token: 0x0600A250 RID: 41552 RVA: 0x0041ABE2 File Offset: 0x00418DE2
		protected override int GetIndexOfIllegalChar(string text)
		{
			return SPUtilityInternal.IndexOfIllegalCharInUrlLeafName(text, SPUtilityInternal.DisallowPoundPercentUnsafe());
		}
	}
}
