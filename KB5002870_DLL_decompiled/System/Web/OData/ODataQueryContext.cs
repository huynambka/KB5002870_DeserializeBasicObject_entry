using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using System.Web.OData.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData.Edm;

namespace System.Web.OData;

public class ODataQueryContext
{
	private DefaultQuerySettings _defaultQuerySettings;

	public DefaultQuerySettings DefaultQuerySettings
	{
		get
		{
			if (_defaultQuerySettings == null)
			{
				_defaultQuerySettings = ((RequestContainer != null) ? ServiceProviderServiceExtensions.GetRequiredService<DefaultQuerySettings>(RequestContainer) : new DefaultQuerySettings());
			}
			return _defaultQuerySettings;
		}
	}

	public IEdmModel Model { get; private set; }

	public IEdmType ElementType { get; private set; }

	public IEdmNavigationSource NavigationSource { get; private set; }

	public Type ElementClrType { get; internal set; }

	public ODataPath Path { get; private set; }

	public IServiceProvider RequestContainer { get; internal set; }

	internal IEdmProperty TargetProperty { get; private set; }

	internal IEdmStructuredType TargetStructuredType { get; private set; }

	internal string TargetName { get; private set; }

	public ODataQueryContext(IEdmModel model, Type elementClrType, ODataPath path)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (elementClrType == null)
		{
			throw Error.ArgumentNull("elementClrType");
		}
		ElementType = model.GetEdmType(elementClrType);
		if (ElementType == null)
		{
			throw Error.Argument("elementClrType", SRResources.ClrTypeNotInModel, elementClrType.FullName);
		}
		ElementClrType = elementClrType;
		Model = model;
		Path = path;
		NavigationSource = GetNavigationSource(Model, ElementType, path);
		GetPathContext();
	}

	public ODataQueryContext(IEdmModel model, IEdmType elementType, ODataPath path)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (elementType == null)
		{
			throw Error.ArgumentNull("elementType");
		}
		Model = model;
		ElementType = elementType;
		Path = path;
		NavigationSource = GetNavigationSource(Model, ElementType, path);
		GetPathContext();
	}

	internal ODataQueryContext(IEdmModel model, Type elementClrType)
		: this(model, elementClrType, null)
	{
	}

	internal ODataQueryContext(IEdmModel model, IEdmType elementType)
		: this(model, elementType, null)
	{
	}

	private static IEdmNavigationSource GetNavigationSource(IEdmModel model, IEdmType elementType, ODataPath odataPath)
	{
		IEdmNavigationSource val = odataPath?.NavigationSource;
		if (val != null)
		{
			return val;
		}
		IEdmEntityContainer entityContainer = model.EntityContainer;
		if (entityContainer == null)
		{
			return null;
		}
		List<IEdmEntitySet> list = (from e in ExtensionMethods.EntitySets(entityContainer)
			where (object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)e) == elementType
			select e).ToList();
		if (list.Count == 1)
		{
			return (IEdmNavigationSource)(object)list[0];
		}
		return null;
	}

	private void GetPathContext()
	{
		if (Path != null)
		{
			EdmLibHelpers.GetPropertyAndStructuredTypeFromPath(Path.Segments, out var property, out var structuredType, out var name);
			TargetProperty = property;
			TargetStructuredType = structuredType;
			TargetName = name;
		}
		else
		{
			IEdmType elementType = ElementType;
			TargetStructuredType = (IEdmStructuredType)(object)((elementType is IEdmStructuredType) ? elementType : null);
		}
	}
}
