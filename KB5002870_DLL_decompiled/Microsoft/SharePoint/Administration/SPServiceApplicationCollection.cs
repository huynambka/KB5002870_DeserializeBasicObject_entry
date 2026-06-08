using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("4DB7B1AA-D0ED-459E-A37A-42BD393DFFFC")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceApplicationCollection : SPPersistedChildCollection<SPServiceApplication>
{
	internal SPServiceApplicationCollection(SPService service)
		: base((SPPersistedObject)service)
	{
	}

	internal bool MigrateUserAccount(Guid subscriptionId, string oldLogin, string newLogin, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
	{
		bool result = false;
		using IEnumerator<SPServiceApplication> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPServiceApplication current = enumerator.Current;
			if (current.MigrateUserAccount(subscriptionId, oldLogin, newLogin, allowedOldBinaryIds, newBinaryId))
			{
				result = true;
			}
		}
		return result;
	}

	internal bool MigrateGroupAccount(Guid subscriptionId, string oldLogin, string newLogin, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
	{
		bool result = false;
		using IEnumerator<SPServiceApplication> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPServiceApplication current = enumerator.Current;
			if (current.MigrateGroupAccount(subscriptionId, oldLogin, newLogin, allowedOldBinaryIds, newBinaryId))
			{
				result = true;
			}
		}
		return result;
	}
}
