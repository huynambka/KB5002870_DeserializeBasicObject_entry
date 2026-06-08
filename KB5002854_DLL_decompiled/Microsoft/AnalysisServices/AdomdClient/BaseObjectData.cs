namespace Microsoft.AnalysisServices.AdomdClient;

internal struct BaseObjectData
{
	private AdomdConnection connection;

	private bool isMetadata;

	private object axisData;

	private object metadataData;

	private IAdomdBaseObject parentObject;

	private string cubeName;

	private string catalog;

	private string sessionId;

	public AdomdConnection Connection => connection;

	public string Catalog => catalog;

	public string SessionID => sessionId;

	public bool IsMetadata
	{
		get
		{
			return isMetadata;
		}
		set
		{
			isMetadata = value;
		}
	}

	public object AxisData => axisData;

	public object MetadataData
	{
		get
		{
			return metadataData;
		}
		set
		{
			metadataData = value;
		}
	}

	public IAdomdBaseObject ParentObject
	{
		get
		{
			return parentObject;
		}
		set
		{
			parentObject = value;
		}
	}

	public string CubeName => cubeName;

	internal BaseObjectData(AdomdConnection connection, bool isMetadata, object axisData, object metadataData, IAdomdBaseObject parentObject, string cubeName, string catalog, string sessionId)
	{
		this.connection = connection;
		this.isMetadata = isMetadata;
		this.axisData = axisData;
		this.metadataData = metadataData;
		this.parentObject = parentObject;
		this.cubeName = cubeName;
		this.catalog = catalog;
		this.sessionId = sessionId;
	}
}
