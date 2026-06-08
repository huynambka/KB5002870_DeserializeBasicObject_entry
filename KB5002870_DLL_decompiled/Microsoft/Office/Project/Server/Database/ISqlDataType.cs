namespace Microsoft.Office.Project.Server.Database;

public interface ISqlDataType : IParameterizedDataType, IDataType
{
	string SqlDataTypeOption { get; }
}
