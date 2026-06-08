using System;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026DE RID: 9950
	internal class AbstractSyntaxTreeExternalFunction
	{
		// Token: 0x170073DE RID: 29662
		// (get) Token: 0x06017F91 RID: 98193 RVA: 0x00911470 File Offset: 0x0090F670
		// (set) Token: 0x06017F92 RID: 98194 RVA: 0x00911478 File Offset: 0x0090F678
		internal string Name
		{
			get
			{
				return this.m_functionName;
			}
			set
			{
				this.m_functionName = value;
			}
		}

		// Token: 0x170073DF RID: 29663
		// (get) Token: 0x06017F93 RID: 98195 RVA: 0x00911481 File Offset: 0x0090F681
		// (set) Token: 0x06017F94 RID: 98196 RVA: 0x00911489 File Offset: 0x0090F689
		internal int RequiredArgumentCount
		{
			get
			{
				return this.m_requiredArgumentsCount;
			}
			set
			{
				this.m_requiredArgumentsCount = value;
			}
		}

		// Token: 0x170073E0 RID: 29664
		// (get) Token: 0x06017F95 RID: 98197 RVA: 0x00911492 File Offset: 0x0090F692
		// (set) Token: 0x06017F96 RID: 98198 RVA: 0x0091149A File Offset: 0x0090F69A
		internal int OptionalArgumentCount
		{
			get
			{
				return this.m_optionalArgumentsCount;
			}
			set
			{
				this.m_optionalArgumentsCount = value;
			}
		}

		// Token: 0x170073E1 RID: 29665
		// (get) Token: 0x06017F97 RID: 98199 RVA: 0x009114A3 File Offset: 0x0090F6A3
		// (set) Token: 0x06017F98 RID: 98200 RVA: 0x009114AB File Offset: 0x0090F6AB
		internal AstNodeTypeInformation ReturnTypeInformation
		{
			get
			{
				return this.m_returnTypeInformation;
			}
			set
			{
				this.m_returnTypeInformation = value;
			}
		}

		// Token: 0x170073E2 RID: 29666
		// (get) Token: 0x06017F99 RID: 98201 RVA: 0x009114B4 File Offset: 0x0090F6B4
		// (set) Token: 0x06017F9A RID: 98202 RVA: 0x009114BC File Offset: 0x0090F6BC
		internal AbstractSyntaxTreeExternalFunction.FunctionCallback Callback
		{
			get
			{
				return this.m_functionCallback;
			}
			set
			{
				this.m_functionCallback = value;
			}
		}

		// Token: 0x06017F9B RID: 98203 RVA: 0x009114C5 File Offset: 0x0090F6C5
		internal bool GetValue(object[] arguments, out CalcAstEvaluateType type, out object result)
		{
			return this.Callback(arguments, out type, out result);
		}

		// Token: 0x0400F3C0 RID: 62400
		internal const int UnlimitedOptionalArgumentsCount = -1;

		// Token: 0x0400F3C1 RID: 62401
		private string m_functionName;

		// Token: 0x0400F3C2 RID: 62402
		private int m_requiredArgumentsCount;

		// Token: 0x0400F3C3 RID: 62403
		private int m_optionalArgumentsCount;

		// Token: 0x0400F3C4 RID: 62404
		private AstNodeTypeInformation m_returnTypeInformation;

		// Token: 0x0400F3C5 RID: 62405
		private AbstractSyntaxTreeExternalFunction.FunctionCallback m_functionCallback;

		// Token: 0x020026DF RID: 9951
		// (Invoke) Token: 0x06017F9E RID: 98206
		internal delegate bool FunctionCallback(object[] arguments, out CalcAstEvaluateType type, out object result);
	}
}
