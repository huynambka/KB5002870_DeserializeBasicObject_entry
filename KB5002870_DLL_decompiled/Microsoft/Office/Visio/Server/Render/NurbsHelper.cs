using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class NurbsHelper : GeoHelper
{
	internal NurbsHelper(double shapeWidth, double shapeHeight)
		: base(shapeWidth, shapeHeight)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		utilityGeoHelper = (MGeoHelper)new MNurbsHelper(shapeWidth, shapeHeight);
	}

	internal override void Apply()
	{
		utilityGeoHelper.Apply();
	}

	internal void SetStartPoint(double x, double y)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((MNurbsHelper)utilityGeoHelper).SetStartPoint(x, y);
	}
}
