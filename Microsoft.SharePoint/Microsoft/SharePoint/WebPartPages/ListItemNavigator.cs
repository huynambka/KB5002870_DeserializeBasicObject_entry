using System;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DD8 RID: 11736
	internal class ListItemNavigator : XPathNavigator
	{
		// Token: 0x0601C767 RID: 116583 RVA: 0x009B9D77 File Offset: 0x009B7F77
		public ListItemNavigator()
		{
			ListItemNavigator.m_nameTable = new NameTable();
		}

		// Token: 0x0601C768 RID: 116584 RVA: 0x009B9DA0 File Offset: 0x009B7FA0
		public ListItemNavigator(ListItemNavigator nav)
		{
			this.m_nodeLevel = nav.m_nodeLevel;
			this.m_attrIndex = nav.m_attrIndex;
			this.m_listItems = nav.m_listItems;
			this.m_nodeIndex = nav.m_nodeIndex;
			this.m_schemaCollection = nav.m_schemaCollection;
			this.m_isLookupArray = nav.m_isLookupArray;
			this.m_rowCount = nav.m_rowCount;
			this.m_flagAttr = nav.m_flagAttr;
			this.m_resultRow = nav.m_resultRow;
			this.m_resultRoot = nav.m_resultRoot;
		}

		// Token: 0x0601C769 RID: 116585 RVA: 0x009B9E44 File Offset: 0x009B8044
		public ListItemNavigator(object[,] listItems, string[] schemaCollection, bool[] isLookupArray, uint rowCount, string resultRoot, string resultRow)
		{
			this.m_listItems = listItems;
			this.m_schemaCollection = schemaCollection;
			this.m_isLookupArray = isLookupArray;
			this.m_rowCount = (int)rowCount;
			this.m_resultRoot = resultRoot;
			this.m_resultRow = resultRow;
			ListItemNavigator.m_nameTable = new NameTable();
		}

		// Token: 0x0601C76A RID: 116586 RVA: 0x009B9EA4 File Offset: 0x009B80A4
		public override XPathNavigator Clone()
		{
			return new ListItemNavigator(this);
		}

		// Token: 0x170093EC RID: 37868
		// (get) Token: 0x0601C76B RID: 116587 RVA: 0x009B9EAC File Offset: 0x009B80AC
		public override string BaseURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170093ED RID: 37869
		// (get) Token: 0x0601C76C RID: 116588 RVA: 0x009B9EB3 File Offset: 0x009B80B3
		public override bool HasChildren
		{
			get
			{
				return this.m_nodeLevel <= 2;
			}
		}

		// Token: 0x170093EE RID: 37870
		// (get) Token: 0x0601C76D RID: 116589 RVA: 0x009B9EC4 File Offset: 0x009B80C4
		// (set) Token: 0x0601C76E RID: 116590 RVA: 0x009B9F23 File Offset: 0x009B8123
		public string Path
		{
			get
			{
				if (this.m_nodeLevel == 0)
				{
					return "/";
				}
				if (this.m_nodeLevel == 1)
				{
					return "/dsQueryResponse";
				}
				if (this.m_nodeLevel == 2)
				{
					return "/dsQueryResponse/" + this.m_resultRoot;
				}
				return "/dsQueryResponse/" + this.m_resultRoot + "/" + this.m_resultRow;
			}
			set
			{
			}
		}

		// Token: 0x170093EF RID: 37871
		// (get) Token: 0x0601C76F RID: 116591 RVA: 0x009B9F25 File Offset: 0x009B8125
		public override bool HasAttributes
		{
			get
			{
				return this.m_nodeLevel > 2;
			}
		}

		// Token: 0x170093F0 RID: 37872
		// (get) Token: 0x0601C770 RID: 116592 RVA: 0x009B9F33 File Offset: 0x009B8133
		public override bool IsEmptyElement
		{
			get
			{
				return this.m_nodeLevel > 2 && !this.m_flagAttr;
			}
		}

		// Token: 0x170093F1 RID: 37873
		// (get) Token: 0x0601C771 RID: 116593 RVA: 0x009B9F49 File Offset: 0x009B8149
		public override string LocalName
		{
			get
			{
				return ListItemNavigator.m_nameTable.Add(this.Name);
			}
		}

		// Token: 0x170093F2 RID: 37874
		// (get) Token: 0x0601C772 RID: 116594 RVA: 0x009B9F5C File Offset: 0x009B815C
		public override string Name
		{
			get
			{
				if (this.m_nodeLevel == 0)
				{
					return "";
				}
				if (this.m_nodeLevel == 1)
				{
					return ListItemNavigator.m_nameTable.Add("dsQueryResponse");
				}
				if (this.m_nodeLevel == 2)
				{
					return ListItemNavigator.m_nameTable.Add(this.m_resultRoot);
				}
				if (this.m_flagAttr)
				{
					return ListItemNavigator.m_nameTable.Add(this.m_schemaCollection[this.m_attrIndex]);
				}
				return ListItemNavigator.m_nameTable.Add(this.m_resultRow);
			}
		}

		// Token: 0x0601C773 RID: 116595 RVA: 0x009B9FDA File Offset: 0x009B81DA
		public bool isRoot()
		{
			return this.m_nodeLevel == 0;
		}

		// Token: 0x170093F3 RID: 37875
		// (get) Token: 0x0601C774 RID: 116596 RVA: 0x009B9FE7 File Offset: 0x009B81E7
		public override string NamespaceURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170093F4 RID: 37876
		// (get) Token: 0x0601C775 RID: 116597 RVA: 0x009B9FEE File Offset: 0x009B81EE
		public override XmlNameTable NameTable
		{
			get
			{
				return ListItemNavigator.m_nameTable;
			}
		}

		// Token: 0x170093F5 RID: 37877
		// (get) Token: 0x0601C776 RID: 116598 RVA: 0x009B9FF5 File Offset: 0x009B81F5
		public override XPathNodeType NodeType
		{
			get
			{
				if (this.m_flagAttr)
				{
					return XPathNodeType.Attribute;
				}
				if (this.isRoot())
				{
					return XPathNodeType.Root;
				}
				return XPathNodeType.Element;
			}
		}

		// Token: 0x170093F6 RID: 37878
		// (get) Token: 0x0601C777 RID: 116599 RVA: 0x009BA00C File Offset: 0x009B820C
		public override string Prefix
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170093F7 RID: 37879
		// (get) Token: 0x0601C778 RID: 116600 RVA: 0x009BA014 File Offset: 0x009B8214
		public override string Value
		{
			get
			{
				if (!this.m_flagAttr || this.m_listItems[this.m_attrIndex, this.m_nodeIndex] == null || this.m_listItems[this.m_attrIndex, this.m_nodeIndex] == DBNull.Value)
				{
					return "";
				}
				if (this.m_isLookupArray != null && this.m_isLookupArray[this.m_attrIndex])
				{
					return ListItemNavigator.RemoveSeparator((string)this.m_listItems[this.m_attrIndex, this.m_nodeIndex]);
				}
				return (string)this.m_listItems[this.m_attrIndex, this.m_nodeIndex];
			}
		}

		// Token: 0x170093F8 RID: 37880
		// (get) Token: 0x0601C779 RID: 116601 RVA: 0x009BA0BE File Offset: 0x009B82BE
		public override string XmlLang
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0601C77A RID: 116602 RVA: 0x009BA0C8 File Offset: 0x009B82C8
		public static string RemoveSeparator(string szval)
		{
			int num = szval.IndexOf(";#");
			if (num == -1)
			{
				return szval;
			}
			szval = szval.Remove(0, num + 2);
			return szval;
		}

		// Token: 0x0601C77B RID: 116603 RVA: 0x009BA0F4 File Offset: 0x009B82F4
		public override string GetAttribute(string localName, string namespaceURI)
		{
			if (this.m_flagAttr || this.m_nodeLevel <= 2)
			{
				return string.Empty;
			}
			int num = Array.IndexOf<string>(this.m_schemaCollection, localName);
			if (num == -1)
			{
				return string.Empty;
			}
			if (this.m_listItems[num, this.m_nodeIndex] == null || this.m_listItems[num, this.m_nodeIndex] == DBNull.Value)
			{
				return "";
			}
			if (this.m_isLookupArray != null && this.m_isLookupArray[num])
			{
				return ListItemNavigator.RemoveSeparator((string)this.m_listItems[num, this.m_nodeIndex]);
			}
			return (string)this.m_listItems[num, this.m_nodeIndex];
		}

		// Token: 0x0601C77C RID: 116604 RVA: 0x009BA1A8 File Offset: 0x009B83A8
		public override string GetNamespace(string name)
		{
			return string.Empty;
		}

		// Token: 0x0601C77D RID: 116605 RVA: 0x009BA1AF File Offset: 0x009B83AF
		public override bool IsDescendant(XPathNavigator nav)
		{
			return nav.GetType() == base.GetType() && ((ListItemNavigator)nav).Path.StartsWith(this.Path);
		}

		// Token: 0x0601C77E RID: 116606 RVA: 0x009BA1E0 File Offset: 0x009B83E0
		public override bool IsSamePosition(XPathNavigator other)
		{
			return other.GetType() == base.GetType() && ((ListItemNavigator)other).Path.Equals(this.Path) && ((ListItemNavigator)other).m_nodeIndex == this.m_nodeIndex && ((ListItemNavigator)other).m_flagAttr == this.m_flagAttr && (!this.m_flagAttr || ((ListItemNavigator)other).m_attrIndex == this.m_attrIndex);
		}

		// Token: 0x0601C77F RID: 116607 RVA: 0x009BA25C File Offset: 0x009B845C
		public override bool MoveTo(XPathNavigator other)
		{
			if (other.GetType() == base.GetType())
			{
				this.m_nodeLevel = ((ListItemNavigator)other).m_nodeLevel;
				this.m_attrIndex = ((ListItemNavigator)other).m_attrIndex;
				this.m_listItems = ((ListItemNavigator)other).m_listItems;
				this.m_nodeIndex = ((ListItemNavigator)other).m_nodeIndex;
				this.m_schemaCollection = ((ListItemNavigator)other).m_schemaCollection;
				this.m_flagAttr = ((ListItemNavigator)other).m_flagAttr;
				this.m_rowCount = ((ListItemNavigator)other).m_rowCount;
				this.m_resultRow = ((ListItemNavigator)other).m_resultRow;
				this.m_resultRoot = ((ListItemNavigator)other).m_resultRoot;
				return true;
			}
			return false;
		}

		// Token: 0x0601C780 RID: 116608 RVA: 0x009BA31C File Offset: 0x009B851C
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			if (!this.m_flagAttr && this.m_nodeLevel == 3 && this.HasAttributes)
			{
				int num = Array.IndexOf<string>(this.m_schemaCollection, localName);
				if (num != -1 && this.m_listItems[num, this.m_nodeIndex] != null && this.m_listItems[num, this.m_nodeIndex] != DBNull.Value)
				{
					this.m_attrIndex = num;
					this.m_flagAttr = true;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601C781 RID: 116609 RVA: 0x009BA391 File Offset: 0x009B8591
		public override bool MoveToFirstAttribute()
		{
			if (!this.m_flagAttr && this.m_nodeLevel == 3 && this.m_schemaCollection.Length != 0 && this.HasAttributes)
			{
				this.m_attrIndex = 0;
				this.m_flagAttr = true;
				return true;
			}
			return false;
		}

		// Token: 0x0601C782 RID: 116610 RVA: 0x009BA3C8 File Offset: 0x009B85C8
		public override bool MoveToNextAttribute()
		{
			if (!this.m_flagAttr || this.m_nodeLevel != 3 || this.m_schemaCollection.Length - 1 <= this.m_attrIndex)
			{
				return false;
			}
			int attrIndex = this.m_attrIndex;
			this.m_attrIndex++;
			while (this.m_schemaCollection.Length - 1 >= this.m_attrIndex && (this.m_listItems[this.m_attrIndex, this.m_nodeIndex] == null || this.m_listItems[this.m_attrIndex, this.m_nodeIndex] == DBNull.Value))
			{
				this.m_attrIndex++;
			}
			if (this.m_attrIndex == this.m_schemaCollection.Length)
			{
				this.m_attrIndex = attrIndex;
				return false;
			}
			return true;
		}

		// Token: 0x0601C783 RID: 116611 RVA: 0x009BA48C File Offset: 0x009B868C
		public override bool MoveToFirstChild()
		{
			if (!this.m_flagAttr && this.m_nodeLevel < 3)
			{
				try
				{
					this.m_nodeIndex = 0;
					this.m_nodeLevel++;
					return true;
				}
				catch (Exception)
				{
					return false;
				}
				return false;
			}
			return false;
		}

		// Token: 0x0601C784 RID: 116612 RVA: 0x009BA4DC File Offset: 0x009B86DC
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x0601C785 RID: 116613 RVA: 0x009BA4DF File Offset: 0x009B86DF
		public override bool MoveToId(string id)
		{
			return false;
		}

		// Token: 0x0601C786 RID: 116614 RVA: 0x009BA4E2 File Offset: 0x009B86E2
		public override bool MoveToNamespace(string name)
		{
			return false;
		}

		// Token: 0x0601C787 RID: 116615 RVA: 0x009BA4E5 File Offset: 0x009B86E5
		public override bool MoveToNext()
		{
			if (!this.m_flagAttr && this.m_nodeLevel == 3)
			{
				this.m_nodeIndex++;
				if (this.m_nodeIndex < this.m_rowCount)
				{
					return true;
				}
				this.m_nodeIndex = this.m_rowCount - 1;
			}
			return false;
		}

		// Token: 0x0601C788 RID: 116616 RVA: 0x009BA525 File Offset: 0x009B8725
		public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x0601C789 RID: 116617 RVA: 0x009BA528 File Offset: 0x009B8728
		public override bool MoveToParent()
		{
			if (this.m_flagAttr)
			{
				this.m_flagAttr = false;
				return true;
			}
			if (this.m_nodeLevel > 0)
			{
				this.m_nodeIndex = 0;
				this.m_nodeLevel--;
				return true;
			}
			return false;
		}

		// Token: 0x0601C78A RID: 116618 RVA: 0x009BA55C File Offset: 0x009B875C
		public override bool MoveToPrevious()
		{
			if (this.m_flagAttr || this.m_nodeLevel != 3)
			{
				return false;
			}
			this.m_nodeIndex--;
			if (this.m_nodeIndex < 0)
			{
				this.m_nodeIndex = 0;
				return false;
			}
			return true;
		}

		// Token: 0x0601C78B RID: 116619 RVA: 0x009BA592 File Offset: 0x009B8792
		public override bool MoveToFirst()
		{
			if (!this.m_flagAttr)
			{
				this.m_nodeIndex = 0;
				return true;
			}
			return false;
		}

		// Token: 0x0601C78C RID: 116620 RVA: 0x009BA5A6 File Offset: 0x009B87A6
		public override void MoveToRoot()
		{
			this.m_flagAttr = false;
			this.m_nodeLevel = 0;
			this.m_nodeIndex = 0;
			this.m_attrIndex = 0;
		}

		// Token: 0x04017AC1 RID: 96961
		internal bool m_flagAttr;

		// Token: 0x04017AC2 RID: 96962
		internal int m_nodeLevel;

		// Token: 0x04017AC3 RID: 96963
		internal int m_nodeIndex;

		// Token: 0x04017AC4 RID: 96964
		internal int m_attrIndex;

		// Token: 0x04017AC5 RID: 96965
		internal string m_resultRoot = string.Empty;

		// Token: 0x04017AC6 RID: 96966
		internal string m_resultRow = string.Empty;

		// Token: 0x04017AC7 RID: 96967
		internal object[,] m_listItems;

		// Token: 0x04017AC8 RID: 96968
		internal string[] m_schemaCollection;

		// Token: 0x04017AC9 RID: 96969
		internal bool[] m_isLookupArray;

		// Token: 0x04017ACA RID: 96970
		internal int m_rowCount;

		// Token: 0x04017ACB RID: 96971
		private static NameTable m_nameTable;
	}
}
