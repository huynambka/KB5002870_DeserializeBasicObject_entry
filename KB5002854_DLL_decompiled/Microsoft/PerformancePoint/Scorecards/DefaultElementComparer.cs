using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

public class DefaultElementComparer : IComparer
{
	public enum ColumnName
	{
		Name,
		Description,
		CreatedBy,
		CreatedDate
	}

	private bool ascending = true;

	private ColumnName columnName;

	public DefaultElementComparer()
	{
	}

	public DefaultElementComparer(ColumnName columnName, bool ascending)
	{
		this.columnName = columnName;
		this.ascending = ascending;
	}

	public int Compare(object obj1, object obj2)
	{
		if (obj1 == null && obj2 == null)
		{
			return 0;
		}
		if (obj1 == null)
		{
			return -1;
		}
		if (obj2 == null)
		{
			return 1;
		}
		if (obj1 is Element && obj2 is Element)
		{
			object obj3 = null;
			object obj4 = null;
			switch (columnName)
			{
			case ColumnName.CreatedBy:
				obj3 = ((FirstClassElement)obj1).CreatedBy;
				obj4 = ((FirstClassElement)obj2).CreatedBy;
				break;
			case ColumnName.CreatedDate:
				obj3 = ((FirstClassElement)obj1).CreatedDate;
				obj4 = ((FirstClassElement)obj2).CreatedDate;
				break;
			case ColumnName.Description:
				obj3 = ((Element)obj1).Description.Text;
				obj4 = ((Element)obj2).Description.Text;
				break;
			case ColumnName.Name:
				obj3 = ((Element)obj1).Name.Text;
				obj4 = ((Element)obj2).Name.Text;
				break;
			}
			if (obj3 == null)
			{
				return 0;
			}
			if (ascending)
			{
				if (obj3.GetType() == Type.GetType("System.String"))
				{
					return string.Compare((string)obj3, (string)obj4, StringComparison.Ordinal);
				}
				return DateTime.Compare((DateTime)obj3, (DateTime)obj4);
			}
			if (obj3.GetType() == Type.GetType("System.String"))
			{
				return string.Compare((string)obj4, (string)obj3, StringComparison.Ordinal);
			}
			return DateTime.Compare((DateTime)obj4, (DateTime)obj3);
		}
		throw new ArgumentException(Helper.GetString("ParameterMustBeTypeElement", Helper.GetCurrentUICulture()));
	}
}
