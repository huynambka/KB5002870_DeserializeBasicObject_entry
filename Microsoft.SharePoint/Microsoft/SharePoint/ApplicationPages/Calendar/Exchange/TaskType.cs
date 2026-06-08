using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E15 RID: 3605
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class TaskType : ItemType
	{
		// Token: 0x17002EBA RID: 11962
		// (get) Token: 0x06009A24 RID: 39460 RVA: 0x0040A398 File Offset: 0x00408598
		// (set) Token: 0x06009A25 RID: 39461 RVA: 0x0040A3A0 File Offset: 0x004085A0
		[XmlElement(Order = 0)]
		public int ActualWork
		{
			get
			{
				return this.actualWorkField;
			}
			set
			{
				this.actualWorkField = value;
			}
		}

		// Token: 0x17002EBB RID: 11963
		// (get) Token: 0x06009A26 RID: 39462 RVA: 0x0040A3A9 File Offset: 0x004085A9
		// (set) Token: 0x06009A27 RID: 39463 RVA: 0x0040A3B1 File Offset: 0x004085B1
		[XmlIgnore]
		public bool ActualWorkSpecified
		{
			get
			{
				return this.actualWorkFieldSpecified;
			}
			set
			{
				this.actualWorkFieldSpecified = value;
			}
		}

		// Token: 0x17002EBC RID: 11964
		// (get) Token: 0x06009A28 RID: 39464 RVA: 0x0040A3BA File Offset: 0x004085BA
		// (set) Token: 0x06009A29 RID: 39465 RVA: 0x0040A3C2 File Offset: 0x004085C2
		[XmlElement(Order = 1)]
		public DateTime AssignedTime
		{
			get
			{
				return this.assignedTimeField;
			}
			set
			{
				this.assignedTimeField = value;
			}
		}

		// Token: 0x17002EBD RID: 11965
		// (get) Token: 0x06009A2A RID: 39466 RVA: 0x0040A3CB File Offset: 0x004085CB
		// (set) Token: 0x06009A2B RID: 39467 RVA: 0x0040A3D3 File Offset: 0x004085D3
		[XmlIgnore]
		public bool AssignedTimeSpecified
		{
			get
			{
				return this.assignedTimeFieldSpecified;
			}
			set
			{
				this.assignedTimeFieldSpecified = value;
			}
		}

		// Token: 0x17002EBE RID: 11966
		// (get) Token: 0x06009A2C RID: 39468 RVA: 0x0040A3DC File Offset: 0x004085DC
		// (set) Token: 0x06009A2D RID: 39469 RVA: 0x0040A3E4 File Offset: 0x004085E4
		[XmlElement(Order = 2)]
		public string BillingInformation
		{
			get
			{
				return this.billingInformationField;
			}
			set
			{
				this.billingInformationField = value;
			}
		}

		// Token: 0x17002EBF RID: 11967
		// (get) Token: 0x06009A2E RID: 39470 RVA: 0x0040A3ED File Offset: 0x004085ED
		// (set) Token: 0x06009A2F RID: 39471 RVA: 0x0040A3F5 File Offset: 0x004085F5
		[XmlElement(Order = 3)]
		public int ChangeCount
		{
			get
			{
				return this.changeCountField;
			}
			set
			{
				this.changeCountField = value;
			}
		}

		// Token: 0x17002EC0 RID: 11968
		// (get) Token: 0x06009A30 RID: 39472 RVA: 0x0040A3FE File Offset: 0x004085FE
		// (set) Token: 0x06009A31 RID: 39473 RVA: 0x0040A406 File Offset: 0x00408606
		[XmlIgnore]
		public bool ChangeCountSpecified
		{
			get
			{
				return this.changeCountFieldSpecified;
			}
			set
			{
				this.changeCountFieldSpecified = value;
			}
		}

		// Token: 0x17002EC1 RID: 11969
		// (get) Token: 0x06009A32 RID: 39474 RVA: 0x0040A40F File Offset: 0x0040860F
		// (set) Token: 0x06009A33 RID: 39475 RVA: 0x0040A417 File Offset: 0x00408617
		[XmlArray(Order = 4)]
		[XmlArrayItem("String", IsNullable = false)]
		public string[] Companies
		{
			get
			{
				return this.companiesField;
			}
			set
			{
				this.companiesField = value;
			}
		}

		// Token: 0x17002EC2 RID: 11970
		// (get) Token: 0x06009A34 RID: 39476 RVA: 0x0040A420 File Offset: 0x00408620
		// (set) Token: 0x06009A35 RID: 39477 RVA: 0x0040A428 File Offset: 0x00408628
		[XmlElement(Order = 5)]
		public DateTime CompleteDate
		{
			get
			{
				return this.completeDateField;
			}
			set
			{
				this.completeDateField = value;
			}
		}

		// Token: 0x17002EC3 RID: 11971
		// (get) Token: 0x06009A36 RID: 39478 RVA: 0x0040A431 File Offset: 0x00408631
		// (set) Token: 0x06009A37 RID: 39479 RVA: 0x0040A439 File Offset: 0x00408639
		[XmlIgnore]
		public bool CompleteDateSpecified
		{
			get
			{
				return this.completeDateFieldSpecified;
			}
			set
			{
				this.completeDateFieldSpecified = value;
			}
		}

		// Token: 0x17002EC4 RID: 11972
		// (get) Token: 0x06009A38 RID: 39480 RVA: 0x0040A442 File Offset: 0x00408642
		// (set) Token: 0x06009A39 RID: 39481 RVA: 0x0040A44A File Offset: 0x0040864A
		[XmlArrayItem("String", IsNullable = false)]
		[XmlArray(Order = 6)]
		public string[] Contacts
		{
			get
			{
				return this.contactsField;
			}
			set
			{
				this.contactsField = value;
			}
		}

		// Token: 0x17002EC5 RID: 11973
		// (get) Token: 0x06009A3A RID: 39482 RVA: 0x0040A453 File Offset: 0x00408653
		// (set) Token: 0x06009A3B RID: 39483 RVA: 0x0040A45B File Offset: 0x0040865B
		[XmlElement(Order = 7)]
		public TaskDelegateStateType DelegationState
		{
			get
			{
				return this.delegationStateField;
			}
			set
			{
				this.delegationStateField = value;
			}
		}

		// Token: 0x17002EC6 RID: 11974
		// (get) Token: 0x06009A3C RID: 39484 RVA: 0x0040A464 File Offset: 0x00408664
		// (set) Token: 0x06009A3D RID: 39485 RVA: 0x0040A46C File Offset: 0x0040866C
		[XmlIgnore]
		public bool DelegationStateSpecified
		{
			get
			{
				return this.delegationStateFieldSpecified;
			}
			set
			{
				this.delegationStateFieldSpecified = value;
			}
		}

		// Token: 0x17002EC7 RID: 11975
		// (get) Token: 0x06009A3E RID: 39486 RVA: 0x0040A475 File Offset: 0x00408675
		// (set) Token: 0x06009A3F RID: 39487 RVA: 0x0040A47D File Offset: 0x0040867D
		[XmlElement(Order = 8)]
		public string Delegator
		{
			get
			{
				return this.delegatorField;
			}
			set
			{
				this.delegatorField = value;
			}
		}

		// Token: 0x17002EC8 RID: 11976
		// (get) Token: 0x06009A40 RID: 39488 RVA: 0x0040A486 File Offset: 0x00408686
		// (set) Token: 0x06009A41 RID: 39489 RVA: 0x0040A48E File Offset: 0x0040868E
		[XmlElement(Order = 9)]
		public DateTime DueDate
		{
			get
			{
				return this.dueDateField;
			}
			set
			{
				this.dueDateField = value;
			}
		}

		// Token: 0x17002EC9 RID: 11977
		// (get) Token: 0x06009A42 RID: 39490 RVA: 0x0040A497 File Offset: 0x00408697
		// (set) Token: 0x06009A43 RID: 39491 RVA: 0x0040A49F File Offset: 0x0040869F
		[XmlIgnore]
		public bool DueDateSpecified
		{
			get
			{
				return this.dueDateFieldSpecified;
			}
			set
			{
				this.dueDateFieldSpecified = value;
			}
		}

		// Token: 0x17002ECA RID: 11978
		// (get) Token: 0x06009A44 RID: 39492 RVA: 0x0040A4A8 File Offset: 0x004086A8
		// (set) Token: 0x06009A45 RID: 39493 RVA: 0x0040A4B0 File Offset: 0x004086B0
		[XmlElement(Order = 10)]
		public int IsAssignmentEditable
		{
			get
			{
				return this.isAssignmentEditableField;
			}
			set
			{
				this.isAssignmentEditableField = value;
			}
		}

		// Token: 0x17002ECB RID: 11979
		// (get) Token: 0x06009A46 RID: 39494 RVA: 0x0040A4B9 File Offset: 0x004086B9
		// (set) Token: 0x06009A47 RID: 39495 RVA: 0x0040A4C1 File Offset: 0x004086C1
		[XmlIgnore]
		public bool IsAssignmentEditableSpecified
		{
			get
			{
				return this.isAssignmentEditableFieldSpecified;
			}
			set
			{
				this.isAssignmentEditableFieldSpecified = value;
			}
		}

		// Token: 0x17002ECC RID: 11980
		// (get) Token: 0x06009A48 RID: 39496 RVA: 0x0040A4CA File Offset: 0x004086CA
		// (set) Token: 0x06009A49 RID: 39497 RVA: 0x0040A4D2 File Offset: 0x004086D2
		[XmlElement(Order = 11)]
		public bool IsComplete
		{
			get
			{
				return this.isCompleteField;
			}
			set
			{
				this.isCompleteField = value;
			}
		}

		// Token: 0x17002ECD RID: 11981
		// (get) Token: 0x06009A4A RID: 39498 RVA: 0x0040A4DB File Offset: 0x004086DB
		// (set) Token: 0x06009A4B RID: 39499 RVA: 0x0040A4E3 File Offset: 0x004086E3
		[XmlIgnore]
		public bool IsCompleteSpecified
		{
			get
			{
				return this.isCompleteFieldSpecified;
			}
			set
			{
				this.isCompleteFieldSpecified = value;
			}
		}

		// Token: 0x17002ECE RID: 11982
		// (get) Token: 0x06009A4C RID: 39500 RVA: 0x0040A4EC File Offset: 0x004086EC
		// (set) Token: 0x06009A4D RID: 39501 RVA: 0x0040A4F4 File Offset: 0x004086F4
		[XmlElement(Order = 12)]
		public bool IsRecurring
		{
			get
			{
				return this.isRecurringField;
			}
			set
			{
				this.isRecurringField = value;
			}
		}

		// Token: 0x17002ECF RID: 11983
		// (get) Token: 0x06009A4E RID: 39502 RVA: 0x0040A4FD File Offset: 0x004086FD
		// (set) Token: 0x06009A4F RID: 39503 RVA: 0x0040A505 File Offset: 0x00408705
		[XmlIgnore]
		public bool IsRecurringSpecified
		{
			get
			{
				return this.isRecurringFieldSpecified;
			}
			set
			{
				this.isRecurringFieldSpecified = value;
			}
		}

		// Token: 0x17002ED0 RID: 11984
		// (get) Token: 0x06009A50 RID: 39504 RVA: 0x0040A50E File Offset: 0x0040870E
		// (set) Token: 0x06009A51 RID: 39505 RVA: 0x0040A516 File Offset: 0x00408716
		[XmlElement(Order = 13)]
		public bool IsTeamTask
		{
			get
			{
				return this.isTeamTaskField;
			}
			set
			{
				this.isTeamTaskField = value;
			}
		}

		// Token: 0x17002ED1 RID: 11985
		// (get) Token: 0x06009A52 RID: 39506 RVA: 0x0040A51F File Offset: 0x0040871F
		// (set) Token: 0x06009A53 RID: 39507 RVA: 0x0040A527 File Offset: 0x00408727
		[XmlIgnore]
		public bool IsTeamTaskSpecified
		{
			get
			{
				return this.isTeamTaskFieldSpecified;
			}
			set
			{
				this.isTeamTaskFieldSpecified = value;
			}
		}

		// Token: 0x17002ED2 RID: 11986
		// (get) Token: 0x06009A54 RID: 39508 RVA: 0x0040A530 File Offset: 0x00408730
		// (set) Token: 0x06009A55 RID: 39509 RVA: 0x0040A538 File Offset: 0x00408738
		[XmlElement(Order = 14)]
		public string Mileage
		{
			get
			{
				return this.mileageField;
			}
			set
			{
				this.mileageField = value;
			}
		}

		// Token: 0x17002ED3 RID: 11987
		// (get) Token: 0x06009A56 RID: 39510 RVA: 0x0040A541 File Offset: 0x00408741
		// (set) Token: 0x06009A57 RID: 39511 RVA: 0x0040A549 File Offset: 0x00408749
		[XmlElement(Order = 15)]
		public string Owner
		{
			get
			{
				return this.ownerField;
			}
			set
			{
				this.ownerField = value;
			}
		}

		// Token: 0x17002ED4 RID: 11988
		// (get) Token: 0x06009A58 RID: 39512 RVA: 0x0040A552 File Offset: 0x00408752
		// (set) Token: 0x06009A59 RID: 39513 RVA: 0x0040A55A File Offset: 0x0040875A
		[XmlElement(Order = 16)]
		public double PercentComplete
		{
			get
			{
				return this.percentCompleteField;
			}
			set
			{
				this.percentCompleteField = value;
			}
		}

		// Token: 0x17002ED5 RID: 11989
		// (get) Token: 0x06009A5A RID: 39514 RVA: 0x0040A563 File Offset: 0x00408763
		// (set) Token: 0x06009A5B RID: 39515 RVA: 0x0040A56B File Offset: 0x0040876B
		[XmlIgnore]
		public bool PercentCompleteSpecified
		{
			get
			{
				return this.percentCompleteFieldSpecified;
			}
			set
			{
				this.percentCompleteFieldSpecified = value;
			}
		}

		// Token: 0x17002ED6 RID: 11990
		// (get) Token: 0x06009A5C RID: 39516 RVA: 0x0040A574 File Offset: 0x00408774
		// (set) Token: 0x06009A5D RID: 39517 RVA: 0x0040A57C File Offset: 0x0040877C
		[XmlElement(Order = 17)]
		public TaskRecurrenceType Recurrence
		{
			get
			{
				return this.recurrenceField;
			}
			set
			{
				this.recurrenceField = value;
			}
		}

		// Token: 0x17002ED7 RID: 11991
		// (get) Token: 0x06009A5E RID: 39518 RVA: 0x0040A585 File Offset: 0x00408785
		// (set) Token: 0x06009A5F RID: 39519 RVA: 0x0040A58D File Offset: 0x0040878D
		[XmlElement(Order = 18)]
		public DateTime StartDate
		{
			get
			{
				return this.startDateField;
			}
			set
			{
				this.startDateField = value;
			}
		}

		// Token: 0x17002ED8 RID: 11992
		// (get) Token: 0x06009A60 RID: 39520 RVA: 0x0040A596 File Offset: 0x00408796
		// (set) Token: 0x06009A61 RID: 39521 RVA: 0x0040A59E File Offset: 0x0040879E
		[XmlIgnore]
		public bool StartDateSpecified
		{
			get
			{
				return this.startDateFieldSpecified;
			}
			set
			{
				this.startDateFieldSpecified = value;
			}
		}

		// Token: 0x17002ED9 RID: 11993
		// (get) Token: 0x06009A62 RID: 39522 RVA: 0x0040A5A7 File Offset: 0x004087A7
		// (set) Token: 0x06009A63 RID: 39523 RVA: 0x0040A5AF File Offset: 0x004087AF
		[XmlElement(Order = 19)]
		public TaskStatusType Status
		{
			get
			{
				return this.statusField;
			}
			set
			{
				this.statusField = value;
			}
		}

		// Token: 0x17002EDA RID: 11994
		// (get) Token: 0x06009A64 RID: 39524 RVA: 0x0040A5B8 File Offset: 0x004087B8
		// (set) Token: 0x06009A65 RID: 39525 RVA: 0x0040A5C0 File Offset: 0x004087C0
		[XmlIgnore]
		public bool StatusSpecified
		{
			get
			{
				return this.statusFieldSpecified;
			}
			set
			{
				this.statusFieldSpecified = value;
			}
		}

		// Token: 0x17002EDB RID: 11995
		// (get) Token: 0x06009A66 RID: 39526 RVA: 0x0040A5C9 File Offset: 0x004087C9
		// (set) Token: 0x06009A67 RID: 39527 RVA: 0x0040A5D1 File Offset: 0x004087D1
		[XmlElement(Order = 20)]
		public string StatusDescription
		{
			get
			{
				return this.statusDescriptionField;
			}
			set
			{
				this.statusDescriptionField = value;
			}
		}

		// Token: 0x17002EDC RID: 11996
		// (get) Token: 0x06009A68 RID: 39528 RVA: 0x0040A5DA File Offset: 0x004087DA
		// (set) Token: 0x06009A69 RID: 39529 RVA: 0x0040A5E2 File Offset: 0x004087E2
		[XmlElement(Order = 21)]
		public int TotalWork
		{
			get
			{
				return this.totalWorkField;
			}
			set
			{
				this.totalWorkField = value;
			}
		}

		// Token: 0x17002EDD RID: 11997
		// (get) Token: 0x06009A6A RID: 39530 RVA: 0x0040A5EB File Offset: 0x004087EB
		// (set) Token: 0x06009A6B RID: 39531 RVA: 0x0040A5F3 File Offset: 0x004087F3
		[XmlIgnore]
		public bool TotalWorkSpecified
		{
			get
			{
				return this.totalWorkFieldSpecified;
			}
			set
			{
				this.totalWorkFieldSpecified = value;
			}
		}

		// Token: 0x0400573F RID: 22335
		private int actualWorkField;

		// Token: 0x04005740 RID: 22336
		private bool actualWorkFieldSpecified;

		// Token: 0x04005741 RID: 22337
		private DateTime assignedTimeField;

		// Token: 0x04005742 RID: 22338
		private bool assignedTimeFieldSpecified;

		// Token: 0x04005743 RID: 22339
		private string billingInformationField;

		// Token: 0x04005744 RID: 22340
		private int changeCountField;

		// Token: 0x04005745 RID: 22341
		private bool changeCountFieldSpecified;

		// Token: 0x04005746 RID: 22342
		private string[] companiesField;

		// Token: 0x04005747 RID: 22343
		private DateTime completeDateField;

		// Token: 0x04005748 RID: 22344
		private bool completeDateFieldSpecified;

		// Token: 0x04005749 RID: 22345
		private string[] contactsField;

		// Token: 0x0400574A RID: 22346
		private TaskDelegateStateType delegationStateField;

		// Token: 0x0400574B RID: 22347
		private bool delegationStateFieldSpecified;

		// Token: 0x0400574C RID: 22348
		private string delegatorField;

		// Token: 0x0400574D RID: 22349
		private DateTime dueDateField;

		// Token: 0x0400574E RID: 22350
		private bool dueDateFieldSpecified;

		// Token: 0x0400574F RID: 22351
		private int isAssignmentEditableField;

		// Token: 0x04005750 RID: 22352
		private bool isAssignmentEditableFieldSpecified;

		// Token: 0x04005751 RID: 22353
		private bool isCompleteField;

		// Token: 0x04005752 RID: 22354
		private bool isCompleteFieldSpecified;

		// Token: 0x04005753 RID: 22355
		private bool isRecurringField;

		// Token: 0x04005754 RID: 22356
		private bool isRecurringFieldSpecified;

		// Token: 0x04005755 RID: 22357
		private bool isTeamTaskField;

		// Token: 0x04005756 RID: 22358
		private bool isTeamTaskFieldSpecified;

		// Token: 0x04005757 RID: 22359
		private string mileageField;

		// Token: 0x04005758 RID: 22360
		private string ownerField;

		// Token: 0x04005759 RID: 22361
		private double percentCompleteField;

		// Token: 0x0400575A RID: 22362
		private bool percentCompleteFieldSpecified;

		// Token: 0x0400575B RID: 22363
		private TaskRecurrenceType recurrenceField;

		// Token: 0x0400575C RID: 22364
		private DateTime startDateField;

		// Token: 0x0400575D RID: 22365
		private bool startDateFieldSpecified;

		// Token: 0x0400575E RID: 22366
		private TaskStatusType statusField;

		// Token: 0x0400575F RID: 22367
		private bool statusFieldSpecified;

		// Token: 0x04005760 RID: 22368
		private string statusDescriptionField;

		// Token: 0x04005761 RID: 22369
		private int totalWorkField;

		// Token: 0x04005762 RID: 22370
		private bool totalWorkFieldSpecified;
	}
}
