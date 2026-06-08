using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "LocalizedNameStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LocalizedNameStruct
{
	[DataMember]
	private uint metadataObjectId;

	[DataMember]
	private uint lcid;

	[DataMember]
	private string vlue;

	[DataMember]
	private string settingId;

	public uint MetadataObjectId
	{
		get
		{
			return metadataObjectId;
		}
		set
		{
			metadataObjectId = value;
		}
	}

	public uint LCID
	{
		get
		{
			return lcid;
		}
		set
		{
			lcid = value;
		}
	}

	public string Value
	{
		get
		{
			return vlue;
		}
		set
		{
			vlue = value;
		}
	}

	public string SettingId
	{
		get
		{
			return settingId;
		}
		set
		{
			settingId = value;
		}
	}

	public LocalizedNameStruct(uint metadataObjectId, uint LCID, string vlue, string settingId)
	{
		MetadataObjectId = metadataObjectId;
		this.LCID = LCID;
		Value = vlue;
		SettingId = settingId;
	}
}
