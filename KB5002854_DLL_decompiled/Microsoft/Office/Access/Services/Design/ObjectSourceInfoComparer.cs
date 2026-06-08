using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Design;

public sealed class ObjectSourceInfoComparer : IEqualityComparer<ObjectSourceInfo>
{
	private static ObjectSourceInfoComparer instance = new ObjectSourceInfoComparer();

	public static ObjectSourceInfoComparer Instance => instance;

	public bool Equals(ObjectSourceInfo x, ObjectSourceInfo y)
	{
		if (StringComparer.InvariantCultureIgnoreCase.Equals(x.Name, y.Name))
		{
			return x.Type == y.Type;
		}
		return false;
	}

	public int GetHashCode(ObjectSourceInfo obj)
	{
		return StringComparer.InvariantCultureIgnoreCase.GetHashCode(obj.Name);
	}
}
