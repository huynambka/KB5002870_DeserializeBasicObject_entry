using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "ActivationErrorRecordStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ActivationErrorRecordStruct
{
	[DataMember]
	private int errorCode;

	[DataMember]
	private string containingEntityName;

	[DataMember]
	private string containingEntityNamespace;

	[DataMember]
	private string containingEntityVersion;

	[DataMember]
	private string containingMethodName;

	[DataMember]
	private string containingParameterName;

	[DataMember]
	private string containingTypeDescriptorName;

	[DataMember]
	private uint containingTypeDescriptorId;

	[DataMember]
	private string containingAssociationGroupName;

	[DataMember]
	private string tDIDReferenceName;

	[DataMember]
	private string tDIDReferenceTypeName;

	[DataMember]
	private string tDIDEntityReferenceName;

	[DataMember]
	private string tDIDEntityReferenceNamespace;

	[DataMember]
	private string tDAssociationReferenceName;

	[DataMember]
	private string tDAssociationEntityReferenceName;

	[DataMember]
	private string tDAssociationEntityReferenceNamespace;

	[DataMember]
	private string aGAssociationReferenceName;

	[DataMember]
	private string aGAssociationEntityReferenceName;

	[DataMember]
	private string aGAssociationEntityReferenceNamespace;

	public int ErrorCode
	{
		get
		{
			return errorCode;
		}
		set
		{
			errorCode = value;
		}
	}

	public string ContainingEntityName
	{
		get
		{
			return containingEntityName;
		}
		set
		{
			containingEntityName = value;
		}
	}

	public string ContainingEntityNamespace
	{
		get
		{
			return containingEntityNamespace;
		}
		set
		{
			containingEntityNamespace = value;
		}
	}

	public string ContainingEntityVersion
	{
		get
		{
			return containingEntityVersion;
		}
		set
		{
			containingEntityVersion = value;
		}
	}

	public string ContainingMethodName
	{
		get
		{
			return containingMethodName;
		}
		set
		{
			containingMethodName = value;
		}
	}

	public string ContainingParameterName
	{
		get
		{
			return containingParameterName;
		}
		set
		{
			containingParameterName = value;
		}
	}

	public string ContainingTypeDescriptorName
	{
		get
		{
			return containingTypeDescriptorName;
		}
		set
		{
			containingTypeDescriptorName = value;
		}
	}

	public uint ContainingTypeDescriptorId
	{
		get
		{
			return containingTypeDescriptorId;
		}
		set
		{
			containingTypeDescriptorId = value;
		}
	}

	public string ContainingAssociationGroupName
	{
		get
		{
			return containingAssociationGroupName;
		}
		set
		{
			containingAssociationGroupName = value;
		}
	}

	public string TDIDReferenceName
	{
		get
		{
			return tDIDReferenceName;
		}
		set
		{
			tDIDReferenceName = value;
		}
	}

	public string TDIDReferenceTypeName
	{
		get
		{
			return tDIDReferenceTypeName;
		}
		set
		{
			tDIDReferenceTypeName = value;
		}
	}

	public string TDIDEntityReferenceName
	{
		get
		{
			return tDIDEntityReferenceName;
		}
		set
		{
			tDIDEntityReferenceName = value;
		}
	}

	public string TDIDEntityReferenceNamespace
	{
		get
		{
			return tDIDEntityReferenceNamespace;
		}
		set
		{
			tDIDEntityReferenceNamespace = value;
		}
	}

	public string TDAssociationReferenceName
	{
		get
		{
			return tDAssociationReferenceName;
		}
		set
		{
			tDAssociationReferenceName = value;
		}
	}

	public string TDAssociationEntityReferenceName
	{
		get
		{
			return tDAssociationEntityReferenceName;
		}
		set
		{
			tDAssociationEntityReferenceName = value;
		}
	}

	public string TDAssociationEntityReferenceNamespace
	{
		get
		{
			return tDAssociationEntityReferenceNamespace;
		}
		set
		{
			tDAssociationEntityReferenceNamespace = value;
		}
	}

	public string AGAssociationReferenceName
	{
		get
		{
			return aGAssociationReferenceName;
		}
		set
		{
			aGAssociationReferenceName = value;
		}
	}

	public string AGAssociationEntityReferenceName
	{
		get
		{
			return aGAssociationEntityReferenceName;
		}
		set
		{
			aGAssociationEntityReferenceName = value;
		}
	}

	public string AGAssociationEntityReferenceNamespace
	{
		get
		{
			return aGAssociationEntityReferenceNamespace;
		}
		set
		{
			aGAssociationEntityReferenceNamespace = value;
		}
	}

	internal ActivationErrorRecordStruct(IDataRecord record)
	{
		errorCode = Convert.ToInt32(record["ErrorCode"], CultureInfo.InvariantCulture);
		containingEntityName = (string)record["ContainingEntityName"];
		containingEntityNamespace = (string)record["ContainingEntityNamespace"];
		containingEntityVersion = (string)record["ContainingEntityVersion"];
		containingMethodName = ((record["ContainingMethodName"] != DBNull.Value) ? ((string)record["ContainingMethodName"]) : null);
		containingParameterName = ((record["ContainingParameterName"] != DBNull.Value) ? ((string)record["ContainingParameterName"]) : null);
		containingTypeDescriptorName = ((record["ContainingTypeDescriptorName"] != DBNull.Value) ? ((string)record["ContainingTypeDescriptorName"]) : null);
		containingTypeDescriptorId = ((record["ContainingTypeDescriptorId"] != DBNull.Value) ? Convert.ToUInt32(record["ContainingTypeDescriptorId"], CultureInfo.InvariantCulture) : 0u);
		containingAssociationGroupName = ((record["ContainingAssociationGroupName"] != DBNull.Value) ? ((string)record["ContainingAssociationGroupName"]) : null);
		tDIDReferenceName = ((record["TDIDReferenceName"] != DBNull.Value) ? ((string)record["TDIDReferenceName"]) : null);
		tDIDReferenceTypeName = ((record["TDIDReferenceTypeName"] != DBNull.Value) ? ((string)record["TDIDReferenceTypeName"]) : null);
		tDIDEntityReferenceName = ((record["TDIDEntityReferenceName"] != DBNull.Value) ? ((string)record["TDIDEntityReferenceName"]) : null);
		tDIDEntityReferenceNamespace = ((record["TDIDEntityReferenceNamespace"] != DBNull.Value) ? ((string)record["TDIDEntityReferenceNamespace"]) : null);
		tDAssociationReferenceName = ((record["TDAssociationReferenceName"] != DBNull.Value) ? ((string)record["TDAssociationReferenceName"]) : null);
		tDAssociationEntityReferenceName = ((record["TDAssociationEntityReferenceName"] != DBNull.Value) ? ((string)record["TDAssociationEntityReferenceName"]) : null);
		tDAssociationEntityReferenceNamespace = ((record["TDAssociationEntityReferenceNamespace"] != DBNull.Value) ? ((string)record["TDAssociationEntityReferenceNamespace"]) : null);
		aGAssociationReferenceName = ((record["AGAssociationReferenceName"] != DBNull.Value) ? ((string)record["AGAssociationReferenceName"]) : null);
		aGAssociationEntityReferenceName = ((record["AGAssociationEntityReferenceName"] != DBNull.Value) ? ((string)record["AGAssociationEntityReferenceName"]) : null);
		aGAssociationEntityReferenceNamespace = ((record["AGAssociationEntityReferenceNamespace"] != DBNull.Value) ? ((string)record["AGAssociationEntityReferenceNamespace"]) : null);
	}
}
