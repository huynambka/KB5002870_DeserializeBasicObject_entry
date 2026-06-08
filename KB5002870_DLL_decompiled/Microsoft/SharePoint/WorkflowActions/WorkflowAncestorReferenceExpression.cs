using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Workflow.Activities.Rules;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

public class WorkflowAncestorReferenceExpression : CodeExpression, IRuleExpression
{
	private string _typeName;

	private string _ancestorName;

	private List<AuthorizedType> m_authorizedTypes = null;

	public string QualifiedTypeName
	{
		get
		{
			return _typeName;
		}
		set
		{
			_typeName = value;
		}
	}

	public string AncestorName
	{
		get
		{
			return _ancestorName;
		}
		set
		{
			_ancestorName = value;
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

	public WorkflowAncestorReferenceExpression()
	{
	}

	public WorkflowAncestorReferenceExpression(string qualifiedName)
	{
		QualifiedTypeName = qualifiedName;
	}

	public WorkflowAncestorReferenceExpression(string ancestorName, string typeName)
	{
		AncestorName = ancestorName;
		QualifiedTypeName = typeName;
	}

	public WorkflowAncestorReferenceExpression(Type type)
	{
		QualifiedTypeName = type.AssemblyQualifiedName;
	}

	public void AnalyzeUsage(RuleAnalysis analysis, bool isRead, bool isWritten, RulePathQualifier qualifier)
	{
	}

	public CodeExpression Clone()
	{
		return new WorkflowAncestorReferenceExpression(AncestorName, QualifiedTypeName);
	}

	public void Decompile(StringBuilder stringBuilder, CodeExpression parentExpression)
	{
		stringBuilder.Append(GetType().Name);
		stringBuilder.Append("(\"");
		stringBuilder.Append(AncestorName);
		stringBuilder.Append("\",\"");
		stringBuilder.Append(QualifiedTypeName);
		stringBuilder.Append("\")");
	}

	public RuleExpressionResult Evaluate(RuleExecution execution)
	{
		Activity activity = execution.ActivityExecutionContext.Activity;
		Activity activity2 = activity;
		while (activity2 != null && activity2.Name != AncestorName)
		{
			activity2 = activity2.Parent;
		}
		return new RuleLiteralResult(activity2);
	}

	public bool Match(CodeExpression expression)
	{
		WorkflowAncestorReferenceExpression workflowAncestorReferenceExpression = expression as WorkflowAncestorReferenceExpression;
		return QualifiedTypeName == workflowAncestorReferenceExpression.QualifiedTypeName && AncestorName == workflowAncestorReferenceExpression.AncestorName;
	}

	public RuleExpressionInfo Validate(RuleValidation validation, bool isWritten)
	{
		if (string.IsNullOrEmpty(QualifiedTypeName))
		{
			ValidationError item = new ValidationError("WorkflowAncestorReferenceExpression must have a type specified", 0);
			validation.Errors.Add(item);
			return null;
		}
		if (string.IsNullOrEmpty(AncestorName))
		{
			ValidationError item = new ValidationError("WorkflowAncestorReferenceExpression must have an ancestor name specified", 0);
			validation.Errors.Add(item);
			return null;
		}
		if (isWritten)
		{
			ValidationError item = new ValidationError("Can't write to WorkflowAncestorReferenceExpression", 0);
			validation.Errors.Add(item);
			return null;
		}
		bool flag = true;
		Type type = Type.GetType(QualifiedTypeName);
		if (type == null)
		{
			ValidationError item = new ValidationError(string.Format(CultureInfo.InvariantCulture, "Couldn't find type {0} for WorkflowAncestorReferenceExpression", new object[1] { QualifiedTypeName }), 0);
			validation.Errors.Add(item);
			return null;
		}
		if (type.AssemblyQualifiedName != QualifiedTypeName)
		{
			QualifiedTypeName = type.AssemblyQualifiedName;
		}
		if (AuthorizedTypes != null)
		{
			flag = false;
			foreach (AuthorizedType authorizedType in AuthorizedTypes)
			{
				if (authorizedType.RegularExpression.IsMatch(QualifiedTypeName))
				{
					flag = string.Compare(bool.TrueString, authorizedType.Authorized, StringComparison.OrdinalIgnoreCase) == 0;
					if (!flag)
					{
						break;
					}
				}
			}
		}
		if (!flag)
		{
			ValidationError item = new ValidationError("The type: \"" + QualifiedTypeName + "\" is not authorized for use in Workflow Rules or Conditions", 363);
			validation.Errors.Add(item);
			return null;
		}
		return new RuleExpressionInfo(type);
	}
}
