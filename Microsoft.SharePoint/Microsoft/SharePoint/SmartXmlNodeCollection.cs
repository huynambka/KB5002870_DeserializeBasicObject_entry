using System;
using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint
{
	// Token: 0x02002003 RID: 8195
	internal sealed class SmartXmlNodeCollection : IEnumerable
	{
		// Token: 0x06014377 RID: 82807 RVA: 0x007D1B82 File Offset: 0x007CFD82
		internal SmartXmlNodeCollection(SmartXmlNode node)
			: this(node, false)
		{
		}

		// Token: 0x06014378 RID: 82808 RVA: 0x007D1B8C File Offset: 0x007CFD8C
		internal SmartXmlNodeCollection(SmartXmlNode node, bool attributes)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			this.m_Node = node;
			this.m_Attributes = attributes;
		}

		// Token: 0x1700613F RID: 24895
		public SmartXmlNode this[string name]
		{
			get
			{
				if (this.m_Attributes)
				{
					return this.m_Node.GetAttributeNode(name);
				}
				return this.m_Node[name];
			}
		}

		// Token: 0x0601437A RID: 82810 RVA: 0x007D1BD3 File Offset: 0x007CFDD3
		public IEnumerator GetEnumerator()
		{
			return new SmartXmlNodeCollection.SmartXmlNodeEnumerator(this.m_Node, this.m_Attributes);
		}

		// Token: 0x0400D3D1 RID: 54225
		private SmartXmlNode m_Node;

		// Token: 0x0400D3D2 RID: 54226
		private bool m_Attributes;

		// Token: 0x02002004 RID: 8196
		private sealed class SmartXmlNodeEnumerator : IEnumerator
		{
			// Token: 0x0601437B RID: 82811 RVA: 0x007D1BE8 File Offset: 0x007CFDE8
			public SmartXmlNodeEnumerator(SmartXmlNode node, bool attributes)
			{
				if (node == null)
				{
					throw new ArgumentNullException("node");
				}
				this.m_Node = node;
				XmlNode xmlNode = node.XmlNode;
				if (xmlNode == null)
				{
					this.m_InternalEnumerator = null;
					return;
				}
				if (attributes)
				{
					this.m_InternalEnumerator = xmlNode.Attributes.GetEnumerator();
					return;
				}
				this.m_InternalEnumerator = xmlNode.GetEnumerator();
			}

			// Token: 0x0601437C RID: 82812 RVA: 0x007D1C43 File Offset: 0x007CFE43
			public bool MoveNext()
			{
				return this.m_InternalEnumerator != null && this.m_InternalEnumerator.MoveNext();
			}

			// Token: 0x0601437D RID: 82813 RVA: 0x007D1C5A File Offset: 0x007CFE5A
			public void Reset()
			{
				if (this.m_InternalEnumerator == null)
				{
					return;
				}
				this.m_InternalEnumerator.Reset();
			}

			// Token: 0x17006140 RID: 24896
			// (get) Token: 0x0601437E RID: 82814 RVA: 0x007D1C70 File Offset: 0x007CFE70
			public object Current
			{
				get
				{
					if (this.m_InternalEnumerator == null)
					{
						return false;
					}
					XmlNode xmlNode = (XmlNode)this.m_InternalEnumerator.Current;
					if (xmlNode == null)
					{
						return null;
					}
					if (XmlNodeType.Attribute == xmlNode.NodeType)
					{
						return this.m_Node.GetAttributeNode(xmlNode.Name);
					}
					return this.m_Node[xmlNode.Name];
				}
			}

			// Token: 0x0400D3D3 RID: 54227
			private SmartXmlNode m_Node;

			// Token: 0x0400D3D4 RID: 54228
			private IEnumerator m_InternalEnumerator;
		}
	}
}
