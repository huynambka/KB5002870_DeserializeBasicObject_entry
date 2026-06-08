using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.FileServices.PathTranslation;

internal class PathTranslatorState
{
	public IDictionary<string, string> Headers { get; private set; }

	public string HttpMethod { get; set; }

	public string Path { get; private set; }

	public NameValueCollection QueryString { get; private set; }

	public string TranslatedPath { get; set; }

	internal bool MeExisted { get; set; }

	internal LinkedList<string> Segments { get; set; }

	public PathTranslatorState(string httpMethod, IDictionary<string, string> headers, string path, NameValueCollection queryString)
	{
		Headers = headers;
		HttpMethod = httpMethod;
		Path = path;
		QueryString = queryString;
	}
}
