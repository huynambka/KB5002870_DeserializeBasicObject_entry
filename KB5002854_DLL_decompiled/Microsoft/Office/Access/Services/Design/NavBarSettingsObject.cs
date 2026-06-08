using System;
using System.Data;
using System.Xml;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Design;

public class NavBarSettingsObject : AccessObject
{
	public const string ObjectName = "AlchemyNavBarSettings";

	public NavBarSettingsObject()
		: base(InternalType.NavBarSettings)
	{
	}

	internal override void Update(string newDescription, XmlNode newDefinition)
	{
		SqlCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectsUpdate");
		secureSqlCommand.Parameters.AddWithValue("@id", base.ID);
		secureSqlCommand.Parameters.AddWithValue("@objectName", base.Name);
		secureSqlCommand.Parameters.Add("@lastModified", SqlDbType.DateTime2, 6).Value = base.LastModified;
		secureSqlCommand.Parameters.AddWithValue("@definition", newDefinition.OuterXml);
		secureSqlCommand.Parameters.AddWithValue("@description", newDescription);
		secureSqlCommand.Parameters.AddWithValue("@modifiedBy", ContextScope.Current.User.Name);
		secureSqlCommand.ExecuteNonQueryLogged(commandScope);
	}

	internal override void Create()
	{
		SqlCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectsInsert");
		secureSqlCommand.Parameters.AddWithValue("@objectName", base.Name);
		secureSqlCommand.Parameters.AddWithValue("@objectTypeNumber", base.ObjectTypeNumber);
		secureSqlCommand.Parameters.AddWithValue("@definition", Definition);
		secureSqlCommand.Parameters.AddWithValue("@description", base.Description ?? string.Empty);
		secureSqlCommand.Parameters.AddWithValue("@parentId", DBNull.Value);
		secureSqlCommand.Parameters.Add("@createdBy", SqlDbType.NVarChar, 255).Value = ContextScope.Current.User.Name;
		secureSqlCommand.Parameters.Add("@id", SqlDbType.Int).Direction = ParameterDirection.Output;
		secureSqlCommand.ExecuteNonQueryLogged(commandScope);
	}
}
