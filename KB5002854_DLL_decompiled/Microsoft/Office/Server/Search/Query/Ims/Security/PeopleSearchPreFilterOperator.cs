using System;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.Operators;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

[Operator("PeopleSearchPreFilter")]
[Serializable]
public class PeopleSearchPreFilterOperator : AbstractPolicyPreFilterOperator<PeopleSearchPreFilterOperator>
{
	public const string ContentClassFieldName = "contentclass";

	public const string ContentClassPeople = "urn:content-class:spspeople";

	public static readonly LogContext LogContext = new LogContext("[ PeopleSearchPreFilterOperator ] ");

	public PeopleSearchPreFilterOperator()
		: base("contentclass")
	{
	}
}
