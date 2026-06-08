using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.AnnotationPrimitives;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators.AnnotationResolver;

[Operator("AnnotationResolver", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class AnnotationResolverOperator : AbstractCcrOperator<AnnotationResolverOperator>
{
	[Property(Name = "entity", DisplayName = "Entity")]
	public string Entity { get; set; }

	[Property(Name = "rules", DisplayName = "Rules")]
	public IEnumerable<PropertyRule> Rules { get; set; }

	[Property(Name = "inputField", Role = "InputField", DisplayName = "Input field")]
	public string InputField { get; set; }

	private static string GetPredicateName(string entityName, string ruleName)
	{
		return entityName + "." + ruleName;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		base.ValidateAndType(status, inputEdges);
		if (!ValidationUtils.ValidatePropertySet(status, Entity, "entity") || !ValidationUtils.ValidatePropertySet(status, Rules, "rules"))
		{
			return;
		}
		ValidationUtils.ValidateTypedInputFieldExistence(status, InputField, (ITypeDescriptor[])(object)new ITypeDescriptor[2]
		{
			(ITypeDescriptor)TextualType.Singleton,
			(ITypeDescriptor)TreeNodeType.Instance
		}, inputEdges);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (PropertyRule rule in Rules)
		{
			if (dictionary.ContainsKey(GetPredicateName(rule.Entity, rule.Rule)))
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "The rule (\"{0}\", \"{1}\") occurs multiple times.", new object[2] { rule.Entity, rule.Rule }));
			}
			dictionary[GetPredicateName(rule.Entity, rule.Rule)] = 1;
			if (!PredicateFactory.IsRuleValid(rule.Rule))
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "The rule {0} is not supported by the operator.", new object[1] { rule.Rule }));
			}
		}
	}
}
