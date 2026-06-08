using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2010/11")]
public class DiscoveryActionStatus : IDiscoveryActionStatus, IDiscoveryActionCoreProperties
{
	private Guid actionId;

	private Guid discoveryConsoleId;

	private DiscoveryActionType actionType;

	private Guid caseId;

	private Guid holdId;

	private DiscoveryStatus status;

	private string errorMessage;

	private DateTime timeCreated;

	private string holdStatuses;

	[DataMember]
	public Guid ActionId
	{
		get
		{
			return actionId;
		}
		set
		{
			actionId = value;
		}
	}

	[DataMember]
	public Guid DiscoveryConsoleId
	{
		get
		{
			return discoveryConsoleId;
		}
		set
		{
			discoveryConsoleId = value;
		}
	}

	[DataMember]
	public DiscoveryActionType ActionType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return actionType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			actionType = value;
		}
	}

	[DataMember]
	public Guid CaseId
	{
		get
		{
			return caseId;
		}
		set
		{
			caseId = value;
		}
	}

	[DataMember]
	public Guid HoldId
	{
		get
		{
			return holdId;
		}
		set
		{
			holdId = value;
		}
	}

	[DataMember]
	public DiscoveryStatus Status
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return status;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			status = value;
		}
	}

	[DataMember]
	public string ErrorMessage
	{
		get
		{
			return errorMessage;
		}
		set
		{
			errorMessage = value;
		}
	}

	[DataMember]
	public DateTime TimeCreated
	{
		get
		{
			return timeCreated;
		}
		set
		{
			timeCreated = value;
		}
	}

	[DataMember]
	public string HoldStatuses
	{
		get
		{
			return holdStatuses;
		}
		set
		{
			holdStatuses = value;
		}
	}

	public DiscoveryActionStatus()
	{
		SetDefaults();
	}

	public static DiscoveryActionStatus FromDiscoveryAction(IDiscoveryAction action, DiscoveryStatus status, string errorMsg)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		DiscoveryActionStatus discoveryActionStatus = new DiscoveryActionStatus();
		discoveryActionStatus.ActionId = ((IDiscoveryActionCoreProperties)action).ActionId;
		discoveryActionStatus.DiscoveryConsoleId = ((IDiscoveryActionCoreProperties)action).DiscoveryConsoleId;
		discoveryActionStatus.ActionType = ((IDiscoveryActionCoreProperties)action).ActionType;
		discoveryActionStatus.CaseId = ((IDiscoveryActionCoreProperties)action).CaseId;
		discoveryActionStatus.HoldId = ((IDiscoveryActionCoreProperties)action).HoldId;
		discoveryActionStatus.TimeCreated = ((IDiscoveryActionCoreProperties)action).TimeCreated;
		discoveryActionStatus.Status = status;
		discoveryActionStatus.ErrorMessage = errorMsg;
		return discoveryActionStatus;
	}

	internal static DiscoveryActionStatus[] FromDiscoveryActions(IList<IDiscoveryAction> actions, DiscoveryStatus status, string errorMsg)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		DiscoveryActionStatus[] array = new DiscoveryActionStatus[actions.Count];
		for (int i = 0; i < actions.Count; i++)
		{
			array[i] = FromDiscoveryAction(actions[i], status, errorMsg);
		}
		return array;
	}

	private void SetDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		actionId = Guid.Empty;
		discoveryConsoleId = Guid.Empty;
		actionType = (DiscoveryActionType)(-1);
		caseId = Guid.Empty;
		holdId = Guid.Empty;
		status = (DiscoveryStatus)7;
		errorMessage = string.Empty;
		timeCreated = DateTime.MinValue;
		holdStatuses = string.Empty;
	}
}
