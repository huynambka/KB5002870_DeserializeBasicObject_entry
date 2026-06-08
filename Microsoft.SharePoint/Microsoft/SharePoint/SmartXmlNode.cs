using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint
{
	// Token: 0x02002002 RID: 8194
	internal sealed class SmartXmlNode
	{
		// Token: 0x0601435C RID: 82780 RVA: 0x007D175B File Offset: 0x007CF95B
		public SmartXmlNode()
			: this(new XmlDocument())
		{
		}

		// Token: 0x0601435D RID: 82781 RVA: 0x007D1768 File Offset: 0x007CF968
		public SmartXmlNode(XmlDocument document)
			: this(document)
		{
		}

		// Token: 0x0601435E RID: 82782 RVA: 0x007D1774 File Offset: 0x007CF974
		public SmartXmlNode(string xml)
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (xml != null)
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			this.m_Parent = null;
			this.m_Node = xmlDocument;
			this.m_Name = xmlDocument.Name;
			this.m_Type = xmlDocument.NodeType;
		}

		// Token: 0x0601435F RID: 82783 RVA: 0x007D17EC File Offset: 0x007CF9EC
		private SmartXmlNode(XmlNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			this.m_Parent = null;
			this.m_Node = node;
			this.m_Name = node.Name;
			this.m_Type = node.NodeType;
		}

		// Token: 0x06014360 RID: 82784 RVA: 0x007D1824 File Offset: 0x007CFA24
		private SmartXmlNode(string name, SmartXmlNode parent, XmlNodeType type)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.m_Parent = parent;
			this.m_Node = null;
			this.m_Name = name;
			this.m_Type = type;
			if (parent != null)
			{
				XmlNode xmlNode = parent.XmlNode;
				if (xmlNode != null)
				{
					if (XmlNodeType.Attribute == type)
					{
						this.m_Node = xmlNode.Attributes[name];
						return;
					}
					this.m_Node = xmlNode[name];
				}
			}
		}

		// Token: 0x17006136 RID: 24886
		// (get) Token: 0x06014361 RID: 82785 RVA: 0x007D1892 File Offset: 0x007CFA92
		private SmartXmlNode Parent
		{
			get
			{
				return this.m_Parent;
			}
		}

		// Token: 0x17006137 RID: 24887
		public SmartXmlNode this[string name]
		{
			get
			{
				return new SmartXmlNode(name, this, XmlNodeType.Element);
			}
		}

		// Token: 0x06014363 RID: 82787 RVA: 0x007D18A4 File Offset: 0x007CFAA4
		public SmartXmlNode GetAttributeNode(string name)
		{
			return new SmartXmlNode(name, this, XmlNodeType.Attribute);
		}

		// Token: 0x17006138 RID: 24888
		// (get) Token: 0x06014364 RID: 82788 RVA: 0x007D18AE File Offset: 0x007CFAAE
		public SmartXmlNodeCollection ChildNodes
		{
			get
			{
				return new SmartXmlNodeCollection(this);
			}
		}

		// Token: 0x17006139 RID: 24889
		// (get) Token: 0x06014365 RID: 82789 RVA: 0x007D18B6 File Offset: 0x007CFAB6
		public SmartXmlNodeCollection Attributes
		{
			get
			{
				return new SmartXmlNodeCollection(this, true);
			}
		}

		// Token: 0x1700613A RID: 24890
		// (get) Token: 0x06014366 RID: 82790 RVA: 0x007D18BF File Offset: 0x007CFABF
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x1700613B RID: 24891
		// (get) Token: 0x06014367 RID: 82791 RVA: 0x007D18C7 File Offset: 0x007CFAC7
		// (set) Token: 0x06014368 RID: 82792 RVA: 0x007D18F3 File Offset: 0x007CFAF3
		public string Value
		{
			get
			{
				if (this.m_Node == null)
				{
					return null;
				}
				if (XmlNodeType.Element == this.m_Type)
				{
					return this.m_Node.InnerText;
				}
				return this.m_Node.Value;
			}
			set
			{
				if (value == null)
				{
					this.Remove();
					return;
				}
				this.Ensure();
				if (XmlNodeType.Element == this.m_Type)
				{
					this.m_Node.InnerText = value;
					return;
				}
				this.m_Node.Value = value;
			}
		}

		// Token: 0x06014369 RID: 82793 RVA: 0x007D1927 File Offset: 0x007CFB27
		public void Remove()
		{
			if (this.m_Node != null)
			{
				this.m_Parent.RemoveChild(this);
				this.m_Node = null;
			}
		}

		// Token: 0x1700613C RID: 24892
		// (get) Token: 0x0601436A RID: 82794 RVA: 0x007D1944 File Offset: 0x007CFB44
		internal XmlNode XmlNode
		{
			get
			{
				return this.m_Node;
			}
		}

		// Token: 0x1700613D RID: 24893
		// (get) Token: 0x0601436B RID: 82795 RVA: 0x007D194C File Offset: 0x007CFB4C
		private XmlNodeType NodeType
		{
			get
			{
				return this.m_Type;
			}
		}

		// Token: 0x0601436C RID: 82796 RVA: 0x007D1954 File Offset: 0x007CFB54
		private void Ensure()
		{
			if (this.m_Node == null)
			{
				this.m_Node = this.m_Parent.EnsureChild(this);
			}
		}

		// Token: 0x0601436D RID: 82797 RVA: 0x007D1970 File Offset: 0x007CFB70
		private void Release()
		{
			if (this.m_Node != null && !this.m_Node.HasChildNodes && this.m_Node.Attributes != null && this.m_Node.Attributes.Count == 0)
			{
				this.m_Parent.RemoveChild(this);
				this.m_Node = null;
			}
		}

		// Token: 0x0601436E RID: 82798 RVA: 0x007D19C4 File Offset: 0x007CFBC4
		private XmlNode EnsureChild(SmartXmlNode simpleNode)
		{
			this.Ensure();
			XmlNode xmlNode;
			if (XmlNodeType.Attribute == simpleNode.NodeType)
			{
				xmlNode = this.m_Node.Attributes[simpleNode.Name];
			}
			else
			{
				xmlNode = this.m_Node[simpleNode.Name];
			}
			if (xmlNode == null)
			{
				if (XmlNodeType.Document != this.m_Type)
				{
					xmlNode = this.m_Node.OwnerDocument.CreateNode(simpleNode.NodeType, simpleNode.Name, null);
				}
				else
				{
					xmlNode = ((XmlDocument)this.m_Node).CreateNode(simpleNode.NodeType, simpleNode.Name, null);
				}
				if (XmlNodeType.Attribute == xmlNode.NodeType)
				{
					this.m_Node.Attributes.Append((XmlAttribute)xmlNode);
				}
				else
				{
					this.m_Node.AppendChild(xmlNode);
				}
			}
			return xmlNode;
		}

		// Token: 0x0601436F RID: 82799 RVA: 0x007D1A88 File Offset: 0x007CFC88
		private void RemoveChild(SmartXmlNode simpleNode)
		{
			if (this.m_Node != null)
			{
				if (XmlNodeType.Attribute == simpleNode.NodeType)
				{
					this.m_Node.Attributes.Remove((XmlAttribute)simpleNode.XmlNode);
				}
				else
				{
					this.m_Node.RemoveChild(simpleNode.XmlNode);
				}
				this.Release();
			}
		}

		// Token: 0x1700613E RID: 24894
		// (get) Token: 0x06014370 RID: 82800 RVA: 0x007D1ADC File Offset: 0x007CFCDC
		public string OuterXml
		{
			get
			{
				if (this.m_Node == null)
				{
					return null;
				}
				return this.m_Node.OuterXml;
			}
		}

		// Token: 0x06014371 RID: 82801 RVA: 0x007D1AF3 File Offset: 0x007CFCF3
		public void SetValue(object value)
		{
			this.Value = Convert.ToString(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06014372 RID: 82802 RVA: 0x007D1B06 File Offset: 0x007CFD06
		public object GetValue(Type type)
		{
			return this.GetValue(type, null, true);
		}

		// Token: 0x06014373 RID: 82803 RVA: 0x007D1B11 File Offset: 0x007CFD11
		public object GetValue(Type type, object defaultValue)
		{
			return this.GetValue(type, defaultValue, false);
		}

		// Token: 0x06014374 RID: 82804 RVA: 0x007D1B1C File Offset: 0x007CFD1C
		public object GetValue(Type type, object defaultValue, bool throwOnConversionFailure)
		{
			object obj = defaultValue;
			string value = this.Value;
			if (value != null)
			{
				try
				{
					obj = Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
				}
				catch (Exception)
				{
					if (throwOnConversionFailure)
					{
						throw;
					}
				}
			}
			return obj;
		}

		// Token: 0x06014375 RID: 82805 RVA: 0x007D1B60 File Offset: 0x007CFD60
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x06014376 RID: 82806 RVA: 0x007D1B68 File Offset: 0x007CFD68
		public string ToString(string defaultValue)
		{
			string text = this.Value;
			if (text == null)
			{
				text = defaultValue;
			}
			return text;
		}

		// Token: 0x0400D3CD RID: 54221
		private SmartXmlNode m_Parent;

		// Token: 0x0400D3CE RID: 54222
		private XmlNode m_Node;

		// Token: 0x0400D3CF RID: 54223
		private string m_Name;

		// Token: 0x0400D3D0 RID: 54224
		private XmlNodeType m_Type;
	}
}
