using System;

namespace Cobalt;

public class NonExecutingRoundtrip : Roundtrip
{
	public NonExecutingRoundtrip()
	{
		base.RequestBatch.HasExecuted = true;
	}

	protected override void OnExecuteRoundtrip()
	{
		throw new NotImplementedException();
	}
}
