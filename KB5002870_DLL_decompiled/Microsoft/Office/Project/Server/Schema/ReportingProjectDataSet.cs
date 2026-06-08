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
[XmlRoot("ReportingProjectDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
public class ReportingProjectDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProjectDataRowChangeEventHandler(object sender, ProjectDataRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProjectDataDataTable : DataTable, IEnumerable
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

		private DataColumn columnResourcePlanUtilizationType;

		private DataColumn columnResourcePlanUtilizationDate;

		private DataColumn columnEnterpriseProjectTypeUID;

		private DataColumn columnProjectCreatedRevisionCounter;

		private DataColumn columnProjectModifiedRevisionCounter;

		private DataColumn columnProjectCreatedDate;

		private DataColumn columnProjectModifiedDate;

		private DataColumn columnProjectCalendarDuration;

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
		public DataColumn ResourcePlanUtilizationTypeColumn => columnResourcePlanUtilizationType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ResourcePlanUtilizationDateColumn => columnResourcePlanUtilizationDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EnterpriseProjectTypeUIDColumn => columnEnterpriseProjectTypeUID;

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
		public DataColumn ProjectCalendarDurationColumn => columnProjectCalendarDuration;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ProjectLastPublishedDateColumn => columnProjectLastPublishedDate;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => base.Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDataRow this[int index] => (ProjectDataRow)base.Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectDataRowChangeEventHandler ProjectDataRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectDataRowChangeEventHandler ProjectDataRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectDataRowChangeEventHandler ProjectDataRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public event ProjectDataRowChangeEventHandler ProjectDataRowDeleted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDataDataTable()
		{
			base.TableName = "ProjectData";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectDataDataTable(DataTable table)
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
		protected ProjectDataDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddProjectDataRow(ProjectDataRow row)
		{
			base.Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDataRow AddProjectDataRow(Guid ProjectUID, string ProjectName, string ProjectIdentifier, string ProjectAuthorName, Guid ProjectOwnerResourceUID, string ProjectManagerName, int ProjectType, DateTime ProjectStartDate, DateTime ProjectFinishDate, DateTime ProjectStatusDate, string ProjectWorkspaceInternalHRef, bool ProjectWbsIsStale, bool ProjectEarnedValueIsStale, bool ProjectRollupsAreStale, bool ProjectHierarchyNotSynchronized, bool ProjectCalculationsAreStale, bool ProjectGhostTaskAreStale, string ProjectCurrency, string ProjectCategoryName, string ProjectCompanyName, string ProjectKeywords, string ProjectSubject, string ProjectTitle, string ProjectDescription, bool ProjectVisibilityMode, short ResourcePlanUtilizationType, DateTime ResourcePlanUtilizationDate, Guid EnterpriseProjectTypeUID, int ProjectCreatedRevisionCounter, int ProjectModifiedRevisionCounter, DateTime ProjectCreatedDate, DateTime ProjectModifiedDate, int ProjectCalendarDuration, DateTime ProjectLastPublishedDate)
		{
			ProjectDataRow projectDataRow = (ProjectDataRow)NewRow();
			object[] itemArray = new object[34]
			{
				ProjectUID, ProjectName, ProjectIdentifier, ProjectAuthorName, ProjectOwnerResourceUID, ProjectManagerName, ProjectType, ProjectStartDate, ProjectFinishDate, ProjectStatusDate,
				ProjectWorkspaceInternalHRef, ProjectWbsIsStale, ProjectEarnedValueIsStale, ProjectRollupsAreStale, ProjectHierarchyNotSynchronized, ProjectCalculationsAreStale, ProjectGhostTaskAreStale, ProjectCurrency, ProjectCategoryName, ProjectCompanyName,
				ProjectKeywords, ProjectSubject, ProjectTitle, ProjectDescription, ProjectVisibilityMode, ResourcePlanUtilizationType, ResourcePlanUtilizationDate, EnterpriseProjectTypeUID, ProjectCreatedRevisionCounter, ProjectModifiedRevisionCounter,
				ProjectCreatedDate, ProjectModifiedDate, ProjectCalendarDuration, ProjectLastPublishedDate
			};
			projectDataRow.ItemArray = itemArray;
			base.Rows.Add(projectDataRow);
			return projectDataRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDataRow FindByProjectUID(Guid ProjectUID)
		{
			return (ProjectDataRow)base.Rows.Find(new object[1] { ProjectUID });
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
			ProjectDataDataTable projectDataDataTable = (ProjectDataDataTable)base.Clone();
			projectDataDataTable.InitVars();
			return projectDataDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new ProjectDataDataTable();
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
			columnResourcePlanUtilizationType = base.Columns["ResourcePlanUtilizationType"];
			columnResourcePlanUtilizationDate = base.Columns["ResourcePlanUtilizationDate"];
			columnEnterpriseProjectTypeUID = base.Columns["EnterpriseProjectTypeUID"];
			columnProjectCreatedRevisionCounter = base.Columns["ProjectCreatedRevisionCounter"];
			columnProjectModifiedRevisionCounter = base.Columns["ProjectModifiedRevisionCounter"];
			columnProjectCreatedDate = base.Columns["ProjectCreatedDate"];
			columnProjectModifiedDate = base.Columns["ProjectModifiedDate"];
			columnProjectCalendarDuration = base.Columns["ProjectCalendarDuration"];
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
			columnResourcePlanUtilizationType = new DataColumn("ResourcePlanUtilizationType", typeof(short), null, MappingType.Element);
			base.Columns.Add(columnResourcePlanUtilizationType);
			columnResourcePlanUtilizationDate = new DataColumn("ResourcePlanUtilizationDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnResourcePlanUtilizationDate);
			columnEnterpriseProjectTypeUID = new DataColumn("EnterpriseProjectTypeUID", typeof(Guid), null, MappingType.Element);
			base.Columns.Add(columnEnterpriseProjectTypeUID);
			columnProjectCreatedRevisionCounter = new DataColumn("ProjectCreatedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnProjectCreatedRevisionCounter);
			columnProjectModifiedRevisionCounter = new DataColumn("ProjectModifiedRevisionCounter", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnProjectModifiedRevisionCounter);
			columnProjectCreatedDate = new DataColumn("ProjectCreatedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectCreatedDate);
			columnProjectModifiedDate = new DataColumn("ProjectModifiedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectModifiedDate);
			columnProjectCalendarDuration = new DataColumn("ProjectCalendarDuration", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnProjectCalendarDuration);
			columnProjectLastPublishedDate = new DataColumn("ProjectLastPublishedDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnProjectLastPublishedDate);
			base.Constraints.Add(new UniqueConstraint("ReportingProjectDataSetKey1", new DataColumn[1] { columnProjectUID }, isPrimaryKey: true));
			columnProjectUID.AllowDBNull = false;
			columnProjectUID.Unique = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDataRow NewProjectDataRow()
		{
			return (ProjectDataRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProjectDataRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProjectDataRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (this.ProjectDataRowChanged != null)
			{
				this.ProjectDataRowChanged(this, new ProjectDataRowChangeEvent((ProjectDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (this.ProjectDataRowChanging != null)
			{
				this.ProjectDataRowChanging(this, new ProjectDataRowChangeEvent((ProjectDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (this.ProjectDataRowDeleted != null)
			{
				this.ProjectDataRowDeleted(this, new ProjectDataRowChangeEvent((ProjectDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (this.ProjectDataRowDeleting != null)
			{
				this.ProjectDataRowDeleting(this, new ProjectDataRowChangeEvent((ProjectDataRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProjectDataRow(ProjectDataRow row)
		{
			base.Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			ReportingProjectDataSet reportingProjectDataSet = new ReportingProjectDataSet();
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
			xmlSchemaAttribute.FixedValue = reportingProjectDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProjectDataDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = reportingProjectDataSet.GetSchemaSerializable();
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

	public class ProjectDataRow : DataRow
	{
		private ProjectDataDataTable tableProjectData;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid ProjectUID
		{
			get
			{
				return (Guid)base[tableProjectData.ProjectUIDColumn];
			}
			set
			{
				base[tableProjectData.ProjectUIDColumn] = value;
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
					return (string)base[tableProjectData.ProjectNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectName' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectNameColumn] = value;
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
					return (string)base[tableProjectData.ProjectIdentifierColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectIdentifier' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectIdentifierColumn] = value;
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
					return (string)base[tableProjectData.ProjectAuthorNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectAuthorName' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectAuthorNameColumn] = value;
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
					return (Guid)base[tableProjectData.ProjectOwnerResourceUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectOwnerResourceUID' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectOwnerResourceUIDColumn] = value;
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
					return (string)base[tableProjectData.ProjectManagerNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectManagerName' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectManagerNameColumn] = value;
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
					return (int)base[tableProjectData.ProjectTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectType' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectTypeColumn] = value;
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
					return (DateTime)base[tableProjectData.ProjectStartDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectStartDate' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectStartDateColumn] = value;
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
					return (DateTime)base[tableProjectData.ProjectFinishDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectFinishDate' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectFinishDateColumn] = value;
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
					return (DateTime)base[tableProjectData.ProjectStatusDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectStatusDate' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectStatusDateColumn] = value;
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
					return (string)base[tableProjectData.ProjectWorkspaceInternalHRefColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectWorkspaceInternalHRef' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectWorkspaceInternalHRefColumn] = value;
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
					return (bool)base[tableProjectData.ProjectWbsIsStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectWbsIsStale' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectWbsIsStaleColumn] = value;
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
					return (bool)base[tableProjectData.ProjectEarnedValueIsStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectEarnedValueIsStale' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectEarnedValueIsStaleColumn] = value;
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
					return (bool)base[tableProjectData.ProjectRollupsAreStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectRollupsAreStale' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectRollupsAreStaleColumn] = value;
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
					return (bool)base[tableProjectData.ProjectHierarchyNotSynchronizedColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectHierarchyNotSynchronized' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectHierarchyNotSynchronizedColumn] = value;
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
					return (bool)base[tableProjectData.ProjectCalculationsAreStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCalculationsAreStale' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectCalculationsAreStaleColumn] = value;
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
					return (bool)base[tableProjectData.ProjectGhostTaskAreStaleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectGhostTaskAreStale' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectGhostTaskAreStaleColumn] = value;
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
					return (string)base[tableProjectData.ProjectCurrencyColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCurrency' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectCurrencyColumn] = value;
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
					return (string)base[tableProjectData.ProjectCategoryNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCategoryName' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectCategoryNameColumn] = value;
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
					return (string)base[tableProjectData.ProjectCompanyNameColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCompanyName' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectCompanyNameColumn] = value;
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
					return (string)base[tableProjectData.ProjectKeywordsColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectKeywords' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectKeywordsColumn] = value;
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
					return (string)base[tableProjectData.ProjectSubjectColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectSubject' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectSubjectColumn] = value;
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
					return (string)base[tableProjectData.ProjectTitleColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectTitle' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectTitleColumn] = value;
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
					return (string)base[tableProjectData.ProjectDescriptionColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectDescription' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectDescriptionColumn] = value;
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
					return (bool)base[tableProjectData.ProjectVisibilityModeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectVisibilityMode' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectVisibilityModeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public short ResourcePlanUtilizationType
		{
			get
			{
				try
				{
					return (short)base[tableProjectData.ResourcePlanUtilizationTypeColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourcePlanUtilizationType' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ResourcePlanUtilizationTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime ResourcePlanUtilizationDate
		{
			get
			{
				try
				{
					return (DateTime)base[tableProjectData.ResourcePlanUtilizationDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ResourcePlanUtilizationDate' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ResourcePlanUtilizationDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Guid EnterpriseProjectTypeUID
		{
			get
			{
				try
				{
					return (Guid)base[tableProjectData.EnterpriseProjectTypeUIDColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'EnterpriseProjectTypeUID' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.EnterpriseProjectTypeUIDColumn] = value;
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
					return (int)base[tableProjectData.ProjectCreatedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCreatedRevisionCounter' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectCreatedRevisionCounterColumn] = value;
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
					return (int)base[tableProjectData.ProjectModifiedRevisionCounterColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectModifiedRevisionCounter' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectModifiedRevisionCounterColumn] = value;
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
					return (DateTime)base[tableProjectData.ProjectCreatedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCreatedDate' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectCreatedDateColumn] = value;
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
					return (DateTime)base[tableProjectData.ProjectModifiedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectModifiedDate' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectModifiedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int ProjectCalendarDuration
		{
			get
			{
				try
				{
					return (int)base[tableProjectData.ProjectCalendarDurationColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectCalendarDuration' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectCalendarDurationColumn] = value;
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
					return (DateTime)base[tableProjectData.ProjectLastPublishedDateColumn];
				}
				catch (InvalidCastException innerException)
				{
					throw new StrongTypingException("The value for column 'ProjectLastPublishedDate' in table 'ProjectData' is DBNull.", innerException);
				}
			}
			set
			{
				base[tableProjectData.ProjectLastPublishedDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProjectDataRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProjectData = (ProjectDataDataTable)base.Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectNameNull()
		{
			return IsNull(tableProjectData.ProjectNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectNameNull()
		{
			base[tableProjectData.ProjectNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectIdentifierNull()
		{
			return IsNull(tableProjectData.ProjectIdentifierColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectIdentifierNull()
		{
			base[tableProjectData.ProjectIdentifierColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectAuthorNameNull()
		{
			return IsNull(tableProjectData.ProjectAuthorNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectAuthorNameNull()
		{
			base[tableProjectData.ProjectAuthorNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectOwnerResourceUIDNull()
		{
			return IsNull(tableProjectData.ProjectOwnerResourceUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectOwnerResourceUIDNull()
		{
			base[tableProjectData.ProjectOwnerResourceUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectManagerNameNull()
		{
			return IsNull(tableProjectData.ProjectManagerNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectManagerNameNull()
		{
			base[tableProjectData.ProjectManagerNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectTypeNull()
		{
			return IsNull(tableProjectData.ProjectTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectTypeNull()
		{
			base[tableProjectData.ProjectTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectStartDateNull()
		{
			return IsNull(tableProjectData.ProjectStartDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectStartDateNull()
		{
			base[tableProjectData.ProjectStartDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectFinishDateNull()
		{
			return IsNull(tableProjectData.ProjectFinishDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectFinishDateNull()
		{
			base[tableProjectData.ProjectFinishDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectStatusDateNull()
		{
			return IsNull(tableProjectData.ProjectStatusDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectStatusDateNull()
		{
			base[tableProjectData.ProjectStatusDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectWorkspaceInternalHRefNull()
		{
			return IsNull(tableProjectData.ProjectWorkspaceInternalHRefColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectWorkspaceInternalHRefNull()
		{
			base[tableProjectData.ProjectWorkspaceInternalHRefColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectWbsIsStaleNull()
		{
			return IsNull(tableProjectData.ProjectWbsIsStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectWbsIsStaleNull()
		{
			base[tableProjectData.ProjectWbsIsStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectEarnedValueIsStaleNull()
		{
			return IsNull(tableProjectData.ProjectEarnedValueIsStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectEarnedValueIsStaleNull()
		{
			base[tableProjectData.ProjectEarnedValueIsStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectRollupsAreStaleNull()
		{
			return IsNull(tableProjectData.ProjectRollupsAreStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectRollupsAreStaleNull()
		{
			base[tableProjectData.ProjectRollupsAreStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectHierarchyNotSynchronizedNull()
		{
			return IsNull(tableProjectData.ProjectHierarchyNotSynchronizedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectHierarchyNotSynchronizedNull()
		{
			base[tableProjectData.ProjectHierarchyNotSynchronizedColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCalculationsAreStaleNull()
		{
			return IsNull(tableProjectData.ProjectCalculationsAreStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCalculationsAreStaleNull()
		{
			base[tableProjectData.ProjectCalculationsAreStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectGhostTaskAreStaleNull()
		{
			return IsNull(tableProjectData.ProjectGhostTaskAreStaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectGhostTaskAreStaleNull()
		{
			base[tableProjectData.ProjectGhostTaskAreStaleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCurrencyNull()
		{
			return IsNull(tableProjectData.ProjectCurrencyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCurrencyNull()
		{
			base[tableProjectData.ProjectCurrencyColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCategoryNameNull()
		{
			return IsNull(tableProjectData.ProjectCategoryNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCategoryNameNull()
		{
			base[tableProjectData.ProjectCategoryNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCompanyNameNull()
		{
			return IsNull(tableProjectData.ProjectCompanyNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCompanyNameNull()
		{
			base[tableProjectData.ProjectCompanyNameColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectKeywordsNull()
		{
			return IsNull(tableProjectData.ProjectKeywordsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectKeywordsNull()
		{
			base[tableProjectData.ProjectKeywordsColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectSubjectNull()
		{
			return IsNull(tableProjectData.ProjectSubjectColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectSubjectNull()
		{
			base[tableProjectData.ProjectSubjectColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectTitleNull()
		{
			return IsNull(tableProjectData.ProjectTitleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectTitleNull()
		{
			base[tableProjectData.ProjectTitleColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectDescriptionNull()
		{
			return IsNull(tableProjectData.ProjectDescriptionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectDescriptionNull()
		{
			base[tableProjectData.ProjectDescriptionColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectVisibilityModeNull()
		{
			return IsNull(tableProjectData.ProjectVisibilityModeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectVisibilityModeNull()
		{
			base[tableProjectData.ProjectVisibilityModeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourcePlanUtilizationTypeNull()
		{
			return IsNull(tableProjectData.ResourcePlanUtilizationTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourcePlanUtilizationTypeNull()
		{
			base[tableProjectData.ResourcePlanUtilizationTypeColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsResourcePlanUtilizationDateNull()
		{
			return IsNull(tableProjectData.ResourcePlanUtilizationDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetResourcePlanUtilizationDateNull()
		{
			base[tableProjectData.ResourcePlanUtilizationDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEnterpriseProjectTypeUIDNull()
		{
			return IsNull(tableProjectData.EnterpriseProjectTypeUIDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEnterpriseProjectTypeUIDNull()
		{
			base[tableProjectData.EnterpriseProjectTypeUIDColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCreatedRevisionCounterNull()
		{
			return IsNull(tableProjectData.ProjectCreatedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCreatedRevisionCounterNull()
		{
			base[tableProjectData.ProjectCreatedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectModifiedRevisionCounterNull()
		{
			return IsNull(tableProjectData.ProjectModifiedRevisionCounterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectModifiedRevisionCounterNull()
		{
			base[tableProjectData.ProjectModifiedRevisionCounterColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCreatedDateNull()
		{
			return IsNull(tableProjectData.ProjectCreatedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCreatedDateNull()
		{
			base[tableProjectData.ProjectCreatedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectModifiedDateNull()
		{
			return IsNull(tableProjectData.ProjectModifiedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectModifiedDateNull()
		{
			base[tableProjectData.ProjectModifiedDateColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectCalendarDurationNull()
		{
			return IsNull(tableProjectData.ProjectCalendarDurationColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectCalendarDurationNull()
		{
			base[tableProjectData.ProjectCalendarDurationColumn] = Convert.DBNull;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProjectLastPublishedDateNull()
		{
			return IsNull(tableProjectData.ProjectLastPublishedDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProjectLastPublishedDateNull()
		{
			base[tableProjectData.ProjectLastPublishedDateColumn] = Convert.DBNull;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProjectDataRowChangeEvent : EventArgs
	{
		private ProjectDataRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDataRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProjectDataRowChangeEvent(ProjectDataRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private ProjectDataDataTable tableProjectData;

	private SchemaSerializationMode _schemaSerializationMode = SchemaSerializationMode.IncludeSchema;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ProjectDataDataTable ProjectData => tableProjectData;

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
		TypedDataSetUtilities.AllowNullsInNonTypedColumns(ProjectData, "ResourcePlanUtilizationDate", "ResourcePlanUtilizationType", "ProjectManagerName", "ProjectCompanyName", "ProjectWbsIsStale", "ProjectCategoryName", "ProjectStatusDate", "ProjectIdentifier", "ProjectDescription", "ProjectCalculationsAreStale", "ProjectCurrency", "ProjectGhostTaskAreStale", "ProjectTitle", "ProjectCreatedRevisionCounter", "ProjectHierarchyNotSynchronized", "ProjectEarnedValueIsStale", "ProjectLastPublishedDate", "EnterpriseProjectTypeUID", "ProjectUID", "ProjectOwnerResourceUID", "ProjectVisibilityMode", "ProjectStartDate", "ProjectWorkspaceInternalHRef", "ProjectName", "ProjectType", "ProjectRollupsAreStale", "ProjectAuthorName", "ProjectFinishDate", "ProjectCalendarDuration", "ProjectSubject", "ProjectModifiedRevisionCounter", "ProjectCreatedDate", "ProjectKeywords", "ProjectModifiedDate");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public ReportingProjectDataSet()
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
	protected ReportingProjectDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["ProjectData"] != null)
			{
				base.Tables.Add(new ProjectDataDataTable(dataSet.Tables["ProjectData"]));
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
		ReportingProjectDataSet reportingProjectDataSet = (ReportingProjectDataSet)base.Clone();
		reportingProjectDataSet.InitVars();
		reportingProjectDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return reportingProjectDataSet;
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
			if (dataSet.Tables["ProjectData"] != null)
			{
				base.Tables.Add(new ProjectDataDataTable(dataSet.Tables["ProjectData"]));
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
		tableProjectData = (ProjectDataDataTable)base.Tables["ProjectData"];
		if (initTable && tableProjectData != null)
		{
			tableProjectData.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		base.DataSetName = "ReportingProjectDataSet";
		base.Prefix = "";
		base.Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ReportingProjectDataSet/";
		base.EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableProjectData = new ProjectDataDataTable();
		base.Tables.Add(tableProjectData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProjectData()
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
		ReportingProjectDataSet reportingProjectDataSet = new ReportingProjectDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = reportingProjectDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = reportingProjectDataSet.GetSchemaSerializable();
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
