using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding;

public class ErrorParameterBinding : HttpParameterBinding
{
	private readonly string _message;

	public override string ErrorMessage => _message;

	public ErrorParameterBinding(HttpParameterDescriptor descriptor, string message)
		: base(descriptor)
	{
		if (message == null)
		{
			throw Error.ArgumentNull(message);
		}
		_message = message;
	}

	public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		return TaskHelpers.FromError(new InvalidOperationException());
	}
}
