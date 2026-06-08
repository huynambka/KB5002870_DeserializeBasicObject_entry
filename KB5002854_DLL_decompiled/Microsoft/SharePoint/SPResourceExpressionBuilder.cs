using System.Security.Permissions;
using System.Web;
using System.Web.Compilation;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPResourceExpressionBuilder : ResourceExpressionBuilder
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
	{
		if (entry.PropertyInfo != null)
		{
			return base.EvaluateExpression(target, entry, parsedData, context);
		}
		if (!(parsedData is ResourceExpressionFields resourceExpressionFields))
		{
			return null;
		}
		if (string.IsNullOrEmpty(resourceExpressionFields.ClassKey))
		{
			return HttpContext.GetLocalResourceObject(context.VirtualPath, resourceExpressionFields.ResourceKey, null);
		}
		return HttpContext.GetGlobalResourceObject(resourceExpressionFields.ClassKey, resourceExpressionFields.ResourceKey, null);
	}
}
