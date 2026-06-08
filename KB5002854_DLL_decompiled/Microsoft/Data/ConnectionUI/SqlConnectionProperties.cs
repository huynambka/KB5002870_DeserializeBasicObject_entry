using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.SqlClient;

namespace Microsoft.Data.ConnectionUI;

public class SqlConnectionProperties : AdoDotNetConnectionProperties
{
	private const int SqlError_CannotOpenDatabase = 4060;

	public override bool IsComplete
	{
		get
		{
			if (!(base.ConnectionStringBuilder["Data Source"] is string) || (base.ConnectionStringBuilder["Data Source"] as string).Length == 0)
			{
				return false;
			}
			if (!(bool)base.ConnectionStringBuilder["Integrated Security"] && (!(base.ConnectionStringBuilder["User ID"] is string) || (base.ConnectionStringBuilder["User ID"] as string).Length == 0))
			{
				return false;
			}
			return true;
		}
	}

	protected override PropertyDescriptor DefaultProperty => GetProperties(new Attribute[0])["DataSource"];

	public SqlConnectionProperties()
		: base("System.Data.SqlClient")
	{
		LocalReset();
	}

	public override void Reset()
	{
		base.Reset();
		LocalReset();
	}

	public override void Test()
	{
		if (!(base.ConnectionStringBuilder["Data Source"] is string { Length: not 0 }))
		{
			throw new InvalidOperationException(SR.GetString("SqlConnectionProperties_MustSpecifyDataSource"));
		}
		string text2 = base.ConnectionStringBuilder["Initial Catalog"] as string;
		try
		{
			base.Test();
		}
		catch (SqlException ex)
		{
			if (ex.Number == 4060 && text2 != null && text2.Length > 0)
			{
				throw new InvalidOperationException(SR.GetString("SqlConnectionProperties_CannotTestNonExistentDatabase"));
			}
			throw;
		}
	}

	protected override string ToTestString()
	{
		bool flag = (bool)base.ConnectionStringBuilder["Pooling"];
		bool flag2 = !base.ConnectionStringBuilder.ShouldSerialize("Pooling");
		base.ConnectionStringBuilder["Pooling"] = false;
		string connectionString = base.ConnectionStringBuilder.ConnectionString;
		base.ConnectionStringBuilder["Pooling"] = flag;
		if (flag2)
		{
			base.ConnectionStringBuilder.Remove("Pooling");
		}
		return connectionString;
	}

	protected override void Inspect(DbConnection connection)
	{
		if (connection.ServerVersion.StartsWith("07", StringComparison.Ordinal))
		{
			throw new NotSupportedException(SR.GetString("SqlConnectionProperties_UnsupportedSqlVersion"));
		}
	}

	private void LocalReset()
	{
		this["Integrated Security"] = true;
	}
}
