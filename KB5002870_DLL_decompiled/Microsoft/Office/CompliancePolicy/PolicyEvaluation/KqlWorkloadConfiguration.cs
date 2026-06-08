using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class KqlWorkloadConfiguration : IKqlWorkloadConfiguration
{
	public Dictionary<string, string> PropertyNameMapping { get; set; }

	public Dictionary<string, MapKqlPredicateValueDelegate> PropertyValueMapping { get; set; }

	public WorkloadKqlConverter KqlConverter { get; set; }

	public object WorkloadContext { get; set; }

	public KqlWorkloadConfiguration(Dictionary<string, string> propertyNameMapping)
		: this(propertyNameMapping, null, null, null)
	{
	}

	public KqlWorkloadConfiguration(Dictionary<string, string> propertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> propertyValueMapping)
		: this(propertyNameMapping, propertyValueMapping, null, null)
	{
	}

	public KqlWorkloadConfiguration(Dictionary<string, string> propertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> propertyValueMapping, WorkloadKqlConverter kqlConverter)
		: this(propertyNameMapping, propertyValueMapping, kqlConverter, null)
	{
	}

	public KqlWorkloadConfiguration(Dictionary<string, string> propertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> propertyValueMapping, object workloadContext)
		: this(propertyNameMapping, propertyValueMapping, null, workloadContext)
	{
	}

	public KqlWorkloadConfiguration(Dictionary<string, string> propertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> propertyValueMapping, WorkloadKqlConverter kqlConverter, object workloadContext)
	{
		PropertyNameMapping = new Dictionary<string, string>(propertyNameMapping);
		PropertyValueMapping = ((propertyValueMapping == null) ? null : new Dictionary<string, MapKqlPredicateValueDelegate>(propertyValueMapping));
		KqlConverter = kqlConverter;
		WorkloadContext = workloadContext;
	}
}
