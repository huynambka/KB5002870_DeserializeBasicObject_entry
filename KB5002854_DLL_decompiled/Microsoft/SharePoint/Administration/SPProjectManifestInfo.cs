using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal sealed class SPProjectManifestInfo : SPAutoSerializingObject
{
	[Persisted]
	private SPManifestInfo m_Dogfood;

	[Persisted]
	private SPManifestInfo m_NewProductionManifest;

	[Persisted]
	private SPManifestInfo m_OldProductionManifest;

	[DataMember]
	internal SPManifestInfo Dogfood
	{
		get
		{
			return m_Dogfood;
		}
		set
		{
			m_Dogfood = value;
		}
	}

	[DataMember]
	internal SPManifestInfo NewProductionManifest
	{
		get
		{
			return m_NewProductionManifest;
		}
		set
		{
			m_NewProductionManifest = value;
		}
	}

	[DataMember]
	internal SPManifestInfo OldProductionManifest
	{
		get
		{
			return m_OldProductionManifest;
		}
		set
		{
			m_OldProductionManifest = value;
		}
	}
}
