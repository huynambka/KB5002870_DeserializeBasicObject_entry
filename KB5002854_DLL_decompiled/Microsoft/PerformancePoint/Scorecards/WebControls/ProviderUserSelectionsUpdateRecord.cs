using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class ProviderUserSelectionsUpdateRecord
{
	public ClientProviderRecord ProviderRecord { get; set; }

	public ClientParameterRecord ParameterRecord { get; set; }

	public void Validate()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (ProviderRecord == null || ParameterRecord == null)
		{
			throw new BpmException(WebControlsResources.GetString("Ajax_InvalidProviderUserSelectionsUpdateRecord"), (ErrorCode)21215);
		}
		ProviderRecord.Validate();
		ParameterRecord.Validate();
	}
}
