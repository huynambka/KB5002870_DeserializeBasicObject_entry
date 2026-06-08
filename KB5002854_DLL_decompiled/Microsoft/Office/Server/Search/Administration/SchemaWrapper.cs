using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SchemaWrapper
{
	private sealed class ManagedPropertyInfoEqualityComparer : IComparer<ManagedPropertyInfo>, IEqualityComparer<ManagedPropertyInfo>
	{
		private readonly bool forward;

		public ManagedPropertyInfoEqualityComparer(bool forward)
		{
			this.forward = forward;
		}

		public bool Equals(ManagedPropertyInfo x, ManagedPropertyInfo y)
		{
			return x.Name.Equals(y.Name, StringComparison.InvariantCultureIgnoreCase);
		}

		public int GetHashCode(ManagedPropertyInfo obj)
		{
			return obj.Name.ToLowerInvariant().GetHashCode();
		}

		public int Compare(ManagedPropertyInfo x, ManagedPropertyInfo y)
		{
			if (!forward)
			{
				return BackwardCompare(x, y);
			}
			return ForwardCompare(x, y);
		}

		private static int ForwardCompare(ManagedPropertyInfo x, ManagedPropertyInfo y)
		{
			return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
		}

		private static int BackwardCompare(ManagedPropertyInfo x, ManagedPropertyInfo y)
		{
			return -ForwardCompare(x, y);
		}
	}

	private sealed class CrawledPropertyInfoComparer : IComparer<CrawledPropertyInfo>, IEqualityComparer<CrawledPropertyInfo>
	{
		private readonly bool forward;

		public CrawledPropertyInfoComparer(bool forward)
		{
			this.forward = forward;
		}

		public bool Equals(CrawledPropertyInfo x, CrawledPropertyInfo y)
		{
			if (x.Name.Equals(y.Name, StringComparison.InvariantCultureIgnoreCase))
			{
				return x.Propset.Equals(y.Propset);
			}
			return false;
		}

		public int GetHashCode(CrawledPropertyInfo obj)
		{
			return GetIndexedCrawledPropertyName(obj.Propset, obj.Name).ToLowerInvariant().GetHashCode();
		}

		public int Compare(CrawledPropertyInfo x, CrawledPropertyInfo y)
		{
			if (!forward)
			{
				return BackwardCompare(x, y);
			}
			return ForwardCompare(x, y);
		}

		private static int ForwardCompare(CrawledPropertyInfo x, CrawledPropertyInfo y)
		{
			int num = string.CompareOrdinal(x.Propset.ToString(), y.Propset.ToString());
			if (num == 0)
			{
				return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
			}
			return num;
		}

		private static int BackwardCompare(CrawledPropertyInfo x, CrawledPropertyInfo y)
		{
			return -ForwardCompare(x, y);
		}
	}

	private readonly Schema schema;

	private readonly IIndexedSchema indexedSchema;

	private Dictionary<Guid, Category> categoriesByPropsets;

	internal SchemaWrapper(Schema schema)
	{
		this.schema = schema;
	}

	internal SchemaWrapper(Schema schema, IIndexedSchema indexedSchema)
		: this(schema)
	{
		this.indexedSchema = indexedSchema;
	}

	internal IEnumerable<ManagedPropertyInfo> QueryManagedProperties(string filterTerm, int count, string lastPropertyName, bool forward, int includeMappedCrawledPropertiesNum, bool useFilterOnAliases, out int totalCount)
	{
		Dictionary<int, List<string>> dictionary = new Dictionary<int, List<string>>();
		List<string> hiddenProperties = new List<string>();
		if (useFilterOnAliases)
		{
			foreach (ManagedPropertyAlias alias in schema.AllManagedProperties.Aliases)
			{
				if (!dictionary.TryGetValue(alias.ManagedPropertyPID, out var value))
				{
					value = new List<string>();
					dictionary[alias.ManagedPropertyPID] = value;
				}
				value.Add(alias.Name);
			}
		}
		ManagedPropertyInfo lastProperty = new ManagedPropertyInfo
		{
			Name = lastPropertyName
		};
		ManagedPropertyInfoEqualityComparer comparer = new ManagedPropertyInfoEqualityComparer(forward);
		SortedSet<ManagedPropertyInfo> sortedSet = new SortedSet<ManagedPropertyInfo>(comparer);
		foreach (ManagedProperty allManagedProperty in schema.AllManagedProperties)
		{
			List<string> list = (dictionary.ContainsKey(allManagedProperty.PID) ? dictionary[allManagedProperty.PID] : new List<string>());
			ManagedPropertyInfo managedPropertyInfo = new ManagedPropertyInfo(allManagedProperty);
			managedPropertyInfo.Aliases = list;
			ManagedPropertyInfo item = managedPropertyInfo;
			if (MatchFilter(filterTerm, allManagedProperty.Name) || (useFilterOnAliases && list.Any((string x) => MatchFilter(filterTerm, x))))
			{
				if (allManagedProperty.Hidden)
				{
					hiddenProperties.Add(allManagedProperty.Name);
				}
				else
				{
					sortedSet.Add(item);
				}
			}
		}
		totalCount = sortedSet.Count;
		if (indexedSchema != null)
		{
			IEnumerable<ManagedPropertyInfo> other = from x in indexedSchema.QueryManagedProperties(filterTerm, lastPropertyName, count + hiddenProperties.Count, forward, schema.Owner)
				where !hiddenProperties.Contains(x, StringComparer.InvariantCultureIgnoreCase)
				select new ManagedPropertyInfo
				{
					Name = x,
					IsImplicit = true,
					ManagedType = ManagedDataType.Text,
					MappedCrawledProperties = new List<CrawledPropertyInfo>()
				};
			sortedSet.UnionWith(other);
		}
		return sortedSet.Where((ManagedPropertyInfo x) => string.IsNullOrEmpty(lastPropertyName) || comparer.Compare(x, lastProperty) > 0).Take(count).Select(delegate(ManagedPropertyInfo x)
		{
			if (includeMappedCrawledPropertiesNum > 0 && !x.IsImplicit)
			{
				x.MappedCrawledProperties = (from crawledProperty in schema.AllManagedProperties[x.Pid].GetMappedCrawledProperties(includeMappedCrawledPropertiesNum)
					select new CrawledPropertyInfo(crawledProperty)).ToList();
			}
			return x;
		});
	}

	internal ManagedPropertyInfo GetManagedProperty(string managedPropertyName, bool includeAliases, bool includeMappedCrawledProperties)
	{
		try
		{
			ManagedProperty managedProperty = schema.AllManagedProperties[managedPropertyName];
			ManagedPropertyInfo managedPropertyInfo = new ManagedPropertyInfo(managedProperty);
			managedPropertyInfo.Aliases = (includeAliases ? new List<string>(managedProperty.GetAliases()) : new List<string>());
			managedPropertyInfo.MappedCrawledProperties = (includeMappedCrawledProperties ? managedProperty.GetMappedCrawledProperties(0).ConvertAll((CrawledProperty x) => new CrawledPropertyInfo(x)) : new List<CrawledPropertyInfo>());
			return managedPropertyInfo;
		}
		catch (KeyNotFoundException)
		{
			if (indexedSchema != null && indexedSchema.ContainsManagedProperty(managedPropertyName, schema.Owner))
			{
				return CreateImplicitManagedPropertyInfo(managedPropertyName);
			}
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ManagedProperty_Name),
				managedPropertyName
			});
			throw new ObjectNotFoundException(message);
		}
	}

	internal IEnumerable<CrawledPropertyInfo> QueryCrawledProperties(Category category, string filterTerm, int count, Guid lastPropset, string lastPropertyName, bool forward, bool includeMappedProperties)
	{
		List<CrawledPropertyInfo> list = QueryCrawledPropertiesInSchema(category, filterTerm, count, lastPropset, lastPropertyName, forward, includeMappedProperties);
		if (indexedSchema != null)
		{
			IEnumerable<CrawledPropertyInfo> second = QueryCrawledPropertiesInIndex(category, filterTerm, count, lastPropset, lastPropertyName, forward, includeMappedProperties);
			CrawledPropertyInfoComparer comparer = new CrawledPropertyInfoComparer(forward);
			list = list.Union(second, comparer).ToList();
			list.Sort(comparer);
		}
		return list.Take(count);
	}

	internal CrawledPropertyInfo GetCrawledProperty(Guid propertySet, string name, int includeNumSamples, bool includeManagedMappedProperties)
	{
		CrawledPropertyInfo crawledPropertyInfo = null;
		try
		{
			CrawledProperty crawledProperty = schema.GetCrawledProperty(propertySet, name);
			IEnumerable samples = null;
			if (includeNumSamples > 0)
			{
				samples = crawledProperty.GetSamples(includeNumSamples);
			}
			IEnumerable mappedManagedProperties = null;
			if (includeManagedMappedProperties)
			{
				mappedManagedProperties = crawledProperty.GetMappedManagedProperties();
			}
			crawledPropertyInfo = new CrawledPropertyInfo(crawledProperty, samples, mappedManagedProperties);
		}
		catch (ObjectNotFoundException)
		{
			if (indexedSchema != null)
			{
				if (indexedSchema.ContainsCrawledProperty(GetIndexedCrawledPropertyName(propertySet, name), schema.Owner))
				{
					crawledPropertyInfo = CreateImplicitCrawledPropertyInfo(propertySet, name, isNameEnum: false, includeManagedMappedProperties);
				}
				else if (indexedSchema.ContainsCrawledProperty(GetIndexedEnumCrawledPropertyName(propertySet, name), schema.Owner))
				{
					crawledPropertyInfo = CreateImplicitCrawledPropertyInfo(propertySet, name, isNameEnum: true, includeManagedMappedProperties);
				}
			}
			if (crawledPropertyInfo == null)
			{
				throw;
			}
		}
		return crawledPropertyInfo;
	}

	private static ManagedPropertyInfo CreateImplicitManagedPropertyInfo(string name)
	{
		ManagedPropertyInfo managedPropertyInfo = new ManagedPropertyInfo();
		managedPropertyInfo.Name = name;
		managedPropertyInfo.IsImplicit = true;
		managedPropertyInfo.ManagedType = ManagedDataType.Text;
		managedPropertyInfo.Aliases = new List<string>();
		managedPropertyInfo.MappedCrawledProperties = new List<CrawledPropertyInfo>();
		return managedPropertyInfo;
	}

	private List<CrawledPropertyInfo> QueryCrawledPropertiesInSchema(Category category, string filterTerm, int count, Guid lastPropset, string lastPropertyName, bool forward, bool includeMappedProperties)
	{
		IEnumerable source = ((category != null) ? category.QueryCrawledProperties(filterTerm, count, lastPropset, lastPropertyName, forward) : schema.QueryCrawledProperties(filterTerm, count, lastPropset, lastPropertyName, forward));
		List<CrawledPropertyInfo> list = new List<CrawledPropertyInfo>(from property in source.OfType<CrawledProperty>()
			select new CrawledPropertyInfo(property));
		if (includeMappedProperties)
		{
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			foreach (Mapping propertyMapping in schema.GetPropertyMappings())
			{
				if (propertyMapping != null)
				{
					string key = string.Concat(propertyMapping.CrawledPropset, propertyMapping.CrawledPropertyName);
					if (!dictionary.TryGetValue(key, out var value))
					{
						value = (dictionary[key] = new List<int>());
					}
					value.Add(propertyMapping.ManagedPid);
				}
			}
			foreach (CrawledPropertyInfo item in list)
			{
				item.MappedManagedProperties = new List<ManagedPropertyInfo>();
				string key2 = string.Concat(item.Propset, item.Name);
				if (!dictionary.TryGetValue(key2, out var value2))
				{
					continue;
				}
				foreach (int item2 in value2.Where((int pid) => schema.AllManagedProperties.Contains(pid)))
				{
					item.MappedManagedProperties.Add(new ManagedPropertyInfo(schema.AllManagedProperties[item2]));
				}
			}
		}
		return list;
	}

	private IEnumerable<CrawledPropertyInfo> QueryCrawledPropertiesInIndex(Category category, string filterTerm, int count, Guid lastPropset, string lastPropertyName, bool forward, bool includeMappedProperties)
	{
		string lastPropertyName2 = (string.IsNullOrEmpty(lastPropertyName) ? null : GetIndexedCrawledPropertyName(GetCrawledProperty(lastPropset, lastPropertyName, 0, includeManagedMappedProperties: false)));
		List<string> list = new List<string>();
		if (category == null)
		{
			list.AddRange(indexedSchema.QueryCrawledProperties(GetIndexedCrawledPropertyFilter(filterTerm), lastPropertyName2, count, forward, schema.Owner));
		}
		else
		{
			List<string> list2 = (from x in category.Propsets()
				select x.ToString() into x
				where Compare(x, lastPropset.ToString(), forward) >= 0
				select x).ToList();
			list2.Sort(StringComparer.Ordinal);
			if (!forward)
			{
				list2.Reverse();
			}
			foreach (string item in list2)
			{
				list.AddRange(indexedSchema.QueryCrawledProperties(GetIndexedCrawledPropertyCategoryFilter(item, filterTerm), lastPropertyName2, count, forward, schema.Owner));
				if (list.Count >= count)
				{
					break;
				}
			}
		}
		return from x in list
			select CreateImplicitCrawledPropertyInfo(x, includeMappedProperties) into x
			where x != null
			select x;
	}

	private bool TryGetCategory(Guid propset, out Category category)
	{
		if (categoriesByPropsets == null)
		{
			categoriesByPropsets = schema.GetPropSets();
		}
		return categoriesByPropsets.TryGetValue(propset, out category);
	}

	private static string GetIndexedEnumCrawledPropertyName(Guid propset, string name)
	{
		return GetIndexedCrawledPropertyName(propset, name.StartsWith("#") ? name : ("#" + name));
	}

	private static string GetIndexedCrawledPropertyName(Guid propset, string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			return string.Format("{0}:{1}", propset.ToString("D", CultureInfo.InvariantCulture).ToUpperInvariant(), name);
		}
		return null;
	}

	private static string GetIndexedCrawledPropertyName(CrawledPropertyInfo property)
	{
		if (!property.IsNameEnum)
		{
			return GetIndexedCrawledPropertyName(property.Propset, property.Name);
		}
		return GetIndexedEnumCrawledPropertyName(property.Propset, property.Name);
	}

	private static bool TryParseCrawledProperty(string crawledPropertyName, out string category, out string property, out bool isNameEnum)
	{
		int num = crawledPropertyName.IndexOf(':');
		if (num < 0)
		{
			isNameEnum = false;
			category = null;
			property = null;
			return false;
		}
		int result = 0;
		isNameEnum = crawledPropertyName[num + 1].Equals('#') && int.TryParse(crawledPropertyName.Substring(num + 2), out result);
		property = (isNameEnum ? crawledPropertyName.Substring(num + 2) : crawledPropertyName.Substring(num + 1));
		category = crawledPropertyName.Substring(0, num);
		return true;
	}

	private CrawledPropertyInfo CreateImplicitCrawledPropertyInfo(string name, bool includeMappedProperties)
	{
		if (TryParseCrawledProperty(name, out var category, out var property, out var isNameEnum))
		{
			return CreateImplicitCrawledPropertyInfo(new Guid(category), property, isNameEnum, includeMappedProperties);
		}
		ULS.SendTraceTag(17584151u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "SchemaWrapper--Failed to parse crawled property name.");
		return null;
	}

	private CrawledPropertyInfo CreateImplicitCrawledPropertyInfo(Guid propset, string name, bool isNameEnum, bool includeMappedProperties)
	{
		if (!TryGetCategory(propset, out var category))
		{
			return null;
		}
		CrawledPropertyInfo crawledPropertyInfo = CreateImplicitCrawledPropertyInfo(propset, name, isNameEnum, category);
		if (includeMappedProperties && category.AutoCreateNewManagedProperties)
		{
			string text = AutoCreatedPropertyUtils.CrawledPropertyNameToManagedPropertyName(crawledPropertyInfo.Name);
			crawledPropertyInfo.MappedManagedProperties = new List<ManagedPropertyInfo>
			{
				new ManagedPropertyInfo
				{
					IsImplicit = true,
					Name = text,
					Description = text,
					ManagedType = ManagedDataType.Text,
					Queryable = category.Queryable,
					Searchable = category.FullTextQueriable,
					Retrievable = category.Retrievable,
					EnabledForScoping = category.Scoped,
					HasMultipleValues = category.MultipleValues
				}
			};
		}
		return crawledPropertyInfo;
	}

	private static CrawledPropertyInfo CreateImplicitCrawledPropertyInfo(Guid propset, string name, bool isNameEnum, Category category)
	{
		CrawledPropertyInfo crawledPropertyInfo = new CrawledPropertyInfo();
		crawledPropertyInfo.Propset = propset;
		crawledPropertyInfo.Name = name;
		crawledPropertyInfo.CategoryName = category.Name;
		crawledPropertyInfo.IsImplicit = true;
		crawledPropertyInfo.IsMappedToContents = category.MapToContents;
		crawledPropertyInfo.IsNameEnum = isNameEnum;
		return crawledPropertyInfo;
	}

	private static string GetIndexedCrawledPropertyFilter(string filterTerm)
	{
		if (!string.IsNullOrEmpty(filterTerm))
		{
			return $"*:*{filterTerm}*";
		}
		return null;
	}

	private static string GetIndexedCrawledPropertyCategoryFilter(string propSet, string filterTerm)
	{
		return string.Format("{0}:*{1}", propSet, string.IsNullOrEmpty(filterTerm) ? string.Empty : (filterTerm + "*"));
	}

	private static bool MatchFilter(string filterTerm, string value)
	{
		if (filterTerm != null)
		{
			return value.IndexOf(filterTerm, StringComparison.InvariantCultureIgnoreCase) >= 0;
		}
		return true;
	}

	private static int Compare(string x, string y, bool forward)
	{
		if (!forward)
		{
			return string.CompareOrdinal(y, x);
		}
		return string.CompareOrdinal(x, y);
	}
}
