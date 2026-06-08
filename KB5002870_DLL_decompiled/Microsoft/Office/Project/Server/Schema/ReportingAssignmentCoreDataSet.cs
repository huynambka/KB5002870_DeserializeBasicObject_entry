using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Schema;

[DesignerCategory("code")]
[HelpKeyword("vs.data.DataSet")]
[Serializable]
[ToolboxItem(true)]
[XmlRoot("ReportingAssignmentCoreDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingAssignmentCoreDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void AssignmentDataRowChangeEventHandler(object sender, AssignmentDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class AssignmentDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnAssignmentUID;

		private DataColumn columnProjectUID;

		private DataColumn columnResourceUID;

		private DataColumn columnTaskUID;

		private DataColumn columnResourceOwnerUID;

		private DataColumn columnAssignmentCost;

		private DataColumn columnAssignmentOvertimeCost;

		private DataColumn columnAssignmentActualCost;

		private DataColumn columnAssignmentActualOvertimeCost;

		private DataColumn columnAssignmentWork;

		private DataColumn columnAssignmentOvertimeWork;

		private DataColumn columnAssignmentActualWork;

		private DataColumn columnAssignmentActualOvertimeWork;

		private DataColumn columnAssignmentMaterialWork;

		private DataColumn columnAssignmentMaterialActualWork;

		private DataColumn columnAssignmentPercentWorkCompleted;

		private DataColumn columnAssignmentStartDate;

		private DataColumn columnAssignmentFinishDate;

		private DataColumn columnAssignmentActualStartDate;

		private DataColumn columnAssignmentActualFinishDate;

		private DataColumn columnAssignmentDelay;

		private DataColumn columnAssignmentStartVariance;

		private DataColumn columnAssignmentFinishVariance;

		private DataColumn columnAssignmentACWP;

		private DataColumn columnAssignmentBCWP;

		private DataColumn columnAssignmentBCWS;

		private DataColumn columnAssignmentBookingID;

		private DataColumn columnAssignmentType;

		private DataColumn columnAssignmentResourceType;

		private DataColumn columnAssignmentIsPublished;

		private DataColumn columnAssignmentCostVariance;

		private DataColumn columnAssignmentWorkVariance;

		private DataColumn columnAssignmentCV;

		private DataColumn columnAssignmentSV;

		private DataColumn columnAssignmentVAC;

		private DataColumn columnAssignmentIsOverallocated;

		private DataColumn columnAssignmentPeakUnits;

		private DataColumn columnAssignmentCreatedRevisionCounter;

		private DataColumn columnAssignmentModifiedRevisionCounter;

		private DataColumn columnAssignmentCreatedDate;

		private DataColumn columnAssignmentModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentUIDColumn => columnAssignmentUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceUIDColumn => columnResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TaskUIDColumn => columnTaskUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourceOwnerUIDColumn => columnResourceOwnerUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentCostColumn => columnAssignmentCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentOvertimeCostColumn => columnAssignmentOvertimeCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualCostColumn => columnAssignmentActualCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualOvertimeCostColumn => columnAssignmentActualOvertimeCost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentWorkColumn => columnAssignmentWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentOvertimeWorkColumn => columnAssignmentOvertimeWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualWorkColumn => columnAssignmentActualWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualOvertimeWorkColumn => columnAssignmentActualOvertimeWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentMaterialWorkColumn => columnAssignmentMaterialWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentMaterialActualWorkColumn => columnAssignmentMaterialActualWork;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentPercentWorkCompletedColumn => columnAssignmentPercentWorkCompleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentStartDateColumn => columnAssignmentStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentFinishDateColumn => columnAssignmentFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualStartDateColumn => columnAssignmentActualStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentActualFinishDateColumn => columnAssignmentActualFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentDelayColumn => columnAssignmentDelay;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentStartVarianceColumn => columnAssignmentStartVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentFinishVarianceColumn => columnAssignmentFinishVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentACWPColumn => columnAssignmentACWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBCWPColumn => columnAssignmentBCWP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBCWSColumn => columnAssignmentBCWS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentBookingIDColumn => columnAssignmentBookingID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentTypeColumn => columnAssignmentType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentResourceTypeColumn => columnAssignmentResourceType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentIsPublishedColumn => columnAssignmentIsPublished;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentCostVarianceColumn => columnAssignmentCostVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentWorkVarianceColumn => columnAssignmentWorkVariance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentCVColumn => columnAssignmentCV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentSVColumn => columnAssignmentSV;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentVACColumn => columnAssignmentVAC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentIsOverallocatedColumn => columnAssignmentIsOverallocated;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentPeakUnitsColumn => columnAssignmentPeakUnits;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentCreatedRevisionCounterColumn => columnAssignmentCreatedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentModifiedRevisionCounterColumn => columnAssignmentModifiedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentCreatedDateColumn => columnAssignmentCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AssignmentModifiedDateColumn => columnAssignmentModifiedDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDataRow this[int index] => (AssignmentDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentDataRowChangeEventHandler AssignmentDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentDataRowChangeEventHandler AssignmentDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentDataRowChangeEventHandler AssignmentDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event AssignmentDataRowChangeEventHandler AssignmentDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDataDataTable()
		{
			base.TableName = "AssignmentData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentDataDataTable(DataTable table)
		{
			base.TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				base.CaseSensitive = table.CaseSensitive;
			}
			if (table.Locale.ToString() != table.DataSet.Locale.ToString())
			{
				base.Locale = table.Locale;
			}
			if (table.Namespace != table.DataSet.Namespace)
			{
				base.Namespace = table.Namespace;
			}
			base.Prefix = table.Prefix;
			base.MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected AssignmentDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddAssignmentDataRow(AssignmentDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDataRow AddAssignmentDataRow(Guid AssignmentUID, Guid ProjectUID, Guid ResourceUID, Guid TaskUID, Guid ResourceOwnerUID, decimal AssignmentCost, decimal AssignmentOvertimeCost, decimal AssignmentActualCost, decimal AssignmentActualOvertimeCost, decimal AssignmentWork, decimal AssignmentOvertimeWork, decimal AssignmentActualWork, decimal AssignmentActualOvertimeWork, decimal AssignmentMaterialWork, decimal AssignmentMaterialActualWork, short AssignmentPercentWorkCompleted, DateTime AssignmentStartDate, DateTime AssignmentFinishDate, DateTime AssignmentActualStartDate, DateTime AssignmentActualFinishDate, decimal AssignmentDelay, decimal AssignmentStartVariance, decimal AssignmentFinishVariance, decimal AssignmentACWP, decimal AssignmentBCWP, decimal AssignmentBCWS, int AssignmentBookingID, int AssignmentType, short AssignmentResourceType, bool AssignmentIsPublished, decimal AssignmentCostVariance, decimal AssignmentWorkVariance, decimal AssignmentCV, decimal AssignmentSV, decimal AssignmentVAC, bool AssignmentIsOverallocated, decimal AssignmentPeakUnits, int AssignmentCreatedRevisionCounter, int AssignmentModifiedRevisionCounter, DateTime AssignmentCreatedDate, DateTime AssignmentModifiedDate)
		{
			AssignmentDataRow assignmentDataRow = (AssignmentDataRow)NewRow();
			object[] itemArray = new object[41]
			{
				AssignmentUID, ProjectUID, ResourceUID, TaskUID, ResourceOwnerUID, AssignmentCost, AssignmentOvertimeCost, AssignmentActualCost, AssignmentActualOvertimeCost, AssignmentWork,
				AssignmentOvertimeWork, AssignmentActualWork, AssignmentActualOvertimeWork, AssignmentMaterialWork, AssignmentMaterialActualWork, AssignmentPercentWorkCompleted, AssignmentStartDate, AssignmentFinishDate, AssignmentActualStartDate, AssignmentActualFinishDate,
				AssignmentDelay, AssignmentStartVariance, AssignmentFinishVariance, AssignmentACWP, AssignmentBCWP, AssignmentBCWS, AssignmentBookingID, AssignmentType, AssignmentResourceType, AssignmentIsPublished,
				AssignmentCostVariance, AssignmentWorkVariance, AssignmentCV, AssignmentSV, AssignmentVAC, AssignmentIsOverallocated, AssignmentPeakUnits, AssignmentCreatedRevisionCounter, AssignmentModifiedRevisionCounter, AssignmentCreatedDate,
				AssignmentModifiedDate
			};
			assignmentDataRow.ItemArray = itemArray;
			base.Rows.Add(assignmentDataRow);
			return assignmentDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public virtual IEnumerator GetEnumerator()
		{
			return base.Rows.GetEnumerator();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			AssignmentDataDataTable assignmentDataDataTable = (AssignmentDataDataTable)base.Clone();
			assignmentDataDataTable.InitVars();
			return assignmentDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new AssignmentDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnAssignmentUID = base.Columns["AssignmentUID"];
			columnProjectUID = base.Columns["ProjectUID"];
			columnResourceUID = base.Columns["ResourceUID"];
			columnTaskUID = base.Columns["TaskUID"];
			columnResourceOwnerUID = base.Columns["ResourceOwnerUID"];
			columnAssignmentCost = base.Columns["AssignmentCost"];
			columnAssignmentOvertimeCost = base.Columns["AssignmentOvertimeCost"];
			columnAssignmentActualCost = base.Columns["AssignmentActualCost"];
			columnAssignmentActualOvertimeCost = base.Columns["AssignmentActualOvertimeCost"];
			columnAssignmentWork = base.Columns["AssignmentWork"];
			columnAssignmentOvertimeWork = base.Columns["AssignmentOvertimeWork"];
			columnAssignmentActualWork = base.Columns["AssignmentActualWork"];
			columnAssignmentActualOvertimeWork = base.Columns["AssignmentActualOvertimeWork"];
			columnAssignmentMaterialWork = base.Columns["AssignmentMaterialWork"];
			columnAssignmentMaterialActualWork = base.Columns["AssignmentMaterialActualWork"];
			columnAssignmentPercentWorkCompleted = base.Columns["AssignmentPercentWorkCompleted"];
			columnAssignmentStartDate = base.Columns["AssignmentStartDate"];
			columnAssignmentFinishDate = base.Columns["AssignmentFinishDate"];
			columnAssignmentActualStartDate = base.Columns["AssignmentActualStartDate"];
			columnAssignmentActualFinishDate = base.Columns["AssignmentActualFinishDate"];
			columnAssignmentDelay = base.Columns["AssignmentDelay"];
			columnAssignmentStartVariance = base.Columns["AssignmentStartVariance"];
			columnAssignmentFinishVariance = base.Columns["AssignmentFinishVariance"];
			columnAssignmentACWP = base.Columns["AssignmentACWP"];
			columnAssignmentBCWP = base.Columns["AssignmentBCWP"];
			columnAssignmentBCWS = base.Columns["AssignmentBCWS"];
			columnAssignmentBookingID = base.Columns["AssignmentBookingID"];
			columnAssignmentType = base.Columns["AssignmentType"];
			columnAssignmentResourceType = base.Columns["AssignmentResourceType"];
			columnAssignmentIsPublished = base.Columns["AssignmentIsPublished"];
			columnAssignmentCostVariance = base.Columns["AssignmentCostVariance"];
			columnAssignmentWorkVariance = base.Columns["AssignmentWorkVariance"];
			columnAssignmentCV = base.Columns["AssignmentCV"];
			columnAssignmentSV = base.Columns["AssignmentSV"];
			columnAssignmentVAC = base.Columns["AssignmentVAC"];
			columnAssignmentIsOverallocated = base.Columns["AssignmentIsOverallocated"];
			columnAssignmentPeakUnits = base.Columns["AssignmentPeakUnits"];
			columnAssignmentCreatedRevisionCounter = base.Columns["AssignmentCreatedRevisionCounter"];
			columnAssignmentModifiedRevisionCounter = base.Columns["AssignmentModifiedRevisionCounter"];
			columnAssignmentCreatedDate = base.Columns["AssignmentCreatedDate"];
			columnAssignmentModifiedDate = base.Columns["AssignmentModifiedDate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnAssignmentUID = new DataColumn("AssignmentUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnAssignmentUID);
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnResourceUID = new DataColumn("ResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnResourceUID);
			columnTaskUID = new DataColumn("TaskUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnTaskUID);
			columnResourceOwnerUID = new DataColumn("ResourceOwnerUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnResourceOwnerUID);
			columnAssignmentCost = new DataColumn("AssignmentCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentCost);
			columnAssignmentOvertimeCost = new DataColumn("AssignmentOvertimeCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentOvertimeCost);
			columnAssignmentActualCost = new DataColumn("AssignmentActualCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualCost);
			columnAssignmentActualOvertimeCost = new DataColumn("AssignmentActualOvertimeCost", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualOvertimeCost);
			columnAssignmentWork = new DataColumn("AssignmentWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentWork);
			columnAssignmentOvertimeWork = new DataColumn("AssignmentOvertimeWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentOvertimeWork);
			columnAssignmentActualWork = new DataColumn("AssignmentActualWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualWork);
			columnAssignmentActualOvertimeWork = new DataColumn("AssignmentActualOvertimeWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualOvertimeWork);
			columnAssignmentMaterialWork = new DataColumn("AssignmentMaterialWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentMaterialWork);
			columnAssignmentMaterialActualWork = new DataColumn("AssignmentMaterialActualWork", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentMaterialActualWork);
			columnAssignmentPercentWorkCompleted = new DataColumn("AssignmentPercentWorkCompleted", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnAssignmentPercentWorkCompleted);
			columnAssignmentStartDate = new DataColumn("AssignmentStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentStartDate);
			columnAssignmentFinishDate = new DataColumn("AssignmentFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentFinishDate);
			columnAssignmentActualStartDate = new DataColumn("AssignmentActualStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualStartDate);
			columnAssignmentActualFinishDate = new DataColumn("AssignmentActualFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentActualFinishDate);
			columnAssignmentDelay = new DataColumn("AssignmentDelay", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentDelay);
			columnAssignmentStartVariance = new DataColumn("AssignmentStartVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentStartVariance);
			columnAssignmentFinishVariance = new DataColumn("AssignmentFinishVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentFinishVariance);
			columnAssignmentACWP = new DataColumn("AssignmentACWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentACWP);
			columnAssignmentBCWP = new DataColumn("AssignmentBCWP", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBCWP);
			columnAssignmentBCWS = new DataColumn("AssignmentBCWS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBCWS);
			columnAssignmentBookingID = new DataColumn("AssignmentBookingID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAssignmentBookingID);
			columnAssignmentType = new DataColumn("AssignmentType", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAssignmentType);
			columnAssignmentResourceType = new DataColumn("AssignmentResourceType", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnAssignmentResourceType);
			columnAssignmentIsPublished = new DataColumn("AssignmentIsPublished", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnAssignmentIsPublished);
			columnAssignmentCostVariance = new DataColumn("AssignmentCostVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentCostVariance);
			columnAssignmentWorkVariance = new DataColumn("AssignmentWorkVariance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentWorkVariance);
			columnAssignmentCV = new DataColumn("AssignmentCV", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentCV);
			columnAssignmentSV = new DataColumn("AssignmentSV", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentSV);
			columnAssignmentVAC = new DataColumn("AssignmentVAC", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentVAC);
			columnAssignmentIsOverallocated = new DataColumn("AssignmentIsOverallocated", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnAssignmentIsOverallocated);
			columnAssignmentPeakUnits = new DataColumn("AssignmentPeakUnits", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnAssignmentPeakUnits);
			columnAssignmentCreatedRevisionCounter = new DataColumn("AssignmentCreatedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAssignmentCreatedRevisionCounter);
			columnAssignmentModifiedRevisionCounter = new DataColumn("AssignmentModifiedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnAssignmentModifiedRevisionCounter);
			columnAssignmentCreatedDate = new DataColumn("AssignmentCreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentCreatedDate);
			columnAssignmentModifiedDate = new DataColumn("AssignmentModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnAssignmentModifiedDate);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDataRow NewAssignmentDataRow()
		{
			return (AssignmentDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new AssignmentDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(AssignmentDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.AssignmentDataRowChanged != null)
			{
				this.AssignmentDataRowChanged(this, new AssignmentDataRowChangeEvent((AssignmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.AssignmentDataRowChanging != null)
			{
				this.AssignmentDataRowChanging(this, new AssignmentDataRowChangeEvent((AssignmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.AssignmentDataRowDeleted != null)
			{
				this.AssignmentDataRowDeleted(this, new AssignmentDataRowChangeEvent((AssignmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.AssignmentDataRowDeleting != null)
			{
				this.AssignmentDataRowDeleting(this, new AssignmentDataRowChangeEvent((AssignmentDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveAssignmentDataRow(AssignmentDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingAssignmentCoreDataSet reportingAssignmentCoreDataSet = new ReportingAssignmentCoreDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny2.MinOccurs = 1m;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = reportingAssignmentCoreDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "AssignmentDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingAssignmentCoreDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	public class AssignmentDataRow : DataRow
	{
		private AssignmentDataDataTable tableAssignmentData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid AssignmentUID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentData.AssignmentUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentUID' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentData.ProjectUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUID' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ResourceUID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentData.ResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceUID' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.ResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid TaskUID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentData.TaskUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'TaskUID' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.TaskUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ResourceOwnerUID
		{
			get
			{
				try
				{
					return (Guid)base[tableAssignmentData.ResourceOwnerUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourceOwnerUID' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.ResourceOwnerUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentCost' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentOvertimeCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentOvertimeCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentOvertimeCost' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentOvertimeCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentActualCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentActualCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualCost' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentActualCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentActualOvertimeCost
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentActualOvertimeCostColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualOvertimeCost' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentActualOvertimeCostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentWork' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentOvertimeWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentOvertimeWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentOvertimeWork' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentOvertimeWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentActualWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentActualWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualWork' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentActualWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentActualOvertimeWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentActualOvertimeWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualOvertimeWork' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentActualOvertimeWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentMaterialWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentMaterialWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentMaterialWork' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentMaterialWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentMaterialActualWork
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentMaterialActualWorkColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentMaterialActualWork' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentMaterialActualWorkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short AssignmentPercentWorkCompleted
		{
			get
			{
				try
				{
					return (short)base[tableAssignmentData.AssignmentPercentWorkCompletedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentPercentWorkCompleted' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentPercentWorkCompletedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentData.AssignmentStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentStartDate' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentData.AssignmentFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentFinishDate' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentActualStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentData.AssignmentActualStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualStartDate' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentActualStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentActualFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentData.AssignmentActualFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentActualFinishDate' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentActualFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentDelay
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentDelayColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentDelay' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentDelayColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentStartVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentStartVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentStartVariance' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentStartVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentFinishVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentFinishVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentFinishVariance' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentFinishVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentACWP
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentACWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentACWP' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentACWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBCWP
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentBCWPColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBCWP' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentBCWPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentBCWS
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentBCWSColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBCWS' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentBCWSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AssignmentBookingID
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentData.AssignmentBookingIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentBookingID' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentBookingIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AssignmentType
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentData.AssignmentTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentType' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short AssignmentResourceType
		{
			get
			{
				try
				{
					return (short)base[tableAssignmentData.AssignmentResourceTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentResourceType' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentResourceTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool AssignmentIsPublished
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentData.AssignmentIsPublishedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentIsPublished' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentIsPublishedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentCostVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentCostVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentCostVariance' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentCostVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentWorkVariance
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentWorkVarianceColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentWorkVariance' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentWorkVarianceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentCV
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentCVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentCV' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentCVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentSV
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentSVColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentSV' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentSVColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentVAC
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentVACColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentVAC' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentVACColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool AssignmentIsOverallocated
		{
			get
			{
				try
				{
					return (bool)base[tableAssignmentData.AssignmentIsOverallocatedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentIsOverallocated' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentIsOverallocatedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal AssignmentPeakUnits
		{
			get
			{
				try
				{
					return (decimal)base[tableAssignmentData.AssignmentPeakUnitsColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentPeakUnits' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentPeakUnitsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AssignmentCreatedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentData.AssignmentCreatedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentCreatedRevisionCounter' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentCreatedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int AssignmentModifiedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableAssignmentData.AssignmentModifiedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentModifiedRevisionCounter' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentModifiedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentCreatedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentData.AssignmentCreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentCreatedDate' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentCreatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime AssignmentModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableAssignmentData.AssignmentModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'AssignmentModifiedDate' in table 'AssignmentData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableAssignmentData.AssignmentModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal AssignmentDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableAssignmentData = (AssignmentDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentUIDNull()
		{
			return IsNull(tableAssignmentData.AssignmentUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentUIDNull()
		{
			base[tableAssignmentData.AssignmentUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUIDNull()
		{
			return IsNull(tableAssignmentData.ProjectUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUIDNull()
		{
			base[tableAssignmentData.ProjectUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceUIDNull()
		{
			return IsNull(tableAssignmentData.ResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceUIDNull()
		{
			base[tableAssignmentData.ResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaskUIDNull()
		{
			return IsNull(tableAssignmentData.TaskUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaskUIDNull()
		{
			base[tableAssignmentData.TaskUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourceOwnerUIDNull()
		{
			return IsNull(tableAssignmentData.ResourceOwnerUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourceOwnerUIDNull()
		{
			base[tableAssignmentData.ResourceOwnerUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentCostNull()
		{
			return IsNull(tableAssignmentData.AssignmentCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentCostNull()
		{
			base[tableAssignmentData.AssignmentCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentOvertimeCostNull()
		{
			return IsNull(tableAssignmentData.AssignmentOvertimeCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentOvertimeCostNull()
		{
			base[tableAssignmentData.AssignmentOvertimeCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualCostNull()
		{
			return IsNull(tableAssignmentData.AssignmentActualCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualCostNull()
		{
			base[tableAssignmentData.AssignmentActualCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualOvertimeCostNull()
		{
			return IsNull(tableAssignmentData.AssignmentActualOvertimeCostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualOvertimeCostNull()
		{
			base[tableAssignmentData.AssignmentActualOvertimeCostColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentWorkNull()
		{
			return IsNull(tableAssignmentData.AssignmentWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentWorkNull()
		{
			base[tableAssignmentData.AssignmentWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentOvertimeWorkNull()
		{
			return IsNull(tableAssignmentData.AssignmentOvertimeWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentOvertimeWorkNull()
		{
			base[tableAssignmentData.AssignmentOvertimeWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualWorkNull()
		{
			return IsNull(tableAssignmentData.AssignmentActualWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualWorkNull()
		{
			base[tableAssignmentData.AssignmentActualWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualOvertimeWorkNull()
		{
			return IsNull(tableAssignmentData.AssignmentActualOvertimeWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualOvertimeWorkNull()
		{
			base[tableAssignmentData.AssignmentActualOvertimeWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentMaterialWorkNull()
		{
			return IsNull(tableAssignmentData.AssignmentMaterialWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentMaterialWorkNull()
		{
			base[tableAssignmentData.AssignmentMaterialWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentMaterialActualWorkNull()
		{
			return IsNull(tableAssignmentData.AssignmentMaterialActualWorkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentMaterialActualWorkNull()
		{
			base[tableAssignmentData.AssignmentMaterialActualWorkColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentPercentWorkCompletedNull()
		{
			return IsNull(tableAssignmentData.AssignmentPercentWorkCompletedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentPercentWorkCompletedNull()
		{
			base[tableAssignmentData.AssignmentPercentWorkCompletedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentStartDateNull()
		{
			return IsNull(tableAssignmentData.AssignmentStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentStartDateNull()
		{
			base[tableAssignmentData.AssignmentStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentFinishDateNull()
		{
			return IsNull(tableAssignmentData.AssignmentFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentFinishDateNull()
		{
			base[tableAssignmentData.AssignmentFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualStartDateNull()
		{
			return IsNull(tableAssignmentData.AssignmentActualStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualStartDateNull()
		{
			base[tableAssignmentData.AssignmentActualStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentActualFinishDateNull()
		{
			return IsNull(tableAssignmentData.AssignmentActualFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentActualFinishDateNull()
		{
			base[tableAssignmentData.AssignmentActualFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentDelayNull()
		{
			return IsNull(tableAssignmentData.AssignmentDelayColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentDelayNull()
		{
			base[tableAssignmentData.AssignmentDelayColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentStartVarianceNull()
		{
			return IsNull(tableAssignmentData.AssignmentStartVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentStartVarianceNull()
		{
			base[tableAssignmentData.AssignmentStartVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentFinishVarianceNull()
		{
			return IsNull(tableAssignmentData.AssignmentFinishVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentFinishVarianceNull()
		{
			base[tableAssignmentData.AssignmentFinishVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentACWPNull()
		{
			return IsNull(tableAssignmentData.AssignmentACWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentACWPNull()
		{
			base[tableAssignmentData.AssignmentACWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBCWPNull()
		{
			return IsNull(tableAssignmentData.AssignmentBCWPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBCWPNull()
		{
			base[tableAssignmentData.AssignmentBCWPColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBCWSNull()
		{
			return IsNull(tableAssignmentData.AssignmentBCWSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBCWSNull()
		{
			base[tableAssignmentData.AssignmentBCWSColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentBookingIDNull()
		{
			return IsNull(tableAssignmentData.AssignmentBookingIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentBookingIDNull()
		{
			base[tableAssignmentData.AssignmentBookingIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentTypeNull()
		{
			return IsNull(tableAssignmentData.AssignmentTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentTypeNull()
		{
			base[tableAssignmentData.AssignmentTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentResourceTypeNull()
		{
			return IsNull(tableAssignmentData.AssignmentResourceTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentResourceTypeNull()
		{
			base[tableAssignmentData.AssignmentResourceTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentIsPublishedNull()
		{
			return IsNull(tableAssignmentData.AssignmentIsPublishedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentIsPublishedNull()
		{
			base[tableAssignmentData.AssignmentIsPublishedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentCostVarianceNull()
		{
			return IsNull(tableAssignmentData.AssignmentCostVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentCostVarianceNull()
		{
			base[tableAssignmentData.AssignmentCostVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentWorkVarianceNull()
		{
			return IsNull(tableAssignmentData.AssignmentWorkVarianceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentWorkVarianceNull()
		{
			base[tableAssignmentData.AssignmentWorkVarianceColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentCVNull()
		{
			return IsNull(tableAssignmentData.AssignmentCVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentCVNull()
		{
			base[tableAssignmentData.AssignmentCVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentSVNull()
		{
			return IsNull(tableAssignmentData.AssignmentSVColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentSVNull()
		{
			base[tableAssignmentData.AssignmentSVColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentVACNull()
		{
			return IsNull(tableAssignmentData.AssignmentVACColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentVACNull()
		{
			base[tableAssignmentData.AssignmentVACColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentIsOverallocatedNull()
		{
			return IsNull(tableAssignmentData.AssignmentIsOverallocatedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentIsOverallocatedNull()
		{
			base[tableAssignmentData.AssignmentIsOverallocatedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentPeakUnitsNull()
		{
			return IsNull(tableAssignmentData.AssignmentPeakUnitsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentPeakUnitsNull()
		{
			base[tableAssignmentData.AssignmentPeakUnitsColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentCreatedRevisionCounterNull()
		{
			return IsNull(tableAssignmentData.AssignmentCreatedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentCreatedRevisionCounterNull()
		{
			base[tableAssignmentData.AssignmentCreatedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentModifiedRevisionCounterNull()
		{
			return IsNull(tableAssignmentData.AssignmentModifiedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentModifiedRevisionCounterNull()
		{
			base[tableAssignmentData.AssignmentModifiedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentCreatedDateNull()
		{
			return IsNull(tableAssignmentData.AssignmentCreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentCreatedDateNull()
		{
			base[tableAssignmentData.AssignmentCreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAssignmentModifiedDateNull()
		{
			return IsNull(tableAssignmentData.AssignmentModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAssignmentModifiedDateNull()
		{
			base[tableAssignmentData.AssignmentModifiedDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class AssignmentDataRowChangeEvent : EventArgs
	{
		private AssignmentDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public AssignmentDataRowChangeEvent(AssignmentDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private AssignmentDataDataTable tableAssignmentData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public AssignmentDataDataTable AssignmentData => tableAssignmentData;

	[Browsable(true)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataTableCollection Tables => base.Tables;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataRelationCollection Relations => base.Relations;

	public new void EndInit()
	{
		base.EndInit();
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(AssignmentData, "AssignmentVAC", "AssignmentResourceType", "AssignmentFinishDate", "AssignmentStartDate", "AssignmentActualCost", "AssignmentCostVariance", "AssignmentActualOvertimeWork", "AssignmentCreatedRevisionCounter", "AssignmentOvertimeCost", "AssignmentActualFinishDate", "ResourceUID", "ResourceOwnerUID", "AssignmentModifiedRevisionCounter", "AssignmentFinishVariance", "AssignmentIsOverallocated", "AssignmentStartVariance", "AssignmentACWP", "AssignmentPercentWorkCompleted", "AssignmentBCWP", "AssignmentWorkVariance", "AssignmentIsPublished", "AssignmentUID", "AssignmentCost", "AssignmentActualWork", "AssignmentBookingID", "AssignmentMaterialActualWork", "TaskUID", "ProjectUID", "AssignmentActualOvertimeCost", "AssignmentPeakUnits", "AssignmentCV", "AssignmentDelay", "AssignmentSV", "AssignmentActualStartDate", "AssignmentBCWS", "AssignmentModifiedDate", "AssignmentType", "AssignmentWork", "AssignmentOvertimeWork", "AssignmentCreatedDate", "AssignmentMaterialWork");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingAssignmentCoreDataSet()
	{
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected ReportingAssignmentCoreDataSet(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = (string)info.GetValue("XmlSchema", typeof(string));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["AssignmentData"] != null)
			{
				base.Tables.Add(new AssignmentDataDataTable(dataSet.Tables["AssignmentData"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override DataSet Clone()
	{
		ReportingAssignmentCoreDataSet reportingAssignmentCoreDataSet = (ReportingAssignmentCoreDataSet)base.Clone();
		reportingAssignmentCoreDataSet.InitVars();
		reportingAssignmentCoreDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingAssignmentCoreDataSet;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["AssignmentData"] != null)
			{
				base.Tables.Add(new AssignmentDataDataTable(dataSet.Tables["AssignmentData"]));
			}
			base.DataSetName = dataSet.DataSetName;
			base.Prefix = dataSet.Prefix;
			base.Namespace = dataSet.Namespace;
			base.Locale = dataSet.Locale;
			base.CaseSensitive = dataSet.CaseSensitive;
			base.EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tableAssignmentData = (AssignmentDataDataTable)base.Tables["AssignmentData"];
		if (initTable && tableAssignmentData != null)
		{
			tableAssignmentData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingAssignmentCoreDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingAssignmentCoreDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableAssignmentData = new AssignmentDataDataTable();
		base.Tables.Add(tableAssignmentData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeAssignmentData()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		ReportingAssignmentCoreDataSet reportingAssignmentCoreDataSet = new ReportingAssignmentCoreDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingAssignmentCoreDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingAssignmentCoreDataSet.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				XmlSchema xmlSchema = null;
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while (memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte())
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}
