namespace Microsoft.Data.ConnectionUI;

public class OracleConnectionProperties : AdoDotNetConnectionProperties
{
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

	public OracleConnectionProperties()
		: base("System.Data.OracleClient")
	{
		LocalReset();
	}

	public override void Reset()
	{
		base.Reset();
		LocalReset();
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

	private void LocalReset()
	{
		this["Unicode"] = true;
	}
}
