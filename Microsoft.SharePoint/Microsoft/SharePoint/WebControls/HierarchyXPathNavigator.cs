using System;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D10 RID: 11536
	internal class HierarchyXPathNavigator : XPathNavigator
	{
		// Token: 0x0601BE97 RID: 114327 RVA: 0x0097B86F File Offset: 0x00979A6F
		public HierarchyXPathNavigator(XPathNavigator navigator)
		{
			this._navigator = navigator;
			HierarchyXPathNavigator._nameTable = new NameTable();
			HierarchyXPathNavigator._nameTable.Add("dsQueryResponse");
			HierarchyXPathNavigator._nameTable.Add(SingleDataSource.GenericResultRoot);
		}

		// Token: 0x0601BE98 RID: 114328 RVA: 0x0097B8A8 File Offset: 0x00979AA8
		public HierarchyXPathNavigator(HierarchyXPathNavigator nav)
		{
			this._navigator = nav._navigator.Clone();
		}

		// Token: 0x0601BE99 RID: 114329 RVA: 0x0097B8C1 File Offset: 0x00979AC1
		public override XPathNavigator Clone()
		{
			return new HierarchyXPathNavigator(this);
		}

		// Token: 0x0601BE9A RID: 114330 RVA: 0x0097B8C9 File Offset: 0x00979AC9
		protected bool IsSeparatorField(string fieldName)
		{
			return fieldName.StartsWith(HierarchyXPathNavigator._separatorFieldNamePrefix) || fieldName.StartsWith(HierarchyXPathNavigator._encodedSeparatorPrefix);
		}

		// Token: 0x0601BE9B RID: 114331 RVA: 0x0097B8E8 File Offset: 0x00979AE8
		protected string GetRealFieldName(string fieldName)
		{
			if (fieldName.StartsWith(HierarchyXPathNavigator._separatorFieldNamePrefix))
			{
				return fieldName.Substring(HierarchyXPathNavigator._separatorFieldNamePrefix.Length);
			}
			if (fieldName.StartsWith(HierarchyXPathNavigator._encodedSeparatorPrefix))
			{
				return fieldName.Substring(HierarchyXPathNavigator._encodedSeparatorPrefix.Length);
			}
			return fieldName;
		}

		// Token: 0x1700918D RID: 37261
		// (get) Token: 0x0601BE9C RID: 114332 RVA: 0x0097B927 File Offset: 0x00979B27
		public override string BaseURI
		{
			get
			{
				return this._navigator.BaseURI;
			}
		}

		// Token: 0x1700918E RID: 37262
		// (get) Token: 0x0601BE9D RID: 114333 RVA: 0x0097B934 File Offset: 0x00979B34
		public override bool HasChildren
		{
			get
			{
				if (this._navigator.NodeType == XPathNodeType.Attribute && this.NodeType == XPathNodeType.Element)
				{
					XPathNavigator xpathNavigator = this._navigator.Clone();
					while (xpathNavigator.MoveToNextAttribute())
					{
						if (this.IsSeparatorField(xpathNavigator.Name))
						{
							return true;
						}
					}
					return false;
				}
				if (this._navigator.NodeType == XPathNodeType.Element && this.NodeType == XPathNodeType.Element)
				{
					XPathNavigator xpathNavigator2 = this._navigator.Clone();
					if (xpathNavigator2.MoveToFirstAttribute())
					{
						while (!this.IsSeparatorField(xpathNavigator2.Name))
						{
							if (!xpathNavigator2.MoveToNextAttribute())
							{
								goto IL_0082;
							}
						}
						return true;
					}
				}
				IL_0082:
				return this._navigator.HasChildren;
			}
		}

		// Token: 0x1700918F RID: 37263
		// (get) Token: 0x0601BE9E RID: 114334 RVA: 0x0097B9D0 File Offset: 0x00979BD0
		public override bool HasAttributes
		{
			get
			{
				if (this._navigator.NodeType == XPathNodeType.Attribute && this.NodeType == XPathNodeType.Element)
				{
					XPathNavigator xpathNavigator = this._navigator.Clone();
					return xpathNavigator.MoveToNextAttribute();
				}
				return this._navigator.HasAttributes;
			}
		}

		// Token: 0x17009190 RID: 37264
		// (get) Token: 0x0601BE9F RID: 114335 RVA: 0x0097BA18 File Offset: 0x00979C18
		public override bool IsEmptyElement
		{
			get
			{
				if (this._navigator.NodeType == XPathNodeType.Attribute && this.NodeType == XPathNodeType.Element)
				{
					XPathNavigator xpathNavigator = this._navigator.Clone();
					return xpathNavigator.MoveToNextAttribute();
				}
				return this._navigator.IsEmptyElement;
			}
		}

		// Token: 0x17009191 RID: 37265
		// (get) Token: 0x0601BEA0 RID: 114336 RVA: 0x0097BA60 File Offset: 0x00979C60
		public override string LocalName
		{
			get
			{
				if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
				{
					return HierarchyXPathNavigator._nameTable.Add(this.GetRealFieldName(this._navigator.Name));
				}
				return HierarchyXPathNavigator._nameTable.Add(this._navigator.LocalName);
			}
		}

		// Token: 0x17009192 RID: 37266
		// (get) Token: 0x0601BEA1 RID: 114337 RVA: 0x0097BAC0 File Offset: 0x00979CC0
		public override string Name
		{
			get
			{
				if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
				{
					return HierarchyXPathNavigator._nameTable.Add(this.GetRealFieldName(this._navigator.Name));
				}
				return HierarchyXPathNavigator._nameTable.Add(this._navigator.Name);
			}
		}

		// Token: 0x17009193 RID: 37267
		// (get) Token: 0x0601BEA2 RID: 114338 RVA: 0x0097BB1F File Offset: 0x00979D1F
		public override string NamespaceURI
		{
			get
			{
				return this._navigator.NamespaceURI;
			}
		}

		// Token: 0x17009194 RID: 37268
		// (get) Token: 0x0601BEA3 RID: 114339 RVA: 0x0097BB2C File Offset: 0x00979D2C
		public override XmlNameTable NameTable
		{
			get
			{
				return HierarchyXPathNavigator._nameTable;
			}
		}

		// Token: 0x17009195 RID: 37269
		// (get) Token: 0x0601BEA4 RID: 114340 RVA: 0x0097BB33 File Offset: 0x00979D33
		public override XPathNodeType NodeType
		{
			get
			{
				if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
				{
					return XPathNodeType.Element;
				}
				return this._navigator.NodeType;
			}
		}

		// Token: 0x17009196 RID: 37270
		// (get) Token: 0x0601BEA5 RID: 114341 RVA: 0x0097BB63 File Offset: 0x00979D63
		public override string Prefix
		{
			get
			{
				return this._navigator.Prefix;
			}
		}

		// Token: 0x17009197 RID: 37271
		// (get) Token: 0x0601BEA6 RID: 114342 RVA: 0x0097BB70 File Offset: 0x00979D70
		public override string Value
		{
			get
			{
				if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
				{
					return string.Empty;
				}
				return this._navigator.Value;
			}
		}

		// Token: 0x17009198 RID: 37272
		// (get) Token: 0x0601BEA7 RID: 114343 RVA: 0x0097BBA4 File Offset: 0x00979DA4
		public override string XmlLang
		{
			get
			{
				return this._navigator.XmlLang;
			}
		}

		// Token: 0x0601BEA8 RID: 114344 RVA: 0x0097BBB4 File Offset: 0x00979DB4
		public override string GetAttribute(string localName, string namespaceURI)
		{
			if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
			{
				XPathNavigator xpathNavigator = this._navigator.Clone();
				string text = string.Empty;
				while (xpathNavigator.MoveToNextAttribute() && !this.IsSeparatorField(xpathNavigator.Name))
				{
					if (localName == xpathNavigator.Name)
					{
						text = xpathNavigator.Value;
						break;
					}
				}
				return text;
			}
			return this._navigator.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x0601BEA9 RID: 114345 RVA: 0x0097BC32 File Offset: 0x00979E32
		public override string GetNamespace(string name)
		{
			return this._navigator.GetNamespace(name);
		}

		// Token: 0x0601BEAA RID: 114346 RVA: 0x0097BC40 File Offset: 0x00979E40
		public override bool IsDescendant(XPathNavigator nav)
		{
			if (nav.GetType() == base.GetType())
			{
				HierarchyXPathNavigator hierarchyXPathNavigator = nav as HierarchyXPathNavigator;
				if (hierarchyXPathNavigator == null)
				{
					return false;
				}
				if (this._navigator.IsDescendant(hierarchyXPathNavigator._navigator))
				{
					return true;
				}
				if (this._navigator.NodeType == XPathNodeType.Attribute && hierarchyXPathNavigator.NodeType == XPathNodeType.Attribute)
				{
					XPathNavigator xpathNavigator = this._navigator.Clone();
					if (this.IsSeparatorField(xpathNavigator.Name))
					{
						while (xpathNavigator.MoveToNextAttribute())
						{
							if (xpathNavigator.IsSamePosition(hierarchyXPathNavigator._navigator))
							{
								return true;
							}
						}
					}
				}
				if (this._navigator.NodeType == XPathNodeType.Element && hierarchyXPathNavigator.NodeType == XPathNodeType.Attribute && this._navigator.GetAttribute(hierarchyXPathNavigator.Name, string.Empty) != string.Empty)
				{
					XPathNavigator xpathNavigator2 = this._navigator.Clone();
					while (xpathNavigator2.MoveToNextAttribute())
					{
						if (this.IsSeparatorField(xpathNavigator2.Name))
						{
							XPathNavigator xpathNavigator3 = hierarchyXPathNavigator.Clone();
							if (xpathNavigator3.MoveToParent() && xpathNavigator3.GetAttribute(xpathNavigator2.Name, string.Empty) == xpathNavigator2.Value)
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0601BEAB RID: 114347 RVA: 0x0097BD5C File Offset: 0x00979F5C
		public override bool IsSamePosition(XPathNavigator other)
		{
			if (other.GetType() == base.GetType())
			{
				HierarchyXPathNavigator hierarchyXPathNavigator = other as HierarchyXPathNavigator;
				return hierarchyXPathNavigator != null && this._navigator.IsSamePosition(hierarchyXPathNavigator._navigator);
			}
			return false;
		}

		// Token: 0x0601BEAC RID: 114348 RVA: 0x0097BD9B File Offset: 0x00979F9B
		public override bool MoveTo(XPathNavigator other)
		{
			if (other.GetType() == base.GetType())
			{
				this._navigator.MoveTo(((HierarchyXPathNavigator)other)._navigator);
				return true;
			}
			return false;
		}

		// Token: 0x0601BEAD RID: 114349 RVA: 0x0097BDCC File Offset: 0x00979FCC
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
			{
				XPathNavigator xpathNavigator = this._navigator.Clone();
				while (xpathNavigator.MoveToNextAttribute() && !this.IsSeparatorField(xpathNavigator.Name))
				{
					if (xpathNavigator.Name == localName)
					{
						this._navigator.MoveTo(xpathNavigator);
						return true;
					}
				}
			}
			return this._navigator.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x0601BEAE RID: 114350 RVA: 0x0097BE48 File Offset: 0x0097A048
		public override bool MoveToFirstAttribute()
		{
			if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
			{
				XPathNavigator xpathNavigator = this._navigator.Clone();
				if (xpathNavigator.MoveToNextAttribute() && !this.IsSeparatorField(xpathNavigator.Name))
				{
					this._navigator.MoveTo(xpathNavigator);
					return true;
				}
			}
			else if (this._navigator.NodeType == XPathNodeType.Element)
			{
				XPathNavigator xpathNavigator2 = this._navigator.Clone();
				if (xpathNavigator2.MoveToFirstAttribute())
				{
					if (!this.IsSeparatorField(xpathNavigator2.Name))
					{
						this._navigator.MoveTo(xpathNavigator2);
						return true;
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x0601BEAF RID: 114351 RVA: 0x0097BEEC File Offset: 0x0097A0EC
		public override bool MoveToNextAttribute()
		{
			if (this.NodeType != XPathNodeType.Attribute)
			{
				return false;
			}
			XPathNavigator xpathNavigator = this._navigator.Clone();
			return (!xpathNavigator.MoveToNextAttribute() || !this.IsSeparatorField(xpathNavigator.Name)) && this._navigator.MoveToNextAttribute();
		}

		// Token: 0x0601BEB0 RID: 114352 RVA: 0x0097BF34 File Offset: 0x0097A134
		public override bool MoveToFirstChild()
		{
			if (this._navigator.NodeType == XPathNodeType.Attribute && this.NodeType == XPathNodeType.Element)
			{
				XPathNavigator xpathNavigator = this._navigator.Clone();
				while (xpathNavigator.MoveToNextAttribute())
				{
					if (this.IsSeparatorField(xpathNavigator.Name))
					{
						this._navigator.MoveTo(xpathNavigator);
						return true;
					}
				}
			}
			else if (this._navigator.NodeType == XPathNodeType.Element && this.NodeType == XPathNodeType.Element)
			{
				XPathNavigator xpathNavigator2 = this._navigator.Clone();
				xpathNavigator2.MoveToFirstAttribute();
				while (!this.IsSeparatorField(xpathNavigator2.Name))
				{
					if (!xpathNavigator2.MoveToNextAttribute())
					{
						goto IL_009B;
					}
				}
				this._navigator.MoveTo(xpathNavigator2);
				return true;
			}
			IL_009B:
			return this._navigator.MoveToFirstChild();
		}

		// Token: 0x0601BEB1 RID: 114353 RVA: 0x0097BFE7 File Offset: 0x0097A1E7
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			return this._navigator.MoveToFirstNamespace(namespaceScope);
		}

		// Token: 0x0601BEB2 RID: 114354 RVA: 0x0097BFF5 File Offset: 0x0097A1F5
		public override bool MoveToId(string id)
		{
			return this._navigator.MoveToId(id);
		}

		// Token: 0x0601BEB3 RID: 114355 RVA: 0x0097C003 File Offset: 0x0097A203
		public override bool MoveToNamespace(string name)
		{
			return this._navigator.MoveToNamespace(name);
		}

		// Token: 0x0601BEB4 RID: 114356 RVA: 0x0097C014 File Offset: 0x0097A214
		public override bool MoveToNext()
		{
			if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
			{
				string name = this._navigator.Name;
				string value = this._navigator.Value;
				string text = null;
				string text2 = null;
				XPathNavigator xpathNavigator = this._navigator.Clone();
				while (xpathNavigator.MoveToNextAttribute())
				{
					if (this.IsSeparatorField(xpathNavigator.Name))
					{
						text = xpathNavigator.Name;
						text2 = xpathNavigator.Value;
						IL_0112:
						while (xpathNavigator.MoveToParent() && xpathNavigator.MoveToNext() && xpathNavigator.MoveToFirstAttribute())
						{
							while (xpathNavigator.Name != name)
							{
								xpathNavigator.MoveToNextAttribute();
							}
							if (xpathNavigator.Name == name)
							{
								if (xpathNavigator.Value != value)
								{
									return false;
								}
								if (text == null)
								{
									this._navigator.MoveTo(xpathNavigator);
									return true;
								}
								XPathNavigator xpathNavigator2 = xpathNavigator.Clone();
								while (xpathNavigator2.MoveToNextAttribute())
								{
									if (xpathNavigator2.Name == text)
									{
										if (!(text2 == xpathNavigator2.Value))
										{
											this._navigator.MoveTo(xpathNavigator);
											return true;
										}
										break;
									}
								}
							}
						}
						return false;
					}
				}
				goto IL_0112;
			}
			if (this._navigator.NodeType == XPathNodeType.Element)
			{
				string text3 = null;
				string text4 = null;
				XPathNavigator xpathNavigator3 = this._navigator.Clone();
				if (xpathNavigator3.MoveToFirstAttribute())
				{
					while (!this.IsSeparatorField(xpathNavigator3.Name))
					{
						if (!xpathNavigator3.MoveToNextAttribute())
						{
							goto IL_019B;
						}
					}
					text3 = HierarchyXPathNavigator._separatorFieldNamePrefix + this.GetRealFieldName(xpathNavigator3.Name);
					text4 = xpathNavigator3.Value;
				}
				IL_019B:
				if (text3 != null)
				{
					xpathNavigator3.MoveTo(this._navigator);
					while (xpathNavigator3.MoveToNext())
					{
						this._navigator.MoveTo(xpathNavigator3);
						if (!this._navigator.HasAttributes || this._navigator.GetAttribute(text3, string.Empty) != text4)
						{
							this._navigator.MoveTo(xpathNavigator3);
							return true;
						}
					}
					return false;
				}
			}
			return this._navigator.MoveToNext();
		}

		// Token: 0x0601BEB5 RID: 114357 RVA: 0x0097C22C File Offset: 0x0097A42C
		public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
		{
			return this._navigator.MoveToNextNamespace(namespaceScope);
		}

		// Token: 0x0601BEB6 RID: 114358 RVA: 0x0097C23C File Offset: 0x0097A43C
		public override bool MoveToParent()
		{
			if (this._navigator.NodeType == XPathNodeType.Attribute)
			{
				XPathNavigator xpathNavigator = this._navigator.Clone();
				XPathNavigator xpathNavigator2 = null;
				if (xpathNavigator.MoveToParent() && xpathNavigator.MoveToFirstAttribute())
				{
					do
					{
						if (this.IsSeparatorField(xpathNavigator.Name) && !xpathNavigator.IsSamePosition(this._navigator))
						{
							xpathNavigator2 = xpathNavigator.Clone();
						}
					}
					while (!xpathNavigator.IsSamePosition(this._navigator) && xpathNavigator.MoveToNextAttribute());
					if (xpathNavigator2 != null)
					{
						this._navigator.MoveTo(xpathNavigator2);
						return true;
					}
				}
			}
			return this._navigator.MoveToParent();
		}

		// Token: 0x0601BEB7 RID: 114359 RVA: 0x0097C2CC File Offset: 0x0097A4CC
		public override bool MoveToPrevious()
		{
			if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
			{
				string name = this._navigator.Name;
				string value = this._navigator.Value;
				XPathNavigator xpathNavigator = this._navigator.Clone();
				if (xpathNavigator.MoveToParent() && xpathNavigator.MoveToPrevious() && xpathNavigator.MoveToFirstAttribute())
				{
					while (xpathNavigator.Name != name)
					{
						xpathNavigator.MoveToNextAttribute();
					}
					if (xpathNavigator.Name == name && value == xpathNavigator.Value)
					{
						this._navigator.MoveTo(xpathNavigator);
						return true;
					}
				}
			}
			return this._navigator.MoveToPrevious();
		}

		// Token: 0x0601BEB8 RID: 114360 RVA: 0x0097C388 File Offset: 0x0097A588
		public override bool MoveToFirst()
		{
			if (this._navigator.NodeType == XPathNodeType.Attribute && this.IsSeparatorField(this._navigator.Name))
			{
				string name = this._navigator.Name;
				string value = this._navigator.Value;
				XPathNavigator xpathNavigator = this._navigator.Clone();
				XPathNavigator xpathNavigator2 = xpathNavigator.Clone();
				while (xpathNavigator.MoveToParent() && xpathNavigator.MoveToPrevious() && xpathNavigator.MoveToFirstAttribute())
				{
					while (xpathNavigator.Name != name)
					{
						xpathNavigator.MoveToNextAttribute();
					}
					if (xpathNavigator.Name == name)
					{
						if (!(value == xpathNavigator.Value))
						{
							this._navigator.MoveTo(xpathNavigator2);
							return true;
						}
						xpathNavigator2 = xpathNavigator.Clone();
					}
				}
				return false;
			}
			return this._navigator.MoveToFirst();
		}

		// Token: 0x0601BEB9 RID: 114361 RVA: 0x0097C457 File Offset: 0x0097A657
		public override void MoveToRoot()
		{
			this._navigator.MoveToRoot();
		}

		// Token: 0x04017587 RID: 95623
		internal XPathNavigator _navigator;

		// Token: 0x04017588 RID: 95624
		private static string _separatorFieldNamePrefix = " Separator_";

		// Token: 0x04017589 RID: 95625
		private static string _encodedSeparatorPrefix = "_x0020_Separator_";

		// Token: 0x0401758A RID: 95626
		private static NameTable _nameTable;
	}
}
