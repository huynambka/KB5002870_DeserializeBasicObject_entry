using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Metadata;

namespace System.Web.Http.Controllers;

public abstract class HttpParameterBinding
{
	private readonly HttpParameterDescriptor _descriptor;

	public virtual bool WillReadBody => false;

	public bool IsValid => ErrorMessage == null;

	public virtual string ErrorMessage => null;

	public HttpParameterDescriptor Descriptor => _descriptor;

	protected HttpParameterBinding(HttpParameterDescriptor descriptor)
	{
		if (descriptor == null)
		{
			throw Error.ArgumentNull("descriptor");
		}
		_descriptor = descriptor;
	}

	public abstract Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken);

	protected object GetValue(HttpActionContext actionContext)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		actionContext.ActionArguments.TryGetValue(Descriptor.ParameterName, out var value);
		return value;
	}

	protected void SetValue(HttpActionContext actionContext, object value)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		actionContext.ActionArguments[Descriptor.ParameterName] = value;
	}
}
