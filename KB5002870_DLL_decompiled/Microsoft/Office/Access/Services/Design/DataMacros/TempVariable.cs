namespace Microsoft.Office.Access.Services.Design.DataMacros;

internal struct TempVariable
{
	public SqlString Name;

	public TypeInformation TypeInfo;

	public bool isSetFieldTarget;

	public string SrcField;

	public string SrcTable;

	public TempVariable(SqlString varName, TypeInformation varType)
	{
		Name = varName;
		TypeInfo = varType;
		isSetFieldTarget = false;
		SrcField = null;
		SrcTable = null;
	}

	public TempVariable(SqlString varName, TypeInformation varType, string srcField, string srcTable)
	{
		Name = varName;
		TypeInfo = varType;
		isSetFieldTarget = false;
		SrcField = srcField;
		SrcTable = srcTable;
	}
}
