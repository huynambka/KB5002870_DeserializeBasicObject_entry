using System;
using System.Web;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal class ResultBlockPageParametersReader : PageParametersReader
{
	public const string UpdatesControlIdParameter = "updatesControlId";

	public const string ViewParameter = "view";

	public const string BlockIdParameter = "BlockId";

	public Guid? ResultBlockId { get; set; }

	public string UpdatesControlId { get; set; }

	public bool ViewMode { get; set; }

	public ResultBlockPageParametersReader(HttpRequest request)
		: base(request)
	{
	}

	protected override void InitializeReader()
	{
		base.InitializeReader();
		string text = base.Request.QueryString["BlockId"];
		if (!string.IsNullOrEmpty(text))
		{
			if (!Guid.TryParse(text, out var result))
			{
				ResultBlockId = null;
			}
			else
			{
				ResultBlockId = result;
			}
		}
		UpdatesControlId = base.Request.QueryString["updatesControlId"];
		ViewMode = !string.IsNullOrEmpty(base.Request["view"]);
	}
}
