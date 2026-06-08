using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint
{
	// Token: 0x02001511 RID: 5393
	internal class SPFieldMap
	{
		// Token: 0x0600DBF2 RID: 56306 RVA: 0x00568DEC File Offset: 0x00566FEC
		public SPFieldMap(SPList list, StringCollection scFieldNames)
		{
			this.m_List = list;
			this.m_scFieldNames = scFieldNames;
		}

		// Token: 0x0600DBF3 RID: 56307 RVA: 0x00568E02 File Offset: 0x00567002
		public SPFieldMap(SPList list, string strSchema)
		{
			this.m_List = list;
			this.InitFromSchema(strSchema);
		}

		// Token: 0x0600DBF4 RID: 56308 RVA: 0x00568E18 File Offset: 0x00567018
		public SPFieldMap(SPFieldCollection fields, StringCollection scFieldNames)
		{
			this.m_Fields = fields;
			this.m_scFieldNames = scFieldNames;
		}

		// Token: 0x0600DBF5 RID: 56309 RVA: 0x00568E2E File Offset: 0x0056702E
		public SPFieldMap(SPFieldCollection fields, string strSchema)
		{
			this.m_Fields = fields;
			this.InitFromSchema(strSchema);
		}

		// Token: 0x0600DBF6 RID: 56310 RVA: 0x00568E44 File Offset: 0x00567044
		public string GetFieldName(int columnNumber)
		{
			if (columnNumber < 0 || columnNumber >= this.m_scFieldNames.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.m_scFieldNames[columnNumber];
		}

		// Token: 0x0600DBF7 RID: 56311 RVA: 0x00568E6A File Offset: 0x0056706A
		public SPField GetFieldObject(int columnNumber)
		{
			this.EnsureFieldArray();
			if (columnNumber < 0 || columnNumber >= this.m_arrFields.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.m_arrFields[columnNumber];
		}

		// Token: 0x0600DBF8 RID: 56312 RVA: 0x00568E90 File Offset: 0x00567090
		public bool HasColumn(string strFieldName)
		{
			this.EnsureFieldNameToColumnNumberMap();
			string text = "ows_" + strFieldName;
			return this.m_dFieldToColumnNumber.ContainsKey(text);
		}

		// Token: 0x0600DBF9 RID: 56313 RVA: 0x00568EBB File Offset: 0x005670BB
		public int GetColumnNumber(string strFieldName)
		{
			return this.GetColumnNumber(strFieldName, true);
		}

		// Token: 0x0600DBFA RID: 56314 RVA: 0x00568EC8 File Offset: 0x005670C8
		internal int GetColumnNumber(string strFieldName, bool bThrow)
		{
			if (!this.EnsureFieldNameToColumnNumberMap(bThrow))
			{
				return -1;
			}
			string text = "ows_" + strFieldName;
			int num;
			if (this.m_dFieldToColumnNumber.TryGetValue(text, out num))
			{
				return num;
			}
			if (bThrow)
			{
				throw new ArgumentException();
			}
			return -1;
		}

		// Token: 0x0600DBFB RID: 56315 RVA: 0x00568F08 File Offset: 0x00567108
		private void InitFromSchema(string strSchema)
		{
			if (string.IsNullOrEmpty(strSchema))
			{
				return;
			}
			StringReader stringReader = new StringReader(strSchema);
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			bool flag = false;
			while (xmlTextReader.NodeType != XmlNodeType.Element || !(xmlTextReader.Name == "s:ElementType"))
			{
				if (!xmlTextReader.Read())
				{
					IL_004E:
					if (!flag)
					{
						throw new ArgumentException();
					}
					this.m_scFieldNames = new StringCollection();
					this.m_scNoFieldMap = new StringCollection();
					for (;;)
					{
						if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == "s:AttributeType")
						{
							string attribute = xmlTextReader.GetAttribute("rs:nofieldmap");
							xmlTextReader.MoveToAttribute("name");
							this.m_scFieldNames.Add(xmlTextReader.Value);
							if (attribute != null)
							{
								this.m_scNoFieldMap.Add(xmlTextReader.Value);
							}
							xmlTextReader.Skip();
						}
						else if (!xmlTextReader.Read())
						{
							break;
						}
					}
					if (this.m_scFieldNames == null)
					{
						throw new ArgumentException();
					}
					return;
				}
			}
			flag = true;
			goto IL_004E;
		}

		// Token: 0x170043C5 RID: 17349
		// (get) Token: 0x0600DBFC RID: 56316 RVA: 0x00568FFC File Offset: 0x005671FC
		public StringCollection FieldNames
		{
			get
			{
				StringCollection stringCollection = new StringCollection();
				foreach (string text in this.m_scFieldNames)
				{
					stringCollection.Add(text);
				}
				return stringCollection;
			}
		}

		// Token: 0x0600DBFD RID: 56317 RVA: 0x00569058 File Offset: 0x00567258
		private void EnsureFieldArray()
		{
			if (this.m_arrFields == null)
			{
				this.m_arrFields = new SPField[this.m_scFieldNames.Count];
				for (int i = 0; i < this.m_scFieldNames.Count; i++)
				{
					string text = this.m_scFieldNames[i];
					if (text != null && (this.m_scNoFieldMap == null || !this.m_scNoFieldMap.Contains(text)))
					{
						if (this.m_scNoFieldMap == null)
						{
							int num = text.IndexOf(' ');
							if (num > 0)
							{
								text = text.Substring(0, num);
							}
						}
						if (this.m_Fields == null)
						{
							this.m_arrFields[i] = this.m_List.Fields.GetFieldByInternalName(text, false);
						}
						else
						{
							this.m_arrFields[i] = this.m_Fields.GetFieldByInternalName(text, false);
						}
					}
				}
			}
		}

		// Token: 0x0600DBFE RID: 56318 RVA: 0x0056911F File Offset: 0x0056731F
		private void EnsureFieldNameToColumnNumberMap()
		{
			this.EnsureFieldNameToColumnNumberMap(true);
		}

		// Token: 0x0600DBFF RID: 56319 RVA: 0x0056912C File Offset: 0x0056732C
		private bool EnsureFieldNameToColumnNumberMap(bool bThrow)
		{
			if (this.m_dFieldToColumnNumber == null)
			{
				if (this.m_scFieldNames == null && !bThrow)
				{
					return false;
				}
				this.m_dFieldToColumnNumber = new Dictionary<string, int>(this.m_scFieldNames.Count);
				for (int i = 0; i < this.m_scFieldNames.Count; i++)
				{
					if (this.m_scFieldNames[i] != null)
					{
						this.m_dFieldToColumnNumber.Add(this.m_scFieldNames[i], i);
					}
				}
			}
			return true;
		}

		// Token: 0x04008ADD RID: 35549
		private SPList m_List;

		// Token: 0x04008ADE RID: 35550
		private StringCollection m_scFieldNames;

		// Token: 0x04008ADF RID: 35551
		private StringCollection m_scNoFieldMap;

		// Token: 0x04008AE0 RID: 35552
		private Dictionary<string, int> m_dFieldToColumnNumber;

		// Token: 0x04008AE1 RID: 35553
		private SPField[] m_arrFields;

		// Token: 0x04008AE2 RID: 35554
		private SPFieldCollection m_Fields;
	}
}
