using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class StoredProcedure
{
	private const string DropExistingTemplate = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{1}].[' + N'{0}' + N']') AND type = 'P') DROP PROCEDURE [{1}].[{0}]\r\nGO\r\n";

	private const string StoredProcedureTemplate = "\r\nCREATE PROCEDURE {3}.[{0}]\r\n    {1}\r\nAS\r\n    {2}\r\nGO\r\n";

	private const string ParameterDelimiter = ",\r\n    ";

	public string Name { get; private set; }

	public string Body { get; private set; }

	public StoredProcedureParameter[] Parameters { get; private set; }

	public bool HasTVPParameter
	{
		get
		{
			bool result = false;
			StoredProcedureParameter[] parameters = Parameters;
			foreach (StoredProcedureParameter storedProcedureParameter in parameters)
			{
				if (storedProcedureParameter.TableValuedParameter != null)
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}

	public StoredProcedure(string name, string body, params StoredProcedureParameter[] parameters)
	{
		Name = name;
		Body = body;
		Parameters = parameters;
	}

	public void GenerateDropStoredProcedure(TextWriter tw, string schemaName)
	{
		tw.Write("\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{1}].[' + N'{0}' + N']') AND type = 'P') DROP PROCEDURE [{1}].[{0}]\r\nGO\r\n", Name, schemaName);
	}

	public void GenerateStoredProcedure(TextWriter tw, string schemaName)
	{
		GenerateStoredProcedure(tw, dropExistingWithTVP: true, dropExistingWithoutTVP: true, schemaName);
	}

	public void GenerateStoredProcedure(TextWriter tw, bool dropExistingWithTVP, bool dropExistingWithoutTVP, string schemaName)
	{
		if ((HasTVPParameter && dropExistingWithTVP) || (!HasTVPParameter && dropExistingWithoutTVP))
		{
			GenerateDropStoredProcedure(tw, schemaName);
		}
		tw.Write("\r\nCREATE PROCEDURE {3}.[{0}]\r\n    {1}\r\nAS\r\n    {2}\r\nGO\r\n", Name, GetParameters(), Body, schemaName);
	}

	public void Verify()
	{
		StoredProcedureParameter[] parameters = Parameters;
		foreach (StoredProcedureParameter storedProcedureParameter in parameters)
		{
			if (!storedProcedureParameter.Name.StartsWith("@", StringComparison.Ordinal))
			{
				throw new InvalidOperationException("All stored procedure parameters should start with \"@\".");
			}
		}
	}

	private string GetParameters()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		StoredProcedureParameter[] parameters = Parameters;
		foreach (StoredProcedureParameter storedProcedureParameter in parameters)
		{
			if (!flag)
			{
				stringBuilder.Append(",\r\n    ");
			}
			stringBuilder.Append(storedProcedureParameter.ToString());
			flag = false;
		}
		return stringBuilder.ToString();
	}
}
