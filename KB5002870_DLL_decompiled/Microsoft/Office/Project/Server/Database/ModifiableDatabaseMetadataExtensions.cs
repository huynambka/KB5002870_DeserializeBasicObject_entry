using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Database;

internal static class ModifiableDatabaseMetadataExtensions
{
	public static IList<T> ToListAcceptingNull<T>(this IEnumerable<T> list)
	{
		if (list != null)
		{
			return new List<T>(list);
		}
		return new List<T>();
	}

	public static IList<TResult> ToListWithDifferentValue<T, TResult>(this IEnumerable<T> list, Func<T, TResult> funcValue) where TResult : T
	{
		if (funcValue == null)
		{
			throw new ArgumentNullException("funcValue");
		}
		List<TResult> list2 = new List<TResult>();
		if (list != null)
		{
			foreach (T item in list)
			{
				list2.Add(funcValue(item));
			}
		}
		return list2;
	}

	public static IDictionary<string, TResult> ToCaseInsensitiveDictionary<T, TResult>(this IEnumerable<T> list, Func<T, string> funcKey, Func<T, TResult> funcValue) where TResult : T
	{
		if (list == null)
		{
			return new Dictionary<string, TResult>();
		}
		return list.ToDictionary(funcKey, funcValue, StringComparer.OrdinalIgnoreCase);
	}

	public static IList<ModifiableConstraint> ToConstraintsList(this IEnumerable<IConstraint> list)
	{
		if (list == null)
		{
			return new List<ModifiableConstraint>();
		}
		return list.ToListWithDifferentValue((Func<IConstraint, ModifiableConstraint>)delegate(IConstraint constraint)
		{
			if (constraint is INullableConstraint)
			{
				return new ModifiableNullableConstraint(constraint);
			}
			if (constraint is IDefaultConstraint)
			{
				return new ModifiableDefaultConstraint(constraint);
			}
			if (constraint is IUniqueConstraint)
			{
				return new ModifiableUniqueConstraint(constraint);
			}
			throw new InvalidOperationException("Unknown constraint type");
		});
	}
}
