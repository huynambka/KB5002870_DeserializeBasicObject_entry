using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Utilities.SimpleParsers
{
	// Token: 0x020019E5 RID: 6629
	internal class CaseInsensativeXmlParser : IDisposable
	{
		// Token: 0x170052E3 RID: 21219
		// (get) Token: 0x06010B6E RID: 68462 RVA: 0x00676A38 File Offset: 0x00674C38
		internal string Location
		{
			get
			{
				return string.Concat(new object[]
				{
					"File:",
					this.fileName,
					",Line:",
					this.xmlReader.LineNumber,
					",Column:",
					this.xmlReader.LinePosition
				});
			}
		}

		// Token: 0x170052E4 RID: 21220
		// (get) Token: 0x06010B6F RID: 68463 RVA: 0x00676A99 File Offset: 0x00674C99
		internal string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06010B70 RID: 68464 RVA: 0x00676AA1 File Offset: 0x00674CA1
		internal CaseInsensativeXmlParser()
		{
			this.attributes = new Dictionary<string, string>();
			this.name = "";
		}

		// Token: 0x06010B71 RID: 68465 RVA: 0x00676ABF File Offset: 0x00674CBF
		public void Dispose()
		{
			if (this.xmlReader != null)
			{
				this.xmlReader.Close();
				this.xmlReader = null;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x06010B72 RID: 68466 RVA: 0x00676AE1 File Offset: 0x00674CE1
		internal void Init(string templateFileName)
		{
			this.fileName = templateFileName;
			this.xmlReader = new XmlTextReader(templateFileName);
			this.xmlReader.DtdProcessing = DtdProcessing.Prohibit;
		}

		// Token: 0x06010B73 RID: 68467 RVA: 0x00676B02 File Offset: 0x00674D02
		internal bool LoadNextNode()
		{
			return this.LoadNextNode("");
		}

		// Token: 0x06010B74 RID: 68468 RVA: 0x00676B10 File Offset: 0x00674D10
		internal bool LoadNextNode(string nodeName)
		{
			if (this.xmlReader == null)
			{
				throw new Exception("CaseInsensativeXmlParser not Initialized");
			}
			bool flag = false;
			while (!flag)
			{
				this.xmlReader.Read();
				if (this.xmlReader.EOF)
				{
					return false;
				}
				XmlNodeType nodeType = this.xmlReader.NodeType;
				if (nodeType == XmlNodeType.Element && (nodeName == "" || this.xmlReader.Name.ToLower() == nodeName.ToLower()))
				{
					this.name = this.xmlReader.Name.ToLower();
					this.attributes.Clear();
					if (this.xmlReader.HasAttributes)
					{
						for (int i = 0; i < this.xmlReader.AttributeCount; i++)
						{
							this.xmlReader.MoveToAttribute(i);
							this.attributes[this.xmlReader.Name.ToLower()] = this.xmlReader.Value;
						}
					}
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x170052E5 RID: 21221
		internal string this[string index]
		{
			get
			{
				string text = index.ToLower();
				if (this.attributes.ContainsKey(text))
				{
					return this.attributes[text];
				}
				throw new IndexOutOfRangeException("XmlParser does not have an attribute:" + index);
			}
			set
			{
				this.attributes[index.ToLower()] = value;
			}
		}

		// Token: 0x06010B77 RID: 68471 RVA: 0x00676C63 File Offset: 0x00674E63
		internal void Clear()
		{
			this.attributes.Clear();
			this.xmlReader = null;
			this.name = "";
		}

		// Token: 0x0400AB7F RID: 43903
		protected Dictionary<string, string> attributes;

		// Token: 0x0400AB80 RID: 43904
		protected XmlTextReader xmlReader;

		// Token: 0x0400AB81 RID: 43905
		protected string name;

		// Token: 0x0400AB82 RID: 43906
		protected string fileName;
	}
}
