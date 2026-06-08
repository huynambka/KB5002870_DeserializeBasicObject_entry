using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "UpdateUserCredentialsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UpdateUserCredentialsRequest : Request
{
	private string NetIdField;

	private string[] OrgIdAppPasswordDataField;

	private string[] OrgIdAppPasswordHistoryDataField;

	private bool OrgIdForceChangePasswordField;

	private DateTime OrgIdLastPasswordChangedTimestampField;

	private string OrgIdPasswordDataField;

	private bool? OrgIdPasswordExpiryEnabledField;

	private string[] OrgIdPasswordHistoryDataField;

	[DataMember]
	public string NetId
	{
		get
		{
			return NetIdField;
		}
		set
		{
			NetIdField = value;
		}
	}

	[DataMember]
	public string[] OrgIdAppPasswordData
	{
		get
		{
			return OrgIdAppPasswordDataField;
		}
		set
		{
			OrgIdAppPasswordDataField = value;
		}
	}

	[DataMember]
	public string[] OrgIdAppPasswordHistoryData
	{
		get
		{
			return OrgIdAppPasswordHistoryDataField;
		}
		set
		{
			OrgIdAppPasswordHistoryDataField = value;
		}
	}

	[DataMember]
	public bool OrgIdForceChangePassword
	{
		get
		{
			return OrgIdForceChangePasswordField;
		}
		set
		{
			OrgIdForceChangePasswordField = value;
		}
	}

	[DataMember]
	public DateTime OrgIdLastPasswordChangedTimestamp
	{
		get
		{
			return OrgIdLastPasswordChangedTimestampField;
		}
		set
		{
			OrgIdLastPasswordChangedTimestampField = value;
		}
	}

	[DataMember]
	public string OrgIdPasswordData
	{
		get
		{
			return OrgIdPasswordDataField;
		}
		set
		{
			OrgIdPasswordDataField = value;
		}
	}

	[DataMember]
	public bool? OrgIdPasswordExpiryEnabled
	{
		get
		{
			return OrgIdPasswordExpiryEnabledField;
		}
		set
		{
			OrgIdPasswordExpiryEnabledField = value;
		}
	}

	[DataMember]
	public string[] OrgIdPasswordHistoryData
	{
		get
		{
			return OrgIdPasswordHistoryDataField;
		}
		set
		{
			OrgIdPasswordHistoryDataField = value;
		}
	}
}
