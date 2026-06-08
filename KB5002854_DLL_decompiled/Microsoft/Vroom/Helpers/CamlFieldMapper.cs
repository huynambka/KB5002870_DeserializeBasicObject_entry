using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web.OData;
using System.Web.OData.Query;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;
using Microsoft.OneDrive.AssemblyResolution;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Attributes;
using Microsoft.Vroom.Models.Edm;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.SharePoint;
using Microsoft.Vroom.Models.SitesApi;

namespace Microsoft.Vroom.Helpers;

[ServiceImplementation(typeof(ICamlFieldMapper))]
[SingletonLifetime]
internal class CamlFieldMapper : ICamlFieldMapper
{
	private readonly IEnumerable<string> defaultItemViewFields;

	private readonly IEnumerable<string> defaultListItemViewFields;

	private readonly Dictionary<string, IEnumerable<string>> dynamicCamlFieldMapping;

	private readonly IEdmModel edmModel;

	private readonly ConcurrentDictionary<PropertySegment, IEnumerable<string>> camlFieldMapping = new ConcurrentDictionary<PropertySegment, IEnumerable<string>>();

	public CamlFieldMapper(IAranea aranea, IEdmModelFactory modelFactory)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)aranea, "aranea");
		ObjectExtensions.ThrowIfArgumentNull((object)modelFactory, "modelFactory");
		defaultItemViewFields = (from propertyInfo in typeof(Item).GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where ((MemberInfo)propertyInfo).GetCustomAttribute<ContainedAttribute>() == null
			select propertyInfo).SelectMany(delegate(PropertyInfo propertyInfo)
		{
			CamlAttribute customAttribute3 = ((MemberInfo)propertyInfo).GetCustomAttribute<CamlAttribute>();
			return (customAttribute3 == null) ? Enumerable.Empty<string>() : customAttribute3.ViewFields;
		}).Distinct().ToArray();
		defaultListItemViewFields = (from propertyInfo in typeof(ListItem).GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where ((MemberInfo)propertyInfo).GetCustomAttribute<ContainedAttribute>() == null
			select propertyInfo).SelectMany(delegate(PropertyInfo propertyInfo)
		{
			CamlAttribute customAttribute3 = ((MemberInfo)propertyInfo).GetCustomAttribute<CamlAttribute>();
			return (customAttribute3 == null) ? Enumerable.Empty<string>() : customAttribute3.ViewFields;
		}).Distinct().ToArray();
		dynamicCamlFieldMapping = new Dictionary<string, IEnumerable<string>>();
		foreach (Type item in aranea.GetAllImplementationsOf<CustomFacet>())
		{
			DataContractAttribute customAttribute = item.GetCustomAttribute<DataContractAttribute>();
			if (customAttribute != null && "oneDrive".Equals(customAttribute.Namespace, StringComparison.Ordinal))
			{
				CamlAttribute customAttribute2 = ((MemberInfo)item).GetCustomAttribute<CamlAttribute>();
				if (customAttribute2 != null)
				{
					dynamicCamlFieldMapping[customAttribute.Name] = customAttribute2.ViewFields;
				}
			}
		}
		edmModel = modelFactory.CreateModel();
	}

	public ISet<string> GetRequestedFieldNames(ODataQueryOptions queryOptions)
	{
		object value = null;
		if (queryOptions.Request.Properties.TryGetValue("ODataQueryOptionsExtenions.CachedSelectedCamlFields", out value))
		{
			return (ISet<string>)value;
		}
		IEnumerable<string> enumerable = Enumerable.Empty<string>();
		if (queryOptions.SelectExpand != null)
		{
			ODataPathSegment[] source = (from selectItem in queryOptions.SelectExpand.SelectExpandClause.SelectedItems.OfType<PathSelectItem>()
				select ((ODataPath)selectItem.SelectedPath).FirstSegment).ToArray();
			IEnumerable<string> first = source.OfType<PropertySegment>().SelectMany(GetCamlFieldsForPropertySegment);
			IEnumerable<string> value2;
			IEnumerable<string> second = source.OfType<DynamicPathSegment>().SelectMany((DynamicPathSegment dynamicSegment) => (!dynamicCamlFieldMapping.TryGetValue(((ODataPathSegment)dynamicSegment).Identifier, out value2)) ? Enumerable.Empty<string>() : value2);
			enumerable = first.Concat(second);
		}
		if (queryOptions.SelectExpand == null || queryOptions.SelectExpand.SelectExpandClause.SelectedItems.OfType<WildcardSelectItem>().Any())
		{
			enumerable = enumerable.Concat(GetDefaultCamlFields(queryOptions));
		}
		HashSet<string> hashSet = new HashSet<string>(enumerable, StringComparer.OrdinalIgnoreCase);
		queryOptions.Request.Properties["ODataQueryOptionsExtenions.CachedSelectedCamlFields"] = hashSet;
		return hashSet;
	}

	private IEnumerable<string> GetCamlFieldsForPropertySegment(PropertySegment propertySegment)
	{
		return camlFieldMapping.GetOrAdd(propertySegment, delegate(PropertySegment s)
		{
			ClrPropertyInfoAnnotation annotationValue = ExtensionMethods.GetAnnotationValue<ClrPropertyInfoAnnotation>(edmModel, (IEdmElement)(object)s.Property);
			if (annotationValue == null)
			{
				return Enumerable.Empty<string>();
			}
			PropertyInfo clrPropertyInfo = annotationValue.ClrPropertyInfo;
			if (clrPropertyInfo == null)
			{
				return Enumerable.Empty<string>();
			}
			CamlAttribute customAttribute = ((MemberInfo)clrPropertyInfo).GetCustomAttribute<CamlAttribute>();
			return (customAttribute == null) ? Enumerable.Empty<string>() : customAttribute.ViewFields;
		});
	}

	private IEnumerable<string> GetDefaultCamlFields(ODataQueryOptions queryOptions)
	{
		if (queryOptions is ODataQueryOptions<Item>)
		{
			return defaultItemViewFields;
		}
		if (queryOptions is ODataQueryOptions<ListItem>)
		{
			return defaultListItemViewFields;
		}
		return Enumerable.Empty<string>();
	}
}
