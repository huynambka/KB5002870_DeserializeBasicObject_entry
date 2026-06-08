using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DB6 RID: 11702
	internal class TabularListNavigator : XPathNavigator
	{
		// Token: 0x0601C5FF RID: 116223 RVA: 0x009AC7AF File Offset: 0x009AA9AF
		public TabularListNavigator()
		{
		}

		// Token: 0x0601C600 RID: 116224 RVA: 0x009AC7D8 File Offset: 0x009AA9D8
		public TabularListNavigator(IEnumerable dataEnumeration, ArrayList attributes)
		{
			this._dataEnumeration = dataEnumeration;
			this._attributeNames = attributes;
		}

		// Token: 0x0601C601 RID: 116225 RVA: 0x009AC810 File Offset: 0x009AAA10
		public TabularListNavigator(IEnumerable dataEnumeration, ArrayList attributes, string repeatingDataRegionName, string repeatingDataValueName)
		{
			this._dataEnumeration = dataEnumeration;
			if (attributes != null && attributes.Count > 0 && attributes[0] is string)
			{
				this._attributeNames = new ArrayList();
				for (int i = 0; i < attributes.Count; i++)
				{
					SchemaFieldInfo schemaFieldInfo = new SchemaFieldInfo((string)attributes[i], typeof(object));
					this._attributeNames.Add(schemaFieldInfo);
				}
			}
			else
			{
				this._attributeNames = attributes;
			}
			if (repeatingDataRegionName != null)
			{
				this._rdrName = repeatingDataRegionName;
			}
			if (repeatingDataValueName != null)
			{
				this._rdvName = repeatingDataValueName;
			}
		}

		// Token: 0x0601C602 RID: 116226 RVA: 0x009AC8CC File Offset: 0x009AAACC
		public TabularListNavigator(TabularListNavigator nav)
		{
			if (nav == null)
			{
				return;
			}
			this._depth = nav._depth;
			this._attrIndex = nav._attrIndex;
			this._viewStyleId = nav._viewStyleId;
			this._atVirtualAttribute = nav._atVirtualAttribute;
			this._baseViewId = nav._baseViewId;
			this._templateType = nav._templateType;
			this._rowLimit = nav._rowLimit;
			this._groupName = nav._groupName;
			this._groupName2 = nav._groupName2;
			this._rowIndex = nav._rowIndex;
			this._dataEnumeration = nav._dataEnumeration;
			this._attributeNames = nav._attributeNames;
			this._nameTable = nav._nameTable;
			this._rdrName = nav._rdrName;
			this._rdvName = nav._rdvName;
		}

		// Token: 0x1700939A RID: 37786
		// (get) Token: 0x0601C603 RID: 116227 RVA: 0x009AC9B8 File Offset: 0x009AABB8
		public override XPathNodeType NodeType
		{
			get
			{
				if (this._depth == 0)
				{
					return XPathNodeType.Root;
				}
				if (this._depth <= 3)
				{
					return XPathNodeType.Element;
				}
				if (this._depth == 4)
				{
					return XPathNodeType.Attribute;
				}
				return XPathNodeType.All;
			}
		}

		// Token: 0x1700939B RID: 37787
		// (get) Token: 0x0601C604 RID: 116228 RVA: 0x009AC9DC File Offset: 0x009AABDC
		public override string LocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x1700939C RID: 37788
		// (get) Token: 0x0601C605 RID: 116229 RVA: 0x009AC9E4 File Offset: 0x009AABE4
		public override string Name
		{
			get
			{
				if (this._depth == 0)
				{
					return "/";
				}
				if (this._depth == 1)
				{
					if (this._atVirtualAttribute)
					{
						return TabularListNavigator.StyleName;
					}
					return "dsQueryResponse";
				}
				else
				{
					if (this._depth == 2)
					{
						return this._rdrName;
					}
					if (this._depth == 3)
					{
						return this._rdvName;
					}
					if (this._depth != 4)
					{
						return string.Empty;
					}
					if (this.DataIterator != null && this.DataIterator.Current is SPDataSourceViewResultItem)
					{
						return ((SchemaFieldInfo)this._attributeNames[this._attrIndex]).fieldName;
					}
					return this._nameHelper.FieldNameEncode(((SchemaFieldInfo)this._attributeNames[this._attrIndex]).fieldName);
				}
			}
		}

		// Token: 0x1700939D RID: 37789
		// (get) Token: 0x0601C606 RID: 116230 RVA: 0x009ACAA7 File Offset: 0x009AACA7
		public override string NamespaceURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700939E RID: 37790
		// (get) Token: 0x0601C607 RID: 116231 RVA: 0x009ACAAE File Offset: 0x009AACAE
		public override string Prefix
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700939F RID: 37791
		// (get) Token: 0x0601C608 RID: 116232 RVA: 0x009ACAB5 File Offset: 0x009AACB5
		public override string BaseURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170093A0 RID: 37792
		// (get) Token: 0x0601C609 RID: 116233 RVA: 0x009ACABC File Offset: 0x009AACBC
		public override bool IsEmptyElement
		{
			get
			{
				return this._depth == 3;
			}
		}

		// Token: 0x170093A1 RID: 37793
		// (get) Token: 0x0601C60A RID: 116234 RVA: 0x009ACAC8 File Offset: 0x009AACC8
		public override string Value
		{
			get
			{
				if (this._depth == 1 && this._atVirtualAttribute)
				{
					return this._viewStyleId;
				}
				if (this._depth != 4 || this.DataIterator == null)
				{
					return string.Empty;
				}
				SPDataSourceViewResultItem spdataSourceViewResultItem = this.DataIterator.Current as SPDataSourceViewResultItem;
				if (spdataSourceViewResultItem == null || spdataSourceViewResultItem.ResultItem == null || !(spdataSourceViewResultItem.ResultItem is SPListItem))
				{
					SchemaFieldInfo schemaFieldInfo = (SchemaFieldInfo)this._attributeNames[this._attrIndex];
					string propertyValue = DataBinder.GetPropertyValue(this.DataIterator.Current, schemaFieldInfo.fieldName, null);
					if (schemaFieldInfo.fieldType.IsEnum)
					{
						try
						{
							Enum @enum = (Enum)Enum.Parse(schemaFieldInfo.fieldType, propertyValue);
							return Enum.Format(schemaFieldInfo.fieldType, @enum, "G");
						}
						catch (ArgumentException ex)
						{
							ULS.SendTraceTag(946615348U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { ex });
							return propertyValue;
						}
						catch (FormatException ex2)
						{
							ULS.SendTraceTag(946615349U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { ex2 });
							return propertyValue;
						}
						return propertyValue;
					}
					return propertyValue;
				}
				string text = null;
				Type fieldType = ((SchemaFieldInfo)this._attributeNames[this._attrIndex]).fieldType;
				string fieldName = ((SchemaFieldInfo)this._attributeNames[this._attrIndex]).fieldName;
				SPListItem splistItem = spdataSourceViewResultItem.ResultItem as SPListItem;
				bool flag = false;
				SPField spfield = ((SchemaFieldInfo)this._attributeNames[this._attrIndex]).spField;
				if (spfield == null)
				{
					spfield = splistItem.Fields.GetFieldByInternalName(fieldName, false);
				}
				if (fieldType == typeof(DateTime))
				{
					object obj = splistItem[((SchemaFieldInfo)this._attributeNames[this._attrIndex]).fieldName];
					if (obj != null)
					{
						text = obj.ToString();
						int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
						if (num > 0)
						{
							text = text.Substring(num + 2);
						}
						CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
						text = DateTime.Parse(text, currentCulture).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
					}
				}
				else if (fieldType == typeof(bool))
				{
					object obj2 = splistItem[((SchemaFieldInfo)this._attributeNames[this._attrIndex]).fieldName];
					text = ((obj2 != null && (bool)obj2) ? "1" : "0");
				}
				else if ((!flag && !((SchemaFieldInfo)this._attributeNames[this._attrIndex]).isSimpleType) || (fieldType == typeof(object) || spfield is SPFieldCalculated || spfield is SPFieldMultiLineText || (spfield is SPFieldNumber && spfield.Type == SPFieldType.Number)) || (spfield is SPFieldCurrency && spfield.Type == SPFieldType.Currency))
				{
					text = splistItem.GetFormattedValue(fieldName);
				}
				else if (!flag && spfield is SPFieldModStat)
				{
					object obj3 = splistItem[fieldName];
					text = SPFieldModStat.TextFieldValueFromValue(obj3);
				}
				else
				{
					object obj4 = splistItem[fieldName];
					if (obj4 != null)
					{
						text = obj4.ToString();
						if (flag)
						{
							int num2 = text.IndexOf('#');
							if (num2 > 0)
							{
								text = text.Substring(num2 + 1);
								num2 = text.IndexOf(',');
								if (num2 > 0)
								{
									text = text.Substring(0, num2);
								}
							}
						}
					}
				}
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
		}

		// Token: 0x170093A2 RID: 37794
		// (get) Token: 0x0601C60B RID: 116235 RVA: 0x009ACE80 File Offset: 0x009AB080
		public override string OuterXml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<");
				stringBuilder.Append("dsQueryResponse");
				stringBuilder.Append(">\n");
				stringBuilder.Append(this.InnerXml);
				stringBuilder.Append("</");
				stringBuilder.Append("dsQueryResponse");
				stringBuilder.Append(">\n");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170093A3 RID: 37795
		// (get) Token: 0x0601C60C RID: 116236 RVA: 0x009ACEF0 File Offset: 0x009AB0F0
		public override string InnerXml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\t<");
				stringBuilder.Append(this._rdrName);
				stringBuilder.Append(">\n");
				IEnumerator enumerator = this._dataEnumeration.GetEnumerator();
				while (enumerator.MoveNext())
				{
					stringBuilder.Append("\t\t<");
					stringBuilder.Append(this._rdvName);
					for (int i = 0; i < this._attributeNames.Count; i++)
					{
						stringBuilder.Append(" ");
						stringBuilder.Append(this._nameHelper.FieldNameEncode(((SchemaFieldInfo)this._attributeNames[i]).fieldName, enumerator.Current is SPDataSourceViewResultItem));
						stringBuilder.Append("=\"");
						stringBuilder.Append(this.EncodeValue(DataBinder.GetPropertyValue(enumerator.Current, ((SchemaFieldInfo)this._attributeNames[i]).fieldName, null)));
						stringBuilder.Append("\"");
					}
					stringBuilder.Append(" />\n");
				}
				stringBuilder.Append("\t</");
				stringBuilder.Append(this._rdrName);
				stringBuilder.Append(">\n");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0601C60D RID: 116237 RVA: 0x009AD03C File Offset: 0x009AB23C
		internal string EncodeValue(string szData)
		{
			StringBuilder stringBuilder = new StringBuilder(szData);
			stringBuilder.Replace("&", "&amp;");
			stringBuilder.Replace("<", "&lt;");
			stringBuilder.Replace(">", "&gt;");
			stringBuilder.Replace("\"", "&quot;");
			return stringBuilder.ToString();
		}

		// Token: 0x170093A4 RID: 37796
		// (get) Token: 0x0601C60E RID: 116238 RVA: 0x009AD09C File Offset: 0x009AB29C
		public override XmlNameTable NameTable
		{
			get
			{
				if (this._nameTable == null)
				{
					this._nameTable = new NameTable();
					this._nameTable.Add(string.Empty);
					this._nameTable.Add("/");
					this._nameTable.Add(TabularListNavigator.StyleName);
					this._nameTable.Add("dsQueryResponse");
					this._nameTable.Add(this._rdrName);
					this._nameTable.Add(this._rdvName);
					if (this.DataIterator != null)
					{
						if (this.DataIterator.Current is SPDataSourceViewResultItem)
						{
							for (int i = 0; i < this._attributeNames.Count; i++)
							{
								this._nameTable.Add(((SchemaFieldInfo)this._attributeNames[i]).fieldName);
							}
						}
						else
						{
							for (int j = 0; j < this._attributeNames.Count; j++)
							{
								this._nameTable.Add(this._nameHelper.FieldNameEncode(((SchemaFieldInfo)this._attributeNames[j]).fieldName));
							}
						}
					}
				}
				return this._nameTable;
			}
		}

		// Token: 0x170093A5 RID: 37797
		// (get) Token: 0x0601C60F RID: 116239 RVA: 0x009AD1C8 File Offset: 0x009AB3C8
		internal IEnumerator DataIterator
		{
			get
			{
				if (this._dataIterator == null)
				{
					this._dataIterator = this._dataEnumeration.GetEnumerator();
					this._dataIterator.Reset();
					for (int i = 0; i <= this._rowIndex; i++)
					{
						if (!this._dataIterator.MoveNext())
						{
							return null;
						}
					}
				}
				return this._dataIterator;
			}
		}

		// Token: 0x0601C610 RID: 116240 RVA: 0x009AD220 File Offset: 0x009AB420
		public override XPathNavigator Clone()
		{
			return new TabularListNavigator(this);
		}

		// Token: 0x0601C611 RID: 116241 RVA: 0x009AD238 File Offset: 0x009AB438
		public override string GetAttribute(string localName, string namespaceURI)
		{
			if (this._depth == 3 && this.DataIterator != null)
			{
				return DataBinder.GetPropertyValue(this.DataIterator.Current, localName, null);
			}
			if (this._depth == 1 && this._atVirtualAttribute && localName == TabularListNavigator.StyleName && string.IsNullOrEmpty(namespaceURI))
			{
				return this._viewStyleId;
			}
			return string.Empty;
		}

		// Token: 0x0601C612 RID: 116242 RVA: 0x009AD29C File Offset: 0x009AB49C
		public override bool MoveToFirstAttribute()
		{
			if (!this._atVirtualAttribute && this._depth == 1 && this._viewStyleId != null)
			{
				this._atVirtualAttribute = true;
				this._attrIndex = 0;
				return true;
			}
			if (this._depth != 3)
			{
				return false;
			}
			if (this._attributeNames.Count == 0)
			{
				return false;
			}
			this._depth = 4;
			this._attrIndex = 0;
			return true;
		}

		// Token: 0x0601C613 RID: 116243 RVA: 0x009AD2FB File Offset: 0x009AB4FB
		public override bool MoveToNextAttribute()
		{
			if (this._atVirtualAttribute)
			{
				return false;
			}
			if (this._depth != 4)
			{
				return false;
			}
			if (this._attributeNames.Count - 1 > this._attrIndex)
			{
				this._attrIndex++;
				return true;
			}
			return false;
		}

		// Token: 0x0601C614 RID: 116244 RVA: 0x009AD338 File Offset: 0x009AB538
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x0601C615 RID: 116245 RVA: 0x009AD33B File Offset: 0x009AB53B
		public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x0601C616 RID: 116246 RVA: 0x009AD340 File Offset: 0x009AB540
		public override bool MoveToNext()
		{
			if (this._depth != 3 || this.DataIterator == null)
			{
				return false;
			}
			bool flag = this.DataIterator.MoveNext();
			if (flag)
			{
				this._rowIndex++;
				return true;
			}
			this.DataIterator.Reset();
			for (int i = 0; i <= this._rowIndex; i++)
			{
				this.DataIterator.MoveNext();
			}
			return false;
		}

		// Token: 0x0601C617 RID: 116247 RVA: 0x009AD3A8 File Offset: 0x009AB5A8
		public override bool MoveToPrevious()
		{
			if (this._depth != 3 || this._rowIndex < 1)
			{
				return false;
			}
			this._dataIterator = null;
			this._rowIndex--;
			return true;
		}

		// Token: 0x0601C618 RID: 116248 RVA: 0x009AD3D4 File Offset: 0x009AB5D4
		public override bool MoveToFirstChild()
		{
			if (this._depth == 0)
			{
				this._depth++;
				return true;
			}
			if (this._depth == 1)
			{
				if (this._atVirtualAttribute)
				{
					return false;
				}
				this._depth++;
				return true;
			}
			else
			{
				if (this._depth != 2)
				{
					return this._depth == 3 && false;
				}
				if (this.DataIterator == null)
				{
					return false;
				}
				this.DataIterator.Reset();
				bool flag = this.DataIterator.MoveNext();
				if (flag)
				{
					this._depth = 3;
					this._rowIndex = 0;
					return true;
				}
				return false;
			}
		}

		// Token: 0x0601C619 RID: 116249 RVA: 0x009AD467 File Offset: 0x009AB667
		public override bool MoveToParent()
		{
			if (this._depth == 0)
			{
				return false;
			}
			if (this._depth == 1 && this._atVirtualAttribute)
			{
				this._atVirtualAttribute = false;
				return true;
			}
			this._depth--;
			this._attrIndex = 0;
			return true;
		}

		// Token: 0x0601C61A RID: 116250 RVA: 0x009AD4A4 File Offset: 0x009AB6A4
		public override bool MoveTo(XPathNavigator targetNavigator)
		{
			TabularListNavigator tabularListNavigator = targetNavigator as TabularListNavigator;
			if (tabularListNavigator != null)
			{
				this._depth = tabularListNavigator._depth;
				this._attrIndex = tabularListNavigator._attrIndex;
				this._atVirtualAttribute = tabularListNavigator._atVirtualAttribute;
				this._rowIndex = tabularListNavigator._rowIndex;
				this._dataIterator = null;
				this._attributeNames = tabularListNavigator._attributeNames;
				return true;
			}
			return false;
		}

		// Token: 0x0601C61B RID: 116251 RVA: 0x009AD501 File Offset: 0x009AB701
		public override bool MoveToId(string theId)
		{
			return false;
		}

		// Token: 0x0601C61C RID: 116252 RVA: 0x009AD504 File Offset: 0x009AB704
		public override void MoveToRoot()
		{
			this._depth = 0;
			this._rowIndex = 0;
			this._attrIndex = 0;
			this._atVirtualAttribute = false;
		}

		// Token: 0x0601C61D RID: 116253 RVA: 0x009AD524 File Offset: 0x009AB724
		public override bool IsSamePosition(XPathNavigator targetNavigator)
		{
			TabularListNavigator tabularListNavigator = targetNavigator as TabularListNavigator;
			if (tabularListNavigator == null)
			{
				return false;
			}
			if (tabularListNavigator._depth == this._depth)
			{
				if (tabularListNavigator._depth < 3 && tabularListNavigator._atVirtualAttribute == this._atVirtualAttribute)
				{
					return true;
				}
				if (tabularListNavigator._rowIndex == this._rowIndex)
				{
					if (tabularListNavigator._depth == 3)
					{
						return true;
					}
					if (((SchemaFieldInfo)tabularListNavigator._attributeNames[tabularListNavigator._attrIndex]).fieldName == ((SchemaFieldInfo)this._attributeNames[this._attrIndex]).fieldName)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0601C61E RID: 116254 RVA: 0x009AD5BD File Offset: 0x009AB7BD
		public override XPathNodeIterator SelectChildren(string name, string namespaceURI)
		{
			return new TabularListNavigatorIterator(this);
		}

		// Token: 0x040179B5 RID: 96693
		internal IEnumerable _dataEnumeration;

		// Token: 0x040179B6 RID: 96694
		private FieldNameHelper _nameHelper = new FieldNameHelper();

		// Token: 0x040179B7 RID: 96695
		private string _rdrName = "Rows";

		// Token: 0x040179B8 RID: 96696
		private string _rdvName = "Row";

		// Token: 0x040179B9 RID: 96697
		private static readonly string StyleName = "StyleName";

		// Token: 0x040179BA RID: 96698
		private IEnumerator _dataIterator;

		// Token: 0x040179BB RID: 96699
		private int _depth;

		// Token: 0x040179BC RID: 96700
		private int _rowIndex;

		// Token: 0x040179BD RID: 96701
		private ArrayList _attributeNames;

		// Token: 0x040179BE RID: 96702
		private int _attrIndex;

		// Token: 0x040179BF RID: 96703
		private bool _atVirtualAttribute;

		// Token: 0x040179C0 RID: 96704
		private NameTable _nameTable;

		// Token: 0x040179C1 RID: 96705
		internal string _viewStyleId;

		// Token: 0x040179C2 RID: 96706
		internal string _baseViewId;

		// Token: 0x040179C3 RID: 96707
		internal string _templateType;

		// Token: 0x040179C4 RID: 96708
		internal string _rowLimit;

		// Token: 0x040179C5 RID: 96709
		internal string _groupName;

		// Token: 0x040179C6 RID: 96710
		internal string _groupName2;
	}
}
