using System;

namespace Microsoft.AnalysisServices.Xmla;

[Serializable]
public sealed class XmlaLocationReference
{
	private string dimension;

	private string hierarchy;

	private string attribute;

	private string cube;

	private string measureGroup;

	private string memberName;

	private string role;

	private string tableName;

	private string columnName;

	private string partitionName;

	private string measureName;

	private string roleName;

	public string Dimension => dimension;

	public string Hierarchy => hierarchy;

	public string Attribute => attribute;

	public string Cube => cube;

	public string MeasureGroup => measureGroup;

	public string MemberName => memberName;

	public string Role => role;

	public string TableName => tableName;

	public string ColumnName => columnName;

	public string PartitionName => partitionName;

	public string MeasureName => measureName;

	public string RoleName => roleName;

	internal XmlaLocationReference(string dimension, string hierarchy, string attribute, string cube, string measureGroup, string memberName, string role, string tableName, string columnName, string partitionName, string measureName, string roleName)
	{
		this.dimension = dimension;
		this.hierarchy = hierarchy;
		this.attribute = attribute;
		this.cube = cube;
		this.measureGroup = measureGroup;
		this.memberName = memberName;
		this.role = role;
		this.tableName = tableName;
		this.columnName = columnName;
		this.partitionName = partitionName;
		this.measureName = measureName;
		this.roleName = roleName;
	}
}
