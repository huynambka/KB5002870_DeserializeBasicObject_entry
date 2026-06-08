using System;
using System.CodeDom;
using System.Security.Permissions;
using System.Web;
using System.Web.Compilation;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014B6 RID: 5302
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class SPEncodedResourceExpressionBuilder : SPResourceExpressionBuilder
	{
		// Token: 0x170041AF RID: 16815
		// (get) Token: 0x0600D6D7 RID: 54999
		protected abstract CodeMethodReferenceExpression EncodeMethod { get; }

		// Token: 0x0600D6D8 RID: 55000
		protected abstract string Encode(string str);

		// Token: 0x0600D6D9 RID: 55001 RVA: 0x0054E620 File Offset: 0x0054C820
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			CodeExpression codeExpression = base.GetCodeExpression(entry, parsedData, context);
			if (entry.Type == typeof(string))
			{
				CodeCastExpression codeCastExpression = new CodeCastExpression(typeof(string), codeExpression);
				CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression(this.EncodeMethod, new CodeExpression[] { codeCastExpression });
				codeExpression = codeMethodInvokeExpression;
			}
			return codeExpression;
		}

		// Token: 0x0600D6DA RID: 55002 RVA: 0x0054E67C File Offset: 0x0054C87C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			object obj = base.EvaluateExpression(target, entry, parsedData, context);
			if (entry.Type == typeof(string))
			{
				string text = obj as string;
				if (text != null)
				{
					return this.Encode(text);
				}
			}
			return obj;
		}
	}
}
