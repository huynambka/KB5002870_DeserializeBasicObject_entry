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

namespace Microsoft.SharePoint
{
	// Token: 0x020016CC RID: 5836
	[ExpressionPrefix("SPTokens")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPTokenExpressionBuilder : ExpressionBuilder
	{
		// Token: 0x0600ED90 RID: 60816 RVA: 0x005D144C File Offset: 0x005CF64C
		public static object GetEvalData(string expression)
		{
			if (string.IsNullOrEmpty(expression))
			{
				return expression;
			}
			SPWeb spweb = null;
			if (SPContext.Current == null)
			{
				ULS.SendTraceTag(905311U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Some tokens in '{0}' may resolve to String.Empty because SPContext.Current is null.", new object[] { expression });
			}
			else
			{
				spweb = SPContext.Current.Web;
				if (spweb == null)
				{
					ULS.SendTraceTag(905312U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Some tokens in '{0}' may resolve to String.Empty because SPContext.Current.Web is null.", new object[] { expression });
				}
			}
			bool flag = false;
			bool flag2 = false;
			IDictionary<string, SPTokenResolver.GetTokenValueCallback> dictionary = null;
			SPAppWebTokenContext spappWebTokenContext = new SPAppWebTokenContext(HttpContext.Current, spweb);
			for (int i = 0; i < expression.Length - 4; i++)
			{
				if ('~' == expression[i] && !flag)
				{
					flag = true;
					if (dictionary == null)
					{
						dictionary = new Dictionary<string, SPTokenResolver.GetTokenValueCallback>(24, StringComparer.Ordinal);
					}
					dictionary.Add("~appWebUrl", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetAppWebUrlTokenValue));
					dictionary.Add("~hostUrl", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetHostUrlTokenValue));
					dictionary.Add("~hostTitle", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetHostTitleTokenValue));
					dictionary.Add("~hostLogoUrl", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetHostLogoUrlTokenValue));
					dictionary.Add("~site", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetSiteTokenValue));
					dictionary.Add("~siteCollection", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetSiteCollectionTokenValue));
					dictionary.Add("~language", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetLanguageTokenValue));
					dictionary.Add("~layouts", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetLayoutsTokenValue));
					dictionary.Add("~controlTemplates", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetControlTemplatesTokenValue));
					dictionary.Add("~remoteAppUrl", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetRemoteAppUrlTokenValue));
					dictionary.Add("~appContextToken", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetAppContextTokenValue));
				}
				else if ('{' == expression[i] && !flag2)
				{
					flag2 = true;
					expression = expression.Replace("{StandardTokens}", spappWebTokenContext.GetStandardTokensTokenValue());
					if (dictionary == null)
					{
						dictionary = new Dictionary<string, SPTokenResolver.GetTokenValueCallback>(24, StringComparer.Ordinal);
					}
					dictionary.Add("{AppWebUrl}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetAppWebUrlTokenValue));
					dictionary.Add("{HostUrl}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetHostUrlTokenValue));
					dictionary.Add("{HostTitle}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetHostTitleTokenValue));
					dictionary.Add("{HostLogoUrl}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetHostLogoUrlTokenValue));
					dictionary.Add("{Site}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetSiteTokenValue));
					dictionary.Add("{SiteCollection}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetSiteCollectionTokenValue));
					dictionary.Add("{Language}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetLanguageTokenValue));
					dictionary.Add("{Layouts}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetLayoutsTokenValue));
					dictionary.Add("{ControlTemplates}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetControlTemplatesTokenValue));
					dictionary.Add("{RemoteAppUrl}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetRemoteAppUrlTokenValue));
					dictionary.Add("{AppContextToken}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetAppContextTokenValue));
					dictionary.Add("{ClientTag}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetClientTagTokenValue));
					dictionary.Add("{ProductNumber}", new SPTokenResolver.GetTokenValueCallback(spappWebTokenContext.GetProductNumberTokenValue));
				}
			}
			if (flag || flag2)
			{
				expression = SPTokenResolver.ResolveAndEncode(expression, dictionary);
			}
			return expression;
		}

		// Token: 0x170048B2 RID: 18610
		// (get) Token: 0x0600ED91 RID: 60817 RVA: 0x005D17B8 File Offset: 0x005CF9B8
		public override bool SupportsEvaluate
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x0600ED92 RID: 60818 RVA: 0x005D17BB File Offset: 0x005CF9BB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			if (entry == null)
			{
				throw new ArgumentNullException("entry");
			}
			return SPTokenExpressionBuilder.GetEvalData(entry.Expression);
		}

		// Token: 0x0600ED93 RID: 60819 RVA: 0x005D17D8 File Offset: 0x005CF9D8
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
			CodeExpression[] array = new CodeExpression[]
			{
				new CodePrimitiveExpression(entry.Expression.Trim())
			};
			return new CodeCastExpression(propertyDescriptor.PropertyType, new CodeMethodInvokeExpression(new CodeTypeReferenceExpression(base.GetType()), "GetEvalData", array));
		}
	}
}
