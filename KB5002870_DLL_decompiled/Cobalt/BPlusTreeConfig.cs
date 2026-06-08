namespace Cobalt;

public class BPlusTreeConfig
{
	public int BranchingFactor { get; private set; }

	public int KeyLength { get; private set; }

	public int ValueLength { get; private set; }

	public int NodeReferenceLength => 36;

	public BPlusTreeConfig(int branchingFactor, int keyLength, int valueLength)
	{
		BranchingFactor = branchingFactor;
		KeyLength = keyLength;
		ValueLength = valueLength;
	}
}
