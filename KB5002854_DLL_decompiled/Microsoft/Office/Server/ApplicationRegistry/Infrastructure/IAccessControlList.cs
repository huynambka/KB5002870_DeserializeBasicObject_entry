using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public interface IAccessControlList : IEnumerable<IAccessControlEntry>, IEnumerable
{
	void Clear();

	void Add(IAccessControlEntry ace);

	bool AccessCheck(BdcRights rightsMask);

	IAccessControlList Clone();
}
