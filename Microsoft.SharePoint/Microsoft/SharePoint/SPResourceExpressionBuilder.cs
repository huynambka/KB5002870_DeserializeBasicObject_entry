using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Compilation;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014B5 RID: 5301
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPResourceExpressionBuilder : ResourceExpressionBuilder
	{
		// Token: 0x0600D6D5 RID: 54997 RVA: 0x0054E5A8 File Offset: 0x0054C7A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			object obj;
			if (entry.PropertyInfo != null)
			{
				obj = base.EvaluateExpression(target, entry, parsedData, context);
			}
			else
			{
				ResourceExpressionFields resourceExpressionFields = parsedData as ResourceExpressionFields;
				if (resourceExpressionFields == null)
				{
					obj = null;
				}
				else if (string.IsNullOrEmpty(resourceExpressionFields.ClassKey))
				{
					obj = HttpContext.GetLocalResourceObject(context.VirtualPath, resourceExpressionFields.ResourceKey, null);
				}
				else
				{
					obj = HttpContext.GetGlobalResourceObject(resourceExpressionFields.ClassKey, resourceExpressionFields.ResourceKey, null);
				}
			}
			return obj;
		}
	}
}
