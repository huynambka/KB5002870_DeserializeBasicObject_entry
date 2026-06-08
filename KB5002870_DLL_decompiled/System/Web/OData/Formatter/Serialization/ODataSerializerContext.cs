using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter.Serialization;

public class ODataSerializerContext
{
	private ClrTypeCache _typeMappingCache;

	private IDictionary<object, object> _items;

	public HttpRequestMessage Request { get; set; }

	public HttpRequestContext RequestContext { get; set; }

	public UrlHelper Url { get; set; }

	public IEdmNavigationSource NavigationSource { get; set; }

	public IEdmModel Model { get; set; }

	public ODataPath Path { get; set; }

	public string RootElementName { get; set; }

	public bool SkipExpensiveAvailabilityChecks { get; set; }

	public ODataMetadataLevel MetadataLevel { get; set; }

	public SelectExpandClause SelectExpandClause { get; set; }

	public ResourceContext ExpandedResource { get; set; }

	public IEdmProperty EdmProperty { get; set; }

	public IEdmNavigationProperty NavigationProperty
	{
		get
		{
			IEdmProperty edmProperty = EdmProperty;
			return (IEdmNavigationProperty)(object)((edmProperty is IEdmNavigationProperty) ? edmProperty : null);
		}
	}

	public IDictionary<object, object> Items
	{
		get
		{
			_items = _items ?? new Dictionary<object, object>();
			return _items;
		}
		private set
		{
			_items = value;
		}
	}

	public ODataSerializerContext()
	{
	}

	public ODataSerializerContext(ResourceContext resource, SelectExpandClause selectExpandClause, IEdmProperty edmProperty)
	{
		if (resource == null)
		{
			throw Error.ArgumentNull("resource");
		}
		ODataSerializerContext serializerContext = resource.SerializerContext;
		Request = serializerContext.Request;
		RequestContext = serializerContext.RequestContext;
		Url = serializerContext.Url;
		Model = serializerContext.Model;
		Path = serializerContext.Path;
		RootElementName = serializerContext.RootElementName;
		SkipExpensiveAvailabilityChecks = serializerContext.SkipExpensiveAvailabilityChecks;
		MetadataLevel = serializerContext.MetadataLevel;
		Items = serializerContext.Items;
		ExpandedResource = resource;
		SelectExpandClause = selectExpandClause;
		EdmProperty = edmProperty;
		if (serializerContext.NavigationSource != null)
		{
			IEdmNavigationProperty val = (IEdmNavigationProperty)(object)((edmProperty is IEdmNavigationProperty) ? edmProperty : null);
			if (val != null)
			{
				NavigationSource = serializerContext.NavigationSource.FindNavigationTarget(NavigationProperty);
			}
		}
	}

	internal IEdmTypeReference GetEdmType(object instance, Type type)
	{
		IEdmTypeReference val;
		if (instance is IEdmObject edmObject)
		{
			val = edmObject.GetEdmType();
			if (val == null)
			{
				throw Error.InvalidOperation(SRResources.EdmTypeCannotBeNull, edmObject.GetType().FullName, typeof(IEdmObject).Name);
			}
		}
		else
		{
			if (Model == null)
			{
				throw Error.InvalidOperation(SRResources.RequestMustHaveModel);
			}
			_typeMappingCache = _typeMappingCache ?? Model.GetTypeMappingCache();
			val = _typeMappingCache.GetEdmType(type, Model);
			if (val == null)
			{
				if (instance != null)
				{
					val = _typeMappingCache.GetEdmType(instance.GetType(), Model);
				}
				if (val == null)
				{
					throw Error.InvalidOperation(SRResources.ClrTypeNotInModel, type);
				}
			}
			else if (instance != null)
			{
				IEdmTypeReference edmType = _typeMappingCache.GetEdmType(instance.GetType(), Model);
				if (edmType != null && edmType != val)
				{
					val = edmType;
				}
			}
		}
		return val;
	}
}
