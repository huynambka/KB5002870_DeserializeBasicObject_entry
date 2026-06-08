using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class TaskType : ItemType
{
	private int actualWorkField;

	private bool actualWorkFieldSpecified;

	private DateTime assignedTimeField;

	private bool assignedTimeFieldSpecified;

	private string billingInformationField;

	private int changeCountField;

	private bool changeCountFieldSpecified;

	private string[] companiesField;

	private DateTime completeDateField;

	private bool completeDateFieldSpecified;

	private string[] contactsField;

	private TaskDelegateStateType delegationStateField;

	private bool delegationStateFieldSpecified;

	private string delegatorField;

	private DateTime dueDateField;

	private bool dueDateFieldSpecified;

	private int isAssignmentEditableField;

	private bool isAssignmentEditableFieldSpecified;

	private bool isCompleteField;

	private bool isCompleteFieldSpecified;

	private bool isRecurringField;

	private bool isRecurringFieldSpecified;

	private bool isTeamTaskField;

	private bool isTeamTaskFieldSpecified;

	private string mileageField;

	private string ownerField;

	private double percentCompleteField;

	private bool percentCompleteFieldSpecified;

	private TaskRecurrenceType recurrenceField;

	private DateTime startDateField;

	private bool startDateFieldSpecified;

	private TaskStatusType statusField;

	private bool statusFieldSpecified;

	private string statusDescriptionField;

	private int totalWorkField;

	private bool totalWorkFieldSpecified;

	[XmlElement(Order = 0)]
	public int ActualWork
	{
		get
		{
			return actualWorkField;
		}
		set
		{
			actualWorkField = value;
		}
	}

	[XmlIgnore]
	public bool ActualWorkSpecified
	{
		get
		{
			return actualWorkFieldSpecified;
		}
		set
		{
			actualWorkFieldSpecified = value;
		}
	}

	[XmlElement(Order = 1)]
	public DateTime AssignedTime
	{
		get
		{
			return assignedTimeField;
		}
		set
		{
			assignedTimeField = value;
		}
	}

	[XmlIgnore]
	public bool AssignedTimeSpecified
	{
		get
		{
			return assignedTimeFieldSpecified;
		}
		set
		{
			assignedTimeFieldSpecified = value;
		}
	}

	[XmlElement(Order = 2)]
	public string BillingInformation
	{
		get
		{
			return billingInformationField;
		}
		set
		{
			billingInformationField = value;
		}
	}

	[XmlElement(Order = 3)]
	public int ChangeCount
	{
		get
		{
			return changeCountField;
		}
		set
		{
			changeCountField = value;
		}
	}

	[XmlIgnore]
	public bool ChangeCountSpecified
	{
		get
		{
			return changeCountFieldSpecified;
		}
		set
		{
			changeCountFieldSpecified = value;
		}
	}

	[XmlArray(Order = 4)]
	[XmlArrayItem("String", IsNullable = false)]
	public string[] Companies
	{
		get
		{
			return companiesField;
		}
		set
		{
			companiesField = value;
		}
	}

	[XmlElement(Order = 5)]
	public DateTime CompleteDate
	{
		get
		{
			return completeDateField;
		}
		set
		{
			completeDateField = value;
		}
	}

	[XmlIgnore]
	public bool CompleteDateSpecified
	{
		get
		{
			return completeDateFieldSpecified;
		}
		set
		{
			completeDateFieldSpecified = value;
		}
	}

	[XmlArray(Order = 6)]
	[XmlArrayItem("String", IsNullable = false)]
	public string[] Contacts
	{
		get
		{
			return contactsField;
		}
		set
		{
			contactsField = value;
		}
	}

	[XmlElement(Order = 7)]
	public TaskDelegateStateType DelegationState
	{
		get
		{
			return delegationStateField;
		}
		set
		{
			delegationStateField = value;
		}
	}

	[XmlIgnore]
	public bool DelegationStateSpecified
	{
		get
		{
			return delegationStateFieldSpecified;
		}
		set
		{
			delegationStateFieldSpecified = value;
		}
	}

	[XmlElement(Order = 8)]
	public string Delegator
	{
		get
		{
			return delegatorField;
		}
		set
		{
			delegatorField = value;
		}
	}

	[XmlElement(Order = 9)]
	public DateTime DueDate
	{
		get
		{
			return dueDateField;
		}
		set
		{
			dueDateField = value;
		}
	}

	[XmlIgnore]
	public bool DueDateSpecified
	{
		get
		{
			return dueDateFieldSpecified;
		}
		set
		{
			dueDateFieldSpecified = value;
		}
	}

	[XmlElement(Order = 10)]
	public int IsAssignmentEditable
	{
		get
		{
			return isAssignmentEditableField;
		}
		set
		{
			isAssignmentEditableField = value;
		}
	}

	[XmlIgnore]
	public bool IsAssignmentEditableSpecified
	{
		get
		{
			return isAssignmentEditableFieldSpecified;
		}
		set
		{
			isAssignmentEditableFieldSpecified = value;
		}
	}

	[XmlElement(Order = 11)]
	public bool IsComplete
	{
		get
		{
			return isCompleteField;
		}
		set
		{
			isCompleteField = value;
		}
	}

	[XmlIgnore]
	public bool IsCompleteSpecified
	{
		get
		{
			return isCompleteFieldSpecified;
		}
		set
		{
			isCompleteFieldSpecified = value;
		}
	}

	[XmlElement(Order = 12)]
	public bool IsRecurring
	{
		get
		{
			return isRecurringField;
		}
		set
		{
			isRecurringField = value;
		}
	}

	[XmlIgnore]
	public bool IsRecurringSpecified
	{
		get
		{
			return isRecurringFieldSpecified;
		}
		set
		{
			isRecurringFieldSpecified = value;
		}
	}

	[XmlElement(Order = 13)]
	public bool IsTeamTask
	{
		get
		{
			return isTeamTaskField;
		}
		set
		{
			isTeamTaskField = value;
		}
	}

	[XmlIgnore]
	public bool IsTeamTaskSpecified
	{
		get
		{
			return isTeamTaskFieldSpecified;
		}
		set
		{
			isTeamTaskFieldSpecified = value;
		}
	}

	[XmlElement(Order = 14)]
	public string Mileage
	{
		get
		{
			return mileageField;
		}
		set
		{
			mileageField = value;
		}
	}

	[XmlElement(Order = 15)]
	public string Owner
	{
		get
		{
			return ownerField;
		}
		set
		{
			ownerField = value;
		}
	}

	[XmlElement(Order = 16)]
	public double PercentComplete
	{
		get
		{
			return percentCompleteField;
		}
		set
		{
			percentCompleteField = value;
		}
	}

	[XmlIgnore]
	public bool PercentCompleteSpecified
	{
		get
		{
			return percentCompleteFieldSpecified;
		}
		set
		{
			percentCompleteFieldSpecified = value;
		}
	}

	[XmlElement(Order = 17)]
	public TaskRecurrenceType Recurrence
	{
		get
		{
			return recurrenceField;
		}
		set
		{
			recurrenceField = value;
		}
	}

	[XmlElement(Order = 18)]
	public DateTime StartDate
	{
		get
		{
			return startDateField;
		}
		set
		{
			startDateField = value;
		}
	}

	[XmlIgnore]
	public bool StartDateSpecified
	{
		get
		{
			return startDateFieldSpecified;
		}
		set
		{
			startDateFieldSpecified = value;
		}
	}

	[XmlElement(Order = 19)]
	public TaskStatusType Status
	{
		get
		{
			return statusField;
		}
		set
		{
			statusField = value;
		}
	}

	[XmlIgnore]
	public bool StatusSpecified
	{
		get
		{
			return statusFieldSpecified;
		}
		set
		{
			statusFieldSpecified = value;
		}
	}

	[XmlElement(Order = 20)]
	public string StatusDescription
	{
		get
		{
			return statusDescriptionField;
		}
		set
		{
			statusDescriptionField = value;
		}
	}

	[XmlElement(Order = 21)]
	public int TotalWork
	{
		get
		{
			return totalWorkField;
		}
		set
		{
			totalWorkField = value;
		}
	}

	[XmlIgnore]
	public bool TotalWorkSpecified
	{
		get
		{
			return totalWorkFieldSpecified;
		}
		set
		{
			totalWorkFieldSpecified = value;
		}
	}
}
