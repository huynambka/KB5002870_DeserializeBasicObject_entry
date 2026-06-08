using System;
using System.Collections;
using System.Web.UI;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D12 RID: 11538
	internal sealed class AggregateHierarchyData : IHierarchyData
	{
		// Token: 0x0601BEBE RID: 114366 RVA: 0x0097C514 File Offset: 0x0097A714
		internal AggregateHierarchyData(XPathNavigator navigator)
		{
			this._navigator = navigator;
		}

		// Token: 0x0601BEBF RID: 114367 RVA: 0x0097C524 File Offset: 0x0097A724
		private string CreateRecursivePath(XPathNavigator navigator)
		{
			XPathNavigator xpathNavigator = navigator.Clone();
			if (!xpathNavigator.MoveToParent())
			{
				return string.Empty;
			}
			return this.CreateRecursivePath(xpathNavigator) + "/" + this.FindNodePosition(xpathNavigator, navigator);
		}

		// Token: 0x0601BEC0 RID: 114368 RVA: 0x0097C560 File Offset: 0x0097A760
		private string FindNodePosition(XPathNavigator parentNavigator, XPathNavigator navigator)
		{
			if (navigator == null || parentNavigator == null)
			{
				return string.Empty;
			}
			XPathNavigator xpathNavigator = parentNavigator.Clone();
			if (navigator.NodeType == XPathNodeType.Element)
			{
				if (xpathNavigator.MoveToFirstChild())
				{
					while (!xpathNavigator.IsSamePosition(navigator))
					{
						if (!xpathNavigator.MoveToNext())
						{
							goto IL_0071;
						}
					}
					return navigator.Name;
				}
			}
			else if (navigator.NodeType == XPathNodeType.Attribute && xpathNavigator.MoveToFirstAttribute())
			{
				while (!xpathNavigator.IsSamePosition(navigator))
				{
					if (!xpathNavigator.MoveToNextAttribute())
					{
						goto IL_0071;
					}
				}
				return "@" + xpathNavigator.Name;
			}
			IL_0071:
			return string.Empty;
		}

		// Token: 0x0601BEC1 RID: 114369 RVA: 0x0097C5E4 File Offset: 0x0097A7E4
		public override string ToString()
		{
			if (this._navigator.NodeType == XPathNodeType.Attribute)
			{
				return this._navigator.Value;
			}
			if (this._navigator.Name != string.Empty)
			{
				return this._navigator.Name;
			}
			return "root";
		}

		// Token: 0x17009199 RID: 37273
		// (get) Token: 0x0601BEC2 RID: 114370 RVA: 0x0097C633 File Offset: 0x0097A833
		bool IHierarchyData.HasChildren
		{
			get
			{
				return this._navigator.HasChildren || this._navigator.HasAttributes;
			}
		}

		// Token: 0x1700919A RID: 37274
		// (get) Token: 0x0601BEC3 RID: 114371 RVA: 0x0097C64F File Offset: 0x0097A84F
		object IHierarchyData.Item
		{
			get
			{
				return this._navigator;
			}
		}

		// Token: 0x1700919B RID: 37275
		// (get) Token: 0x0601BEC4 RID: 114372 RVA: 0x0097C657 File Offset: 0x0097A857
		string IHierarchyData.Path
		{
			get
			{
				return this.CreateRecursivePath(this._navigator);
			}
		}

		// Token: 0x1700919C RID: 37276
		// (get) Token: 0x0601BEC5 RID: 114373 RVA: 0x0097C665 File Offset: 0x0097A865
		string IHierarchyData.Type
		{
			get
			{
				return this._navigator.Name;
			}
		}

		// Token: 0x0601BEC6 RID: 114374 RVA: 0x0097C674 File Offset: 0x0097A874
		private ArrayList GetChildrenNodes()
		{
			ArrayList arrayList = new ArrayList();
			XPathNavigator xpathNavigator = this._navigator.Clone();
			if (xpathNavigator.MoveToFirstChild())
			{
				arrayList.Add(xpathNavigator.Clone());
				while (xpathNavigator.MoveToNext())
				{
					arrayList.Add(xpathNavigator.Clone());
				}
			}
			else if (xpathNavigator.MoveToFirstAttribute())
			{
				arrayList.Add(xpathNavigator.Clone());
				while (xpathNavigator.MoveToNextAttribute())
				{
					arrayList.Add(xpathNavigator.Clone());
				}
			}
			return arrayList;
		}

		// Token: 0x0601BEC7 RID: 114375 RVA: 0x0097C6F0 File Offset: 0x0097A8F0
		IHierarchicalEnumerable IHierarchyData.GetChildren()
		{
			ArrayList childrenNodes = this.GetChildrenNodes();
			if (childrenNodes.Count > 0)
			{
				return new AggregateHierarchicalEnumerable(childrenNodes);
			}
			return null;
		}

		// Token: 0x0601BEC8 RID: 114376 RVA: 0x0097C715 File Offset: 0x0097A915
		IHierarchyData IHierarchyData.GetParent()
		{
			if (this._navigator.MoveToParent())
			{
				return new AggregateHierarchyData(this._navigator);
			}
			return null;
		}

		// Token: 0x0401758C RID: 95628
		private XPathNavigator _navigator;
	}
}
