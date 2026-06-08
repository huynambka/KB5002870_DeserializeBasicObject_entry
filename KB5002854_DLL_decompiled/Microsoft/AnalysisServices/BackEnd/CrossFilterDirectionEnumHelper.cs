using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public static class CrossFilterDirectionEnumHelper
{
	public static CrossFilterDirection ConvertToAMO(this CrossFilterDirection direction)
	{
		if (direction != CrossFilterDirection.Both)
		{
			return (CrossFilterDirection)0;
		}
		return (CrossFilterDirection)2;
	}

	public static CrossFilterDirection Convert(this CrossFilterDirection direction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)direction == 2)
		{
			return CrossFilterDirection.Both;
		}
		return CrossFilterDirection.Single;
	}

	public static CrossFilterDirection Convert(this CrossFilteringBehavior crossFilterDirection)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)crossFilterDirection == 2)
		{
			return CrossFilterDirection.Both;
		}
		if ((int)crossFilterDirection == 3)
		{
			return CrossFilterDirection.Auto;
		}
		return CrossFilterDirection.Single;
	}

	public static CrossFilteringBehavior ConvertToTOM(this CrossFilterDirection crossFilterDirection)
	{
		return (CrossFilteringBehavior)(crossFilterDirection switch
		{
			CrossFilterDirection.Both => 2, 
			CrossFilterDirection.Auto => 3, 
			_ => 1, 
		});
	}
}
