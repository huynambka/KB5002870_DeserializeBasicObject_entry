using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[Serializable]
public sealed class ParameterGetRemainingResultRecord
{
	private string _members;

	public string Members
	{
		get
		{
			return _members;
		}
		set
		{
			_members = value;
		}
	}
}
