using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.OData.Formatter;
using System.Web.OData.Formatter.Deserialization;
using System.Web.OData.Formatter.Serialization;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData;

public class ResourceContext
{
	private object _resourceInstance;

	public ODataSerializerContext SerializerContext { get; set; }

	public HttpRequestMessage Request
	{
		get
		{
			return SerializerContext.Request;
		}
		set
		{
			SerializerContext.Request = value;
		}
	}

	public IEdmModel EdmModel
	{
		get
		{
			return SerializerContext.Model;
		}
		set
		{
			SerializerContext.Model = value;
		}
	}

	public IEdmNavigationSource NavigationSource
	{
		get
		{
			return SerializerContext.NavigationSource;
		}
		set
		{
			SerializerContext.NavigationSource = value;
		}
	}

	public IEdmStructuredType StructuredType { get; set; }

	public IEdmStructuredObject EdmObject { get; set; }

	public object ResourceInstance
	{
		get
		{
			if (_resourceInstance == null)
			{
				_resourceInstance = BuildResourceInstance();
			}
			return _resourceInstance;
		}
		set
		{
			_resourceInstance = value;
		}
	}

	public UrlHelper Url
	{
		get
		{
			return SerializerContext.Url;
		}
		set
		{
			SerializerContext.Url = value;
		}
	}

	public bool SkipExpensiveAvailabilityChecks
	{
		get
		{
			return SerializerContext.SkipExpensiveAvailabilityChecks;
		}
		set
		{
			SerializerContext.SkipExpensiveAvailabilityChecks = value;
		}
	}

	public IDictionary<string, object> DynamicComplexProperties { get; set; }

	public ResourceContext()
	{
		SerializerContext = new ODataSerializerContext();
	}

	public ResourceContext(ODataSerializerContext serializerContext, IEdmStructuredTypeReference structuredType, object resourceInstance)
		: this(serializerContext, structuredType, AsEdmResourceObject(resourceInstance, structuredType, serializerContext.Model))
	{
	}

	private ResourceContext(ODataSerializerContext serializerContext, IEdmStructuredTypeReference structuredType, IEdmStructuredObject edmObject)
	{
		if (serializerContext == null)
		{
			throw Error.ArgumentNull("serializerContext");
		}
		SerializerContext = serializerContext;
		StructuredType = ExtensionMethods.StructuredDefinition(structuredType);
		EdmObject = edmObject;
	}

	public object GetPropertyValue(string propertyName)
	{
		if (EdmObject == null)
		{
			throw Error.InvalidOperation(SRResources.EdmObjectNull, typeof(ResourceContext).Name);
		}
		if (EdmObject.TryGetPropertyValue(propertyName, out var value))
		{
			return value;
		}
		IEdmTypeReference edmType = EdmObject.GetEdmType();
		if (edmType == null)
		{
			throw Error.InvalidOperation(SRResources.EdmTypeCannotBeNull, EdmObject.GetType().FullName, typeof(IEdmObject).Name);
		}
		throw Error.InvalidOperation(SRResources.PropertyNotFound, ToTraceStringExtensionMethods.ToTraceString(edmType), propertyName);
	}

	private object BuildResourceInstance()
	{
		if (EdmObject == null)
		{
			return null;
		}
		if (EdmObject is TypedEdmStructuredObject typedEdmStructuredObject)
		{
			return typedEdmStructuredObject.Instance;
		}
		Type clrType = EdmLibHelpers.GetClrType((IEdmType)(object)StructuredType, EdmModel);
		if (clrType == null)
		{
			throw new InvalidOperationException(Error.Format(SRResources.MappingDoesNotContainResourceType, ExtensionMethods.FullTypeName((IEdmType)(object)StructuredType)));
		}
		object obj = Activator.CreateInstance(clrType);
		foreach (IEdmStructuralProperty item in ExtensionMethods.StructuralProperties(StructuredType))
		{
			if (EdmObject.TryGetPropertyValue(((IEdmNamedElement)item).Name, out var value) && value != null)
			{
				if (value.GetType().IsCollection())
				{
					DeserializationHelpers.SetCollectionProperty(obj, (IEdmProperty)(object)item, value, ((IEdmNamedElement)item).Name);
				}
				else
				{
					DeserializationHelpers.SetProperty(obj, ((IEdmNamedElement)item).Name, value);
				}
			}
		}
		return obj;
	}

	private static IEdmStructuredObject AsEdmResourceObject(object resourceInstance, IEdmStructuredTypeReference structuredType, IEdmModel model)
	{
		if (structuredType == null)
		{
			throw Error.ArgumentNull("structuredType");
		}
		if (resourceInstance is IEdmStructuredObject result)
		{
			return result;
		}
		if (EdmTypeSemantics.IsEntity((IEdmTypeReference)(object)structuredType))
		{
			return new TypedEdmEntityObject(resourceInstance, EdmTypeSemantics.AsEntity((IEdmTypeReference)(object)structuredType), model);
		}
		return new TypedEdmComplexObject(resourceInstance, EdmTypeSemantics.AsComplex((IEdmTypeReference)(object)structuredType), model);
	}
}
public class ResourceContext<TStructuredType> : ResourceContext
{
	[Obsolete("Resource instance might not be available when the incoming uri has a $select. Use the EdmObject property instead.")]
	public new TStructuredType ResourceInstance
	{
		get
		{
			return (TStructuredType)base.ResourceInstance;
		}
		set
		{
			base.ResourceInstance = value;
		}
	}
}
