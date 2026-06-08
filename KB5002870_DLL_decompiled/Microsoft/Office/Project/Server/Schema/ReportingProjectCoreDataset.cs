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
[XmlRoot("ReportingProjectCoreDataset")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingProjectCoreDataset : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectCoreDataRowChangeEventHandler(object sender, ProjectCoreDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectCoreDataDataTable : DataTable, IEnumerable
	{
		private DataColumn columnProjectUID;

		private DataColumn columnProjectName;

		private DataColumn columnProjectIdentifier;

		private DataColumn columnProjectAuthorName;

		private DataColumn columnProjectOwnerResourceUID;

		private DataColumn columnProjectManagerName;

		private DataColumn columnProjectType;

		private DataColumn columnProjectStartDate;

		private DataColumn columnProjectFinishDate;

		private DataColumn columnProjectStatusDate;

		private DataColumn columnProjectWorkspaceInternalHRef;

		private DataColumn columnProjectWbsIsStale;

		private DataColumn columnProjectEarnedValueIsStale;

		private DataColumn columnProjectRollupsAreStale;

		private DataColumn columnProjectHierarchyNotSynchronized;

		private DataColumn columnProjectCalculationsAreStale;

		private DataColumn columnProjectGhostTaskAreStale;

		private DataColumn columnProjectCurrency;

		private DataColumn columnProjectCategoryName;

		private DataColumn columnProjectCompanyName;

		private DataColumn columnProjectKeywords;

		private DataColumn columnProjectSubject;

		private DataColumn columnProjectTitle;

		private DataColumn columnProjectDescription;

		private DataColumn columnProjectVisibilityMode;

		private DataColumn columnProjectCreatedRevisionCounter;

		private DataColumn columnProjectModifiedRevisionCounter;

		private DataColumn columnProjectCreatedDate;

		private DataColumn columnProjectModifiedDate;

		private DataColumn columnProjectUtilizationType;

		private DataColumn columnProjectUtilizationDate;

		private DataColumn columnProjectLastPublishedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUIDColumn => columnProjectUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectNameColumn => columnProjectName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectIdentifierColumn => columnProjectIdentifier;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectAuthorNameColumn => columnProjectAuthorName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectOwnerResourceUIDColumn => columnProjectOwnerResourceUID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectManagerNameColumn => columnProjectManagerName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectTypeColumn => columnProjectType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectStartDateColumn => columnProjectStartDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectFinishDateColumn => columnProjectFinishDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectStatusDateColumn => columnProjectStatusDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectWorkspaceInternalHRefColumn => columnProjectWorkspaceInternalHRef;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectWbsIsStaleColumn => columnProjectWbsIsStale;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectEarnedValueIsStaleColumn => columnProjectEarnedValueIsStale;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectRollupsAreStaleColumn => columnProjectRollupsAreStale;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectHierarchyNotSynchronizedColumn => columnProjectHierarchyNotSynchronized;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectCalculationsAreStaleColumn => columnProjectCalculationsAreStale;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectGhostTaskAreStaleColumn => columnProjectGhostTaskAreStale;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectCurrencyColumn => columnProjectCurrency;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectCategoryNameColumn => columnProjectCategoryName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectCompanyNameColumn => columnProjectCompanyName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectKeywordsColumn => columnProjectKeywords;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectSubjectColumn => columnProjectSubject;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectTitleColumn => columnProjectTitle;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectDescriptionColumn => columnProjectDescription;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectVisibilityModeColumn => columnProjectVisibilityMode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectCreatedRevisionCounterColumn => columnProjectCreatedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectModifiedRevisionCounterColumn => columnProjectModifiedRevisionCounter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectCreatedDateColumn => columnProjectCreatedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectModifiedDateColumn => columnProjectModifiedDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUtilizationTypeColumn => columnProjectUtilizationType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectUtilizationDateColumn => columnProjectUtilizationDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectLastPublishedDateColumn => columnProjectLastPublishedDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCoreDataRow this[int index] => (ProjectCoreDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectCoreDataRowChangeEventHandler ProjectCoreDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectCoreDataRowChangeEventHandler ProjectCoreDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectCoreDataRowChangeEventHandler ProjectCoreDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectCoreDataRowChangeEventHandler ProjectCoreDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCoreDataDataTable()
		{
			base.TableName = "ProjectCoreData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectCoreDataDataTable(DataTable table)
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
		protected ProjectCoreDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectCoreDataRow(ProjectCoreDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCoreDataRow AddProjectCoreDataRow(Guid ProjectUID, string ProjectName, string ProjectIdentifier, string ProjectAuthorName, Guid ProjectOwnerResourceUID, string ProjectManagerName, int ProjectType, DateTime ProjectStartDate, DateTime ProjectFinishDate, DateTime ProjectStatusDate, string ProjectWorkspaceInternalHRef, bool ProjectWbsIsStale, bool ProjectEarnedValueIsStale, bool ProjectRollupsAreStale, bool ProjectHierarchyNotSynchronized, bool ProjectCalculationsAreStale, bool ProjectGhostTaskAreStale, string ProjectCurrency, string ProjectCategoryName, string ProjectCompanyName, string ProjectKeywords, string ProjectSubject, string ProjectTitle, string ProjectDescription, bool ProjectVisibilityMode, int ProjectCreatedRevisionCounter, int ProjectModifiedRevisionCounter, DateTime ProjectCreatedDate, DateTime ProjectModifiedDate, short ProjectUtilizationType, DateTime ProjectUtilizationDate, DateTime ProjectLastPublishedDate)
		{
			ProjectCoreDataRow projectCoreDataRow = (ProjectCoreDataRow)NewRow();
			object[] itemArray = new object[32]
			{
				ProjectUID, ProjectName, ProjectIdentifier, ProjectAuthorName, ProjectOwnerResourceUID, ProjectManagerName, ProjectType, ProjectStartDate, ProjectFinishDate, ProjectStatusDate,
				ProjectWorkspaceInternalHRef, ProjectWbsIsStale, ProjectEarnedValueIsStale, ProjectRollupsAreStale, ProjectHierarchyNotSynchronized, ProjectCalculationsAreStale, ProjectGhostTaskAreStale, ProjectCurrency, ProjectCategoryName, ProjectCompanyName,
				ProjectKeywords, ProjectSubject, ProjectTitle, ProjectDescription, ProjectVisibilityMode, ProjectCreatedRevisionCounter, ProjectModifiedRevisionCounter, ProjectCreatedDate, ProjectModifiedDate, ProjectUtilizationType,
				ProjectUtilizationDate, ProjectLastPublishedDate
			};
			projectCoreDataRow.ItemArray = itemArray;
			base.Rows.Add(projectCoreDataRow);
			return projectCoreDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCoreDataRow FindByProjectUID(Guid ProjectUID)
		{
			return (ProjectCoreDataRow)base.Rows.Find(new object[1] { ProjectUID });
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
			ProjectCoreDataDataTable projectCoreDataDataTable = (ProjectCoreDataDataTable)base.Clone();
			projectCoreDataDataTable.InitVars();
			return projectCoreDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectCoreDataDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnProjectUID = base.Columns["ProjectUID"];
			columnProjectName = base.Columns["ProjectName"];
			columnProjectIdentifier = base.Columns["ProjectIdentifier"];
			columnProjectAuthorName = base.Columns["ProjectAuthorName"];
			columnProjectOwnerResourceUID = base.Columns["ProjectOwnerResourceUID"];
			columnProjectManagerName = base.Columns["ProjectManagerName"];
			columnProjectType = base.Columns["ProjectType"];
			columnProjectStartDate = base.Columns["ProjectStartDate"];
			columnProjectFinishDate = base.Columns["ProjectFinishDate"];
			columnProjectStatusDate = base.Columns["ProjectStatusDate"];
			columnProjectWorkspaceInternalHRef = base.Columns["ProjectWorkspaceInternalHRef"];
			columnProjectWbsIsStale = base.Columns["ProjectWbsIsStale"];
			columnProjectEarnedValueIsStale = base.Columns["ProjectEarnedValueIsStale"];
			columnProjectRollupsAreStale = base.Columns["ProjectRollupsAreStale"];
			columnProjectHierarchyNotSynchronized = base.Columns["ProjectHierarchyNotSynchronized"];
			columnProjectCalculationsAreStale = base.Columns["ProjectCalculationsAreStale"];
			columnProjectGhostTaskAreStale = base.Columns["ProjectGhostTaskAreStale"];
			columnProjectCurrency = base.Columns["ProjectCurrency"];
			columnProjectCategoryName = base.Columns["ProjectCategoryName"];
			columnProjectCompanyName = base.Columns["ProjectCompanyName"];
			columnProjectKeywords = base.Columns["ProjectKeywords"];
			columnProjectSubject = base.Columns["ProjectSubject"];
			columnProjectTitle = base.Columns["ProjectTitle"];
			columnProjectDescription = base.Columns["ProjectDescription"];
			columnProjectVisibilityMode = base.Columns["ProjectVisibilityMode"];
			columnProjectCreatedRevisionCounter = base.Columns["ProjectCreatedRevisionCounter"];
			columnProjectModifiedRevisionCounter = base.Columns["ProjectModifiedRevisionCounter"];
			columnProjectCreatedDate = base.Columns["ProjectCreatedDate"];
			columnProjectModifiedDate = base.Columns["ProjectModifiedDate"];
			columnProjectUtilizationType = base.Columns["ProjectUtilizationType"];
			columnProjectUtilizationDate = base.Columns["ProjectUtilizationDate"];
			columnProjectLastPublishedDate = base.Columns["ProjectLastPublishedDate"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnProjectUID = new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectUID);
			columnProjectName = new DataColumn("ProjectName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectName);
			columnProjectIdentifier = new DataColumn("ProjectIdentifier", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectIdentifier);
			columnProjectAuthorName = new DataColumn("ProjectAuthorName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectAuthorName);
			columnProjectOwnerResourceUID = new DataColumn("ProjectOwnerResourceUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnProjectOwnerResourceUID);
			columnProjectManagerName = new DataColumn("ProjectManagerName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectManagerName);
			columnProjectType = new DataColumn("ProjectType", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnProjectType);
			columnProjectStartDate = new DataColumn("ProjectStartDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectStartDate);
			columnProjectFinishDate = new DataColumn("ProjectFinishDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectFinishDate);
			columnProjectStatusDate = new DataColumn("ProjectStatusDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectStatusDate);
			columnProjectWorkspaceInternalHRef = new DataColumn("ProjectWorkspaceInternalHRef", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectWorkspaceInternalHRef);
			columnProjectWbsIsStale = new DataColumn("ProjectWbsIsStale", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnProjectWbsIsStale);
			columnProjectEarnedValueIsStale = new DataColumn("ProjectEarnedValueIsStale", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnProjectEarnedValueIsStale);
			columnProjectRollupsAreStale = new DataColumn("ProjectRollupsAreStale", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnProjectRollupsAreStale);
			columnProjectHierarchyNotSynchronized = new DataColumn("ProjectHierarchyNotSynchronized", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnProjectHierarchyNotSynchronized);
			columnProjectCalculationsAreStale = new DataColumn("ProjectCalculationsAreStale", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnProjectCalculationsAreStale);
			columnProjectGhostTaskAreStale = new DataColumn("ProjectGhostTaskAreStale", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnProjectGhostTaskAreStale);
			columnProjectCurrency = new DataColumn("ProjectCurrency", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectCurrency);
			columnProjectCategoryName = new DataColumn("ProjectCategoryName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectCategoryName);
			columnProjectCompanyName = new DataColumn("ProjectCompanyName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectCompanyName);
			columnProjectKeywords = new DataColumn("ProjectKeywords", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectKeywords);
			columnProjectSubject = new DataColumn("ProjectSubject", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectSubject);
			columnProjectTitle = new DataColumn("ProjectTitle", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectTitle);
			columnProjectDescription = new DataColumn("ProjectDescription", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProjectDescription);
			columnProjectVisibilityMode = new DataColumn("ProjectVisibilityMode", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnProjectVisibilityMode);
			columnProjectCreatedRevisionCounter = new DataColumn("ProjectCreatedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnProjectCreatedRevisionCounter);
			columnProjectModifiedRevisionCounter = new DataColumn("ProjectModifiedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnProjectModifiedRevisionCounter);
			columnProjectCreatedDate = new DataColumn("ProjectCreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectCreatedDate);
			columnProjectModifiedDate = new DataColumn("ProjectModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectModifiedDate);
			columnProjectUtilizationType = new DataColumn("ProjectUtilizationType", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnProjectUtilizationType);
			columnProjectUtilizationDate = new DataColumn("ProjectUtilizationDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectUtilizationDate);
			columnProjectLastPublishedDate = new DataColumn("ProjectLastPublishedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectLastPublishedDate);
			base.Constraints.Add(new UniqueConstraint("ReportingProjectCoreDatasetKey1", new DataColumn[1] { columnProjectUID }, isPrimaryKey: true));
			columnProjectUID.AllowDBNull = false;
			columnProjectUID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCoreDataRow NewProjectCoreDataRow()
		{
			return (ProjectCoreDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectCoreDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectCoreDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectCoreDataRowChanged != null)
			{
				this.ProjectCoreDataRowChanged(this, new ProjectCoreDataRowChangeEvent((ProjectCoreDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectCoreDataRowChanging != null)
			{
				this.ProjectCoreDataRowChanging(this, new ProjectCoreDataRowChangeEvent((ProjectCoreDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectCoreDataRowDeleted != null)
			{
				this.ProjectCoreDataRowDeleted(this, new ProjectCoreDataRowChangeEvent((ProjectCoreDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectCoreDataRowDeleting != null)
			{
				this.ProjectCoreDataRowDeleting(this, new ProjectCoreDataRowChangeEvent((ProjectCoreDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectCoreDataRow(ProjectCoreDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingProjectCoreDataset reportingProjectCoreDataset = new ReportingProjectCoreDataset();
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
			xmlSchemaAttribute.FixedValue = reportingProjectCoreDataset.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectCoreDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingProjectCoreDataset.GetSchemaSerializable();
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

	public class ProjectCoreDataRow : DataRow
	{
		private ProjectCoreDataDataTable tableProjectCoreData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				return (Guid)base[tableProjectCoreData.ProjectUIDColumn];
			}
			set
			{
				base[tableProjectCoreData.ProjectUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectName
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectName' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectIdentifier
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectIdentifierColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectIdentifier' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectIdentifierColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectAuthorName
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectAuthorNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectAuthorName' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectAuthorNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectOwnerResourceUID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectCoreData.ProjectOwnerResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectOwnerResourceUID' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectOwnerResourceUIDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectManagerName
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectManagerNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectManagerName' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectManagerNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ProjectType
		{
			get
			{
				try
				{
					return (int)base[tableProjectCoreData.ProjectTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectType' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ProjectStartDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectCoreData.ProjectStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectStartDate' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectStartDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ProjectFinishDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectCoreData.ProjectFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectFinishDate' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectFinishDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ProjectStatusDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectCoreData.ProjectStatusDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectStatusDate' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectStatusDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectWorkspaceInternalHRef
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectWorkspaceInternalHRefColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectWorkspaceInternalHRef' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectWorkspaceInternalHRefColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ProjectWbsIsStale
		{
			get
			{
				try
				{
					return (bool)base[tableProjectCoreData.ProjectWbsIsStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectWbsIsStale' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectWbsIsStaleColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ProjectEarnedValueIsStale
		{
			get
			{
				try
				{
					return (bool)base[tableProjectCoreData.ProjectEarnedValueIsStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectEarnedValueIsStale' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectEarnedValueIsStaleColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ProjectRollupsAreStale
		{
			get
			{
				try
				{
					return (bool)base[tableProjectCoreData.ProjectRollupsAreStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectRollupsAreStale' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectRollupsAreStaleColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ProjectHierarchyNotSynchronized
		{
			get
			{
				try
				{
					return (bool)base[tableProjectCoreData.ProjectHierarchyNotSynchronizedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectHierarchyNotSynchronized' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectHierarchyNotSynchronizedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ProjectCalculationsAreStale
		{
			get
			{
				try
				{
					return (bool)base[tableProjectCoreData.ProjectCalculationsAreStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCalculationsAreStale' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectCalculationsAreStaleColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ProjectGhostTaskAreStale
		{
			get
			{
				try
				{
					return (bool)base[tableProjectCoreData.ProjectGhostTaskAreStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectGhostTaskAreStale' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectGhostTaskAreStaleColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectCurrency
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectCurrencyColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCurrency' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectCurrencyColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectCategoryName
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectCategoryNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCategoryName' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectCategoryNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectCompanyName
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectCompanyNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCompanyName' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectCompanyNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectKeywords
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectKeywordsColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectKeywords' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectKeywordsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectSubject
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectSubjectColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectSubject' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectSubjectColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectTitle
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectTitleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectTitle' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectTitleColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProjectDescription
		{
			get
			{
				try
				{
					return (string)base[tableProjectCoreData.ProjectDescriptionColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectDescription' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectDescriptionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool ProjectVisibilityMode
		{
			get
			{
				try
				{
					return (bool)base[tableProjectCoreData.ProjectVisibilityModeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectVisibilityMode' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectVisibilityModeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ProjectCreatedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableProjectCoreData.ProjectCreatedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCreatedRevisionCounter' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectCreatedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ProjectModifiedRevisionCounter
		{
			get
			{
				try
				{
					return (int)base[tableProjectCoreData.ProjectModifiedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectModifiedRevisionCounter' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectModifiedRevisionCounterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ProjectCreatedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectCoreData.ProjectCreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCreatedDate' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectCreatedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ProjectModifiedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectCoreData.ProjectModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectModifiedDate' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ProjectUtilizationType
		{
			get
			{
				try
				{
					return (short)base[tableProjectCoreData.ProjectUtilizationTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUtilizationType' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectUtilizationTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ProjectUtilizationDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectCoreData.ProjectUtilizationDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectUtilizationDate' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectUtilizationDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ProjectLastPublishedDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectCoreData.ProjectLastPublishedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectLastPublishedDate' in table 'ProjectCoreData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectCoreData.ProjectLastPublishedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectCoreDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectCoreData = (ProjectCoreDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectNameNull()
		{
			return IsNull(tableProjectCoreData.ProjectNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectNameNull()
		{
			base[tableProjectCoreData.ProjectNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectIdentifierNull()
		{
			return IsNull(tableProjectCoreData.ProjectIdentifierColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectIdentifierNull()
		{
			base[tableProjectCoreData.ProjectIdentifierColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectAuthorNameNull()
		{
			return IsNull(tableProjectCoreData.ProjectAuthorNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectAuthorNameNull()
		{
			base[tableProjectCoreData.ProjectAuthorNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectOwnerResourceUIDNull()
		{
			return IsNull(tableProjectCoreData.ProjectOwnerResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectOwnerResourceUIDNull()
		{
			base[tableProjectCoreData.ProjectOwnerResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectManagerNameNull()
		{
			return IsNull(tableProjectCoreData.ProjectManagerNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectManagerNameNull()
		{
			base[tableProjectCoreData.ProjectManagerNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectTypeNull()
		{
			return IsNull(tableProjectCoreData.ProjectTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectTypeNull()
		{
			base[tableProjectCoreData.ProjectTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectStartDateNull()
		{
			return IsNull(tableProjectCoreData.ProjectStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectStartDateNull()
		{
			base[tableProjectCoreData.ProjectStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectFinishDateNull()
		{
			return IsNull(tableProjectCoreData.ProjectFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectFinishDateNull()
		{
			base[tableProjectCoreData.ProjectFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectStatusDateNull()
		{
			return IsNull(tableProjectCoreData.ProjectStatusDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectStatusDateNull()
		{
			base[tableProjectCoreData.ProjectStatusDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectWorkspaceInternalHRefNull()
		{
			return IsNull(tableProjectCoreData.ProjectWorkspaceInternalHRefColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectWorkspaceInternalHRefNull()
		{
			base[tableProjectCoreData.ProjectWorkspaceInternalHRefColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectWbsIsStaleNull()
		{
			return IsNull(tableProjectCoreData.ProjectWbsIsStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectWbsIsStaleNull()
		{
			base[tableProjectCoreData.ProjectWbsIsStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectEarnedValueIsStaleNull()
		{
			return IsNull(tableProjectCoreData.ProjectEarnedValueIsStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectEarnedValueIsStaleNull()
		{
			base[tableProjectCoreData.ProjectEarnedValueIsStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectRollupsAreStaleNull()
		{
			return IsNull(tableProjectCoreData.ProjectRollupsAreStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectRollupsAreStaleNull()
		{
			base[tableProjectCoreData.ProjectRollupsAreStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectHierarchyNotSynchronizedNull()
		{
			return IsNull(tableProjectCoreData.ProjectHierarchyNotSynchronizedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectHierarchyNotSynchronizedNull()
		{
			base[tableProjectCoreData.ProjectHierarchyNotSynchronizedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCalculationsAreStaleNull()
		{
			return IsNull(tableProjectCoreData.ProjectCalculationsAreStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCalculationsAreStaleNull()
		{
			base[tableProjectCoreData.ProjectCalculationsAreStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectGhostTaskAreStaleNull()
		{
			return IsNull(tableProjectCoreData.ProjectGhostTaskAreStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectGhostTaskAreStaleNull()
		{
			base[tableProjectCoreData.ProjectGhostTaskAreStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCurrencyNull()
		{
			return IsNull(tableProjectCoreData.ProjectCurrencyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCurrencyNull()
		{
			base[tableProjectCoreData.ProjectCurrencyColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCategoryNameNull()
		{
			return IsNull(tableProjectCoreData.ProjectCategoryNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCategoryNameNull()
		{
			base[tableProjectCoreData.ProjectCategoryNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCompanyNameNull()
		{
			return IsNull(tableProjectCoreData.ProjectCompanyNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCompanyNameNull()
		{
			base[tableProjectCoreData.ProjectCompanyNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectKeywordsNull()
		{
			return IsNull(tableProjectCoreData.ProjectKeywordsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectKeywordsNull()
		{
			base[tableProjectCoreData.ProjectKeywordsColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectSubjectNull()
		{
			return IsNull(tableProjectCoreData.ProjectSubjectColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectSubjectNull()
		{
			base[tableProjectCoreData.ProjectSubjectColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectTitleNull()
		{
			return IsNull(tableProjectCoreData.ProjectTitleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectTitleNull()
		{
			base[tableProjectCoreData.ProjectTitleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectDescriptionNull()
		{
			return IsNull(tableProjectCoreData.ProjectDescriptionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectDescriptionNull()
		{
			base[tableProjectCoreData.ProjectDescriptionColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectVisibilityModeNull()
		{
			return IsNull(tableProjectCoreData.ProjectVisibilityModeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectVisibilityModeNull()
		{
			base[tableProjectCoreData.ProjectVisibilityModeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCreatedRevisionCounterNull()
		{
			return IsNull(tableProjectCoreData.ProjectCreatedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCreatedRevisionCounterNull()
		{
			base[tableProjectCoreData.ProjectCreatedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectModifiedRevisionCounterNull()
		{
			return IsNull(tableProjectCoreData.ProjectModifiedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectModifiedRevisionCounterNull()
		{
			base[tableProjectCoreData.ProjectModifiedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCreatedDateNull()
		{
			return IsNull(tableProjectCoreData.ProjectCreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCreatedDateNull()
		{
			base[tableProjectCoreData.ProjectCreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectModifiedDateNull()
		{
			return IsNull(tableProjectCoreData.ProjectModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectModifiedDateNull()
		{
			base[tableProjectCoreData.ProjectModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUtilizationTypeNull()
		{
			return IsNull(tableProjectCoreData.ProjectUtilizationTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUtilizationTypeNull()
		{
			base[tableProjectCoreData.ProjectUtilizationTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectUtilizationDateNull()
		{
			return IsNull(tableProjectCoreData.ProjectUtilizationDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectUtilizationDateNull()
		{
			base[tableProjectCoreData.ProjectUtilizationDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectLastPublishedDateNull()
		{
			return IsNull(tableProjectCoreData.ProjectLastPublishedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectLastPublishedDateNull()
		{
			base[tableProjectCoreData.ProjectLastPublishedDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectCoreDataRowChangeEvent : EventArgs
	{
		private ProjectCoreDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCoreDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectCoreDataRowChangeEvent(ProjectCoreDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ProjectCoreDataDataTable tableProjectCoreData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectCoreDataDataTable ProjectCoreData => tableProjectCoreData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectCoreData, "ProjectManagerName", "ProjectCompanyName", "ProjectWbsIsStale", "ProjectUtilizationType", "ProjectCategoryName", "ProjectStatusDate", "ProjectIdentifier", "ProjectDescription", "ProjectCalculationsAreStale", "ProjectCurrency", "ProjectGhostTaskAreStale", "ProjectTitle", "ProjectCreatedRevisionCounter", "ProjectHierarchyNotSynchronized", "ProjectEarnedValueIsStale", "ProjectLastPublishedDate", "ProjectUID", "ProjectUtilizationDate", "ProjectOwnerResourceUID", "ProjectVisibilityMode", "ProjectStartDate", "ProjectWorkspaceInternalHRef", "ProjectName", "ProjectType", "ProjectRollupsAreStale", "ProjectAuthorName", "ProjectFinishDate", "ProjectSubject", "ProjectModifiedRevisionCounter", "ProjectCreatedDate", "ProjectKeywords", "ProjectModifiedDate");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingProjectCoreDataset()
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
	protected ReportingProjectCoreDataset(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ProjectCoreData"] != null)
			{
				base.Tables.Add(new ProjectCoreDataDataTable(dataSet.Tables["ProjectCoreData"]));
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
		ReportingProjectCoreDataset reportingProjectCoreDataset = (ReportingProjectCoreDataset)base.Clone();
		reportingProjectCoreDataset.InitVars();
		reportingProjectCoreDataset.SchemaSerializationMode = SchemaSerializationMode;
		return reportingProjectCoreDataset;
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
			if (dataSet.Tables["ProjectCoreData"] != null)
			{
				base.Tables.Add(new ProjectCoreDataDataTable(dataSet.Tables["ProjectCoreData"]));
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
		tableProjectCoreData = (ProjectCoreDataDataTable)base.Tables["ProjectCoreData"];
		if (initTable && tableProjectCoreData != null)
		{
			tableProjectCoreData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingProjectCoreDataset";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingProjectCoreDataset/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableProjectCoreData = new ProjectCoreDataDataTable();
		base.Tables.Add(tableProjectCoreData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectCoreData()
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
		ReportingProjectCoreDataset reportingProjectCoreDataset = new ReportingProjectCoreDataset();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingProjectCoreDataset.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingProjectCoreDataset.GetSchemaSerializable();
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
