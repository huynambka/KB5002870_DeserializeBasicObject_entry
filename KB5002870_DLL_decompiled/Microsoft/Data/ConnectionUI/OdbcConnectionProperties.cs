namespace Microsoft.Data.ConnectionUI;

public class OdbcConnectionProperties : AdoDotNetConnectionProperties
{
	public override bool IsComplete
	{
		get
		{
			if ((!(base.ConnectionStringBuilder["DSN"] is string) || (base.ConnectionStringBuilder["DSN"] as string).Length == 0) && (!(base.ConnectionStringBuilder["DRIVER"] is string) || (base.ConnectionStringBuilder["DRIVER"] as string).Length == 0))
			{
				return false;
			}
			return true;
		}
	}

	public OdbcConnectionProperties()
		: base("System.Data.Odbc")
	{
	}
}
