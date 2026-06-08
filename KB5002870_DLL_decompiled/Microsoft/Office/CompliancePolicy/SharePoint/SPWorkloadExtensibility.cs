using System;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal sealed class SPWorkloadExtensibility : IWorkloadExtensibility
{
	private static readonly Version highestHonoredVersion = new Version("1.00.0013.000");

	public ITypeRegistration TypeRegistration => SPTypeRegistration.Instance;

	public Version Version => highestHonoredVersion;

	public CreationContext CreationContext => null;

	public ExecutionLog ExecutionLog { get; private set; }

	public ProcessorFactory ProcessorFactory => SPProcessorFactory.Instance;

	public SPWorkloadExtensibility(ExecutionLog log)
	{
		ExecutionLog = log;
	}
}
