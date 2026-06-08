using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
internal class QueryFailedException : SearchQueryException
{
	public IEnumerable<RefinableManagedPropertyInfo> RefinablePropertiesFromSchema { get; internal set; }

	public QueryFailedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected QueryFailedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
