using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "PropertyStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PropertyStruct : ComplexValueStruct
{
	[DataMember]
	private uint metadataObjectId;

	[DataMember]
	private string name;

	[DataMember]
	private string typeName;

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

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			typeName = value;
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

	internal PropertyStruct(uint metadataObjectId, string name, string typeName, object value, string settingId, bool fromDB)
		: base(value, fromDB)
	{
		MetadataObjectId = metadataObjectId;
		Name = name;
		TypeName = typeName;
		SettingId = settingId;
	}

	public PropertyStruct(uint metadataObjectId, string name, string typeName, object value, string settingId)
		: this(metadataObjectId, name, typeName, value, settingId, fromDB: false)
	{
	}
}
