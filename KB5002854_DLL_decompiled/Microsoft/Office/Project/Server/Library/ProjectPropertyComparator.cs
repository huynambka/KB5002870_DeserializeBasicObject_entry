using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Library;

public class ProjectPropertyComparator
{
	public static bool Compare(string prop1, string prop2, ProjectPropertyCompareOperator op)
	{
		int num = Compare(prop1, prop2);
		return op switch
		{
			ProjectPropertyCompareOperator.Equal => num == 0, 
			ProjectPropertyCompareOperator.NotEqual => num != 0, 
			ProjectPropertyCompareOperator.LessThan => num < 0, 
			ProjectPropertyCompareOperator.LessOrEqualThan => num <= 0, 
			ProjectPropertyCompareOperator.GreaterThan => num > 0, 
			ProjectPropertyCompareOperator.GreaterOrEqualThan => num >= 0, 
			ProjectPropertyCompareOperator.Contains => Contains(prop1, prop2), 
			ProjectPropertyCompareOperator.DoesNotContain => !Contains(prop1, prop2), 
			_ => false, 
		};
	}

	public static int Compare(string prop1, string prop2)
	{
		if (string.IsNullOrEmpty(prop1))
		{
			throw new ArgumentException("prop1 is null or empty string", "prop1");
		}
		if (string.IsNullOrEmpty(prop2))
		{
			throw new ArgumentException("prop2 is null or empty string", "prop2");
		}
		return prop1.CompareTo(prop2);
	}

	public static bool Contains(string prop1, string prop2)
	{
		if (string.IsNullOrEmpty(prop1))
		{
			throw new ArgumentException("prop1 is null or empty string", "prop1");
		}
		if (string.IsNullOrEmpty(prop2))
		{
			throw new ArgumentException("prop2 is null or empty string", "prop2");
		}
		return prop1.Contains(prop2);
	}

	public static bool Compare(int prop1, int prop2, ProjectPropertyCompareOperator op)
	{
		int num = Compare(prop1, prop2);
		return op switch
		{
			ProjectPropertyCompareOperator.Equal => num == 0, 
			ProjectPropertyCompareOperator.NotEqual => num != 0, 
			ProjectPropertyCompareOperator.LessThan => num < 0, 
			ProjectPropertyCompareOperator.LessOrEqualThan => num <= 0, 
			ProjectPropertyCompareOperator.GreaterThan => num > 0, 
			ProjectPropertyCompareOperator.GreaterOrEqualThan => num >= 0, 
			_ => false, 
		};
	}

	public static int Compare(int prop1, int prop2)
	{
		return prop1 - prop2;
	}

	public static bool Compare(decimal prop1, decimal prop2, ProjectPropertyCompareOperator op)
	{
		int num = Compare(prop1, prop2);
		return op switch
		{
			ProjectPropertyCompareOperator.Equal => num == 0, 
			ProjectPropertyCompareOperator.NotEqual => num != 0, 
			ProjectPropertyCompareOperator.LessThan => num < 0, 
			ProjectPropertyCompareOperator.LessOrEqualThan => num <= 0, 
			ProjectPropertyCompareOperator.GreaterThan => num > 0, 
			ProjectPropertyCompareOperator.GreaterOrEqualThan => num >= 0, 
			_ => false, 
		};
	}

	public static int Compare(decimal prop1, decimal prop2)
	{
		return (int)(prop1 - prop2);
	}

	public static bool Compare(DateTime prop1, DateTime prop2, ProjectPropertyCompareOperator op)
	{
		int num = Compare(prop1, prop2);
		return op switch
		{
			ProjectPropertyCompareOperator.Equal => num == 0, 
			ProjectPropertyCompareOperator.NotEqual => num != 0, 
			ProjectPropertyCompareOperator.LessThan => num < 0, 
			ProjectPropertyCompareOperator.LessOrEqualThan => num <= 0, 
			ProjectPropertyCompareOperator.GreaterThan => num > 0, 
			ProjectPropertyCompareOperator.GreaterOrEqualThan => num >= 0, 
			_ => false, 
		};
	}

	public static int Compare(DateTime prop1, DateTime prop2)
	{
		return prop1.CompareTo(prop2);
	}

	public static bool Compare(bool prop1, bool prop2, ProjectPropertyCompareOperator op)
	{
		int num = Compare(prop1, prop2);
		return op switch
		{
			ProjectPropertyCompareOperator.Equal => num == 0, 
			ProjectPropertyCompareOperator.NotEqual => num != 0, 
			_ => throw new ArgumentException("Compare operator must be Equal or Not Equal", "op"), 
		};
	}

	public static int Compare(bool prop1, bool prop2)
	{
		int result = 0;
		if (prop1 != prop2)
		{
			result = (prop1 ? 1 : (-1));
		}
		return result;
	}

	public static bool Compare(Guid[] prop1, Guid[] prop2, ProjectPropertyCompareOperator op)
	{
		if (op != ProjectPropertyCompareOperator.Contains && op != ProjectPropertyCompareOperator.DoesNotContain && op != ProjectPropertyCompareOperator.Equal)
		{
			throw new ArgumentException("Operator can only be Contains, DoesNotContain or Equal", "op");
		}
		if (op == ProjectPropertyCompareOperator.Equal && prop1.Length != prop2.Length)
		{
			throw new ArgumentException("Lists must have the same number of elements", "prop1");
		}
		List<Guid> list = new List<Guid>(prop1);
		List<Guid> list2 = new List<Guid>(prop2);
		list.Sort();
		list2.Sort();
		switch (op)
		{
		case ProjectPropertyCompareOperator.Equal:
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].CompareTo(list2[j]) != 0)
				{
					return false;
				}
			}
			break;
		}
		case ProjectPropertyCompareOperator.Contains:
		{
			for (int k = 0; k < list.Count; k++)
			{
				if (list2.BinarySearch(list[k]) < 0)
				{
					return false;
				}
			}
			break;
		}
		case ProjectPropertyCompareOperator.DoesNotContain:
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list2.BinarySearch(list[i]) >= 0)
				{
					return false;
				}
			}
			break;
		}
		}
		return true;
	}

	public static bool Contains(Guid[] prop1, Guid prop2)
	{
		List<Guid> list = new List<Guid>(prop1);
		list.Sort();
		return list.BinarySearch(prop2) >= 0;
	}
}
