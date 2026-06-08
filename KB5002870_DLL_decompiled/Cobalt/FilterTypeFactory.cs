using System;
using Cobalt.SerializationElements.Filter;

namespace Cobalt;

public static class FilterTypeFactory
{
	public static Filter CreateInstance(FilterType value, RootElement arg0)
	{
		return value switch
		{
			FilterType.And => new FilterAnd(arg0), 
			FilterType.Or => new FilterOr(arg0), 
			FilterType.Not => new FilterNot(arg0), 
			FilterType.All => new FilterAll(arg0), 
			FilterType.DataElementType => new FilterDataElementType(arg0), 
			FilterType.PayloadSize => new FilterDataElementPayLoadSize(arg0), 
			FilterType.DataElementIds => new FilterDataElementIds(arg0), 
			FilterType.IndexEntryIndexNodeType => new FilterIndexEntryIndexNodeType(arg0), 
			FilterType.IndexHierarchy => new FilterIndexHierarchy(arg0), 
			FilterType.CellHierarchy => new FilterCellHierarchy(arg0), 
			FilterType.Custom => new FilterCustom(arg0), 
			FilterType.Unknown => new FilterUnknown(arg0), 
			FilterType.StoreSize => new FilterStoreSize(arg0), 
			_ => throw new ArgumentException(), 
		};
	}

	public static FilterType GetTypeId(Type type)
	{
		if (type == typeof(FilterAnd))
		{
			return FilterType.And;
		}
		if (type == typeof(FilterOr))
		{
			return FilterType.Or;
		}
		if (type == typeof(FilterNot))
		{
			return FilterType.Not;
		}
		if (type == typeof(FilterAll))
		{
			return FilterType.All;
		}
		if (type == typeof(FilterDataElementType))
		{
			return FilterType.DataElementType;
		}
		if (type == typeof(FilterDataElementPayLoadSize))
		{
			return FilterType.PayloadSize;
		}
		if (type == typeof(FilterDataElementIds))
		{
			return FilterType.DataElementIds;
		}
		if (type == typeof(FilterIndexEntryIndexNodeType))
		{
			return FilterType.IndexEntryIndexNodeType;
		}
		if (type == typeof(FilterIndexHierarchy))
		{
			return FilterType.IndexHierarchy;
		}
		if (type == typeof(FilterCellHierarchy))
		{
			return FilterType.CellHierarchy;
		}
		if (type == typeof(FilterCustom))
		{
			return FilterType.Custom;
		}
		if (type == typeof(FilterUnknown))
		{
			return FilterType.Unknown;
		}
		if (type == typeof(FilterStoreSize))
		{
			return FilterType.StoreSize;
		}
		throw new ArgumentException();
	}

	public static FilterType GetTypeId(Filter obj)
	{
		if (obj is FilterAnd)
		{
			return FilterType.And;
		}
		if (obj is FilterOr)
		{
			return FilterType.Or;
		}
		if (obj is FilterNot)
		{
			return FilterType.Not;
		}
		if (obj is FilterAll)
		{
			return FilterType.All;
		}
		if (obj is FilterDataElementType)
		{
			return FilterType.DataElementType;
		}
		if (obj is FilterDataElementPayLoadSize)
		{
			return FilterType.PayloadSize;
		}
		if (obj is FilterDataElementIds)
		{
			return FilterType.DataElementIds;
		}
		if (obj is FilterIndexEntryIndexNodeType)
		{
			return FilterType.IndexEntryIndexNodeType;
		}
		if (obj is FilterIndexHierarchy)
		{
			return FilterType.IndexHierarchy;
		}
		if (obj is FilterCellHierarchy)
		{
			return FilterType.CellHierarchy;
		}
		if (obj is FilterCustom)
		{
			return FilterType.Custom;
		}
		if (obj is FilterUnknown)
		{
			return FilterType.Unknown;
		}
		if (obj is FilterStoreSize)
		{
			return FilterType.StoreSize;
		}
		throw new ArgumentException();
	}

	public static Type EnumToType(FilterType value)
	{
		return value switch
		{
			FilterType.And => typeof(FilterAnd), 
			FilterType.Or => typeof(FilterOr), 
			FilterType.Not => typeof(FilterNot), 
			FilterType.All => typeof(FilterAll), 
			FilterType.DataElementType => typeof(FilterDataElementType), 
			FilterType.PayloadSize => typeof(FilterDataElementPayLoadSize), 
			FilterType.DataElementIds => typeof(FilterDataElementIds), 
			FilterType.IndexEntryIndexNodeType => typeof(FilterIndexEntryIndexNodeType), 
			FilterType.IndexHierarchy => typeof(FilterIndexHierarchy), 
			FilterType.CellHierarchy => typeof(FilterCellHierarchy), 
			FilterType.Custom => typeof(FilterCustom), 
			FilterType.Unknown => typeof(FilterUnknown), 
			FilterType.StoreSize => typeof(FilterStoreSize), 
			_ => throw new ArgumentException(), 
		};
	}
}
