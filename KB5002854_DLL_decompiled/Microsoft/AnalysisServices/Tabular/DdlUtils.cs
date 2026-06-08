using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal static class DdlUtils
{
	internal static IObjectRowsetSchema FormatSchema(ObjectType objectType, DDLRowsetType ddlType, int dbCompatibilityLevel)
	{
		ObjectRowsetSchema objectRowsetSchema = new ObjectRowsetSchema();
		switch (objectType)
		{
		case ObjectType.Model:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("StorageLocation", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("DefaultMode", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("DefaultDataView", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Collation", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("StorageLocation", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("DefaultMode", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("DefaultDataView", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Collation", "xs:string");
				break;
			case DDLRowsetType.Refresh:
				objectRowsetSchema.AddXmlSchemaField("RefreshType", "xs:long");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			case DDLRowsetType.Delete:
				break;
			}
			break;
		case ObjectType.DataSource:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Type", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("ConnectionString", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ImpersonationMode", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Account", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Password", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MaxConnections", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Isolation", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Timeout", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Provider", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.DataSource", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ConnectionString", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ImpersonationMode", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Account", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Password", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MaxConnections", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Isolation", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Timeout", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Provider", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.DataSource", "xs:string");
				break;
			case DDLRowsetType.Bindings:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.DataSource", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ConnectionString", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ImpersonationMode", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Account", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Password", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MaxConnections", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Isolation", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Timeout", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Provider", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.DataSource", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Table:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("DataCategory", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsHidden", "xs:boolean");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("DataCategory", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsHidden", "xs:boolean");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				break;
			case DDLRowsetType.Refresh:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("RefreshType", "xs:long");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Column:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("TableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("TableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ExplicitName", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("InferredName", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ExplicitDataType", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("DataCategory", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsHidden", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsUnique", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsKey", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsNullable", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("Alignment", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("TableDetailPosition", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("IsDefaultLabel", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsDefaultImage", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("SummarizeBy", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Type", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("SourceColumn", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Expression", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FormatString", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsAvailableInMDX", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("SortByColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("SortByColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("SortByColumnID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("KeepUniqueRows", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("DisplayOrdinal", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("SourceProviderType", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ExplicitName", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ExplicitDataType", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("DataCategory", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsHidden", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsUnique", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsKey", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsNullable", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("Alignment", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("TableDetailPosition", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("IsDefaultLabel", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsDefaultImage", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("SummarizeBy", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("SourceColumn", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Expression", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FormatString", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsAvailableInMDX", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("SortByColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("SortByColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("SortByColumnID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("KeepUniqueRows", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("DisplayOrdinal", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("SourceProviderType", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Column", "xs:string");
				break;
			case DDLRowsetType.Bindings:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("SourceColumn", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ExplicitName", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Partition:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("TableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("TableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("DataSourceID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("DataSourceID.DataSource", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("QueryDefinition", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Type", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Mode", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("DataView", "xs:long");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Partition", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("DataSourceID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("DataSourceID.DataSource", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("QueryDefinition", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Type", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Mode", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("DataView", "xs:long");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Partition", "xs:string");
				break;
			case DDLRowsetType.Refresh:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Partition", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("RefreshType", "xs:long");
				break;
			case DDLRowsetType.Bindings:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Partition", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("DataSourceID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("DataSourceID.DataSource", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("QueryDefinition", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Type", "xs:long");
				break;
			case DDLRowsetType.MergePartitions:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Partition", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Partition", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Relationship:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsActive", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("Type", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("CrossFilteringBehavior", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("JoinOnDateBehavior", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("RelyOnReferentialIntegrity", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("FromTableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("FromTableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FromColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("FromColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FromColumnID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FromCardinality", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("ToTableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ToTableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ToColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ToColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ToColumnID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ToCardinality", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("SecurityFilteringBehavior", "xs:long");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Relationship", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsActive", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("Type", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("CrossFilteringBehavior", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("JoinOnDateBehavior", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("RelyOnReferentialIntegrity", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("FromTableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("FromTableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FromColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("FromColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FromColumnID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FromCardinality", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("ToTableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ToTableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ToColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ToColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ToColumnID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ToCardinality", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("SecurityFilteringBehavior", "xs:long");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Relationship", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Relationship", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Measure:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("TableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("TableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Expression", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FormatString", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsHidden", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsSimpleMeasure", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Measure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Expression", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FormatString", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsHidden", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("IsSimpleMeasure", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Measure", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Measure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Hierarchy:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("TableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("TableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsHidden", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Hierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IsHidden", "xs:boolean");
				objectRowsetSchema.AddXmlSchemaField("DisplayFolder", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Hierarchy", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Hierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Level:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("HierarchyID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("HierarchyID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("HierarchyID.Hierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Ordinal", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ColumnID.Column", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Hierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Level", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Ordinal", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ColumnID.Column", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Hierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Level", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Hierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Level", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Annotation:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("ObjectID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.DataSource", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Partition", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Relationship", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Measure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Hierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Level", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveColumn", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveHierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveMeasure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.RoleMembership", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.TablePermission", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Variation", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Set", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveSet", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectType", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Value", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Value", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.KPI:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("MeasureID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("MeasureID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MeasureID.Measure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TargetDescription", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TargetExpression", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TargetFormatString", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("StatusGraphic", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("StatusDescription", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("StatusExpression", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TrendGraphic", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TrendDescription", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TrendExpression", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Measure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.KPI", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TargetDescription", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TargetExpression", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TargetFormatString", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("StatusGraphic", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("StatusDescription", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("StatusExpression", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TrendGraphic", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TrendDescription", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TrendExpression", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.Measure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.KPI", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Culture:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Culture", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.ObjectTranslation:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("CultureID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("CultureID.Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.DataSource", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Column", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Partition", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Relationship", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Measure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Hierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Level", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveColumn", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveHierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveMeasure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.RoleMembership", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.TablePermission", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Variation", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.Set", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectID.PerspectiveSet", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ObjectType", "xs:int");
				objectRowsetSchema.AddXmlSchemaField("Property", "xs:long");
				objectRowsetSchema.AddXmlSchemaField("Value", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("Value", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.LinguisticMetadata:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("CultureID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("CultureID.Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Content", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.LinguisticMetadata", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Content", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Culture", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.LinguisticMetadata", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Perspective:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.PerspectiveTable:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("PerspectiveID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("PerspectiveID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("TableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IncludeAll", "xs:boolean");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("TableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IncludeAll", "xs:boolean");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveTable", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.PerspectiveColumn:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("PerspectiveTableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("PerspectiveTableID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("PerspectiveTableID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ColumnID.Column", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveColumn", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ColumnID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ColumnID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ColumnID.Column", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveColumn", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.PerspectiveHierarchy:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("PerspectiveTableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("PerspectiveTableID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("PerspectiveTableID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("HierarchyID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("HierarchyID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("HierarchyID.Hierarchy", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveHierarchy", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("HierarchyID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("HierarchyID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("HierarchyID.Hierarchy", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveHierarchy", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.PerspectiveMeasure:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("PerspectiveTableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("PerspectiveTableID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("PerspectiveTableID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MeasureID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("MeasureID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MeasureID.Measure", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveMeasure", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MeasureID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("MeasureID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MeasureID.Measure", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Perspective", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveTable", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.PerspectiveMeasure", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.Role:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ModelPermission", "xs:long");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Description", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ModelPermission", "xs:long");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Role", "xs:string");
				break;
			case DDLRowsetType.Rename:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("Name", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.RoleMembership:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("RoleID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("RoleID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MemberName", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MemberID", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("IdentityProvider", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("MemberType", "xs:long");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.RoleMembership", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.RoleMembership", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		case ObjectType.TablePermission:
			switch (ddlType)
			{
			case DDLRowsetType.Create:
				objectRowsetSchema.AddXmlSchemaField("RoleID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("RoleID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("TableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FilterExpression", "xs:string");
				break;
			case DDLRowsetType.Alter:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.TablePermission", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("TableID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("TableID.Table", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("FilterExpression", "xs:string");
				break;
			case DDLRowsetType.Delete:
				objectRowsetSchema.AddXmlSchemaField("ID", "xs:unsignedLong");
				objectRowsetSchema.AddXmlSchemaField("ID.Role", "xs:string");
				objectRowsetSchema.AddXmlSchemaField("ID.TablePermission", "xs:string");
				break;
			default:
				throw Utils.CreateOopsException("Invalid DDL type {0}", ddlType);
			}
			break;
		default:
			throw Utils.CreateOopsException("Invalid object type {0}", objectType);
		}
		return objectRowsetSchema;
	}

	private static void AddSchemaField(XElement seq, string name, string type)
	{
		AddSchemaField(seq, name, type, 0);
	}

	private static void AddSchemaField(XElement seq, string name, string type, int minOccurs)
	{
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("");
		seq.Add(new XElement(XmlaConstants.XNS.xsd + "element", new XAttribute("name", name), new XAttribute("type", type), new XAttribute(XmlaConstants.XNS.sql + "field", name), new XAttribute("minOccurs", minOccurs.ToString())));
	}
}
