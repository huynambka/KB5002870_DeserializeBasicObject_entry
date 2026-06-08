using System.Web.UI;

namespace Microsoft.PerformancePoint.Scorecards.WebControls.Transforms;

internal sealed class TransformerGridViewPostBackEventHandlers : Control, IPostBackEventHandler, INamingContainer
{
	public const string UpdateBeginPointToken = "UpdateBeginPoint";

	public const string UpdateEndPointToken = "UpdateEndPoint";

	private readonly TransformerGridView _transformerGridView;

	public TransformerGridViewPostBackEventHandlers()
	{
	}

	public TransformerGridViewPostBackEventHandlers(TransformerGridView transformerGridView)
	{
		_transformerGridView = transformerGridView;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		string[] array = eventArgument.Split(',');
		switch (array[0])
		{
		case "UpdateBeginPoint":
			_transformerGridView.UpdateBeginPoint(array[1], array[2], array[3]);
			break;
		case "UpdateEndPoint":
			_transformerGridView.UpdateEndPoint(array[1], array[2]);
			break;
		}
	}
}
