using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "AccountSkuDetails", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AccountSkuDetails : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string AccountNameField;

	private Guid AccountObjectIdField;

	private string AccountSkuIdField;

	private int ActiveUnitsField;

	private int ConsumedUnitsField;

	private int LockedOutUnitsField;

	private ServiceStatus[] ServiceStatusField;

	private Guid SkuIdField;

	private string SkuPartNumberField;

	private Guid[] SubscriptionIdsField;

	private int SuspendedUnitsField;

	private SkuTargetClass TargetClassField;

	private int WarningUnitsField;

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
	public string AccountName
	{
		get
		{
			return AccountNameField;
		}
		set
		{
			AccountNameField = value;
		}
	}

	[DataMember]
	public Guid AccountObjectId
	{
		get
		{
			return AccountObjectIdField;
		}
		set
		{
			AccountObjectIdField = value;
		}
	}

	[DataMember]
	public string AccountSkuId
	{
		get
		{
			return AccountSkuIdField;
		}
		set
		{
			AccountSkuIdField = value;
		}
	}

	[DataMember]
	public int ActiveUnits
	{
		get
		{
			return ActiveUnitsField;
		}
		set
		{
			ActiveUnitsField = value;
		}
	}

	[DataMember]
	public int ConsumedUnits
	{
		get
		{
			return ConsumedUnitsField;
		}
		set
		{
			ConsumedUnitsField = value;
		}
	}

	[DataMember]
	public int LockedOutUnits
	{
		get
		{
			return LockedOutUnitsField;
		}
		set
		{
			LockedOutUnitsField = value;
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
	public Guid SkuId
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
	public Guid[] SubscriptionIds
	{
		get
		{
			return SubscriptionIdsField;
		}
		set
		{
			SubscriptionIdsField = value;
		}
	}

	[DataMember]
	public int SuspendedUnits
	{
		get
		{
			return SuspendedUnitsField;
		}
		set
		{
			SuspendedUnitsField = value;
		}
	}

	[DataMember]
	public SkuTargetClass TargetClass
	{
		get
		{
			return TargetClassField;
		}
		set
		{
			TargetClassField = value;
		}
	}

	[DataMember]
	public int WarningUnits
	{
		get
		{
			return WarningUnitsField;
		}
		set
		{
			WarningUnitsField = value;
		}
	}
}
