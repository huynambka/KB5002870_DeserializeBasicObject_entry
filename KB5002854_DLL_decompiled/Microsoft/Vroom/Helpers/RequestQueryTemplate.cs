namespace Microsoft.Vroom.Helpers;

public class RequestQueryTemplate : IRequestQueryTemplate
{
	public string QueryName { get; private set; }

	public string QueryTemplate { get; private set; }

	protected RequestQueryTemplate(string queryName, string queryTemplate)
	{
		QueryName = queryName;
		QueryTemplate = queryTemplate;
	}
}
