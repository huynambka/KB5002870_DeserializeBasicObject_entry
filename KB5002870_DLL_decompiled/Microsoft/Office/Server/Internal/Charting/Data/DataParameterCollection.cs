using System;
using System.Collections.Generic;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
public class DataParameterCollection : List<DataParameter>
{
	public DataParameter FindByName(string name)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataParameter current = enumerator.Current;
				if (current.Name == name)
				{
					return current;
				}
			}
		}
		return null;
	}
}
