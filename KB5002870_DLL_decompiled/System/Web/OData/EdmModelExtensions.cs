using System.ComponentModel;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Builder;
using System.Web.OData.Formatter;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class EdmModelExtensions
{
	public static NavigationSourceLinkBuilderAnnotation GetNavigationSourceLinkBuilder(this IEdmModel model, IEdmNavigationSource navigationSource)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		NavigationSourceLinkBuilderAnnotation navigationSourceLinkBuilderAnnotation = ExtensionMethods.GetAnnotationValue<NavigationSourceLinkBuilderAnnotation>(model, (IEdmElement)(object)navigationSource);
		if (navigationSourceLinkBuilderAnnotation == null)
		{
			navigationSourceLinkBuilderAnnotation = new NavigationSourceLinkBuilderAnnotation(navigationSource, model);
			model.SetNavigationSourceLinkBuilder(navigationSource, navigationSourceLinkBuilderAnnotation);
		}
		return navigationSourceLinkBuilderAnnotation;
	}

	public static void SetNavigationSourceLinkBuilder(this IEdmModel model, IEdmNavigationSource navigationSource, NavigationSourceLinkBuilderAnnotation navigationSourceLinkBuilder)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		ExtensionMethods.SetAnnotationValue<NavigationSourceLinkBuilderAnnotation>(model, (IEdmElement)(object)navigationSource, navigationSourceLinkBuilder);
	}

	public static OperationLinkBuilder GetOperationLinkBuilder(this IEdmModel model, IEdmOperation operation)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (operation == null)
		{
			throw Error.ArgumentNull("operation");
		}
		OperationLinkBuilder operationLinkBuilder = ExtensionMethods.GetAnnotationValue<OperationLinkBuilder>(model, (IEdmElement)(object)operation);
		if (operationLinkBuilder == null)
		{
			operationLinkBuilder = GetDefaultOperationLinkBuilder(operation);
			model.SetOperationLinkBuilder(operation, operationLinkBuilder);
		}
		return operationLinkBuilder;
	}

	public static void SetOperationLinkBuilder(this IEdmModel model, IEdmOperation operation, OperationLinkBuilder operationLinkBuilder)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		ExtensionMethods.SetAnnotationValue<OperationLinkBuilder>(model, (IEdmElement)(object)operation, operationLinkBuilder);
	}

	internal static ClrTypeCache GetTypeMappingCache(this IEdmModel model)
	{
		ClrTypeCache clrTypeCache = ExtensionMethods.GetAnnotationValue<ClrTypeCache>(model, (IEdmElement)(object)model);
		if (clrTypeCache == null)
		{
			clrTypeCache = new ClrTypeCache();
			ExtensionMethods.SetAnnotationValue<ClrTypeCache>(model, (IEdmElement)(object)model, clrTypeCache);
		}
		return clrTypeCache;
	}

	internal static void SetOperationTitleAnnotation(this IEdmModel model, IEdmOperation action, OperationTitleAnnotation title)
	{
		ExtensionMethods.SetAnnotationValue<OperationTitleAnnotation>(model, (IEdmElement)(object)action, title);
	}

	internal static OperationTitleAnnotation GetOperationTitleAnnotation(this IEdmModel model, IEdmOperation operation)
	{
		return ExtensionMethods.GetAnnotationValue<OperationTitleAnnotation>(model, (IEdmElement)(object)operation);
	}

	private static OperationLinkBuilder GetDefaultOperationLinkBuilder(IEdmOperation operation)
	{
		OperationLinkBuilder result = null;
		if (operation.Parameters != null)
		{
			if (EdmTypeSemantics.IsEntity(operation.Parameters.First().Type))
			{
				result = ((!(operation is IEdmAction)) ? new OperationLinkBuilder((ResourceContext resourceContext) => resourceContext.GenerateFunctionLink(operation), followsConventions: true) : new OperationLinkBuilder((ResourceContext resourceContext) => resourceContext.GenerateActionLink(operation), followsConventions: true));
			}
			else if (EdmTypeSemantics.IsCollection(operation.Parameters.First().Type))
			{
				result = ((!(operation is IEdmAction)) ? new OperationLinkBuilder((ResourceSetContext reseourceSetContext) => reseourceSetContext.GenerateFunctionLink(operation), followsConventions: true) : new OperationLinkBuilder((ResourceSetContext reseourceSetContext) => reseourceSetContext.GenerateActionLink(operation), followsConventions: true));
			}
		}
		return result;
	}
}
