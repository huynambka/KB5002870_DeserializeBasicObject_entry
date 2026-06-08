namespace Microsoft.Data.ConnectionUI;

public class OleDBOracleConnectionProperties : OleDBSpecializedConnectionProperties
{
	public override bool IsComplete
	{
		get
		{
			if (!base.IsComplete)
			{
				return false;
			}
			if (!(base.ConnectionStringBuilder["Data Source"] is string) || (base.ConnectionStringBuilder["Data Source"] as string).Length == 0)
			{
				return false;
			}
			if (!(base.ConnectionStringBuilder["User ID"] is string) || (base.ConnectionStringBuilder["User ID"] as string).Length == 0)
			{
				return false;
			}
			return true;
		}
	}

	public OleDBOracleConnectionProperties()
		: base("MSDAORA")
	{
	}
}
