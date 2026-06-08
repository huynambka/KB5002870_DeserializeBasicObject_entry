using System;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class LinkResolverAnnotationProcessor : IAnnotationProcessor
{
	private Uri baseUri;

	public string BaseUri
	{
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				baseUri = null;
				return;
			}
			if (!value.EndsWith("/", StringComparison.Ordinal) && !value.EndsWith("\\", StringComparison.Ordinal))
			{
				value += "/";
			}
			Uri.TryCreate(value, UriKind.Absolute, out baseUri);
		}
	}

	public ContentHandlerAnnotation ProcessAnnotation(ContentHandlerAnnotation annotation)
	{
		if (!annotation.Name.Equals("link", StringComparison.Ordinal))
		{
			return annotation;
		}
		string property = annotation.GetProperty("href");
		if (property == null)
		{
			return annotation;
		}
		if (!Uri.TryCreate(baseUri, property, out var result))
		{
			return annotation;
		}
		if (string.Equals(result.Scheme, "mailto", StringComparison.OrdinalIgnoreCase))
		{
			return annotation;
		}
		try
		{
			annotation.SetProperty("href", result.GetComponents(UriComponents.HttpRequestUrl | UriComponents.Fragment, UriFormat.UriEscaped));
			return annotation;
		}
		catch (UriFormatException)
		{
			return annotation;
		}
	}
}
