using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "Subscription", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class Subscription : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private DateTime? DateCreatedField;

	private bool? IsTrialField;

	private DateTime? NextLifecycleDateField;

	private Guid? ObjectIdField;

	private Guid? OcpSubscriptionIdField;

	private Guid? OwnerObjectIdField;

	private string OwnerTypeField;

	private ServiceStatus[] ServiceStatusField;

	private Guid? SkuIdField;

	private string SkuPartNumberField;

	private SubscriptionStatus StatusField;

	private int TotalLicensesField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public DateTime? DateCreated
	{
		get
		{
			return DateCreatedField;
		}
		set
		{
			DateCreatedField = value;
		}
	}

	[DataMember]
	public bool? IsTrial
	{
		get
		{
			return IsTrialField;
		}
		set
		{
			IsTrialField = value;
		}
	}

	[DataMember]
	public DateTime? NextLifecycleDate
	{
		get
		{
			return NextLifecycleDateField;
		}
		set
		{
			NextLifecycleDateField = value;
		}
	}

	[DataMember]
	public Guid? ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
		}
	}

	[DataMember]
	public Guid? OcpSubscriptionId
	{
		get
		{
			return OcpSubscriptionIdField;
		}
		set
		{
			OcpSubscriptionIdField = value;
		}
	}

	[DataMember]
	public Guid? OwnerObjectId
	{
		get
		{
			return OwnerObjectIdField;
		}
		set
		{
			OwnerObjectIdField = value;
		}
	}

	[DataMember]
	public string OwnerType
	{
		get
		{
			return OwnerTypeField;
		}
		set
		{
			OwnerTypeField = value;
		}
	}

	[DataMember]
	public ServiceStatus[] ServiceStatus
	{
		get
		{
			return ServiceStatusField;
		}
		set
		{
			ServiceStatusField = value;
		}
	}

	[DataMember]
	public Guid? SkuId
	{
		get
		{
			return SkuIdField;
		}
		set
		{
			SkuIdField = value;
		}
	}

	[DataMember]
	public string SkuPartNumber
	{
		get
		{
			return SkuPartNumberField;
		}
		set
		{
			SkuPartNumberField = value;
		}
	}

	[DataMember]
	public SubscriptionStatus Status
	{
		get
		{
			return StatusField;
		}
		set
		{
			StatusField = value;
		}
	}

	[DataMember]
	public int TotalLicenses
	{
		get
		{
			return TotalLicensesField;
		}
		set
		{
			TotalLicensesField = value;
		}
	}
}
