using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

[Serializable]
internal class ValidationData
{
	internal ValidationStatus GraphWideValidationStatus { get; set; }

	internal IDictionary<Type, object> GraphValidatorMetadata { get; private set; }

	internal ValidationData()
	{
		GraphValidatorMetadata = new Dictionary<Type, object>();
	}

	internal static HashSet<Type> GetTriggeredValidators(OperatorGraph graph)
	{
		return new HashSet<Type>(GlobalValidatorAttribute.GetTriggedValidators(graph.Operators.Select((OperatorBase o) => o.GetType()).Distinct()));
	}
}
