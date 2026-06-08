using System;
using System.Collections;

namespace Microsoft.Office.Project.DataEdit.Obj;

[Serializable]
internal class ProjPidComparer : IComparer
{
	int IComparer.Compare(object x, object y)
	{
		if (x is ProjProperty && y is uint)
		{
			ProjProperty projProperty = (ProjProperty)x;
			uint value = (uint)y;
			return projProperty.pid.CompareTo(value);
		}
		if (x is uint && y is ProjProperty)
		{
			uint num = (uint)x;
			ProjProperty projProperty2 = (ProjProperty)y;
			return num.CompareTo(projProperty2.pid);
		}
		if (x == null)
		{
			if (y != null)
			{
				return 1;
			}
			return 0;
		}
		if (y == null)
		{
			return -1;
		}
		throw new ArgumentException("object is not a projproperty");
	}
}
