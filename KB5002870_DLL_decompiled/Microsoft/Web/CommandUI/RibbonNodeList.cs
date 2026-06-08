using System.Collections;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Web.CommandUI;

public class RibbonNodeList : IEnumerable<DataNode>, IEnumerable
{
	private IList<DataNode> _ribbonNodeList;

	public int Count => _ribbonNodeList.Count;

	public DataNode this[int index] => _ribbonNodeList[index];

	public RibbonNodeList(IList<DataNode> ribbonNodeList)
	{
		_ribbonNodeList = ribbonNodeList;
	}

	public static RibbonNodeList CreateList(XmlNodeList list)
	{
		List<DataNode> list2 = new List<DataNode>();
		foreach (XmlNode item in list)
		{
			list2.Add(new DataNode(item));
		}
		return new RibbonNodeList(list2);
	}

	public IEnumerator<DataNode> GetEnumerator()
	{
		for (int i = 0; i < _ribbonNodeList.Count; i++)
		{
			yield return _ribbonNodeList[i];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
