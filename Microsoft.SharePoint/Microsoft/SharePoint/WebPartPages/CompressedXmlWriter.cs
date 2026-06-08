using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D89 RID: 11657
	internal class CompressedXmlWriter : XmlWriter
	{
		// Token: 0x0601C434 RID: 115764 RVA: 0x009A0C55 File Offset: 0x0099EE55
		public CompressedXmlWriter(Stream stream)
		{
			this.bw = new BinaryWriter(stream);
			this.namespaces = new Stack(5);
			this.namespaces.Push(string.Empty);
		}

		// Token: 0x17009329 RID: 37673
		// (get) Token: 0x0601C435 RID: 115765 RVA: 0x009A0C8C File Offset: 0x0099EE8C
		public bool IsEmpty
		{
			get
			{
				return this.isEmpty;
			}
		}

		// Token: 0x1700932A RID: 37674
		// (get) Token: 0x0601C436 RID: 115766 RVA: 0x009A0C94 File Offset: 0x0099EE94
		private string CurrentNamespace
		{
			get
			{
				return (string)this.namespaces.Peek();
			}
		}

		// Token: 0x0601C437 RID: 115767 RVA: 0x009A0CA6 File Offset: 0x0099EEA6
		private void WriteNodeType(XmlNodeType t)
		{
			this.bw.Write((byte)t);
		}

		// Token: 0x0601C438 RID: 115768 RVA: 0x009A0CB8 File Offset: 0x0099EEB8
		private void WritePredefinedString(string s)
		{
			if (s == null)
			{
				s = string.Empty;
			}
			ushort num = WebPartNameTable.LookupPredefinedStringConstant(s);
			this.bw.Write(num);
			if (num == 65535)
			{
				this.bw.Write(s);
			}
		}

		// Token: 0x1700932B RID: 37675
		// (get) Token: 0x0601C439 RID: 115769 RVA: 0x009A0CF6 File Offset: 0x0099EEF6
		public override WriteState WriteState
		{
			get
			{
				return WriteState.Start;
			}
		}

		// Token: 0x1700932C RID: 37676
		// (get) Token: 0x0601C43A RID: 115770 RVA: 0x009A0CF9 File Offset: 0x0099EEF9
		public override string XmlLang
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700932D RID: 37677
		// (get) Token: 0x0601C43B RID: 115771 RVA: 0x009A0CFC File Offset: 0x0099EEFC
		public override XmlSpace XmlSpace
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0601C43C RID: 115772 RVA: 0x009A0D03 File Offset: 0x0099EF03
		public override void Close()
		{
			this.bw.Close();
		}

		// Token: 0x0601C43D RID: 115773 RVA: 0x009A0D10 File Offset: 0x0099EF10
		public override void Flush()
		{
			this.bw.Flush();
		}

		// Token: 0x0601C43E RID: 115774 RVA: 0x009A0D1D File Offset: 0x0099EF1D
		public override string LookupPrefix(string ns)
		{
			return null;
		}

		// Token: 0x0601C43F RID: 115775 RVA: 0x009A0D20 File Offset: 0x0099EF20
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C440 RID: 115776 RVA: 0x009A0D27 File Offset: 0x0099EF27
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C441 RID: 115777 RVA: 0x009A0D2E File Offset: 0x0099EF2E
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C442 RID: 115778 RVA: 0x009A0D35 File Offset: 0x0099EF35
		public override void WriteCData(string text)
		{
			this.WriteNodeType(XmlNodeType.CDATA);
			this.WritePredefinedString(text);
		}

		// Token: 0x0601C443 RID: 115779 RVA: 0x009A0D45 File Offset: 0x0099EF45
		public override void WriteCharEntity(char ch)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C444 RID: 115780 RVA: 0x009A0D4C File Offset: 0x0099EF4C
		public override void WriteChars(char[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C445 RID: 115781 RVA: 0x009A0D53 File Offset: 0x0099EF53
		public override void WriteComment(string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C446 RID: 115782 RVA: 0x009A0D5A File Offset: 0x0099EF5A
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C447 RID: 115783 RVA: 0x009A0D61 File Offset: 0x0099EF61
		public override void WriteEndAttribute()
		{
			this.WriteNodeType(XmlNodeType.None);
		}

		// Token: 0x0601C448 RID: 115784 RVA: 0x009A0D6A File Offset: 0x0099EF6A
		public override void WriteEndDocument()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C449 RID: 115785 RVA: 0x009A0D71 File Offset: 0x0099EF71
		public override void WriteEndElement()
		{
			this.WriteNodeType(XmlNodeType.EndElement);
			this.namespaces.Pop();
		}

		// Token: 0x0601C44A RID: 115786 RVA: 0x009A0D87 File Offset: 0x0099EF87
		public override void WriteEntityRef(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C44B RID: 115787 RVA: 0x009A0D8E File Offset: 0x0099EF8E
		public override void WriteFullEndElement()
		{
			this.WriteEndElement();
		}

		// Token: 0x0601C44C RID: 115788 RVA: 0x009A0D96 File Offset: 0x0099EF96
		public override void WriteName(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C44D RID: 115789 RVA: 0x009A0D9D File Offset: 0x0099EF9D
		public override void WriteNmToken(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C44E RID: 115790 RVA: 0x009A0DA4 File Offset: 0x0099EFA4
		public override void WriteNode(XmlReader reader, bool defattr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C44F RID: 115791 RVA: 0x009A0DAB File Offset: 0x0099EFAB
		public override void WriteProcessingInstruction(string name, string text)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C450 RID: 115792 RVA: 0x009A0DB2 File Offset: 0x0099EFB2
		public override void WriteQualifiedName(string localName, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C451 RID: 115793 RVA: 0x009A0DB9 File Offset: 0x0099EFB9
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C452 RID: 115794 RVA: 0x009A0DC0 File Offset: 0x0099EFC0
		public override void WriteRaw(string data)
		{
			this.WriteString(data);
		}

		// Token: 0x0601C453 RID: 115795 RVA: 0x009A0DC9 File Offset: 0x0099EFC9
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (ns == this.CurrentNamespace)
			{
				ns = null;
			}
			this.WriteNodeType(XmlNodeType.Attribute);
			this.WritePredefinedString(prefix);
			this.WritePredefinedString(localName);
			this.WritePredefinedString(ns);
		}

		// Token: 0x0601C454 RID: 115796 RVA: 0x009A0DF8 File Offset: 0x0099EFF8
		public override void WriteStartDocument()
		{
		}

		// Token: 0x0601C455 RID: 115797 RVA: 0x009A0DFA File Offset: 0x0099EFFA
		public override void WriteStartDocument(bool standalone)
		{
		}

		// Token: 0x0601C456 RID: 115798 RVA: 0x009A0DFC File Offset: 0x0099EFFC
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			string text = ns;
			if (ns == this.CurrentNamespace)
			{
				ns = null;
			}
			if (this.namespaces.Count > 1)
			{
				this.isEmpty = false;
			}
			this.namespaces.Push(text);
			this.WriteNodeType(XmlNodeType.Element);
			this.WritePredefinedString(localName);
			this.WritePredefinedString(ns);
		}

		// Token: 0x0601C457 RID: 115799 RVA: 0x009A0E52 File Offset: 0x0099F052
		public override void WriteString(string text)
		{
			this.WriteNodeType(XmlNodeType.Text);
			this.WritePredefinedString(text);
		}

		// Token: 0x0601C458 RID: 115800 RVA: 0x009A0E62 File Offset: 0x0099F062
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C459 RID: 115801 RVA: 0x009A0E69 File Offset: 0x0099F069
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x04017888 RID: 96392
		private BinaryWriter bw;

		// Token: 0x04017889 RID: 96393
		private Stack namespaces;

		// Token: 0x0401788A RID: 96394
		private bool isEmpty = true;
	}
}
