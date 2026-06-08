using System;
using System.CodeDom;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014B7 RID: 5303
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPHtmlEncodedResourceExpressionBuilder : SPEncodedResourceExpressionBuilder
	{
		// Token: 0x170041B0 RID: 16816
		// (get) Token: 0x0600D6DC RID: 55004 RVA: 0x0054E6C7 File Offset: 0x0054C8C7
		protected override CodeMethodReferenceExpression EncodeMethod
		{
			get
			{
				return new CodeMethodReferenceExpression(new CodeTypeReferenceExpression(typeof(SPHttpUtility)), "HtmlEncode");
			}
		}

		// Token: 0x0600D6DD RID: 55005 RVA: 0x0054E6E2 File Offset: 0x0054C8E2
		protected override string Encode(string str)
		{
			return SPHttpUtility.HtmlEncode(str);
		}
	}
}
