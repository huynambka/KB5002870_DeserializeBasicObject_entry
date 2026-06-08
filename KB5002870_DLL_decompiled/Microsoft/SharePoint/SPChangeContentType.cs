using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeContentType", ServerTypeId = "{b50ef7a3-7f78-4afc-91ef-616591de9e4d}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeContentType : SPChange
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

	[ClientCallableProperty(Name = "ContentTypeId")]
	public SPContentTypeId Id => new SPContentTypeId((byte[])m_row[9]);

	internal Guid ListId => base.InternalListId;

	internal SPChangeContentType(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
