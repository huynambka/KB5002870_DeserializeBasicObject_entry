using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class FieldAccessorMethodGenerator
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct IFieldAccessorConstants
	{
		public const string GetMethodName = "GetFieldValue";

		public const string SetMethodName = "SetFieldValue";

		public const string FieldNameParameter = "fieldName";

		public const string FieldNameParameterType = "System.String";

		public const string FieldValueParameter = "fieldValue";

		public const string FieldValueParameterType = "System.Object";

		public const string ReturnValueParameter = "returnValue";

		public const string ReturnValueParameterType = "System.Object";
	}

	private string proxyNamespace;

	private CodeTypeDeclaration codeTypeDeclaration;

	private IDictionary<string, bool> proxyDefinedEnums;

	private IDictionary<string, CodeTypeDeclaration> fieldCodeTypeDeclarations;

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
			proxyDefinedEnums = new Dictionary<string, bool>(1);
		}
		else
		{
			proxyDefinedEnums = proxyEnums;
		}
		proxyNamespace = pNamespace;
		codeTypeDeclaration = codeTypeDecl;
		fieldCodeTypeDeclarations = fcTypeDeclarations;
	}

	public CodeTypeReference GetInterface()
	{
		return new CodeTypeReference(typeof(IFieldAccessor).FullName);
	}

	public CodeMemberMethod GenerateSetFieldMethod()
	{
		CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
		codeMemberMethod.Name = typeof(IFieldAccessor).FullName + ".SetFieldValue";
		codeMemberMethod.Attributes = MemberAttributes.AccessMask;
		codeMemberMethod.Parameters.Add(new CodeParameterDeclarationExpression("System.String", "fieldName"));
		codeMemberMethod.Parameters.Add(new CodeParameterDeclarationExpression("System.Object", "fieldValue"));
		CodeConditionStatement conditionStatement = GetConditionStatement(codeTypeDeclaration, isGetMethod: false);
		if (conditionStatement != null)
		{
			codeMemberMethod.Statements.Add(conditionStatement);
		}
		else
		{
			codeMemberMethod.Statements.Add(GetFieldNotFoundStatement());
		}
		return codeMemberMethod;
	}

	public CodeMemberMethod GenerateGetFieldMethod()
	{
		CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
		codeMemberMethod.Name = typeof(IFieldAccessor).FullName + ".GetFieldValue";
		codeMemberMethod.Attributes = MemberAttributes.AccessMask;
		codeMemberMethod.ReturnType = new CodeTypeReference("System.Object");
		codeMemberMethod.Parameters.Add(new CodeParameterDeclarationExpression("System.String", "fieldName"));
		codeMemberMethod.Statements.Add(new CodeVariableDeclarationStatement(Type.GetType("System.Object"), "returnValue"));
		CodeConditionStatement conditionStatement = GetConditionStatement(codeTypeDeclaration, isGetMethod: true);
		if (conditionStatement != null)
		{
			codeMemberMethod.Statements.Add(conditionStatement);
		}
		else
		{
			codeMemberMethod.Statements.Add(GetFieldNotFoundStatement());
		}
		codeMemberMethod.Statements.Add(new CodeMethodReturnStatement(new CodeArgumentReferenceExpression("returnValue")));
		return codeMemberMethod;
	}

	private static CodeStatement GetFieldNotFoundStatement()
	{
		return new CodeThrowExceptionStatement(new CodeObjectCreateExpression(new CodeTypeReference(typeof(ArgumentException)), new CodePrimitiveExpression("fieldName")));
	}

	private CodeConditionStatement GetConditionStatement(CodeTypeDeclaration proxyTypeDeclaration, bool isGetMethod)
	{
		CodeConditionStatement parentConditionStatement = null;
		GetConditionStatementRecursive(proxyTypeDeclaration, isGetMethod, ref parentConditionStatement);
		return parentConditionStatement;
	}

	private void GetConditionStatementRecursive(CodeTypeDeclaration localCodeTypeDeclaration, bool isGetMethod, ref CodeConditionStatement parentConditionStatement)
	{
		CodeTypeReferenceCollection baseTypes = localCodeTypeDeclaration.BaseTypes;
		foreach (CodeTypeReference item in baseTypes)
		{
			CodeTypeDeclaration codeTypeDeclaration = RetreiveAlreadyGeneratedCtdIfAny(item);
			if (codeTypeDeclaration != null)
			{
				GetConditionStatementRecursive(codeTypeDeclaration, isGetMethod, ref parentConditionStatement);
			}
		}
		CodeTypeMemberCollection members = localCodeTypeDeclaration.Members;
		foreach (CodeTypeMember item2 in members)
		{
			if (!(item2 is CodeMemberProperty codeMemberProperty))
			{
				continue;
			}
			CodeConditionStatement codeConditionStatement = new CodeConditionStatement();
			string value = string.Format(CultureInfo.InvariantCulture, "{0} ==\"{1}\"", new object[2] { "fieldName", codeMemberProperty.Name });
			codeConditionStatement.Condition = new CodeSnippetExpression(value);
			CodeStatement codeStatement = null;
			if (isGetMethod)
			{
				codeStatement = new CodeAssignStatement(new CodeSnippetExpression("returnValue"), new CodeVariableReferenceExpression(codeMemberProperty.Name));
			}
			else
			{
				codeStatement = new CodeAssignStatement(new CodeVariableReferenceExpression(codeMemberProperty.Name), new CodeCastExpression(codeMemberProperty.Type, new CodeSnippetExpression("fieldValue")));
				CodeConditionStatement codeConditionStatement2 = new CodeConditionStatement();
				codeConditionStatement2.Condition = new CodeSnippetExpression(string.Format(CultureInfo.InvariantCulture, "{0} == null", new object[1] { "fieldValue" }));
				if (IsNullable(codeMemberProperty))
				{
					codeConditionStatement2.TrueStatements.Add(new CodeAssignStatement(new CodeVariableReferenceExpression(codeMemberProperty.Name), new CodeSnippetExpression("null")));
				}
				else
				{
					CodeExpression toThrow = new CodeObjectCreateExpression(new CodeTypeReference(typeof(ArgumentNullException)), new CodePrimitiveExpression(codeMemberProperty.Name));
					CodeThrowExceptionStatement value2 = new CodeThrowExceptionStatement(toThrow);
					codeConditionStatement2.TrueStatements.Add(value2);
				}
				codeConditionStatement2.FalseStatements.Add(new CodeAssignStatement(new CodeVariableReferenceExpression(codeMemberProperty.Name), new CodeCastExpression(codeMemberProperty.Type, new CodeSnippetExpression("fieldValue"))));
				codeStatement = codeConditionStatement2;
			}
			codeConditionStatement.TrueStatements.Add(codeStatement);
			if (parentConditionStatement == null)
			{
				codeConditionStatement.FalseStatements.Add(GetFieldNotFoundStatement());
				parentConditionStatement = codeConditionStatement;
			}
			else
			{
				codeConditionStatement.FalseStatements.Add(parentConditionStatement);
				parentConditionStatement = codeConditionStatement;
			}
		}
	}

	private bool IsNullable(CodeMemberProperty memberProperty)
	{
		CodeTypeReference type = memberProperty.Type;
		if (type.ArrayRank > 0)
		{
			return true;
		}
		if (IsProxyDefinedEnum(type))
		{
			return false;
		}
		Type type2 = Type.GetType(type.BaseType);
		if (type2 == null)
		{
			return true;
		}
		if (!type2.IsValueType)
		{
			return true;
		}
		if (type2 == typeof(Nullable<>))
		{
			return true;
		}
		return false;
	}

	private CodeTypeDeclaration RetreiveAlreadyGeneratedCtdIfAny(CodeTypeReference reference)
	{
		string key = FieldAccessorModifier.RetrieveBaseTypeName(proxyNamespace, reference.BaseType);
		if (fieldCodeTypeDeclarations.ContainsKey(key))
		{
			return fieldCodeTypeDeclarations[key];
		}
		return null;
	}

	private bool IsProxyDefinedEnum(CodeTypeReference reference)
	{
		string key = FieldAccessorModifier.RetrieveBaseTypeName(proxyNamespace, reference.BaseType);
		return proxyDefinedEnums.ContainsKey(key);
	}
}
