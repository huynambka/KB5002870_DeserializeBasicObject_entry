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
[XmlRoot("ReportingProjectCommitDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingProjectCommitDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void CommittedDecisionsDataRowChangeEventHandler(object sender, CommittedDecisionsDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class CommittedDecisionsDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnProjectUID;

		private DataColumn columnOptimizerSolutionUID;

		private DataColumn columnOptimizerSolutionName;

		private DataColumn columnPlannerSolutionUID;

		private DataColumn columnPlannerSolutionName;

		private DataColumn columnOptimizerDecisionID;

		private DataColumn columnPlannerDecisionID;

		private DataColumn columnPlannerStartDate;

		private DataColumn columnPlannerEndDate;

		private DataColumn columnPlannerCommitDate;

		private DataColumn columnOptimizerCommitDate;

		private DataColumn columnOptimizerDecisionAliasLookupTableUID;

		private DataColumn columnOptimizerDecisionAliasMemberUID;

		private DataColumn columnPlannerDecisionAliasLookupTableUID;

		private DataColumn columnPlannerDecisionAliasMemberUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OptimizerSolutionUIDColumn => columnOptimizerSolutionUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OptimizerSolutionNameColumn => columnOptimizerSolutionName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannerSolutionUIDColumn => columnPlannerSolutionUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannerSolutionNameColumn => columnPlannerSolutionName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OptimizerDecisionIDColumn => columnOptimizerDecisionID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannerDecisionIDColumn => columnPlannerDecisionID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannerStartDateColumn => columnPlannerStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannerEndDateColumn => columnPlannerEndDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannerCommitDateColumn => columnPlannerCommitDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OptimizerCommitDateColumn => columnOptimizerCommitDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OptimizerDecisionAliasLookupTableUIDColumn => columnOptimizerDecisionAliasLookupTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OptimizerDecisionAliasMemberUIDColumn => columnOptimizerDecisionAliasMemberUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannerDecisionAliasLookupTableUIDColumn => columnPlannerDecisionAliasLookupTableUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PlannerDecisionAliasMemberUIDColumn => columnPlannerDecisionAliasMemberUID;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CommittedDecisionsDataRow this[int index] => (CommittedDecisionsDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CommittedDecisionsDataRowChangeEventHandler CommittedDecisionsDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CommittedDecisionsDataRowChangeEventHandler CommittedDecisionsDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CommittedDecisionsDataRowChangeEventHandler CommittedDecisionsDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event CommittedDecisionsDataRowChangeEventHandler CommittedDecisionsDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CommittedDecisionsDataDataTable()
		{
			base.TableName = "CommittedDecisionsData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CommittedDecisionsDataDataTable(DataTable table)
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
		protected CommittedDecisionsDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddCommittedDecisionsDataRow(CommittedDecisionsDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CommittedDecisionsDataRow AddCommittedDecisionsDataRow(Guid ProjectUID, Guid OptimizerSolutionUID, string OptimizerSolutionName, Guid PlannerSolutionUID, string PlannerSolutionName, int OptimizerDecisionID, int PlannerDecisionID, DateTime PlannerStartDate, DateTime PlannerEndDate, DateTime PlannerCommitDate, DateTime OptimizerCommitDate, Guid OptimizerDecisionAliasLookupTableUID, Guid OptimizerDecisionAliasMemberUID, Guid PlannerDecisionAliasLookupTableUID, Guid PlannerDecisionAliasMemberUID)
		{
			CommittedDecisionsDataRow committedDecisionsDataRow = (CommittedDecisionsDataRow)NewRow();
			object[] itemArray = new object[15]
			{
				ProjectUID, OptimizerSolutionUID, OptimizerSolutionName, PlannerSolutionUID, PlannerSolutionName, OptimizerDecisionID, PlannerDecisionID, PlannerStartDate, PlannerEndDate, PlannerCommitDate,
				OptimizerCommitDate, OptimizerDecisionAliasLookupTableUID, OptimizerDecisionAliasMemberUID, PlannerDecisionAliasLookupTableUID, PlannerDecisionAliasMemberUID
			};
			committedDecisionsDataRow.ItemArray = itemArray;
			base.Rows.Add(committedDecisionsDataRow);
			return committedDecisionsDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CommittedDecisionsDataRow FindByProjectUID(Guid ProjectUID)
		{
			return (CommittedDecisionsDataRow)base.Rows.Find(new object[1] { ProjectUID });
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
			CommittedDecisionsDataDataTable committedDecisionsDataDataTable = (CommittedDecisionsDataDataTable)base.Clone();
			committedDecisionsDataDataTable.InitVars();
			return committedDecisionsDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new CommittedDecisionsDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnProjectUID = base.Columns["ProjectUID"];
			columnOptimizerSolutionUID = base.Columns["OptimizerSolutionUID"];
			columnOptimizerSolutionName = base.Columns["OptimizerSolutionName"];
			columnPlannerSolutionUID = base.Columns["PlannerSolutionUID"];
			columnPlannerSolutionName = base.Columns["PlannerSolutionName"];
			columnOptimizerDecisionID = base.Columns["OptimizerDecisionID"];
			columnPlannerDecisionID = base.Columns["PlannerDecisionID"];
			columnPlannerStartDate = base.Columns["PlannerStartDate"];
			columnPlannerEndDate = base.Columns["PlannerEndDate"];
			columnPlannerCommitDate = base.Columns["PlannerCommitDate"];
			columnOptimizerCommitDate = base.Columns["OptimizerCommitDate"];
			columnOptimizerDecisionAliasLookupTableUID = base.Columns["OptimizerDecisionAliasLookupTableUID"];
			columnOptimizerDecisionAliasMemberUID = base.Columns["OptimizerDecisionAliasMemberUID"];
			columnPlannerDecisionAliasLookupTableUID = base.Columns["PlannerDecisionAliasLookupTableUID"];
			columnPlannerDecisionAliasMemberUID = base.Columns["PlannerDecisionAliasMemberUID"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnOptimizerSolutionUID = new DataColumn("OptimizerSolutionUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnOptimizerSolutionUID);
			columnOptimizerSolutionName = new DataColumn("OptimizerSolutionName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnOptimizerSolutionName);
			columnPlannerSolutionUID = new DataColumn("PlannerSolutionUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPlannerSolutionUID);
			columnPlannerSolutionName = new DataColumn("PlannerSolutionName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPlannerSolutionName);
			columnOptimizerDecisionID = new DataColumn("OptimizerDecisionID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnOptimizerDecisionID);
			columnPlannerDecisionID = new DataColumn("PlannerDecisionID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnPlannerDecisionID);
			columnPlannerStartDate = new DataColumn("PlannerStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPlannerStartDate);
			columnPlannerEndDate = new DataColumn("PlannerEndDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPlannerEndDate);
			columnPlannerCommitDate = new DataColumn("PlannerCommitDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnPlannerCommitDate);
			columnOptimizerCommitDate = new DataColumn("OptimizerCommitDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnOptimizerCommitDate);
			columnOptimizerDecisionAliasLookupTableUID = new DataColumn("OptimizerDecisionAliasLookupTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnOptimizerDecisionAliasLookupTableUID);
			columnOptimizerDecisionAliasMemberUID = new DataColumn("OptimizerDecisionAliasMemberUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnOptimizerDecisionAliasMemberUID);
			columnPlannerDecisionAliasLookupTableUID = new DataColumn("PlannerDecisionAliasLookupTableUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPlannerDecisionAliasLookupTableUID);
			columnPlannerDecisionAliasMemberUID = new DataColumn("PlannerDecisionAliasMemberUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnPlannerDecisionAliasMemberUID);
			base.Constraints.Add(new UniqueConstraint("ReportingProjectCommitDataSetKey1", new DataColumn[1] { columnProjectUID }, isPrimaryKey: true));
			columnProjectUID.AllowDBNull = false;
			columnProjectUID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CommittedDecisionsDataRow NewCommittedDecisionsDataRow()
		{
			return (CommittedDecisionsDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new CommittedDecisionsDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(CommittedDecisionsDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.CommittedDecisionsDataRowChanged != null)
			{
				this.CommittedDecisionsDataRowChanged(this, new CommittedDecisionsDataRowChangeEvent((CommittedDecisionsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.CommittedDecisionsDataRowChanging != null)
			{
				this.CommittedDecisionsDataRowChanging(this, new CommittedDecisionsDataRowChangeEvent((CommittedDecisionsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.CommittedDecisionsDataRowDeleted != null)
			{
				this.CommittedDecisionsDataRowDeleted(this, new CommittedDecisionsDataRowChangeEvent((CommittedDecisionsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.CommittedDecisionsDataRowDeleting != null)
			{
				this.CommittedDecisionsDataRowDeleting(this, new CommittedDecisionsDataRowChangeEvent((CommittedDecisionsDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveCommittedDecisionsDataRow(CommittedDecisionsDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingProjectCommitDataSet reportingProjectCommitDataSet = new ReportingProjectCommitDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingProjectCommitDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "CommittedDecisionsDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingProjectCommitDataSet.GetSchemaSerializable();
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

	public class CommittedDecisionsDataRow : DataRow
	{
		private CommittedDecisionsDataDataTable tableCommittedDecisionsData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				return (Guid)base[tableCommittedDecisionsData.ProjectUIDColumn];
			}
			set
			{
				base[tableCommittedDecisionsData.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid OptimizerSolutionUID
		{
			get
			{
				try
				{
					return (Guid)base[tableCommittedDecisionsData.OptimizerSolutionUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OptimizerSolutionUID' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.OptimizerSolutionUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string OptimizerSolutionName
		{
			get
			{
				try
				{
					return (string)base[tableCommittedDecisionsData.OptimizerSolutionNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OptimizerSolutionName' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.OptimizerSolutionNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PlannerSolutionUID
		{
			get
			{
				try
				{
					return (Guid)base[tableCommittedDecisionsData.PlannerSolutionUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannerSolutionUID' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.PlannerSolutionUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PlannerSolutionName
		{
			get
			{
				try
				{
					return (string)base[tableCommittedDecisionsData.PlannerSolutionNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannerSolutionName' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.PlannerSolutionNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int OptimizerDecisionID
		{
			get
			{
				try
				{
					return (int)base[tableCommittedDecisionsData.OptimizerDecisionIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OptimizerDecisionID' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.OptimizerDecisionIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int PlannerDecisionID
		{
			get
			{
				try
				{
					return (int)base[tableCommittedDecisionsData.PlannerDecisionIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannerDecisionID' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.PlannerDecisionIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PlannerStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableCommittedDecisionsData.PlannerStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannerStartDate' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.PlannerStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PlannerEndDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableCommittedDecisionsData.PlannerEndDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannerEndDate' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.PlannerEndDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime PlannerCommitDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableCommittedDecisionsData.PlannerCommitDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannerCommitDate' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.PlannerCommitDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime OptimizerCommitDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableCommittedDecisionsData.OptimizerCommitDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OptimizerCommitDate' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.OptimizerCommitDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid OptimizerDecisionAliasLookupTableUID
		{
			get
			{
				try
				{
					return (Guid)base[tableCommittedDecisionsData.OptimizerDecisionAliasLookupTableUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OptimizerDecisionAliasLookupTableUID' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.OptimizerDecisionAliasLookupTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid OptimizerDecisionAliasMemberUID
		{
			get
			{
				try
				{
					return (Guid)base[tableCommittedDecisionsData.OptimizerDecisionAliasMemberUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'OptimizerDecisionAliasMemberUID' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.OptimizerDecisionAliasMemberUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PlannerDecisionAliasLookupTableUID
		{
			get
			{
				try
				{
					return (Guid)base[tableCommittedDecisionsData.PlannerDecisionAliasLookupTableUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannerDecisionAliasLookupTableUID' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.PlannerDecisionAliasLookupTableUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid PlannerDecisionAliasMemberUID
		{
			get
			{
				try
				{
					return (Guid)base[tableCommittedDecisionsData.PlannerDecisionAliasMemberUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'PlannerDecisionAliasMemberUID' in table 'CommittedDecisionsData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableCommittedDecisionsData.PlannerDecisionAliasMemberUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal CommittedDecisionsDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableCommittedDecisionsData = (CommittedDecisionsDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOptimizerSolutionUIDNull()
		{
			return IsNull(tableCommittedDecisionsData.OptimizerSolutionUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOptimizerSolutionUIDNull()
		{
			base[tableCommittedDecisionsData.OptimizerSolutionUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOptimizerSolutionNameNull()
		{
			return IsNull(tableCommittedDecisionsData.OptimizerSolutionNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOptimizerSolutionNameNull()
		{
			base[tableCommittedDecisionsData.OptimizerSolutionNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannerSolutionUIDNull()
		{
			return IsNull(tableCommittedDecisionsData.PlannerSolutionUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannerSolutionUIDNull()
		{
			base[tableCommittedDecisionsData.PlannerSolutionUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannerSolutionNameNull()
		{
			return IsNull(tableCommittedDecisionsData.PlannerSolutionNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannerSolutionNameNull()
		{
			base[tableCommittedDecisionsData.PlannerSolutionNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOptimizerDecisionIDNull()
		{
			return IsNull(tableCommittedDecisionsData.OptimizerDecisionIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOptimizerDecisionIDNull()
		{
			base[tableCommittedDecisionsData.OptimizerDecisionIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannerDecisionIDNull()
		{
			return IsNull(tableCommittedDecisionsData.PlannerDecisionIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannerDecisionIDNull()
		{
			base[tableCommittedDecisionsData.PlannerDecisionIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannerStartDateNull()
		{
			return IsNull(tableCommittedDecisionsData.PlannerStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannerStartDateNull()
		{
			base[tableCommittedDecisionsData.PlannerStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannerEndDateNull()
		{
			return IsNull(tableCommittedDecisionsData.PlannerEndDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannerEndDateNull()
		{
			base[tableCommittedDecisionsData.PlannerEndDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannerCommitDateNull()
		{
			return IsNull(tableCommittedDecisionsData.PlannerCommitDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannerCommitDateNull()
		{
			base[tableCommittedDecisionsData.PlannerCommitDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOptimizerCommitDateNull()
		{
			return IsNull(tableCommittedDecisionsData.OptimizerCommitDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOptimizerCommitDateNull()
		{
			base[tableCommittedDecisionsData.OptimizerCommitDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOptimizerDecisionAliasLookupTableUIDNull()
		{
			return IsNull(tableCommittedDecisionsData.OptimizerDecisionAliasLookupTableUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOptimizerDecisionAliasLookupTableUIDNull()
		{
			base[tableCommittedDecisionsData.OptimizerDecisionAliasLookupTableUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOptimizerDecisionAliasMemberUIDNull()
		{
			return IsNull(tableCommittedDecisionsData.OptimizerDecisionAliasMemberUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOptimizerDecisionAliasMemberUIDNull()
		{
			base[tableCommittedDecisionsData.OptimizerDecisionAliasMemberUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannerDecisionAliasLookupTableUIDNull()
		{
			return IsNull(tableCommittedDecisionsData.PlannerDecisionAliasLookupTableUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannerDecisionAliasLookupTableUIDNull()
		{
			base[tableCommittedDecisionsData.PlannerDecisionAliasLookupTableUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPlannerDecisionAliasMemberUIDNull()
		{
			return IsNull(tableCommittedDecisionsData.PlannerDecisionAliasMemberUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPlannerDecisionAliasMemberUIDNull()
		{
			base[tableCommittedDecisionsData.PlannerDecisionAliasMemberUIDColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class CommittedDecisionsDataRowChangeEvent : EventArgs
	{
		private CommittedDecisionsDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CommittedDecisionsDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public CommittedDecisionsDataRowChangeEvent(CommittedDecisionsDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private CommittedDecisionsDataDataTable tableCommittedDecisionsData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public CommittedDecisionsDataDataTable CommittedDecisionsData => tableCommittedDecisionsData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(CommittedDecisionsData, "OptimizerDecisionAliasMemberUID", "PlannerEndDate", "PlannerSolutionUID", "PlannerSolutionName", "OptimizerSolutionUID", "PlannerCommitDate", "OptimizerDecisionID", "OptimizerCommitDate", "OptimizerDecisionAliasLookupTableUID", "OptimizerSolutionName", "PlannerDecisionAliasMemberUID", "ProjectUID", "PlannerDecisionAliasLookupTableUID", "PlannerDecisionID", "PlannerStartDate");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingProjectCommitDataSet()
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
	protected ReportingProjectCommitDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["CommittedDecisionsData"] != null)
			{
				base.Tables.Add(new CommittedDecisionsDataDataTable(dataSet.Tables["CommittedDecisionsData"]));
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
		ReportingProjectCommitDataSet reportingProjectCommitDataSet = (ReportingProjectCommitDataSet)base.Clone();
		reportingProjectCommitDataSet.InitVars();
		reportingProjectCommitDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingProjectCommitDataSet;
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
			if (dataSet.Tables["CommittedDecisionsData"] != null)
			{
				base.Tables.Add(new CommittedDecisionsDataDataTable(dataSet.Tables["CommittedDecisionsData"]));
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
		tableCommittedDecisionsData = (CommittedDecisionsDataDataTable)base.Tables["CommittedDecisionsData"];
		if (initTable && tableCommittedDecisionsData != null)
		{
			tableCommittedDecisionsData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingProjectCommitDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingProjectCommitDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableCommittedDecisionsData = new CommittedDecisionsDataDataTable();
		base.Tables.Add(tableCommittedDecisionsData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeCommittedDecisionsData()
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
		ReportingProjectCommitDataSet reportingProjectCommitDataSet = new ReportingProjectCommitDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingProjectCommitDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingProjectCommitDataSet.GetSchemaSerializable();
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
