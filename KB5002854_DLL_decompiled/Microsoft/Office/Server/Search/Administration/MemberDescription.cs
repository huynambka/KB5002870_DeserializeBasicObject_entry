using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class MemberDescription<T>
{
	public string Name { get; set; }

	public SqlDbType SqlType { get; set; }

	public int MaxLength { get; set; }

	public bool Nullable { get; set; }

	private Func<T, object> Getter { get; set; }

	private Action<T, object> Setter { get; set; }

	internal MemberDescription(string name, SqlDbType sqlType, bool nullable, Func<T, object> getter, Action<T, object> setter)
	{
		Name = name;
		SqlType = sqlType;
		MaxLength = 0;
		Nullable = nullable;
		Getter = getter;
		Setter = setter;
	}

	public SqlParameter AddAsOutput(SqlCommand command)
	{
		SqlParameter sqlParameter = command.Parameters.Add("@" + Name, SqlType);
		sqlParameter.Size = MaxLength;
		if ((SqlType == SqlDbType.NVarChar || SqlType == SqlDbType.VarChar) && sqlParameter.Size == 0)
		{
			sqlParameter.Size = 4000;
			ULS.SendTraceTag(1835480678u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "MemberDescription:AddAsOutput(member = {0}.{1}) - String output parameter to SQL command has no fixed size, so we are gessing 4000. If the data on the DB is larger than this it will be trimmed. It might be better to not have OUT parameter for this member.", typeof(T).ToString(), Name);
		}
		sqlParameter.Direction = ParameterDirection.Output;
		return sqlParameter;
	}

	public SqlParameter AddAsInput(SqlCommand command, T instance)
	{
		if (Getter != null)
		{
			return AddAsInputWithValue(command, Getter(instance));
		}
		NotSupportedException ex = new NotSupportedException("The Member for " + Name + " description was not configured with a getter, so it cannot be used in this call!");
		ULS.SendExceptionTag(1835480679u, ULSCat.msoulscat_SEARCH_Admin, ex);
		throw ex;
	}

	public SqlParameter AddAsInputWithValue(SqlCommand command, object value)
	{
		SqlParameter sqlParameter = command.Parameters.Add("@" + Name, SqlType);
		if (value != null)
		{
			sqlParameter.Value = value;
		}
		else
		{
			sqlParameter.Value = DBNull.Value;
		}
		sqlParameter.Direction = ParameterDirection.Input;
		return sqlParameter;
	}

	public DbT Read<DbT>(IDataReader reader)
	{
		if (reader.IsDBNull(reader.GetOrdinal(Name)))
		{
			return default(DbT);
		}
		return (DbT)reader[Name];
	}

	public void ReadInto(IDataReader reader, T instance)
	{
		if (Setter == null)
		{
			throw new InvalidOperationException("Cannot use ReadInto since this Member does have a valid Setter");
		}
		if (!reader.IsDBNull(reader.GetOrdinal(Name)))
		{
			object arg = reader[Name];
			Setter(instance, arg);
		}
	}

	public object GetValue(T instance)
	{
		if (Getter != null)
		{
			return Getter(instance);
		}
		return null;
	}

	public void Validate(object value)
	{
		SqlDbType sqlType = SqlType;
		if (sqlType == SqlDbType.NVarChar)
		{
			if (!(value is string s))
			{
				throw new ArgumentException("value is not a string!");
			}
			StringRestrictions stringRestrictions = StringRestrictions.NoRestrictions;
			if (!Nullable)
			{
				stringRestrictions |= StringRestrictions.MustNotBeNull;
				stringRestrictions |= StringRestrictions.MustNotBeEmpty;
			}
			if (MaxLength != 0)
			{
				stringRestrictions |= StringRestrictions.MustNotBeTooLong;
			}
			DataVerification.ThrowIfInvalidString(s, Name, stringRestrictions, MaxLength);
		}
	}
}
