using System;

namespace BihConsumerInterop;

internal class BihConsumer : BihConsumerRetail
{
	public BihConsumer()
	{
	}

	public BihConsumer(string context, string componentName)
	{
	}

	public BihConsumer(string context, string componentName, string globalObjectPrefixName)
	{
	}

	public override void Reset()
	{
	}

	public override void Dispose()
	{
	}

	public override void Behave(string pointId)
	{
	}

	public override BehaviorPointData BehaveAndGetData(string pointId)
	{
		return null;
	}

	public override void BehaveAndThrow(string pointId, Exception e)
	{
	}

	public override void BehaveAndThrow(string pointId, Exception[] exceptions)
	{
	}
}
