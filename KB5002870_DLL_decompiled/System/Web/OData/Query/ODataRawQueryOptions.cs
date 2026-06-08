namespace System.Web.OData.Query;

public class ODataRawQueryOptions
{
	public string Filter { get; internal set; }

	public string Apply { get; internal set; }

	public string OrderBy { get; internal set; }

	public string Top { get; internal set; }

	public string Skip { get; internal set; }

	public string Select { get; internal set; }

	public string Expand { get; internal set; }

	public string Count { get; internal set; }

	public string Format { get; internal set; }

	public string SkipToken { get; internal set; }

	public string DeltaToken { get; internal set; }
}
