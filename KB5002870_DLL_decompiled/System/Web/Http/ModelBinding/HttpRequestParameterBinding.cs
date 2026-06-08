using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding;

public class HttpRequestParameterBinding : HttpParameterBinding
{
	public HttpRequestParameterBinding(HttpParameterDescriptor descriptor)
		: base(descriptor)
	{
	}

	public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		string parameterName = base.Descriptor.ParameterName;
		HttpRequestMessage request = actionContext.ControllerContext.Request;
		actionContext.ActionArguments.Add(parameterName, request);
		return TaskHelpers.Completed();
	}
}
