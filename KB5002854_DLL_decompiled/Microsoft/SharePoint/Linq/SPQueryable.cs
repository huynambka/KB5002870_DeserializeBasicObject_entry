using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq;

internal static class SPQueryable
{
	internal static IEnumerable<T> AsEnumerable<T>(this IEnumerable collection)
	{
		foreach (T item in collection)
		{
			yield return item;
		}
	}

	internal static Expression MakeGetSPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, IEnumerable<Expression> parameters)
	{
		return Expression.Call(OpUtil.SPQ_GetSPDataListItems, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(query, typeof(SPDataQuery)), Expression.NewArrayInit(typeof(object), parameters.Select((Expression p) => (!(p.Type == typeof(object))) ? Expression.Convert(p, typeof(object)) : p)));
	}

	internal static IEnumerable<SPListItem> GetSPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, params object[] parameters)
	{
		foreach (SPListItem item in (SPBaseCollection)GetItems(dc, list, query, parameters))
		{
			yield return item;
		}
	}

	internal static Expression MakeCountSPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, IEnumerable<Expression> parameters)
	{
		return Expression.Call(OpUtil.SPQ_CountSPDataListItems, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(query, typeof(SPDataQuery)), Expression.NewArrayInit(typeof(object), parameters.Select((Expression p) => (!(p.Type == typeof(object))) ? Expression.Convert(p, typeof(object)) : p)));
	}

	internal static int CountSPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, params object[] parameters)
	{
		return ((SPBaseCollection)GetItems(dc, list, query, parameters)).Count;
	}

	internal static Expression MakeSkipSPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, Expression count, IEnumerable<Expression> parameters)
	{
		return Expression.Call(OpUtil.SPQ_SkipSPDataListItems, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(query, typeof(SPDataQuery)), count, Expression.NewArrayInit(typeof(object), parameters.Select((Expression p) => (!(p.Type == typeof(object))) ? Expression.Convert(p, typeof(object)) : p)));
	}

	internal static IEnumerable<SPListItem> SkipSPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, int count, params object[] parameters)
	{
		return ((IEnumerable)GetItems(dc, list, query, parameters)).Cast<SPListItem>().Skip(count);
	}

	internal static Expression MakeTakeSPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, Expression count, IEnumerable<Expression> parameters)
	{
		return Expression.Call(OpUtil.SPQ_TakeSPDataListItems, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(query, typeof(SPDataQuery)), count, Expression.NewArrayInit(typeof(object), parameters.Select((Expression p) => (!(p.Type == typeof(object))) ? Expression.Convert(p, typeof(object)) : p)));
	}

	internal static IEnumerable<SPListItem> TakeSPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, int count, params object[] parameters)
	{
		return ((IEnumerable)GetItems(dc, list, query, parameters)).Cast<SPListItem>().Take(count);
	}

	internal static Expression MakeAnySPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, IEnumerable<Expression> parameters)
	{
		return Expression.Call(OpUtil.SPQ_AnySPDataListItems, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(query, typeof(SPDataQuery)), Expression.NewArrayInit(typeof(object), parameters.Select((Expression p) => (!(p.Type == typeof(object))) ? Expression.Convert(p, typeof(object)) : p)));
	}

	internal static bool AnySPDataListItems(DataContext dc, SPDataList list, SPDataQuery query, params object[] parameters)
	{
		return ((SPBaseCollection)GetItems(dc, list, query, parameters)).Count > 0;
	}

	internal static Expression MakeElementAtSPDataListItem(DataContext dc, SPDataList list, SPDataQuery query, Expression index, bool throwExceptionOnDefault, IEnumerable<Expression> parameters)
	{
		return Expression.Call(OpUtil.SPQ_ElementAtSPDataListItem, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(query, typeof(SPDataQuery)), index, Expression.Constant(throwExceptionOnDefault, typeof(bool)), Expression.NewArrayInit(typeof(object), parameters.Select((Expression p) => (!(p.Type == typeof(object))) ? Expression.Convert(p, typeof(object)) : p)));
	}

	internal static SPListItem ElementAtSPDataListItem(DataContext dc, SPDataList list, SPDataQuery query, int index, bool throwExceptionOnDefault, params object[] parameters)
	{
		SPListItemCollection items = GetItems(dc, list, query, parameters);
		if (!throwExceptionOnDefault && index >= ((SPBaseCollection)items).Count)
		{
			return null;
		}
		return items[index];
	}

	internal static Expression MakeLastSPDataListItem(DataContext dc, SPDataList list, SPDataQuery query, bool throwExceptionOnDefault, IEnumerable<Expression> parameters)
	{
		return Expression.Call(OpUtil.SPQ_LastSPDataListItem, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(query, typeof(SPDataQuery)), Expression.Constant(throwExceptionOnDefault, typeof(bool)), Expression.NewArrayInit(typeof(object), parameters.Select((Expression p) => (!(p.Type == typeof(object))) ? Expression.Convert(p, typeof(object)) : p)));
	}

	internal static SPListItem LastSPDataListItem(DataContext dc, SPDataList list, SPDataQuery query, bool throwExceptionOnDefault, params object[] parameters)
	{
		SPListItemCollection items = GetItems(dc, list, query, parameters);
		if (!throwExceptionOnDefault && ((SPBaseCollection)items).Count == 0)
		{
			return null;
		}
		return items[((SPBaseCollection)items).Count - 1];
	}

	internal static Expression MakeSelectWithInfo(Type TSource, Type TResult, Expression source, Expression selector, SelectMappingInfo selMapInfo)
	{
		return Expression.Call(OpUtil.SPQ_SelectWithInfo.MakeGenericMethod(TSource, TResult), source, selector, Expression.Constant(selMapInfo, typeof(SelectMappingInfo)));
	}

	internal static IEnumerable<TResult> SelectWithInfo<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector, SelectMappingInfo selMapInfo)
	{
		return source.Select(selector);
	}

	internal static Expression MakeSelectWithConnection(Type TSource, Type TResult, Expression source, Expression selector, SPDataConnection connection, IDictionary<string, SPDataList> resourceSetNameToList)
	{
		return Expression.Call(OpUtil.SPQ_SelectWithConnection.MakeGenericMethod(TSource, TResult), source, selector, Expression.Constant(connection, typeof(SPDataConnection)), Expression.Constant(resourceSetNameToList, typeof(IDictionary<string, SPDataList>)));
	}

	internal static IEnumerable<TResult> SelectWithConnection<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector, SPDataConnection connection, IDictionary<string, SPDataList> resourceSetNameToList)
	{
		return source.Select(selector);
	}

	internal static Expression MakeGetElementAsEnumerable(Type TSource, Expression source)
	{
		return Expression.Call(OpUtil.SPQ_GetElementAsEnumerable.MakeGenericMethod(TSource), source);
	}

	internal static IEnumerable<TSource> GetElementAsEnumerable<TSource>(this TSource source)
	{
		if (source != null)
		{
			yield return source;
		}
	}

	private static SPListItemCollection GetItems(DataContext dc, SPDataList list, SPDataQuery query, params object[] parameters)
	{
		dc.IsObjectTrackingEnabledReadOnly = true;
		SPList list2 = ((SPServerDataList)list).List;
		SPQuery sPQuery = query.GetSPQuery(list2, parameters);
		SPListItemCollection items = list2.GetItems(sPQuery);
		if (dc.Log != null)
		{
			dc.Log.WriteLine();
			dc.Log.WriteLine(sPQuery.ViewXml);
			dc.Log.Flush();
		}
		return items;
	}

	internal static T GetSPFieldValue<T>(PropertyMap pm, DataContext dc, SPListItem item, object entity, JoinPath joinPath)
	{
		object fromListItem = pm.GetFromListItem(dc, item, entity, joinPath);
		if (fromListItem == null)
		{
			return default(T);
		}
		return (T)fromListItem;
	}
}
