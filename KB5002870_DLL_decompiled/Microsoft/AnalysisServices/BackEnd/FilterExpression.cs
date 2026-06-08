using System;
using System.Data.OleDb;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
[XmlInclude(typeof(ConditionalExpression))]
[XmlInclude(typeof(LogicalExpression))]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public abstract class FilterExpression
{
	internal abstract string GetSQLClause(IDataModelingColumn column, CommandParameters parameters);

	internal abstract string GetMDXClause(IDataModelingColumn column);

	internal abstract string GetRDMSSQLClause(IDataModelingColumn column, RDMSCartridge cartridge);

	internal abstract string GetDAXClause(IDataModelingColumn column);

	internal abstract bool IsCompatibleWithDataType(OleDbType type);
}
