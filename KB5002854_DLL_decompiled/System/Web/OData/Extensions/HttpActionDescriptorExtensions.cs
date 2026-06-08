using System.ComponentModel;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.OData.Builder;
using Microsoft.OData.Edm;

namespace System.Web.OData.Extensions;

[EditorBrowsable(EditorBrowsableState.Never)]
internal static class HttpActionDescriptorExtensions
{
	private const string ModelKeyPrefix = "System.Web.OData.Model+";

	internal static IEdmModel GetEdmModel(this HttpActionDescriptor actionDescriptor, Type entityClrType)
	{
		if (actionDescriptor == null)
		{
			throw Error.ArgumentNull("actionDescriptor");
		}
		if (entityClrType == null)
		{
			throw Error.ArgumentNull("entityClrType");
		}
		object orAdd = actionDescriptor.Properties.GetOrAdd("System.Web.OData.Model+" + entityClrType.FullName, delegate
		{
			ODataConventionModelBuilder oDataConventionModelBuilder = new ODataConventionModelBuilder(actionDescriptor.Configuration, isQueryCompositionMode: true);
			EntityTypeConfiguration entityType = oDataConventionModelBuilder.AddEntityType(entityClrType);
			oDataConventionModelBuilder.AddEntitySet(entityClrType.Name, entityType);
			return oDataConventionModelBuilder.GetEdmModel();
		});
		return (IEdmModel)((orAdd is IEdmModel) ? orAdd : null);
	}
}
