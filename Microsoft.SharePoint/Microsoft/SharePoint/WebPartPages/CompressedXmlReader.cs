using System;
using System.Collections;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D87 RID: 11655
	internal class CompressedXmlReader : XmlReader
	{
		// Token: 0x0601C406 RID: 115718 RVA: 0x009A039C File Offset: 0x0099E59C
		private void SetBinaryReader(bool usePersonal)
		{
			byte[] array = this.personal;
			this.usePersonal = usePersonal;
			if (!usePersonal)
			{
				array = this.global;
			}
			this.br = new BinaryReader(new MemoryStream(array));
		}

		// Token: 0x0601C407 RID: 115719 RVA: 0x009A03D4 File Offset: 0x0099E5D4
		public CompressedXmlReader(XmlNamespaceManager nsManager, byte[] personal, byte[] global)
		{
			ULS.ShipAssertTag(943272301U, ULSCat.msoulscat_WSS_WebParts, personal != null || global != null);
			this.personal = personal;
			this.global = global;
			this.nameTable = WebPartNameTable.GlobalNameTable();
			this.nsManager = nsManager;
			this.SetBinaryReader(personal != null);
			ULS.ShipAssertTag(943272302U, ULSCat.msoulscat_WSS_WebParts, this.br != null);
		}

		// Token: 0x0601C408 RID: 115720 RVA: 0x009A045D File Offset: 0x0099E65D
		private XmlNodeType PeekNodeType()
		{
			ULS.ShipAssertTag(943272303U, ULSCat.msoulscat_WSS_WebParts, !this.eof);
			return (XmlNodeType)this.br.PeekChar();
		}

		// Token: 0x0601C409 RID: 115721 RVA: 0x009A0482 File Offset: 0x0099E682
		private string ReadPredefinedString()
		{
			return this.ReadPredefinedString(true);
		}

		// Token: 0x0601C40A RID: 115722 RVA: 0x009A048C File Offset: 0x0099E68C
		private string ReadPredefinedString(bool addToNameTable)
		{
			ushort num = this.br.ReadUInt16();
			string text;
			if (num == 65535)
			{
				if (addToNameTable)
				{
					text = this.nameTable.Add(this.br.ReadString());
				}
				else
				{
					text = this.br.ReadString();
				}
			}
			else
			{
				text = this.nameTable.LookupPredefinedString(num);
				if (text == null)
				{
					if (num == 97)
					{
						text = "http://schemas.microsoft.com/WebPart/v2/PivotView";
					}
					else if (num == 49)
					{
						text = "CaptureMethod";
					}
				}
			}
			return text;
		}

		// Token: 0x0601C40B RID: 115723 RVA: 0x009A0504 File Offset: 0x0099E704
		private void ReadAttributes()
		{
			this.attributes.Clear();
			while (this.PeekNodeType() == XmlNodeType.Attribute)
			{
				this.br.ReadByte();
				CompressedXmlReader.WebPartXmlAttribute webPartXmlAttribute = new CompressedXmlReader.WebPartXmlAttribute();
				webPartXmlAttribute.prefix = this.ReadPredefinedString();
				webPartXmlAttribute.localName = this.ReadPredefinedString();
				webPartXmlAttribute.ns = this.ReadPredefinedString();
				this.text = null;
				while (this.Read() && this.type != XmlNodeType.None)
				{
				}
				webPartXmlAttribute.val = this.text;
				if (webPartXmlAttribute.prefix == "xmlns")
				{
					this.nsManager.AddNamespace(webPartXmlAttribute.localName, webPartXmlAttribute.val);
				}
				this.attributes.Add(webPartXmlAttribute);
			}
			this.iAttribute = -1;
		}

		// Token: 0x0601C40C RID: 115724 RVA: 0x009A05C4 File Offset: 0x0099E7C4
		private void PopToElement()
		{
			switch (this.type)
			{
			case XmlNodeType.Attribute:
				this.depth--;
				break;
			case XmlNodeType.Text:
				this.depth -= 2;
				break;
			}
			this.type = XmlNodeType.Element;
		}

		// Token: 0x0601C40D RID: 115725 RVA: 0x009A0614 File Offset: 0x0099E814
		public override bool Read()
		{
			if (this.eof)
			{
				return false;
			}
			if (this._needToPopScope)
			{
				this._needToPopScope = false;
				this.nsManager.PopScope();
			}
			else if (this.iAttribute >= 0)
			{
				this.PopToElement();
				this.iAttribute = -1;
				this.attributes.Clear();
			}
			XmlNodeType xmlNodeType = (XmlNodeType)this.br.ReadByte();
			XmlNodeType xmlNodeType2 = xmlNodeType;
			switch (xmlNodeType2)
			{
			case XmlNodeType.None:
				goto IL_0177;
			case XmlNodeType.Element:
				this.nsManager.PushScope();
				this.localName = this.ReadPredefinedString();
				this.ns = this.ReadPredefinedString();
				if (this.ns.Length > 0)
				{
					this.nsManager.AddNamespace(string.Empty, this.ns);
				}
				this.text = null;
				this.depth++;
				this.ReadAttributes();
				goto IL_0177;
			case XmlNodeType.Attribute:
				break;
			case XmlNodeType.Text:
				this.text = this.ReadPredefinedString(false);
				goto IL_0177;
			case XmlNodeType.CDATA:
				this.text = this.ReadPredefinedString(false);
				goto IL_0177;
			default:
				if (xmlNodeType2 == XmlNodeType.EndElement)
				{
					this.depth--;
					this._needToPopScope = true;
					if (this.depth != 0)
					{
						goto IL_0177;
					}
					this.br = null;
					if (this.usePersonal && this.global != null)
					{
						this.type = XmlNodeType.None;
						this.SetBinaryReader(false);
						this.MoveToContent();
						this.Read();
						xmlNodeType = this.type;
						goto IL_0177;
					}
					this.eof = true;
					goto IL_0177;
				}
				break;
			}
			ULS.ShipAssertTag(943272314U, ULSCat.msoulscat_WSS_WebParts, false);
			IL_0177:
			this.type = xmlNodeType;
			return true;
		}

		// Token: 0x17009314 RID: 37652
		// (get) Token: 0x0601C40E RID: 115726 RVA: 0x009A07A0 File Offset: 0x0099E9A0
		public override string XmlLang
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17009315 RID: 37653
		// (get) Token: 0x0601C40F RID: 115727 RVA: 0x009A07A7 File Offset: 0x0099E9A7
		public override int AttributeCount
		{
			get
			{
				return this.attributes.Count;
			}
		}

		// Token: 0x17009316 RID: 37654
		// (get) Token: 0x0601C410 RID: 115728 RVA: 0x009A07B4 File Offset: 0x0099E9B4
		public override string BaseURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17009317 RID: 37655
		// (get) Token: 0x0601C411 RID: 115729 RVA: 0x009A07BB File Offset: 0x0099E9BB
		public override int Depth
		{
			get
			{
				return this.depth;
			}
		}

		// Token: 0x17009318 RID: 37656
		// (get) Token: 0x0601C412 RID: 115730 RVA: 0x009A07C3 File Offset: 0x0099E9C3
		public override bool EOF
		{
			get
			{
				return this.eof;
			}
		}

		// Token: 0x17009319 RID: 37657
		// (get) Token: 0x0601C413 RID: 115731 RVA: 0x009A07CB File Offset: 0x0099E9CB
		public override bool HasValue
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700931A RID: 37658
		// (get) Token: 0x0601C414 RID: 115732 RVA: 0x009A07D2 File Offset: 0x0099E9D2
		public override bool IsDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700931B RID: 37659
		// (get) Token: 0x0601C415 RID: 115733 RVA: 0x009A07D5 File Offset: 0x0099E9D5
		public override bool IsEmptyElement
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700931C RID: 37660
		public override string this[int i]
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700931D RID: 37661
		public override string this[string name]
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700931E RID: 37662
		public override string this[string name, string ns]
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700931F RID: 37663
		// (get) Token: 0x0601C419 RID: 115737 RVA: 0x009A07F0 File Offset: 0x0099E9F0
		public override string LocalName
		{
			get
			{
				switch (this.type)
				{
				case XmlNodeType.Element:
					return this.localName;
				case XmlNodeType.Attribute:
					return ((CompressedXmlReader.WebPartXmlAttribute)this.attributes[this.iAttribute]).localName;
				default:
					return null;
				}
			}
		}

		// Token: 0x17009320 RID: 37664
		// (get) Token: 0x0601C41A RID: 115738 RVA: 0x009A083A File Offset: 0x0099EA3A
		public override string Name
		{
			get
			{
				if (this.Prefix.Length == 0)
				{
					return this.LocalName;
				}
				return this.Prefix + ":" + this.LocalName;
			}
		}

		// Token: 0x17009321 RID: 37665
		// (get) Token: 0x0601C41B RID: 115739 RVA: 0x009A0868 File Offset: 0x0099EA68
		public override string NamespaceURI
		{
			get
			{
				string text = string.Empty;
				switch (this.type)
				{
				case XmlNodeType.Element:
					text = this.ns;
					break;
				case XmlNodeType.Attribute:
					text = ((CompressedXmlReader.WebPartXmlAttribute)this.attributes[this.iAttribute]).ns;
					break;
				}
				if (text.Length == 0)
				{
					if (this.Prefix.Length > 0)
					{
						text = this.LookupNamespace(this.Prefix);
					}
					else
					{
						text = this.nsManager.DefaultNamespace;
					}
				}
				return text;
			}
		}

		// Token: 0x17009322 RID: 37666
		// (get) Token: 0x0601C41C RID: 115740 RVA: 0x009A08EB File Offset: 0x0099EAEB
		public override XmlNameTable NameTable
		{
			get
			{
				return this.nameTable;
			}
		}

		// Token: 0x17009323 RID: 37667
		// (get) Token: 0x0601C41D RID: 115741 RVA: 0x009A08F3 File Offset: 0x0099EAF3
		public override XmlNodeType NodeType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17009324 RID: 37668
		// (get) Token: 0x0601C41E RID: 115742 RVA: 0x009A08FC File Offset: 0x0099EAFC
		public override string Prefix
		{
			get
			{
				XmlNodeType xmlNodeType = this.type;
				if (xmlNodeType == XmlNodeType.Attribute)
				{
					return ((CompressedXmlReader.WebPartXmlAttribute)this.attributes[this.iAttribute]).prefix;
				}
				return string.Empty;
			}
		}

		// Token: 0x17009325 RID: 37669
		// (get) Token: 0x0601C41F RID: 115743 RVA: 0x009A0935 File Offset: 0x0099EB35
		public override char QuoteChar
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17009326 RID: 37670
		// (get) Token: 0x0601C420 RID: 115744 RVA: 0x009A093C File Offset: 0x0099EB3C
		public override ReadState ReadState
		{
			get
			{
				if (this.eof)
				{
					return ReadState.EndOfFile;
				}
				return ReadState.Interactive;
			}
		}

		// Token: 0x17009327 RID: 37671
		// (get) Token: 0x0601C421 RID: 115745 RVA: 0x009A094C File Offset: 0x0099EB4C
		public override string Value
		{
			get
			{
				switch (this.type)
				{
				case XmlNodeType.Element:
					return this.text;
				case XmlNodeType.Attribute:
					return ((CompressedXmlReader.WebPartXmlAttribute)this.attributes[this.iAttribute]).val;
				case XmlNodeType.Text:
					if (this.iAttribute >= 0)
					{
						return ((CompressedXmlReader.WebPartXmlAttribute)this.attributes[this.iAttribute]).val;
					}
					return this.text;
				case XmlNodeType.CDATA:
					if (this.text.StartsWith("<![CDATA[") && this.text.EndsWith("]]>"))
					{
						this.text = this.text.Substring(9, this.text.Length - 12);
					}
					return this.text;
				default:
					return null;
				}
			}
		}

		// Token: 0x17009328 RID: 37672
		// (get) Token: 0x0601C422 RID: 115746 RVA: 0x009A0A19 File Offset: 0x0099EC19
		public override XmlSpace XmlSpace
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0601C423 RID: 115747 RVA: 0x009A0A20 File Offset: 0x0099EC20
		public override void Close()
		{
			this.br.Close();
		}

		// Token: 0x0601C424 RID: 115748 RVA: 0x009A0A2D File Offset: 0x0099EC2D
		public override string GetAttribute(int i)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C425 RID: 115749 RVA: 0x009A0A34 File Offset: 0x0099EC34
		public override string GetAttribute(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C426 RID: 115750 RVA: 0x009A0A3C File Offset: 0x0099EC3C
		public override string GetAttribute(string name, string ns)
		{
			foreach (object obj in this.attributes)
			{
				CompressedXmlReader.WebPartXmlAttribute webPartXmlAttribute = (CompressedXmlReader.WebPartXmlAttribute)obj;
				if (webPartXmlAttribute.localName == name && webPartXmlAttribute.ns == ns)
				{
					return webPartXmlAttribute.val;
				}
			}
			return null;
		}

		// Token: 0x0601C427 RID: 115751 RVA: 0x009A0AB8 File Offset: 0x0099ECB8
		public override string LookupNamespace(string prefix)
		{
			return this.nsManager.LookupNamespace(this.nameTable.Get(prefix));
		}

		// Token: 0x0601C428 RID: 115752 RVA: 0x009A0AD1 File Offset: 0x0099ECD1
		public override void MoveToAttribute(int i)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C429 RID: 115753 RVA: 0x009A0AD8 File Offset: 0x0099ECD8
		public override bool MoveToAttribute(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C42A RID: 115754 RVA: 0x009A0ADF File Offset: 0x0099ECDF
		public override bool MoveToAttribute(string name, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C42B RID: 115755 RVA: 0x009A0AE8 File Offset: 0x0099ECE8
		public override bool MoveToElement()
		{
			bool flag = false;
			if (this.iAttribute >= 0)
			{
				this.PopToElement();
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601C42C RID: 115756 RVA: 0x009A0B0C File Offset: 0x0099ED0C
		public override bool MoveToFirstAttribute()
		{
			bool flag = false;
			this.iAttribute = -1;
			if (this.type == XmlNodeType.Element && this.attributes.Count > 0)
			{
				this.depth++;
				this.type = XmlNodeType.Attribute;
				this.iAttribute = 0;
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601C42D RID: 115757 RVA: 0x009A0B58 File Offset: 0x0099ED58
		public override bool MoveToNextAttribute()
		{
			switch (this.type)
			{
			case XmlNodeType.Element:
				return this.MoveToFirstAttribute();
			case XmlNodeType.Attribute:
				break;
			case XmlNodeType.Text:
				this.depth--;
				this.type = XmlNodeType.Attribute;
				break;
			default:
				return false;
			}
			if (this.iAttribute + 1 < this.attributes.Count)
			{
				this.iAttribute++;
				return true;
			}
			return false;
		}

		// Token: 0x0601C42E RID: 115758 RVA: 0x009A0BC8 File Offset: 0x0099EDC8
		public override bool ReadAttributeValue()
		{
			bool flag = false;
			if (this.type == XmlNodeType.Attribute)
			{
				this.depth++;
				this.type = XmlNodeType.Text;
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601C42F RID: 115759 RVA: 0x009A0BF8 File Offset: 0x0099EDF8
		public override string ReadInnerXml()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C430 RID: 115760 RVA: 0x009A0BFF File Offset: 0x0099EDFF
		public override string ReadOuterXml()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601C431 RID: 115761 RVA: 0x009A0C08 File Offset: 0x0099EE08
		public override string ReadString()
		{
			string text = "";
			while (this.type != XmlNodeType.EndElement)
			{
				if (this.type == XmlNodeType.Text)
				{
					text += this.text;
				}
				if (!this.Read())
				{
					break;
				}
			}
			return text;
		}

		// Token: 0x0601C432 RID: 115762 RVA: 0x009A0C46 File Offset: 0x0099EE46
		public override void ResolveEntity()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04017874 RID: 96372
		private const int ATTRIBUTE_NIL = -1;

		// Token: 0x04017875 RID: 96373
		private BinaryReader br;

		// Token: 0x04017876 RID: 96374
		private XmlNodeType type;

		// Token: 0x04017877 RID: 96375
		private ArrayList attributes = new ArrayList();

		// Token: 0x04017878 RID: 96376
		private int iAttribute = -1;

		// Token: 0x04017879 RID: 96377
		private XmlNamespaceManager nsManager;

		// Token: 0x0401787A RID: 96378
		private WebPartNameTable nameTable;

		// Token: 0x0401787B RID: 96379
		private string localName;

		// Token: 0x0401787C RID: 96380
		private string ns;

		// Token: 0x0401787D RID: 96381
		private string text;

		// Token: 0x0401787E RID: 96382
		private int depth;

		// Token: 0x0401787F RID: 96383
		private bool eof;

		// Token: 0x04017880 RID: 96384
		private byte[] personal;

		// Token: 0x04017881 RID: 96385
		private byte[] global;

		// Token: 0x04017882 RID: 96386
		private bool usePersonal;

		// Token: 0x04017883 RID: 96387
		private bool _needToPopScope;

		// Token: 0x02002D88 RID: 11656
		private class WebPartXmlAttribute
		{
			// Token: 0x04017884 RID: 96388
			public string localName;

			// Token: 0x04017885 RID: 96389
			public string prefix;

			// Token: 0x04017886 RID: 96390
			public string ns;

			// Token: 0x04017887 RID: 96391
			public string val;
		}
	}
}
