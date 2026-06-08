using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class OdataSqlCommand
{
	private Dictionary<string, object> commandParams = new Dictionary<string, object>();

	public string CommandTextString { get; set; }

	public Dictionary<string, object> ParameterValues => commandParams;

	protected OdataSqlCommand()
	{
	}

	public static OdataSqlCommand GetInstance()
	{
		return new OdataSqlCommand();
	}

	public void AddParameterValuesFromSqlPart(SqlConditionPart filterPiece)
	{
		foreach (KeyValuePair<string, object> parameterValue in filterPiece.ParameterValues)
		{
			ParameterValues.Add(parameterValue.Key, parameterValue.Value);
		}
	}
}
