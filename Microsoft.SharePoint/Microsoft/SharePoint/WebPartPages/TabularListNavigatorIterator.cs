using System;
using System.Collections;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DB7 RID: 11703
	internal class TabularListNavigatorIterator : XPathNodeIterator
	{
		// Token: 0x0601C620 RID: 116256 RVA: 0x009AD5D1 File Offset: 0x009AB7D1
		public TabularListNavigatorIterator(TabularListNavigator nav)
		{
			this._nav = new TabularListNavigator(nav);
			this._count = -1;
		}

		// Token: 0x0601C621 RID: 116257 RVA: 0x009AD5EC File Offset: 0x009AB7EC
		public TabularListNavigatorIterator(TabularListNavigatorIterator flvi)
		{
			this._nav = new TabularListNavigator(flvi._nav);
			this._madeFirstMove = flvi._madeFirstMove;
			this._index = flvi._index;
			this._count = flvi._count;
		}

		// Token: 0x170093A6 RID: 37798
		// (get) Token: 0x0601C622 RID: 116258 RVA: 0x009AD629 File Offset: 0x009AB829
		public override XPathNavigator Current
		{
			get
			{
				if (!this._madeFirstMove)
				{
					return null;
				}
				return this._nav;
			}
		}

		// Token: 0x170093A7 RID: 37799
		// (get) Token: 0x0601C623 RID: 116259 RVA: 0x009AD63B File Offset: 0x009AB83B
		public override int CurrentPosition
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x170093A8 RID: 37800
		// (get) Token: 0x0601C624 RID: 116260 RVA: 0x009AD644 File Offset: 0x009AB844
		public override int Count
		{
			get
			{
				if (this._count == -1)
				{
					this._count = 0;
					TabularListNavigator tabularListNavigator = new TabularListNavigator(this._nav);
					if (this._madeFirstMove)
					{
						tabularListNavigator.MoveToParent();
					}
					this._count = 0;
					if (tabularListNavigator.MoveToFirstChild())
					{
						while (tabularListNavigator.MoveToNext())
						{
							this._count++;
						}
					}
				}
				return this._count;
			}
		}

		// Token: 0x0601C625 RID: 116261 RVA: 0x009AD6A9 File Offset: 0x009AB8A9
		public override XPathNodeIterator Clone()
		{
			return new TabularListNavigatorIterator(this);
		}

		// Token: 0x0601C626 RID: 116262 RVA: 0x009AD6B1 File Offset: 0x009AB8B1
		public override bool MoveNext()
		{
			this._index++;
			if (this._madeFirstMove)
			{
				return this._nav.MoveToNext();
			}
			this._madeFirstMove = true;
			return this._nav.MoveToFirstChild();
		}

		// Token: 0x0601C627 RID: 116263 RVA: 0x009AD6E7 File Offset: 0x009AB8E7
		public override IEnumerator GetEnumerator()
		{
			return this._nav._dataEnumeration.GetEnumerator();
		}

		// Token: 0x040179C7 RID: 96711
		private TabularListNavigator _nav;

		// Token: 0x040179C8 RID: 96712
		private bool _madeFirstMove;

		// Token: 0x040179C9 RID: 96713
		private int _index;

		// Token: 0x040179CA RID: 96714
		private int _count;
	}
}
