using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;

namespace System.Web.OData.Routing;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
public sealed class ODataPathParameterBindingAttribute : ParameterBindingAttribute
{
	internal class ODataPathParameterBinding : HttpParameterBinding
	{
		public ODataPathParameterBinding(HttpParameterDescriptor parameterDescriptor)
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
			((HttpParameterBinding)this).SetValue(actionContext, (object)request.ODataProperties().Path);
			return TaskHelpers.Completed();
		}
	}

	public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
	{
		return (HttpParameterBinding)(object)new ODataPathParameterBinding(parameter);
	}
}
