using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public class UpdateParameters
{
	public OutOfLineBindings OOLBindings;

	public IEnumerable<IXmlaParameter> ExtraParameters;

	public IXmlaParameter PushedDataParam;

	public IXmlaParameter EndOfDataParam;

	public bool IsUnfinishedPipeline;

	public IEnumerable<IXmlaParameter> Parameters
	{
		get
		{
			if (PushedDataParam != null)
			{
				yield return PushedDataParam;
			}
			if (EndOfDataParam != null)
			{
				yield return EndOfDataParam;
			}
			if (ExtraParameters == null)
			{
				yield break;
			}
			foreach (IXmlaParameter extraParameter in ExtraParameters)
			{
				yield return extraParameter;
			}
		}
	}

	internal static bool IsEmpty(UpdateParameters updateParams)
	{
		if (updateParams != null)
		{
			if (updateParams.OOLBindings == null)
			{
				return !updateParams.Parameters.Any();
			}
			return false;
		}
		return true;
	}
}
