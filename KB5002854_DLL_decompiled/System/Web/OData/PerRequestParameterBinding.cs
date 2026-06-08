using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.OData;

internal class PerRequestParameterBinding : HttpParameterBinding
{
	private IEnumerable<MediaTypeFormatter> _formatters;

	public override bool WillReadBody => true;

	public PerRequestParameterBinding(HttpParameterDescriptor descriptor, IEnumerable<MediaTypeFormatter> formatters)
		: base(descriptor)
	{
		if (formatters == null)
		{
			throw Error.ArgumentNull("formatters");
		}
		_formatters = formatters;
	}

	public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		List<MediaTypeFormatter> list = new List<MediaTypeFormatter>();
		foreach (MediaTypeFormatter formatter in _formatters)
		{
			MediaTypeFormatter perRequestFormatterInstance = formatter.GetPerRequestFormatterInstance(((HttpParameterBinding)this).Descriptor.ParameterType, actionContext.Request, actionContext.Request.Content.Headers.ContentType);
			list.Add(perRequestFormatterInstance);
		}
		HttpParameterBinding val = CreateInnerBinding(list);
		return val.ExecuteBindingAsync(metadataProvider, actionContext, cancellationToken);
	}

	protected virtual HttpParameterBinding CreateInnerBinding(IEnumerable<MediaTypeFormatter> perRequestFormatters)
	{
		return ParameterBindingExtensions.BindWithFormatter(((HttpParameterBinding)this).Descriptor, perRequestFormatters);
	}
}
