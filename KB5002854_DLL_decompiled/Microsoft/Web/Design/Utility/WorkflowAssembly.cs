using System;
using System.IO;
using System.Reflection;

namespace Microsoft.Web.Design.Utility;

internal sealed class WorkflowAssembly
{
	internal sealed class DependencyPropertyWrapper
	{
		private Type _type;

		private PropertyInfo _nameProperty;

		internal Type Type => _type;

		internal PropertyInfo Name => _nameProperty;

		internal DependencyPropertyWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.ComponentModel.DependencyProperty", throwOnError: false, ignoreCase: false);
			if (_type != null)
			{
				_nameProperty = _type.GetProperty("Name");
			}
		}
	}

	internal sealed class DependencyPropertyOptionsWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal DependencyPropertyOptionsWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.ComponentModel.DependencyPropertyOptions", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class DependencyObjectWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal DependencyObjectWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.ComponentModel.DependencyObject", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class PropertyMetadataWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal PropertyMetadataWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.ComponentModel.PropertyMetadata", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class ValidationOptionAttributeWrapper
	{
		private Type _type;

		private PropertyInfo _ValidationOptionAttributeProperty;

		internal Type Type => _type;

		internal PropertyInfo ValidationOption => _ValidationOptionAttributeProperty;

		internal ValidationOptionAttributeWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.ComponentModel.Compiler.ValidationOptionAttribute", throwOnError: false, ignoreCase: false);
			if (_type != null)
			{
				_ValidationOptionAttributeProperty = _type.GetProperty("ValidationOption");
			}
		}
	}

	internal sealed class AccessTypesWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal AccessTypesWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.ComponentModel.Compiler.AccessTypes", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class ActivityWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal ActivityWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.ComponentModel.Activity", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class WorkflowParameterBindingCollectionWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal WorkflowParameterBindingCollectionWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.ComponentModel.WorkflowParameterBindingCollection", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class SequentialWorkflowActivityWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal SequentialWorkflowActivityWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.Activities.SequentialWorkflowActivity", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class IRuleExpressionWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal IRuleExpressionWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.Activities.Rules.IRuleExpression", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class RuleAnalysisWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal RuleAnalysisWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.Activities.Rules.RuleAnalysis", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class RulePathQualifierWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal RulePathQualifierWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.Activities.Rules.RulePathQualifier", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class RuleValidationWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal RuleValidationWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.Activities.Rules.RuleValidation", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class RuleExecutionWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal RuleExecutionWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.Activities.Rules.RuleExecution", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class RuleExpressionInfoWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal RuleExpressionInfoWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.Activities.Rules.RuleExpressionInfo", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class RuleExpressionResultWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal RuleExpressionResultWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.Activities.Rules.RuleExpressionResult", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class RuleLiteralResultWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal RuleLiteralResultWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Workflow.Activities.Rules.RuleLiteralResult", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class WF4ActivityWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal WF4ActivityWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Activities.Activity", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class WF4ArgumentWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal WF4ArgumentWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Activities.Argument", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class OverloadGroupAttributeWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal OverloadGroupAttributeWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Activities.OverloadGroupAttribute", throwOnError: false, ignoreCase: false);
		}
	}

	internal sealed class RequiredArgumentAttributeWrapper
	{
		private Type _type;

		internal Type Type => _type;

		internal RequiredArgumentAttributeWrapper(Assembly workflowAssembly)
		{
			_type = workflowAssembly.GetType("System.Activities.RequiredArgumentAttribute", throwOnError: false, ignoreCase: false);
		}
	}

	private static readonly string _activitiesAssemblyName;

	private static readonly string _workflowAssemblyName;

	private static readonly string _workflowActivitiesAssemblyName;

	private static bool _exists;

	internal static DependencyPropertyWrapper DependencyProperty;

	internal static DependencyPropertyOptionsWrapper DependencyPropertyOptions;

	internal static DependencyObjectWrapper DependencyObject;

	internal static PropertyMetadataWrapper PropertyMetadata;

	internal static ValidationOptionAttributeWrapper ValidationOptionAttribute;

	internal static AccessTypesWrapper AccessTypes;

	internal static ActivityWrapper Activity;

	internal static WorkflowParameterBindingCollectionWrapper WorkflowParameterBindingCollection;

	internal static SequentialWorkflowActivityWrapper SequentialWorkflowActivity;

	internal static IRuleExpressionWrapper IRuleExpression;

	internal static RuleAnalysisWrapper RuleAnalysis;

	internal static RulePathQualifierWrapper RulePathQualifier;

	internal static RuleValidationWrapper RuleValidation;

	internal static RuleExecutionWrapper RuleExecution;

	internal static RuleExpressionInfoWrapper RuleExpressionInfo;

	internal static RuleExpressionResultWrapper RuleExpressionResult;

	internal static RuleLiteralResultWrapper RuleLiteralResult;

	internal static WF4ActivityWrapper WF4Activity;

	internal static WF4ArgumentWrapper WF4Argument;

	internal static OverloadGroupAttributeWrapper OverloadGroupAttribute;

	internal static RequiredArgumentAttributeWrapper RequiredArgumentAttribute;

	public static bool Exists => _exists;

	static WorkflowAssembly()
	{
		_activitiesAssemblyName = "System.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
		_workflowAssemblyName = "System.Workflow.ComponentModel, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
		_workflowActivitiesAssemblyName = "System.Workflow.Activities, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
		_exists = false;
		DependencyProperty = null;
		DependencyPropertyOptions = null;
		DependencyObject = null;
		PropertyMetadata = null;
		ValidationOptionAttribute = null;
		AccessTypes = null;
		Activity = null;
		WorkflowParameterBindingCollection = null;
		SequentialWorkflowActivity = null;
		IRuleExpression = null;
		RuleAnalysis = null;
		RulePathQualifier = null;
		RuleValidation = null;
		RuleExecution = null;
		RuleExpressionInfo = null;
		RuleExpressionResult = null;
		RuleLiteralResult = null;
		WF4Activity = null;
		WF4Argument = null;
		OverloadGroupAttribute = null;
		RequiredArgumentAttribute = null;
		Assembly assembly = null;
		try
		{
			assembly = Assembly.Load(_activitiesAssemblyName);
			if (assembly != null)
			{
				WF4Activity = new WF4ActivityWrapper(assembly);
				WF4Argument = new WF4ArgumentWrapper(assembly);
				OverloadGroupAttribute = new OverloadGroupAttributeWrapper(assembly);
				RequiredArgumentAttribute = new RequiredArgumentAttributeWrapper(assembly);
			}
			assembly = null;
			assembly = Assembly.Load(_workflowAssemblyName);
			if (assembly != null)
			{
				AccessTypes = new AccessTypesWrapper(assembly);
				Activity = new ActivityWrapper(assembly);
				DependencyObject = new DependencyObjectWrapper(assembly);
				DependencyProperty = new DependencyPropertyWrapper(assembly);
				DependencyPropertyOptions = new DependencyPropertyOptionsWrapper(assembly);
				PropertyMetadata = new PropertyMetadataWrapper(assembly);
				ValidationOptionAttribute = new ValidationOptionAttributeWrapper(assembly);
				WorkflowParameterBindingCollection = new WorkflowParameterBindingCollectionWrapper(assembly);
			}
			assembly = null;
			assembly = Assembly.Load(_workflowActivitiesAssemblyName);
			if (assembly != null)
			{
				IRuleExpression = new IRuleExpressionWrapper(assembly);
				RuleAnalysis = new RuleAnalysisWrapper(assembly);
				RuleExecution = new RuleExecutionWrapper(assembly);
				RuleExpressionInfo = new RuleExpressionInfoWrapper(assembly);
				RuleExpressionResult = new RuleExpressionResultWrapper(assembly);
				RuleLiteralResult = new RuleLiteralResultWrapper(assembly);
				RulePathQualifier = new RulePathQualifierWrapper(assembly);
				RuleValidation = new RuleValidationWrapper(assembly);
				SequentialWorkflowActivity = new SequentialWorkflowActivityWrapper(assembly);
			}
		}
		catch (FileLoadException)
		{
		}
		catch (FileNotFoundException)
		{
		}
		finally
		{
			_exists = assembly != null;
		}
	}
}
