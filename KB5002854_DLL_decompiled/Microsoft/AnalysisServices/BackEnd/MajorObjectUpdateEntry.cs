using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class MajorObjectUpdateEntry
{
	private MajorObjectEntry majorObjectEntry;

	private UpdateOptions updateOptions;

	internal MajorObjectEntry MajorObjectEntry => majorObjectEntry;

	public MajorObjectUpdateEntry(MajorObjectEntry majorObjectEntry, UpdateOptions updateOptions)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.majorObjectEntry = majorObjectEntry;
		this.updateOptions = updateOptions;
	}

	internal bool Contains(MajorObjectUpdateEntry item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if ((UpdateOptions)(updateOptions & item.updateOptions) != item.updateOptions)
		{
			return false;
		}
		if (majorObjectEntry.Equals(item.majorObjectEntry))
		{
			return true;
		}
		if (majorObjectEntry.Contains(item.majorObjectEntry))
		{
			return (updateOptions & 1) > 0;
		}
		return false;
	}

	internal void DoUpdate()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		majorObjectEntry.DoUpdate(updateOptions);
	}

	internal Type GetMajorObjectType()
	{
		return majorObjectEntry.GetMajorObjectType();
	}
}
