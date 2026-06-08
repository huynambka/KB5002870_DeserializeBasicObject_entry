using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class ErrorReport
{
	public ErrorLevel Level { get; set; }

	public string ErrorMessage { get; set; }

	public IList<ErrorReport> InnerErrors { get; set; }
}
