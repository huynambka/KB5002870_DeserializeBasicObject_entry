namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class Hasher
{
	private int _seed;

	public Hasher(int seed)
	{
		_seed = seed;
	}

	public int GetHashCode(int key)
	{
		int num = Hash(key);
		num += _seed;
		return Hash(num);
	}

	public static int Hash(int key)
	{
		key += ~(key << 15);
		key ^= key >> 10;
		key += key << 3;
		key ^= key >> 6;
		key += ~(key << 11);
		key ^= key >> 16;
		return key;
	}
}
