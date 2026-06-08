namespace Microsoft.PerformancePoint.Scorecards.Extensions;

public interface IGridViewTransform
{
	string GetId();

	GridViewTransformType GetTransformType();

	void Execute(GridViewData viewData, PropertyBag parameters, IGlobalCache cache);
}
