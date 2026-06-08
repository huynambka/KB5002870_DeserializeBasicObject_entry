using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding;

public class CancellationTokenParameterBinding : HttpParameterBinding
{
	public CancellationTokenParameterBinding(HttpParameterDescriptor descriptor)
		: base(descriptor)
	{
	}

	public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		string parameterName = base.Descriptor.ParameterName;
		actionContext.ActionArguments.Add(parameterName, cancellationToken);
		return TaskHelpers.Completed();
	}
}
