using System;
using System.CodeDom;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014B8 RID: 5304
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPSimpleFormattingEncodedResourceExpressionBuilder : SPEncodedResourceExpressionBuilder
	{
		// Token: 0x170041B1 RID: 16817
		// (get) Token: 0x0600D6DF RID: 55007 RVA: 0x0054E6F2 File Offset: 0x0054C8F2
		protected override CodeMethodReferenceExpression EncodeMethod
		{
			get
			{
				return new CodeMethodReferenceExpression(new CodeTypeReferenceExpression(typeof(SPHttpUtility)), "HtmlEncodeAllowSimpleTextFormatting");
			}
		}

		// Token: 0x0600D6E0 RID: 55008 RVA: 0x0054E70D File Offset: 0x0054C90D
		protected override string Encode(string str)
		{
			return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(str);
		}
	}
}
