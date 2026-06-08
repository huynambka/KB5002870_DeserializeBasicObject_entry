using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "DefaultValueStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DefaultValueStruct : ComplexValueStruct
{
	[DataMember]
	private uint typeDescriptorId;

	[DataMember]
	private uint methodInstanceId;

	[DataMember]
	private string methodInstanceName;

	public uint TypeDescriptorId
	{
		get
		{
			return typeDescriptorId;
		}
		set
		{
			typeDescriptorId = value;
		}
	}

	public uint MethodInstanceId
	{
		get
		{
			return methodInstanceId;
		}
		set
		{
			methodInstanceId = value;
		}
	}

	public string MethodInstanceName
	{
		get
		{
			return methodInstanceName;
		}
		set
		{
			methodInstanceName = value;
		}
	}

	internal DefaultValueStruct(uint typeDescriptorId, uint methodInstanceId, string methodInstanceName, object value)
		: base(value, fromDB: true)
	{
		this.methodInstanceName = methodInstanceName;
		this.methodInstanceId = methodInstanceId;
		this.typeDescriptorId = typeDescriptorId;
	}

	public DefaultValueStruct(uint typeDescriptorId, uint methodInstanceId, object value)
		: base(value, fromDB: false)
	{
		this.methodInstanceId = methodInstanceId;
		this.typeDescriptorId = typeDescriptorId;
	}
}
