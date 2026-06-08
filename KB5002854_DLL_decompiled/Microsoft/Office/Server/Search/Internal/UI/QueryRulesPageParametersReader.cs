using System;
using System.Web;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal class QueryRulesPageParametersReader : PageParametersReader
{
	public const string FilterTypeParameter = "FilterType";

	public const string FilterValueParameter = "FilterValue";

	public const string PublishDateParameter = "PublishDate";

	public const string UserSegmentParameter = "UserSegment";

	public const string CategoryTermSetParameter = "CategoryTermSet";

	public const string CategoryParameter = "Category";

	public const string SourceIdParameter = "SourceId";

	public const string AllSourcesSelectionValue = "all";

	public const string UpgradeValidatedParameter = "Upgraded";

	public FilterType FilterType { get; set; }

	public string FilterValue { get; set; }

	public string PublishDate { get; set; }

	public string UserSegmentValue { get; set; }

	public string CategoryValue { get; set; }

	public string CategoryTermSetValue { get; set; }

	public Guid? SourceId { get; set; }

	public bool ShowAllSources { get; set; }

	public bool IsUpgradeValidated { get; set; }

	public QueryRulesPageParametersReader(HttpRequest request)
		: base(request)
	{
	}

	private FilterType GetFilterType(string filterTypeParamValue)
	{
		FilterType result = FilterType.None;
		if (string.IsNullOrEmpty(filterTypeParamValue))
		{
			return result;
		}
		if (!Enum.TryParse<FilterType>(filterTypeParamValue, out result))
		{
			return FilterType.None;
		}
		return result;
	}

	protected override void InitializeReader()
	{
		base.InitializeReader();
		string filterTypeParamValue = base.Request.QueryString["FilterType"];
		FilterType = GetFilterType(filterTypeParamValue);
		FilterValue = base.Request.QueryString["FilterValue"];
		PublishDate = base.Request.QueryString["PublishDate"];
		UserSegmentValue = base.Request.QueryString["UserSegment"];
		CategoryValue = base.Request.QueryString["Category"];
		CategoryTermSetValue = base.Request.QueryString["CategoryTermSet"];
		ShowAllSources = false;
		string text = base.Request.QueryString["SourceId"];
		SourceId = null;
		if (Guid.TryParse(text, out var result))
		{
			SourceId = result;
		}
		else if (!string.IsNullOrWhiteSpace(text) && text.Equals("all", StringComparison.OrdinalIgnoreCase))
		{
			ShowAllSources = true;
		}
		IsUpgradeValidated = !string.IsNullOrEmpty(base.Request.QueryString["Upgraded"]);
	}
}
