using System.CodeDom;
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
public abstract class SPEncodedResourceExpressionBuilder : SPResourceExpressionBuilder
{
	protected abstract CodeMethodReferenceExpression EncodeMethod { get; }

	protected abstract string Encode(string str);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
	{
		CodeExpression codeExpression = base.GetCodeExpression(entry, parsedData, context);
		if (entry.Type == typeof(string))
		{
			CodeCastExpression codeCastExpression = new CodeCastExpression(typeof(string), codeExpression);
			CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression(EncodeMethod, codeCastExpression);
			codeExpression = codeMethodInvokeExpression;
		}
		return codeExpression;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
	{
		object obj = base.EvaluateExpression(target, entry, parsedData, context);
		if (entry.Type == typeof(string) && obj is string str)
		{
			return Encode(str);
		}
		return obj;
	}
}
