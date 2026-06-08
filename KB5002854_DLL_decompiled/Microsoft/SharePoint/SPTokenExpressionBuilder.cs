using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.Compilation;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ExpressionPrefix("SPTokens")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPTokenExpressionBuilder : ExpressionBuilder
{
	public override bool SupportsEvaluate
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public static object GetEvalData(string expression)
	{
		if (string.IsNullOrEmpty(expression))
		{
			return expression;
		}
		SPWeb sPWeb = null;
		if (SPContext.Current == null)
		{
			ULS.SendTraceTag(905311u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Some tokens in '{0}' may resolve to String.Empty because SPContext.Current is null.", expression);
		}
		else
		{
			sPWeb = SPContext.Current.Web;
			if (sPWeb == null)
			{
				ULS.SendTraceTag(905312u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Some tokens in '{0}' may resolve to String.Empty because SPContext.Current.Web is null.", expression);
			}
		}
		bool flag = false;
		bool flag2 = false;
		IDictionary<string, SPTokenResolver.GetTokenValueCallback> dictionary = null;
		SPAppWebTokenContext sPAppWebTokenContext = new SPAppWebTokenContext(HttpContext.Current, sPWeb);
		for (int i = 0; i < expression.Length - 4; i++)
		{
			if ('~' == expression[i] && !flag)
			{
				flag = true;
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, SPTokenResolver.GetTokenValueCallback>(24, StringComparer.Ordinal);
				}
				dictionary.Add("~appWebUrl", sPAppWebTokenContext.GetAppWebUrlTokenValue);
				dictionary.Add("~hostUrl", sPAppWebTokenContext.GetHostUrlTokenValue);
				dictionary.Add("~hostTitle", sPAppWebTokenContext.GetHostTitleTokenValue);
				dictionary.Add("~hostLogoUrl", sPAppWebTokenContext.GetHostLogoUrlTokenValue);
				dictionary.Add("~site", sPAppWebTokenContext.GetSiteTokenValue);
				dictionary.Add("~siteCollection", sPAppWebTokenContext.GetSiteCollectionTokenValue);
				dictionary.Add("~language", sPAppWebTokenContext.GetLanguageTokenValue);
				dictionary.Add("~layouts", sPAppWebTokenContext.GetLayoutsTokenValue);
				dictionary.Add("~controlTemplates", sPAppWebTokenContext.GetControlTemplatesTokenValue);
				dictionary.Add("~remoteAppUrl", sPAppWebTokenContext.GetRemoteAppUrlTokenValue);
				dictionary.Add("~appContextToken", sPAppWebTokenContext.GetAppContextTokenValue);
			}
			else if ('{' == expression[i] && !flag2)
			{
				flag2 = true;
				expression = expression.Replace("{StandardTokens}", sPAppWebTokenContext.GetStandardTokensTokenValue());
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, SPTokenResolver.GetTokenValueCallback>(24, StringComparer.Ordinal);
				}
				dictionary.Add("{AppWebUrl}", sPAppWebTokenContext.GetAppWebUrlTokenValue);
				dictionary.Add("{HostUrl}", sPAppWebTokenContext.GetHostUrlTokenValue);
				dictionary.Add("{HostTitle}", sPAppWebTokenContext.GetHostTitleTokenValue);
				dictionary.Add("{HostLogoUrl}", sPAppWebTokenContext.GetHostLogoUrlTokenValue);
				dictionary.Add("{Site}", sPAppWebTokenContext.GetSiteTokenValue);
				dictionary.Add("{SiteCollection}", sPAppWebTokenContext.GetSiteCollectionTokenValue);
				dictionary.Add("{Language}", sPAppWebTokenContext.GetLanguageTokenValue);
				dictionary.Add("{Layouts}", sPAppWebTokenContext.GetLayoutsTokenValue);
				dictionary.Add("{ControlTemplates}", sPAppWebTokenContext.GetControlTemplatesTokenValue);
				dictionary.Add("{RemoteAppUrl}", sPAppWebTokenContext.GetRemoteAppUrlTokenValue);
				dictionary.Add("{AppContextToken}", sPAppWebTokenContext.GetAppContextTokenValue);
				dictionary.Add("{ClientTag}", sPAppWebTokenContext.GetClientTagTokenValue);
				dictionary.Add("{ProductNumber}", sPAppWebTokenContext.GetProductNumberTokenValue);
			}
		}
		if (flag || flag2)
		{
			expression = SPTokenResolver.ResolveAndEncode(expression, dictionary);
		}
		return expression;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		return GetEvalData(entry.Expression);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		if (entry.Expression == null)
		{
			throw new InvalidOperationException("entry.Expression");
		}
		Type declaringType = entry.DeclaringType;
		PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(declaringType)[entry.PropertyInfo.Name];
		CodeExpression[] parameters = new CodeExpression[1]
		{
			new CodePrimitiveExpression(entry.Expression.Trim())
		};
		return new CodeCastExpression(propertyDescriptor.PropertyType, new CodeMethodInvokeExpression(new CodeTypeReferenceExpression(GetType()), "GetEvalData", parameters));
	}
}
