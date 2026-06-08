using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public interface IWorkloadExtensibility
{
	ITypeRegistration TypeRegistration { get; }

	Version Version { get; }

	CreationContext CreationContext { get; }

	ExecutionLog ExecutionLog { get; }

	ProcessorFactory ProcessorFactory { get; }
}
