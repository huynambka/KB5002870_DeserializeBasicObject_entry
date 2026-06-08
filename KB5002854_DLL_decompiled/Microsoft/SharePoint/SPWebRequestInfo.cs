using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebRequestInfo", ServerTypeId = "{71aa825d-bc12-422d-a177-d2e63fe68cd9}", ValueObject = true)]
internal class SPWebRequestInfo
{
	[ClientCallableConstraint(Type = ClientCallableConstraintType.AbsoluteUrl)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallable]
	public string Url { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	public string Method { get; set; }

	[ClientCallable]
	public Dictionary<string, string> Headers { get; internal set; }

	[ClientCallable]
	public string Body { get; set; }
}
