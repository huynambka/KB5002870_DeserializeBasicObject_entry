using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class CTextMetadataPool
{
	private List<TextMetadata> _WordPool;

	private List<TextMetadata> _LinePool;

	private List<TextMetadata> _UnitPool;

	private List<TextMetadata> _FontSizePool;

	private List<TextMetadata> _FontStylePool;

	private List<TextMetadata> _TextAlignmentPool;

	private List<TextMetadata> _ParagraphPool;

	private List<TextMetadata>[] _pools;

	private bool sorted;

	public CTextMetadataPool()
	{
		_WordPool = new List<TextMetadata>();
		_LinePool = new List<TextMetadata>();
		_UnitPool = new List<TextMetadata>();
		_FontSizePool = new List<TextMetadata>();
		_FontStylePool = new List<TextMetadata>();
		_TextAlignmentPool = new List<TextMetadata>();
		_ParagraphPool = new List<TextMetadata>();
		_pools = new List<TextMetadata>[7];
		_pools[3] = _FontSizePool;
		_pools[4] = _FontStylePool;
		_pools[1] = _LinePool;
		_pools[6] = _ParagraphPool;
		_pools[5] = _TextAlignmentPool;
		_pools[0] = _UnitPool;
		_pools[2] = _WordPool;
		sorted = false;
	}

	public List<TextMetadata> GetPool(EMetadataType t)
	{
		return _pools[(int)t];
	}

	private static void AdjustArray(List<TextMetadata> _metadataItemsArray, TextMetadata textMetadata)
	{
		int offset = textMetadata.Offset;
		int length = textMetadata.Length;
		for (int i = 0; i < _metadataItemsArray.Count; i++)
		{
			int offset2 = _metadataItemsArray[i].Offset;
			int length2 = _metadataItemsArray[i].Length;
			if (offset2 < offset && offset2 + length2 > offset + length)
			{
				int num = offset + length;
				int length3 = offset2 + length2 - num;
				TextMetadata textMetadata2 = _metadataItemsArray[i].Clone() as TextMetadata;
				textMetadata2.Offset = num;
				textMetadata2.Length = length3;
				textMetadata2.Index = _metadataItemsArray.Count;
				_metadataItemsArray.Add(textMetadata2);
				length3 = offset - offset2;
				_metadataItemsArray[i].Length = length3;
			}
			else if (offset2 >= offset && offset2 + length2 <= offset + length)
			{
				_metadataItemsArray.RemoveAt(i);
				i--;
			}
			else if (offset2 < offset && offset < offset2 + length2)
			{
				int length4 = offset - offset2;
				_metadataItemsArray[i].Length = length4;
			}
			else if (offset <= offset2 && offset2 < offset + length)
			{
				int num2 = offset + length;
				int length5 = offset2 + length2 - num2;
				_metadataItemsArray[i].Offset = num2;
				_metadataItemsArray[i].Length = length5;
			}
		}
	}

	public void Sort()
	{
		if (!sorted)
		{
			sorted = true;
			List<TextMetadata>[] pools = _pools;
			foreach (List<TextMetadata> list in pools)
			{
				list.Sort();
			}
		}
	}

	public int Add(TextMetadata m)
	{
		List<TextMetadata> pool = GetPool(m.MetadataType);
		int count = pool.Count;
		AdjustArray(pool, m);
		m.Index = count;
		pool.Add(m);
		sorted = false;
		return count;
	}
}
