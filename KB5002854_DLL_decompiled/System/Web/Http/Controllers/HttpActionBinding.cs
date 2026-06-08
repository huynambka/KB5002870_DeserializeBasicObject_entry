using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Metadata;

namespace System.Web.Http.Controllers;

public class HttpActionBinding
{
	private HttpActionDescriptor _actionDescriptor;

	private HttpParameterBinding[] _parameterBindings;

	private ModelMetadataProvider _metadataProvider;

	public HttpActionDescriptor ActionDescriptor
	{
		get
		{
			return _actionDescriptor;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			_actionDescriptor = value;
		}
	}

	public HttpParameterBinding[] ParameterBindings
	{
		get
		{
			return _parameterBindings;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			_parameterBindings = value;
		}
	}

	public HttpActionBinding()
	{
	}

	public HttpActionBinding(HttpActionDescriptor actionDescriptor, HttpParameterBinding[] bindings)
	{
		ActionDescriptor = actionDescriptor;
		ParameterBindings = bindings;
	}

	public virtual Task ExecuteBindingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		if (_parameterBindings.Length == 0)
		{
			return TaskHelpers.Completed();
		}
		for (int i = 0; i < ParameterBindings.Length; i++)
		{
			HttpParameterBinding httpParameterBinding = ParameterBindings[i];
			if (!httpParameterBinding.IsValid)
			{
				throw new InvalidOperationException(httpParameterBinding.ErrorMessage);
			}
		}
		if (_metadataProvider == null)
		{
			HttpConfiguration configuration = actionContext.ControllerContext.Configuration;
			_metadataProvider = configuration.Services.GetModelMetadataProvider();
		}
		return ExecuteBindingAsyncCore(actionContext, cancellationToken);
	}

	private async Task ExecuteBindingAsyncCore(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		for (int index = 0; index < ParameterBindings.Length; index++)
		{
			HttpParameterBinding parameterBinder = ParameterBindings[index];
			await parameterBinder.ExecuteBindingAsync(_metadataProvider, actionContext, cancellationToken);
		}
	}
}
