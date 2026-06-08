using System;
using System.Collections;

namespace Microsoft.Office.Project.DataEdit.Obj;

[Serializable]
internal class ProjPropComparer : IComparer
{
	int IComparer.Compare(object x, object y)
	{
		if (x is ProjProperty)
		{
			if (y == null)
			{
				return -1;
			}
			ProjProperty projProperty = (ProjProperty)x;
			return projProperty.CompareTo(y);
		}
		if (x == null)
		{
			if (y != null)
			{
				return 1;
			}
			return 0;
		}
		throw new ArgumentException("object is not a projproperty");
	}
}
