using System;
using System.Security.Permissions;
using System.Web.UI.Design;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUrlExpressionEditor : ExpressionEditor
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object EvaluateExpression(string expression, object parseTimeData, Type propertyType, IServiceProvider serviceProvider)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(expression, "expression");
		return SPUrlExpressionBuilder.EvaluateUrlExpression(expression);
	}
}
