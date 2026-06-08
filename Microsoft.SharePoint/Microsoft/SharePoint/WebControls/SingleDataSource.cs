using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D08 RID: 11528
	internal class SingleDataSource : IDataSourceConsumer
	{
		// Token: 0x0601BE0C RID: 114188 RVA: 0x0097827F File Offset: 0x0097647F
		public SingleDataSource(IDataSource dataSource)
		{
			this._dataSource = dataSource;
		}

		// Token: 0x0601BE0D RID: 114189 RVA: 0x009782A4 File Offset: 0x009764A4
		public SingleDataSource(IDataSource dataSource, bool originalData)
		{
			this._dataSource = dataSource;
			this._originalData = originalData;
		}

		// Token: 0x0601BE0E RID: 114190 RVA: 0x009782D0 File Offset: 0x009764D0
		public SingleDataSource(IDataSource dataSource, HttpContext context)
		{
			this._dataSource = dataSource;
			this._httpContext = context;
		}

		// Token: 0x0601BE0F RID: 114191 RVA: 0x009782FC File Offset: 0x009764FC
		internal int[] GetIndexArray(OrderedDictionary attributeNames)
		{
			if (this.indexArray == null)
			{
				this.indexArray = new int[SingleDataSource.attributeNameArray.Length];
				for (int i = 0; i < SingleDataSource.attributeNameArray.Length; i++)
				{
					SchemaFieldInfo schemaFieldInfo = null;
					if (!string.IsNullOrEmpty(SingleDataSource.attributeNameArray[i]))
					{
						schemaFieldInfo = (SchemaFieldInfo)attributeNames[SingleDataSource.attributeNameArray[i]];
					}
					this.indexArray[i] = ((schemaFieldInfo == null) ? (-1) : schemaFieldInfo.schemaIndex);
				}
			}
			return this.indexArray;
		}

		// Token: 0x0601BE10 RID: 114192 RVA: 0x00978374 File Offset: 0x00976574
		public static XPathNavigator GetXPathNavigator(IDataSource datasource, bool originalData)
		{
			SingleDataSource singleDataSource = new SingleDataSource(datasource, originalData);
			return singleDataSource.GetXPathNavigator();
		}

		// Token: 0x0601BE11 RID: 114193 RVA: 0x0097838F File Offset: 0x0097658F
		public static XPathNavigator GetXPathNavigator(IDataSource datasource)
		{
			return SingleDataSource.GetXPathNavigator(datasource, false);
		}

		// Token: 0x17009169 RID: 37225
		// (get) Token: 0x0601BE12 RID: 114194 RVA: 0x00978398 File Offset: 0x00976598
		// (set) Token: 0x0601BE13 RID: 114195 RVA: 0x0097839C File Offset: 0x0097659C
		public override bool ShowSampleData
		{
			get
			{
				return false;
			}
			set
			{
				ISampleData sampleData = this._dataSource as ISampleData;
				if (sampleData != null)
				{
					sampleData.ShowSampleData = value;
				}
			}
		}

		// Token: 0x0601BE14 RID: 114196 RVA: 0x009783C0 File Offset: 0x009765C0
		public static XmlDocument GetXMLDom(IDataSource datasource, ResultContentType eQueryType)
		{
			SingleDataSource singleDataSource = new SingleDataSource(datasource);
			return singleDataSource.GetXMLDom(eQueryType);
		}

		// Token: 0x0601BE15 RID: 114197
		[DllImport("advapi32.dll", SetLastError = true)]
		public static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

		// Token: 0x0601BE16 RID: 114198
		[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
		public static extern bool CloseHandle(IntPtr handle);

		// Token: 0x0601BE17 RID: 114199 RVA: 0x009783DC File Offset: 0x009765DC
		public override XPathNavigator GetXPathNavigator()
		{
			if (this._dataNavigator != null)
			{
				return this._dataNavigator;
			}
			if (this._dataSource is AggregateDataSource)
			{
				AggregateDataSourceView view = (this._dataSource as AggregateDataSource).GetView();
				return view.AggregateNavigator;
			}
			string text;
			string text2;
			string text3;
			if (!this.ProcessSSO(out text, out text2, out text3))
			{
				return this.GetXPathNavigatorInternal();
			}
			XPathNavigator xpathNavigator = null;
			try
			{
				WindowsImpersonationContext windowsImpersonationContext = null;
				IntPtr zero = IntPtr.Zero;
				try
				{
					if (!SingleDataSource.LogonUser(text2, text, text3, 8, 0, ref zero))
					{
						Marshal.GetLastWin32Error();
						IDataSourceConsumer.ThrowGenericException();
					}
					WindowsIdentity windowsIdentity = new WindowsIdentity(zero);
					windowsImpersonationContext = windowsIdentity.Impersonate();
					xpathNavigator = this.GetXPathNavigatorInternal();
				}
				finally
				{
					if (windowsImpersonationContext != null)
					{
						windowsImpersonationContext.Undo();
					}
					if (zero != IntPtr.Zero)
					{
						SingleDataSource.CloseHandle(zero);
					}
					SqlDataSource sqlDataSource = this._dataSource as SqlDataSource;
					if (sqlDataSource != null && this._connectionString != null)
					{
						sqlDataSource.ConnectionString = this._connectionString;
					}
				}
			}
			catch
			{
				throw;
			}
			return xpathNavigator;
		}

		// Token: 0x0601BE18 RID: 114200 RVA: 0x009784E4 File Offset: 0x009766E4
		protected XPathNavigator GetXPathNavigatorInternal()
		{
			IHierarchicalDataSource hierarchicalDataSource = this._dataSource as IHierarchicalDataSource;
			if (hierarchicalDataSource != null)
			{
				return DataFormWebPart.GetHierarchicalXPathNavigator(hierarchicalDataSource);
			}
			IDataSource dataSource = this._dataSource;
			if (dataSource == null)
			{
				return null;
			}
			DataSourceView view = dataSource.GetView("");
			DataSourceSelectArguments dataSourceSelectArguments = new DataSourceSelectArguments();
			IXPathNavigator ixpathNavigator = view as IXPathNavigator;
			if (ixpathNavigator != null)
			{
				return ixpathNavigator.GetXPathNavigator(dataSourceSelectArguments);
			}
			if (!(this._dataSource is SPDataSource))
			{
				base.ResultRoot = SingleDataSource.GenericResultRoot;
			}
			SPList splist = null;
			SPListItem splistItem = null;
			SPListItemCollection splistItemCollection = null;
			string[] array = null;
			SPDataSourceView spdataSourceView = view as SPDataSourceView;
			if (spdataSourceView != null && spdataSourceView.DataSourceMode == SPDataSourceMode.List)
			{
				splist = spdataSourceView.List;
			}
			else if (spdataSourceView != null && this._xslLvwp != null)
			{
				splist = this._xslLvwp.SPList;
			}
			if (splist != null && spdataSourceView != null)
			{
				XsltListViewWebPart xsltListViewWebPart = this._xslLvwp as XsltListViewWebPart;
				if (xsltListViewWebPart == null || (xsltListViewWebPart != null && !xsltListViewWebPart.HasClientDataSource))
				{
					spdataSourceView.ExecuteSelect(dataSourceSelectArguments, this._aggregateString, false, this._xslLvwp, out splistItem, out splistItemCollection, out array);
				}
				bool flag = xsltListViewWebPart != null && xsltListViewWebPart.InGridFullRender;
				if (splistItem == null && !flag && splistItemCollection != null && (splistItemCollection.HasExternalDataSource || splistItemCollection.Count > 0))
				{
					splistItem = splistItemCollection[0];
				}
				XsltListFormWebPart xsltListFormWebPart = ((spdataSourceView.dfwp != null) ? (spdataSourceView.dfwp as XsltListFormWebPart) : null);
				if (xsltListFormWebPart != null && xsltListFormWebPart.PageType == PAGETYPE.PAGE_NEWFORM)
				{
					splistItem = null;
				}
				OrderedDictionary orderedDictionary;
				if (splistItem != null)
				{
					bool includeHidden = spdataSourceView.IncludeHidden;
					bool useInternalName = spdataSourceView.UseInternalName;
					PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
					orderedDictionary = this.GenerateAugmentedSchema(splistItem, array, includeHidden, useInternalName, propertyDescriptorCollection);
				}
				else
				{
					orderedDictionary = new OrderedDictionary();
				}
				this._dataNavigator = SPListNavigator.GetSPListNavigatorInstance(splist, splistItemCollection, this, orderedDictionary);
			}
			else
			{
				view.Select(dataSourceSelectArguments, new DataSourceViewSelectCallback(this.OnDataSelected));
			}
			return this._dataNavigator;
		}

		// Token: 0x0601BE19 RID: 114201 RVA: 0x009786AC File Offset: 0x009768AC
		private bool ProcessSSO(out string domainName, out string userName, out string password)
		{
			string empty;
			password = (empty = string.Empty);
			string text;
			userName = (text = empty);
			domainName = text;
			try
			{
				if (this._dataSource is ISSOProcessorProvider)
				{
					ISSOProcessorProvider issoprocessorProvider = (ISSOProcessorProvider)this._dataSource;
					return issoprocessorProvider.ProcessSSO(ref domainName, ref userName, ref password);
				}
			}
			catch (NeedSsoCredentialsException)
			{
				throw;
			}
			catch (NeedHybridSsoCredentialsException)
			{
				throw;
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x0601BE1A RID: 114202 RVA: 0x00978728 File Offset: 0x00976928
		public void OnDataSelected(IEnumerable data)
		{
			if (data == null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml("<dsQueryResponse><Rows/></dsQueryResponse>");
				this._dataNavigator = xmlDocument.CreateNavigator();
				return;
			}
			this._dataView = data as DataView;
			if (this._dataView == null)
			{
				ArrayList schema = DataFormWebPart.GetSchema(new PagedDataSource
				{
					DataSource = data
				});
				TabularListNavigator tabularListNavigator = new TabularListNavigator(data, schema, base.ResultRoot, base.ResultRow);
				if (!string.IsNullOrEmpty(this._viewStyleId))
				{
					tabularListNavigator._viewStyleId = this._viewStyleId;
				}
				if (!string.IsNullOrEmpty(this._baseViewId))
				{
					tabularListNavigator._baseViewId = this._baseViewId;
				}
				if (!string.IsNullOrEmpty(this._templateType))
				{
					tabularListNavigator._templateType = this._templateType;
				}
				if (!string.IsNullOrEmpty(this._rowLimit))
				{
					tabularListNavigator._rowLimit = this._rowLimit;
				}
				if (!string.IsNullOrEmpty(this._groupName))
				{
					tabularListNavigator._groupName = this._groupName;
				}
				if (!string.IsNullOrEmpty(this._groupName2))
				{
					tabularListNavigator._groupName2 = this._groupName2;
				}
				this._dataNavigator = tabularListNavigator;
				return;
			}
			this._dataNavigator = new DataTableNavigator(this._dataView, base.ResultRoot, this._originalData);
		}

		// Token: 0x0601BE1B RID: 114203 RVA: 0x00978850 File Offset: 0x00976A50
		protected virtual string ReadOutSchema(XmlTextReader sr)
		{
			return sr.ReadOuterXml();
		}

		// Token: 0x0601BE1C RID: 114204 RVA: 0x00978858 File Offset: 0x00976A58
		private XmlDocument GetDataXMLDom()
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReader xmlReader = XmlReader.Create(base.GetXMLMemoryStream());
			xmlDocument.Load(xmlReader);
			return xmlDocument;
		}

		// Token: 0x0601BE1D RID: 114205 RVA: 0x00978880 File Offset: 0x00976A80
		private void MorphDataTable(DataTable dataTable)
		{
			dataTable.TableName = base.ResultRow;
			for (int i = 0; i < dataTable.Columns.Count; i++)
			{
				DataColumn dataColumn = dataTable.Columns[i];
				dataColumn.ColumnMapping = MappingType.Attribute;
			}
		}

		// Token: 0x0601BE1E RID: 114206 RVA: 0x009788C4 File Offset: 0x00976AC4
		private string GetDataTableXMLString(DataTable schemaTable, bool schema)
		{
			if (schemaTable == null)
			{
				return string.Empty;
			}
			this.MorphDataTable(schemaTable);
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			if (schema)
			{
				schemaTable.WriteXmlSchema(streamWriter);
			}
			else
			{
				schemaTable.WriteXml(streamWriter);
			}
			streamWriter.Flush();
			memoryStream.Position = 0L;
			XmlTextReader xmlTextReader = new XmlTextReader(memoryStream);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			string text = this.ReadOutSchema(xmlTextReader);
			streamWriter.Close();
			return text;
		}

		// Token: 0x0601BE1F RID: 114207 RVA: 0x00978938 File Offset: 0x00976B38
		private string GetSchemaXMLString(Guid guid, string webURL, SPWeb web, ArrayList schemaList)
		{
			if (guid == Guid.Empty || web == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<udc:ConnectionInfo xmlns:udc=\"http://schemas.microsoft.com/data/udc\" Purpose=\"Query\" UDCVersion=\"1.0\" SOAPVersion=\"1.0\">");
			stringBuilder.Append("<udcs:Location xmlns:udcs=\"http://schemas.microsoft.com/data/udc/soap\">STSDataAdapter</udcs:Location>");
			stringBuilder.Append("<udcs:SOAPAction xmlns:udcs=\"http://schemas.microsoft.com/data/udc/soap\">");
			stringBuilder.Append("http://schemas.microsoft.com/sharepoint/dsp/queryRequest</udcs:SOAPAction>");
			stringBuilder.Append("<soap:Body xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">");
			stringBuilder.Append("<dsp:queryRequest xmlns:dsp=\"http://schemas.microsoft.com/sharepoint/dsp\">");
			stringBuilder.Append("<dsp:dsQuery resultContent=\"schemaOnly\" columnMapping=\"attribute\" resultRoot=\"Rows\" resultRow=\"Row\" select=\"/list[@id='");
			stringBuilder.Append(guid.ToString());
			stringBuilder.Append("']\"><dsp:Query><dsp:Fields>");
			if (schemaList.Count == 0)
			{
				stringBuilder.Append("<dsp:AllFields/>");
			}
			else
			{
				for (int i = 0; i < schemaList.Count; i++)
				{
					stringBuilder.Append("<dsp:Field Name=\"");
					stringBuilder.Append(((SchemaFieldInfo)schemaList[i]).fieldName);
					stringBuilder.Append("\"/>");
				}
			}
			stringBuilder.Append("</dsp:Fields></dsp:Query></dsp:dsQuery></dsp:queryRequest></soap:Body>");
			stringBuilder.Append("<soap:Header xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">");
			stringBuilder.Append("<dsp:request xmlns:dsp=\"http://schemas.microsoft.com/sharepoint/dsp\" document=\"content\" method=\"query\"/>");
			if (webURL != null && webURL.Length > 0)
			{
				stringBuilder.Append("<dsp:dataRoot xmlns:dsp=\"http://schemas.microsoft.com/sharepoint/dsp\"><dsp:root>");
				if (webURL.ToLower(Thread.CurrentThread.CurrentCulture) == SPDataSourceView.siteCollectionSymbol)
				{
					stringBuilder.Append(web.Site.RootWeb.Url);
				}
				else
				{
					stringBuilder.Append(webURL);
				}
				stringBuilder.Append("</dsp:root></dsp:dataRoot>");
			}
			stringBuilder.Append("<dsp:versions xmlns:dsp=\"http://schemas.microsoft.com/sharepoint/dsp\">");
			stringBuilder.Append("<dsp:version>1.0</dsp:version></dsp:versions></soap:Header></udc:ConnectionInfo>");
			try
			{
				string text = DataViewWebPart.DSPGetData(stringBuilder.ToString(), web, null);
				int num = text.IndexOf('>');
				int num2 = text.LastIndexOf('<');
				return text.Substring(num + 1, num2 - num - 1);
			}
			catch
			{
			}
			return string.Empty;
		}

		// Token: 0x0601BE20 RID: 114208 RVA: 0x00978B1C File Offset: 0x00976D1C
		protected string GetRealName(string name)
		{
			if (this.IsSeparatorName(name))
			{
				return name.Substring("_x0020_Separator_".Length);
			}
			return name;
		}

		// Token: 0x0601BE21 RID: 114209 RVA: 0x00978B3C File Offset: 0x00976D3C
		protected bool IsSeparatorName(string name)
		{
			if (name != null)
			{
				int num = name.IndexOf("_x0020_Separator_");
				if (num == 0 || num == 1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601BE22 RID: 114210 RVA: 0x00978B62 File Offset: 0x00976D62
		protected virtual bool IsAggregateColumn(string columnName)
		{
			return false;
		}

		// Token: 0x0601BE23 RID: 114211 RVA: 0x00978B68 File Offset: 0x00976D68
		protected int RowCount(DataRowCollection rows)
		{
			int num = 0;
			foreach (object obj in rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = (string)dataRow["ColumnName"];
				if (!this.IsAggregateColumn(text))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0601BE24 RID: 114212 RVA: 0x00978BDC File Offset: 0x00976DDC
		protected void RetrieveDataTable(ref DataTable tbl, ref DataTable schemaTable)
		{
			if (this._dataSource is SqlDataSource)
			{
				try
				{
					SqlDataSource sqlDataSource = this._dataSource as SqlDataSource;
					string text = SPStringUtility.DecodeFriendly(sqlDataSource.SelectCommand);
					XmlDocument xmlDocument = null;
					if (SqlMethods.SqlQueryToXml(text, out xmlDocument))
					{
						SqlMethods.RemoveWhere(xmlDocument);
						SqlMethods.RemoveOrderBy(xmlDocument);
						string text2;
						if (SqlMethods.XmlToSqlQuery(xmlDocument, out text2))
						{
							text = text2;
						}
					}
					string text3 = sqlDataSource.ConnectionString;
					text3 = text3.ToLower(CultureInfo.InvariantCulture);
					text3 = text3.Trim();
					if (text3.IndexOf("provider") == -1)
					{
						text3 = sqlDataSource.ConnectionString + ";Provider=SQLOLEDB;";
					}
					else
					{
						text3 = sqlDataSource.ConnectionString;
					}
					OleDbConnection oleDbConnection = new OleDbConnection(text3);
					oleDbConnection.Open();
					OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader(CommandBehavior.SchemaOnly | CommandBehavior.KeyInfo);
					tbl = oleDbDataReader.GetSchemaTable();
					oleDbDataReader.Close();
					DbProviderFactory factory = DbProviderFactories.GetFactory("System.Data.OleDb");
					schemaTable = new DataTable();
					schemaTable.Locale = CultureInfo.InvariantCulture;
					DbDataAdapter dbDataAdapter = factory.CreateDataAdapter();
					DbCommand dbCommand = factory.CreateCommand();
					dbCommand.Connection = oleDbConnection;
					dbCommand.CommandText = text;
					dbDataAdapter.SelectCommand = dbCommand;
					dbDataAdapter.FillSchema(schemaTable, SchemaType.Source);
					oleDbConnection.Close();
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0601BE25 RID: 114213 RVA: 0x00978D34 File Offset: 0x00976F34
		protected void ReconcileSchema(ref XmlNode domNode, DataTable tbl)
		{
			if (this._dataSource is SqlDataSource && tbl != null)
			{
				try
				{
					XmlNodeList xmlNodeList = domNode.SelectNodes(".//*[local-name()='attribute']");
					if (xmlNodeList.Count == this.RowCount(tbl.Rows))
					{
						int num = 0;
						foreach (object obj in tbl.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (num >= xmlNodeList.Count)
							{
								break;
							}
							XmlElement xmlElement = (XmlElement)xmlNodeList[num];
							string attribute = xmlElement.GetAttribute("name");
							string text = (string)dataRow["BaseColumnName"];
							string text2 = (string)dataRow["ColumnName"];
							if (!this.IsAggregateColumn(text2))
							{
								if (attribute != text)
								{
									xmlElement.SetAttribute("displayName", text);
								}
								xmlElement.SetAttribute("tableName", (string)dataRow["BaseTableName"]);
								num++;
							}
						}
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0601BE26 RID: 114214 RVA: 0x00978E70 File Offset: 0x00977070
		private OrderedDictionary GenerateAugmentedSchema(SPListItem listItem, string[] fieldList, bool includeHidden, bool useInternalName, PropertyDescriptorCollection descriptors)
		{
			SPFieldCollection fields = listItem.Fields;
			if (fieldList == null)
			{
				using (IEnumerator enumerator = fields.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SPField spfield = (SPField)obj;
						if (!includeHidden && SPDataSourceView.IsFieldExcluded(spfield))
						{
							bool flag = false;
							for (int i = 0; i < SingleDataSource.exceptionFieldArray.Length; i++)
							{
								if (SingleDataSource.exceptionFieldArray[i] == spfield.InternalName)
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								continue;
							}
						}
						if (spfield is SPFieldLookup && spfield.ReadOnlyField && !((SPFieldLookup)spfield).IsDependentLookup)
						{
							((SPFieldLookup)spfield).HasPrefix = false;
						}
						string text = (useInternalName ? spfield.InternalName : spfield.Title);
						SPDataSourceViewPropertyDescriptor spdataSourceViewPropertyDescriptor = new SPDataSourceViewPropertyDescriptor(text, SPDataSourceViewResultItem.GetListItemFieldType(fields, listItem, text));
						descriptors.Add(spdataSourceViewPropertyDescriptor);
					}
					goto IL_015D;
				}
			}
			for (int j = 0; j < fieldList.Length; j++)
			{
				SPField fieldByInternalName = fields.GetFieldByInternalName(fieldList[j]);
				if (fieldByInternalName is SPFieldLookup && fieldByInternalName.ReadOnlyField && !((SPFieldLookup)fieldByInternalName).IsDependentLookup)
				{
					((SPFieldLookup)fieldByInternalName).HasPrefix = false;
				}
				string text2 = (useInternalName ? fieldByInternalName.InternalName : fieldByInternalName.Title);
				SPDataSourceViewPropertyDescriptor spdataSourceViewPropertyDescriptor2 = new SPDataSourceViewPropertyDescriptor(text2, SPDataSourceViewResultItem.GetListItemFieldType(fields, listItem, text2));
				descriptors.Add(spdataSourceViewPropertyDescriptor2);
			}
			IL_015D:
			SPDataSource spdataSource = this._dataSource as SPDataSource;
			bool flag2 = spdataSource != null && spdataSource.UseServerDataFormat;
			return DataFormWebPart.GetSchema(fields, listItem, descriptors, this._aggregateList, ref this._groupName, ref this._groupName2, ref this._groupInfo, ref this._groupInfo2, this._xslLvwp, flag2, listItem.ParentList, listItem.HasExternalDataSource);
		}

		// Token: 0x0601BE27 RID: 114215 RVA: 0x00979044 File Offset: 0x00977244
		internal XmlDocument GetXMLDom(ResultContentType eQueryType, SPList list)
		{
			this._splist = list;
			return this.GetXMLDom(eQueryType);
		}

		// Token: 0x0601BE28 RID: 114216 RVA: 0x00979054 File Offset: 0x00977254
		public override XmlDocument GetXMLDom(ResultContentType eQueryType)
		{
			if (this._dataSource == null)
			{
				throw new Exception();
			}
			string text;
			string text2;
			string text3;
			if (!this.ProcessSSO(out text, out text2, out text3))
			{
				return this.GetXMLDomInternal(eQueryType);
			}
			XmlDocument xmlDocument = null;
			try
			{
				WindowsImpersonationContext windowsImpersonationContext = null;
				IntPtr zero = IntPtr.Zero;
				try
				{
					if (!SingleDataSource.LogonUser(text2, text, text3, 8, 0, ref zero))
					{
						Marshal.GetLastWin32Error();
						IDataSourceConsumer.ThrowGenericException();
					}
					WindowsIdentity windowsIdentity = new WindowsIdentity(zero);
					windowsImpersonationContext = windowsIdentity.Impersonate();
					xmlDocument = this.GetXMLDomInternal(eQueryType);
				}
				finally
				{
					if (windowsImpersonationContext != null)
					{
						windowsImpersonationContext.Undo();
					}
					if (zero != IntPtr.Zero)
					{
						SingleDataSource.CloseHandle(zero);
					}
					SqlDataSource sqlDataSource = this._dataSource as SqlDataSource;
					if (sqlDataSource != null && this._connectionString != null)
					{
						sqlDataSource.ConnectionString = this._connectionString;
					}
				}
			}
			catch
			{
				throw;
			}
			return xmlDocument;
		}

		// Token: 0x0601BE29 RID: 114217 RVA: 0x00979134 File Offset: 0x00977334
		protected XmlDocument GetXMLDomInternal(ResultContentType eQueryType)
		{
			if (!(this._dataSource is SPDataSource))
			{
				base.ResultRoot = SingleDataSource.GenericResultRoot;
			}
			if (this._dataSource is SqlDataSource)
			{
				SqlDataSource sqlDataSource = this._dataSource as SqlDataSource;
				sqlDataSource.DataSourceMode = SqlDataSourceMode.DataSet;
				DataSourceSelectArguments dataSourceSelectArguments = new DataSourceSelectArguments();
				sqlDataSource.SelectCommand = SPStringUtility.DecodeFriendly(sqlDataSource.SelectCommand);
				IEnumerable enumerable = sqlDataSource.Select(dataSourceSelectArguments);
				if (enumerable is DataView)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<");
					stringBuilder.Append("dsQueryResponse");
					stringBuilder.Append(">\n");
					DataTable dataTable = null;
					DataTable dataTable2 = null;
					this.RetrieveDataTable(ref dataTable, ref dataTable2);
					if (eQueryType != ResultContentType.DataOnly)
					{
						stringBuilder.Append(this.GetDataTableXMLString(dataTable2, true));
					}
					stringBuilder.Append("</");
					stringBuilder.Append("dsQueryResponse");
					stringBuilder.Append(">\n");
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.LoadXml(stringBuilder.ToString());
					XmlNode documentElement = xmlDocument.DocumentElement;
					this.ReconcileSchema(ref documentElement, dataTable);
					if (eQueryType != ResultContentType.SchemaOnly)
					{
						XmlDocument dataXMLDom = this.GetDataXMLDom();
						foreach (object obj in dataXMLDom.DocumentElement.ChildNodes)
						{
							XmlNode xmlNode = (XmlNode)obj;
							XmlNode xmlNode2 = xmlDocument.ImportNode(xmlNode, true);
							documentElement.AppendChild(xmlNode2);
						}
					}
					return xmlDocument;
				}
			}
			else if (this._dataSource is AggregateDataSource)
			{
				(this._dataSource as AggregateDataSource).IsSynchronous = string.Empty;
				HierarchicalDataSourceView hierarchicalView = (this._dataSource as IHierarchicalDataSource).GetHierarchicalView(string.Empty);
				if (hierarchicalView is AggregateDataSourceView)
				{
					return (hierarchicalView as AggregateDataSourceView).GetAggregateXmlDocument(eQueryType);
				}
			}
			else if (this._dataSource is SPDataSource && this._httpContext != null)
			{
				string text = null;
				SPDataSource spdataSource = this._dataSource as SPDataSource;
				SPWeb spweb;
				if (this._xslLvwp != null && this._xslLvwp.SPList != null)
				{
					spweb = this._xslLvwp.SPList.ParentWeb;
					SPWeb contextWeb = SPControl.GetContextWeb(this._httpContext);
					if (contextWeb != null && spweb.ID != contextWeb.ID)
					{
						text = spweb.Url;
					}
				}
				else
				{
					spweb = SPControl.GetContextWeb(this._httpContext);
				}
				if (spweb == null)
				{
					return null;
				}
				if (text == null)
				{
					text = spdataSource.WebURL;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("<");
				stringBuilder2.Append("dsQueryResponse");
				stringBuilder2.Append(">\n");
				bool flag = false;
				if (eQueryType != ResultContentType.DataOnly && spdataSource.ListGuid != Guid.Empty && (spdataSource.DataSourceMode == SPDataSourceMode.List || spdataSource.DataSourceMode == SPDataSourceMode.ListItem))
				{
					stringBuilder2.Append(this.GetSchemaXMLString(spdataSource.ListGuid, text, spweb, new ArrayList()));
					flag = true;
				}
				stringBuilder2.Append("</");
				stringBuilder2.Append("dsQueryResponse");
				stringBuilder2.Append(">\n");
				XmlDocument xmlDocument2 = new XmlDocument();
				xmlDocument2.LoadXml(stringBuilder2.ToString());
				XmlNode documentElement2 = xmlDocument2.DocumentElement;
				if (flag && this._splist != null)
				{
					XmlNode xmlNode3 = null;
					foreach (object obj2 in this._splist.Fields)
					{
						SPField spfield = (SPField)obj2;
						SPFieldLookup spfieldLookup = spfield as SPFieldLookup;
						if (spfieldLookup != null && spfieldLookup.isProjectedField)
						{
							if (xmlNode3 == null)
							{
								XmlNode xmlNode4 = documentElement2.SelectSingleNode("//*[local-name()='element' and @name='Row']");
								if (xmlNode4 != null)
								{
									xmlNode3 = xmlNode4.FirstChild;
									if (xmlNode3 != null && xmlNode3.LocalName != "complexType")
									{
										xmlNode3 = null;
									}
								}
							}
							if (xmlNode3 != null)
							{
								XmlNode xmlNode5 = xmlDocument2.CreateElement(xmlNode3.Prefix, "attribute", xmlNode3.NamespaceURI);
								XmlAttribute xmlAttribute = xmlDocument2.CreateAttribute("name");
								xmlAttribute.Value = spfield.InternalName;
								xmlNode5.Attributes.SetNamedItem(xmlAttribute);
								XmlAttribute xmlAttribute2 = xmlDocument2.CreateAttribute("type");
								xmlAttribute2.Value = "x:string";
								xmlNode5.Attributes.SetNamedItem(xmlAttribute2);
								XmlAttribute xmlAttribute3 = xmlDocument2.CreateAttribute("d", "displayName", "http://schemas.microsoft.com/sharepoint/dsp");
								xmlAttribute3.Value = spfield.Title;
								xmlNode5.Attributes.SetNamedItem(xmlAttribute3);
								XmlAttribute xmlAttribute4 = xmlDocument2.CreateAttribute("d", "filterSupport", "http://schemas.microsoft.com/sharepoint/dsp");
								xmlAttribute4.Value = "IsNull;IsNotNull;Eq;Neq;Lt;Gt;Leq;Geq;";
								xmlNode5.Attributes.SetNamedItem(xmlAttribute4);
								xmlNode3.AppendChild(xmlNode5);
							}
						}
					}
				}
				if (eQueryType != ResultContentType.SchemaOnly)
				{
					XmlDocument dataXMLDom2 = this.GetDataXMLDom();
					foreach (object obj3 in dataXMLDom2.DocumentElement.ChildNodes)
					{
						XmlNode xmlNode6 = (XmlNode)obj3;
						XmlNode xmlNode7 = xmlDocument2.ImportNode(xmlNode6, true);
						documentElement2.AppendChild(xmlNode7);
					}
					foreach (object obj4 in dataXMLDom2.DocumentElement.Attributes)
					{
						XmlNode xmlNode8 = (XmlNode)obj4;
						XmlNode xmlNode9 = xmlDocument2.ImportNode(xmlNode8, true);
						documentElement2.Attributes.SetNamedItem(xmlNode9);
					}
				}
				return xmlDocument2;
			}
			else if (this._dataSource is SPWorkflowDataSource)
			{
				SPWorkflowDataSourceView spworkflowDataSourceView = this._dataSource.GetView(string.Empty) as SPWorkflowDataSourceView;
				if (spworkflowDataSourceView != null)
				{
					DataSourceSelectArguments dataSourceSelectArguments2 = new DataSourceSelectArguments();
					spworkflowDataSourceView.Select(dataSourceSelectArguments2, new DataSourceViewSelectCallback(this.OnDataSelected));
					XmlDocument xmlDocument3 = new XmlDocument();
					StringBuilder stringBuilder3 = new StringBuilder();
					stringBuilder3.Append("<");
					stringBuilder3.Append("dsQueryResponse");
					stringBuilder3.Append(">\n");
					stringBuilder3.Append(this._dataNavigator.InnerXml);
					if (eQueryType != ResultContentType.DataOnly)
					{
						stringBuilder3.Append(spworkflowDataSourceView.GetSchema());
					}
					stringBuilder3.Append("</");
					stringBuilder3.Append("dsQueryResponse");
					stringBuilder3.Append(">\n");
					xmlDocument3.LoadXml(stringBuilder3.ToString());
					return xmlDocument3;
				}
			}
			else
			{
				if (this._dataSource is IHierarchicalDataSource)
				{
					return DataFormWebPart.GetHierarchicalDocument((IHierarchicalDataSource)this._dataSource);
				}
				DataSourceView view = this._dataSource.GetView(string.Empty);
				if (view != null)
				{
					DataSourceSelectArguments dataSourceSelectArguments3 = new DataSourceSelectArguments();
					view.Select(dataSourceSelectArguments3, new DataSourceViewSelectCallback(this.OnDataSelected));
					if (this._dataView != null)
					{
						StringBuilder stringBuilder4 = new StringBuilder();
						stringBuilder4.Append("<");
						stringBuilder4.Append("dsQueryResponse");
						stringBuilder4.Append(">\n");
						if (eQueryType != ResultContentType.DataOnly)
						{
							stringBuilder4.Append(this.GetDataTableXMLString(this._dataView.Table, true));
						}
						stringBuilder4.Append("</");
						stringBuilder4.Append("dsQueryResponse");
						stringBuilder4.Append(">\n");
						if (this._xslLvwp != null && this._xslLvwp.SPList.DataSource != null)
						{
							stringBuilder4.Replace(SingleDataSource.GenericResultRoot, SingleDataSource.ListResultRoot);
						}
						XmlDocument xmlDocument4 = new XmlDocument();
						xmlDocument4.LoadXml(stringBuilder4.ToString());
						XmlNode documentElement3 = xmlDocument4.DocumentElement;
						if (eQueryType != ResultContentType.SchemaOnly)
						{
							XmlDocument dataXMLDom3 = this.GetDataXMLDom();
							foreach (object obj5 in dataXMLDom3.DocumentElement.ChildNodes)
							{
								XmlNode xmlNode10 = (XmlNode)obj5;
								XmlNode xmlNode11 = xmlDocument4.ImportNode(xmlNode10, true);
								documentElement3.AppendChild(xmlNode11);
							}
						}
						return xmlDocument4;
					}
					return this.GetDataXMLDom();
				}
			}
			return null;
		}

		// Token: 0x04017543 RID: 95555
		protected const string separatorStr = "_x0020_Separator_";

		// Token: 0x04017544 RID: 95556
		protected const string separatorColumn = " Separator_";

		// Token: 0x04017545 RID: 95557
		public static readonly string ListResultRoot = "Rows";

		// Token: 0x04017546 RID: 95558
		public static readonly string GenericResultRoot = "NewDataSet";

		// Token: 0x04017547 RID: 95559
		protected IDataSource _dataSource;

		// Token: 0x04017548 RID: 95560
		protected bool _originalData;

		// Token: 0x04017549 RID: 95561
		protected DataView _dataView;

		// Token: 0x0401754A RID: 95562
		private SPList _splist;

		// Token: 0x0401754B RID: 95563
		private XPathNavigator _dataNavigator;

		// Token: 0x0401754C RID: 95564
		private HttpContext _httpContext = HttpContext.Current;

		// Token: 0x0401754D RID: 95565
		protected string _connectionString;

		// Token: 0x0401754E RID: 95566
		internal int _fieldIndex;

		// Token: 0x0401754F RID: 95567
		internal string _viewStyleId;

		// Token: 0x04017550 RID: 95568
		internal string _baseViewId;

		// Token: 0x04017551 RID: 95569
		internal string _templateType;

		// Token: 0x04017552 RID: 95570
		internal string _rowLimit;

		// Token: 0x04017553 RID: 95571
		internal string _aggregateString;

		// Token: 0x04017554 RID: 95572
		internal List<Pair> _aggregateList;

		// Token: 0x04017555 RID: 95573
		internal string _groupName;

		// Token: 0x04017556 RID: 95574
		internal string _groupName2;

		// Token: 0x04017557 RID: 95575
		internal SchemaFieldInfo _groupInfo;

		// Token: 0x04017558 RID: 95576
		internal SchemaFieldInfo _groupInfo2;

		// Token: 0x04017559 RID: 95577
		internal BaseXsltListWebPart _xslLvwp;

		// Token: 0x0401755A RID: 95578
		internal VirtualAttributeMode _resourceMode;

		// Token: 0x0401755B RID: 95579
		internal string _localizeString;

		// Token: 0x0401755C RID: 95580
		internal string _localizeResource;

		// Token: 0x0401755D RID: 95581
		internal SchemaFieldInfo _fieldInfo;

		// Token: 0x0401755E RID: 95582
		protected ArrayList _fieldArray;

		// Token: 0x0401755F RID: 95583
		internal Pair indexDispEx;

		// Token: 0x04017560 RID: 95584
		private int[] indexArray;

		// Token: 0x04017561 RID: 95585
		private static string[] attributeNameArray = new string[]
		{
			"File_x0020_Type.url", "File_x0020_Type.progid", "", "HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon", "HTML_x0020_File_x0020_Type", "serverurl.progid", "CheckoutUser.id", "", "", "IsCheckedoutToLocal",
			"PermMask", "IconOverlay.mapico", "IconOverlay.mapoly"
		};

		// Token: 0x04017562 RID: 95586
		internal Dictionary<string, string> localizedStrings = new Dictionary<string, string>();

		// Token: 0x04017563 RID: 95587
		internal static string[] exceptionFieldArray = new string[] { "Created_x0020_Date", "File_x0020_Type", "PermMask", "FSObjType", "FileLeafRef" };
	}
}
