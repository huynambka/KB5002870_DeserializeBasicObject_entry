using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F8F RID: 3983
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class UrlPathValidator : UrlValidator
	{
		// Token: 0x17003189 RID: 12681
		// (get) Token: 0x0600A252 RID: 41554 RVA: 0x0041ABF7 File Offset: 0x00418DF7
		protected override string DefaultClientValidationFunction
		{
			get
			{
				return "UrlPathValidate";
			}
		}

		// Token: 0x1700318A RID: 12682
		// (get) Token: 0x0600A253 RID: 41555 RVA: 0x0041ABFE File Offset: 0x00418DFE
		protected override string DefaultMessagePrefix
		{
			get
			{
				return SPResource.GetString("URLPath", new object[0]);
			}
		}

		// Token: 0x0600A254 RID: 41556 RVA: 0x0041AC10 File Offset: 0x00418E10
		protected override int GetIndexOfIllegalChar(string text)
		{
			return SPUtilityInternal.IndexOfIllegalCharInUrlPath(text, SPUtilityInternal.DisallowPoundPercentUnsafe());
		}
	}
}
