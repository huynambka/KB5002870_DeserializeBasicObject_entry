namespace Microsoft.SharePoint.Deployment;

internal abstract class SqlBatchDeployment
{
	private SPSite m_Site;

	private int m_BatchSize;

	private bool m_IsComplexElement;

	public SPSite Site => m_Site;

	public bool IsComplexElement => m_IsComplexElement;

	public int BatchSize => m_BatchSize;

	public SqlBatchDeployment(SPSite site, bool isComplexElement, int batchSize)
	{
		m_Site = site;
		m_IsComplexElement = isComplexElement;
		m_BatchSize = batchSize;
		if (IsComplexElement)
		{
			m_BatchSize = 1;
		}
	}

	public virtual bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		if (settings.IncludeSecurity != SPIncludeSecurity.All)
		{
			return settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}
		return true;
	}
}
