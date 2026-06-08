using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "CE91BEFA-B1C4-459E-BAC5-18CEB35E037C", IsBeta = true, Name = "VisualizationAppSynchronizationResult")]
internal class SPVisualizationAppSynchronizationResult
{
	private SPVisualizationAppMappedViewCollection m_appMappedViews;

	[ClientCallableProperty]
	public SPVisualizationAppMappedViewCollection AppMappedViews
	{
		get
		{
			if (m_appMappedViews == null)
			{
				m_appMappedViews = new SPVisualizationAppMappedViewCollection();
			}
			return m_appMappedViews;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public SPVisualizationAppSynchronizationStatus SynchronizationStatus { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string SynchronizationData { get; set; }
}
