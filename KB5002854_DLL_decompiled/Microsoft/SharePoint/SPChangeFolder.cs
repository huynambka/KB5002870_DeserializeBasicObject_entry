using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeFolder", ServerTypeId = "{3b97573d-cee5-446a-853d-57ea0acf8aa4}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeFolder : SPChange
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

	[PoundPercentUnsafe(ID = "0cee1ed6-ce9c-4498-a790-45daa9d4a6da", AlternateNotImplemented = true)]
	internal string ServerRelativeUrl => "/" + base.InternalUrl;

	internal Guid? Guid0
	{
		get
		{
			if (m_row[7] == null || m_row[7] is DBNull)
			{
				return null;
			}
			return (Guid)m_row[7];
		}
	}

	internal SPChangeFolder(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
