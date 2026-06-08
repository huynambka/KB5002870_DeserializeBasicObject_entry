using System.Collections.Generic;

namespace Cobalt;

public class DataElementFragmentationStack
{
	private readonly ulong _fragmentSize;

	private readonly Stack<DataElement> _stack = new Stack<DataElement>();

	public int Remaining => _stack.Count;

	public DataElementFragmentationStack(ulong fragmentSize)
	{
		_fragmentSize = fragmentSize;
	}

	public void Add(DataElement dataElement)
	{
		IList<DataElement> list = DataElementFragmentation.FragmentDataElement(dataElement, _fragmentSize);
		foreach (DataElement item in list)
		{
			_stack.Push(item);
		}
	}

	public void AddRange(IEnumerable<DataElement> dataElements)
	{
		foreach (DataElement dataElement in dataElements)
		{
			Add(dataElement);
		}
	}

	public IList<DataElement> Pop(ulong quota)
	{
		List<DataElement> list = new List<DataElement>();
		ulong num = quota;
		while ((num != 0 || list.Count == 0) && _stack.Count > 0)
		{
			DataElement dataElement = _stack.Pop();
			list.Add(dataElement);
			num = Utils.SubtractMinZero(num, dataElement.SerializedSize);
		}
		return list;
	}
}
