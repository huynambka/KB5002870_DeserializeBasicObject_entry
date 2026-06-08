using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public abstract class DiagramBase
{
	private AddonDataSource[] dataSources;

	private int cacheAge;

	[DataMember]
	public AddonDataSource[] DataSources
	{
		get
		{
			return dataSources;
		}
		set
		{
			dataSources = value;
		}
	}

	[DataMember]
	public int CacheAge
	{
		get
		{
			return cacheAge;
		}
		set
		{
			cacheAge = value;
		}
	}
}
