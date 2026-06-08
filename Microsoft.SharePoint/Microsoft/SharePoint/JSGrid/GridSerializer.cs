using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.JScript;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C3C RID: 7228
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class GridSerializer : IJsonSerializable, IHierarchyQueryable
	{
		// Token: 0x17005758 RID: 22360
		// (get) Token: 0x06011E5A RID: 73306 RVA: 0x006E5D15 File Offset: 0x006E3F15
		// (set) Token: 0x06011E5B RID: 73307 RVA: 0x006E5D1D File Offset: 0x006E3F1D
		public string GroupingRecordKeyPrefix { get; set; }

		// Token: 0x17005759 RID: 22361
		// (get) Token: 0x06011E5C RID: 73308 RVA: 0x006E5D26 File Offset: 0x006E3F26
		// (set) Token: 0x06011E5D RID: 73309 RVA: 0x006E5D2E File Offset: 0x006E3F2E
		public string GanttBarStyleIdsColumnName { get; set; }

		// Token: 0x1700575A RID: 22362
		// (get) Token: 0x06011E5E RID: 73310 RVA: 0x006E5D37 File Offset: 0x006E3F37
		// (set) Token: 0x06011E5F RID: 73311 RVA: 0x006E5D3F File Offset: 0x006E3F3F
		public string GridRowStyleIdColumnName { get; set; }

		// Token: 0x1700575B RID: 22363
		// (get) Token: 0x06011E60 RID: 73312 RVA: 0x006E5D48 File Offset: 0x006E3F48
		// (set) Token: 0x06011E61 RID: 73313 RVA: 0x006E5D50 File Offset: 0x006E3F50
		public string GroupingDescendantCountColumnName { get; set; }

		// Token: 0x1700575C RID: 22364
		// (get) Token: 0x06011E62 RID: 73314 RVA: 0x006E5D59 File Offset: 0x006E3F59
		// (set) Token: 0x06011E63 RID: 73315 RVA: 0x006E5D61 File Offset: 0x006E3F61
		public string GroupingOutlineLevelColumnName { get; set; }

		// Token: 0x1700575D RID: 22365
		// (get) Token: 0x06011E64 RID: 73316 RVA: 0x006E5D6A File Offset: 0x006E3F6A
		// (set) Token: 0x06011E65 RID: 73317 RVA: 0x006E5D72 File Offset: 0x006E3F72
		public string GroupingParentKeyColumnName { get; set; }

		// Token: 0x1700575E RID: 22366
		// (get) Token: 0x06011E66 RID: 73318 RVA: 0x006E5D7B File Offset: 0x006E3F7B
		// (set) Token: 0x06011E67 RID: 73319 RVA: 0x006E5D83 File Offset: 0x006E3F83
		public string HierarchyDescendantCountColumnName { get; set; }

		// Token: 0x1700575F RID: 22367
		// (get) Token: 0x06011E68 RID: 73320 RVA: 0x006E5D8C File Offset: 0x006E3F8C
		// (set) Token: 0x06011E69 RID: 73321 RVA: 0x006E5D94 File Offset: 0x006E3F94
		public string HierarchyOutlineLevelColumnName { get; set; }

		// Token: 0x17005760 RID: 22368
		// (get) Token: 0x06011E6A RID: 73322 RVA: 0x006E5D9D File Offset: 0x006E3F9D
		// (set) Token: 0x06011E6B RID: 73323 RVA: 0x006E5DA5 File Offset: 0x006E3FA5
		public string RecordEditModeColumnName { get; set; }

		// Token: 0x17005761 RID: 22369
		// (get) Token: 0x06011E6C RID: 73324 RVA: 0x006E5DAE File Offset: 0x006E3FAE
		// (set) Token: 0x06011E6D RID: 73325 RVA: 0x006E5DB6 File Offset: 0x006E3FB6
		internal bool SharePointGrid
		{
			get
			{
				return this._bSharePointGrid;
			}
			set
			{
				this._bSharePointGrid = value;
			}
		}

		// Token: 0x17005762 RID: 22370
		// (get) Token: 0x06011E6E RID: 73326 RVA: 0x006E5DBF File Offset: 0x006E3FBF
		// (set) Token: 0x06011E6F RID: 73327 RVA: 0x006E5DC7 File Offset: 0x006E3FC7
		public bool DisableRecordKeyHash { get; set; }

		// Token: 0x17005763 RID: 22371
		// (get) Token: 0x06011E70 RID: 73328 RVA: 0x006E5DD0 File Offset: 0x006E3FD0
		// (set) Token: 0x06011E71 RID: 73329 RVA: 0x006E5DD8 File Offset: 0x006E3FD8
		public uint? RememberedRecordKeyHash { get; set; }

		// Token: 0x17005764 RID: 22372
		// (get) Token: 0x06011E72 RID: 73330 RVA: 0x006E5DE1 File Offset: 0x006E3FE1
		// (set) Token: 0x06011E73 RID: 73331 RVA: 0x006E5DE9 File Offset: 0x006E3FE9
		public string HierarchyParentKeyColumnName { get; private set; }

		// Token: 0x17005765 RID: 22373
		// (get) Token: 0x06011E74 RID: 73332 RVA: 0x006E5DF2 File Offset: 0x006E3FF2
		// (set) Token: 0x06011E75 RID: 73333 RVA: 0x006E5DFA File Offset: 0x006E3FFA
		public string HierarchyOutlineTextColumnName { get; private set; }

		// Token: 0x17005766 RID: 22374
		// (get) Token: 0x06011E76 RID: 73334 RVA: 0x006E5E03 File Offset: 0x006E4003
		// (set) Token: 0x06011E77 RID: 73335 RVA: 0x006E5E0B File Offset: 0x006E400B
		public string GanttDependentsColumnName { get; private set; }

		// Token: 0x17005767 RID: 22375
		// (get) Token: 0x06011E78 RID: 73336 RVA: 0x006E5E14 File Offset: 0x006E4014
		// (set) Token: 0x06011E79 RID: 73337 RVA: 0x006E5E1C File Offset: 0x006E401C
		public IEnumerable<string> AutoFilterColumnKeys { get; set; }

		// Token: 0x17005768 RID: 22376
		// (get) Token: 0x06011E7A RID: 73338 RVA: 0x006E5E25 File Offset: 0x006E4025
		public static string StringPropTypeId
		{
			get
			{
				return "String";
			}
		}

		// Token: 0x17005769 RID: 22377
		// (get) Token: 0x06011E7B RID: 73339 RVA: 0x006E5E2C File Offset: 0x006E402C
		// (set) Token: 0x06011E7C RID: 73340 RVA: 0x006E5E34 File Offset: 0x006E4034
		public string KeyColumnName { get; private set; }

		// Token: 0x1700576A RID: 22378
		// (get) Token: 0x06011E7D RID: 73341 RVA: 0x006E5E3D File Offset: 0x006E403D
		// (set) Token: 0x06011E7E RID: 73342 RVA: 0x006E5E45 File Offset: 0x006E4045
		public CultureInfo LocaleCulture { get; set; }

		// Token: 0x1700576B RID: 22379
		// (get) Token: 0x06011E7F RID: 73343 RVA: 0x006E5E4E File Offset: 0x006E404E
		// (set) Token: 0x06011E80 RID: 73344 RVA: 0x006E5E56 File Offset: 0x006E4056
		public string RowFilter { get; set; }

		// Token: 0x1700576C RID: 22380
		// (get) Token: 0x06011E81 RID: 73345 RVA: 0x006E5E5F File Offset: 0x006E405F
		// (set) Token: 0x06011E82 RID: 73346 RVA: 0x006E5E67 File Offset: 0x006E4067
		public IDictionary<string, string> RowAutoFilter { get; set; }

		// Token: 0x1700576D RID: 22381
		// (get) Token: 0x06011E83 RID: 73347 RVA: 0x006E5E70 File Offset: 0x006E4070
		// (set) Token: 0x06011E84 RID: 73348 RVA: 0x006E5E78 File Offset: 0x006E4078
		public SerializeMode Mode { get; set; }

		// Token: 0x1700576E RID: 22382
		// (get) Token: 0x06011E85 RID: 73349 RVA: 0x006E5E81 File Offset: 0x006E4081
		// (set) Token: 0x06011E86 RID: 73350 RVA: 0x006E5E89 File Offset: 0x006E4089
		public PagingFilter PagingFilter { get; set; }

		// Token: 0x1700576F RID: 22383
		// (get) Token: 0x06011E87 RID: 73351 RVA: 0x006E5E92 File Offset: 0x006E4092
		// (set) Token: 0x06011E88 RID: 73352 RVA: 0x006E5E9A File Offset: 0x006E409A
		public Action<DataTable> PostProcess { get; set; }

		// Token: 0x17005770 RID: 22384
		// (get) Token: 0x06011E89 RID: 73353 RVA: 0x006E5EA3 File Offset: 0x006E40A3
		// (set) Token: 0x06011E8A RID: 73354 RVA: 0x006E5EAB File Offset: 0x006E40AB
		public Func<IEnumerable<object>, SliceUpdate> PostSliceFieldAppender { get; set; }

		// Token: 0x17005771 RID: 22385
		// (get) Token: 0x06011E8B RID: 73355 RVA: 0x006E5EB4 File Offset: 0x006E40B4
		// (set) Token: 0x06011E8C RID: 73356 RVA: 0x006E5EBC File Offset: 0x006E40BC
		public FieldOrderCollection SortedColumns { get; set; }

		// Token: 0x17005772 RID: 22386
		// (get) Token: 0x06011E8D RID: 73357 RVA: 0x006E5EC5 File Offset: 0x006E40C5
		public IDictionary<string, object> AdditionalParams
		{
			get
			{
				if (this._additionalParams == null)
				{
					this._additionalParams = new Dictionary<string, object>();
				}
				return this._additionalParams;
			}
		}

		// Token: 0x17005773 RID: 22387
		// (get) Token: 0x06011E8E RID: 73358 RVA: 0x006E5EE0 File Offset: 0x006E40E0
		public IDictionary<string, CellStyle> CellStyles
		{
			get
			{
				if (this._cellStyles == null)
				{
					this._cellStyles = new Dictionary<string, CellStyle>();
				}
				return this._cellStyles;
			}
		}

		// Token: 0x17005774 RID: 22388
		// (get) Token: 0x06011E8F RID: 73359 RVA: 0x006E5EFB File Offset: 0x006E40FB
		private bool IsGanttEnabled
		{
			get
			{
				return this._ganttInfo != null;
			}
		}

		// Token: 0x17005775 RID: 22389
		// (get) Token: 0x06011E90 RID: 73360 RVA: 0x006E5F09 File Offset: 0x006E4109
		public bool IsHierarchyEnabled
		{
			get
			{
				return this._isHierarchyEnabled;
			}
		}

		// Token: 0x17005776 RID: 22390
		// (get) Token: 0x06011E91 RID: 73361 RVA: 0x006E5F11 File Offset: 0x006E4111
		public bool IsGroupingEnabled
		{
			get
			{
				return this._groupedColumns != null && this._groupedColumns.Any<FieldOrder>();
			}
		}

		// Token: 0x17005777 RID: 22391
		// (get) Token: 0x06011E92 RID: 73362 RVA: 0x006E5F28 File Offset: 0x006E4128
		public bool IsGanttJavaScriptRequired
		{
			get
			{
				return this._ganttReserved || this.IsGanttEnabled;
			}
		}

		// Token: 0x17005778 RID: 22392
		// (get) Token: 0x06011E93 RID: 73363 RVA: 0x006E5F3A File Offset: 0x006E413A
		// (set) Token: 0x06011E94 RID: 73364 RVA: 0x006E5F42 File Offset: 0x006E4142
		public PaneLayout PaneLayout { get; set; }

		// Token: 0x17005779 RID: 22393
		// (get) Token: 0x06011E95 RID: 73365 RVA: 0x006E5F4B File Offset: 0x006E414B
		// (set) Token: 0x06011E96 RID: 73366 RVA: 0x006E5F53 File Offset: 0x006E4153
		public string MultiValueSeparator
		{
			get
			{
				return this._listSeparator;
			}
			set
			{
				this._listSeparator = value;
			}
		}

		// Token: 0x1700577A RID: 22394
		// (get) Token: 0x06011E97 RID: 73367 RVA: 0x006E5F5C File Offset: 0x006E415C
		// (set) Token: 0x06011E98 RID: 73368 RVA: 0x006E5F64 File Offset: 0x006E4164
		public IEnumerable<GridField> GridFields
		{
			get
			{
				return this._fields;
			}
			set
			{
				this._fields = value;
				this._fieldMap = null;
			}
		}

		// Token: 0x1700577B RID: 22395
		// (get) Token: 0x06011E99 RID: 73369 RVA: 0x006E5F74 File Offset: 0x006E4174
		// (set) Token: 0x06011E9A RID: 73370 RVA: 0x006E5F7C File Offset: 0x006E417C
		public bool IncludeNonGridFields { get; set; }

		// Token: 0x1700577C RID: 22396
		// (get) Token: 0x06011E9B RID: 73371 RVA: 0x006E5F90 File Offset: 0x006E4190
		public IDictionary<string, GridField> GridFieldMap
		{
			get
			{
				if (this._fieldMap == null && this.GridFields != null)
				{
					this._fieldMap = this.GridFields.ToDictionary<GridField, string>((GridField fld) => fld.FieldKey);
				}
				return this._fieldMap;
			}
		}

		// Token: 0x1700577D RID: 22397
		// (get) Token: 0x06011E9C RID: 73372 RVA: 0x006E5FE1 File Offset: 0x006E41E1
		// (set) Token: 0x06011E9D RID: 73373 RVA: 0x006E5FE9 File Offset: 0x006E41E9
		public IEnumerable<GridColumn> GridColumns
		{
			get
			{
				return this._columns;
			}
			set
			{
				this._columns = value;
				this._columnMap = null;
			}
		}

		// Token: 0x1700577E RID: 22398
		// (get) Token: 0x06011E9E RID: 73374 RVA: 0x006E6004 File Offset: 0x006E4204
		public IDictionary<string, GridColumn> GridColumnMap
		{
			get
			{
				if (this._columnMap == null && this.GridColumns != null)
				{
					this._columnMap = this.GridColumns.ToDictionary<GridColumn, string>((GridColumn col) => col.ColumnKey);
				}
				return this._columnMap;
			}
		}

		// Token: 0x1700577F RID: 22399
		// (get) Token: 0x06011E9F RID: 73375 RVA: 0x006E6055 File Offset: 0x006E4255
		public IEnumerable<PivotedGridColumn> PivotedGridColumns
		{
			get
			{
				return this._pivotedColumns;
			}
		}

		// Token: 0x17005780 RID: 22400
		// (get) Token: 0x06011EA0 RID: 73376 RVA: 0x006E605D File Offset: 0x006E425D
		// (set) Token: 0x06011EA1 RID: 73377 RVA: 0x006E6065 File Offset: 0x006E4265
		public KeyDeserializer KeyDeserializer { get; set; }

		// Token: 0x17005781 RID: 22401
		// (get) Token: 0x06011EA2 RID: 73378 RVA: 0x006E606E File Offset: 0x006E426E
		public GanttStyleInfo GanttStyleInfo
		{
			get
			{
				return this._ganttStyleInfo;
			}
		}

		// Token: 0x17005782 RID: 22402
		// (get) Token: 0x06011EA3 RID: 73379 RVA: 0x006E6084 File Offset: 0x006E4284
		protected IDictionary<object, DataRow> Index
		{
			get
			{
				if (this._index == null)
				{
					this._index = this._sourceTable.Rows.OfType<DataRow>().ToDictionary<DataRow, object>((DataRow dr) => dr[this.KeyColumnName]);
				}
				return this._index;
			}
		}

		// Token: 0x17005783 RID: 22403
		// (get) Token: 0x06011EA4 RID: 73380 RVA: 0x006E60CD File Offset: 0x006E42CD
		public IDictionary<Type, JsonEncoder> JsonEncoders
		{
			get
			{
				if (this._jsonEncoders == null)
				{
					this._jsonEncoders = new Dictionary<Type, JsonEncoder>();
				}
				return this._jsonEncoders;
			}
		}

		// Token: 0x17005784 RID: 22404
		// (get) Token: 0x06011EA5 RID: 73381 RVA: 0x006E60E8 File Offset: 0x006E42E8
		// (set) Token: 0x06011EA6 RID: 73382 RVA: 0x006E60F0 File Offset: 0x006E42F0
		public object BottomRecordKey { get; set; }

		// Token: 0x17005785 RID: 22405
		// (get) Token: 0x06011EA7 RID: 73383 RVA: 0x006E60F9 File Offset: 0x006E42F9
		// (set) Token: 0x06011EA8 RID: 73384 RVA: 0x006E6101 File Offset: 0x006E4301
		public bool EnableAutoFilterEntryGeneration { get; set; }

		// Token: 0x06011EA9 RID: 73385 RVA: 0x006E610C File Offset: 0x006E430C
		public GridSerializer(SerializeMode mode, DataTable externalSourceTable, string keyColumnName, FieldOrderCollection sortedColumns, IEnumerable<GridField> gridFields, IEnumerable<GridColumn> gridColumns)
		{
			if (string.IsNullOrEmpty(keyColumnName))
			{
				throw new ArgumentNullException("keyColumnName");
			}
			if (sortedColumns == null)
			{
				throw new ArgumentNullException("sortedColumns");
			}
			if (gridFields == null)
			{
				throw new ArgumentNullException("gridFields");
			}
			this.StoreSourceTable(externalSourceTable);
			this.GroupingRecordKeyPrefix = "grp_";
			this.GanttBarStyleIdsColumnName = "_GANTTBARSTYLEIDS";
			this.GridRowStyleIdColumnName = "_GRIDROWSTYLEID";
			this.GroupingDescendantCountColumnName = "_GRPDESC";
			this.GroupingOutlineLevelColumnName = "_GRPLVL";
			this.GroupingParentKeyColumnName = "_GRPPAR";
			this.HierarchyDescendantCountColumnName = "_HIERDESC";
			this.HierarchyOutlineLevelColumnName = "_HIERLEVEL";
			this.RecordEditModeColumnName = "_EDITMODE";
			this.Mode = mode;
			this.KeyColumnName = keyColumnName;
			this.SortedColumns = this.ValidateOrderCollection(sortedColumns);
			this.GridFields = gridFields;
			this.GridColumns = gridColumns;
			this.PaneLayout = PaneLayout.GridOnly;
			this.LocaleCulture = CultureInfo.CurrentCulture;
		}

		// Token: 0x06011EAA RID: 73386 RVA: 0x006E6258 File Offset: 0x006E4458
		private FieldOrderCollection ValidateOrderCollection(FieldOrderCollection fields)
		{
			if (this._bSharePointGrid)
			{
				return fields;
			}
			IEnumerable<FieldOrder> enumerable = fields.Where<FieldOrder>((FieldOrder fieldOrder) => !this._sourceTable.Columns.Contains(fieldOrder.FieldKey));
			foreach (FieldOrder fieldOrder2 in enumerable)
			{
				ULS.SendTraceTag(1718104683U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Tried to sort by column {0} when it was not present.", new object[] { fieldOrder2.FieldKey });
			}
			return new FieldOrderCollection(fields.Where<FieldOrder>((FieldOrder fieldOrder) => this._sourceTable.Columns.Contains(fieldOrder.FieldKey)));
		}

		// Token: 0x06011EAB RID: 73387 RVA: 0x006E62F0 File Offset: 0x006E44F0
		private void StoreSourceTable(DataTable externalSourceTable)
		{
			this._sourceTable = externalSourceTable;
			if (this._sourceTable == null)
			{
				this._sourceTable = new DataTable();
				this._sourceTable.Locale = CultureInfo.InvariantCulture;
			}
			if (this._sourceTable.DataSet != null || (this._sourceTable.Constraints != null && this._sourceTable.Constraints.Count != 0))
			{
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				foreach (object obj in this._sourceTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					DataColumn dataColumn2 = new DataColumn(dataColumn.ColumnName, dataColumn.DataType);
					if (dataColumn.DataType == typeof(DateTime))
					{
						dataColumn2.DateTimeMode = dataColumn.DateTimeMode;
					}
					dataTable.Columns.Add(dataColumn2);
				}
				foreach (object obj2 in this._sourceTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2.ItemArray = (object[])dataRow.ItemArray.Clone();
					dataTable.Rows.Add(dataRow2);
				}
				this._sourceTable = dataTable;
			}
			foreach (object obj3 in this._sourceTable.Columns)
			{
				DataColumn dataColumn3 = (DataColumn)obj3;
				dataColumn3.AllowDBNull = true;
				dataColumn3.ReadOnly = false;
			}
		}

		// Token: 0x06011EAC RID: 73388 RVA: 0x006E64DC File Offset: 0x006E46DC
		public static int DefaultCompare(object left, object right, bool strict)
		{
			IComparable comparable = left as IComparable;
			if (comparable != null)
			{
				try
				{
					return comparable.CompareTo(right);
				}
				catch (ArgumentException ex)
				{
					throw new InvalidOperationException(SPResource.GetString("JSGrid_ComparedDifferentTypes", new object[0]), ex);
				}
			}
			if (left != null)
			{
				throw new InvalidOperationException(SPResource.GetString("JSGrid_ComparedTypesMustImplementIComparable", new object[0]));
			}
			if (right == null)
			{
				return 0;
			}
			return -1;
		}

		// Token: 0x06011EAD RID: 73389 RVA: 0x006E655C File Offset: 0x006E475C
		public void RestoreHierarchyState(string originalStateAsJson)
		{
			GridSerializer.HierarchyState hierarchyState = null;
			if (!string.IsNullOrEmpty(originalStateAsJson))
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(GridSerializer.HierarchyState));
				using (XmlDictionaryReader xmlDictionaryReader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(originalStateAsJson), new XmlDictionaryReaderQuotas()))
				{
					hierarchyState = (GridSerializer.HierarchyState)dataContractJsonSerializer.ReadObject(xmlDictionaryReader, false);
				}
				if (this.KeyDeserializer != null)
				{
					hierarchyState.recordKeys = hierarchyState.recordKeys.Select<object, object>((object key) => this.KeyDeserializer(key.ToString())).ToList<object>();
				}
			}
			this._hierarchyExpandLevel = null;
			this._hierarchyStateKeys = ((hierarchyState != null) ? hierarchyState.recordKeys : null);
		}

		// Token: 0x06011EAE RID: 73390 RVA: 0x006E6614 File Offset: 0x006E4814
		public void SetHierarchyStateExpandedToLevel(uint level)
		{
			this._hierarchyStateKeys = null;
			this._hierarchyExpandLevel = new uint?(level);
		}

		// Token: 0x06011EAF RID: 73391 RVA: 0x006E6629 File Offset: 0x006E4829
		public void EnableIncrementalChanges(ObjectBuilderFromLocalized objectBuilder)
		{
			this._objectBuilder = objectBuilder;
			this._localChanges = new List<Change>();
			this._postViewIndexRelatedChanges = new List<Update>();
		}

		// Token: 0x06011EB0 RID: 73392 RVA: 0x006E6648 File Offset: 0x006E4848
		public void ApplyIncrementalChanges(IEnumerable<Change> changes)
		{
			this._localChanges.AddRange(changes);
		}

		// Token: 0x06011EB1 RID: 73393 RVA: 0x006E669B File Offset: 0x006E489B
		public void ApplyPostViewIncrementalInsertsAndDeletes(IEnumerable<Change> changes)
		{
			this._postViewIndexRelatedChanges.AddRange(changes.SelectMany<Change, Update>((Change ch) => ch.Updates.Where<Update>((Update upd) => upd.Type == Update.UpdateType.Delete || upd.Type == Update.UpdateType.Insert).ToArray<Update>()));
		}

		// Token: 0x06011EB2 RID: 73394 RVA: 0x006E66CC File Offset: 0x006E48CC
		private static object TryBuildObject(object recordKey, string fieldKey, string rawSerializedValue, IEnumerable<Type> embeddedDataTypes, ObjectBuilderFromSerialized builder, CellPropTypeIdRetriever propTypeGenerator)
		{
			bool flag = false;
			object obj = null;
			if (builder != null)
			{
				flag = builder(propTypeGenerator(recordKey, fieldKey), rawSerializedValue, out obj);
			}
			if (!flag && rawSerializedValue != null)
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(object), embeddedDataTypes);
				using (XmlDictionaryReader xmlDictionaryReader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(rawSerializedValue), new XmlDictionaryReaderQuotas()))
				{
					try
					{
						obj = dataContractJsonSerializer.ReadObject(xmlDictionaryReader, false);
					}
					catch
					{
						obj = rawSerializedValue;
					}
				}
			}
			return obj;
		}

		// Token: 0x06011EB3 RID: 73395 RVA: 0x006E675C File Offset: 0x006E495C
		public static IList<Change> GetChangesFromJson<KeyType>(string json, IEnumerable<Type> embeddedDataTypes, ObjectBuilderFromSerialized builder, CellPropTypeIdRetriever propTypeGenerator)
		{
			List<Change> list = new List<Change>();
			if (!string.IsNullOrEmpty(json))
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(List<GridSerializer.SerializedChange<KeyType>>), new Type[]
				{
					typeof(GridSerializer.SerializedProp),
					typeof(GridSerializer.SerializedUpdate<KeyType>)
				});
				List<GridSerializer.SerializedChange<KeyType>> list2;
				using (XmlDictionaryReader xmlDictionaryReader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(json), new XmlDictionaryReaderQuotas()))
				{
					list2 = (List<GridSerializer.SerializedChange<KeyType>>)dataContractJsonSerializer.ReadObject(xmlDictionaryReader, false);
				}
				if (list2 != null)
				{
					list.Capacity = list2.Count;
					foreach (GridSerializer.SerializedChange<KeyType> serializedChange in list2)
					{
						Change change = new Change();
						change.ChangeNumber = serializedChange.changeNumber;
						list.Add(change);
						if (serializedChange.updates != null)
						{
							foreach (GridSerializer.SerializedUpdate<KeyType> serializedUpdate in serializedChange.updates)
							{
								Update update = null;
								switch (serializedUpdate.type)
								{
								case 0:
									update = new InsertRecordUpdate(serializedUpdate.recordKey, serializedUpdate.afterRecordKey, serializedUpdate.newOutlineLevel);
									break;
								case 1:
									update = new OutlineLevelUpdate(serializedUpdate.recordKey, serializedUpdate.levelDelta);
									break;
								case 2:
									update = new PropUpdate(serializedUpdate.recordKey, serializedUpdate.fieldKey, new Prop(serializedUpdate.newProp.hasDataValue, serializedUpdate.newProp.hasLocalizedValue, (serializedUpdate.newProp.hasDataValue && serializedUpdate.newProp.dataValue != null) ? GridSerializer.TryBuildObject(serializedUpdate.recordKey, serializedUpdate.fieldKey, serializedUpdate.newProp.dataValue, embeddedDataTypes, builder, propTypeGenerator) : null, serializedUpdate.newProp.hasLocalizedValue ? GlobalObject.unescape(serializedUpdate.newProp.localizedValue) : null));
									break;
								case 3:
									update = new RemoveRecordUpdate(serializedUpdate.recordKey);
									break;
								}
								if (update != null)
								{
									change.Updates.Add(update);
								}
							}
						}
					}
				}
				list.Sort();
			}
			return list;
		}

		// Token: 0x06011EB4 RID: 73396 RVA: 0x006E6A10 File Offset: 0x006E4C10
		private bool ColumnIsPresent(string colName)
		{
			return this.ColumnIsPresent(colName, null);
		}

		// Token: 0x06011EB5 RID: 73397 RVA: 0x006E6A1C File Offset: 0x006E4C1C
		private bool ColumnIsPresent(string colName, Type dataType)
		{
			return colName != null && this._sourceTable.Columns.Contains(colName) && (dataType == null || this._sourceTable.Columns[colName].DataType == dataType);
		}

		// Token: 0x06011EB6 RID: 73398 RVA: 0x006E6A68 File Offset: 0x006E4C68
		public void ReserveHierarchy<TTag>(DataTable unfilteredHierarchyTable, string hierarchyParentKeyColumnName, string hierarchyOutlineTextColumnName, bool serializeUnfilteredHierarchy, HierarchyValidationMode validationMode, DataTable explicitFilteredRows) where TTag : IJsonSerializable
		{
			if (unfilteredHierarchyTable != null && unfilteredHierarchyTable.DataSet != null && unfilteredHierarchyTable.DataSet.Tables != null)
			{
				if (!unfilteredHierarchyTable.DataSet.Tables.CanRemove(unfilteredHierarchyTable))
				{
					throw new ArgumentException("unfilteredHierarchyTable cannot be removed from its dataset");
				}
				unfilteredHierarchyTable.DataSet.Tables.Remove(unfilteredHierarchyTable);
			}
			this._hierarchyValidationMode = validationMode;
			this._explicitFilteredRows = explicitFilteredRows;
			this._completeHierarchyProvider = ((unfilteredHierarchyTable != null) ? new GridSerializer.CompleteHierarchyProvider<object, TTag>(unfilteredHierarchyTable.Rows.OfType<DataRow>()) : null);
			this.HierarchyParentKeyColumnName = hierarchyParentKeyColumnName;
			this.HierarchyOutlineTextColumnName = hierarchyOutlineTextColumnName;
			this._serializeUnfilteredHierarchy = serializeUnfilteredHierarchy;
			this._hierarchyReserved = true;
		}

		// Token: 0x06011EB7 RID: 73399 RVA: 0x006E6B05 File Offset: 0x006E4D05
		public void ReserveHierarchy(DataTable unfilteredHierarchyTable, string hierarchyParentKeyColumnName, string hierarchyOutlineTextColumnName, bool serializeUnfilteredHierarchy)
		{
			this.ReserveHierarchy<IJsonSerializable>(unfilteredHierarchyTable, hierarchyParentKeyColumnName, hierarchyOutlineTextColumnName, serializeUnfilteredHierarchy, HierarchyValidationMode.None, null);
		}

		// Token: 0x06011EB8 RID: 73400 RVA: 0x006E6B14 File Offset: 0x006E4D14
		public void EnableReservedHierarchy()
		{
			if (!this._hierarchyReserved)
			{
				throw new ArgumentException("Can only call this function when hierarchy is already reserved.");
			}
			if (this.IsGroupingEnabled)
			{
				throw new ArgumentException("Cannot enable hierarchy when grouping is enabled.");
			}
			if (!this.ColumnIsPresent(this.HierarchyParentKeyColumnName))
			{
				throw new ArgumentException("HierarchyParentKeyColumnName");
			}
			if (!this.ColumnIsPresent(this.HierarchyOutlineTextColumnName))
			{
				throw new ArgumentException("HierarchyOutlineTextColumnName");
			}
			this._isHierarchyEnabled = true;
		}

		// Token: 0x06011EB9 RID: 73401 RVA: 0x006E6B80 File Offset: 0x006E4D80
		public void EnableHierarchyWithExplicitFilter<TTag>(DataTable unfilteredHierarchyTable, string hierarchyParentKeyColumnName, string hierarchyOutlineTextColumnName, bool serializeUnfilteredHierarchy, HierarchyValidationMode validationMode, DataTable explicitFilteredRows) where TTag : IJsonSerializable
		{
			this.ReserveHierarchy<TTag>(unfilteredHierarchyTable, hierarchyParentKeyColumnName, hierarchyOutlineTextColumnName, serializeUnfilteredHierarchy, validationMode, explicitFilteredRows);
			this.EnableReservedHierarchy();
		}

		// Token: 0x06011EBA RID: 73402 RVA: 0x006E6B97 File Offset: 0x006E4D97
		public void EnableHierarchy(DataTable unfilteredHierarchyTable, string hierarchyParentKeyColumnName, string hierarchyOutlineTextColumnName, bool serializeUnfilteredHierarchy)
		{
			this.EnableHierarchyWithExplicitFilter<IJsonSerializable>(unfilteredHierarchyTable, hierarchyParentKeyColumnName, hierarchyOutlineTextColumnName, serializeUnfilteredHierarchy, HierarchyValidationMode.None, null);
		}

		// Token: 0x06011EBB RID: 73403 RVA: 0x006E6BA6 File Offset: 0x006E4DA6
		public void ReserveGrouping(string hierarchyOutlineTextColumnName)
		{
			this.HierarchyOutlineTextColumnName = hierarchyOutlineTextColumnName;
		}

		// Token: 0x06011EBC RID: 73404 RVA: 0x006E6BB0 File Offset: 0x006E4DB0
		public void EnableGrouping(FieldOrderCollection groupedColumns, IEnumerable<object> groupingGridRowStyleIds, IEnumerable<object> groupingGanttBarStyleIds, PopulateGroupingRows fnPopulateGroupingRows, string hierarchyOutlineTextColumnName, bool enableHierarchicalGrouping)
		{
			this.ReserveGrouping(hierarchyOutlineTextColumnName);
			if (!this._bSharePointGrid && !this.ColumnIsPresent(this.HierarchyOutlineTextColumnName))
			{
				throw new ArgumentException("HierarchyOutlineTextColumnName");
			}
			this._groupedColumns = this.ValidateOrderCollection(groupedColumns);
			this._groupingGridRowStyleIds = groupingGridRowStyleIds;
			this._groupingGanttBarStyleIds = groupingGanttBarStyleIds;
			this._fnPopulateGroupingRows = fnPopulateGroupingRows;
			this._enableHierarchicalGrouping = enableHierarchicalGrouping;
		}

		// Token: 0x06011EBD RID: 73405 RVA: 0x006E6C11 File Offset: 0x006E4E11
		public void EnableRecordEditMode(PostFilterUpdate updater)
		{
			this._recordEditModeUpdater = updater;
		}

		// Token: 0x06011EBE RID: 73406 RVA: 0x006E6C1A File Offset: 0x006E4E1A
		public void EnableGridRowStyles(PostFilterUpdate updater)
		{
			this._gridCellStyleUpdater = updater;
		}

		// Token: 0x06011EBF RID: 73407 RVA: 0x006E6C23 File Offset: 0x006E4E23
		public void ReserveGantt(string ganttDependentsColumnName)
		{
			this.GanttDependentsColumnName = ganttDependentsColumnName;
			this._ganttReserved = true;
		}

		// Token: 0x06011EC0 RID: 73408 RVA: 0x006E6C34 File Offset: 0x006E4E34
		public void EnableGantt(DateTime earliestBarBegin, DateTime latestBarEnd, GanttStyleInfo ganttStyleInfo, string ganttDependentsColumnName)
		{
			this.ReserveGantt(ganttDependentsColumnName);
			this._ganttInfo = new Dictionary<string, object>();
			this._ganttInfo["StartDate"] = earliestBarBegin;
			this._ganttInfo["FinishDate"] = latestBarEnd;
			IDictionary<string, object> ganttInfo = this._ganttInfo;
			string text = "Styles";
			this._ganttStyleInfo = ganttStyleInfo;
			ganttInfo[text] = ganttStyleInfo;
			this.PaneLayout = PaneLayout.GridAndGantt;
		}

		// Token: 0x06011EC1 RID: 73409 RVA: 0x006E6CA1 File Offset: 0x006E4EA1
		internal IHierarchyQueryable GetHierarchyQueryInterface()
		{
			if (!this._hierarchyReserved)
			{
				throw new InvalidOperationException("You can only query for the HierarchyQueryInterface after hierarchy has been reserved.");
			}
			return this;
		}

		// Token: 0x06011EC2 RID: 73410 RVA: 0x006E6CB7 File Offset: 0x006E4EB7
		IEnumerable<IHierarchyQueryNode> IHierarchyQueryable.GetPagedHierachyRows(int first, int count)
		{
			return this.GetPagedHierachyRows(first, count);
		}

		// Token: 0x06011EC3 RID: 73411 RVA: 0x006E6D08 File Offset: 0x006E4F08
		internal IEnumerable<IHierarchyQueryNode> GetPagedHierachyRows(int first, int count)
		{
			DataRow[] array = (from dr in this._sourceTable.Rows.OfType<DataRow>()
				where !this.RowDeletedByClientChanges(dr[this.KeyColumnName])
				select dr).ToArray<DataRow>();
			IEnumerable<DataRow> enumerable;
			if (this._explicitFilteredRows == null)
			{
				enumerable = array;
			}
			else
			{
				DataColumn idCol = this._explicitFilteredRows.Columns[this.KeyColumnName];
				Dictionary<object, DataRow> filteredDict = this._explicitFilteredRows.Rows.OfType<DataRow>().ToDictionary<DataRow, object>((DataRow dr) => dr[idCol]);
				idCol = this._sourceTable.Columns[this.KeyColumnName];
				enumerable = array.Where<DataRow>((DataRow row) => filteredDict.ContainsKey(row[idCol]));
			}
			GridSerializer.HierarchySet hierarchySet = new GridSerializer.HierarchySet(this, array, enumerable, this._hierarchyValidationMode);
			hierarchySet.Init();
			return hierarchySet.GetPagedHierarchySet(first, count);
		}

		// Token: 0x17005786 RID: 22406
		// (get) Token: 0x06011EC4 RID: 73412 RVA: 0x006E6DE0 File Offset: 0x006E4FE0
		internal int? ExplicitRowFilterCount
		{
			get
			{
				if (this._explicitFilteredRows != null)
				{
					return new int?(this._explicitFilteredRows.Rows.Count);
				}
				return null;
			}
		}

		// Token: 0x17005787 RID: 22407
		// (get) Token: 0x06011EC5 RID: 73413 RVA: 0x006E6E14 File Offset: 0x006E5014
		// (set) Token: 0x06011EC6 RID: 73414 RVA: 0x006E6E1C File Offset: 0x006E501C
		private int? MinimalModeRecordCount { get; set; }

		// Token: 0x17005788 RID: 22408
		// (get) Token: 0x06011EC7 RID: 73415 RVA: 0x006E6E25 File Offset: 0x006E5025
		// (set) Token: 0x06011EC8 RID: 73416 RVA: 0x006E6E2D File Offset: 0x006E502D
		private int? CurrentTopRecord { get; set; }

		// Token: 0x17005789 RID: 22409
		// (get) Token: 0x06011EC9 RID: 73417 RVA: 0x006E6E36 File Offset: 0x006E5036
		// (set) Token: 0x06011ECA RID: 73418 RVA: 0x006E6E3E File Offset: 0x006E503E
		private bool InMinimalMode { get; set; }

		// Token: 0x06011ECB RID: 73419 RVA: 0x006E6E47 File Offset: 0x006E5047
		public void EnableMinimalMode(int numRows, int curTopRow)
		{
			this.MinimalModeRecordCount = new int?(numRows);
			this.CurrentTopRecord = new int?(curTopRow);
			this.InMinimalMode = true;
		}

		// Token: 0x06011ECC RID: 73420 RVA: 0x006E6E68 File Offset: 0x006E5068
		public void EnablePivotedGridPane(IEnumerable<PivotedGridColumn> pivotedColumns)
		{
			int num = -1;
			foreach (PivotedGridColumn pivotedGridColumn in pivotedColumns)
			{
				if (pivotedGridColumn != null)
				{
					if (num == -1)
					{
						num = pivotedGridColumn.FieldKeys.Count<string>();
					}
					else if (pivotedGridColumn.FieldKeys.Count<string>() != num)
					{
						throw new ArgumentException("all columns must specify the same number of fields");
					}
				}
			}
			this._pivotedColumns = pivotedColumns;
			this.PaneLayout = PaneLayout.GridAndPivotedGrid;
		}

		// Token: 0x06011ECD RID: 73421 RVA: 0x006E6EF0 File Offset: 0x006E50F0
		public void EnableRowFiltering(IEnumerable<FilterComparisonOperator> customRowFilterOperators, ObjectBuilderFromSerialized objectBuilderFromSerialized)
		{
			if (objectBuilderFromSerialized == null)
			{
				throw new ArgumentNullException("objectBuilderFromSerialized");
			}
			this._rowFilterOperators = ((customRowFilterOperators == null) ? GridSerializer._builtInOperators : customRowFilterOperators.Union<FilterComparisonOperator>(GridSerializer._builtInOperators)).ToDictionary<FilterComparisonOperator, string>((FilterComparisonOperator oper) => oper.ID);
			this._objectBuilderFromSerialized = objectBuilderFromSerialized;
		}

		// Token: 0x06011ECE RID: 73422 RVA: 0x006E6F4F File Offset: 0x006E514F
		public void RegisterPropLookupType(LookupTypeInfo info)
		{
			if (this._lookupTypes == null)
			{
				this._lookupTypes = new Dictionary<string, LookupTypeInfo>();
			}
			this._lookupTypes[info.Id] = info;
		}

		// Token: 0x06011ECF RID: 73423 RVA: 0x006E6F78 File Offset: 0x006E5178
		public string LocalizeField(DataRow dr, GridField field, object dataValue)
		{
			string text = null;
			bool flag = dataValue is DBNull || dataValue == null;
			if (field.MultiValue)
			{
				if (!flag)
				{
					string text2 = this.MultiValueSeparator + " ";
					List<string> list = new List<string>();
					foreach (object obj in ((IEnumerable)dataValue))
					{
						list.Add(GridSerializer.LocalizeSingleValueField(dr, field, obj));
					}
					text = SPUtility.EnumerableToString<string>(list, text2);
				}
			}
			else
			{
				text = GridSerializer.LocalizeSingleValueField(dr, field, (!flag) ? dataValue : null);
			}
			return text;
		}

		// Token: 0x06011ED0 RID: 73424 RVA: 0x006E702C File Offset: 0x006E522C
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public string ToJson(Serializer s)
		{
			string text;
			using (new SPMonitoredScope("GridSerializer.ToJson"))
			{
				text = new Serializer(this.JsonEncoders, s).SerializeToJson(this.BuildOutput());
			}
			return text;
		}

		// Token: 0x06011ED1 RID: 73425 RVA: 0x006E7084 File Offset: 0x006E5284
		private IEnumerable<DataRow> ExpandRows(IEnumerable<DataRow> unfilteredRows, IEnumerable<DataRow> filteredRows, bool onlyMakingAutoFilterEntries, out GridSerializer.HierarchySet hierarchySet)
		{
			hierarchySet = null;
			IEnumerable<DataRow> enumerable;
			if (this.IsHierarchyEnabled || (this.IsGroupingEnabled && !onlyMakingAutoFilterEntries))
			{
				using (new SPMonitoredScope("JSGrid.Serializer.ExpandRows.HierarchyOrGroupping"))
				{
					if (this.IsHierarchyEnabled)
					{
						hierarchySet = new GridSerializer.HierarchySet(this, unfilteredRows, filteredRows, this._hierarchyValidationMode);
					}
					else
					{
						hierarchySet = new GridSerializer.GroupedSet(this, unfilteredRows, filteredRows, this._bSharePointGrid, this.groupValuesToBeFiltered);
					}
					hierarchySet.Init();
				}
				enumerable = hierarchySet.BuildRowCollection(this.IsHierarchyEnabled && !onlyMakingAutoFilterEntries);
			}
			else if (onlyMakingAutoFilterEntries)
			{
				enumerable = filteredRows;
			}
			else
			{
				enumerable = filteredRows.OrderBy<DataRow, DataRow>((DataRow dr) => dr, new GridSerializer.DataRowComparer<DataRow>(this, this.SortedColumns, (DataRow dr) => dr, true)).ToArray<DataRow>();
			}
			return enumerable;
		}

		// Token: 0x06011ED2 RID: 73426 RVA: 0x006E7180 File Offset: 0x006E5380
		private DataTable BuildSlicedTable(IEnumerable<DataRow> expandedRows, GridSerializer.HierarchyState hierarchyState, DataRow forceIncludeRow)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			foreach (object obj in this._sourceTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				DataColumn dataColumn2 = new DataColumn(dataColumn.ColumnName, dataColumn.DataType);
				if (dataColumn.DataType == typeof(DateTime))
				{
					dataColumn2.DateTimeMode = dataColumn.DateTimeMode;
				}
				dataTable.Columns.Add(dataColumn2);
			}
			if (this.PagingFilter != null)
			{
				GridSerializer.IRowIndexView rowIndexView = this.GetRowIndexView(expandedRows);
				bool flag = false;
				foreach (int num in this.GetIndicesInCurrentPage(rowIndexView, hierarchyState))
				{
					if (num < rowIndexView.Count)
					{
						this.CloneRow(rowIndexView[num], dataTable);
						if (rowIndexView[num] == forceIncludeRow)
						{
							flag = true;
						}
					}
				}
				if (!flag && forceIncludeRow != null)
				{
					this.CloneRow(forceIncludeRow, dataTable);
				}
			}
			else
			{
				foreach (DataRow dataRow in expandedRows)
				{
					this.CloneRow(dataRow, dataTable);
				}
			}
			return dataTable;
		}

		// Token: 0x06011ED3 RID: 73427 RVA: 0x006E72F8 File Offset: 0x006E54F8
		private GridSerializer.IRowIndexView GetRowIndexView(IEnumerable<DataRow> rows)
		{
			if (this.Mode != SerializeMode.Slice || this._postViewIndexRelatedChanges == null || !this._postViewIndexRelatedChanges.Any<Update>() || !rows.Any<DataRow>())
			{
				return new GridSerializer.ArrayRowIndexView(rows.ToArray<DataRow>(), this.KeyColumnName);
			}
			return new GridSerializer.MutableRowIndexView(rows, this._postViewIndexRelatedChanges, rows.First<DataRow>().Table.Columns[this.KeyColumnName]);
		}

		// Token: 0x06011ED4 RID: 73428 RVA: 0x006E7364 File Offset: 0x006E5564
		private void CloneRow(DataRow toClone, DataTable targetTable)
		{
			object obj = toClone[this.KeyColumnName];
			DataRowState dataRowState = (this._clientChangedRows.ContainsKey(obj) ? this._clientChangedRows[obj] : DataRowState.Unchanged);
			if (dataRowState != DataRowState.Deleted)
			{
				DataRow dataRow = targetTable.NewRow();
				dataRow.ItemArray = (object[])toClone.ItemArray.Clone();
				if (dataRowState == DataRowState.Modified && this._originalPropertyValues.ContainsKey(obj))
				{
					foreach (string text in this._originalPropertyValues[obj].Keys)
					{
						dataRow[text] = this._originalPropertyValues[obj][text];
					}
				}
				targetTable.Rows.Add(dataRow);
			}
		}

		// Token: 0x06011ED5 RID: 73429 RVA: 0x006E7598 File Offset: 0x006E5798
		private IEnumerable<int> GetIndicesInCurrentPage(GridSerializer.IRowIndexView rows, GridSerializer.HierarchyState hierarchyState)
		{
			if (this.PagingFilter.Ranges != null)
			{
				return this.PagingFilter.Ranges.SelectMany<Range, int>((Range range) => range.Values);
			}
			if (hierarchyState == null)
			{
				return Enumerable.Range(0, this.PagingFilter.FirstVisibleCount);
			}
			List<int> list = new List<int>();
			Dictionary<object, int> dictionary = hierarchyState.recordKeys.Select((object key, int idx) => new
			{
				Key = key,
				Desc = hierarchyState.recordDescendantCounts[idx]
			}).ToDictionary(inf => inf.Key, inf => inf.Desc);
			int num = 0;
			int num2 = 0;
			while (num2 < this.PagingFilter.FirstVisibleCount && num < rows.Count)
			{
				list.Add(num);
				int num3;
				if (dictionary.TryGetValue(rows.KeyAt(num), out num3))
				{
					num += num3;
				}
				num2++;
				num++;
			}
			return list;
		}

		// Token: 0x06011ED6 RID: 73430 RVA: 0x006E7758 File Offset: 0x006E5958
		private void ValidateSliceUpdate(SliceUpdate sliceUpdate)
		{
			if (sliceUpdate == null || sliceUpdate.NewValues == null)
			{
				throw new ArgumentNullException("NewValues");
			}
			HashSet<string> hashSet = new HashSet<string>(sliceUpdate.NewValues.SelectMany<KeyValuePair<object, IDictionary<string, object>>, string>((KeyValuePair<object, IDictionary<string, object>> kv) => kv.Value.Keys));
			if (hashSet.Any<string>((string fk) => this.GridFieldMap.ContainsKey(fk)))
			{
				throw new ArgumentException("You can only add data to columns that did not previously exist");
			}
			if (sliceUpdate.GridFields != null && sliceUpdate.GridFields.Any<GridField>((GridField gf) => this.GridFieldMap.ContainsKey(gf.FieldKey)))
			{
				throw new ArgumentException("You cannot add a grid field that is already present");
			}
			if (sliceUpdate.GridColumns != null)
			{
				if (sliceUpdate.GridColumns.Any<GridColumn>((GridColumn gc) => this.GridColumnMap.ContainsKey(gc.ColumnKey) || this.GridFieldMap.ContainsKey(gc.FieldKey)))
				{
					throw new ArgumentException("You cannot add a grid column that is already present, nor can you add a grid column that references an existing field");
				}
				if (sliceUpdate.GridColumns.Any<GridColumn>((GridColumn gc) => gc.IsAutoFilterable))
				{
					throw new ArgumentException("You cannot add grid columns that are auto filterable from a PostSlice update");
				}
			}
			if (sliceUpdate.PivotedColumns != null)
			{
				if (this._pivotedColumns == null)
				{
					throw new ArgumentException("Pivoted Columns must be enabled ");
				}
				HashSet<string> pivotedColumnKeys = new HashSet<string>(this._pivotedColumns.Select<PivotedGridColumn, string>((PivotedGridColumn pc) => pc.ColumnKey));
				if (sliceUpdate.PivotedColumns.Any<PivotedGridColumn>((PivotedGridColumn pc) => pivotedColumnKeys.Contains(pc.ColumnKey)))
				{
					throw new ArgumentException("You cannot add a pivoted grid column that is already present");
				}
				if (sliceUpdate.PivotedColumns.SelectMany<PivotedGridColumn, string>((PivotedGridColumn pc) => pc.FieldKeys).Any<string>((string fk) => this.GridColumnMap.ContainsKey(fk)))
				{
					throw new ArgumentException("You cannot add a pivoted grid column that references an existing field key");
				}
			}
		}

		// Token: 0x06011ED7 RID: 73431 RVA: 0x006E79CC File Offset: 0x006E5BCC
		private void ApplySliceUpdate(DataTable slicedTable, SliceUpdate sliceUpdate)
		{
			if (sliceUpdate != null)
			{
				this.ValidateSliceUpdate(sliceUpdate);
				HashSet<string> updatedFieldKeys = new HashSet<string>(sliceUpdate.NewValues.SelectMany<KeyValuePair<object, IDictionary<string, object>>, string>((KeyValuePair<object, IDictionary<string, object>> kv) => kv.Value.Keys));
				IEnumerable<string> updatedFieldKeys2 = updatedFieldKeys;
				IEnumerable<string> enumerable;
				if (sliceUpdate.GridFields == null)
				{
					enumerable = new string[0];
				}
				else
				{
					enumerable = sliceUpdate.GridFields.Select<GridField, string>((GridField gf) => gf.FieldKey);
				}
				IEnumerable<string> enumerable2 = updatedFieldKeys2.Union<string>(enumerable);
				IEnumerable<string> enumerable3;
				if (sliceUpdate.GridColumns == null)
				{
					enumerable3 = new string[0];
				}
				else
				{
					enumerable3 = sliceUpdate.GridColumns.Select<GridColumn, string>((GridColumn gf) => gf.FieldKey);
				}
				IEnumerable<string> enumerable4 = enumerable2.Union<string>(enumerable3);
				IEnumerable<string> enumerable5;
				if (sliceUpdate.PivotedColumns == null)
				{
					enumerable5 = new string[0];
				}
				else
				{
					enumerable5 = sliceUpdate.PivotedColumns.SelectMany<PivotedGridColumn, string>((PivotedGridColumn gf) => gf.FieldKeys);
				}
				DataColumn[] array = (from fk in enumerable4.Union<string>(enumerable5)
					select new DataColumn(fk, typeof(object))).ToArray<DataColumn>();
				slicedTable.Columns.AddRange(array.Where<DataColumn>((DataColumn column) => !slicedTable.Columns.Contains(column.ColumnName)).ToArray<DataColumn>());
				Dictionary<object, DataRow> dictionary = slicedTable.Rows.OfType<DataRow>().ToDictionary<DataRow, object>((DataRow dr) => dr[this.KeyColumnName]);
				foreach (object obj in sliceUpdate.NewValues.Keys)
				{
					foreach (string text in sliceUpdate.NewValues[obj].Keys)
					{
						dictionary[obj][text] = sliceUpdate.NewValues[obj][text];
					}
				}
				if (sliceUpdate.GridFields != null)
				{
					this.GridFields = this.GridFields.Concat<GridField>(sliceUpdate.GridFields).ToArray<GridField>();
				}
				if (sliceUpdate.GridColumns != null)
				{
					if (sliceUpdate.GetAfterColumnKey == null)
					{
						this.GridColumns = this.GridColumns.Concat<GridColumn>(sliceUpdate.GridColumns).ToArray<GridColumn>();
					}
					else
					{
						this.AddSlicedGridColumnsInOrder(sliceUpdate);
					}
				}
				if (sliceUpdate.PivotedColumns != null)
				{
					this._pivotedColumns = this._pivotedColumns.Concat<PivotedGridColumn>(sliceUpdate.PivotedColumns).ToArray<PivotedGridColumn>();
				}
				this.ApplyLocalChangesWithFilter((Update upd) => upd.Type == Update.UpdateType.Prop && updatedFieldKeys.Contains((upd as PropUpdate).FieldKey));
				this.NormalizeMultiValueFieldsWithFilter((GridField gf) => updatedFieldKeys.Contains(gf.FieldKey), slicedTable);
			}
		}

		// Token: 0x06011ED8 RID: 73432 RVA: 0x006E7CF8 File Offset: 0x006E5EF8
		private void AddSlicedGridColumnsInOrder(SliceUpdate sliceUpdate)
		{
			HashSet<GridColumn> hashSet = new HashSet<GridColumn>();
			List<GridColumn> list = this.GridColumns.ToList<GridColumn>();
			foreach (GridColumn gridColumn in sliceUpdate.GridColumns)
			{
				string toInsertAfter = sliceUpdate.GetAfterColumnKey(gridColumn.ColumnKey);
				int num = 0;
				if (toInsertAfter != null)
				{
					num = list.FindIndex((GridColumn curGc) => curGc.ColumnKey.Equals(toInsertAfter, StringComparison.OrdinalIgnoreCase));
					if (num == -1)
					{
						num = list.Count;
					}
					do
					{
						num++;
					}
					while (num <= list.Count - 1 && hashSet.Contains(list[num]));
				}
				if (num > list.Count - 1)
				{
					list.Add(gridColumn);
				}
				else
				{
					list.Insert(num, gridColumn);
				}
				hashSet.Add(gridColumn);
			}
			this.GridColumns = list;
		}

		// Token: 0x06011ED9 RID: 73433 RVA: 0x006E7EA0 File Offset: 0x006E60A0
		private IDictionary<string, object> BuildOutput()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			this.AutoPopulateLookupBasedGridFields();
			this.SetupOperationalConstants();
			this.NormalizeMultiValueFields();
			this.ApplyLocalChanges();
			DataRow[] array = (from dr in this._sourceTable.Rows.OfType<DataRow>()
				where !this.RowDeletedByClientChanges(dr[this.KeyColumnName])
				select dr).ToArray<DataRow>();
			IEnumerable<DataRow> enumerable = array;
			DataRow bottomRecordDataRow = null;
			if (this.BottomRecordKey != null && this.Index.ContainsKey(this.BottomRecordKey))
			{
				bottomRecordDataRow = this.Index[this.BottomRecordKey];
				array = array.Where<DataRow>((DataRow dr) => dr != bottomRecordDataRow).ToArray<DataRow>();
			}
			GridSerializer.HierarchySet hierarchySet = null;
			int? num = null;
			IEnumerable<object> enumerable2 = null;
			GridSerializer.HierarchyState hierarchyState = null;
			DataTable dataTable = null;
			IEnumerable<DataRow> enumerable3 = null;
			if (this.InMinimalMode && this.Mode != SerializeMode.AutoFilter && this._bSharePointGrid)
			{
				dictionary["AutoFilterState"] = this.FilterState;
				dictionary["MetaData"] = this.CreateMetaData(null, null, num);
				dictionary["RecordCount"] = this.MinimalModeRecordCount;
				dictionary["TopRecord"] = this.CurrentTopRecord;
				enumerable3 = Enumerable.Empty<DataRow>();
				dataTable = new DataTable();
			}
			else
			{
				IEnumerable<DataRow> enumerable4 = this.ApplyRowFilter(array).ToArray<DataRow>();
				IDictionary<string, object> dictionary2;
				IEnumerable<DataRow> enumerable5 = this.ApplyRowAutoFilter(enumerable4, this.RowAutoFilter, out dictionary2).ToArray<DataRow>();
				if (this.EnableAutoFilterEntryGeneration)
				{
					dictionary["AutoFilterEntries"] = this.ComputeAutoFilterEntries(array, enumerable4);
				}
				if (this.Mode == SerializeMode.RowView || this.Mode == SerializeMode.TableView || this.Mode == SerializeMode.Full)
				{
					Dictionary<string, object> dictionary3 = dictionary;
					string text = "AutoFilterState";
					object obj;
					if (dictionary2 != null)
					{
						obj = dictionary2.ToDictionary<KeyValuePair<string, object>, string, object>((KeyValuePair<string, object> entry) => entry.Key, (KeyValuePair<string, object> entry) => entry.Value ?? string.Empty);
					}
					else
					{
						obj = null;
					}
					dictionary3[text] = obj;
				}
				IEnumerable<DataRow> enumerable6 = this.ExpandRows(array, enumerable5, false, out hierarchySet);
				if (hierarchySet != null && this.GridColumnMap != null && this.GridFieldMap.ContainsKey(this.HierarchyOutlineTextColumnName))
				{
					this.GridColumnMap[this.HierarchyOutlineTextColumnName].IsVisible = true;
					this.GridColumnMap[this.HierarchyOutlineTextColumnName].IsHidable = false;
				}
				if (bottomRecordDataRow != null)
				{
					enumerable6 = new List<DataRow>(enumerable6) { bottomRecordDataRow };
				}
				enumerable = enumerable6;
				if (this.Mode != SerializeMode.AutoFilter)
				{
					if (hierarchySet != null)
					{
						if (this.IsGroupingEnabled)
						{
							GridSerializer.GroupedSet groupedSet = hierarchySet as GridSerializer.GroupedSet;
							num = new int?(groupedSet.GroupingDepth);
							enumerable2 = groupedSet.SlicedGeneratedRows.Select<GroupingNode, object>((GroupingNode node) => node.Row[this.KeyColumnName]);
						}
						else
						{
							enumerable2 = hierarchySet.ParentKeys;
						}
						if (this._hierarchyExpandLevel != null)
						{
							this._hierarchyStateKeys = hierarchySet.ExpandTo(this._hierarchyExpandLevel.Value);
						}
						if (this._hierarchyStateKeys != null)
						{
							hierarchyState = hierarchySet.GenerateHierarchyState(this._hierarchyStateKeys);
						}
					}
					dataTable = this.BuildSlicedTable(enumerable6, hierarchyState, bottomRecordDataRow);
					enumerable3 = dataTable.Rows.OfType<DataRow>().ToArray<DataRow>();
					if (this.PostSliceFieldAppender != null)
					{
						this.ApplySliceUpdate(dataTable, this.PostSliceFieldAppender(enumerable3.Select<DataRow, object>((DataRow dr) => dr[this.KeyColumnName])));
					}
					if (hierarchySet != null)
					{
						hierarchySet.PostProcessSlicedSet(enumerable3);
					}
					if (this.IsGroupingEnabled && this._completeHierarchyProvider != null)
					{
						enumerable2 = enumerable2.Concat<object>(from dr in enumerable3
							select dr[this.KeyColumnName] into key
							where this._completeHierarchyProvider.IsParent(key)
							select key);
					}
				}
				uint? num2 = null;
				bool? flag = null;
				if (this.Mode != SerializeMode.AutoFilter && !this.DisableRecordKeyHash)
				{
					IEnumerable<string> enumerable7 = enumerable6.Select<DataRow, string>((DataRow row) => row[this.KeyColumnName].ToString());
					num2 = new uint?(GridSerializer.Crc32.GetCrc32(enumerable7));
					flag = new bool?(this.RememberedRecordKeyHash != null && this.RememberedRecordKeyHash != num2);
				}
				if (this.Mode != SerializeMode.AutoFilter && flag != null && flag.Value && this.Mode == SerializeMode.Slice)
				{
					this.Mode = SerializeMode.RowView;
				}
				dictionary["MetaData"] = this.CreateMetaData(num2, flag, num);
			}
			if (this.Mode != SerializeMode.AutoFilter)
			{
				if (this._gridCellStyleUpdater != null)
				{
					this._gridCellStyleUpdater(this, dataTable);
				}
				if (this._recordEditModeUpdater != null)
				{
					this._recordEditModeUpdater(this, dataTable);
				}
				dictionary["LocalizedTable"] = this.CreateLocalizedData(enumerable3);
				this.TrimUnlocalizedDataTableColumns(dataTable);
				dictionary["UnlocalizedTable"] = dataTable;
				dictionary["ViewDepKeys"] = enumerable2;
				dictionary["AdditionalParams"] = this._additionalParams;
			}
			if (this.Mode == SerializeMode.TableView || this.Mode == SerializeMode.Full)
			{
				this.CheckColumnsAndFields();
				dictionary["LookupTableInfo"] = ((this._lookupTypes != null) ? this._lookupTypes.Values : null);
				dictionary["Fields"] = this.GridFields;
				dictionary["Columns"] = this.GridColumns;
				dictionary["MultiValueSeparator"] = this.MultiValueSeparator;
				dictionary["CellStyles"] = this._cellStyles;
				dictionary["PivotedColumns"] = this._pivotedColumns;
				dictionary["GanttInfo"] = this._ganttInfo;
				dictionary["PaneLayout"] = this.PaneLayout;
				dictionary["AutoFilterableColumns"] = this.EnableAutoFilterEntryGeneration;
			}
			if (this.Mode == SerializeMode.RowView || this.Mode == SerializeMode.Full || this.Mode == SerializeMode.TableView)
			{
				dictionary["ViewInfo"] = enumerable.Select<DataRow, object>((DataRow dr) => dr[this.KeyColumnName]);
				dictionary["SortState"] = this.SortedColumns;
				dictionary["HierarchyState"] = hierarchyState;
				if (this._completeHierarchyProvider != null && this._serializeUnfilteredHierarchy)
				{
					dictionary["UnfilteredHierarchy"] = this._completeHierarchyProvider;
				}
				if (this.IsGroupingEnabled)
				{
					dictionary["GroupingGridRowStyleIds"] = this._groupingGridRowStyleIds;
				}
			}
			if (this.PostProcess != null)
			{
				this.PostProcess(dataTable);
			}
			return dictionary;
		}

		// Token: 0x06011EDA RID: 73434 RVA: 0x006E856C File Offset: 0x006E676C
		private void AutoPopulateLookupBasedGridFields()
		{
			if (this._lookupTypes != null)
			{
				foreach (GridField gridField in this.GridFields)
				{
					LookupTypeInfo lookupTypeInfo;
					if (gridField.PropertyTypeId != null && this._lookupTypes.TryGetValue(gridField.PropertyTypeId, out lookupTypeInfo))
					{
						if (gridField.Localizer == null)
						{
							gridField.Localizer = new ValueLocalizer(lookupTypeInfo.ValueLocalizer);
						}
						if (gridField.CustomComparer == null)
						{
							gridField.CustomComparer = new ValueComparer(lookupTypeInfo.ValueComparer);
						}
					}
				}
			}
		}

		// Token: 0x06011EDB RID: 73435 RVA: 0x006E8658 File Offset: 0x006E6858
		private IEnumerable<DataRow> ApplyRowFilter(IEnumerable<DataRow> rows)
		{
			if (this._explicitFilteredRows != null)
			{
				DataColumn idCol = this._explicitFilteredRows.Columns[this.KeyColumnName];
				Dictionary<object, DataRow> filteredDict = this._explicitFilteredRows.Rows.OfType<DataRow>().ToDictionary<DataRow, object>((DataRow dr) => dr[idCol]);
				idCol = this._sourceTable.Columns[this.KeyColumnName];
				rows = rows.Where<DataRow>((DataRow row) => filteredDict.ContainsKey(row[idCol]));
			}
			GridSerializer.IFilterExpression expression = this.DeserializeRowFilter();
			GridSerializer.FilterExpressionUtility utility = new GridSerializer.FilterExpressionUtility
			{
				LocaleCulture = this.LocaleCulture
			};
			if (expression != null)
			{
				return rows.Where<DataRow>((DataRow dr) => expression.Evaluate(dr, utility));
			}
			return rows;
		}

		// Token: 0x06011EDC RID: 73436 RVA: 0x006E8754 File Offset: 0x006E6954
		private IEnumerable<DataRow> ApplyRowAutoFilter(IEnumerable<DataRow> rows, IDictionary<string, string> autoFilterCriteria, out IDictionary<string, object> deserializedAutoFilterCriteria)
		{
			GridSerializer.IFilterExpression expression = this.BuildRowAutoFilterExpression(autoFilterCriteria, out deserializedAutoFilterCriteria);
			GridSerializer.FilterExpressionUtility utility = new GridSerializer.FilterExpressionUtility
			{
				LocaleCulture = this.LocaleCulture
			};
			if (expression != null)
			{
				return rows.Where<DataRow>((DataRow dr) => expression.Evaluate(dr, utility));
			}
			return rows;
		}

		// Token: 0x06011EDD RID: 73437 RVA: 0x006E8870 File Offset: 0x006E6A70
		private GridSerializer.IFilterExpression BuildRowAutoFilterExpression(IDictionary<string, string> autoFilterCriteria, out IDictionary<string, object> deserializedAutoFilterCriteria)
		{
			if (autoFilterCriteria == null || autoFilterCriteria.Count == 0 || this._objectBuilderFromSerialized == null)
			{
				deserializedAutoFilterCriteria = null;
				return null;
			}
			Dictionary<string, object> deserializedCriteria = new Dictionary<string, object>();
			GridSerializer.IFilterExpression[] array = autoFilterCriteria.Where<KeyValuePair<string, string>>((KeyValuePair<string, string> entry) => this.GridFieldMap.ContainsKey(entry.Key)).Select<KeyValuePair<string, string>, GridSerializer.IFilterExpression>(delegate(KeyValuePair<string, string> entry)
			{
				GridField gridField = this.GridFieldMap[entry.Key];
				object obj;
				this._objectBuilderFromSerialized(gridField.PropertyTypeId, entry.Value, out obj);
				deserializedCriteria[entry.Key] = obj;
				if (!gridField.MultiValue)
				{
					return new GridSerializer.FilterSVFieldComparison(gridField, this._rowFilterOperators["Equals"], obj);
				}
				return new GridSerializer.FilterMVFieldComparison(gridField, this._rowFilterOperators["ContainsValues"], new object[] { obj });
			}).ToArray<GridSerializer.IFilterExpression>();
			deserializedAutoFilterCriteria = deserializedCriteria;
			if (!array.Any<GridSerializer.IFilterExpression>())
			{
				return null;
			}
			return new GridSerializer.FilterLogicalAnd(array);
		}

		// Token: 0x06011EDE RID: 73438 RVA: 0x006E88F8 File Offset: 0x006E6AF8
		public static IEnumerable<string> GetFilterFields(string rowFilterXml)
		{
			IEnumerable<string> enumerable;
			if (string.IsNullOrEmpty(rowFilterXml))
			{
				enumerable = new string[0];
			}
			else
			{
				enumerable = from elem in GridSerializer.DeserializeAndValidateRowFilterXml(rowFilterXml).Root.Descendants("Field")
					select elem.Value;
			}
			return new HashSet<string>(enumerable);
		}

		// Token: 0x06011EDF RID: 73439 RVA: 0x006E8B94 File Offset: 0x006E6D94
		private GridSerializer.IFilterExpression DeserializeRowFilter()
		{
			if (string.IsNullOrEmpty(this.RowFilter))
			{
				return null;
			}
			XDocument xdocument = GridSerializer.DeserializeAndValidateRowFilterXml(this.RowFilter);
			Func<XElement, GridSerializer.IFilterExpression> ProcessElement = null;
			ProcessElement = delegate(XElement elem)
			{
				if (elem.Name == "LogicalOperator")
				{
					IEnumerable<GridSerializer.IFilterExpression> enumerable = elem.Elements().Select<XElement, GridSerializer.IFilterExpression>(ProcessElement);
					if (!elem.Attribute("Type").Value.Equals("And", StringComparison.InvariantCulture))
					{
						return new GridSerializer.FilterLogicalOr(enumerable);
					}
					return new GridSerializer.FilterLogicalAnd(enumerable);
				}
				else
				{
					string value = elem.Element("Field").Value;
					string value2 = elem.Element("Operator").Value;
					IEnumerable<string> enumerable2 = from el in elem.Elements("Operand")
						select el.Value;
					FilterComparisonOperator filterComparisonOperator;
					if (!this._rowFilterOperators.TryGetValue(value2, out filterComparisonOperator))
					{
						return new GridSerializer.FilterAlwaysTrue();
					}
					GridField field;
					if (!this.GridFieldMap.TryGetValue(value, out field))
					{
						return new GridSerializer.FilterAlwaysTrue();
					}
					if (!field.MultiValue && enumerable2.Count<string>() != 1)
					{
						return new GridSerializer.FilterAlwaysTrue();
					}
					if (field.MultiValue && filterComparisonOperator.MultiValueCompare == null)
					{
						return new GridSerializer.FilterAlwaysTrue();
					}
					if (!field.MultiValue && filterComparisonOperator.SingleValueCompare == null)
					{
						return new GridSerializer.FilterAlwaysTrue();
					}
					IOrderedEnumerable<object> orderedEnumerable = enumerable2.Select<string, object>(delegate(string str)
					{
						object obj;
						this._objectBuilderFromSerialized(field.PropertyTypeId, str, out obj);
						return obj;
					}).OrderBy<object, object>((object o) => o, new GridSerializer.GridFieldSingleValueComparer(field, true));
					if (!field.MultiValue)
					{
						return new GridSerializer.FilterSVFieldComparison(field, filterComparisonOperator, orderedEnumerable.First<object>());
					}
					return new GridSerializer.FilterMVFieldComparison(field, filterComparisonOperator, orderedEnumerable.ToArray<object>());
				}
			};
			return ProcessElement((XElement)xdocument.Element("Filter").FirstNode);
		}

		// Token: 0x06011EE0 RID: 73440 RVA: 0x006E8C24 File Offset: 0x006E6E24
		private static XDocument DeserializeAndValidateRowFilterXml(string serializedRowFilter)
		{
			if (GridSerializer.rowFilterSchemaSet.Count == 0)
			{
				lock (GridSerializer.rowFilterSchemaSet)
				{
					if (GridSerializer.rowFilterSchemaSet.Count == 0)
					{
						GridSerializer.rowFilterSchemaSet.Add("", XmlReader.Create(new StringReader(GridSerializer.rowFilterXsdMarkup)));
					}
				}
			}
			XDocument xdocument = XDocument.Parse(serializedRowFilter);
			StringBuilder errorMessages = new StringBuilder();
			xdocument.Validate(GridSerializer.rowFilterSchemaSet, delegate(object o, ValidationEventArgs e)
			{
				errorMessages.AppendLine(e.Message);
			});
			if (errorMessages.Length > 0)
			{
				throw new ArgumentException(errorMessages.ToString(), "RowFilter");
			}
			return xdocument;
		}

		// Token: 0x06011EE1 RID: 73441 RVA: 0x006E9030 File Offset: 0x006E7230
		private IDictionary<string, IEnumerable<GridSerializer.AutoFilterEntry>> ComputeAutoFilterEntries(IEnumerable<DataRow> unfilteredRows, IEnumerable<DataRow> partiallyFilteredRows)
		{
			IEnumerable<string> enumerable;
			if (this.AutoFilterColumnKeys == null)
			{
				enumerable = this.GridColumns.Select<GridColumn, string>((GridColumn column) => column.ColumnKey);
			}
			else
			{
				enumerable = this.AutoFilterColumnKeys;
			}
			IEnumerable<string> enumerable2 = enumerable;
			IEnumerable<DataRow> fullyFilteredExpandedRows = null;
			return enumerable2.ToDictionary<string, string, IEnumerable<GridSerializer.AutoFilterEntry>>((string columnKey) => columnKey, delegate(string columnKey)
			{
				if (!this.GridFieldMap.ContainsKey(columnKey))
				{
					return null;
				}
				GridField field = this.GridFieldMap[columnKey];
				GridColumn gridColumn = this.GridColumnMap[columnKey];
				if (!gridColumn.IsAutoFilterable || field.Localizer == null)
				{
					return null;
				}
				IEnumerable<DataRow> enumerable3;
				if (this.RowAutoFilter != null && this.RowAutoFilter.ContainsKey(columnKey))
				{
					IDictionary<string, string> dictionary = new Dictionary<string, string>(this.RowAutoFilter);
					dictionary.Remove(columnKey);
					IDictionary<string, object> dictionary2;
					GridSerializer.HierarchySet hierarchySet;
					enumerable3 = this.ExpandRows(unfilteredRows, this.ApplyRowAutoFilter(partiallyFilteredRows, dictionary, out dictionary2), true, out hierarchySet);
				}
				else
				{
					IDictionary<string, object> dictionary3;
					GridSerializer.HierarchySet hierarchySet2;
					enumerable3 = (fullyFilteredExpandedRows = ((fullyFilteredExpandedRows != null) ? fullyFilteredExpandedRows : this.ExpandRows(unfilteredRows, this.ApplyRowAutoFilter(partiallyFilteredRows, this.RowAutoFilter, out dictionary3), true, out hierarchySet2)));
				}
				DataColumn dc = this._sourceTable.Columns[columnKey];
				GridSerializer.AutoFilterInternalEntry[] arrayOfNullValue = new GridSerializer.AutoFilterInternalEntry[]
				{
					new GridSerializer.AutoFilterInternalEntry()
				};
				IEnumerable<GridSerializer.AutoFilterInternalEntry> enumerable4 = (field.MultiValue ? enumerable3.SelectMany<DataRow, GridSerializer.AutoFilterInternalEntry>(delegate(DataRow dr)
				{
					if (dr.Field<object>(dc) != null)
					{
						return ((IEnumerable<object>)dr.Field<object>(dc)).Select<object, GridSerializer.AutoFilterInternalEntry>((object obj) => new GridSerializer.AutoFilterInternalEntry
						{
							DataValue = obj,
							DataRow = dr
						});
					}
					return arrayOfNullValue;
				}) : enumerable3.Select<DataRow, GridSerializer.AutoFilterInternalEntry>((DataRow dr) => new GridSerializer.AutoFilterInternalEntry
				{
					DataValue = dr.Field<object>(dc),
					DataRow = dr
				}));
				GridSerializer.AutoFilterInternalEntry[] array = enumerable4.Distinct<GridSerializer.AutoFilterInternalEntry>(new GridSerializer.AutoFilterInternalEntryEqualityComparer(field)).Take<GridSerializer.AutoFilterInternalEntry>(51).ToArray<GridSerializer.AutoFilterInternalEntry>();
				if (array.Length > 50)
				{
					return new GridSerializer.AutoFilterEntry[0];
				}
				return array.Select<GridSerializer.AutoFilterInternalEntry, GridSerializer.AutoFilterEntry>((GridSerializer.AutoFilterInternalEntry afie) => new GridSerializer.AutoFilterEntry
				{
					DataValue = afie.DataValue,
					DisplayString = (GridSerializer.LocalizeSingleValueField(afie.DataRow, field, afie.DataValue) ?? string.Empty)
				}).OrderBy<GridSerializer.AutoFilterEntry, object>((GridSerializer.AutoFilterEntry afEntry) => afEntry.DataValue, new GridSerializer.GridFieldSingleValueComparer(field, false)).ToArray<GridSerializer.AutoFilterEntry>();
			});
		}

		// Token: 0x06011EE2 RID: 73442 RVA: 0x006E90C8 File Offset: 0x006E72C8
		private void AddOriginalPropertyValue(object recordKey, string fieldKey)
		{
			if (!this._originalPropertyValues.ContainsKey(recordKey))
			{
				this._originalPropertyValues[recordKey] = new Dictionary<string, object>();
			}
			this._originalPropertyValues[recordKey][fieldKey] = this.Index[recordKey][fieldKey];
		}

		// Token: 0x06011EE3 RID: 73443 RVA: 0x006E9118 File Offset: 0x006E7318
		private DataRowState? TryApplyLocalPropUpdate(Update update)
		{
			DataRowState? dataRowState = null;
			PropUpdate propUpdate = update as PropUpdate;
			if (propUpdate != null && this.Index.ContainsKey(propUpdate.RecordKey) && this._sourceTable.Columns.Contains(propUpdate.FieldKey))
			{
				if (propUpdate.NewProp.HasDataValue)
				{
					this.AddOriginalPropertyValue(propUpdate.RecordKey, propUpdate.FieldKey);
					GridField gridField = (this.GridFieldMap.ContainsKey(propUpdate.FieldKey) ? this.GridFieldMap[propUpdate.FieldKey] : null);
					this.Index[propUpdate.RecordKey].SetField(propUpdate.FieldKey, (gridField != null && gridField.MultiValue) ? GridSerializer.NormalizeMultiValueEntry(gridField, propUpdate.NewProp.DataValue) : propUpdate.NewProp.DataValue);
					dataRowState = new DataRowState?(DataRowState.Modified);
				}
				else if (propUpdate.NewProp.HasLocalizedValue)
				{
					bool flag = true;
					object obj;
					if (this.GridFieldMap.ContainsKey(propUpdate.FieldKey) && this.GridFieldMap[propUpdate.FieldKey].MultiValue)
					{
						string[] array = propUpdate.NewProp.LocalizedValue.Split(new string[] { this._listSeparator }, StringSplitOptions.RemoveEmptyEntries);
						List<object> list = (obj = new List<object>(array.Length));
						for (int i = 0; i < array.Length; i++)
						{
							object obj2;
							flag = this._objectBuilder(this.Index[propUpdate.RecordKey], propUpdate.FieldKey, array[i], out obj2);
							list.Add(obj2);
						}
					}
					else
					{
						flag = this._objectBuilder(this.Index[propUpdate.RecordKey], propUpdate.FieldKey, propUpdate.NewProp.LocalizedValue, out obj);
					}
					if (flag)
					{
						this.AddOriginalPropertyValue(propUpdate.RecordKey, propUpdate.FieldKey);
						this.Index[propUpdate.RecordKey].SetField(propUpdate.FieldKey, obj);
						dataRowState = new DataRowState?(DataRowState.Modified);
					}
				}
			}
			return dataRowState;
		}

		// Token: 0x06011EE4 RID: 73444 RVA: 0x006E9334 File Offset: 0x006E7534
		private DataRowState? TryApplyLocalDeleteUpdate(Update update)
		{
			DataRowState? dataRowState = null;
			RemoveRecordUpdate removeRecordUpdate = update as RemoveRecordUpdate;
			if (removeRecordUpdate != null && this.Index.ContainsKey(removeRecordUpdate.RecordKey))
			{
				if (this._completeHierarchyProvider == null)
				{
					if (this.IsHierarchyEnabled)
					{
						throw new ArgumentException("Hierarchy updates are only allowed when complete Hierarchy information has been provided.");
					}
				}
				else
				{
					this._completeHierarchyProvider.ApplyRemoveUpdate(removeRecordUpdate);
				}
				dataRowState = new DataRowState?(DataRowState.Deleted);
			}
			return dataRowState;
		}

		// Token: 0x06011EE5 RID: 73445 RVA: 0x006E9398 File Offset: 0x006E7598
		private DataRowState? TryApplyLocalOutlineLevelUpdate(Update update)
		{
			DataRowState? dataRowState = null;
			OutlineLevelUpdate outlineLevelUpdate = update as OutlineLevelUpdate;
			if (outlineLevelUpdate != null)
			{
				if (this._completeHierarchyProvider == null)
				{
					if (this.IsHierarchyEnabled)
					{
						throw new ArgumentException("Hierarchy updates are only allowed when complete Hierarchy information has been provided.");
					}
				}
				else
				{
					this._completeHierarchyProvider.ApplyLevelOutlineUpdate(outlineLevelUpdate);
					dataRowState = new DataRowState?(DataRowState.Modified);
				}
			}
			return dataRowState;
		}

		// Token: 0x06011EE6 RID: 73446 RVA: 0x006E9404 File Offset: 0x006E7604
		private DataRowState? TryApplyLocalInsertUpdate(Update update)
		{
			DataRowState? dataRowState = null;
			InsertRecordUpdate insertRecordUpdate = update as InsertRecordUpdate;
			if (insertRecordUpdate != null)
			{
				if (this._completeHierarchyProvider == null)
				{
					if (this.IsHierarchyEnabled)
					{
						throw new ArgumentException("Hierarchy updates are only allowed when complete Hierarchy information has been provided.");
					}
				}
				else
				{
					this._completeHierarchyProvider.ApplyInsertUpdate(insertRecordUpdate);
				}
				DataRow dataRow = this._sourceTable.NewRow();
				dataRow[this.KeyColumnName] = insertRecordUpdate.RecordKey;
				this.Index[insertRecordUpdate.RecordKey] = dataRow;
				this._sourceTable.Rows.Add(dataRow);
				if (insertRecordUpdate.DefaultValues != null)
				{
					foreach (KeyValuePair<string, object> keyValuePair in insertRecordUpdate.DefaultValues.Where<KeyValuePair<string, object>>((KeyValuePair<string, object> e) => this._sourceTable.Columns.Contains(e.Key)))
					{
						GridField gridField = (this.GridFieldMap.ContainsKey(keyValuePair.Key) ? this.GridFieldMap[keyValuePair.Key] : null);
						dataRow.SetField(keyValuePair.Key, (gridField != null && gridField.MultiValue) ? GridSerializer.NormalizeMultiValueEntry(gridField, keyValuePair.Value) : keyValuePair.Value);
					}
				}
				dataRowState = new DataRowState?(DataRowState.Added);
			}
			return dataRowState;
		}

		// Token: 0x06011EE7 RID: 73447 RVA: 0x006E9558 File Offset: 0x006E7758
		private void ApplyLocalChanges()
		{
			this.ApplyLocalChangesWithFilter(null);
		}

		// Token: 0x06011EE8 RID: 73448 RVA: 0x006E9564 File Offset: 0x006E7764
		private void ApplyLocalChangesWithFilter(Predicate<Update> filter)
		{
			if (this._objectBuilder != null && this._localChanges != null)
			{
				foreach (Update update in Change.GetUpdates(this._localChanges))
				{
					if (filter == null || filter(update))
					{
						DataRowState? dataRowState = new DataRowState?(this.TryApplyLocalPropUpdate(update) ?? this.TryApplyLocalDeleteUpdate(update) ?? this.TryApplyLocalInsertUpdate(update) ?? this.TryApplyLocalOutlineLevelUpdate(update) ?? DataRowState.Unchanged);
						this._clientChangedRows[update.RecordKey] = dataRowState.Value;
					}
				}
			}
		}

		// Token: 0x06011EE9 RID: 73449 RVA: 0x006E9668 File Offset: 0x006E7868
		private void CheckColumnsAndFields()
		{
			foreach (GridColumn gridColumn in this.GridColumns)
			{
				if (!this.GridFieldMap.ContainsKey(gridColumn.FieldKey))
				{
					throw new InvalidOperationException("Columns must have valid field references");
				}
			}
			if (this._pivotedColumns != null)
			{
				foreach (PivotedGridColumn pivotedGridColumn in this._pivotedColumns)
				{
					foreach (string text in pivotedGridColumn.FieldKeys)
					{
						if (!this.GridFieldMap.ContainsKey(text))
						{
							throw new InvalidOperationException("Pivoted columns must have valid field references");
						}
					}
				}
			}
			foreach (GridField gridField in this.GridFields)
			{
				if (!gridField.SerializeDataValue && !gridField.SerializeLocalizedValue)
				{
					throw new InvalidOperationException("GridFields must have at least one of SerializeDataValue or SerializeLocalizedValue set to True");
				}
			}
		}

		// Token: 0x1700578A RID: 22410
		// (get) Token: 0x06011EEA RID: 73450 RVA: 0x006E97BC File Offset: 0x006E79BC
		private string DummyColumnName
		{
			get
			{
				if (this._dummyColumnName == null)
				{
					this._dummyColumnName = "!";
					while (this._sourceTable.Columns.Contains(this._dummyColumnName))
					{
						this._dummyColumnName += "!";
					}
				}
				return this._dummyColumnName;
			}
		}

		// Token: 0x06011EEB RID: 73451 RVA: 0x006E9812 File Offset: 0x006E7A12
		private void NormalizeMultiValueFields()
		{
			this.NormalizeMultiValueFieldsWithFilter(null, this._sourceTable);
		}

		// Token: 0x06011EEC RID: 73452 RVA: 0x006E9824 File Offset: 0x006E7A24
		private void NormalizeMultiValueFieldsWithFilter(Predicate<GridField> filter, DataTable toUpdate)
		{
			foreach (GridField gridField in this.GridFields)
			{
				if ((filter == null || filter(gridField)) && gridField.MultiValue && toUpdate.Columns.Contains(gridField.FieldKey))
				{
					DataColumn dataColumn = toUpdate.Columns[gridField.FieldKey];
					dataColumn.ColumnName = this.DummyColumnName;
					DataColumn dataColumn2 = toUpdate.Columns.Add(gridField.FieldKey, typeof(IEnumerable<object>));
					GridSerializer.GridFieldSingleValueComparer gridFieldSingleValueComparer = new GridSerializer.GridFieldSingleValueComparer(gridField, true);
					foreach (object obj in toUpdate.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow[dataColumn2] = GridSerializer.NormalizeMultiValueEntry(gridFieldSingleValueComparer, dataRow.Field<object>(dataColumn));
					}
					toUpdate.Columns.Remove(dataColumn);
				}
			}
		}

		// Token: 0x06011EED RID: 73453 RVA: 0x006E9954 File Offset: 0x006E7B54
		private static IEnumerable<object> NormalizeMultiValueEntry(GridField field, object entry)
		{
			return GridSerializer.NormalizeMultiValueEntry(new GridSerializer.GridFieldSingleValueComparer(field, true), entry);
		}

		// Token: 0x06011EEE RID: 73454 RVA: 0x006E9994 File Offset: 0x006E7B94
		private static IEnumerable<object> NormalizeMultiValueEntry(GridSerializer.GridFieldSingleValueComparer comparer, object entry)
		{
			IEnumerable<object> enumerable = null;
			try
			{
				if (entry != null)
				{
					object[] array = ((IEnumerable)entry).OfType<object>().Where<object>(delegate(object obj)
					{
						if (obj == null)
						{
							return false;
						}
						string text = obj as string;
						return text == null || text.Length != 0;
					}).Distinct<object>(comparer)
						.OrderBy<object, object>((object o) => o, comparer)
						.ToArray<object>();
					enumerable = ((array.Length == 0) ? null : array);
				}
			}
			catch (InvalidCastException)
			{
				if (!(entry is IEnumerable))
				{
					throw new InvalidOperationException("Objects appearing in MultiValue fields in the source table must implement IEnumerable, be null or be DBNull");
				}
				throw;
			}
			return enumerable;
		}

		// Token: 0x06011EEF RID: 73455 RVA: 0x006E9A38 File Offset: 0x006E7C38
		private void SetupOperationalConstants()
		{
			this._gridOperationalConstantsFieldKeyMap[GridSerializer.GridOperationalConstants.HierarchyOutlineText] = this.HierarchyOutlineTextColumnName;
			this._gridOperationalConstantsFieldKeyMap[GridSerializer.GridOperationalConstants.HierarchyOutlineLevel] = this.HierarchyOutlineLevelColumnName;
			this._gridOperationalConstantsFieldKeyMap[GridSerializer.GridOperationalConstants.GroupingOutlineLevel] = this.GroupingOutlineLevelColumnName;
			this._gridOperationalConstantsFieldKeyMap[GridSerializer.GridOperationalConstants.HierarchyDescendantCount] = this.HierarchyDescendantCountColumnName;
			this._gridOperationalConstantsFieldKeyMap[GridSerializer.GridOperationalConstants.GroupingDescendantCount] = this.GroupingDescendantCountColumnName;
			this._gridOperationalConstantsFieldKeyMap[GridSerializer.GridOperationalConstants.GanttDependents] = this.GanttDependentsColumnName;
			this._gridOperationalConstantsFieldKeyMap[GridSerializer.GridOperationalConstants.GanttBarStyleIds] = this.GanttBarStyleIdsColumnName;
			this._gridOperationalConstantsFieldKeyMap[GridSerializer.GridOperationalConstants.GridRowStyleId] = this.GridRowStyleIdColumnName;
			this._gridOperationalConstantsFieldKeyMap[GridSerializer.GridOperationalConstants.RecordEditMode] = this.RecordEditModeColumnName;
		}

		// Token: 0x06011EF0 RID: 73456 RVA: 0x006E9AE8 File Offset: 0x006E7CE8
		private IDictionary<string, object> CreateMetaData(uint? computedRecordKeyHash, bool? recordKeyOrderChanged, int? groupingDepth)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			switch (this.Mode)
			{
			case SerializeMode.Full:
			case SerializeMode.TableView:
				dictionary["GridOperationalConstantsFieldKeyMap"] = this._gridOperationalConstantsFieldKeyMap;
				dictionary["KeyColumnName"] = this.KeyColumnName;
				dictionary["IsGanttEnabled"] = this.IsGanttEnabled;
				break;
			case SerializeMode.RowView:
				break;
			case SerializeMode.Slice:
				goto IL_00BF;
			case SerializeMode.AutoFilter:
				return dictionary;
			default:
				return dictionary;
			}
			dictionary["IsSorted"] = true;
			dictionary["GroupingLevel"] = ((groupingDepth == null) ? 0 : groupingDepth.Value);
			dictionary["IsHierarchyEnabled"] = this.IsHierarchyEnabled;
			dictionary["GroupingPrefix"] = this.GroupingRecordKeyPrefix;
			IL_00BF:
			if (computedRecordKeyHash != null)
			{
				dictionary["RecordKeyHash"] = computedRecordKeyHash;
			}
			if (recordKeyOrderChanged != null)
			{
				dictionary["RecordKeyOrderChanged"] = recordKeyOrderChanged;
			}
			return dictionary;
		}

		// Token: 0x06011EF1 RID: 73457 RVA: 0x006E9BE9 File Offset: 0x006E7DE9
		private bool IsGroupingRecord(DataRow dr)
		{
			return dr[this.KeyColumnName].ToString().StartsWith(this.GroupingRecordKeyPrefix, StringComparison.Ordinal);
		}

		// Token: 0x06011EF2 RID: 73458 RVA: 0x006E9C60 File Offset: 0x006E7E60
		private IEnumerable<DataRow> CreateLocalizedData(IEnumerable<DataRow> unlocalizedSlicedRows)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			foreach (GridField gridField in this.GridFields)
			{
				if (gridField.SerializeLocalizedValue && gridField.Localizer != null)
				{
					dataTable.Columns.Add(gridField.FieldKey, typeof(string));
				}
			}
			List<DataRow> list = new List<DataRow>();
			using (IEnumerator<DataRow> enumerator2 = unlocalizedSlicedRows.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					DataRow dr = enumerator2.Current;
					DataRow dataRow = dataTable.NewRow();
					foreach (GridField gridField2 in this.GridFields.Where<GridField>((GridField gf) => gf.SerializeLocalizedValue && gf.Localizer != null && (!(gf.FieldKey == this.KeyColumnName) || !this.IsGroupingRecord(dr))))
					{
						string text = this.LocalizeField(dr, gridField2, dr.Field<object>(gridField2.FieldKey));
						if (!string.IsNullOrEmpty(text))
						{
							dataRow[gridField2.FieldKey] = text;
						}
					}
					list.Add(dataRow);
				}
			}
			return list;
		}

		// Token: 0x06011EF3 RID: 73459 RVA: 0x006E9DE4 File Offset: 0x006E7FE4
		private static string LocalizeSingleValueField(DataRow dr, GridField field, object dataValue)
		{
			if (field.Localizer == null)
			{
				return string.Empty;
			}
			return field.Localizer(dr, (dataValue == DBNull.Value) ? null : dataValue);
		}

		// Token: 0x06011EF4 RID: 73460 RVA: 0x006E9EC4 File Offset: 0x006E80C4
		private void TrimUnlocalizedDataTableColumns(DataTable dt)
		{
			HashSet<string> opConstFields = new HashSet<string>(this._gridOperationalConstantsFieldKeyMap.Values);
			(from dc in dt.Columns.OfType<DataColumn>()
				where !string.Equals(dc.ColumnName, this.KeyColumnName, StringComparison.Ordinal) && !opConstFields.Contains(dc.ColumnName) && ((this.GridFieldMap.ContainsKey(dc.ColumnName) && !this.GridFieldMap[dc.ColumnName].SerializeDataValue) || (!this.IncludeNonGridFields && !this.GridFieldMap.ContainsKey(dc.ColumnName)))
				select dc).ToList<DataColumn>().ForEach(delegate(DataColumn dc)
			{
				dt.Columns.Remove(dc);
			});
		}

		// Token: 0x06011EF5 RID: 73461 RVA: 0x006E9F6C File Offset: 0x006E816C
		private static int CompareFields(object left, object right, bool strict, GridField field)
		{
			if (!field.MultiValue)
			{
				return field.Compare(left, right, strict);
			}
			if (left != null)
			{
				if (((IEnumerable)left).OfType<object>().All<object>((object o) => field.Compare(o, null, strict) == 0))
				{
					left = null;
				}
			}
			if (right != null)
			{
				if (((IEnumerable)right).OfType<object>().All<object>((object o) => field.Compare(o, null, strict) == 0))
				{
					right = null;
				}
			}
			if (left != null && right != null)
			{
				IEnumerator enumerator = ((IEnumerable)left).GetEnumerator();
				IEnumerator enumerator2 = ((IEnumerable)right).GetEnumerator();
				bool flag;
				for (;;)
				{
					flag = enumerator.MoveNext();
					bool flag2 = enumerator2.MoveNext();
					if (flag != flag2)
					{
						break;
					}
					if (flag)
					{
						int num = field.Compare(enumerator.Current, enumerator2.Current, strict);
						if (num != 0)
						{
							return num;
						}
					}
					if (!flag)
					{
						return 0;
					}
				}
				if (!flag)
				{
					return -1;
				}
				return 1;
			}
			if (left != null)
			{
				return 1;
			}
			if (right != null)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06011EF6 RID: 73462 RVA: 0x006EA08C File Offset: 0x006E828C
		private bool RowDeletedByClientChanges(object key)
		{
			DataRowState dataRowState;
			return this._clientChangedRows.TryGetValue(key, out dataRowState) && dataRowState == DataRowState.Deleted;
		}

		// Token: 0x0400BB3E RID: 47934
		public const string DefaultGroupingRecordKeyPrefix = "grp_";

		// Token: 0x0400BB3F RID: 47935
		public const string DefaultGanttBarStyleIdsColumnName = "_GANTTBARSTYLEIDS";

		// Token: 0x0400BB40 RID: 47936
		public const string DefaultGridRowStyleIdColumnName = "_GRIDROWSTYLEID";

		// Token: 0x0400BB41 RID: 47937
		public const string DefaultGroupingDescendantCountColumnName = "_GRPDESC";

		// Token: 0x0400BB42 RID: 47938
		public const string DefaultGroupingOutlineLevelColumnName = "_GRPLVL";

		// Token: 0x0400BB43 RID: 47939
		public const string DefaultGroupingParentKeyColumnName = "_GRPPAR";

		// Token: 0x0400BB44 RID: 47940
		public const string DefaultHierarchyDescendantCountColumnName = "_HIERDESC";

		// Token: 0x0400BB45 RID: 47941
		public const string DefaultHierarchyOutlineLevelColumnName = "_HIERLEVEL";

		// Token: 0x0400BB46 RID: 47942
		public const string DefaultRecordEditModeColumnName = "_EDITMODE";

		// Token: 0x0400BB47 RID: 47943
		private Dictionary<GridSerializer.GridOperationalConstants, string> _gridOperationalConstantsFieldKeyMap = new Dictionary<GridSerializer.GridOperationalConstants, string>();

		// Token: 0x0400BB48 RID: 47944
		private DataTable _sourceTable;

		// Token: 0x0400BB49 RID: 47945
		private DataTable _explicitFilteredRows;

		// Token: 0x0400BB4A RID: 47946
		private IDictionary<string, object> _ganttInfo;

		// Token: 0x0400BB4B RID: 47947
		private bool _isHierarchyEnabled;

		// Token: 0x0400BB4C RID: 47948
		private bool _hierarchyReserved;

		// Token: 0x0400BB4D RID: 47949
		private GanttStyleInfo _ganttStyleInfo;

		// Token: 0x0400BB4E RID: 47950
		private PostFilterUpdate _gridCellStyleUpdater;

		// Token: 0x0400BB4F RID: 47951
		private PostFilterUpdate _recordEditModeUpdater;

		// Token: 0x0400BB50 RID: 47952
		private IDictionary<string, LookupTypeInfo> _lookupTypes;

		// Token: 0x0400BB51 RID: 47953
		private IEnumerable<GridField> _fields;

		// Token: 0x0400BB52 RID: 47954
		private IEnumerable<GridColumn> _columns;

		// Token: 0x0400BB53 RID: 47955
		private IEnumerable<PivotedGridColumn> _pivotedColumns;

		// Token: 0x0400BB54 RID: 47956
		private PopulateGroupingRows _fnPopulateGroupingRows;

		// Token: 0x0400BB55 RID: 47957
		private FieldOrderCollection _groupedColumns;

		// Token: 0x0400BB56 RID: 47958
		private IEnumerable<object> _groupingGridRowStyleIds;

		// Token: 0x0400BB57 RID: 47959
		private IEnumerable<object> _groupingGanttBarStyleIds;

		// Token: 0x0400BB58 RID: 47960
		private bool _ganttReserved;

		// Token: 0x0400BB59 RID: 47961
		private ObjectBuilderFromLocalized _objectBuilder;

		// Token: 0x0400BB5A RID: 47962
		private ObjectBuilderFromSerialized _objectBuilderFromSerialized;

		// Token: 0x0400BB5B RID: 47963
		private List<Change> _localChanges;

		// Token: 0x0400BB5C RID: 47964
		private List<Update> _postViewIndexRelatedChanges;

		// Token: 0x0400BB5D RID: 47965
		private IDictionary<object, DataRowState> _clientChangedRows = new Dictionary<object, DataRowState>();

		// Token: 0x0400BB5E RID: 47966
		private IDictionary<object, IDictionary<string, object>> _originalPropertyValues = new Dictionary<object, IDictionary<string, object>>();

		// Token: 0x0400BB5F RID: 47967
		private bool _enableHierarchicalGrouping;

		// Token: 0x0400BB60 RID: 47968
		private IEnumerable<object> _hierarchyStateKeys;

		// Token: 0x0400BB61 RID: 47969
		private uint? _hierarchyExpandLevel;

		// Token: 0x0400BB62 RID: 47970
		private IDictionary<string, FilterComparisonOperator> _rowFilterOperators;

		// Token: 0x0400BB63 RID: 47971
		private bool _serializeUnfilteredHierarchy;

		// Token: 0x0400BB64 RID: 47972
		private GridSerializer.ICompleteHierarchyProvider<object> _completeHierarchyProvider;

		// Token: 0x0400BB65 RID: 47973
		private HierarchyValidationMode _hierarchyValidationMode;

		// Token: 0x0400BB66 RID: 47974
		internal bool _bSharePointGrid;

		// Token: 0x0400BB67 RID: 47975
		public IDictionary<string, HashSet<object>> groupValuesToBeFiltered;

		// Token: 0x0400BB68 RID: 47976
		internal IDictionary<string, string> FilterState;

		// Token: 0x0400BB69 RID: 47977
		private IDictionary<string, object> _additionalParams;

		// Token: 0x0400BB6A RID: 47978
		private IDictionary<string, CellStyle> _cellStyles;

		// Token: 0x0400BB6B RID: 47979
		private string _listSeparator = ";";

		// Token: 0x0400BB6C RID: 47980
		private IDictionary<string, GridField> _fieldMap;

		// Token: 0x0400BB6D RID: 47981
		private IDictionary<string, GridColumn> _columnMap;

		// Token: 0x0400BB6E RID: 47982
		private IDictionary<object, DataRow> _index;

		// Token: 0x0400BB6F RID: 47983
		private IDictionary<Type, JsonEncoder> _jsonEncoders;

		// Token: 0x0400BB70 RID: 47984
		private static readonly FilterComparisonOperator[] _builtInOperators = new FilterComparisonOperator[]
		{
			new GridSerializer.EqualsOperator(),
			new GridSerializer.NotEqualOperator(),
			new GridSerializer.LessThanOperator(),
			new GridSerializer.LessThanOrEqualOperator(),
			new GridSerializer.GreaterThanOperator(),
			new GridSerializer.GreaterThanOrEqualOperator(),
			new GridSerializer.BeginsWithOperator(),
			new GridSerializer.ContainsOperator(),
			new GridSerializer.ExcludesOperator(),
			new GridSerializer.ContainsValuesOperator(),
			new GridSerializer.ExcludesValuesOperator()
		};

		// Token: 0x0400BB71 RID: 47985
		private static XmlSchemaSet rowFilterSchemaSet = new XmlSchemaSet();

		// Token: 0x0400BB72 RID: 47986
		private static string rowFilterXsdMarkup = "\r\n            <xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>\r\n                <xs:element name='Filter'>\r\n                    <xs:complexType>\r\n                        <xs:sequence>\r\n                            <xs:choice>\r\n                                <xs:element name='FieldComparison' type='FieldComparison' />\r\n                                <xs:element name='LogicalOperator' type='LogicalOperator' />\r\n                            </xs:choice>\r\n                        </xs:sequence>\r\n                    </xs:complexType>\r\n                </xs:element>\r\n\r\n                <xs:complexType name='FieldComparison'>\r\n                    <xs:sequence>\r\n                        <xs:element name='Field' type='xs:string' />\r\n                        <xs:element name='Operator' type='xs:string' />\r\n                        <xs:element name='Operand' type='xs:anyType' maxOccurs='unbounded' />\r\n                    </xs:sequence>\r\n                </xs:complexType>\r\n\r\n                <xs:complexType name='LogicalOperator'>\r\n                    <xs:sequence minOccurs='2' maxOccurs='unbounded'>\r\n                        <xs:choice>\r\n                            <xs:element name='FieldComparison' type='FieldComparison' />\r\n                            <xs:element name='LogicalOperator' type='LogicalOperator' />\r\n                        </xs:choice>\r\n                    </xs:sequence>\r\n                    <xs:attribute name='Type' type='LogicalOperatorType' use='required' />\r\n                </xs:complexType>\r\n\r\n                <xs:simpleType name='LogicalOperatorType'>\r\n                    <xs:restriction base='xs:string'>\r\n                        <xs:enumeration value='And' />\r\n                        <xs:enumeration value='Or' />\r\n                    </xs:restriction>\r\n                </xs:simpleType>\r\n            </xs:schema>";

		// Token: 0x0400BB73 RID: 47987
		private string _dummyColumnName;

		// Token: 0x02001C3D RID: 7229
		private enum GridOperationalConstants
		{
			// Token: 0x0400BBAF RID: 48047
			HierarchyOutlineText,
			// Token: 0x0400BBB0 RID: 48048
			HierarchyOutlineLevel,
			// Token: 0x0400BBB1 RID: 48049
			GroupingOutlineLevel,
			// Token: 0x0400BBB2 RID: 48050
			HierarchyDescendantCount,
			// Token: 0x0400BBB3 RID: 48051
			GroupingDescendantCount,
			// Token: 0x0400BBB4 RID: 48052
			GanttDependents,
			// Token: 0x0400BBB5 RID: 48053
			GanttBarStyleIds,
			// Token: 0x0400BBB6 RID: 48054
			GridRowStyleId,
			// Token: 0x0400BBB7 RID: 48055
			RecordEditMode
		}

		// Token: 0x02001C3E RID: 7230
		private static class Crc32
		{
			// Token: 0x06011F25 RID: 73509 RVA: 0x006EA13C File Offset: 0x006E833C
			public static uint GetCrc32(IEnumerable<string> strings)
			{
				uint num = uint.MaxValue;
				foreach (string text in strings)
				{
					for (int i = 0; i < text.Length; i++)
					{
						num = (num >> 8) ^ GridSerializer.Crc32.CrcTable[(int)((UIntPtr)((num & 255U) ^ (uint)((byte)text[i])))];
					}
				}
				return num ^ uint.MaxValue;
			}

			// Token: 0x0400BBB8 RID: 48056
			private static uint[] CrcTable = new uint[]
			{
				0U, 1996959894U, 3993919788U, 2567524794U, 124634137U, 1886057615U, 3915621685U, 2657392035U, 249268274U, 2044508324U,
				3772115230U, 2547177864U, 162941995U, 2125561021U, 3887607047U, 2428444049U, 498536548U, 1789927666U, 4089016648U, 2227061214U,
				450548861U, 1843258603U, 4107580753U, 2211677639U, 325883990U, 1684777152U, 4251122042U, 2321926636U, 335633487U, 1661365465U,
				4195302755U, 2366115317U, 997073096U, 1281953886U, 3579855332U, 2724688242U, 1006888145U, 1258607687U, 3524101629U, 2768942443U,
				901097722U, 1119000684U, 3686517206U, 2898065728U, 853044451U, 1172266101U, 3705015759U, 2882616665U, 651767980U, 1373503546U,
				3369554304U, 3218104598U, 565507253U, 1454621731U, 3485111705U, 3099436303U, 671266974U, 1594198024U, 3322730930U, 2970347812U,
				795835527U, 1483230225U, 3244367275U, 3060149565U, 1994146192U, 31158534U, 2563907772U, 4023717930U, 1907459465U, 112637215U,
				2680153253U, 3904427059U, 2013776290U, 251722036U, 2517215374U, 3775830040U, 2137656763U, 141376813U, 2439277719U, 3865271297U,
				1802195444U, 476864866U, 2238001368U, 4066508878U, 1812370925U, 453092731U, 2181625025U, 4111451223U, 1706088902U, 314042704U,
				2344532202U, 4240017532U, 1658658271U, 366619977U, 2362670323U, 4224994405U, 1303535960U, 984961486U, 2747007092U, 3569037538U,
				1256170817U, 1037604311U, 2765210733U, 3554079995U, 1131014506U, 879679996U, 2909243462U, 3663771856U, 1141124467U, 855842277U,
				2852801631U, 3708648649U, 1342533948U, 654459306U, 3188396048U, 3373015174U, 1466479909U, 544179635U, 3110523913U, 3462522015U,
				1591671054U, 702138776U, 2966460450U, 3352799412U, 1504918807U, 783551873U, 3082640443U, 3233442989U, 3988292384U, 2596254646U,
				62317068U, 1957810842U, 3939845945U, 2647816111U, 81470997U, 1943803523U, 3814918930U, 2489596804U, 225274430U, 2053790376U,
				3826175755U, 2466906013U, 167816743U, 2097651377U, 4027552580U, 2265490386U, 503444072U, 1762050814U, 4150417245U, 2154129355U,
				426522225U, 1852507879U, 4275313526U, 2312317920U, 282753626U, 1742555852U, 4189708143U, 2394877945U, 397917763U, 1622183637U,
				3604390888U, 2714866558U, 953729732U, 1340076626U, 3518719985U, 2797360999U, 1068828381U, 1219638859U, 3624741850U, 2936675148U,
				906185462U, 1090812512U, 3747672003U, 2825379669U, 829329135U, 1181335161U, 3412177804U, 3160834842U, 628085408U, 1382605366U,
				3423369109U, 3138078467U, 570562233U, 1426400815U, 3317316542U, 2998733608U, 733239954U, 1555261956U, 3268935591U, 3050360625U,
				752459403U, 1541320221U, 2607071920U, 3965973030U, 1969922972U, 40735498U, 2617837225U, 3943577151U, 1913087877U, 83908371U,
				2512341634U, 3803740692U, 2075208622U, 213261112U, 2463272603U, 3855990285U, 2094854071U, 198958881U, 2262029012U, 4057260610U,
				1759359992U, 534414190U, 2176718541U, 4139329115U, 1873836001U, 414664567U, 2282248934U, 4279200368U, 1711684554U, 285281116U,
				2405801727U, 4167216745U, 1634467795U, 376229701U, 2685067896U, 3608007406U, 1308918612U, 956543938U, 2808555105U, 3495958263U,
				1231636301U, 1047427035U, 2932959818U, 3654703836U, 1088359270U, 936918000U, 2847714899U, 3736837829U, 1202900863U, 817233897U,
				3183342108U, 3401237130U, 1404277552U, 615818150U, 3134207493U, 3453421203U, 1423857449U, 601450431U, 3009837614U, 3294710456U,
				1567103746U, 711928724U, 3020668471U, 3272380065U, 1510334235U, 755167117U
			};
		}

		// Token: 0x02001C3F RID: 7231
		[DataContract]
		internal class HierarchyState : IJsonSerializable
		{
			// Token: 0x1700578B RID: 22411
			// (get) Token: 0x06011F27 RID: 73511 RVA: 0x006EA5CC File Offset: 0x006E87CC
			// (set) Token: 0x06011F28 RID: 73512 RVA: 0x006EA5D4 File Offset: 0x006E87D4
			[DataMember]
			public List<object> recordKeys { get; set; }

			// Token: 0x1700578C RID: 22412
			// (get) Token: 0x06011F29 RID: 73513 RVA: 0x006EA5DD File Offset: 0x006E87DD
			// (set) Token: 0x06011F2A RID: 73514 RVA: 0x006EA5E5 File Offset: 0x006E87E5
			[DataMember]
			public List<int> recordIdxs { get; set; }

			// Token: 0x1700578D RID: 22413
			// (get) Token: 0x06011F2B RID: 73515 RVA: 0x006EA5EE File Offset: 0x006E87EE
			// (set) Token: 0x06011F2C RID: 73516 RVA: 0x006EA5F6 File Offset: 0x006E87F6
			[DataMember]
			public List<int> recordDescendantCounts { get; set; }

			// Token: 0x06011F2D RID: 73517 RVA: 0x006EA5FF File Offset: 0x006E87FF
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			public string ToJson(Serializer s)
			{
				return JsonUtility.SerializeToJsonFromProperties(s, this);
			}
		}

		// Token: 0x02001C40 RID: 7232
		[DataContract]
		protected class SerializedUpdate<T>
		{
			// Token: 0x0400BBBC RID: 48060
			[DataMember]
			public T recordKey;

			// Token: 0x0400BBBD RID: 48061
			[DataMember]
			public int type;

			// Token: 0x0400BBBE RID: 48062
			[DataMember]
			public string fieldKey;

			// Token: 0x0400BBBF RID: 48063
			[DataMember]
			public int newOutlineLevel;

			// Token: 0x0400BBC0 RID: 48064
			[DataMember]
			public T afterRecordKey;

			// Token: 0x0400BBC1 RID: 48065
			[DataMember]
			public GridSerializer.SerializedProp newProp;

			// Token: 0x0400BBC2 RID: 48066
			[DataMember]
			public int levelDelta;
		}

		// Token: 0x02001C41 RID: 7233
		[DataContract]
		protected class SerializedProp
		{
			// Token: 0x0400BBC3 RID: 48067
			[DataMember]
			public bool hasDataValue;

			// Token: 0x0400BBC4 RID: 48068
			[DataMember]
			public bool hasLocalizedValue;

			// Token: 0x0400BBC5 RID: 48069
			[DataMember]
			public string localizedValue;

			// Token: 0x0400BBC6 RID: 48070
			[DataMember]
			public string dataValue;
		}

		// Token: 0x02001C42 RID: 7234
		[DataContract]
		protected class SerializedChange<T>
		{
			// Token: 0x0400BBC7 RID: 48071
			[DataMember]
			public int changeNumber;

			// Token: 0x0400BBC8 RID: 48072
			[DataMember]
			public List<GridSerializer.SerializedUpdate<T>> updates;
		}

		// Token: 0x02001C43 RID: 7235
		internal class HierarchyQueryNode : IHierarchyQueryNode
		{
			// Token: 0x1700578E RID: 22414
			// (get) Token: 0x06011F32 RID: 73522 RVA: 0x006EA628 File Offset: 0x006E8828
			// (set) Token: 0x06011F33 RID: 73523 RVA: 0x006EA630 File Offset: 0x006E8830
			public int OutlineLevel { get; set; }

			// Token: 0x1700578F RID: 22415
			// (get) Token: 0x06011F34 RID: 73524 RVA: 0x006EA639 File Offset: 0x006E8839
			// (set) Token: 0x06011F35 RID: 73525 RVA: 0x006EA641 File Offset: 0x006E8841
			public bool IsParent { get; set; }

			// Token: 0x17005790 RID: 22416
			// (get) Token: 0x06011F36 RID: 73526 RVA: 0x006EA64A File Offset: 0x006E884A
			// (set) Token: 0x06011F37 RID: 73527 RVA: 0x006EA652 File Offset: 0x006E8852
			public object Key { get; set; }

			// Token: 0x17005791 RID: 22417
			// (get) Token: 0x06011F38 RID: 73528 RVA: 0x006EA65B File Offset: 0x006E885B
			// (set) Token: 0x06011F39 RID: 73529 RVA: 0x006EA663 File Offset: 0x006E8863
			public object ParentKey { get; set; }
		}

		// Token: 0x02001C44 RID: 7236
		private interface IRowIndexView
		{
			// Token: 0x17005792 RID: 22418
			DataRow this[int i] { get; }

			// Token: 0x06011F3C RID: 73532
			object KeyAt(int i);

			// Token: 0x17005793 RID: 22419
			// (get) Token: 0x06011F3D RID: 73533
			int Count { get; }
		}

		// Token: 0x02001C45 RID: 7237
		private class ArrayRowIndexView : GridSerializer.IRowIndexView
		{
			// Token: 0x17005794 RID: 22420
			public DataRow this[int i]
			{
				get
				{
					return this._items[i];
				}
			}

			// Token: 0x17005795 RID: 22421
			// (get) Token: 0x06011F3F RID: 73535 RVA: 0x006EA67E File Offset: 0x006E887E
			public int Count
			{
				get
				{
					return this._items.Length;
				}
			}

			// Token: 0x06011F40 RID: 73536 RVA: 0x006EA688 File Offset: 0x006E8888
			public object KeyAt(int i)
			{
				return this[i][this._keyColumn];
			}

			// Token: 0x06011F41 RID: 73537 RVA: 0x006EA69C File Offset: 0x006E889C
			public ArrayRowIndexView(DataRow[] items, string keyColumn)
			{
				this._items = items;
				this._keyColumn = (items.Any<DataRow>() ? items.First<DataRow>().Table.Columns[keyColumn] : null);
			}

			// Token: 0x0400BBCD RID: 48077
			private DataRow[] _items;

			// Token: 0x0400BBCE RID: 48078
			private DataColumn _keyColumn;
		}

		// Token: 0x02001C46 RID: 7238
		private class MutableRowIndexView : GridSerializer.IRowIndexView
		{
			// Token: 0x17005796 RID: 22422
			public DataRow this[int i]
			{
				get
				{
					return this._drIndex[this._keys[i]];
				}
			}

			// Token: 0x17005797 RID: 22423
			// (get) Token: 0x06011F43 RID: 73539 RVA: 0x006EA6EB File Offset: 0x006E88EB
			public int Count
			{
				get
				{
					return this._keys.Count;
				}
			}

			// Token: 0x06011F44 RID: 73540 RVA: 0x006EA6F8 File Offset: 0x006E88F8
			public object KeyAt(int i)
			{
				return this._keys[i];
			}

			// Token: 0x06011F45 RID: 73541 RVA: 0x006EA72C File Offset: 0x006E892C
			public MutableRowIndexView(IEnumerable<DataRow> rows, IEnumerable<Update> postViewIndexUpdates, DataColumn keyColumn)
			{
				this._drIndex = rows.ToDictionary<DataRow, object>((DataRow dr) => dr[keyColumn]);
				this.ProcessUpdatesAndPopulateKeys(rows.Select<DataRow, object>((DataRow dr) => dr[keyColumn]), postViewIndexUpdates);
			}

			// Token: 0x06011F46 RID: 73542 RVA: 0x006EA78C File Offset: 0x006E898C
			private void ProcessUpdatesAndPopulateKeys(IEnumerable<object> keys, IEnumerable<Update> postViewIndexUpdates)
			{
				GridSerializer.MutableRowIndexView.MutableKeyIndex<object> mutableKeyIndex = new GridSerializer.MutableRowIndexView.MutableKeyIndex<object>(keys);
				foreach (Update update in postViewIndexUpdates)
				{
					bool flag = true;
					if (update.Type == Update.UpdateType.Insert)
					{
						InsertRecordUpdate insertRecordUpdate = update as InsertRecordUpdate;
						flag = mutableKeyIndex.Insert(insertRecordUpdate.RecordKey, insertRecordUpdate.AfterRecordKey);
					}
					else if (update.Type == Update.UpdateType.Delete)
					{
						flag = mutableKeyIndex.Remove(update.RecordKey);
					}
					if (!flag)
					{
						ULS.SendTraceTag(1731343462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Tried to insert after or delete a record that was not found on the server. Key being updated was {0}.", new object[] { update.RecordKey });
					}
				}
				this._keys = mutableKeyIndex.ToList<object>();
			}

			// Token: 0x0400BBCF RID: 48079
			private IList<object> _keys;

			// Token: 0x0400BBD0 RID: 48080
			private IDictionary<object, DataRow> _drIndex;

			// Token: 0x02001C47 RID: 7239
			private class MutableKeyIndex<T> : IEnumerable<T>, IEnumerable
			{
				// Token: 0x06011F47 RID: 73543 RVA: 0x006EA84C File Offset: 0x006E8A4C
				public MutableKeyIndex(IEnumerable<T> keys)
				{
					this._list = new LinkedList<T>(keys);
					this._listIdx = new Dictionary<T, LinkedListNode<T>>(this._list.Count);
					for (LinkedListNode<T> linkedListNode = this._list.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
					{
						this._listIdx[linkedListNode.Value] = linkedListNode;
					}
				}

				// Token: 0x06011F48 RID: 73544 RVA: 0x006EA8AC File Offset: 0x006E8AAC
				public bool Insert(T key, T afterKey)
				{
					bool flag = false;
					if (this._listIdx.ContainsKey(afterKey) && !this._listIdx.ContainsKey(key))
					{
						this._listIdx[key] = this._list.AddAfter(this._listIdx[afterKey], key);
						flag = true;
					}
					return flag;
				}

				// Token: 0x06011F49 RID: 73545 RVA: 0x006EA900 File Offset: 0x006E8B00
				public bool Remove(T key)
				{
					bool flag = false;
					if (this._listIdx.ContainsKey(key))
					{
						this._list.Remove(this._listIdx[key]);
						this._listIdx.Remove(key);
						flag = true;
					}
					return flag;
				}

				// Token: 0x06011F4A RID: 73546 RVA: 0x006EA944 File Offset: 0x006E8B44
				public IEnumerator<T> GetEnumerator()
				{
					return this._list.GetEnumerator();
				}

				// Token: 0x06011F4B RID: 73547 RVA: 0x006EA956 File Offset: 0x006E8B56
				IEnumerator IEnumerable.GetEnumerator()
				{
					return this._list.GetEnumerator();
				}

				// Token: 0x0400BBD1 RID: 48081
				private LinkedList<T> _list;

				// Token: 0x0400BBD2 RID: 48082
				private IDictionary<T, LinkedListNode<T>> _listIdx;
			}
		}

		// Token: 0x02001C48 RID: 7240
		private class DataRowComparer<T> : IComparer<T>
		{
			// Token: 0x06011F4C RID: 73548 RVA: 0x006EA968 File Offset: 0x006E8B68
			public DataRowComparer(GridSerializer serializer, FieldOrderCollection fieldOrderCollection, Func<T, DataRow> dataRowSelector, bool strict)
			{
				this._fields = serializer.GridFieldMap;
				this._dataRowSelector = dataRowSelector;
				this._strict = strict;
				this._fieldOrderCollection = new FieldOrderCollection();
				this._fieldOrderCollection.AddRange(fieldOrderCollection);
				if (!string.IsNullOrEmpty(serializer.HierarchyOutlineTextColumnName))
				{
					this._fieldOrderCollection.Add(new FieldOrder(serializer.HierarchyOutlineTextColumnName, false));
				}
				this._fieldOrderCollection.Add(new FieldOrder(serializer.KeyColumnName, false));
			}

			// Token: 0x06011F4D RID: 73549 RVA: 0x006EA9E8 File Offset: 0x006E8BE8
			public int Compare(T x, T y)
			{
				DataRow dataRow = this._dataRowSelector(x);
				DataRow dataRow2 = this._dataRowSelector(y);
				if (dataRow != null && dataRow2 != null)
				{
					foreach (FieldOrder fieldOrder in this._fieldOrderCollection)
					{
						if (fieldOrder != null)
						{
							DataColumn dataColumn = dataRow.Table.Columns[fieldOrder.FieldKey];
							if (dataColumn == null)
							{
								ULS.SendTraceTag(1718104684U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Tried to sort by column {0} when it was not present.", new object[] { fieldOrder.FieldKey });
								return 0;
							}
							int num = GridSerializer.CompareFields(dataRow.Field<object>(dataColumn), dataRow2.Field<object>(dataColumn), this._strict, this._fields[fieldOrder.FieldKey]);
							if (num != 0)
							{
								return fieldOrder.IsDescending ? (-num) : num;
							}
						}
					}
					return 0;
				}
				if (dataRow != null)
				{
					return 1;
				}
				if (dataRow2 != null)
				{
					return -1;
				}
				return 0;
			}

			// Token: 0x0400BBD3 RID: 48083
			private IDictionary<string, GridField> _fields;

			// Token: 0x0400BBD4 RID: 48084
			private FieldOrderCollection _fieldOrderCollection;

			// Token: 0x0400BBD5 RID: 48085
			private Func<T, DataRow> _dataRowSelector;

			// Token: 0x0400BBD6 RID: 48086
			private bool _strict;
		}

		// Token: 0x02001C49 RID: 7241
		private class FilterExpressionUtility : IFilterExpressionUtility
		{
			// Token: 0x17005798 RID: 22424
			// (get) Token: 0x06011F4E RID: 73550 RVA: 0x006EAAFC File Offset: 0x006E8CFC
			// (set) Token: 0x06011F4F RID: 73551 RVA: 0x006EAB04 File Offset: 0x006E8D04
			public GridField GridField { get; set; }

			// Token: 0x17005799 RID: 22425
			// (get) Token: 0x06011F50 RID: 73552 RVA: 0x006EAB0D File Offset: 0x006E8D0D
			// (set) Token: 0x06011F51 RID: 73553 RVA: 0x006EAB15 File Offset: 0x006E8D15
			public CultureInfo LocaleCulture { get; set; }
		}

		// Token: 0x02001C4A RID: 7242
		private interface IFilterExpression
		{
			// Token: 0x06011F53 RID: 73555
			bool Evaluate(DataRow dr, GridSerializer.FilterExpressionUtility utility);
		}

		// Token: 0x02001C4B RID: 7243
		private class FilterSVFieldComparison : GridSerializer.IFilterExpression
		{
			// Token: 0x06011F54 RID: 73556 RVA: 0x006EAB26 File Offset: 0x006E8D26
			public FilterSVFieldComparison(GridField field, FilterComparisonOperator op, object dataValue)
			{
				this._field = field;
				this._op = op;
				this._dataValue = dataValue;
			}

			// Token: 0x06011F55 RID: 73557 RVA: 0x006EAB43 File Offset: 0x006E8D43
			public bool Evaluate(DataRow dr, GridSerializer.FilterExpressionUtility utility)
			{
				utility.GridField = this._field;
				return this._op.SingleValueCompare(dr.Field<object>(this._field.FieldKey), this._dataValue, utility);
			}

			// Token: 0x0400BBD9 RID: 48089
			private GridField _field;

			// Token: 0x0400BBDA RID: 48090
			private FilterComparisonOperator _op;

			// Token: 0x0400BBDB RID: 48091
			private object _dataValue;
		}

		// Token: 0x02001C4C RID: 7244
		private class FilterMVFieldComparison : GridSerializer.IFilterExpression
		{
			// Token: 0x06011F56 RID: 73558 RVA: 0x006EAB79 File Offset: 0x006E8D79
			public FilterMVFieldComparison(GridField field, FilterComparisonOperator op, IEnumerable<object> dataValues)
			{
				this._field = field;
				this._op = op;
				this._dataValues = GridSerializer.NormalizeMultiValueEntry(field, dataValues);
			}

			// Token: 0x06011F57 RID: 73559 RVA: 0x006EAB9C File Offset: 0x006E8D9C
			public bool Evaluate(DataRow dr, GridSerializer.FilterExpressionUtility utility)
			{
				utility.GridField = this._field;
				return this._op.MultiValueCompare((IEnumerable<object>)dr.Field<object>(this._field.FieldKey), this._dataValues, utility);
			}

			// Token: 0x0400BBDC RID: 48092
			private GridField _field;

			// Token: 0x0400BBDD RID: 48093
			private FilterComparisonOperator _op;

			// Token: 0x0400BBDE RID: 48094
			private IEnumerable<object> _dataValues;
		}

		// Token: 0x02001C4D RID: 7245
		private class FilterLogicalAnd : GridSerializer.IFilterExpression
		{
			// Token: 0x06011F58 RID: 73560 RVA: 0x006EABD7 File Offset: 0x006E8DD7
			public FilterLogicalAnd(IEnumerable<GridSerializer.IFilterExpression> expressions)
			{
				if (expressions == null || !expressions.Any<GridSerializer.IFilterExpression>())
				{
					throw new ArgumentNullException("expressions");
				}
				this._expressions = expressions;
			}

			// Token: 0x06011F59 RID: 73561 RVA: 0x006EAC20 File Offset: 0x006E8E20
			public bool Evaluate(DataRow dr, GridSerializer.FilterExpressionUtility utility)
			{
				return this._expressions.Aggregate(true, (bool accum, GridSerializer.IFilterExpression expr) => accum && expr.Evaluate(dr, utility));
			}

			// Token: 0x0400BBDF RID: 48095
			private IEnumerable<GridSerializer.IFilterExpression> _expressions;
		}

		// Token: 0x02001C4E RID: 7246
		private class FilterLogicalOr : GridSerializer.IFilterExpression
		{
			// Token: 0x06011F5A RID: 73562 RVA: 0x006EAC59 File Offset: 0x006E8E59
			public FilterLogicalOr(IEnumerable<GridSerializer.IFilterExpression> expressions)
			{
				if (expressions == null || !expressions.Any<GridSerializer.IFilterExpression>())
				{
					throw new ArgumentNullException("expressions");
				}
				this._expressions = expressions;
			}

			// Token: 0x06011F5B RID: 73563 RVA: 0x006EACA0 File Offset: 0x006E8EA0
			public bool Evaluate(DataRow dr, GridSerializer.FilterExpressionUtility utility)
			{
				return this._expressions.Aggregate(false, (bool accum, GridSerializer.IFilterExpression expr) => accum || expr.Evaluate(dr, utility));
			}

			// Token: 0x0400BBE0 RID: 48096
			private IEnumerable<GridSerializer.IFilterExpression> _expressions;
		}

		// Token: 0x02001C4F RID: 7247
		private class FilterAlwaysTrue : GridSerializer.IFilterExpression
		{
			// Token: 0x06011F5C RID: 73564 RVA: 0x006EACD9 File Offset: 0x006E8ED9
			public bool Evaluate(DataRow dr, GridSerializer.FilterExpressionUtility utility)
			{
				return true;
			}
		}

		// Token: 0x02001C50 RID: 7248
		private class EqualsOperator : FilterComparisonOperator
		{
			// Token: 0x06011F5E RID: 73566 RVA: 0x006EACE4 File Offset: 0x006E8EE4
			public EqualsOperator()
				: base("Equals", new FilterComparisonOperator.SingleValueComparer(GridSerializer.EqualsOperator.SVCompare), new FilterComparisonOperator.MultiValueComparer(GridSerializer.EqualsOperator.MVCompare))
			{
			}

			// Token: 0x06011F5F RID: 73567 RVA: 0x006EAD09 File Offset: 0x006E8F09
			public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
			{
				return utility.GridField.Compare(dataValue1, dataValue2, false) == 0;
			}

			// Token: 0x06011F60 RID: 73568 RVA: 0x006EAD1C File Offset: 0x006E8F1C
			public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
			{
				if (dataValue1 == null || dataValue2 == null)
				{
					return dataValue1 == dataValue2;
				}
				GridSerializer.GridFieldSingleValueComparer gridFieldSingleValueComparer = new GridSerializer.GridFieldSingleValueComparer(utility.GridField, false);
				return dataValue1.SequenceEqual<object>(dataValue2, gridFieldSingleValueComparer);
			}
		}

		// Token: 0x02001C51 RID: 7249
		private class NotEqualOperator : FilterComparisonOperator
		{
			// Token: 0x06011F61 RID: 73569 RVA: 0x006EAD49 File Offset: 0x006E8F49
			public NotEqualOperator()
				: base("NotEqual", new FilterComparisonOperator.SingleValueComparer(GridSerializer.NotEqualOperator.SVCompare), new FilterComparisonOperator.MultiValueComparer(GridSerializer.NotEqualOperator.MVCompare))
			{
			}

			// Token: 0x06011F62 RID: 73570 RVA: 0x006EAD6E File Offset: 0x006E8F6E
			public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
			{
				return utility.GridField.Compare(dataValue1, dataValue2, false) != 0;
			}

			// Token: 0x06011F63 RID: 73571 RVA: 0x006EAD84 File Offset: 0x006E8F84
			public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
			{
				return !GridSerializer.EqualsOperator.MVCompare(dataValue1, dataValue2, utility);
			}
		}

		// Token: 0x02001C52 RID: 7250
		private class LessThanOperator : FilterComparisonOperator
		{
			// Token: 0x06011F64 RID: 73572 RVA: 0x006EAD91 File Offset: 0x006E8F91
			public LessThanOperator()
				: base("LessThan", new FilterComparisonOperator.SingleValueComparer(GridSerializer.LessThanOperator.SVCompare), null)
			{
			}

			// Token: 0x06011F65 RID: 73573 RVA: 0x006EADAB File Offset: 0x006E8FAB
			public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
			{
				return utility.GridField.Compare(dataValue1, dataValue2, false) < 0;
			}
		}

		// Token: 0x02001C53 RID: 7251
		private class LessThanOrEqualOperator : FilterComparisonOperator
		{
			// Token: 0x06011F66 RID: 73574 RVA: 0x006EADBE File Offset: 0x006E8FBE
			public LessThanOrEqualOperator()
				: base("LessThanOrEqual", new FilterComparisonOperator.SingleValueComparer(GridSerializer.LessThanOrEqualOperator.SVCompare), null)
			{
			}

			// Token: 0x06011F67 RID: 73575 RVA: 0x006EADD8 File Offset: 0x006E8FD8
			public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
			{
				return utility.GridField.Compare(dataValue1, dataValue2, false) <= 0;
			}
		}

		// Token: 0x02001C54 RID: 7252
		private class GreaterThanOperator : FilterComparisonOperator
		{
			// Token: 0x06011F68 RID: 73576 RVA: 0x006EADEE File Offset: 0x006E8FEE
			public GreaterThanOperator()
				: base("GreaterThan", new FilterComparisonOperator.SingleValueComparer(GridSerializer.GreaterThanOperator.SVCompare), null)
			{
			}

			// Token: 0x06011F69 RID: 73577 RVA: 0x006EAE08 File Offset: 0x006E9008
			public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
			{
				return utility.GridField.Compare(dataValue1, dataValue2, false) > 0;
			}
		}

		// Token: 0x02001C55 RID: 7253
		private class GreaterThanOrEqualOperator : FilterComparisonOperator
		{
			// Token: 0x06011F6A RID: 73578 RVA: 0x006EAE1B File Offset: 0x006E901B
			public GreaterThanOrEqualOperator()
				: base("GreaterThanOrEqual", new FilterComparisonOperator.SingleValueComparer(GridSerializer.GreaterThanOrEqualOperator.SVCompare), null)
			{
			}

			// Token: 0x06011F6B RID: 73579 RVA: 0x006EAE35 File Offset: 0x006E9035
			public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
			{
				return utility.GridField.Compare(dataValue1, dataValue2, false) >= 0;
			}
		}

		// Token: 0x02001C56 RID: 7254
		private class BeginsWithOperator : FilterComparisonOperator
		{
			// Token: 0x06011F6C RID: 73580 RVA: 0x006EAE4B File Offset: 0x006E904B
			public BeginsWithOperator()
				: base("BeginsWith", new FilterComparisonOperator.SingleValueComparer(GridSerializer.BeginsWithOperator.SVCompare), null)
			{
			}

			// Token: 0x06011F6D RID: 73581 RVA: 0x006EAE68 File Offset: 0x006E9068
			public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
			{
				string text = dataValue1 as string;
				string text2 = dataValue2 as string;
				return text != null && text2 != null && text.StartsWith(text2, true, utility.LocaleCulture);
			}
		}

		// Token: 0x02001C57 RID: 7255
		private class ContainsOperator : FilterComparisonOperator
		{
			// Token: 0x06011F6E RID: 73582 RVA: 0x006EAE99 File Offset: 0x006E9099
			public ContainsOperator()
				: base("Contains", new FilterComparisonOperator.SingleValueComparer(GridSerializer.ContainsOperator.SVCompare), new FilterComparisonOperator.MultiValueComparer(GridSerializer.ContainsOperator.MVCompare))
			{
			}

			// Token: 0x06011F6F RID: 73583 RVA: 0x006EAEC0 File Offset: 0x006E90C0
			public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
			{
				string text = dataValue1 as string;
				string text2 = dataValue2 as string;
				return text != null && text2 != null && text.ToLower(utility.LocaleCulture).Contains(text2.ToLower(utility.LocaleCulture));
			}

			// Token: 0x06011F70 RID: 73584 RVA: 0x006EAF2C File Offset: 0x006E912C
			public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
			{
				GridSerializer.ContainsOperator.<>c__DisplayClassb6 CS$<>8__locals1 = new GridSerializer.ContainsOperator.<>c__DisplayClassb6();
				CS$<>8__locals1.utility = utility;
				if (dataValue1 == null || dataValue2 == null || dataValue2.Count<object>() != 1)
				{
					return false;
				}
				string v2 = dataValue2.First<object>() as string;
				return dataValue1.OfType<string>().Any<string>((string v1) => GridSerializer.ContainsOperator.SVCompare(v1, v2, CS$<>8__locals1.utility));
			}
		}

		// Token: 0x02001C58 RID: 7256
		private class ExcludesOperator : FilterComparisonOperator
		{
			// Token: 0x06011F71 RID: 73585 RVA: 0x006EAF8C File Offset: 0x006E918C
			public ExcludesOperator()
				: base("Excludes", new FilterComparisonOperator.SingleValueComparer(GridSerializer.ExcludesOperator.SVCompare), new FilterComparisonOperator.MultiValueComparer(GridSerializer.ExcludesOperator.MVCompare))
			{
			}

			// Token: 0x06011F72 RID: 73586 RVA: 0x006EAFB1 File Offset: 0x006E91B1
			public static bool SVCompare(object dataValue1, object dataValue2, IFilterExpressionUtility utility)
			{
				return !GridSerializer.ContainsOperator.SVCompare(dataValue1, dataValue2, utility);
			}

			// Token: 0x06011F73 RID: 73587 RVA: 0x006EAFBE File Offset: 0x006E91BE
			public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
			{
				return !GridSerializer.ContainsOperator.MVCompare(dataValue1, dataValue2, utility);
			}
		}

		// Token: 0x02001C59 RID: 7257
		private class ContainsValuesOperator : FilterComparisonOperator
		{
			// Token: 0x06011F74 RID: 73588 RVA: 0x006EAFCB File Offset: 0x006E91CB
			public ContainsValuesOperator()
				: base("ContainsValues", null, new FilterComparisonOperator.MultiValueComparer(GridSerializer.ContainsValuesOperator.MVCompare))
			{
			}

			// Token: 0x06011F75 RID: 73589 RVA: 0x006EAFE8 File Offset: 0x006E91E8
			public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
			{
				if (dataValue1 == null || dataValue2 == null)
				{
					return dataValue1 == dataValue2;
				}
				GridSerializer.GridFieldSingleValueComparer gridFieldSingleValueComparer = new GridSerializer.GridFieldSingleValueComparer(utility.GridField, false);
				return dataValue1.Intersect<object>(dataValue2, gridFieldSingleValueComparer).Count<object>() == dataValue2.Count<object>();
			}
		}

		// Token: 0x02001C5A RID: 7258
		private class ExcludesValuesOperator : FilterComparisonOperator
		{
			// Token: 0x06011F76 RID: 73590 RVA: 0x006EB022 File Offset: 0x006E9222
			public ExcludesValuesOperator()
				: base("ExcludesValues", null, new FilterComparisonOperator.MultiValueComparer(GridSerializer.ExcludesValuesOperator.MVCompare))
			{
			}

			// Token: 0x06011F77 RID: 73591 RVA: 0x006EB03C File Offset: 0x006E923C
			public static bool MVCompare(IEnumerable<object> dataValue1, IEnumerable<object> dataValue2, IFilterExpressionUtility utility)
			{
				return !GridSerializer.ContainsValuesOperator.MVCompare(dataValue1, dataValue2, utility);
			}
		}

		// Token: 0x02001C5B RID: 7259
		private class AutoFilterEntry : IJsonSerializable
		{
			// Token: 0x1700579A RID: 22426
			// (get) Token: 0x06011F78 RID: 73592 RVA: 0x006EB049 File Offset: 0x006E9249
			// (set) Token: 0x06011F79 RID: 73593 RVA: 0x006EB051 File Offset: 0x006E9251
			public string DisplayString { get; set; }

			// Token: 0x1700579B RID: 22427
			// (get) Token: 0x06011F7A RID: 73594 RVA: 0x006EB05A File Offset: 0x006E925A
			// (set) Token: 0x06011F7B RID: 73595 RVA: 0x006EB062 File Offset: 0x006E9262
			public object DataValue { get; set; }

			// Token: 0x06011F7C RID: 73596 RVA: 0x006EB06C File Offset: 0x006E926C
			public string ToJson(Serializer s)
			{
				object obj = this.DisplayString;
				if (string.Equals(this.DisplayString ?? string.Empty, (this.DataValue as string) ?? string.Empty))
				{
					obj = 1;
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					{ "displayString", obj },
					{ "dataValue", this.DataValue }
				};
				return ((s == null) ? Serializer.Shared : s).SerializeToJson(dictionary);
			}
		}

		// Token: 0x02001C5C RID: 7260
		private class AutoFilterInternalEntry
		{
			// Token: 0x0400BBE3 RID: 48099
			public object DataValue;

			// Token: 0x0400BBE4 RID: 48100
			public DataRow DataRow;
		}

		// Token: 0x02001C5D RID: 7261
		private class AutoFilterInternalEntryEqualityComparer : IEqualityComparer<GridSerializer.AutoFilterInternalEntry>
		{
			// Token: 0x06011F7F RID: 73599 RVA: 0x006EB0F7 File Offset: 0x006E92F7
			public AutoFilterInternalEntryEqualityComparer(GridField field)
			{
				this._field = field;
			}

			// Token: 0x06011F80 RID: 73600 RVA: 0x006EB106 File Offset: 0x006E9306
			public bool Equals(GridSerializer.AutoFilterInternalEntry x, GridSerializer.AutoFilterInternalEntry y)
			{
				return this._field.Compare(x.DataValue, y.DataValue, false) == 0;
			}

			// Token: 0x06011F81 RID: 73601 RVA: 0x006EB123 File Offset: 0x006E9323
			public int GetHashCode(GridSerializer.AutoFilterInternalEntry obj)
			{
				return (obj.DataValue ?? string.Empty).GetHashCode();
			}

			// Token: 0x0400BBE5 RID: 48101
			private GridField _field;
		}

		// Token: 0x02001C5E RID: 7262
		private class GridFieldSingleValueComparer : IComparer<object>, IEqualityComparer<object>
		{
			// Token: 0x06011F82 RID: 73602 RVA: 0x006EB139 File Offset: 0x006E9339
			public GridFieldSingleValueComparer(GridField field, bool strict)
			{
				this._field = field;
				this._strict = strict;
			}

			// Token: 0x06011F83 RID: 73603 RVA: 0x006EB14F File Offset: 0x006E934F
			public int Compare(object x, object y)
			{
				return this._field.Compare(x, y, this._strict);
			}

			// Token: 0x06011F84 RID: 73604 RVA: 0x006EB164 File Offset: 0x006E9364
			public bool Equals(object x, object y)
			{
				return this._field.Compare(x, y, this._strict) == 0;
			}

			// Token: 0x06011F85 RID: 73605 RVA: 0x006EB17C File Offset: 0x006E937C
			public int GetHashCode(object obj)
			{
				return (obj ?? string.Empty).GetHashCode();
			}

			// Token: 0x0400BBE6 RID: 48102
			private GridField _field;

			// Token: 0x0400BBE7 RID: 48103
			private bool _strict;
		}

		// Token: 0x02001C5F RID: 7263
		private interface ICompleteHierarchyProvider<TKey>
		{
			// Token: 0x06011F86 RID: 73606
			void ApplyLevelOutlineUpdate(OutlineLevelUpdate update);

			// Token: 0x06011F87 RID: 73607
			void ApplyInsertUpdate(InsertRecordUpdate update);

			// Token: 0x06011F88 RID: 73608
			void ApplyRemoveUpdate(RemoveRecordUpdate update);

			// Token: 0x06011F89 RID: 73609
			TKey GetParent(TKey key);

			// Token: 0x06011F8A RID: 73610
			int? GetOutlineLevel(TKey key);

			// Token: 0x06011F8B RID: 73611
			bool IsParent(TKey key);
		}

		// Token: 0x02001C60 RID: 7264
		private class CompleteHierarchyProvider<TKey, TTag> : IJsonSerializable, GridSerializer.ICompleteHierarchyProvider<TKey> where TTag : IJsonSerializable
		{
			// Token: 0x06011F8C RID: 73612 RVA: 0x006EB18D File Offset: 0x006E938D
			private TKey GetKeyFromTableRow(DataRow dr)
			{
				return dr.Field<TKey>("Key");
			}

			// Token: 0x06011F8D RID: 73613 RVA: 0x006EB19C File Offset: 0x006E939C
			private TTag GetTagFromTableRow(DataRow dr)
			{
				if (dr.Table.Columns.Contains("Tag"))
				{
					return dr.Field<TTag>("Tag");
				}
				return default(TTag);
			}

			// Token: 0x06011F8E RID: 73614 RVA: 0x006EB1D5 File Offset: 0x006E93D5
			private int GetParentIdxFromTableRow(DataRow dr)
			{
				return dr.Field<int>("Parent");
			}

			// Token: 0x06011F8F RID: 73615 RVA: 0x006EB1E2 File Offset: 0x006E93E2
			private GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node GetParentFromTableIdx(IList<DataRow> rows, int idx)
			{
				return this.GetNodeFromTableIdx(rows, this.GetParentIdxFromTableRow(rows[idx]));
			}

			// Token: 0x06011F90 RID: 73616 RVA: 0x006EB1F8 File Offset: 0x006E93F8
			private GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node GetNodeFromTableIdx(IList<DataRow> rows, int idx)
			{
				return this._nodesByKey[this.GetKeyFromTableRow(rows[idx])];
			}

			// Token: 0x06011F91 RID: 73617 RVA: 0x006EB214 File Offset: 0x006E9414
			public CompleteHierarchyProvider(IEnumerable<DataRow> completeHierarchy)
			{
				if (completeHierarchy == null || !completeHierarchy.Any<DataRow>())
				{
					throw new ArgumentNullException("completeHierarchy");
				}
				this._nodesByKey = new Dictionary<TKey, GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node>();
				DataRow[] array = completeHierarchy.ToArray<DataRow>();
				foreach (DataRow dataRow in completeHierarchy)
				{
					TKey keyFromTableRow = this.GetKeyFromTableRow(dataRow);
					this._nodesByKey.Add(keyFromTableRow, new GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node
					{
						Key = keyFromTableRow,
						Parent = null,
						Tag = this.GetTagFromTableRow(dataRow)
					});
				}
				for (int i = 1; i < array.Length; i++)
				{
					GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node nodeFromTableIdx = this.GetNodeFromTableIdx(array, i);
					GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node parentFromTableIdx = this.GetParentFromTableIdx(array, i);
					parentFromTableIdx.Children.Add(nodeFromTableIdx);
					nodeFromTableIdx.Parent = parentFromTableIdx;
				}
				this._topLevelNode = this.GetNodeFromTableIdx(array, 0);
			}

			// Token: 0x06011F92 RID: 73618 RVA: 0x006EB30C File Offset: 0x006E950C
			public TKey GetParent(TKey key)
			{
				if (this._nodesByKey[key].Parent != null)
				{
					return this._nodesByKey[key].Parent.Key;
				}
				return default(TKey);
			}

			// Token: 0x06011F93 RID: 73619 RVA: 0x006EB34C File Offset: 0x006E954C
			public int? GetOutlineLevel(TKey key)
			{
				int? num = null;
				if (this._nodesByKey.ContainsKey(key))
				{
					num = new int?(0);
					GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node = this._nodesByKey[key];
					while (node.Parent != null)
					{
						num++;
						node = node.Parent;
						if (num > this._nodesByKey.Count)
						{
							throw new InvalidOperationException("There was a cycle in the hierarchy of nodes: either a node with its parent set to itself or multi-level cycle.");
						}
					}
				}
				return num;
			}

			// Token: 0x06011F94 RID: 73620 RVA: 0x006EB3F0 File Offset: 0x006E95F0
			private void IndentTask(TKey key)
			{
				GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node = this._nodesByKey[key];
				int num = node.Parent.Children.IndexOf(node);
				if (num == 0)
				{
					throw new InvalidOperationException("Invalid outline level change: cannot indent a record with no previous siblings.");
				}
				GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node2 = node.Parent.Children[num - 1];
				node.Parent.Children.RemoveAt(num);
				node.Parent = node2;
				node2.Children.Add(node);
			}

			// Token: 0x06011F95 RID: 73621 RVA: 0x006EB464 File Offset: 0x006E9664
			private void OutdentTask(TKey key)
			{
				GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node = this._nodesByKey[key];
				int i = node.Parent.Children.IndexOf(node) + 1;
				while (i < node.Parent.Children.Count)
				{
					node.Parent.Children[i].Parent = node;
					node.Children.Add(node.Parent.Children[i]);
					node.Parent.Children.RemoveAt(i);
				}
				GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node parent = node.Parent.Parent;
				if (parent == null)
				{
					throw new InvalidOperationException("Invalid outline level change: cannot outdent a record past the top level.");
				}
				int num = parent.Children.IndexOf(node.Parent);
				node.Parent.Children.Remove(node);
				node.Parent = parent;
				parent.Children.Insert(num + 1, node);
			}

			// Token: 0x06011F96 RID: 73622 RVA: 0x006EB540 File Offset: 0x006E9740
			private void Insert(TKey key, TKey afterKey, int? outlineLevel)
			{
				if (!this._nodesByKey.ContainsKey(afterKey))
				{
					throw new InvalidOperationException();
				}
				GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node = new GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node
				{
					Key = key
				};
				this._nodesByKey.Add(key, node);
				GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node2 = this._nodesByKey[afterKey];
				GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node3 = ((outlineLevel == null) ? node2.Parent : node2);
				if (outlineLevel != null)
				{
					int? num = this.GetOutlineLevel(node3.Key);
					int? num2 = outlineLevel;
					if (num2 > num + 1)
					{
						throw new InvalidOperationException("invalid outline level for inserted record.");
					}
					for (;;)
					{
						int? num3 = outlineLevel;
						if (!(num3 < num + 1) || node3 == null)
						{
							break;
						}
						num--;
						node2 = node3;
						node3 = node3.Parent;
					}
					if (node3 == null)
					{
						throw new InvalidOperationException("invalid outline level for inserted record.");
					}
				}
				IList<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> children = node3.Children;
				if (node2 == node3)
				{
					children.Insert(0, node);
				}
				else
				{
					children.Insert(children.IndexOf(node2) + 1, node);
				}
				node.Parent = node3;
			}

			// Token: 0x06011F97 RID: 73623 RVA: 0x006EB6D8 File Offset: 0x006E98D8
			private void Delete(TKey key)
			{
				if (this._nodesByKey.ContainsKey(key))
				{
					GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node = this._nodesByKey[key];
					if (node.Parent == null)
					{
						throw new InvalidOperationException("cannot delete top level record.");
					}
					IEnumerable<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> descendants = this.GetDescendants(node);
					node.Parent.Children.Remove(node);
					this._nodesByKey.Remove(node.Key);
					foreach (GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node2 in descendants)
					{
						this._nodesByKey.Remove(node2.Key);
					}
				}
			}

			// Token: 0x06011F98 RID: 73624 RVA: 0x006EB788 File Offset: 0x006E9988
			private IEnumerable<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> GetDescendants(GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node n)
			{
				List<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> list = new List<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node>();
				foreach (GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node in n.Children)
				{
					list.Add(node);
					list.AddRange(this.GetDescendants(node));
				}
				return list;
			}

			// Token: 0x06011F99 RID: 73625 RVA: 0x006EB7EC File Offset: 0x006E99EC
			public void ApplyLevelOutlineUpdate(OutlineLevelUpdate update)
			{
				if (update.LevelDelta > 0)
				{
					for (int i = 0; i < update.LevelDelta; i++)
					{
						this.IndentTask((TKey)((object)update.RecordKey));
					}
					return;
				}
				for (int j = 0; j > update.LevelDelta; j--)
				{
					this.OutdentTask((TKey)((object)update.RecordKey));
				}
			}

			// Token: 0x06011F9A RID: 73626 RVA: 0x006EB847 File Offset: 0x006E9A47
			public void ApplyInsertUpdate(InsertRecordUpdate update)
			{
				this.Insert((TKey)((object)update.RecordKey), (TKey)((object)update.AfterRecordKey), new int?(update.NewOutlineLevel));
			}

			// Token: 0x06011F9B RID: 73627 RVA: 0x006EB870 File Offset: 0x006E9A70
			public void ApplyRemoveUpdate(RemoveRecordUpdate update)
			{
				this.Delete((TKey)((object)update.RecordKey));
			}

			// Token: 0x06011F9C RID: 73628 RVA: 0x006EB883 File Offset: 0x006E9A83
			public bool IsParent(TKey key)
			{
				return this._nodesByKey.ContainsKey(key) && this._nodesByKey[key].AnyChildren();
			}

			// Token: 0x06011F9D RID: 73629 RVA: 0x006EB930 File Offset: 0x006E9B30
			public string ToJson(Serializer s)
			{
				List<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> list = new List<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node>();
				GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Flatten(new GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node[] { this._topLevelNode }, list);
				Dictionary<TKey, int> nodeListIdx = new Dictionary<TKey, int>();
				int num = 0;
				foreach (GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node2 in list)
				{
					nodeListIdx[node2.Key] = num++;
				}
				return ((s != null) ? s : Serializer.Shared).SerializeToJson(list.Select<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node, Dictionary<string, object>>((GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node) => new Dictionary<string, object>
				{
					{ "Key", node.Key },
					{
						"Parent",
						(node.Parent == null) ? null : new int?(nodeListIdx[node.Parent.Key])
					},
					{ "Tag", node.Tag }
				}));
			}

			// Token: 0x06011F9E RID: 73630 RVA: 0x006EB9E4 File Offset: 0x006E9BE4
			private static void Flatten(IEnumerable<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> nodeList, List<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> flattenedNodes)
			{
				foreach (GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node node in nodeList)
				{
					flattenedNodes.Add(node);
					GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Flatten(node.Children, flattenedNodes);
				}
			}

			// Token: 0x0400BBE8 RID: 48104
			private IDictionary<TKey, GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> _nodesByKey;

			// Token: 0x0400BBE9 RID: 48105
			private GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node _topLevelNode;

			// Token: 0x02001C61 RID: 7265
			private class Node
			{
				// Token: 0x1700579C RID: 22428
				// (get) Token: 0x06011F9F RID: 73631 RVA: 0x006EBA38 File Offset: 0x006E9C38
				// (set) Token: 0x06011FA0 RID: 73632 RVA: 0x006EBA40 File Offset: 0x006E9C40
				public TKey Key { get; set; }

				// Token: 0x1700579D RID: 22429
				// (get) Token: 0x06011FA1 RID: 73633 RVA: 0x006EBA49 File Offset: 0x006E9C49
				// (set) Token: 0x06011FA2 RID: 73634 RVA: 0x006EBA51 File Offset: 0x006E9C51
				public GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node Parent { get; set; }

				// Token: 0x1700579E RID: 22430
				// (get) Token: 0x06011FA3 RID: 73635 RVA: 0x006EBA5A File Offset: 0x006E9C5A
				// (set) Token: 0x06011FA4 RID: 73636 RVA: 0x006EBA62 File Offset: 0x006E9C62
				public TTag Tag { get; set; }

				// Token: 0x1700579F RID: 22431
				// (get) Token: 0x06011FA5 RID: 73637 RVA: 0x006EBA6B File Offset: 0x006E9C6B
				public IList<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> Children
				{
					get
					{
						if (this._children == null)
						{
							this._children = new List<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node>();
						}
						return this._children;
					}
				}

				// Token: 0x06011FA6 RID: 73638 RVA: 0x006EBA86 File Offset: 0x006E9C86
				public bool AnyChildren()
				{
					return this._children != null && this._children.Count > 0;
				}

				// Token: 0x0400BBEA RID: 48106
				private IList<GridSerializer.CompleteHierarchyProvider<TKey, TTag>.Node> _children;
			}
		}

		// Token: 0x02001C62 RID: 7266
		private class HierarchySet
		{
			// Token: 0x170057A0 RID: 22432
			// (get) Token: 0x06011FA8 RID: 73640 RVA: 0x006EBAA8 File Offset: 0x006E9CA8
			// (set) Token: 0x06011FA9 RID: 73641 RVA: 0x006EBAB0 File Offset: 0x006E9CB0
			private protected GridSerializer Serializer { protected get; private set; }

			// Token: 0x06011FAA RID: 73642 RVA: 0x006EBABC File Offset: 0x006E9CBC
			private DataColumn TryAddColumn(string columnName, Type ColumnType)
			{
				DataColumn dataColumn;
				if (!this.Serializer._sourceTable.Columns.Contains(columnName))
				{
					dataColumn = new DataColumn(columnName, (ColumnType != null) ? ColumnType : typeof(object));
					this.Serializer._sourceTable.Columns.Add(dataColumn);
				}
				else
				{
					dataColumn = this.Serializer._sourceTable.Columns[columnName];
				}
				return dataColumn;
			}

			// Token: 0x170057A1 RID: 22433
			// (get) Token: 0x06011FAB RID: 73643 RVA: 0x006EBB2E File Offset: 0x006E9D2E
			protected virtual string ParentKeyColumnName
			{
				get
				{
					return this.Serializer.HierarchyParentKeyColumnName;
				}
			}

			// Token: 0x170057A2 RID: 22434
			// (get) Token: 0x06011FAC RID: 73644 RVA: 0x006EBB3B File Offset: 0x006E9D3B
			protected DataColumn ParentKeyColumn
			{
				get
				{
					if (this._parentKeyCol == null)
					{
						this._parentKeyCol = this.TryAddColumn(this.ParentKeyColumnName, null);
					}
					return this._parentKeyCol;
				}
			}

			// Token: 0x170057A3 RID: 22435
			// (get) Token: 0x06011FAD RID: 73645 RVA: 0x006EBB5E File Offset: 0x006E9D5E
			protected virtual string OutlineLevelColumnName
			{
				get
				{
					return this.Serializer.HierarchyOutlineLevelColumnName;
				}
			}

			// Token: 0x170057A4 RID: 22436
			// (get) Token: 0x06011FAE RID: 73646 RVA: 0x006EBB6B File Offset: 0x006E9D6B
			protected DataColumn OutlineLevelColumn
			{
				get
				{
					if (this._outlineLevelCol == null)
					{
						this._outlineLevelCol = this.TryAddColumn(this.OutlineLevelColumnName, typeof(int));
					}
					return this._outlineLevelCol;
				}
			}

			// Token: 0x170057A5 RID: 22437
			// (get) Token: 0x06011FAF RID: 73647 RVA: 0x006EBB97 File Offset: 0x006E9D97
			protected virtual string DescendantCountColumnName
			{
				get
				{
					return this.Serializer.HierarchyDescendantCountColumnName;
				}
			}

			// Token: 0x170057A6 RID: 22438
			// (get) Token: 0x06011FB0 RID: 73648 RVA: 0x006EBBA4 File Offset: 0x006E9DA4
			protected DataColumn DescendantCountColumn
			{
				get
				{
					if (this._descendantCol == null)
					{
						this._descendantCol = this.TryAddColumn(this.DescendantCountColumnName, typeof(int));
					}
					return this._descendantCol;
				}
			}

			// Token: 0x170057A7 RID: 22439
			// (get) Token: 0x06011FB1 RID: 73649 RVA: 0x006EBBD0 File Offset: 0x006E9DD0
			protected string KeyColumnName
			{
				get
				{
					return this.Serializer.KeyColumnName;
				}
			}

			// Token: 0x170057A8 RID: 22440
			// (get) Token: 0x06011FB2 RID: 73650 RVA: 0x006EBBDD File Offset: 0x006E9DDD
			protected virtual DataColumn KeyColumn
			{
				get
				{
					if (this._keyCol == null)
					{
						this._keyCol = this.Serializer._sourceTable.Columns[this.KeyColumnName];
					}
					return this._keyCol;
				}
			}

			// Token: 0x06011FB3 RID: 73651 RVA: 0x006EBC34 File Offset: 0x006E9E34
			public HierarchySet(GridSerializer serializer, IEnumerable<DataRow> unfilteredRows, IEnumerable<DataRow> filteredRows, HierarchyValidationMode validationMode)
			{
				this.Serializer = serializer;
				this._validationMode = validationMode;
				this._unfilteredRows = unfilteredRows.ToDictionary<DataRow, object>((DataRow dr) => dr[this.KeyColumn]);
				this._filteredNodes = filteredRows.ToDictionary<DataRow, object, HierarchyNode>((DataRow dr) => dr[this.KeyColumn], (DataRow dr) => new HierarchyNode(dr));
			}

			// Token: 0x06011FB4 RID: 73652 RVA: 0x006EBCBC File Offset: 0x006E9EBC
			private void PopulateParentChildRelationshipsAndRestoreFilteredAncestors()
			{
				ICollection<HierarchyNode> collection = this._filteredNodes.Values;
				Dictionary<object, HierarchyNode> dictionary;
				do
				{
					dictionary = new Dictionary<object, HierarchyNode>();
					foreach (HierarchyNode hierarchyNode in collection)
					{
						object obj = hierarchyNode.Row[this.KeyColumn];
						object obj2 = ((this.Serializer._completeHierarchyProvider == null) ? hierarchyNode.Row.Field<object>(this.ParentKeyColumn) : this.FindNextParentInUnfilteredHierarchy(obj));
						if (obj2 == null || obj2.Equals(obj))
						{
							this._topLevelNodes.Add(hierarchyNode);
						}
						else if (this._filteredNodes.ContainsKey(obj2))
						{
							this._filteredNodes[obj2].AddChild(hierarchyNode);
						}
						else if (dictionary.ContainsKey(obj2))
						{
							dictionary[obj2].AddChild(hierarchyNode);
						}
						else
						{
							dictionary[obj2] = new HierarchyNode(this._unfilteredRows[obj2]);
							dictionary[obj2].AddChild(hierarchyNode);
						}
					}
					SPUtility.MergeDictionaries<object, HierarchyNode>(this._filteredNodes, dictionary);
					collection = dictionary.Values;
				}
				while (dictionary.Any<KeyValuePair<object, HierarchyNode>>());
				if (this._topLevelNodes.Count == 0 && this._filteredNodes.Values.Count > 0)
				{
					ULS.SendTraceTag(540892U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GridSerializer.HierarchySet.PopulateParentChildRelationshipsAndRestoreFilteredAncestors: couldn't find a top level node even though there where nodes to process.  Circular dependancy?", new object[0]);
					if (this._validationMode == HierarchyValidationMode.ThrowOnInvalidSet)
					{
						throw new ArgumentException("Couldn't find any top level nodes.");
					}
				}
				if (this._validationMode != HierarchyValidationMode.None)
				{
					this.ValidateParentRelationships();
				}
			}

			// Token: 0x06011FB5 RID: 73653 RVA: 0x006EBEB8 File Offset: 0x006EA0B8
			private void ValidateParentRelationships()
			{
				HashSet<HierarchyNode> nodes = new HashSet<HierarchyNode>(this._filteredNodes.Values);
				Action<HierarchyNode> traverse = null;
				traverse = delegate(HierarchyNode node)
				{
					nodes.Remove(node);
					if (node.Children != null)
					{
						node.Children.ForEach(delegate(HierarchyNode child)
						{
							traverse(child);
						});
					}
				};
				this._topLevelNodes.ForEach(delegate(HierarchyNode topLevelNode)
				{
					traverse(topLevelNode);
				});
				if (nodes.Count > 0)
				{
					object obj = nodes.First<HierarchyNode>().Row[this.KeyColumn];
					ULS.SendTraceTag(540893U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GridSerializer.HierarchySet.ValidateParentRelationships: Couldn't traverse to all nodes, unexpected loop around item: {0}.", new object[] { obj });
					if (this._validationMode == HierarchyValidationMode.ThrowOnInvalidSet)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Found a parent loop around item {0}.", new object[] { obj }));
					}
				}
			}

			// Token: 0x06011FB6 RID: 73654 RVA: 0x006EBF83 File Offset: 0x006EA183
			public object FindNextParentInUnfilteredHierarchy(object key)
			{
				do
				{
					key = this.Serializer._completeHierarchyProvider.GetParent(key);
				}
				while (key != null && !this._unfilteredRows.ContainsKey(key));
				return key;
			}

			// Token: 0x06011FB7 RID: 73655 RVA: 0x006EBFAA File Offset: 0x006EA1AA
			public virtual void Init()
			{
				this.PopulateParentChildRelationshipsAndRestoreFilteredAncestors();
				this.PopulateOutlineLevels();
				this.PopulateDescendantCount();
			}

			// Token: 0x170057A9 RID: 22441
			// (get) Token: 0x06011FB8 RID: 73656 RVA: 0x006EBFBE File Offset: 0x006EA1BE
			public virtual FieldOrderCollection SortOrder
			{
				get
				{
					return this.Serializer.SortedColumns;
				}
			}

			// Token: 0x06011FB9 RID: 73657 RVA: 0x006EC064 File Offset: 0x006EA264
			public IEnumerable<DataRow> BuildRowCollection(bool sort)
			{
				List<DataRow> rows = new List<DataRow>();
				GridSerializer.DataRowComparer<HierarchyNode> dataRowComparer = new GridSerializer.DataRowComparer<HierarchyNode>(this.Serializer, this.SortOrder, (HierarchyNode node) => node.Row, true);
				Action<List<HierarchyNode>> AccumulateLevel = null;
				AccumulateLevel = delegate(List<HierarchyNode> nodes)
				{
					if (nodes != null)
					{
						if (sort)
						{
							using (new SPMonitoredScope("JSGrid.Serializer.BuildRowCollection.Sort"))
							{
								nodes.Sort(dataRowComparer);
							}
						}
						nodes.ForEach(delegate(HierarchyNode node)
						{
							rows.Add(node.Row);
							AccumulateLevel(node.Children);
						});
					}
				};
				AccumulateLevel(this._topLevelNodes);
				return rows;
			}

			// Token: 0x06011FBA RID: 73658 RVA: 0x006EC194 File Offset: 0x006EA394
			public IEnumerable<IHierarchyQueryNode> GetPagedHierarchySet(int first, int count)
			{
				IEnumerable<DataRow> enumerable = this.BuildRowCollection(true);
				List<GridSerializer.HierarchyQueryNode> list = new List<GridSerializer.HierarchyQueryNode>();
				HashSet<object> parentKeys = new HashSet<object>();
				Func<DataRow, GridSerializer.HierarchyQueryNode> func = delegate(DataRow dr)
				{
					object obj2 = this.FindNextParentInUnfilteredHierarchy(dr[this.KeyColumn]);
					if (obj2 != null)
					{
						parentKeys.Add(obj2);
					}
					return new GridSerializer.HierarchyQueryNode
					{
						Key = dr[this.KeyColumnName],
						ParentKey = obj2,
						OutlineLevel = (int)dr[this.OutlineLevelColumn]
					};
				};
				if (enumerable.Count<DataRow>() <= first)
				{
					first = 0;
				}
				foreach (DataRow dataRow in enumerable.Skip<DataRow>(first).Take<DataRow>(count))
				{
					list.Add(func(dataRow));
				}
				if (first > 0 && list.Count > 0)
				{
					for (object obj = list[0].ParentKey; obj != null; obj = list[0].ParentKey)
					{
						list.Insert(0, func(this._unfilteredRows[obj]));
					}
				}
				list.ForEach(delegate(GridSerializer.HierarchyQueryNode node)
				{
					node.IsParent = parentKeys.Contains((IComparable)node.Key);
				});
				return list;
			}

			// Token: 0x06011FBB RID: 73659 RVA: 0x006EC294 File Offset: 0x006EA494
			public virtual void PostProcessSlicedSet(IEnumerable<DataRow> slicedRows)
			{
			}

			// Token: 0x06011FBC RID: 73660 RVA: 0x006EC296 File Offset: 0x006EA496
			public virtual void PopulateDescendantCount()
			{
				this.PopulateDescendantCountRecursive(this._topLevelNodes);
			}

			// Token: 0x06011FBD RID: 73661 RVA: 0x006EC2F8 File Offset: 0x006EA4F8
			public virtual void PopulateOutlineLevels()
			{
				if (this.Serializer._completeHierarchyProvider == null)
				{
					this.ForEachNode(delegate(HierarchyNode node, int outlineLevel)
					{
						node.Row[this.OutlineLevelColumn] = outlineLevel;
					}, null);
					return;
				}
				this.ForEachNode(delegate(HierarchyNode node, int outlineLevel)
				{
					node.Row[this.OutlineLevelColumn] = this.Serializer._completeHierarchyProvider.GetOutlineLevel(node.Row[this.KeyColumn]);
				}, null);
			}

			// Token: 0x170057AA RID: 22442
			// (get) Token: 0x06011FBE RID: 73662 RVA: 0x006EC3D8 File Offset: 0x006EA5D8
			public IEnumerable<object> ParentKeys
			{
				get
				{
					List<object> keys = new List<object>();
					if (this.Serializer._completeHierarchyProvider == null)
					{
						this.ForEachNode(delegate(HierarchyNode node, int outlineLevel)
						{
							if (node.Children != null)
							{
								keys.Add(node.Row[this.KeyColumn]);
							}
						}, null);
					}
					else
					{
						this.ForEachNode(delegate(HierarchyNode node, int outlineLevel)
						{
							if (this.Serializer._completeHierarchyProvider.IsParent(node.Row[this.KeyColumn]))
							{
								keys.Add(node.Row[this.KeyColumn]);
							}
						}, null);
					}
					return keys;
				}
			}

			// Token: 0x06011FBF RID: 73663 RVA: 0x006EC4E0 File Offset: 0x006EA6E0
			public IEnumerable<object> ExpandTo(uint expandToLevel)
			{
				List<object> keyList = new List<object>();
				Func<IEnumerable<HierarchyNode>, int, bool> Visit = null;
				Visit = delegate(IEnumerable<HierarchyNode> nodes, int level)
				{
					if (nodes != null)
					{
						foreach (HierarchyNode hierarchyNode in nodes)
						{
							if ((long)level >= (long)((ulong)expandToLevel) && hierarchyNode.Children != null)
							{
								keyList.Add(hierarchyNode.Row[this.KeyColumnName]);
							}
							Visit(hierarchyNode.Children, level + 1);
						}
					}
					return true;
				};
				Visit(this._topLevelNodes, 0);
				return keyList;
			}

			// Token: 0x06011FC0 RID: 73664 RVA: 0x006EC638 File Offset: 0x006EA838
			public GridSerializer.HierarchyState GenerateHierarchyState(IEnumerable<object> recordKeys)
			{
				HashSet<object> keySet = new HashSet<object>(recordKeys);
				List<object> orderedKeyList = new List<object>(keySet.Count);
				List<int> orderedIndexList = new List<int>(keySet.Count);
				List<int> orderedDescendantCountList = new List<int>(keySet.Count);
				int recordIdx = -1;
				Action<IEnumerable<HierarchyNode>> Visit = null;
				Visit = delegate(IEnumerable<HierarchyNode> nodes)
				{
					if (nodes != null)
					{
						foreach (HierarchyNode hierarchyNode in nodes)
						{
							int num = ++recordIdx;
							Visit(hierarchyNode.Children);
							object obj = hierarchyNode.Row[this.KeyColumn.ColumnName];
							if (keySet.Contains(obj))
							{
								orderedKeyList.Add(obj);
								orderedIndexList.Add(num);
								orderedDescendantCountList.Add(hierarchyNode.Row.Field<int?>(this.DescendantCountColumn.ColumnName) ?? 0);
							}
						}
					}
				};
				Visit(this._topLevelNodes);
				return new GridSerializer.HierarchyState
				{
					recordKeys = orderedKeyList,
					recordIdxs = orderedIndexList,
					recordDescendantCounts = orderedDescendantCountList
				};
			}

			// Token: 0x06011FC1 RID: 73665 RVA: 0x006EC6FC File Offset: 0x006EA8FC
			protected void ForEachNode(GridSerializer.HierarchySet.HierarchyNodeFunction fn, GridSerializer.HierarchySet.HierarchyNodePredicate pred)
			{
				this.ForEachNode(fn, null, pred, this._topLevelNodes, 0);
			}

			// Token: 0x06011FC2 RID: 73666 RVA: 0x006EC70E File Offset: 0x006EA90E
			protected void ForEachNodeList(GridSerializer.HierarchySet.HierarchyNodeListFunction fn, GridSerializer.HierarchySet.HierarchyNodePredicate pred)
			{
				this.ForEachNode(null, fn, pred, this._topLevelNodes, 0);
			}

			// Token: 0x06011FC3 RID: 73667 RVA: 0x006EC720 File Offset: 0x006EA920
			private void ForEachNode(GridSerializer.HierarchySet.HierarchyNodeFunction nodeFn, GridSerializer.HierarchySet.HierarchyNodeListFunction nodesFn, GridSerializer.HierarchySet.HierarchyNodePredicate pred, IList<HierarchyNode> nodes, int outlineLevel)
			{
				if (nodes != null && nodes.Count > 0)
				{
					foreach (HierarchyNode hierarchyNode in nodes)
					{
						if (pred == null || pred(hierarchyNode, outlineLevel + 1))
						{
							this.ForEachNode(nodeFn, nodesFn, pred, hierarchyNode.Children, outlineLevel + 1);
						}
						if (nodeFn != null)
						{
							nodeFn(hierarchyNode, outlineLevel);
						}
					}
					if (nodesFn != null)
					{
						nodesFn(nodes, outlineLevel);
					}
				}
			}

			// Token: 0x06011FC4 RID: 73668 RVA: 0x006EC7AC File Offset: 0x006EA9AC
			private int PopulateDescendantCountRecursive(IList<HierarchyNode> curNodes)
			{
				int num = 0;
				if (curNodes != null)
				{
					foreach (HierarchyNode hierarchyNode in curNodes)
					{
						int num2 = this.PopulateDescendantCountRecursive(hierarchyNode.Children);
						if (num2 != 0 || !hierarchyNode.Row.IsNull(this.DescendantCountColumn))
						{
							hierarchyNode.Row.SetField(this.DescendantCountColumn, (num2 != 0) ? new int?(num2) : null);
						}
						num += num2;
					}
					num += curNodes.Count;
				}
				return num;
			}

			// Token: 0x0400BBEE RID: 48110
			protected List<HierarchyNode> _topLevelNodes = new List<HierarchyNode>();

			// Token: 0x0400BBEF RID: 48111
			protected HierarchyValidationMode _validationMode;

			// Token: 0x0400BBF0 RID: 48112
			private DataColumn _parentKeyCol;

			// Token: 0x0400BBF1 RID: 48113
			private DataColumn _outlineLevelCol;

			// Token: 0x0400BBF2 RID: 48114
			private DataColumn _descendantCol;

			// Token: 0x0400BBF3 RID: 48115
			private DataColumn _keyCol;

			// Token: 0x0400BBF4 RID: 48116
			protected IDictionary<object, HierarchyNode> _filteredNodes;

			// Token: 0x0400BBF5 RID: 48117
			protected IDictionary<object, DataRow> _unfilteredRows;

			// Token: 0x02001C63 RID: 7267
			// (Invoke) Token: 0x06011FCC RID: 73676
			protected delegate void HierarchyNodeFunction(HierarchyNode n, int outlineLevel);

			// Token: 0x02001C64 RID: 7268
			// (Invoke) Token: 0x06011FD0 RID: 73680
			protected delegate bool HierarchyNodePredicate(HierarchyNode n, int outlineLevel);

			// Token: 0x02001C65 RID: 7269
			// (Invoke) Token: 0x06011FD4 RID: 73684
			protected delegate void HierarchyNodeListFunction(IList<HierarchyNode> nodes, int outlineLevel);
		}

		// Token: 0x02001C66 RID: 7270
		private sealed class GroupedSet : GridSerializer.HierarchySet
		{
			// Token: 0x170057AB RID: 22443
			// (get) Token: 0x06011FD7 RID: 73687 RVA: 0x006EC84C File Offset: 0x006EAA4C
			public int GroupingDepth
			{
				get
				{
					return Math.Max(this._groupingDepth, base.Serializer._groupedColumns.Count);
				}
			}

			// Token: 0x170057AC RID: 22444
			// (get) Token: 0x06011FD8 RID: 73688 RVA: 0x006EC869 File Offset: 0x006EAA69
			protected override string DescendantCountColumnName
			{
				get
				{
					return base.Serializer.GroupingDescendantCountColumnName;
				}
			}

			// Token: 0x170057AD RID: 22445
			// (get) Token: 0x06011FD9 RID: 73689 RVA: 0x006EC876 File Offset: 0x006EAA76
			protected override string OutlineLevelColumnName
			{
				get
				{
					return base.Serializer.GroupingOutlineLevelColumnName;
				}
			}

			// Token: 0x170057AE RID: 22446
			// (get) Token: 0x06011FDA RID: 73690 RVA: 0x006EC883 File Offset: 0x006EAA83
			protected override string ParentKeyColumnName
			{
				get
				{
					return base.Serializer.GroupingParentKeyColumnName;
				}
			}

			// Token: 0x170057AF RID: 22447
			// (get) Token: 0x06011FDB RID: 73691 RVA: 0x006EC890 File Offset: 0x006EAA90
			protected override DataColumn KeyColumn
			{
				get
				{
					if (this._keyColumn == null)
					{
						base.Serializer._sourceTable.PrimaryKey = null;
						DataColumn dataColumn = base.Serializer._sourceTable.Columns[base.KeyColumnName];
						dataColumn.ColumnName = base.KeyColumnName + "_old";
						this._keyColumn = base.Serializer._sourceTable.Columns.Add(base.KeyColumnName, typeof(object));
						foreach (object obj in base.Serializer._sourceTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							dataRow[this._keyColumn] = dataRow[dataColumn];
						}
						base.Serializer._sourceTable.Columns.Remove(dataColumn);
					}
					return this._keyColumn;
				}
			}

			// Token: 0x06011FDC RID: 73692 RVA: 0x006EC99C File Offset: 0x006EAB9C
			public GroupedSet(GridSerializer serializer, IEnumerable<DataRow> unfilteredRows, IEnumerable<DataRow> filteredRows, bool bSharePointGrid, IDictionary<string, HashSet<object>> groupValuesToBeFiltered)
				: base(serializer, unfilteredRows, filteredRows, HierarchyValidationMode.None)
			{
				this._bSharePointGrid = bSharePointGrid;
				this._groupedColumnDepths = new int[base.Serializer._groupedColumns.Count];
				this._groupingRowStyleIds = ((base.Serializer._groupingGanttBarStyleIds != null) ? base.Serializer._groupingGanttBarStyleIds.ToArray<object>() : null);
				List<GroupingNode> list = new List<GroupingNode>();
				GridSerializer.DataRowComparer<DataRow> dataRowComparer = new GridSerializer.DataRowComparer<DataRow>(base.Serializer, this.SortOrder, (DataRow dr) => dr, false);
				foreach (DataRow dataRow in filteredRows.OrderBy<DataRow, DataRow>((DataRow dr) => dr, dataRowComparer))
				{
					GroupingNode groupingNode = null;
					int? num = null;
					for (int i = 0; i < base.Serializer._groupedColumns.Count; i++)
					{
						string fieldKey = base.Serializer._groupedColumns[i].FieldKey;
						DataColumn dataColumn = base.Serializer._sourceTable.Columns[fieldKey];
						if (num == null)
						{
							if (list.Count - 1 < i || GridSerializer.CompareFields(list[i].DataVal, dataRow.Field<object>(dataColumn), false, base.Serializer.GridFieldMap[fieldKey]) != 0)
							{
								num = new int?(i);
								for (int j = list.Count - 1; j >= i; j--)
								{
									list.RemoveAt(i);
								}
							}
							else
							{
								groupingNode = list[i];
							}
						}
						if ((groupValuesToBeFiltered == null || !groupValuesToBeFiltered.ContainsKey(fieldKey) || !groupValuesToBeFiltered[fieldKey].Contains(dataRow.Field<object>(dataColumn))) && num != null && num <= i)
						{
							GroupingNode groupingNode2 = this.CreateGroupingNode(i, fieldKey, dataRow, groupingNode);
							if (groupingNode == null)
							{
								this._topLevelNodes.Add(groupingNode2);
							}
							list.Add(groupingNode2);
							groupingNode = groupingNode2;
						}
					}
					groupingNode.AddChild(new HierarchyNode(dataRow));
					dataRow[base.ParentKeyColumn] = (string)groupingNode.Row[this.KeyColumn.ColumnName];
				}
				foreach (GroupingNode groupingNode3 in this._generatedRows)
				{
					base.Serializer._sourceTable.Rows.Add(groupingNode3.Row);
				}
				if (base.Serializer._enableHierarchicalGrouping)
				{
					this.PopulateHierarchicalGroupingColumns();
				}
			}

			// Token: 0x06011FDD RID: 73693 RVA: 0x006ECCBC File Offset: 0x006EAEBC
			public override void Init()
			{
				this.PopulateDescendantCount();
				if (!this._bSharePointGrid)
				{
					this.PopulateOutlineLevels();
				}
			}

			// Token: 0x06011FDE RID: 73694 RVA: 0x006ECCD2 File Offset: 0x006EAED2
			private GroupingNode CreateGroupingNode(int columnLevel, string columnName, DataRow row, GroupingNode parentNode)
			{
				return this.CreateGroupingNode(columnLevel, columnName, row, parentNode, this.GenerateGroupedRowKey(row, columnLevel), row.Field<object>(columnName));
			}

			// Token: 0x06011FDF RID: 73695 RVA: 0x006ECCF0 File Offset: 0x006EAEF0
			private GroupingNode CreateGroupingNode(int columnLevel, string columnName, DataRow row, GroupingNode parentNode, string newKey, object dataValue)
			{
				DataRow dataRow = base.Serializer._sourceTable.NewRow();
				dataRow[base.ParentKeyColumn] = ((parentNode != null) ? parentNode.Row[this.KeyColumn] : null);
				dataRow[this.KeyColumn] = newKey;
				IList<GroupBy> list = new List<GroupBy>();
				for (int i = 0; i <= columnLevel; i++)
				{
					GroupBy groupBy = new GroupBy(base.Serializer._groupedColumns[i].FieldKey, (columnName == base.Serializer._groupedColumns[i].FieldKey) ? dataValue : row[base.Serializer._groupedColumns[i].FieldKey]);
					list.Add(groupBy);
					if (groupBy.FieldKey != this.KeyColumn.ColumnName)
					{
						dataRow.SetField(groupBy.FieldKey, groupBy.DataValue);
					}
				}
				GroupingNode groupingNode = new GroupingNode(dataRow, dataValue, list, parentNode);
				this._generatedRows.Add(groupingNode);
				return groupingNode;
			}

			// Token: 0x06011FE0 RID: 73696 RVA: 0x006ECE00 File Offset: 0x006EB000
			public override void PopulateOutlineLevels()
			{
				this.SetOutlineLevels(this._topLevelNodes, 0, 0, null);
			}

			// Token: 0x06011FE1 RID: 73697 RVA: 0x006ECE14 File Offset: 0x006EB014
			private void SetOutlineLevels(IList<HierarchyNode> nodes, int outlineLevel, int lastGroupingLevel, object lastDataVal)
			{
				if (nodes != null && nodes.Count > 0)
				{
					foreach (HierarchyNode hierarchyNode in nodes)
					{
						GroupingNode groupingNode = hierarchyNode as GroupingNode;
						if (groupingNode != null)
						{
							int num = outlineLevel + ((lastGroupingLevel != groupingNode.Criteria.Count - 1 && lastDataVal != null && this._levelMap.ContainsKey(lastDataVal)) ? (this._groupedColumnDepths[lastGroupingLevel] - this._levelMap[lastDataVal]) : 0);
							this.SetOutlineLevels(groupingNode.Children, num + 1, groupingNode.Criteria.Count - 1, groupingNode.DataVal);
							this.SetOutlineLevel(groupingNode, num);
							this._groupingDepth = Math.Max(this._groupingDepth, num + 1);
						}
					}
				}
			}

			// Token: 0x06011FE2 RID: 73698 RVA: 0x006ECF88 File Offset: 0x006EB188
			private void PopulateHierarchicalGroupingColumns()
			{
				int i;
				for (i = base.Serializer._groupedColumns.Count - 1; i >= 0; i--)
				{
					string fieldKey = base.Serializer._groupedColumns[i].FieldKey;
					if (base.Serializer.GridFieldMap[fieldKey].HierarchyTable != null && !base.Serializer.GridFieldMap[fieldKey].MultiValue)
					{
						base.ForEachNodeList(delegate(IList<HierarchyNode> nodes, int outlineLevel)
						{
							if (outlineLevel == i)
							{
								int num = this.ProcessGroupingNodeListForHierarchy(nodes, this.Serializer._groupedColumns[i], i);
								this._groupedColumnDepths[i] = Math.Max(num, this._groupedColumnDepths[i]);
							}
						}, (HierarchyNode n, int outlineLevel) => outlineLevel <= i);
					}
				}
			}

			// Token: 0x06011FE3 RID: 73699 RVA: 0x006ED054 File Offset: 0x006EB254
			private int ComputeLevel(IDictionary<object, object> hTable, object item)
			{
				int num = 0;
				object obj;
				for (obj = item; obj != null; obj = hTable[obj])
				{
					num++;
					if (this._levelMap.ContainsKey(obj))
					{
						num += this._levelMap[obj];
						break;
					}
				}
				obj = item;
				while (obj != null && !this._levelMap.ContainsKey(obj))
				{
					num = (this._levelMap[obj] = num - 1);
					obj = hTable[obj];
				}
				return this._levelMap[item];
			}

			// Token: 0x06011FE4 RID: 73700 RVA: 0x006ED0D0 File Offset: 0x006EB2D0
			private int ProcessGroupingNodeListForHierarchy(IList<HierarchyNode> nodes, FieldOrder order, int columnLevel)
			{
				int num = 0;
				IDictionary<object, object> hierarchyTable = base.Serializer.GridFieldMap[order.FieldKey].HierarchyTable;
				IDictionary<object, GroupingNode> dictionary = new Dictionary<object, GroupingNode>();
				foreach (HierarchyNode hierarchyNode in nodes)
				{
					GroupingNode groupingNode = (GroupingNode)hierarchyNode;
					object obj = groupingNode.Row.Field<object>(order.FieldKey);
					if (obj != null && hierarchyTable.ContainsKey(obj))
					{
						dictionary[obj] = groupingNode;
					}
				}
				foreach (object obj2 in dictionary.Keys.ToArray<object>())
				{
					num = Math.Max(this.ComputeLevel(hierarchyTable, obj2), num);
					object obj3 = hierarchyTable[obj2];
					if (obj3 != null)
					{
						IList<object> list = new List<object>();
						while (obj3 != null && !dictionary.ContainsKey(obj3))
						{
							list.Add(obj3);
							obj3 = hierarchyTable[obj3];
						}
						GroupingNode groupingNode2 = dictionary[obj2];
						GroupingNode groupingNode3 = ((obj3 != null) ? dictionary[obj3] : null);
						string text = this.GenerateGroupedRowKey(groupingNode2.Row, columnLevel);
						for (int j = list.Count - 1; j >= 0; j--)
						{
							text = text + ':' + list[j].ToString();
							GroupingNode groupingNode4 = this.CreateGroupingNode(columnLevel, order.FieldKey, groupingNode2.Row, groupingNode3, text, list[j]);
							dictionary.Add(list[j], groupingNode4);
							if (groupingNode3 == null)
							{
								nodes.Add(groupingNode4);
								groupingNode4.Parent = groupingNode2.Parent;
							}
							groupingNode3 = groupingNode4;
						}
						nodes.Remove(groupingNode2);
						groupingNode3.AddChild(groupingNode2);
						groupingNode2.Parent = groupingNode3;
					}
				}
				return num;
			}

			// Token: 0x06011FE5 RID: 73701 RVA: 0x006ED2B0 File Offset: 0x006EB4B0
			private void SetOutlineLevel(GroupingNode n, int outlineLevel)
			{
				n.Row[base.OutlineLevelColumn] = outlineLevel;
				if (base.Serializer._groupingGanttBarStyleIds != null)
				{
					n.Row[base.Serializer.GanttBarStyleIdsColumnName] = this._groupingRowStyleIds[outlineLevel % this._groupingRowStyleIds.Count];
				}
			}

			// Token: 0x170057B0 RID: 22448
			// (get) Token: 0x06011FE6 RID: 73702 RVA: 0x006ED310 File Offset: 0x006EB510
			public override FieldOrderCollection SortOrder
			{
				get
				{
					FieldOrderCollection fieldOrderCollection = new FieldOrderCollection();
					fieldOrderCollection.AddRange(base.Serializer._groupedColumns);
					fieldOrderCollection.AddRange(base.Serializer.SortedColumns);
					return fieldOrderCollection;
				}
			}

			// Token: 0x170057B1 RID: 22449
			// (get) Token: 0x06011FE7 RID: 73703 RVA: 0x006ED346 File Offset: 0x006EB546
			public IList<GroupingNode> SlicedGeneratedRows
			{
				get
				{
					return this._slicedGeneratedRows;
				}
			}

			// Token: 0x06011FE8 RID: 73704 RVA: 0x006ED404 File Offset: 0x006EB604
			public override void PostProcessSlicedSet(IEnumerable<DataRow> slicedRows)
			{
				Dictionary<object, DataRow> dictionary = slicedRows.ToDictionary<DataRow, object>((DataRow dr) => dr[this.KeyColumn.ColumnName]);
				IList<GroupingNode> list = new List<GroupingNode>();
				Dictionary<object, DataRow> dictionary2 = new Dictionary<object, DataRow>();
				foreach (GroupingNode groupingNode in this._generatedRows)
				{
					DataRow dataRow;
					if (dictionary.TryGetValue(groupingNode.Row[this.KeyColumn.ColumnName], out dataRow))
					{
						dictionary2[groupingNode.Row[this.KeyColumn.ColumnName]] = groupingNode.Row;
						groupingNode.Row = dataRow;
						foreach (GroupBy groupBy in groupingNode.Criteria)
						{
							if (groupBy.FieldKey != this.KeyColumn.ColumnName)
							{
								dataRow[groupBy.FieldKey] = dataRow.Table.Columns[groupBy.FieldKey].DefaultValue;
							}
						}
						if (groupingNode.Parent == null || !dictionary.ContainsKey(groupingNode.Parent.Row[this.KeyColumn.ColumnName]))
						{
							list.Add(groupingNode);
						}
					}
				}
				HashSet<HierarchyNode> visitedNodes = new HashSet<HierarchyNode>();
				Action<GroupingNode> Visit = null;
				Visit = delegate(GroupingNode node)
				{
					if (visitedNodes.Contains(node))
					{
						return;
					}
					visitedNodes.Add(node);
					if (node.Children != null)
					{
						foreach (HierarchyNode hierarchyNode in node.Children)
						{
							GroupingNode groupingNode4 = hierarchyNode as GroupingNode;
							if (groupingNode4 != null)
							{
								Visit(groupingNode4);
							}
						}
					}
					this._slicedGeneratedRows.Add(node);
				};
				foreach (GroupingNode groupingNode2 in list)
				{
					Visit(groupingNode2);
				}
				if (base.Serializer._fnPopulateGroupingRows != null)
				{
					base.Serializer._fnPopulateGroupingRows(this._slicedGeneratedRows);
				}
				foreach (GroupingNode groupingNode3 in this._generatedRows)
				{
					DataRow dataRow2;
					if (dictionary2.TryGetValue(groupingNode3.Row[this.KeyColumn.ColumnName], out dataRow2))
					{
						groupingNode3.Row = dataRow2;
					}
				}
			}

			// Token: 0x06011FE9 RID: 73705 RVA: 0x006ED6A8 File Offset: 0x006EB8A8
			private string GenerateGroupedRowKey(DataRow seedRow, int groupOutlineLevel)
			{
				StringBuilder stringBuilder = new StringBuilder(base.Serializer.GroupingRecordKeyPrefix);
				stringBuilder.Append(" ");
				for (int i = 0; i <= groupOutlineLevel; i++)
				{
					string fieldKey = base.Serializer._groupedColumns[i].FieldKey;
					stringBuilder.Append(fieldKey);
					stringBuilder.Append(":");
					object obj = seedRow.Field<object>(fieldKey);
					if (obj != null)
					{
						if (base.Serializer.GridFieldMap[fieldKey].MultiValue)
						{
							using (IEnumerator enumerator = ((IEnumerable)obj).GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj2 = enumerator.Current;
									if (obj2 != null)
									{
										stringBuilder.Append(obj2.ToString());
										stringBuilder.Append("_");
									}
								}
								goto IL_00D5;
							}
						}
						stringBuilder.Append(obj.ToString());
					}
					IL_00D5:
					if (i != groupOutlineLevel)
					{
						stringBuilder.Append(" ");
					}
				}
				return stringBuilder.ToString();
			}

			// Token: 0x0400BBF9 RID: 48121
			private IList<GroupingNode> _generatedRows = new List<GroupingNode>();

			// Token: 0x0400BBFA RID: 48122
			private IList<GroupingNode> _slicedGeneratedRows = new List<GroupingNode>();

			// Token: 0x0400BBFB RID: 48123
			private IList<int> _groupedColumnDepths;

			// Token: 0x0400BBFC RID: 48124
			private bool _bSharePointGrid;

			// Token: 0x0400BBFD RID: 48125
			private IList<object> _groupingRowStyleIds;

			// Token: 0x0400BBFE RID: 48126
			private int _groupingDepth;

			// Token: 0x0400BBFF RID: 48127
			private DataColumn _keyColumn;

			// Token: 0x0400BC00 RID: 48128
			private IDictionary<object, int> _levelMap = new Dictionary<object, int>();
		}
	}
}
