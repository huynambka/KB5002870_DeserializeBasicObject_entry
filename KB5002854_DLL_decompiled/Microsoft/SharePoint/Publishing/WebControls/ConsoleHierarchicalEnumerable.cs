using System.Collections;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class ConsoleHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
{
	private ConsoleNodeCollection myTree;

	internal ConsoleHierarchicalEnumerable(ConsoleNodeCollection consoleNodeCollection)
	{
		myTree = consoleNodeCollection;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		ArrayList arrayList;
		if (myTree != null)
		{
			arrayList = new ArrayList(myTree.Count);
			foreach (ConsoleNode item in myTree)
			{
				arrayList.Add(new ConsoleHierarchyData(item));
			}
		}
		else
		{
			arrayList = new ArrayList(0);
		}
		return arrayList.GetEnumerator();
	}

	IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object currentNode)
	{
		return (IHierarchyData)currentNode;
	}
}
