using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ViewFieldIndexManager<T> : IViewFieldCache<T> where T : IViewField
{
	private Dictionary<Guid, T> uidIndex = new Dictionary<Guid, T>();

	private Dictionary<string, List<T>> nameSqlIndex = new Dictionary<string, List<T>>();

	private Dictionary<PWAViewType, Dictionary<Guid, T>> viewTypeIndex = new Dictionary<PWAViewType, Dictionary<Guid, T>>();

	public T this[Guid uid]
	{
		get
		{
			if (uidIndex.TryGetValue(uid, out var value))
			{
				return value;
			}
			return default(T);
		}
	}

	public T this[PWAViewType viewType, Guid uid]
	{
		get
		{
			if (viewTypeIndex.TryGetValue(viewType, out var value) && value.TryGetValue(uid, out var value2))
			{
				return value2;
			}
			return default(T);
		}
	}

	public ViewFieldIndexManager(IEnumerable<T> viewFields)
	{
		foreach (T viewField in viewFields)
		{
			uidIndex[viewField.Uid] = viewField;
			string key = viewField.SQLName.ToLowerInvariant();
			if (!nameSqlIndex.ContainsKey(key))
			{
				nameSqlIndex[key] = new List<T>();
			}
			nameSqlIndex[key].Add(viewField);
			ISet<PWAViewType> viewTypes = ViewFieldClassifier.GetViewTypes(viewField);
			foreach (PWAViewType item in viewTypes)
			{
				if (!viewTypeIndex.ContainsKey(item))
				{
					viewTypeIndex[item] = new Dictionary<Guid, T>();
				}
				viewTypeIndex[item][viewField.Uid] = viewField;
			}
		}
	}

	public IEnumerable<T> GetFieldsWithSqlName(string fieldNameSql)
	{
		if (nameSqlIndex.TryGetValue(fieldNameSql.ToLowerInvariant(), out var value))
		{
			return value;
		}
		return new List<T>();
	}

	public IEnumerable<T> GetAllFieldsForViewType(PWAViewType viewType)
	{
		if (viewTypeIndex.TryGetValue(viewType, out var value))
		{
			return value.Values;
		}
		return new List<T>();
	}

	public bool IsFieldUidInView(PWAViewType viewType, Guid fieldUid)
	{
		return this[viewType, fieldUid] != null;
	}

	public static ViewFieldIndexManager<StaticViewFieldsData.StaticViewFieldData> BuildFromStaticViewFields()
	{
		return new ViewFieldIndexManager<StaticViewFieldsData.StaticViewFieldData>(StaticViewFieldsData.FieldsArray);
	}
}
