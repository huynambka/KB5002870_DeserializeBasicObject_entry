using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation;

namespace System.Web.Http.ModelBinding;

public class FormatterParameterBinding : HttpParameterBinding
{
	private const string CancellationTokenKey = "MS_FormatterParameterBinding_CancellationToken";

	private IEnumerable<MediaTypeFormatter> _formatters;

	private string _errorMessage;

	public override bool WillReadBody => true;

	public override string ErrorMessage => _errorMessage;

	public IEnumerable<MediaTypeFormatter> Formatters
	{
		get
		{
			return _formatters;
		}
		set
		{
			if (value == null)
			{
				throw Error.ArgumentNull("formatters");
			}
			_formatters = value;
		}
	}

	public IBodyModelValidator BodyModelValidator { get; set; }

	public FormatterParameterBinding(HttpParameterDescriptor descriptor, IEnumerable<MediaTypeFormatter> formatters, IBodyModelValidator bodyModelValidator)
		: base(descriptor)
	{
		if (descriptor.IsOptional)
		{
			_errorMessage = Error.Format(SRResources.OptionalBodyParameterNotSupported, descriptor.Prefix ?? descriptor.ParameterName, GetType().Name);
		}
		Formatters = formatters;
		BodyModelValidator = bodyModelValidator;
	}

	public virtual Task<object> ReadContentAsync(HttpRequestMessage request, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
	{
		if (!request.Properties.TryGetValue("MS_FormatterParameterBinding_CancellationToken", out var value))
		{
			value = CancellationToken.None;
		}
		return ReadContentAsync(request, type, formatters, formatterLogger, (CancellationToken)value);
	}

	public virtual Task<object> ReadContentAsync(HttpRequestMessage request, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger, CancellationToken cancellationToken)
	{
		//IL_0032: Expected O, but got Unknown
		HttpContent content = request.Content;
		if (content == null)
		{
			object defaultValueForType = MediaTypeFormatter.GetDefaultValueForType(type);
			if (defaultValueForType == null)
			{
				return TaskHelpers.NullResult();
			}
			return Task.FromResult(defaultValueForType);
		}
		try
		{
			return HttpContentExtensions.ReadAsAsync(content, type, formatters, formatterLogger, cancellationToken);
		}
		catch (UnsupportedMediaTypeException ex)
		{
			UnsupportedMediaTypeException ex2 = ex;
			string format = ((content.Headers.ContentType == null) ? SRResources.UnsupportedMediaTypeNoContentType : SRResources.UnsupportedMediaType);
			throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.UnsupportedMediaType, Error.Format(format, ex2.MediaType.MediaType), (Exception)(object)ex2));
		}
	}

	public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		HttpParameterDescriptor descriptor = base.Descriptor;
		Type parameterType = descriptor.ParameterType;
		HttpRequestMessage request = actionContext.ControllerContext.Request;
		IFormatterLogger formatterLogger = (IFormatterLogger)(object)new ModelStateFormatterLogger(actionContext.ModelState, descriptor.ParameterName);
		return ExecuteBindingAsyncCore(metadataProvider, actionContext, descriptor, parameterType, request, formatterLogger, cancellationToken);
	}

	private async Task ExecuteBindingAsyncCore(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, HttpParameterDescriptor paramFromBody, Type type, HttpRequestMessage request, IFormatterLogger formatterLogger, CancellationToken cancellationToken)
	{
		request.Properties["MS_FormatterParameterBinding_CancellationToken"] = cancellationToken;
		object model = await ReadContentAsync(request, type, _formatters, formatterLogger);
		SetValue(actionContext, model);
		if (BodyModelValidator != null)
		{
			BodyModelValidator.Validate(model, type, metadataProvider, actionContext, paramFromBody.ParameterName);
		}
	}
}
