using System;

namespace Cobalt.BlobStorage;

public class BlobAggregatorConfig
{
	public static readonly BlobAggregatorConfig Default = new BlobAggregatorConfig(neverCombineGroupings: false, packBasedOnDataSizesOnly: false, disableBlackBox: false, 0uL);

	public bool NeverCombineGroupings { get; private set; }

	public bool PackBasedOnDataSizesOnly { get; private set; }

	public bool DisableBlackBox { get; private set; }

	public ulong FlushGenerationNumber { get; private set; }

	public BlobAggregatorConfig(bool neverCombineGroupings = false, bool packBasedOnDataSizesOnly = false, bool disableBlackBox = false, ulong flushGenerationNumber = 0uL)
	{
		NeverCombineGroupings = neverCombineGroupings;
		PackBasedOnDataSizesOnly = packBasedOnDataSizesOnly;
		DisableBlackBox = disableBlackBox;
		FlushGenerationNumber = flushGenerationNumber;
	}

	public BlobAggregatorConfig(BlobAggregatorConfig copyFrom, bool? neverCombineGroupings = false, bool? packBasedOnDataSizesOnly = false, bool? disableBlackBox = false, ulong? flushGenerationNumber = 0uL)
	{
		if (copyFrom == null)
		{
			throw new ArgumentNullException();
		}
		NeverCombineGroupings = neverCombineGroupings ?? copyFrom.NeverCombineGroupings;
		PackBasedOnDataSizesOnly = packBasedOnDataSizesOnly ?? copyFrom.PackBasedOnDataSizesOnly;
		DisableBlackBox = disableBlackBox ?? copyFrom.DisableBlackBox;
		FlushGenerationNumber = flushGenerationNumber ?? copyFrom.FlushGenerationNumber;
	}
}
