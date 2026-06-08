namespace Microsoft.AnalysisServices.Tabular;

public class ProviderDataSource : DataSource
{
	public new string ConnectionString
	{
		get
		{
			return base.ConnectionString;
		}
		set
		{
			base.ConnectionString = value;
		}
	}

	public new ImpersonationMode ImpersonationMode
	{
		get
		{
			return base.ImpersonationMode;
		}
		set
		{
			base.ImpersonationMode = value;
		}
	}

	public new string Account
	{
		get
		{
			return base.Account;
		}
		set
		{
			base.Account = value;
		}
	}

	public new string Password
	{
		get
		{
			return base.Password;
		}
		set
		{
			base.Password = value;
		}
	}

	public new int MaxConnections
	{
		get
		{
			return base.MaxConnections;
		}
		set
		{
			base.MaxConnections = value;
		}
	}

	public new DatasourceIsolation Isolation
	{
		get
		{
			return base.Isolation;
		}
		set
		{
			base.Isolation = value;
		}
	}

	public new int Timeout
	{
		get
		{
			return base.Timeout;
		}
		set
		{
			base.Timeout = value;
		}
	}

	public new string Provider
	{
		get
		{
			return base.Provider;
		}
		set
		{
			base.Provider = value;
		}
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new ProviderDataSource();
	}
}
