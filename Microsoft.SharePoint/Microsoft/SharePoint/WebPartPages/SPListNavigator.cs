using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D2C RID: 11564
	internal sealed class SPListNavigator : XPathNavigator
	{
		// Token: 0x17009280 RID: 37504
		// (get) Token: 0x0601C1A6 RID: 115110 RVA: 0x00993370 File Offset: 0x00991570
		internal OrderedDictionary AttributeNames
		{
			get
			{
				return this._attributeNames;
			}
		}

		// Token: 0x0601C1A7 RID: 115111 RVA: 0x00993378 File Offset: 0x00991578
		public static SPListNavigator GetSPListNavigatorInstance(SPList list, SPListItemCollection listItems, SingleDataSource singledatasource, OrderedDictionary schema)
		{
			return new SPListNavigator(list, listItems, schema)
			{
				_dsManager = singledatasource
			};
		}

		// Token: 0x0601C1A8 RID: 115112 RVA: 0x00993396 File Offset: 0x00991596
		public SPListNavigator(SPList list, SPListItemCollection listItems, OrderedDictionary attributes)
		{
			this._splist = list;
			this._depth = SPListNavigator.Depth.Root;
			this._groupIndex = 1;
			this._groupIndex2 = 1;
			this._attributeNames = attributes;
			this._listItems = listItems;
		}

		// Token: 0x0601C1A9 RID: 115113 RVA: 0x009933D8 File Offset: 0x009915D8
		public SPListNavigator(SPListNavigator nav)
		{
			if (nav == null)
			{
				return;
			}
			this._splist = nav._splist;
			this._depth = nav._depth;
			this._attrIndex = nav._attrIndex;
			this._dsManager = nav._dsManager;
			this._atVirtualAttribute = nav._atVirtualAttribute;
			this._rowIndex = nav._rowIndex;
			this._attributeNames = nav._attributeNames;
			this._nameTable = nav._nameTable;
			this._groupIndex = nav._groupIndex;
			this._groupIndex2 = nav._groupIndex2;
			this._listItems = nav._listItems;
			this._rowCount = nav._rowCount;
		}

		// Token: 0x0601C1AA RID: 115114 RVA: 0x00993490 File Offset: 0x00991690
		public override XPathNavigator Clone()
		{
			return new SPListNavigator(this);
		}

		// Token: 0x17009281 RID: 37505
		// (get) Token: 0x0601C1AB RID: 115115 RVA: 0x009934A5 File Offset: 0x009916A5
		public SPListItemCollection ListItems
		{
			get
			{
				return this._listItems;
			}
		}

		// Token: 0x17009282 RID: 37506
		// (get) Token: 0x0601C1AC RID: 115116 RVA: 0x009934AD File Offset: 0x009916AD
		public int RowCount
		{
			get
			{
				if (this._rowCount == -1 && this.ListItems != null)
				{
					this._rowCount = this.ListItems.Count;
				}
				return this._rowCount;
			}
		}

		// Token: 0x0601C1AD RID: 115117 RVA: 0x009934D7 File Offset: 0x009916D7
		public object GetRowValue(SchemaFieldInfo fieldInfo)
		{
			return this.GetRowValue(fieldInfo, this._rowIndex);
		}

		// Token: 0x0601C1AE RID: 115118 RVA: 0x009934E6 File Offset: 0x009916E6
		public object GetRowValue(SchemaFieldInfo fieldInfo, int row)
		{
			if (fieldInfo.fieldIndex == -1)
			{
				return this.GetRowValue(fieldInfo.realFieldName, row);
			}
			return this.GetRowValue(fieldInfo.fieldIndex, row, fieldInfo.virtualField == VirtualFieldType.Aggregate);
		}

		// Token: 0x0601C1AF RID: 115119 RVA: 0x00993516 File Offset: 0x00991716
		public object GetRowValue(string fieldName)
		{
			return this.GetRowValue(fieldName, this._rowIndex);
		}

		// Token: 0x0601C1B0 RID: 115120 RVA: 0x00993525 File Offset: 0x00991725
		public object GetRowValue(string fieldName, int row)
		{
			return this.GetRowValue(this.GetColumnNumber(fieldName), row, false);
		}

		// Token: 0x0601C1B1 RID: 115121 RVA: 0x00993536 File Offset: 0x00991736
		public object GetRowValue(int fieldIndex)
		{
			return this.GetRowValue(fieldIndex, this._rowIndex, false);
		}

		// Token: 0x0601C1B2 RID: 115122 RVA: 0x00993546 File Offset: 0x00991746
		public object GetRowValue(int fieldIndex, int rowIndex, bool isAggregateField = false)
		{
			if (isAggregateField && this._splist.filteredItemsForHierarchy != null)
			{
				return this._splist.filteredItemsForHierarchy.ReadRawValue(fieldIndex, 0);
			}
			return this.ListItems.ReadRawValue(fieldIndex, rowIndex);
		}

		// Token: 0x0601C1B3 RID: 115123 RVA: 0x00993578 File Offset: 0x00991778
		public bool HasColumn(string fieldName)
		{
			return this.ListItems.HasColumn(fieldName);
		}

		// Token: 0x0601C1B4 RID: 115124 RVA: 0x00993586 File Offset: 0x00991786
		internal SPField GetField(string groupName)
		{
			return this.ListItems.GetFieldObjectForColumnName(groupName, false);
		}

		// Token: 0x0601C1B5 RID: 115125 RVA: 0x00993595 File Offset: 0x00991795
		internal int GetColumnNumber(string groupName)
		{
			return this.ListItems.GetColumnNumber(groupName, false);
		}

		// Token: 0x17009283 RID: 37507
		// (get) Token: 0x0601C1B6 RID: 115126 RVA: 0x009935A4 File Offset: 0x009917A4
		public override XPathNodeType NodeType
		{
			get
			{
				switch (this._depth)
				{
				case SPListNavigator.Depth.Root:
					return XPathNodeType.Root;
				case SPListNavigator.Depth.DSQResponse:
					if (this._atVirtualAttribute)
					{
						return XPathNodeType.Attribute;
					}
					return XPathNodeType.Element;
				case SPListNavigator.Depth.RDR:
					return XPathNodeType.Element;
				case SPListNavigator.Depth.RDV:
					return XPathNodeType.Element;
				case SPListNavigator.Depth.Attributes:
					return XPathNodeType.Attribute;
				default:
					return XPathNodeType.All;
				}
			}
		}

		// Token: 0x17009284 RID: 37508
		// (get) Token: 0x0601C1B7 RID: 115127 RVA: 0x009935EA File Offset: 0x009917EA
		public override string LocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17009285 RID: 37509
		// (get) Token: 0x0601C1B8 RID: 115128 RVA: 0x009935F4 File Offset: 0x009917F4
		public override string Name
		{
			get
			{
				switch (this._depth)
				{
				case SPListNavigator.Depth.Root:
					return "/";
				case SPListNavigator.Depth.DSQResponse:
					if (this._atVirtualAttribute)
					{
						return this.GetVirtualAttributeName();
					}
					return "dsQueryResponse";
				case SPListNavigator.Depth.RDR:
					return "Rows";
				case SPListNavigator.Depth.RDV:
					return "Row";
				case SPListNavigator.Depth.Attributes:
					return ((SchemaFieldInfo)this._attributeNames[this._attrIndex]).fieldName;
				default:
					return string.Empty;
				}
			}
		}

		// Token: 0x17009286 RID: 37510
		// (get) Token: 0x0601C1B9 RID: 115129 RVA: 0x0099366C File Offset: 0x0099186C
		public override string NamespaceURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17009287 RID: 37511
		// (get) Token: 0x0601C1BA RID: 115130 RVA: 0x00993673 File Offset: 0x00991873
		public override string Prefix
		{
			get
			{
				return "";
			}
		}

		// Token: 0x17009288 RID: 37512
		// (get) Token: 0x0601C1BB RID: 115131 RVA: 0x0099367A File Offset: 0x0099187A
		public override string BaseURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17009289 RID: 37513
		// (get) Token: 0x0601C1BC RID: 115132 RVA: 0x00993681 File Offset: 0x00991881
		public override bool IsEmptyElement
		{
			get
			{
				return this._depth == SPListNavigator.Depth.RDV;
			}
		}

		// Token: 0x0601C1BD RID: 115133 RVA: 0x0099368C File Offset: 0x0099188C
		private string GetFilterRender()
		{
			if (this._dsManager._xslLvwp == null || this._dsManager._xslLvwp.view == null || this._dsManager._xslLvwp.SPList == null)
			{
				return string.Empty;
			}
			XmlNodeList xmlNodeList = this._dsManager._xslLvwp.ListViewXmlDom.SelectNodes("ViewFields/FieldRef[not(@Explicit='TRUE')]");
			if (this._dsManager._fieldIndex < 0 || this._dsManager._fieldIndex > xmlNodeList.Count || xmlNodeList[this._dsManager._fieldIndex].Attributes["Name"] == null)
			{
				return string.Empty;
			}
			string value = xmlNodeList[this._dsManager._fieldIndex].Attributes["Name"].Value;
			this._dsManager._fieldIndex++;
			SPView view = this._dsManager._xslLvwp.view;
			return SPListNavigator.RenderFilter(value, view, this._dsManager._xslLvwp);
		}

		// Token: 0x0601C1BE RID: 115134 RVA: 0x00993790 File Offset: 0x00991990
		internal static string RenderFilter(string fieldName, SPView view, BaseXsltListWebPart xlv)
		{
			string originalString = SPAlternateUrl.ContextUri.OriginalString;
			SPWeb web = xlv.Web;
			web.Request.SetVar(originalString, "Filter", "1");
			SPQuery spquery = new SPQuery();
			if (!string.IsNullOrEmpty(xlv.RootFolder))
			{
				web.Request.SetVar(web.Url, "RootFolder", xlv.RootFolder);
			}
			spquery.ViewXml = string.Concat(new string[]
			{
				view.PropertiesXml.Substring(0, view.PropertiesXml.Length - 2),
				"><Query>",
				view.Query,
				"</Query><ViewFields><FieldRef Name='",
				SPHttpUtility.HtmlEncode(fieldName),
				"'/></ViewFields><RowLimit>1</RowLimit><ViewHeader><Fields><Field/></Fields></ViewHeader><ViewBody/><ViewFooter/><ViewEmpty><Fields><Field/></Fields></ViewEmpty></View>"
			});
			web.Request.SetVar(web.Url, "Filter", "1");
			web.Request.SetVar(web.Url, "FilterOnly", "1");
			if (xlv.Page != null && xlv.Page.Request != null)
			{
				NameValueCollection queryString = xlv.Page.Request.QueryString;
				string[] allKeys = queryString.AllKeys;
				for (int i = 0; i < allKeys.Length; i++)
				{
					if (!string.IsNullOrEmpty(allKeys[i]))
					{
						string[] values = queryString.GetValues(allKeys[i]);
						if (allKeys[i].StartsWith("Filter", StringComparison.Ordinal) && allKeys[i] != "Filter")
						{
							web.Request.SetVar(web.Url, allKeys[i], values[0]);
						}
					}
				}
			}
			return xlv.SPList.RenderAsHtml(spquery);
		}

		// Token: 0x0601C1BF RID: 115135 RVA: 0x00993934 File Offset: 0x00991B34
		private string GetParameterVariable(string resourceString, string localizeString)
		{
			string text = string.Empty;
			if (this._dsManager != null && this._dsManager._xslLvwp != null)
			{
				if (string.Compare(resourceString, 0, "querystring", 0, SPListNavigator.QUERYSTRINGVALUELENGTH, StringComparison.Ordinal) == 0)
				{
					text = SPHttpUtility.HtmlEncode(SPRequestParameterUtility.GetValue<string>(this._dsManager._xslLvwp.Page.Request, localizeString));
				}
				else if (string.Compare(resourceString, 0, "parameter", 0, SPListNavigator.PARAMETERVALUELENGTH, StringComparison.Ordinal) == 0)
				{
					if (this._dsManager._xslLvwp.Page != null && this._dsManager._xslLvwp.Page.Request != null)
					{
						text = (string)this._dsManager._xslLvwp.ParameterValues.Collection[localizeString];
					}
				}
				else if (string.Compare(resourceString, 0, "listpermission", 0, SPListNavigator.LISTPERMISSIONVALUELENGTH, StringComparison.Ordinal) == 0)
				{
					SPBasePermissions spbasePermissions = SPUtility.ParsePermissions(localizeString.Replace("_", ","));
					if (spbasePermissions != SPBasePermissions.EmptyMask && (this._dsManager._xslLvwp.SPList.EffectiveBasePermissionsForUI & spbasePermissions) == spbasePermissions)
					{
						text = "1";
					}
				}
			}
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0601C1C0 RID: 115136 RVA: 0x00993A5C File Offset: 0x00991C5C
		private string GetLocalizeString(string resourceString, string localizeString)
		{
			string text = resourceString + " " + localizeString;
			string text2;
			if (!this._dsManager.localizedStrings.ContainsKey(text))
			{
				if (localizeString.EndsWith(".web", StringComparison.OrdinalIgnoreCase))
				{
					text2 = (string)HttpContext.GetGlobalResourceObject(resourceString, localizeString.Remove(localizeString.Length - 4), this._dsManager._xslLvwp.Web.UICulture);
				}
				else
				{
					text2 = (string)HttpContext.GetGlobalResourceObject(resourceString, localizeString, CultureInfo.CurrentUICulture);
				}
				if (text2 == null)
				{
					return string.Empty;
				}
				this._dsManager.localizedStrings[text] = text2;
			}
			else
			{
				text2 = this._dsManager.localizedStrings[text];
			}
			return text2;
		}

		// Token: 0x1700928A RID: 37514
		// (get) Token: 0x0601C1C1 RID: 115137 RVA: 0x00993B0C File Offset: 0x00991D0C
		public override string Value
		{
			get
			{
				if (this._depth == SPListNavigator.Depth.Attributes)
				{
					return this.PropertyValue;
				}
				if (this._depth == SPListNavigator.Depth.RDR && this._dsManager != null)
				{
					switch (this._dsManager._resourceMode)
					{
					case VirtualAttributeMode.Resource:
						return this.GetLocalizeString(this._dsManager._localizeResource, this._dsManager._localizeString);
					case VirtualAttributeMode.Value:
						return this.GetParameterVariable(this._dsManager._localizeResource, this._dsManager._localizeString);
					case VirtualAttributeMode.Filter:
						return this.GetFilterRender();
					}
				}
				if (this._depth == SPListNavigator.Depth.DSQResponse && this._atVirtualAttribute)
				{
					return this.GetVirtualAttributeValue();
				}
				return string.Empty;
			}
		}

		// Token: 0x0601C1C2 RID: 115138 RVA: 0x00993BBC File Offset: 0x00991DBC
		private PageImpressionListItem GetO14ModePageImpressionItem(BaseXsltListWebPart lvwp)
		{
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				try
				{
					PageImpressionListItem pageImpressionListItem = null;
					PageImpressionManager current = PageImpressionManager.GetCurrent(lvwp.Page);
					if (current != null)
					{
						PageImpressionList pageImpressionList = current.ListLookup(lvwp.UniqueID, lvwp.ListId);
						if (pageImpressionList == null)
						{
							XsltListViewWebPart xsltListViewWebPart = lvwp as XsltListViewWebPart;
							if (xsltListViewWebPart != null)
							{
								pageImpressionList = xsltListViewWebPart.AddPageImpressionList();
							}
						}
						if (pageImpressionList != null)
						{
							pageImpressionListItem = pageImpressionList.AddListItem();
							int num = PageImpressionManager.o14ListItemFields.Length;
							for (int i = 0; i < num; i++)
							{
								int columnNumber = this.GetColumnNumber(PageImpressionManager.o14ListItemFields[i]);
								if (columnNumber >= 0)
								{
									object rowValue = this.GetRowValue(columnNumber);
									string text = string.Empty;
									if (rowValue != null)
									{
										text = Convert.ToString(rowValue, CultureInfo.InvariantCulture);
									}
									pageImpressionListItem.AddField(PageImpressionManager.o14ListItemFields[i], text);
								}
							}
						}
					}
					return pageImpressionListItem;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3287254U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "PageImpression: Error while trying to fill in page impression in 14.5 mode. Exception: {1}", new object[] { ex });
				}
			}
			return null;
		}

		// Token: 0x0601C1C3 RID: 115139 RVA: 0x00993CC0 File Offset: 0x00991EC0
		public string GetDispEx()
		{
			if (this._dsManager == null)
			{
				return string.Empty;
			}
			BaseXsltListWebPart xslLvwp = this._dsManager._xslLvwp;
			if (xslLvwp == null)
			{
				return string.Empty;
			}
			if (this._dsManager.indexDispEx != null && (int)this._dsManager.indexDispEx.First == this._rowIndex)
			{
				return (string)this._dsManager.indexDispEx.Second;
			}
			PageImpressionListItem o14ModePageImpressionItem = this.GetO14ModePageImpressionItem(xslLvwp);
			int[] indexArray = this._dsManager.GetIndexArray(this._attributeNames);
			StringBuilder stringBuilder = new StringBuilder();
			if (o14ModePageImpressionItem != null)
			{
				stringBuilder.Append("RecordClick('Navigation','");
				stringBuilder.Append(o14ModePageImpressionItem.GetItemClickData());
				stringBuilder.Append("');");
			}
			stringBuilder.Append("return DispEx(this,event,'TRUE','FALSE','");
			for (int i = 0; i < indexArray.Length; i++)
			{
				if (i == 2)
				{
					stringBuilder.Append((xslLvwp.SPList.DefaultItemOpen == DefaultItemOpen.Browser) ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				}
				else if (i == 7)
				{
					if (xslLvwp.Web.CurrentUser != null)
					{
						stringBuilder.Append(xslLvwp.Web.CurrentUser.ID);
					}
				}
				else if (i == 8)
				{
					stringBuilder.Append(xslLvwp.SPList.ForceCheckout ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				}
				else
				{
					this._attrIndex = indexArray[i];
					if (this._attrIndex >= 0)
					{
						stringBuilder.Append(SPEncode.ScriptEncode(this.PropertyValue));
					}
				}
				if (i == indexArray.Length - 1)
				{
					stringBuilder.Append("')");
				}
				else
				{
					stringBuilder.Append("','");
				}
			}
			string text = stringBuilder.ToString();
			this._dsManager.indexDispEx = new Pair(this._rowIndex, text);
			return text;
		}

		// Token: 0x1700928B RID: 37515
		// (get) Token: 0x0601C1C4 RID: 115140 RVA: 0x00993E88 File Offset: 0x00992088
		private string PropertyValue
		{
			get
			{
				SchemaFieldInfo schemaFieldInfo;
				if (this._dsManager._fieldInfo != null && this._dsManager._fieldInfo.schemaIndex == this._attrIndex)
				{
					schemaFieldInfo = this._dsManager._fieldInfo;
				}
				else
				{
					schemaFieldInfo = (SchemaFieldInfo)this._attributeNames[this._attrIndex];
				}
				string text = null;
				try
				{
					text = schemaFieldInfo.fieldRenderer.RenderField(schemaFieldInfo, this);
				}
				catch
				{
					if (schemaFieldInfo.fieldIndex >= 0)
					{
						object rowValue = this.GetRowValue(schemaFieldInfo);
						string text2 = rowValue as string;
						text = ((text2 != null) ? text2 : Convert.ToString(rowValue, CultureInfo.InvariantCulture));
					}
					ULS.SendTraceTag(963474997U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Failed to render Field {0}, use default value instead", new object[] { schemaFieldInfo.fieldName });
				}
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
		}

		// Token: 0x0601C1C5 RID: 115141 RVA: 0x00993F64 File Offset: 0x00992164
		public string RenderUser(SchemaFieldInfo fieldInfo, SPField field)
		{
			return ((SPFieldUser)field).GetUserFieldValueAsHtml(this.ListItems, this._rowIndex, fieldInfo.fieldIndex);
		}

		// Token: 0x1700928C RID: 37516
		// (get) Token: 0x0601C1C6 RID: 115142 RVA: 0x00993F84 File Offset: 0x00992184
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

		// Token: 0x1700928D RID: 37517
		// (get) Token: 0x0601C1C7 RID: 115143 RVA: 0x00993FF4 File Offset: 0x009921F4
		public override string InnerXml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\t<");
				stringBuilder.Append("Rows");
				stringBuilder.Append(">\n");
				for (int i = 0; i < this.RowCount; i++)
				{
					stringBuilder.Append("\t\t<");
					stringBuilder.Append("Row");
					for (int j = 0; j < this._attributeNames.Count; j++)
					{
						stringBuilder.Append(" ");
						stringBuilder.Append(((SchemaFieldInfo)this._attributeNames[j]).fieldName);
						stringBuilder.Append("=\"");
						try
						{
							object rowValue = this.GetRowValue(((SchemaFieldInfo)this._attributeNames[j]).fieldName, i);
							if (rowValue != null)
							{
								stringBuilder.Append(Convert.ToString(rowValue, CultureInfo.InvariantCulture));
							}
						}
						catch (ArgumentException)
						{
						}
						catch (IndexOutOfRangeException)
						{
						}
						stringBuilder.Append("\"");
					}
					stringBuilder.Append(" />\n");
				}
				stringBuilder.Append("\t</");
				stringBuilder.Append("Rows");
				stringBuilder.Append(">\n");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x1700928E RID: 37518
		// (get) Token: 0x0601C1C8 RID: 115144 RVA: 0x00994144 File Offset: 0x00992344
		public override XmlNameTable NameTable
		{
			get
			{
				if (this._nameTable == null)
				{
					this._nameTable = new NameTable();
					this._nameTable.Add(string.Empty);
					this._nameTable.Add("/");
					this._nameTable.Add("dsQueryResponse");
					this._nameTable.Add("ViewStyleID");
					this._nameTable.Add("BaseViewID");
					this._nameTable.Add("TemplateType");
					this._nameTable.Add("RowLimit");
					this._nameTable.Add("Rows");
					this._nameTable.Add("Row");
					if (this._listItems != null && this._attributeNames != null)
					{
						for (int i = 0; i < this._attributeNames.Count; i++)
						{
							this._nameTable.Add(((SchemaFieldInfo)this._attributeNames[i]).fieldName);
						}
					}
				}
				return this._nameTable;
			}
		}

		// Token: 0x0601C1C9 RID: 115145 RVA: 0x00994250 File Offset: 0x00992450
		public string IsNewItem(SchemaFieldInfo fieldInfo)
		{
			object rowValue = this.GetRowValue(fieldInfo);
			string text = rowValue as string;
			if (text != null)
			{
				text = Convert.ToString(this.GetRowValue(fieldInfo), CultureInfo.InvariantCulture);
			}
			if (!(fieldInfo.fieldName == "Created_x0020_Date.ifnew"))
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(text) || text[0] != '1')
			{
				return string.Empty;
			}
			return BaseXsltListWebPart.XslOneString;
		}

		// Token: 0x0601C1CA RID: 115146 RVA: 0x009942B7 File Offset: 0x009924B7
		public bool IsNewGroup(SPField field, SchemaFieldInfo fieldInfo)
		{
			return this.IsNewGroup(field.InternalName, fieldInfo);
		}

		// Token: 0x0601C1CB RID: 115147 RVA: 0x009942C8 File Offset: 0x009924C8
		internal bool IsStubFile()
		{
			if (this._stubFileIndex < 0)
			{
				this._stubFileIndex = this.GetColumnNumber("_StubFile");
			}
			return this._stubFileIndex >= 0 && this.GetRowValue(this._stubFileIndex) as string == "1";
		}

		// Token: 0x0601C1CC RID: 115148 RVA: 0x00994318 File Offset: 0x00992518
		public bool IsNewGroup(string fieldName, SchemaFieldInfo fieldInfo)
		{
			if (this._rowIndex == this._dsManager._xslLvwp._pageFirstRow)
			{
				return true;
			}
			string text;
			string text2;
			if (fieldInfo != null)
			{
				text = Convert.ToString(this.GetRowValue(fieldInfo.fieldIndex, this._rowIndex, false), CultureInfo.InvariantCulture);
				text2 = Convert.ToString(this.GetRowValue(fieldInfo.fieldIndex, this._rowIndex - 1, false), CultureInfo.InvariantCulture);
				if (fieldInfo.fieldType == typeof(DateTime) && string.IsNullOrEmpty(fieldInfo.realFieldName))
				{
					return fieldInfo.spField.Compare(text, text2, new object[]
					{
						SPDateFormat.DateOnly,
						false
					}) != 0;
				}
			}
			else
			{
				text = Convert.ToString(this.GetRowValue(fieldName, this._rowIndex), CultureInfo.InvariantCulture);
				text2 = Convert.ToString(this.GetRowValue(fieldName, this._rowIndex - 1), CultureInfo.InvariantCulture);
			}
			CultureInfo collationCultureInfo = this._dsManager._xslLvwp.Web.RegionalSettings.CollationCultureInfo;
			return collationCultureInfo.CompareInfo.Compare(text, text2, CompareOptions.IgnoreCase) != 0;
		}

		// Token: 0x0601C1CD RID: 115149 RVA: 0x0099443A File Offset: 0x0099263A
		internal bool IsRowNewGroup(SchemaFieldInfo groupInfo, string groupName)
		{
			return !string.IsNullOrEmpty(groupName) && this.IsNewGroup(groupName, groupInfo);
		}

		// Token: 0x0601C1CE RID: 115150 RVA: 0x00994450 File Offset: 0x00992650
		public string GetAggregateValue(SPField field, int fieldIndex, string fieldName, string groupName1, string aggType, int groupLevel, bool grouping)
		{
			if (field == null || string.IsNullOrEmpty(fieldName))
			{
				return string.Empty;
			}
			SchemaFieldInfo schemaFieldInfo = (SchemaFieldInfo)this._attributeNames[fieldName];
			Type type = ((schemaFieldInfo == null) ? typeof(object) : schemaFieldInfo.fieldType);
			Type type2 = typeof(object);
			if (!string.IsNullOrEmpty(groupName1))
			{
				schemaFieldInfo = (SchemaFieldInfo)this._attributeNames[groupName1];
				type2 = ((schemaFieldInfo == null) ? typeof(object) : schemaFieldInfo.fieldType);
			}
			string text = null;
			if (groupLevel == 1)
			{
				text = this._dsManager._groupName;
			}
			else if (groupLevel == 2)
			{
				text = this._dsManager._groupName2;
			}
			object obj = null;
			object obj2 = null;
			int num = -1;
			int num2 = -1;
			if (!string.IsNullOrEmpty(text) && groupLevel > 0)
			{
				num = this.GetColumnNumber(text);
				if (num < 0)
				{
					obj = this.GetRowValue(text, this._rowIndex);
				}
				else
				{
					obj = this.GetRowValue(num);
				}
			}
			if (groupLevel > 1 && !string.IsNullOrEmpty(groupName1))
			{
				num2 = this.GetColumnNumber(groupName1);
				if (num2 < 0)
				{
					obj2 = this.GetRowValue(groupName1, this._rowIndex);
				}
				else
				{
					obj2 = this.GetRowValue(num2);
				}
			}
			bool flag = type == typeof(DateTime);
			bool flag2 = type2 == typeof(DateTime);
			SPListNavigator.SPListAggregator splistAggregator = SPListNavigator.SPListAggregator.Create(aggType, flag, this._listItems);
			int num3 = ((groupLevel > 0) ? this._rowIndex : 0);
			while (num3 < this.RowCount && !this.DoGroupAggregate(groupLevel, num, text, fieldName, fieldIndex, flag, flag2, num3, grouping, obj, obj2, groupName1, num2, field, splistAggregator))
			{
				num3++;
			}
			if (groupLevel > 0)
			{
				int num4 = this._rowIndex - 1;
				while (num4 >= 0 && !this.DoGroupAggregate(groupLevel, num, text, fieldName, fieldIndex, flag, flag2, num4, grouping, obj, obj2, groupName1, num2, field, splistAggregator))
				{
					num4--;
				}
			}
			return splistAggregator.FormatResult();
		}

		// Token: 0x0601C1CF RID: 115151 RVA: 0x00994634 File Offset: 0x00992834
		private bool DoGroupAggregate(int groupLevel, int groupIndex, string groupName, string fieldName, int fieldIndex, bool isDate, bool isDate1, int i, bool grouping, object objItemValue, object objItemValue1, string groupName1, int groupIndex1, SPField field, SPListNavigator.SPListAggregator agg)
		{
			if (groupLevel > 0)
			{
				object obj = ((groupIndex >= 0) ? this.GetRowValue(groupIndex, i, false) : this.GetRowValue(groupName, i));
				if (!SPListNavigator.IsSameObject(this._dsManager._xslLvwp.Web, isDate, obj, objItemValue))
				{
					return true;
				}
			}
			if (groupLevel > 1 && !string.IsNullOrEmpty(groupName1))
			{
				object obj2 = ((groupIndex1 >= 0) ? this.GetRowValue(groupIndex1, i, false) : this.GetRowValue(groupName1, i));
				if (!SPListNavigator.IsSameObject(this._dsManager._xslLvwp.Web, isDate1, obj2, objItemValue1))
				{
					return true;
				}
			}
			object obj3 = ((fieldIndex < 0 || groupIndex < 0) ? this.GetRowValue(fieldName, i) : this.GetRowValue(fieldIndex, i, false));
			if (fieldIndex < 0 || grouping || SPListItem.FieldHasValue(field, obj3))
			{
				agg.Aggregate(obj3);
			}
			return false;
		}

		// Token: 0x0601C1D0 RID: 115152 RVA: 0x00994704 File Offset: 0x00992904
		private static bool IsSameObject(SPWeb web, bool fIsDate, object obj1, object obj2)
		{
			if (obj1 == null && obj2 == null)
			{
				return true;
			}
			if (obj1 != null && obj2 != null && fIsDate)
			{
				DateTime dateTime = (DateTime)SPFieldDateTime.GetDateTimeFromObject(web, SPDateFormat.DateTime, obj1, false);
				DateTime dateTime2 = (DateTime)SPFieldDateTime.GetDateTimeFromObject(web, SPDateFormat.DateTime, obj2, false);
				return dateTime.Date.CompareTo(dateTime2.Date) == 0;
			}
			CultureInfo collationCultureInfo = web.RegionalSettings.CollationCultureInfo;
			return obj1 != null && obj2 != null && collationCultureInfo.CompareInfo.Compare(obj1.ToString(), obj2.ToString(), CompareOptions.IgnoreCase) == 0;
		}

		// Token: 0x0601C1D1 RID: 115153 RVA: 0x0099478C File Offset: 0x0099298C
		public override string GetAttribute(string localName, string namespaceURI)
		{
			if (this._depth == SPListNavigator.Depth.RDV && this.RowCount > 0)
			{
				object rowValue = this.GetRowValue(localName);
				if (rowValue == null)
				{
					return string.Empty;
				}
				return Convert.ToString(rowValue, CultureInfo.InvariantCulture);
			}
			else
			{
				if (this._depth == SPListNavigator.Depth.DSQResponse && !this._atVirtualAttribute && string.IsNullOrEmpty(namespaceURI))
				{
					return this.GetVirtualAttribute(localName);
				}
				return string.Empty;
			}
		}

		// Token: 0x0601C1D2 RID: 115154 RVA: 0x009947F0 File Offset: 0x009929F0
		public override bool MoveToFirstAttribute()
		{
			if (!this._atVirtualAttribute && this._depth == SPListNavigator.Depth.DSQResponse)
			{
				this._atVirtualAttribute = true;
				this._attrIndex = 0;
				return true;
			}
			if (this._depth != SPListNavigator.Depth.RDV)
			{
				return false;
			}
			if (this._attributeNames.Count == 0)
			{
				return false;
			}
			this._depth = SPListNavigator.Depth.Attributes;
			this._attrIndex = 0;
			return true;
		}

		// Token: 0x0601C1D3 RID: 115155 RVA: 0x00994848 File Offset: 0x00992A48
		public override bool MoveToNextAttribute()
		{
			if (this._atVirtualAttribute)
			{
				if (this._attrIndex < 3)
				{
					this._attrIndex++;
					return true;
				}
				return false;
			}
			else
			{
				if (this._depth != SPListNavigator.Depth.Attributes)
				{
					return false;
				}
				if (this._attributeNames.Count - 1 > this._attrIndex)
				{
					int attrIndex = this._attrIndex;
					this._attrIndex++;
					return this._attrIndex > attrIndex && this._attrIndex > 0;
				}
				return false;
			}
		}

		// Token: 0x0601C1D4 RID: 115156 RVA: 0x009948C4 File Offset: 0x00992AC4
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x0601C1D5 RID: 115157 RVA: 0x009948C7 File Offset: 0x00992AC7
		public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x0601C1D6 RID: 115158 RVA: 0x009948CC File Offset: 0x00992ACC
		public override bool MoveToNext()
		{
			if (this._depth == SPListNavigator.Depth.DSQResponse && this._atVirtualAttribute)
			{
				return false;
			}
			if (this._depth != SPListNavigator.Depth.RDV || this.RowCount == 0)
			{
				return false;
			}
			if (this.RowCount > this._rowIndex + 1)
			{
				this._rowIndex++;
				if (this._dsManager._groupInfo != null)
				{
					if (this.IsRowNewGroup(this._dsManager._groupInfo, this._dsManager._groupName))
					{
						this._groupIndex++;
						this._groupIndex2 = 1;
					}
					else if (this.IsRowNewGroup(this._dsManager._groupInfo2, this._dsManager._groupName2))
					{
						this._groupIndex2++;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x0601C1D7 RID: 115159 RVA: 0x00994990 File Offset: 0x00992B90
		public override bool MoveToPrevious()
		{
			if (this._depth == SPListNavigator.Depth.DSQResponse && this._atVirtualAttribute)
			{
				return false;
			}
			if (this._depth != SPListNavigator.Depth.RDV || this._rowIndex < 1)
			{
				return false;
			}
			this._groupIndex = 1;
			this._groupIndex2 = 1;
			this._rowIndex--;
			return true;
		}

		// Token: 0x0601C1D8 RID: 115160 RVA: 0x009949E4 File Offset: 0x00992BE4
		public override bool MoveToFirstChild()
		{
			if (this._depth == SPListNavigator.Depth.Root)
			{
				this._depth++;
				return true;
			}
			if (this._depth == SPListNavigator.Depth.DSQResponse)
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
				if (this._depth != SPListNavigator.Depth.RDR)
				{
					return this._depth == SPListNavigator.Depth.RDV && false;
				}
				if (this.RowCount == 0)
				{
					return false;
				}
				this._depth = SPListNavigator.Depth.RDV;
				this._rowIndex = 0;
				this._groupIndex = 1;
				this._groupIndex2 = 1;
				return true;
			}
		}

		// Token: 0x0601C1D9 RID: 115161 RVA: 0x00994A69 File Offset: 0x00992C69
		public override bool MoveToParent()
		{
			if (this._depth == SPListNavigator.Depth.Root)
			{
				return false;
			}
			if (this._depth == SPListNavigator.Depth.DSQResponse && this._atVirtualAttribute)
			{
				this._atVirtualAttribute = false;
				return true;
			}
			this._depth--;
			this._attrIndex = 0;
			return true;
		}

		// Token: 0x0601C1DA RID: 115162 RVA: 0x00994AA8 File Offset: 0x00992CA8
		public override bool MoveTo(XPathNavigator targetNavigator)
		{
			SPListNavigator splistNavigator = targetNavigator as SPListNavigator;
			if (splistNavigator != null)
			{
				this._depth = splistNavigator._depth;
				this._attrIndex = splistNavigator._attrIndex;
				this._atVirtualAttribute = splistNavigator._atVirtualAttribute;
				this._rowIndex = splistNavigator._rowIndex;
				this._groupIndex = splistNavigator._groupIndex;
				this._groupIndex2 = splistNavigator._groupIndex2;
				this._attributeNames = splistNavigator._attributeNames;
				return true;
			}
			return false;
		}

		// Token: 0x0601C1DB RID: 115163 RVA: 0x00994B18 File Offset: 0x00992D18
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			if (this._depth == SPListNavigator.Depth.RDV)
			{
				SchemaFieldInfo schemaFieldInfo = (SchemaFieldInfo)this._attributeNames[localName];
				if (schemaFieldInfo != null)
				{
					this._dsManager._fieldInfo = schemaFieldInfo;
					this._depth = SPListNavigator.Depth.Attributes;
					this._attrIndex = schemaFieldInfo.schemaIndex;
					return true;
				}
				return false;
			}
			else
			{
				if (this._depth == SPListNavigator.Depth.RDR)
				{
					this._dsManager._resourceMode = VirtualAttributeMode.None;
					if (string.Compare(localName, 0, "resource.", 0, SPListNavigator.RESOURCEDOTLENGTH, StringComparison.Ordinal) == 0)
					{
						string text = localName.Substring(SPListNavigator.RESOURCEDOTLENGTH);
						int num = text.IndexOf('.');
						if (num <= 0)
						{
							return false;
						}
						this._dsManager._localizeString = text.Substring(num + 1);
						this._dsManager._localizeResource = text.Substring(0, num);
						this._dsManager._resourceMode = VirtualAttributeMode.Resource;
					}
					else if (string.Compare(localName, 0, "value.", 0, SPListNavigator.VALUEDOTLENGTH, StringComparison.Ordinal) == 0)
					{
						string text2 = localName.Substring(SPListNavigator.VALUEDOTLENGTH);
						int num2 = text2.IndexOf('.');
						if (num2 <= 0)
						{
							return false;
						}
						this._dsManager._localizeString = text2.Substring(num2 + 1);
						this._dsManager._localizeResource = text2.Substring(0, num2);
						this._dsManager._resourceMode = VirtualAttributeMode.Value;
					}
					else if (string.Compare(localName, 0, "filter.", 0, SPListNavigator.FILTERDOTLENGTH, StringComparison.Ordinal) == 0)
					{
						this._dsManager._resourceMode = VirtualAttributeMode.Filter;
					}
					else
					{
						this._dsManager._localizeString = localName;
						this._dsManager._localizeResource = "wss";
						this._dsManager._resourceMode = VirtualAttributeMode.Resource;
					}
					return true;
				}
				if (this._depth == SPListNavigator.Depth.DSQResponse)
				{
					return !this._atVirtualAttribute && this.MoveToVirtualAttribute(localName);
				}
				return base.MoveToAttribute(localName, namespaceURI);
			}
		}

		// Token: 0x0601C1DC RID: 115164 RVA: 0x00994CBF File Offset: 0x00992EBF
		public override bool MoveToId(string theId)
		{
			return false;
		}

		// Token: 0x0601C1DD RID: 115165 RVA: 0x00994CC2 File Offset: 0x00992EC2
		public override void MoveToRoot()
		{
			this._depth = SPListNavigator.Depth.Root;
			this._rowIndex = 0;
			this._groupIndex = 1;
			this._groupIndex2 = 1;
			this._attrIndex = 0;
			this._atVirtualAttribute = false;
		}

		// Token: 0x0601C1DE RID: 115166 RVA: 0x00994CF0 File Offset: 0x00992EF0
		public override bool IsSamePosition(XPathNavigator targetNavigator)
		{
			SPListNavigator splistNavigator = targetNavigator as SPListNavigator;
			if (splistNavigator == null)
			{
				return false;
			}
			if (splistNavigator._depth == this._depth)
			{
				if (splistNavigator._depth < SPListNavigator.Depth.RDV && splistNavigator._atVirtualAttribute == this._atVirtualAttribute && splistNavigator._attrIndex == this._attrIndex)
				{
					return true;
				}
				if (splistNavigator._rowIndex == this._rowIndex)
				{
					if (splistNavigator._depth == SPListNavigator.Depth.RDV)
					{
						return true;
					}
					if (((SchemaFieldInfo)splistNavigator._attributeNames[splistNavigator._attrIndex]).fieldName == ((SchemaFieldInfo)this._attributeNames[this._attrIndex]).fieldName)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0601C1DF RID: 115167 RVA: 0x00994D98 File Offset: 0x00992F98
		private string GetVirtualAttributeValue()
		{
			if (this._attrIndex == 0)
			{
				if (string.IsNullOrEmpty(this._dsManager._viewStyleId))
				{
					return string.Empty;
				}
				return this._dsManager._viewStyleId;
			}
			else if (this._attrIndex == 1)
			{
				if (string.IsNullOrEmpty(this._dsManager._baseViewId))
				{
					return string.Empty;
				}
				return this._dsManager._baseViewId;
			}
			else if (this._attrIndex == 2)
			{
				if (string.IsNullOrEmpty(this._dsManager._templateType))
				{
					return string.Empty;
				}
				return this._dsManager._templateType;
			}
			else
			{
				if (this._attrIndex != 3)
				{
					return string.Empty;
				}
				if (string.IsNullOrEmpty(this._dsManager._rowLimit))
				{
					return string.Empty;
				}
				return this._dsManager._rowLimit;
			}
		}

		// Token: 0x0601C1E0 RID: 115168 RVA: 0x00994E60 File Offset: 0x00993060
		private string GetVirtualAttributeName()
		{
			if (this._attrIndex == 0)
			{
				return "ViewStyleID";
			}
			if (this._attrIndex == 1)
			{
				return "BaseViewID";
			}
			if (this._attrIndex == 2)
			{
				return "TemplateType";
			}
			if (this._attrIndex == 3)
			{
				return "RowLimit";
			}
			return string.Empty;
		}

		// Token: 0x0601C1E1 RID: 115169 RVA: 0x00994EB0 File Offset: 0x009930B0
		private string GetVirtualAttribute(string localName)
		{
			if (string.Equals(localName, "ViewStyleID"))
			{
				if (string.IsNullOrEmpty(this._dsManager._viewStyleId))
				{
					return string.Empty;
				}
				return this._dsManager._viewStyleId;
			}
			else if (string.Equals(localName, "BaseViewID"))
			{
				if (string.IsNullOrEmpty(this._dsManager._baseViewId))
				{
					return string.Empty;
				}
				return this._dsManager._baseViewId;
			}
			else if (string.Equals(localName, "TemplateType"))
			{
				if (string.IsNullOrEmpty(this._dsManager._templateType))
				{
					return string.Empty;
				}
				return this._dsManager._templateType;
			}
			else
			{
				if (!string.Equals(localName, "RowLimit"))
				{
					return string.Empty;
				}
				if (string.IsNullOrEmpty(this._dsManager._rowLimit))
				{
					return string.Empty;
				}
				return this._dsManager._rowLimit;
			}
		}

		// Token: 0x0601C1E2 RID: 115170 RVA: 0x00994F88 File Offset: 0x00993188
		private bool MoveToVirtualAttribute(string localName)
		{
			if (string.Equals(localName, "ViewStyleID"))
			{
				this._atVirtualAttribute = true;
				this._attrIndex = 0;
				return true;
			}
			if (string.Equals(localName, "BaseViewID"))
			{
				this._atVirtualAttribute = true;
				this._attrIndex = 1;
				return true;
			}
			if (string.Equals(localName, "TemplateType"))
			{
				this._atVirtualAttribute = true;
				this._attrIndex = 2;
				return true;
			}
			if (string.Equals(localName, "RowLimit"))
			{
				this._atVirtualAttribute = true;
				this._attrIndex = 3;
				return true;
			}
			return false;
		}

		// Token: 0x0401772C RID: 96044
		private const string _rdrName = "Rows";

		// Token: 0x0401772D RID: 96045
		private const string _rdvName = "Row";

		// Token: 0x0401772E RID: 96046
		private const int _virtualAttributeCount = 4;

		// Token: 0x0401772F RID: 96047
		private const string _viewStyleIdName = "ViewStyleID";

		// Token: 0x04017730 RID: 96048
		private const string _baseViewIdName = "BaseViewID";

		// Token: 0x04017731 RID: 96049
		private const string _templateTypeName = "TemplateType";

		// Token: 0x04017732 RID: 96050
		private const string _rowLimitName = "RowLimit";

		// Token: 0x04017733 RID: 96051
		private const string PROGID = "progid";

		// Token: 0x04017734 RID: 96052
		private const string HANDLERURL = "url";

		// Token: 0x04017735 RID: 96053
		public const string GROUP = "group";

		// Token: 0x04017736 RID: 96054
		public const string GROUP2 = "group2";

		// Token: 0x04017737 RID: 96055
		private const int DefaultItemOpen_Index = 2;

		// Token: 0x04017738 RID: 96056
		private const int CurrentUserID_Index = 7;

		// Token: 0x04017739 RID: 96057
		private const int ForceCheckOut_Index = 8;

		// Token: 0x0401773A RID: 96058
		private const string SeparatorString = "','";

		// Token: 0x0401773B RID: 96059
		internal const string WSSRESOURCE = "wss";

		// Token: 0x0401773C RID: 96060
		internal const string QUERYSTRINGVALUE = "querystring";

		// Token: 0x0401773D RID: 96061
		internal const string PARAMETERVALUE = "parameter";

		// Token: 0x0401773E RID: 96062
		internal const string LISTPERMISSIONVALUE = "listpermission";

		// Token: 0x0401773F RID: 96063
		internal const string RESOURCEDOT = "resource.";

		// Token: 0x04017740 RID: 96064
		internal const string VALUEDOT = "value.";

		// Token: 0x04017741 RID: 96065
		internal const string FILTERDOT = "filter.";

		// Token: 0x04017742 RID: 96066
		private SPListNavigator.Depth _depth;

		// Token: 0x04017743 RID: 96067
		public int _rowIndex;

		// Token: 0x04017744 RID: 96068
		private OrderedDictionary _attributeNames;

		// Token: 0x04017745 RID: 96069
		private int _attrIndex;

		// Token: 0x04017746 RID: 96070
		private bool _atVirtualAttribute;

		// Token: 0x04017747 RID: 96071
		private NameTable _nameTable;

		// Token: 0x04017748 RID: 96072
		internal SingleDataSource _dsManager;

		// Token: 0x04017749 RID: 96073
		public int _groupIndex;

		// Token: 0x0401774A RID: 96074
		public int _groupIndex2;

		// Token: 0x0401774B RID: 96075
		private SPList _splist;

		// Token: 0x0401774C RID: 96076
		private int _rowCount = -1;

		// Token: 0x0401774D RID: 96077
		public SPListItemCollection _listItems;

		// Token: 0x0401774E RID: 96078
		private int _stubFileIndex = -1;

		// Token: 0x0401774F RID: 96079
		internal static readonly int WSSRESOURCELENGTH = "wss".Length;

		// Token: 0x04017750 RID: 96080
		internal static readonly int QUERYSTRINGVALUELENGTH = "querystring".Length;

		// Token: 0x04017751 RID: 96081
		internal static readonly int PARAMETERVALUELENGTH = "parameter".Length;

		// Token: 0x04017752 RID: 96082
		internal static readonly int LISTPERMISSIONVALUELENGTH = "listpermission".Length;

		// Token: 0x04017753 RID: 96083
		internal static readonly int RESOURCEDOTLENGTH = "resource.".Length;

		// Token: 0x04017754 RID: 96084
		internal static readonly int VALUEDOTLENGTH = "value.".Length;

		// Token: 0x04017755 RID: 96085
		internal static readonly int FILTERDOTLENGTH = "filter.".Length;

		// Token: 0x02002D2D RID: 11565
		private enum Depth
		{
			// Token: 0x04017757 RID: 96087
			Root,
			// Token: 0x04017758 RID: 96088
			DSQResponse,
			// Token: 0x04017759 RID: 96089
			RDR,
			// Token: 0x0401775A RID: 96090
			RDV,
			// Token: 0x0401775B RID: 96091
			Attributes
		}

		// Token: 0x02002D2E RID: 11566
		private enum VirtualAttribute
		{
			// Token: 0x0401775D RID: 96093
			ViewStyleID,
			// Token: 0x0401775E RID: 96094
			BaseViewID,
			// Token: 0x0401775F RID: 96095
			TemplateType,
			// Token: 0x04017760 RID: 96096
			RowLimit
		}

		// Token: 0x02002D2F RID: 11567
		private class SPListAggregator
		{
			// Token: 0x0601C1E4 RID: 115172 RVA: 0x00995082 File Offset: 0x00993282
			public virtual void Aggregate(object val)
			{
				this.count++;
			}

			// Token: 0x1700928F RID: 37519
			// (get) Token: 0x0601C1E5 RID: 115173 RVA: 0x00995092 File Offset: 0x00993292
			public virtual double result
			{
				get
				{
					return (double)this.count;
				}
			}

			// Token: 0x17009290 RID: 37520
			// (get) Token: 0x0601C1E6 RID: 115174 RVA: 0x0099509B File Offset: 0x0099329B
			public virtual DateTime dateResult
			{
				get
				{
					return DateTime.Now;
				}
			}

			// Token: 0x0601C1E7 RID: 115175 RVA: 0x009950A2 File Offset: 0x009932A2
			public virtual string FormatResult()
			{
				if (this.count > 0)
				{
					return Convert.ToString(this.result, Thread.CurrentThread.CurrentCulture);
				}
				return string.Empty;
			}

			// Token: 0x0601C1E8 RID: 115176 RVA: 0x009950C8 File Offset: 0x009932C8
			public static string FormatDouble(double val)
			{
				return Convert.ToString(val, Thread.CurrentThread.CurrentCulture);
			}

			// Token: 0x0601C1E9 RID: 115177 RVA: 0x009950DA File Offset: 0x009932DA
			public static bool CompareTypes(string aggType1, string aggType2)
			{
				return string.Compare(aggType1, aggType2, StringComparison.OrdinalIgnoreCase) == 0;
			}

			// Token: 0x0601C1EA RID: 115178 RVA: 0x009950E8 File Offset: 0x009932E8
			public static SPListNavigator.SPListAggregator Create(string aggType, bool isDate, SPListItemCollection listitems)
			{
				if (isDate)
				{
					if (SPListNavigator.SPListAggregator.CompareTypes(aggType, "MIN"))
					{
						return new SPListNavigator.SPListMinDateAggregator
						{
							listItems = listitems
						};
					}
					if (SPListNavigator.SPListAggregator.CompareTypes(aggType, "MAX"))
					{
						return new SPListNavigator.SPListMaxDateAggregator
						{
							listItems = listitems
						};
					}
				}
				else
				{
					if (SPListNavigator.SPListAggregator.CompareTypes(aggType, "SUM"))
					{
						return new SPListNavigator.SPListSumAggregator
						{
							listItems = listitems
						};
					}
					if (SPListNavigator.SPListAggregator.CompareTypes(aggType, "AVG"))
					{
						return new SPListNavigator.SPListAvgAggregator
						{
							listItems = listitems
						};
					}
					if (SPListNavigator.SPListAggregator.CompareTypes(aggType, "MIN"))
					{
						return new SPListNavigator.SPListMinAggregator
						{
							listItems = listitems
						};
					}
					if (SPListNavigator.SPListAggregator.CompareTypes(aggType, "MAX"))
					{
						return new SPListNavigator.SPListMaxAggregator
						{
							listItems = listitems
						};
					}
					if (SPListNavigator.SPListAggregator.CompareTypes(aggType, "VAR"))
					{
						return new SPListNavigator.SPListVarianceAggregator
						{
							listItems = listitems
						};
					}
					if (SPListNavigator.SPListAggregator.CompareTypes(aggType, "STDEV"))
					{
						return new SPListNavigator.SPListStdevAggregator
						{
							listItems = listitems
						};
					}
				}
				return new SPListNavigator.SPListCountAggregator();
			}

			// Token: 0x04017761 RID: 96097
			protected int count;

			// Token: 0x04017762 RID: 96098
			protected SPListItemCollection listItems;
		}

		// Token: 0x02002D30 RID: 11568
		private class SPListCountAggregator : SPListNavigator.SPListAggregator
		{
			// Token: 0x0601C1EC RID: 115180 RVA: 0x009951F4 File Offset: 0x009933F4
			public override string FormatResult()
			{
				return SPListNavigator.SPListAggregator.FormatDouble((double)this.count);
			}
		}

		// Token: 0x02002D31 RID: 11569
		private class SPListSumAggregator : SPListNavigator.SPListAggregator
		{
			// Token: 0x0601C1EE RID: 115182 RVA: 0x0099520A File Offset: 0x0099340A
			public override void Aggregate(object val)
			{
				base.Aggregate(val);
				this.sum += Convert.ToDouble(val, CultureInfo.InvariantCulture);
			}

			// Token: 0x17009291 RID: 37521
			// (get) Token: 0x0601C1EF RID: 115183 RVA: 0x0099522B File Offset: 0x0099342B
			public override double result
			{
				get
				{
					return this.sum;
				}
			}

			// Token: 0x0601C1F0 RID: 115184 RVA: 0x00995233 File Offset: 0x00993433
			public override string FormatResult()
			{
				return SPListNavigator.SPListAggregator.FormatDouble(this.result);
			}

			// Token: 0x04017763 RID: 96099
			protected double sum;
		}

		// Token: 0x02002D32 RID: 11570
		private class SPListAvgAggregator : SPListNavigator.SPListSumAggregator
		{
			// Token: 0x17009292 RID: 37522
			// (get) Token: 0x0601C1F2 RID: 115186 RVA: 0x00995248 File Offset: 0x00993448
			public override double result
			{
				get
				{
					return this.sum / (double)this.count;
				}
			}

			// Token: 0x0601C1F3 RID: 115187 RVA: 0x00995258 File Offset: 0x00993458
			public override string FormatResult()
			{
				if (this.count > 0)
				{
					return base.FormatResult();
				}
				return string.Empty;
			}
		}

		// Token: 0x02002D33 RID: 11571
		private class SPListVarianceAggregator : SPListNavigator.SPListAggregator
		{
			// Token: 0x0601C1F5 RID: 115189 RVA: 0x00995278 File Offset: 0x00993478
			public override void Aggregate(object val)
			{
				base.Aggregate(val);
				double num = Convert.ToDouble(val, CultureInfo.InvariantCulture);
				double num2 = num - this.mean;
				this.mean += num2 / (double)this.count;
				this.variance += num2 * (num - this.mean);
			}

			// Token: 0x17009293 RID: 37523
			// (get) Token: 0x0601C1F6 RID: 115190 RVA: 0x009952CE File Offset: 0x009934CE
			public override double result
			{
				get
				{
					if (this.count <= 1)
					{
						return 0.0;
					}
					return this.variance / (double)(this.count - 1);
				}
			}

			// Token: 0x04017764 RID: 96100
			private double mean;

			// Token: 0x04017765 RID: 96101
			private double variance;
		}

		// Token: 0x02002D34 RID: 11572
		private class SPListStdevAggregator : SPListNavigator.SPListVarianceAggregator
		{
			// Token: 0x17009294 RID: 37524
			// (get) Token: 0x0601C1F8 RID: 115192 RVA: 0x009952FB File Offset: 0x009934FB
			public override double result
			{
				get
				{
					return Math.Sqrt(base.result);
				}
			}
		}

		// Token: 0x02002D35 RID: 11573
		private class SPListMinAggregator : SPListNavigator.SPListAggregator
		{
			// Token: 0x0601C1FA RID: 115194 RVA: 0x00995310 File Offset: 0x00993510
			public override void Aggregate(object val)
			{
				base.Aggregate(val);
				double num = Convert.ToDouble(val, CultureInfo.InvariantCulture);
				if (num < this.min)
				{
					this.min = num;
				}
			}

			// Token: 0x17009295 RID: 37525
			// (get) Token: 0x0601C1FB RID: 115195 RVA: 0x00995340 File Offset: 0x00993540
			public override double result
			{
				get
				{
					return this.min;
				}
			}

			// Token: 0x04017766 RID: 96102
			private double min = double.MaxValue;
		}

		// Token: 0x02002D36 RID: 11574
		private class SPListMaxAggregator : SPListNavigator.SPListAggregator
		{
			// Token: 0x0601C1FD RID: 115197 RVA: 0x00995360 File Offset: 0x00993560
			public override void Aggregate(object val)
			{
				base.Aggregate(val);
				double num = Convert.ToDouble(val, CultureInfo.InvariantCulture);
				if (num > this.max)
				{
					this.max = num;
				}
			}

			// Token: 0x17009296 RID: 37526
			// (get) Token: 0x0601C1FE RID: 115198 RVA: 0x00995390 File Offset: 0x00993590
			public override double result
			{
				get
				{
					return this.max;
				}
			}

			// Token: 0x04017767 RID: 96103
			private double max = double.MinValue;
		}

		// Token: 0x02002D37 RID: 11575
		private class SPListMinDateAggregator : SPListNavigator.SPListAggregator
		{
			// Token: 0x0601C200 RID: 115200 RVA: 0x009953B0 File Offset: 0x009935B0
			public override void Aggregate(object val)
			{
				base.Aggregate(val);
				object dateTimeFromObject = SPFieldDateTime.GetDateTimeFromObject(this.listItems.List.Fields.Web, SPDateFormat.DateTime, val, false);
				if (dateTimeFromObject != null)
				{
					DateTime dateTime = (DateTime)dateTimeFromObject;
					if (dateTime < this.min)
					{
						this.min = dateTime;
						this.value = SPFieldDateTime.GetFieldValueAsHtml(dateTime, this.listItems.List.Fields.Web, SPDateFormat.DateTime).Trim();
					}
				}
			}

			// Token: 0x17009297 RID: 37527
			// (get) Token: 0x0601C201 RID: 115201 RVA: 0x00995428 File Offset: 0x00993628
			public override DateTime dateResult
			{
				get
				{
					return this.min;
				}
			}

			// Token: 0x0601C202 RID: 115202 RVA: 0x00995430 File Offset: 0x00993630
			public override string FormatResult()
			{
				return this.value;
			}

			// Token: 0x04017768 RID: 96104
			private DateTime min = DateTime.MaxValue;

			// Token: 0x04017769 RID: 96105
			private string value = string.Empty;
		}

		// Token: 0x02002D38 RID: 11576
		private class SPListMaxDateAggregator : SPListNavigator.SPListAggregator
		{
			// Token: 0x0601C204 RID: 115204 RVA: 0x00995458 File Offset: 0x00993658
			public override void Aggregate(object val)
			{
				base.Aggregate(val);
				object dateTimeFromObject = SPFieldDateTime.GetDateTimeFromObject(this.listItems.List.Fields.Web, SPDateFormat.DateTime, val, false);
				if (dateTimeFromObject != null)
				{
					DateTime dateTime = (DateTime)dateTimeFromObject;
					if (dateTime > this.max)
					{
						this.max = dateTime;
						this.value = SPFieldDateTime.GetFieldValueAsHtml(dateTime, this.listItems.List.Fields.Web, SPDateFormat.DateTime).Trim();
					}
				}
			}

			// Token: 0x17009298 RID: 37528
			// (get) Token: 0x0601C205 RID: 115205 RVA: 0x009954D0 File Offset: 0x009936D0
			public override DateTime dateResult
			{
				get
				{
					return this.max;
				}
			}

			// Token: 0x0601C206 RID: 115206 RVA: 0x009954D8 File Offset: 0x009936D8
			public override string FormatResult()
			{
				return this.value;
			}

			// Token: 0x0401776A RID: 96106
			private DateTime max = DateTime.MinValue;

			// Token: 0x0401776B RID: 96107
			private string value = string.Empty;
		}
	}
}
