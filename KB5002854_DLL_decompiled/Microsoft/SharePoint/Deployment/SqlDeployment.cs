namespace Microsoft.SharePoint.Deployment;

internal abstract class SqlDeployment
{
	private SPSite m_Site;

	public SPSite Site => m_Site;

	public SqlDeployment(SPSite site)
	{
		m_Site = site;
	}

	public abstract void Run();

	public virtual bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		if (settings.IncludeSecurity != SPIncludeSecurity.All)
		{
			return settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}
		return true;
	}
}
