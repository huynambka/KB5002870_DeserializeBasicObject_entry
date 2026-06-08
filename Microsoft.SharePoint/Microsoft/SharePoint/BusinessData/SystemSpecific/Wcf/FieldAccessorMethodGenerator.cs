using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037AA RID: 14250
	internal class FieldAccessorMethodGenerator
	{
		// Token: 0x06020FED RID: 135149 RVA: 0x00B6F8C0 File Offset: 0x00B6DAC0
		public FieldAccessorMethodGenerator(string pNamespace, CodeTypeDeclaration codeTypeDecl, IDictionary<string, bool> proxyEnums, IDictionary<string, CodeTypeDeclaration> fcTypeDeclarations)
		{
			if (pNamespace == null)
			{
				throw new ArgumentNullException("pNamespace");
			}
			if (codeTypeDecl == null)
			{
				throw new ArgumentNullException("codeTypeDecl");
			}
			if (fcTypeDeclarations == null)
			{
				throw new ArgumentNullException("fcTypeDeclarations");
			}
			if (proxyEnums == null)
			{
				this.proxyDefinedEnums = new Dictionary<string, bool>(1);
			}
			else
			{
				this.proxyDefinedEnums = proxyEnums;
			}
			this.proxyNamespace = pNamespace;
			this.codeTypeDeclaration = codeTypeDecl;
			this.fieldCodeTypeDeclarations = fcTypeDeclarations;
		}

		// Token: 0x06020FEE RID: 135150 RVA: 0x00B6F92C File Offset: 0x00B6DB2C
		public CodeTypeReference GetInterface()
		{
			return new CodeTypeReference(typeof(IFieldAccessor).FullName);
		}

		// Token: 0x06020FEF RID: 135151 RVA: 0x00B6F944 File Offset: 0x00B6DB44
		public CodeMemberMethod GenerateSetFieldMethod()
		{
			CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
			codeMemberMethod.Name = typeof(IFieldAccessor).FullName + ".SetFieldValue";
			codeMemberMethod.Attributes = MemberAttributes.AccessMask;
			codeMemberMethod.Parameters.Add(new CodeParameterDeclarationExpression("System.String", "fieldName"));
			codeMemberMethod.Parameters.Add(new CodeParameterDeclarationExpression("System.Object", "fieldValue"));
			CodeConditionStatement conditionStatement = this.GetConditionStatement(this.codeTypeDeclaration, false);
			if (conditionStatement != null)
			{
				codeMemberMethod.Statements.Add(conditionStatement);
			}
			else
			{
				codeMemberMethod.Statements.Add(FieldAccessorMethodGenerator.GetFieldNotFoundStatement());
			}
			return codeMemberMethod;
		}

		// Token: 0x06020FF0 RID: 135152 RVA: 0x00B6F9EC File Offset: 0x00B6DBEC
		public CodeMemberMethod GenerateGetFieldMethod()
		{
			CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
			codeMemberMethod.Name = typeof(IFieldAccessor).FullName + ".GetFieldValue";
			codeMemberMethod.Attributes = MemberAttributes.AccessMask;
			codeMemberMethod.ReturnType = new CodeTypeReference("System.Object");
			codeMemberMethod.Parameters.Add(new CodeParameterDeclarationExpression("System.String", "fieldName"));
			codeMemberMethod.Statements.Add(new CodeVariableDeclarationStatement(Type.GetType("System.Object"), "returnValue"));
			CodeConditionStatement conditionStatement = this.GetConditionStatement(this.codeTypeDeclaration, true);
			if (conditionStatement != null)
			{
				codeMemberMethod.Statements.Add(conditionStatement);
			}
			else
			{
				codeMemberMethod.Statements.Add(FieldAccessorMethodGenerator.GetFieldNotFoundStatement());
			}
			codeMemberMethod.Statements.Add(new CodeMethodReturnStatement(new CodeArgumentReferenceExpression("returnValue")));
			return codeMemberMethod;
		}

		// Token: 0x06020FF1 RID: 135153 RVA: 0x00B6FAC4 File Offset: 0x00B6DCC4
		private static CodeStatement GetFieldNotFoundStatement()
		{
			return new CodeThrowExceptionStatement(new CodeObjectCreateExpression(new CodeTypeReference(typeof(ArgumentException)), new CodeExpression[]
			{
				new CodePrimitiveExpression("fieldName")
			}));
		}

		// Token: 0x06020FF2 RID: 135154 RVA: 0x00B6FB00 File Offset: 0x00B6DD00
		private CodeConditionStatement GetConditionStatement(CodeTypeDeclaration proxyTypeDeclaration, bool isGetMethod)
		{
			CodeConditionStatement codeConditionStatement = null;
			this.GetConditionStatementRecursive(proxyTypeDeclaration, isGetMethod, ref codeConditionStatement);
			return codeConditionStatement;
		}

		// Token: 0x06020FF3 RID: 135155 RVA: 0x00B6FB1C File Offset: 0x00B6DD1C
		private void GetConditionStatementRecursive(CodeTypeDeclaration localCodeTypeDeclaration, bool isGetMethod, ref CodeConditionStatement parentConditionStatement)
		{
			CodeTypeReferenceCollection baseTypes = localCodeTypeDeclaration.BaseTypes;
			foreach (object obj in baseTypes)
			{
				CodeTypeReference codeTypeReference = (CodeTypeReference)obj;
				CodeTypeDeclaration codeTypeDeclaration = this.RetreiveAlreadyGeneratedCtdIfAny(codeTypeReference);
				if (codeTypeDeclaration != null)
				{
					this.GetConditionStatementRecursive(codeTypeDeclaration, isGetMethod, ref parentConditionStatement);
				}
			}
			CodeTypeMemberCollection members = localCodeTypeDeclaration.Members;
			foreach (object obj2 in members)
			{
				CodeTypeMember codeTypeMember = (CodeTypeMember)obj2;
				CodeMemberProperty codeMemberProperty = codeTypeMember as CodeMemberProperty;
				if (codeMemberProperty != null)
				{
					CodeConditionStatement codeConditionStatement = new CodeConditionStatement();
					string text = string.Format(CultureInfo.InvariantCulture, "{0} ==\"{1}\"", new object[] { "fieldName", codeMemberProperty.Name });
					codeConditionStatement.Condition = new CodeSnippetExpression(text);
					CodeStatement codeStatement;
					if (isGetMethod)
					{
						codeStatement = new CodeAssignStatement(new CodeSnippetExpression("returnValue"), new CodeVariableReferenceExpression(codeMemberProperty.Name));
					}
					else
					{
						codeStatement = new CodeAssignStatement(new CodeVariableReferenceExpression(codeMemberProperty.Name), new CodeCastExpression(codeMemberProperty.Type, new CodeSnippetExpression("fieldValue")));
						CodeConditionStatement codeConditionStatement2 = new CodeConditionStatement();
						codeConditionStatement2.Condition = new CodeSnippetExpression(string.Format(CultureInfo.InvariantCulture, "{0} == null", new object[] { "fieldValue" }));
						if (this.IsNullable(codeMemberProperty))
						{
							codeConditionStatement2.TrueStatements.Add(new CodeAssignStatement(new CodeVariableReferenceExpression(codeMemberProperty.Name), new CodeSnippetExpression("null")));
						}
						else
						{
							CodeExpression codeExpression = new CodeObjectCreateExpression(new CodeTypeReference(typeof(ArgumentNullException)), new CodeExpression[]
							{
								new CodePrimitiveExpression(codeMemberProperty.Name)
							});
							CodeThrowExceptionStatement codeThrowExceptionStatement = new CodeThrowExceptionStatement(codeExpression);
							codeConditionStatement2.TrueStatements.Add(codeThrowExceptionStatement);
						}
						codeConditionStatement2.FalseStatements.Add(new CodeAssignStatement(new CodeVariableReferenceExpression(codeMemberProperty.Name), new CodeCastExpression(codeMemberProperty.Type, new CodeSnippetExpression("fieldValue"))));
						codeStatement = codeConditionStatement2;
					}
					codeConditionStatement.TrueStatements.Add(codeStatement);
					if (parentConditionStatement == null)
					{
						codeConditionStatement.FalseStatements.Add(FieldAccessorMethodGenerator.GetFieldNotFoundStatement());
						parentConditionStatement = codeConditionStatement;
					}
					else
					{
						codeConditionStatement.FalseStatements.Add(parentConditionStatement);
						parentConditionStatement = codeConditionStatement;
					}
				}
			}
		}

		// Token: 0x06020FF4 RID: 135156 RVA: 0x00B6FDC0 File Offset: 0x00B6DFC0
		private bool IsNullable(CodeMemberProperty memberProperty)
		{
			CodeTypeReference type = memberProperty.Type;
			if (type.ArrayRank > 0)
			{
				return true;
			}
			if (this.IsProxyDefinedEnum(type))
			{
				return false;
			}
			Type type2 = Type.GetType(type.BaseType);
			return type2 == null || !type2.IsValueType || type2 == typeof(Nullable<>);
		}

		// Token: 0x06020FF5 RID: 135157 RVA: 0x00B6FE20 File Offset: 0x00B6E020
		private CodeTypeDeclaration RetreiveAlreadyGeneratedCtdIfAny(CodeTypeReference reference)
		{
			string text = FieldAccessorModifier.RetrieveBaseTypeName(this.proxyNamespace, reference.BaseType);
			if (this.fieldCodeTypeDeclarations.ContainsKey(text))
			{
				return this.fieldCodeTypeDeclarations[text];
			}
			return null;
		}

		// Token: 0x06020FF6 RID: 135158 RVA: 0x00B6FE5C File Offset: 0x00B6E05C
		private bool IsProxyDefinedEnum(CodeTypeReference reference)
		{
			string text = FieldAccessorModifier.RetrieveBaseTypeName(this.proxyNamespace, reference.BaseType);
			return this.proxyDefinedEnums.ContainsKey(text);
		}

		// Token: 0x0401AC05 RID: 109573
		private string proxyNamespace;

		// Token: 0x0401AC06 RID: 109574
		private CodeTypeDeclaration codeTypeDeclaration;

		// Token: 0x0401AC07 RID: 109575
		private IDictionary<string, bool> proxyDefinedEnums;

		// Token: 0x0401AC08 RID: 109576
		private IDictionary<string, CodeTypeDeclaration> fieldCodeTypeDeclarations;

		// Token: 0x020037AB RID: 14251
		private struct IFieldAccessorConstants
		{
			// Token: 0x0401AC09 RID: 109577
			public const string GetMethodName = "GetFieldValue";

			// Token: 0x0401AC0A RID: 109578
			public const string SetMethodName = "SetFieldValue";

			// Token: 0x0401AC0B RID: 109579
			public const string FieldNameParameter = "fieldName";

			// Token: 0x0401AC0C RID: 109580
			public const string FieldNameParameterType = "System.String";

			// Token: 0x0401AC0D RID: 109581
			public const string FieldValueParameter = "fieldValue";

			// Token: 0x0401AC0E RID: 109582
			public const string FieldValueParameterType = "System.Object";

			// Token: 0x0401AC0F RID: 109583
			public const string ReturnValueParameter = "returnValue";

			// Token: 0x0401AC10 RID: 109584
			public const string ReturnValueParameterType = "System.Object";
		}
	}
}
