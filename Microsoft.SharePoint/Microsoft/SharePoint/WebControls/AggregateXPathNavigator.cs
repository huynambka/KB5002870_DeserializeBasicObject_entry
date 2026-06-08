using System;
using System.Collections;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D0F RID: 11535
	internal class AggregateXPathNavigator : XPathNavigator
	{
		// Token: 0x0601BE6F RID: 114287 RVA: 0x0097A964 File Offset: 0x00978B64
		public AggregateXPathNavigator()
		{
			this._navigatorList = new ArrayList();
			AggregateXPathNavigator._nameTable = new NameTable();
		}

		// Token: 0x0601BE70 RID: 114288 RVA: 0x0097A98C File Offset: 0x00978B8C
		public void AddNavigator(XPathNavigator navigator)
		{
			if (navigator != null)
			{
				this._navigatorList.Add(navigator);
			}
		}

		// Token: 0x0601BE71 RID: 114289 RVA: 0x0097A9A0 File Offset: 0x00978BA0
		public AggregateXPathNavigator(AggregateXPathNavigator nav)
		{
			this._flagAttr = nav._flagAttr;
			this._atAggNamespace = nav._atAggNamespace;
			this._hasSeparateRoot = nav._hasSeparateRoot;
			this._atSeparateRoot = nav._atSeparateRoot;
			this._nodeLevel = nav._nodeLevel;
			this._nodeIndex = nav._nodeIndex;
			this._attrName = nav._attrName;
			this._curNavigator = ((nav._curNavigator == null) ? null : nav._curNavigator.Clone());
			this._schemaCollection = nav._schemaCollection;
			this._navigatorList = nav._navigatorList;
		}

		// Token: 0x0601BE72 RID: 114290 RVA: 0x0097AA46 File Offset: 0x00978C46
		public override XPathNavigator Clone()
		{
			return new AggregateXPathNavigator(this);
		}

		// Token: 0x0601BE73 RID: 114291 RVA: 0x0097AA50 File Offset: 0x00978C50
		private string GetSeparateRootName(string sourceName)
		{
			int num = sourceName.LastIndexOf('.');
			if (num > 0)
			{
				return sourceName.Substring(0, num);
			}
			return sourceName;
		}

		// Token: 0x0601BE74 RID: 114292 RVA: 0x0097AA74 File Offset: 0x00978C74
		public AggregateXPathNavigator(string attrName, string[] schemaCollection, bool hasSeparateRoot)
		{
			this._attrName = attrName;
			this._hasSeparateRoot = hasSeparateRoot;
			this._schemaCollection = schemaCollection;
			this._navigatorList = new ArrayList();
			AggregateXPathNavigator._nameTable = new NameTable();
		}

		// Token: 0x17009181 RID: 37249
		// (get) Token: 0x0601BE75 RID: 114293 RVA: 0x0097AAB1 File Offset: 0x00978CB1
		public override string BaseURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17009182 RID: 37250
		// (get) Token: 0x0601BE76 RID: 114294 RVA: 0x0097AAB8 File Offset: 0x00978CB8
		public override bool HasChildren
		{
			get
			{
				return this._curNavigator == null || this._curNavigator.HasChildren;
			}
		}

		// Token: 0x0601BE77 RID: 114295 RVA: 0x0097AAD0 File Offset: 0x00978CD0
		private bool PositionHasAggSourceAttribute(XPathNavigator navigator)
		{
			if (navigator == null)
			{
				return false;
			}
			XPathNavigator xpathNavigator = navigator.Clone();
			if (this._atSeparateRoot)
			{
				return true;
			}
			if (!this._hasSeparateRoot && xpathNavigator.NodeType == XPathNodeType.Element && xpathNavigator.LocalName != "dsQueryResponse" && xpathNavigator.MoveToParent())
			{
				if (xpathNavigator.LocalName == "dsQueryResponse")
				{
					if (xpathNavigator.MoveToParent() && xpathNavigator.NodeType == XPathNodeType.Root)
					{
						return true;
					}
				}
				else if (xpathNavigator.NodeType == XPathNodeType.Root)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601BE78 RID: 114296 RVA: 0x0097AB4D File Offset: 0x00978D4D
		private bool PositionToRealContent(XPathNavigator navigator)
		{
			if (navigator != null && navigator.NodeType == XPathNodeType.Root && navigator.MoveToFirstChild())
			{
				if (navigator.LocalName == "dsQueryResponse")
				{
					navigator.MoveToFirstChild();
				}
				return true;
			}
			return false;
		}

		// Token: 0x17009183 RID: 37251
		// (get) Token: 0x0601BE79 RID: 114297 RVA: 0x0097AB7E File Offset: 0x00978D7E
		public override bool HasAttributes
		{
			get
			{
				return this._curNavigator != null && (this._curNavigator.HasAttributes || this.PositionHasAggSourceAttribute(this._curNavigator));
			}
		}

		// Token: 0x17009184 RID: 37252
		// (get) Token: 0x0601BE7A RID: 114298 RVA: 0x0097ABAA File Offset: 0x00978DAA
		public override bool IsEmptyElement
		{
			get
			{
				return this._curNavigator != null && this._curNavigator.HasAttributes;
			}
		}

		// Token: 0x17009185 RID: 37253
		// (get) Token: 0x0601BE7B RID: 114299 RVA: 0x0097ABC4 File Offset: 0x00978DC4
		public override string LocalName
		{
			get
			{
				string text = AggregateXPathNavigator._nameTable.Add(this.Name);
				if (this._atAggNamespace)
				{
					text = AggregateXPathNavigator._nameTable.Add(AggregateXPathNavigator.aggPrefix);
				}
				else if (this._curNavigator != null && !this._flagAttr)
				{
					text = AggregateXPathNavigator._nameTable.Add(this._curNavigator.LocalName);
				}
				return text;
			}
		}

		// Token: 0x17009186 RID: 37254
		// (get) Token: 0x0601BE7C RID: 114300 RVA: 0x0097AC24 File Offset: 0x00978E24
		public override string Name
		{
			get
			{
				if (this._curNavigator != null)
				{
					if (this._flagAttr)
					{
						return AggregateXPathNavigator._nameTable.Add(this._attrName);
					}
					return AggregateXPathNavigator._nameTable.Add(this._curNavigator.Name);
				}
				else
				{
					if (this._nodeLevel == 0)
					{
						return "";
					}
					if (this._nodeLevel != 1)
					{
						return "";
					}
					if (this._atSeparateRoot && this._nodeIndex < this._schemaCollection.Length)
					{
						return AggregateXPathNavigator._nameTable.Add(this.GetSeparateRootName(this._schemaCollection[this._nodeIndex]));
					}
					return AggregateXPathNavigator._nameTable.Add("dsQueryResponse");
				}
			}
		}

		// Token: 0x0601BE7D RID: 114301 RVA: 0x0097ACCA File Offset: 0x00978ECA
		public bool isRoot()
		{
			return this._curNavigator == null && this._nodeLevel == 0;
		}

		// Token: 0x17009187 RID: 37255
		// (get) Token: 0x0601BE7E RID: 114302 RVA: 0x0097ACE1 File Offset: 0x00978EE1
		public override string NamespaceURI
		{
			get
			{
				if (this._flagAttr)
				{
					return AggregateXPathNavigator.aggNamespaceURI;
				}
				if (this._atAggNamespace)
				{
					return AggregateXPathNavigator.aggNamespaceURI;
				}
				if (this._curNavigator != null)
				{
					return this._curNavigator.NamespaceURI;
				}
				return string.Empty;
			}
		}

		// Token: 0x17009188 RID: 37256
		// (get) Token: 0x0601BE7F RID: 114303 RVA: 0x0097AD18 File Offset: 0x00978F18
		public override XmlNameTable NameTable
		{
			get
			{
				return AggregateXPathNavigator._nameTable;
			}
		}

		// Token: 0x17009189 RID: 37257
		// (get) Token: 0x0601BE80 RID: 114304 RVA: 0x0097AD1F File Offset: 0x00978F1F
		public override XPathNodeType NodeType
		{
			get
			{
				if (this._flagAttr)
				{
					return XPathNodeType.Attribute;
				}
				if (this._atAggNamespace)
				{
					return XPathNodeType.Namespace;
				}
				if (this._atSeparateRoot)
				{
					return XPathNodeType.Element;
				}
				if (this._curNavigator != null)
				{
					return this._curNavigator.NodeType;
				}
				if (this.isRoot())
				{
					return XPathNodeType.Root;
				}
				return XPathNodeType.Element;
			}
		}

		// Token: 0x1700918A RID: 37258
		// (get) Token: 0x0601BE81 RID: 114305 RVA: 0x0097AD5E File Offset: 0x00978F5E
		public override string Prefix
		{
			get
			{
				if (this._flagAttr)
				{
					return AggregateXPathNavigator.aggPrefix;
				}
				if (this._curNavigator != null)
				{
					return this._curNavigator.Prefix;
				}
				return string.Empty;
			}
		}

		// Token: 0x1700918B RID: 37259
		// (get) Token: 0x0601BE82 RID: 114306 RVA: 0x0097AD88 File Offset: 0x00978F88
		public override string Value
		{
			get
			{
				if (this._curNavigator != null)
				{
					if (this._flagAttr && this._nodeIndex < this._schemaCollection.Length)
					{
						return this._schemaCollection[this._nodeIndex];
					}
					if (this._atAggNamespace)
					{
						return AggregateXPathNavigator.aggNamespaceURI;
					}
					if (this._atSeparateRoot)
					{
						return string.Empty;
					}
					return this._curNavigator.Value;
				}
				else
				{
					if (this._atAggNamespace)
					{
						return AggregateXPathNavigator.aggNamespaceURI;
					}
					return string.Empty;
				}
			}
		}

		// Token: 0x1700918C RID: 37260
		// (get) Token: 0x0601BE83 RID: 114307 RVA: 0x0097ADFE File Offset: 0x00978FFE
		public override string XmlLang
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0601BE84 RID: 114308 RVA: 0x0097AE08 File Offset: 0x00979008
		public override string GetAttribute(string localName, string namespaceURI)
		{
			if (this._curNavigator == null)
			{
				return string.Empty;
			}
			if (this._flagAttr && localName == this._attrName)
			{
				return this._schemaCollection[this._nodeIndex];
			}
			if (this._atSeparateRoot)
			{
				return "";
			}
			return this._curNavigator.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x0601BE85 RID: 114309 RVA: 0x0097AE62 File Offset: 0x00979062
		public override string GetNamespace(string name)
		{
			if (this._flagAttr && name == AggregateXPathNavigator.aggPrefix)
			{
				return AggregateXPathNavigator.aggNamespaceURI;
			}
			if (this._curNavigator != null)
			{
				return this._curNavigator.GetNamespace(name);
			}
			return string.Empty;
		}

		// Token: 0x0601BE86 RID: 114310 RVA: 0x0097AE9C File Offset: 0x0097909C
		public override bool IsDescendant(XPathNavigator nav)
		{
			if (nav.GetType() == base.GetType())
			{
				AggregateXPathNavigator aggregateXPathNavigator = nav as AggregateXPathNavigator;
				if (aggregateXPathNavigator == null)
				{
					return false;
				}
				if (this._curNavigator != null)
				{
					return aggregateXPathNavigator._curNavigator != null && (!this._flagAttr || aggregateXPathNavigator._flagAttr || aggregateXPathNavigator.NodeType != XPathNodeType.Element) && this._curNavigator.IsDescendant(aggregateXPathNavigator._curNavigator);
				}
				if (this._nodeLevel < aggregateXPathNavigator._nodeLevel)
				{
					return true;
				}
				if (this._atSeparateRoot)
				{
					XPathNavigator xpathNavigator = this._curNavigator.Clone();
					xpathNavigator.MoveToParent();
					if (xpathNavigator.NodeType == XPathNodeType.Root)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0601BE87 RID: 114311 RVA: 0x0097AF40 File Offset: 0x00979140
		public override bool IsSamePosition(XPathNavigator other)
		{
			if (other.GetType() == base.GetType())
			{
				AggregateXPathNavigator aggregateXPathNavigator = other as AggregateXPathNavigator;
				if (aggregateXPathNavigator == null)
				{
					return false;
				}
				if (this._curNavigator != null)
				{
					if (this._flagAttr != aggregateXPathNavigator._flagAttr)
					{
						return false;
					}
					if (this._atAggNamespace != aggregateXPathNavigator._atAggNamespace)
					{
						return false;
					}
					if (this._flagAttr)
					{
						if (this.NodeType == XPathNodeType.Attribute)
						{
							this.MoveToParent();
						}
						if (aggregateXPathNavigator.NodeType == XPathNodeType.Attribute)
						{
							aggregateXPathNavigator.MoveToParent();
						}
					}
					return this._curNavigator.IsSamePosition(aggregateXPathNavigator._curNavigator);
				}
				else
				{
					if (this._atSeparateRoot != aggregateXPathNavigator._atSeparateRoot)
					{
						return false;
					}
					if (aggregateXPathNavigator._curNavigator == null && aggregateXPathNavigator._nodeLevel == this._nodeLevel && aggregateXPathNavigator._nodeIndex == this._nodeIndex)
					{
						if (this._atSeparateRoot == aggregateXPathNavigator._atSeparateRoot && this._atSeparateRoot && this._flagAttr == aggregateXPathNavigator._flagAttr)
						{
							return true;
						}
						if (this._atSeparateRoot == aggregateXPathNavigator._atSeparateRoot && !this._atSeparateRoot)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0601BE88 RID: 114312 RVA: 0x0097B044 File Offset: 0x00979244
		public override bool MoveTo(XPathNavigator other)
		{
			if (other.GetType() == base.GetType())
			{
				this._flagAttr = ((AggregateXPathNavigator)other)._flagAttr;
				this._atAggNamespace = ((AggregateXPathNavigator)other)._atAggNamespace;
				this._hasSeparateRoot = ((AggregateXPathNavigator)other)._hasSeparateRoot;
				this._atSeparateRoot = ((AggregateXPathNavigator)other)._atSeparateRoot;
				this._nodeLevel = ((AggregateXPathNavigator)other)._nodeLevel;
				this._nodeIndex = ((AggregateXPathNavigator)other)._nodeIndex;
				this._attrName = ((AggregateXPathNavigator)other)._attrName;
				this._schemaCollection = ((AggregateXPathNavigator)other)._schemaCollection;
				this._curNavigator = ((((AggregateXPathNavigator)other)._curNavigator == null) ? null : ((AggregateXPathNavigator)other)._curNavigator.Clone());
				this._navigatorList = ((AggregateXPathNavigator)other)._navigatorList;
				return true;
			}
			return false;
		}

		// Token: 0x0601BE89 RID: 114313 RVA: 0x0097B12C File Offset: 0x0097932C
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			if (this._curNavigator == null)
			{
				return false;
			}
			if (this.PositionHasAggSourceAttribute(this._curNavigator) && localName == this._attrName)
			{
				this._curNavigator.MoveToFirstAttribute();
				this._flagAttr = true;
				this._atAggNamespace = false;
				return true;
			}
			return this._curNavigator.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x0601BE8A RID: 114314 RVA: 0x0097B188 File Offset: 0x00979388
		public override bool MoveToFirstAttribute()
		{
			if (this._curNavigator == null)
			{
				return false;
			}
			if (this.PositionHasAggSourceAttribute(this._curNavigator))
			{
				this._flagAttr = true;
				this._atAggNamespace = false;
				this._curNavigator.MoveToFirstAttribute();
				return true;
			}
			return this._curNavigator.MoveToFirstAttribute();
		}

		// Token: 0x0601BE8B RID: 114315 RVA: 0x0097B1D4 File Offset: 0x009793D4
		public override bool MoveToNextAttribute()
		{
			if (this._curNavigator == null)
			{
				return false;
			}
			if (!this._flagAttr)
			{
				return this._curNavigator.MoveToNextAttribute();
			}
			if (this._curNavigator.NodeType == XPathNodeType.Element)
			{
				return false;
			}
			if (!(this._curNavigator.Name == this._attrName))
			{
				this._flagAttr = false;
				this._atAggNamespace = false;
				return true;
			}
			if (this._curNavigator.MoveToNextAttribute())
			{
				this._flagAttr = false;
				this._atAggNamespace = false;
				return true;
			}
			return false;
		}

		// Token: 0x0601BE8C RID: 114316 RVA: 0x0097B258 File Offset: 0x00979458
		public override bool MoveToFirstChild()
		{
			if (this._atAggNamespace)
			{
				return false;
			}
			if (this._curNavigator != null)
			{
				return !this._flagAttr && !this._atAggNamespace && this._curNavigator.MoveToFirstChild();
			}
			if (this._nodeLevel < 1)
			{
				try
				{
					this._nodeIndex = 0;
					this._nodeLevel++;
					return true;
				}
				catch (Exception)
				{
					return false;
				}
			}
			if (this._nodeLevel == 1)
			{
				try
				{
					if (this._hasSeparateRoot && !this._atSeparateRoot && this._nodeIndex >= 0 && this._nodeIndex < this._schemaCollection.Length)
					{
						this._atSeparateRoot = true;
						return true;
					}
					this._curNavigator = ((XPathNavigator)this._navigatorList[this._nodeIndex]).Clone();
					if (this.PositionToRealContent(this._curNavigator))
					{
						if (this._atSeparateRoot)
						{
							this._atSeparateRoot = false;
						}
						return true;
					}
					this._curNavigator = null;
					return false;
				}
				catch (Exception)
				{
					return false;
				}
			}
			return false;
		}

		// Token: 0x0601BE8D RID: 114317 RVA: 0x0097B378 File Offset: 0x00979578
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			if (this._curNavigator == null)
			{
				return false;
			}
			if (this.PositionHasAggSourceAttribute(this._curNavigator) && !this._atAggNamespace)
			{
				this._atAggNamespace = true;
				return true;
			}
			return this._curNavigator.MoveToFirstNamespace(namespaceScope);
		}

		// Token: 0x0601BE8E RID: 114318 RVA: 0x0097B3AF File Offset: 0x009795AF
		public override bool MoveToId(string id)
		{
			return this._curNavigator != null && this._curNavigator.MoveToId(id);
		}

		// Token: 0x0601BE8F RID: 114319 RVA: 0x0097B3C7 File Offset: 0x009795C7
		public override bool MoveToNamespace(string name)
		{
			if (this._curNavigator == null)
			{
				return false;
			}
			if (this.PositionHasAggSourceAttribute(this._curNavigator) && name == AggregateXPathNavigator.aggPrefix)
			{
				this._atAggNamespace = true;
				return true;
			}
			return this._curNavigator.MoveToNamespace(name);
		}

		// Token: 0x0601BE90 RID: 114320 RVA: 0x0097B404 File Offset: 0x00979604
		public override bool MoveToNext()
		{
			if (this._curNavigator != null)
			{
				if (this._flagAttr)
				{
					return false;
				}
				if (this._atAggNamespace)
				{
					return false;
				}
				if (this._curNavigator.MoveToNext())
				{
					return true;
				}
				if (this.PositionHasAggSourceAttribute(this._curNavigator) && this._nodeIndex < this._navigatorList.Count - 1 && !this._hasSeparateRoot)
				{
					this._nodeIndex++;
					XPathNavigator xpathNavigator = ((XPathNavigator)this._navigatorList[this._nodeIndex]).Clone();
					if (this.PositionToRealContent(xpathNavigator))
					{
						this._curNavigator = xpathNavigator;
						return true;
					}
					this._nodeIndex--;
					return false;
				}
			}
			else if (this._atSeparateRoot && this._nodeIndex < this._navigatorList.Count - 1)
			{
				this._nodeIndex++;
				return true;
			}
			return false;
		}

		// Token: 0x0601BE91 RID: 114321 RVA: 0x0097B4EC File Offset: 0x009796EC
		public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
		{
			if (this._curNavigator == null)
			{
				return false;
			}
			if (this.PositionHasAggSourceAttribute(this._curNavigator) && this._atAggNamespace)
			{
				object underlyingObject = this._curNavigator.UnderlyingObject;
				bool flag = this._curNavigator.MoveToFirstNamespace(namespaceScope);
				if (flag)
				{
					this._atAggNamespace = false;
				}
				return flag;
			}
			return this._curNavigator.MoveToNextNamespace(namespaceScope);
		}

		// Token: 0x0601BE92 RID: 114322 RVA: 0x0097B54C File Offset: 0x0097974C
		public override bool MoveToParent()
		{
			if (this._curNavigator != null)
			{
				if (this._flagAttr)
				{
					this._flagAttr = false;
					this._atAggNamespace = false;
					if (this._curNavigator.NodeType == XPathNodeType.Attribute)
					{
						this._curNavigator.MoveToParent();
					}
					return true;
				}
				if (this._atAggNamespace)
				{
					this._flagAttr = false;
					this._atAggNamespace = false;
					if (this._curNavigator.NodeType == XPathNodeType.Namespace)
					{
						this._curNavigator.MoveToParent();
					}
					return true;
				}
				if (this._atSeparateRoot)
				{
					this.MoveToRoot();
					return true;
				}
				if (this.PositionHasAggSourceAttribute(this._curNavigator))
				{
					if (this._hasSeparateRoot && !this._atSeparateRoot)
					{
						this._atSeparateRoot = true;
					}
					this._curNavigator = null;
					this._nodeLevel = 1;
					this._flagAttr = false;
					this._atAggNamespace = false;
				}
				else
				{
					if (!this._curNavigator.MoveToParent())
					{
						this.MoveToRoot();
						return false;
					}
					if (this._curNavigator.NodeType == XPathNodeType.Root)
					{
						if (this._hasSeparateRoot)
						{
							this._atSeparateRoot = true;
							this._curNavigator = null;
							this._nodeLevel = 1;
							this._flagAttr = false;
							this._atAggNamespace = false;
						}
						else
						{
							this.MoveToRoot();
						}
					}
				}
				if (this._hasSeparateRoot && this._curNavigator != null && this._curNavigator.NodeType == XPathNodeType.Element && this._curNavigator.LocalName == "dsQueryResponse")
				{
					XPathNavigator xpathNavigator = this._curNavigator.Clone();
					xpathNavigator.MoveToParent();
					if (xpathNavigator.NodeType == XPathNodeType.Root)
					{
						this._atSeparateRoot = true;
						this._curNavigator = null;
						return true;
					}
				}
				return true;
			}
			else
			{
				if (this._atAggNamespace)
				{
					this._atAggNamespace = false;
					return true;
				}
				if (this._hasSeparateRoot && this._atSeparateRoot)
				{
					this._nodeIndex = 0;
					this._atSeparateRoot = false;
					return true;
				}
				if (this._nodeLevel > 0)
				{
					this._nodeIndex = 0;
					this._nodeLevel--;
					return true;
				}
				return false;
			}
		}

		// Token: 0x0601BE93 RID: 114323 RVA: 0x0097B724 File Offset: 0x00979924
		public override bool MoveToPrevious()
		{
			if (this._curNavigator != null)
			{
				if (this._flagAttr)
				{
					return false;
				}
				if (this._atAggNamespace)
				{
					return false;
				}
				if (this._curNavigator.MoveToPrevious())
				{
					return true;
				}
				if (this._nodeIndex > 0)
				{
					this._nodeIndex--;
					XPathNavigator xpathNavigator = ((XPathNavigator)this._navigatorList[this._nodeIndex]).Clone();
					if (this.PositionToRealContent(xpathNavigator))
					{
						this._curNavigator = xpathNavigator;
						return true;
					}
					this._nodeIndex++;
					return false;
				}
			}
			if (this._atSeparateRoot && this._nodeIndex > 0)
			{
				this._nodeIndex--;
				return true;
			}
			return false;
		}

		// Token: 0x0601BE94 RID: 114324 RVA: 0x0097B7D4 File Offset: 0x009799D4
		public override bool MoveToFirst()
		{
			if (this._atAggNamespace)
			{
				return false;
			}
			if (this._atSeparateRoot)
			{
				this._nodeIndex = 0;
				return true;
			}
			if (this._curNavigator != null)
			{
				return !this._flagAttr && this._curNavigator.MoveToFirst();
			}
			if (this._nodeLevel == 1)
			{
				this._nodeIndex = 0;
				return true;
			}
			return false;
		}

		// Token: 0x0601BE95 RID: 114325 RVA: 0x0097B82D File Offset: 0x00979A2D
		public override void MoveToRoot()
		{
			this._atSeparateRoot = false;
			this._flagAttr = false;
			this._atAggNamespace = false;
			this._nodeLevel = 0;
			this._nodeIndex = 0;
			this._curNavigator = null;
		}

		// Token: 0x0401757A RID: 95610
		internal bool _flagAttr;

		// Token: 0x0401757B RID: 95611
		internal bool _atAggNamespace;

		// Token: 0x0401757C RID: 95612
		internal int _nodeLevel;

		// Token: 0x0401757D RID: 95613
		internal int _nodeIndex;

		// Token: 0x0401757E RID: 95614
		internal ArrayList _navigatorList;

		// Token: 0x0401757F RID: 95615
		internal XPathNavigator _curNavigator;

		// Token: 0x04017580 RID: 95616
		internal string _attrName = string.Empty;

		// Token: 0x04017581 RID: 95617
		internal bool _hasSeparateRoot;

		// Token: 0x04017582 RID: 95618
		internal bool _atSeparateRoot;

		// Token: 0x04017583 RID: 95619
		internal string[] _schemaCollection;

		// Token: 0x04017584 RID: 95620
		private static NameTable _nameTable;

		// Token: 0x04017585 RID: 95621
		private static string aggNamespaceURI = "http://schemas.microsoft.com/sharepoint/aggregatesource";

		// Token: 0x04017586 RID: 95622
		private static string aggPrefix = "agg";
	}
}
