using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
public sealed class ODataQueryParameterBindingAttribute : ParameterBindingAttribute
{
	internal class ODataQueryParameterBinding : HttpParameterBinding
	{
		private const string CreateODataQueryOptionsCtorKey = "MS_CreateODataQueryOptionsOfT";

		private static MethodInfo _createODataQueryOptions = typeof(ODataQueryParameterBinding).GetMethod("CreateODataQueryOptions");

		public ODataQueryParameterBinding(HttpParameterDescriptor parameterDescriptor)
			: base(parameterDescriptor)
		{
		}

		public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			HttpRequestMessage request = actionContext.Request;
			if (request == null)
			{
				throw Error.Argument("actionContext", SRResources.ActionContextMustHaveRequest);
			}
			HttpActionDescriptor actionDescriptor = actionContext.ActionDescriptor;
			if (actionDescriptor == null)
			{
				throw Error.Argument("actionContext", SRResources.ActionContextMustHaveDescriptor);
			}
			HttpConfiguration configuration = HttpRequestMessageExtensions.GetConfiguration(request);
			if (configuration == null)
			{
				throw Error.Argument("actionContext", SRResources.RequestMustContainConfiguration);
			}
			Type entityClrType = GetEntityClrTypeFromParameterType(((HttpParameterBinding)this).Descriptor) ?? GetEntityClrTypeFromActionReturnType(actionDescriptor);
			IEdmModel model = request.GetModel();
			IEdmModel model2 = (((object)model != EdmCoreModel.Instance) ? model : actionDescriptor.GetEdmModel(entityClrType));
			ODataQueryContext arg = new ODataQueryContext(model2, entityClrType, request.ODataProperties().Path);
			Func<ODataQueryContext, HttpRequestMessage, ODataQueryOptions> func = (Func<ODataQueryContext, HttpRequestMessage, ODataQueryOptions>)((HttpParameterBinding)this).Descriptor.Properties.GetOrAdd("MS_CreateODataQueryOptionsOfT", (object _) => Delegate.CreateDelegate(typeof(Func<ODataQueryContext, HttpRequestMessage, ODataQueryOptions>), _createODataQueryOptions.MakeGenericMethod(entityClrType)));
			ODataQueryOptions oDataQueryOptions = func(arg, request);
			((HttpParameterBinding)this).SetValue(actionContext, (object)oDataQueryOptions);
			return TaskHelpers.Completed();
		}

		public static ODataQueryOptions<T> CreateODataQueryOptions<T>(ODataQueryContext context, HttpRequestMessage request)
		{
			return new ODataQueryOptions<T>(context, request);
		}

		internal static Type GetEntityClrTypeFromActionReturnType(HttpActionDescriptor actionDescriptor)
		{
			if (actionDescriptor.ReturnType == null)
			{
				throw Error.InvalidOperation(SRResources.FailedToBuildEdmModelBecauseReturnTypeIsNull, actionDescriptor.ActionName, actionDescriptor.ControllerDescriptor.ControllerName);
			}
			Type implementedIEnumerableType = TypeHelper.GetImplementedIEnumerableType(actionDescriptor.ReturnType);
			if (implementedIEnumerableType == null)
			{
				throw Error.InvalidOperation(SRResources.FailedToRetrieveTypeToBuildEdmModel, actionDescriptor.ActionName, actionDescriptor.ControllerDescriptor.ControllerName, actionDescriptor.ReturnType.FullName);
			}
			return implementedIEnumerableType;
		}

		internal static Type GetEntityClrTypeFromParameterType(HttpParameterDescriptor parameterDescriptor)
		{
			Type parameterType = parameterDescriptor.ParameterType;
			if (parameterType.IsGenericType && parameterType.GetGenericTypeDefinition() == typeof(ODataQueryOptions<>))
			{
				return parameterType.GetGenericArguments().Single();
			}
			return null;
		}
	}

	public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
	{
		return (HttpParameterBinding)(object)new ODataQueryParameterBinding(parameter);
	}
}
