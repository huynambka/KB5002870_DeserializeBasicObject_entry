using System;
using System.Web;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026EF RID: 9967
	internal sealed class CalculationEngine
	{
		// Token: 0x0601800D RID: 98317 RVA: 0x00914522 File Offset: 0x00912722
		private CalculationEngine()
		{
		}

		// Token: 0x170073F3 RID: 29683
		// (get) Token: 0x0601800E RID: 98318 RVA: 0x0091452A File Offset: 0x0091272A
		internal static CalculationEngine Default
		{
			get
			{
				return CalculationEngine.s_defaultInstance;
			}
		}

		// Token: 0x0601800F RID: 98319 RVA: 0x00914534 File Offset: 0x00912734
		internal bool GetAbstractSyntaxTree(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack)
		{
			SPRequest request = CalculationEngine.GetRequest();
			bool flag = false;
			try
			{
				request.GetAbstractSyntaxTree(expression, (uint)lcidDataLocale, callBack);
				flag = true;
			}
			catch (SPException ex)
			{
				flag = false;
				uint errorCode = (uint)ex.ErrorCode;
				if (errorCode != 3758358573U)
				{
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06018010 RID: 98320 RVA: 0x00914580 File Offset: 0x00912780
		internal bool EvaluateExpression(string expression, int lcidDataLocale, int lcidCollationLocale, AbstractSyntaxTreeCallback callBack)
		{
			SPRequest request = CalculationEngine.GetRequest();
			bool flag = false;
			try
			{
				request.EvaluateExpression(expression, (uint)lcidDataLocale, (uint)lcidCollationLocale, callBack);
				flag = true;
			}
			catch (SPException ex)
			{
				flag = false;
				int errorCode = ex.ErrorCode;
				int num = errorCode;
				if (num <= -520077296)
				{
					if (num == -520077311 || num == -520077296)
					{
						goto IL_005E;
					}
				}
				else if (num == -520077280 || num == -520077264 || num == -520077248)
				{
					goto IL_005E;
				}
				throw;
				IL_005E:;
			}
			return flag;
		}

		// Token: 0x06018011 RID: 98321 RVA: 0x00914600 File Offset: 0x00912800
		internal bool TranslateExpressionToScript(string expression, int lcidLocale, AbstractSyntaxTreeCallback callBack, out string script)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06018012 RID: 98322 RVA: 0x00914608 File Offset: 0x00912808
		private static SPRequest GetRequest()
		{
			if (HttpContext.Current == null)
			{
				throw new NullReferenceException();
			}
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			return contextWeb.Request;
		}

		// Token: 0x0400F478 RID: 62584
		private static CalculationEngine s_defaultInstance = new CalculationEngine();
	}
}
