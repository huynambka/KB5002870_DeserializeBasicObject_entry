using System;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.Operators;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

[Operator("DomainPolicyPreFilter")]
[Serializable]
public class DomainPolicyPreFilterOperator : AbstractPolicyPreFilterOperator<DomainPolicyPreFilterOperator>
{
	public static readonly LogContext LogContext = new LogContext("[ DomainPolicyPreFilterOperator ] ");

	public DomainPolicyPreFilterOperator()
		: base("policyacl")
	{
	}
}
