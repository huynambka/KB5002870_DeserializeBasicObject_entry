namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ScorecardAjaxRenderRequest
{
	private string scorecardLocation;

	private string renderTargetId;

	private string resourcePath;

	private string scorecardControlId;

	private string scorecardControlType;

	private AjaxRenderRequestRecord _renderRequestRecord;

	public string ScorecardLocation
	{
		get
		{
			return scorecardLocation;
		}
		set
		{
			scorecardLocation = value;
		}
	}

	public string RenderTargetId
	{
		get
		{
			return renderTargetId;
		}
		set
		{
			renderTargetId = value;
		}
	}

	public string ResourcePath
	{
		get
		{
			return resourcePath;
		}
		set
		{
			resourcePath = value;
		}
	}

	public string ScorecardControlId
	{
		get
		{
			return scorecardControlId;
		}
		set
		{
			scorecardControlId = value;
		}
	}

	public string ScorecardControlType
	{
		get
		{
			return scorecardControlType;
		}
		set
		{
			scorecardControlType = value;
		}
	}

	public AjaxRenderRequestRecord RenderRequestRecord
	{
		get
		{
			return _renderRequestRecord;
		}
		set
		{
			_renderRequestRecord = value;
		}
	}
}
