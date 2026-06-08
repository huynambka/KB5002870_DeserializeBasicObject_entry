using System;
using System.CodeDom;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Compilation;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ExpressionEditor(typeof(SPUrlExpressionEditor))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUrlExpressionBuilder : ExpressionBuilder
{
	public override bool SupportsEvaluate
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object ParseExpression(string expression, Type propertyType, ExpressionBuilderContext context)
	{
		CommonUtilities.ConfirmNotNull(expression, "expression");
		return EvaluateUrlExpression(expression);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
	{
		CommonUtilities.ConfirmNotNull(entry, "entry");
		return EvaluateUrlExpression(entry.Expression);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
	{
		CommonUtilities.ConfirmNotNull(entry, "entry");
		CommonUtilities.ConfirmNotNull(entry.Expression, "entry.Expression");
		CodeExpression codeExpression = new CodeMethodInvokeExpression(parameters: new CodeExpression[1]
		{
			new CodePrimitiveExpression(entry.Expression.Trim())
		}, targetObject: new CodeTypeReferenceExpression(GetType()), methodName: "EvaluateUrlExpression");
		if (entry.PropertyInfo != null)
		{
			Type declaringType = entry.DeclaringType;
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(declaringType)[entry.PropertyInfo.Name];
			codeExpression = new CodeCastExpression(propertyDescriptor.PropertyType, codeExpression);
		}
		return codeExpression;
	}

	public static object EvaluateUrlExpression(string expression)
	{
		string text = SPUtility.GetServerRelativeUrlFromPrefixedUrl(expression);
		checked
		{
			for (int num = text.IndexOf("~language", 0, StringComparison.OrdinalIgnoreCase); num > 0; num = text.IndexOf("~language", 0, StringComparison.OrdinalIgnoreCase))
			{
				StringBuilder stringBuilder = new StringBuilder(text.Substring(0, num));
				CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
				stringBuilder.Append(currentUICulture.Name);
				if (num + 9 < text.Length)
				{
					stringBuilder.Append(text.Substring(num + 9));
				}
				text = stringBuilder.ToString();
			}
			return text;
		}
	}
}
