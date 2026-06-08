using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

[Serializable]
internal sealed class MissingSchemaQualifierException : Exception
{
	public SqlCommand Command { get; private set; }

	public override string Message => string.Format(CultureInfo.InvariantCulture, "All SQL commands must include schema qualifiers, the SQL command \"{0}\" ({1}) does not have any schema qualifiers.", new object[2] { Command.CommandText, Command.CommandType });

	public MissingSchemaQualifierException(SqlCommand command)
	{
		Command = command;
	}

	private MissingSchemaQualifierException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
