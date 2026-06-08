using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DB8 RID: 11704
	internal class DataTableNavigator : XPathNavigator
	{
		// Token: 0x0601C628 RID: 116264 RVA: 0x009AD6F9 File Offset: 0x009AB8F9
		public DataTableNavigator()
		{
		}

		// Token: 0x0601C629 RID: 116265 RVA: 0x009AD722 File Offset: 0x009AB922
		public DataTableNavigator(DataTable dataTable, string rootName)
			: this(dataTable.DefaultView, rootName, false)
		{
		}

		// Token: 0x0601C62A RID: 116266 RVA: 0x009AD732 File Offset: 0x009AB932
		public DataTableNavigator(DataView dataView, string rootName, bool originalData)
		{
			this._dataView = dataView;
			this._rdrName = rootName;
			this._originalData = originalData;
		}

		// Token: 0x0601C62B RID: 116267 RVA: 0x009AD770 File Offset: 0x009AB970
		public DataTableNavigator(DataTableNavigator nav)
		{
			if (nav == null)
			{
				return;
			}
			this._depth = nav._depth;
			this._attrIndex = nav._attrIndex;
			this._rowIndex = nav._rowIndex;
			this._dataView = nav._dataView;
			this._dataRow = nav._dataRow;
			this._nameTable = nav._nameTable;
			this._rdrName = nav._rdrName;
			this._rdvName = nav._rdvName;
			this._originalData = nav._originalData;
		}

		// Token: 0x170093A9 RID: 37801
		// (get) Token: 0x0601C62C RID: 116268 RVA: 0x009AD814 File Offset: 0x009ABA14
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

		// Token: 0x170093AA RID: 37802
		// (get) Token: 0x0601C62D RID: 116269 RVA: 0x009AD838 File Offset: 0x009ABA38
		public override string LocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170093AB RID: 37803
		// (get) Token: 0x0601C62E RID: 116270 RVA: 0x009AD840 File Offset: 0x009ABA40
		public override string Name
		{
			get
			{
				if (this._depth == 0)
				{
					return this.NameTable.Add("/");
				}
				if (this._depth == 1)
				{
					return this.NameTable.Add("dsQueryResponse");
				}
				if (this._depth == 2)
				{
					return this.NameTable.Add(this._rdrName);
				}
				if (this._depth == 3)
				{
					return this.NameTable.Add(this._rdvName);
				}
				if (this._depth == 4 && this._dataView != null)
				{
					return this.NameTable.Add(this._nameHelper.FieldNameEncode(this._dataView.Table.Columns[this._attrIndex].ColumnName));
				}
				return string.Empty;
			}
		}

		// Token: 0x170093AC RID: 37804
		// (get) Token: 0x0601C62F RID: 116271 RVA: 0x009AD903 File Offset: 0x009ABB03
		public override string NamespaceURI
		{
			get
			{
				return this.NameTable.Add(string.Empty);
			}
		}

		// Token: 0x170093AD RID: 37805
		// (get) Token: 0x0601C630 RID: 116272 RVA: 0x009AD915 File Offset: 0x009ABB15
		public override string Prefix
		{
			get
			{
				return this.NameTable.Add(string.Empty);
			}
		}

		// Token: 0x170093AE RID: 37806
		// (get) Token: 0x0601C631 RID: 116273 RVA: 0x009AD927 File Offset: 0x009ABB27
		public override string BaseURI
		{
			get
			{
				return this.NameTable.Add(string.Empty);
			}
		}

		// Token: 0x170093AF RID: 37807
		// (get) Token: 0x0601C632 RID: 116274 RVA: 0x009AD939 File Offset: 0x009ABB39
		public override bool IsEmptyElement
		{
			get
			{
				return this._depth == 3;
			}
		}

		// Token: 0x0601C633 RID: 116275 RVA: 0x009AD944 File Offset: 0x009ABB44
		private string GetValue(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			if (value.GetType().IsEnum)
			{
				try
				{
					return Enum.Format(value.GetType(), value, "G");
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(946615350U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { ex });
				}
				catch (FormatException ex2)
				{
					ULS.SendTraceTag(946615351U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { ex2 });
				}
			}
			if (value is DateTime && !this._originalData)
			{
				return ((DateTime)value).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
			}
			return value.ToString();
		}

		// Token: 0x170093B0 RID: 37808
		// (get) Token: 0x0601C634 RID: 116276 RVA: 0x009ADA24 File Offset: 0x009ABC24
		public override string Value
		{
			get
			{
				if (this._depth != 4 || this._dataView == null || this._dataRow == null)
				{
					return string.Empty;
				}
				return this.GetValue(this._dataRow[this._attrIndex]);
			}
		}

		// Token: 0x170093B1 RID: 37809
		// (get) Token: 0x0601C635 RID: 116277 RVA: 0x009ADA5C File Offset: 0x009ABC5C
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

		// Token: 0x170093B2 RID: 37810
		// (get) Token: 0x0601C636 RID: 116278 RVA: 0x009ADACC File Offset: 0x009ABCCC
		public override string InnerXml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\t<");
				stringBuilder.Append(this._rdrName);
				stringBuilder.Append(">\n");
				foreach (object obj in this._dataView)
				{
					DataRowView dataRowView = (DataRowView)obj;
					stringBuilder.Append("\t\t<");
					stringBuilder.Append(this._rdvName);
					foreach (object obj2 in this._dataView.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj2;
						stringBuilder.Append(" ");
						stringBuilder.Append(this._nameHelper.FieldNameEncode(dataColumn.ColumnName));
						stringBuilder.Append("=\"");
						stringBuilder.Append(dataRowView.Row[dataColumn]);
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

		// Token: 0x170093B3 RID: 37811
		// (get) Token: 0x0601C637 RID: 116279 RVA: 0x009ADC44 File Offset: 0x009ABE44
		public override XmlNameTable NameTable
		{
			get
			{
				if (this._nameTable == null)
				{
					this._nameTable = new NameTable();
				}
				return this._nameTable;
			}
		}

		// Token: 0x0601C638 RID: 116280 RVA: 0x009ADC60 File Offset: 0x009ABE60
		public override XPathNavigator Clone()
		{
			return new DataTableNavigator(this);
		}

		// Token: 0x0601C639 RID: 116281 RVA: 0x009ADC75 File Offset: 0x009ABE75
		public override string GetAttribute(string localName, string namespaceURI)
		{
			if (this._depth == 3 && this._dataRow != null)
			{
				return this.GetValue(this._dataRow[localName]);
			}
			return string.Empty;
		}

		// Token: 0x0601C63A RID: 116282 RVA: 0x009ADCA0 File Offset: 0x009ABEA0
		public override bool MoveToFirstAttribute()
		{
			if (this._depth != 3 || this._dataView == null || this._dataRow == null)
			{
				return false;
			}
			if (this._dataView.Table.Columns.Count == 0)
			{
				return false;
			}
			this._depth = 4;
			this._attrIndex = 0;
			return true;
		}

		// Token: 0x0601C63B RID: 116283 RVA: 0x009ADCF0 File Offset: 0x009ABEF0
		public override bool MoveToNextAttribute()
		{
			if (this._depth != 4)
			{
				return false;
			}
			if (this._dataView != null && this._dataView.Table.Columns.Count - 1 > this._attrIndex)
			{
				this._attrIndex++;
				return true;
			}
			return false;
		}

		// Token: 0x0601C63C RID: 116284 RVA: 0x009ADD40 File Offset: 0x009ABF40
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x0601C63D RID: 116285 RVA: 0x009ADD43 File Offset: 0x009ABF43
		public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x0601C63E RID: 116286 RVA: 0x009ADD48 File Offset: 0x009ABF48
		public override bool MoveToNext()
		{
			if (this._depth != 3 || this._dataView == null)
			{
				return false;
			}
			if (this._dataView.Count - 1 > this._rowIndex)
			{
				this._rowIndex++;
				this._dataRow = this._dataView[this._rowIndex].Row;
				return true;
			}
			return false;
		}

		// Token: 0x0601C63F RID: 116287 RVA: 0x009ADDAC File Offset: 0x009ABFAC
		public override bool MoveToPrevious()
		{
			if (this._depth != 3 || this._rowIndex < 1 || this._dataView == null)
			{
				return false;
			}
			this._rowIndex--;
			this._dataRow = this._dataView[this._rowIndex].Row;
			return true;
		}

		// Token: 0x0601C640 RID: 116288 RVA: 0x009ADE00 File Offset: 0x009AC000
		public override bool MoveToFirstChild()
		{
			if (this._depth == 0)
			{
				this._depth++;
				return true;
			}
			if (this._depth == 1)
			{
				this._depth++;
				return true;
			}
			if (this._depth != 2)
			{
				return this._depth == 3 && false;
			}
			if (this._dataView == null || this._dataView.Count == 0)
			{
				return false;
			}
			this._depth = 3;
			this._rowIndex = 0;
			this._dataRow = this._dataView[0].Row;
			return true;
		}

		// Token: 0x0601C641 RID: 116289 RVA: 0x009ADE91 File Offset: 0x009AC091
		public override bool MoveToParent()
		{
			if (this._depth == 0)
			{
				return false;
			}
			this._depth--;
			if (this._depth == 2)
			{
				this._dataRow = null;
			}
			return true;
		}

		// Token: 0x0601C642 RID: 116290 RVA: 0x009ADEBC File Offset: 0x009AC0BC
		public override bool MoveTo(XPathNavigator targetNavigator)
		{
			DataTableNavigator dataTableNavigator = targetNavigator as DataTableNavigator;
			if (dataTableNavigator != null)
			{
				this._depth = dataTableNavigator._depth;
				this._attrIndex = dataTableNavigator._attrIndex;
				this._rowIndex = dataTableNavigator._rowIndex;
				this._dataView = dataTableNavigator._dataView;
				this._dataRow = dataTableNavigator._dataRow;
				return true;
			}
			return false;
		}

		// Token: 0x0601C643 RID: 116291 RVA: 0x009ADF12 File Offset: 0x009AC112
		public override bool MoveToId(string theId)
		{
			return false;
		}

		// Token: 0x0601C644 RID: 116292 RVA: 0x009ADF15 File Offset: 0x009AC115
		public override void MoveToRoot()
		{
			this._depth = 0;
			this._rowIndex = 0;
			this._attrIndex = 0;
			this._dataRow = null;
		}

		// Token: 0x0601C645 RID: 116293 RVA: 0x009ADF34 File Offset: 0x009AC134
		public override bool IsSamePosition(XPathNavigator targetNavigator)
		{
			DataTableNavigator dataTableNavigator = targetNavigator as DataTableNavigator;
			if (dataTableNavigator == null)
			{
				return false;
			}
			if (dataTableNavigator._depth == this._depth)
			{
				if (dataTableNavigator._depth < 3)
				{
					return true;
				}
				if (dataTableNavigator._rowIndex == this._rowIndex)
				{
					if (dataTableNavigator._depth == 3)
					{
						return true;
					}
					if (dataTableNavigator._attrIndex == this._attrIndex)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x040179CB RID: 96715
		private FieldNameHelper _nameHelper = new FieldNameHelper();

		// Token: 0x040179CC RID: 96716
		private DataView _dataView;

		// Token: 0x040179CD RID: 96717
		private DataRow _dataRow;

		// Token: 0x040179CE RID: 96718
		private bool _originalData;

		// Token: 0x040179CF RID: 96719
		private string _rdrName = "Rows";

		// Token: 0x040179D0 RID: 96720
		private string _rdvName = "Row";

		// Token: 0x040179D1 RID: 96721
		private int _depth;

		// Token: 0x040179D2 RID: 96722
		private int _rowIndex;

		// Token: 0x040179D3 RID: 96723
		private int _attrIndex;

		// Token: 0x040179D4 RID: 96724
		private NameTable _nameTable;
	}
}
