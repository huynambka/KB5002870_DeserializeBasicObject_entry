using System;
using System.Collections;
using System.Web.UI;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D11 RID: 11537
	internal class AggregateHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
	{
		// Token: 0x0601BEBB RID: 114363 RVA: 0x0097C47A File Offset: 0x0097A67A
		public AggregateHierarchicalEnumerable(ArrayList navigatorList)
		{
			this._navigatorList = navigatorList;
		}

		// Token: 0x0601BEBC RID: 114364 RVA: 0x0097C48C File Offset: 0x0097A68C
		IEnumerator IEnumerable.GetEnumerator()
		{
			ArrayList arrayList = new ArrayList(this._navigatorList.Count);
			foreach (object obj in this._navigatorList)
			{
				XPathNavigator xpathNavigator = (XPathNavigator)obj;
				arrayList.Add(new AggregateHierarchyData(xpathNavigator));
			}
			if (arrayList.Count == 0)
			{
				return null;
			}
			return arrayList.GetEnumerator();
		}

		// Token: 0x0601BEBD RID: 114365 RVA: 0x0097C50C File Offset: 0x0097A70C
		IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object enumeratedItem)
		{
			return (IHierarchyData)enumeratedItem;
		}

		// Token: 0x0401758B RID: 95627
		private ArrayList _navigatorList;
	}
}
