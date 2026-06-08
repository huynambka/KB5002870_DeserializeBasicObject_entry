using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Workflow.Activities.Rules;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

public class WorkflowCodeTypeReferenceExpression : CodeTypeReferenceExpression, IRuleExpression
{
	private string name;

	private List<AuthorizedType> m_authorizedTypes = null;

	public string QualifiedName
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	private List<AuthorizedType> AuthorizedTypes
	{
		get
		{
			if (m_authorizedTypes == null)
			{
				m_authorizedTypes = SPWorkflowManager.GetAuthorizedTypesNoSite("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
			}
			return m_authorizedTypes;
		}
	}

	public WorkflowCodeTypeReferenceExpression()
	{
	}

	public WorkflowCodeTypeReferenceExpression(string qualifiedName)
		: base(qualifiedName)
	{
		name = qualifiedName;
	}

	public WorkflowCodeTypeReferenceExpression(Type type)
		: base(type)
	{
		name = type.AssemblyQualifiedName;
	}

	public void AnalyzeUsage(RuleAnalysis analysis, bool isRead, bool isWritten, RulePathQualifier qualifier)
	{
	}

	public CodeExpression Clone()
	{
		return new WorkflowCodeTypeReferenceExpression(name);
	}

	public void Decompile(StringBuilder stringBuilder, CodeExpression parentExpression)
	{
		stringBuilder.Append(GetType().Name);
		stringBuilder.Append("(\"");
		stringBuilder.Append(name);
		stringBuilder.Append("\")");
	}

	public RuleExpressionResult Evaluate(RuleExecution execution)
	{
		return new RuleLiteralResult(System.Type.GetType(name));
	}

	public bool Match(CodeExpression expression)
	{
		WorkflowCodeTypeReferenceExpression workflowCodeTypeReferenceExpression = expression as WorkflowCodeTypeReferenceExpression;
		return name == workflowCodeTypeReferenceExpression.name;
	}

	public RuleExpressionInfo Validate(RuleValidation validation, bool isWritten)
	{
		if (name == null)
		{
			ValidationError item = new ValidationError("WorkflowCodeTypeReferenceExpression must have a type specified", 0);
			validation.Errors.Add(item);
			return null;
		}
		if (isWritten)
		{
			ValidationError item = new ValidationError("Can't write to WorkflowCodeTypeReferenceExpression", 0);
			validation.Errors.Add(item);
			return null;
		}
		bool flag = true;
		int num = name.IndexOf('\0');
		name = ((num >= 0) ? name.Substring(0, num) : name);
		Type type = System.Type.GetType(name);
		string strB = "Microsoft.SharePoint.WorkflowActions.Helper, Microsoft.SharePoint.WorkflowActions, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
		bool flag2 = false;
		if (type == null)
		{
			ValidationError item = new ValidationError(string.Format(CultureInfo.InvariantCulture, "Couldn't find type {0} for WorkflowCodeTypeReferenceExpression", new object[1] { name }), 0);
			validation.Errors.Add(item);
			return null;
		}
		name = type.AssemblyQualifiedName;
		if (AuthorizedTypes != null)
		{
			flag = false;
			foreach (AuthorizedType authorizedType in AuthorizedTypes)
			{
				Match match = authorizedType.RegularExpression.Match(name);
				if (match.Success && match.Value.Length == name.Length)
				{
					if (string.Compare(name, strB, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag2 = true;
					}
					flag = string.Compare(bool.TrueString, authorizedType.Authorized, StringComparison.OrdinalIgnoreCase) == 0;
					if (!flag)
					{
						break;
					}
				}
			}
		}
		if (!flag2 && !flag)
		{
			flag = string.Compare(name, strB, StringComparison.OrdinalIgnoreCase) == 0;
		}
		if (!flag)
		{
			ValidationError item = new ValidationError("The type: \"" + name + "\" is not authorized for use in Workflow Rules or Conditions", 363);
			validation.Errors.Add(item);
			return null;
		}
		return new RuleExpressionInfo(type);
	}
}
