using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeFile", ServerTypeId = "{59dd36eb-9235-4dad-a8fd-26d3c11a6a18}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeFile : SPChange
{
	[ClientCallable]
	public Guid WebId
	{
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
		get
		{
			return base.InternalWebId;
		}
	}

	[ClientCallable]
	public Guid UniqueId
	{
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the DocId in the SPChangeCollection's ChangeFields is null.")]
		get
		{
			return base.InternalUniqueId;
		}
	}

	public Guid ListId => base.InternalListId;

	[PoundPercentUnsafe(ID = "1d367e99-1120-4921-861a-2ca988d2ce7e", AlternateNotImplemented = true)]
	internal string ServerRelativeUrl => "/" + base.InternalUrl;

	internal SPChangeFile(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
