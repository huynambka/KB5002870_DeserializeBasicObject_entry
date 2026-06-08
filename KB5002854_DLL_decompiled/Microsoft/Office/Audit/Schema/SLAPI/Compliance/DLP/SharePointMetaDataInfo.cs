using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public class SharePointMetaDataInfo : IExtensibleDataObject, IVerifiable
{
	[DataMember(EmitDefaultValue = false, Name = "<From>")]
	public string From { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime? ItemCreationTime { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? SiteCollectionGuid { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SiteCollectionUrl>")]
	public string SiteCollectionUrl { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<FileName>")]
	public string FileName { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<FileOwner>")]
	public string FileOwner { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<FilePathUrl>")]
	public string FilePathUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Guid? UniqueID { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime? ItemLastModifiedTime { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> SharedWith { get; set; }

	ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

	public virtual void Initialize()
	{
	}

	public virtual void Validate()
	{
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
