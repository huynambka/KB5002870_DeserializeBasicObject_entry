using System;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.Operators;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

[Operator("DenyGuestPolicyPreFilter")]
[Serializable]
public class DenyGuestPolicyPreFilterOperator : AbstractPolicyPreFilterOperator<DenyGuestPolicyPreFilterOperator>
{
	public static readonly LogContext LogContext = new LogContext("[ DomainPolicyPreFilterOperator ] ");

	public DenyGuestPolicyPreFilterOperator()
		: base("policyacl2")
	{
	}
}
