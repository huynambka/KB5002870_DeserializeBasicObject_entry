namespace Microsoft.AnalysisServices.Tabular.DataRefresh;

public class ProviderDataSourceOverride : DataSourceOverride
{
	private ProviderDataSource replacementProviderDataSource;

	public ProviderDataSource OriginalObject { get; set; }

	internal ObjectPath OriginalObjectPath { get; set; }

	public string ConnectionString
	{
		get
		{
			return replacementProviderDataSource.ConnectionString;
		}
		set
		{
			replacementProviderDataSource.ConnectionString = value;
		}
	}

	public ImpersonationMode ImpersonationMode
	{
		get
		{
			return replacementProviderDataSource.ImpersonationMode;
		}
		set
		{
			replacementProviderDataSource.ImpersonationMode = value;
		}
	}

	public string Account
	{
		get
		{
			return replacementProviderDataSource.Account;
		}
		set
		{
			replacementProviderDataSource.Account = value;
		}
	}

	public string Password
	{
		get
		{
			return replacementProviderDataSource.Password;
		}
		set
		{
			replacementProviderDataSource.Password = value;
		}
	}

	public int MaxConnections
	{
		get
		{
			return replacementProviderDataSource.MaxConnections;
		}
		set
		{
			replacementProviderDataSource.MaxConnections = value;
		}
	}

	public DatasourceIsolation Isolation
	{
		get
		{
			return replacementProviderDataSource.Isolation;
		}
		set
		{
			replacementProviderDataSource.Isolation = value;
		}
	}

	public int Timeout
	{
		get
		{
			return replacementProviderDataSource.Timeout;
		}
		set
		{
			replacementProviderDataSource.Timeout = value;
		}
	}

	public string Provider
	{
		get
		{
			return replacementProviderDataSource.Provider;
		}
		set
		{
			replacementProviderDataSource.Provider = value;
		}
	}

	public ProviderDataSourceOverride()
	{
		replacementProviderDataSource = new ProviderDataSource();
	}

	internal override MetadataObject GetOriginalObject()
	{
		return OriginalObject;
	}

	internal override ObjectPath GetOriginalObjectPath()
	{
		return OriginalObjectPath;
	}

	internal override MetadataObject GetReplacementObject()
	{
		return replacementProviderDataSource;
	}

	internal override bool TryResolveOriginalObjectPath(Model model)
	{
		Utils.Verify(OriginalObjectPath != null);
		OriginalObjectPath.Normalize();
		MetadataObject metadataObject = ObjectTreeHelper.LocateObjectByPath(OriginalObjectPath, model);
		if (!(metadataObject is ProviderDataSource))
		{
			return false;
		}
		OriginalObject = (ProviderDataSource)metadataObject;
		return true;
	}
}
