using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D2 RID: 1490
	[DebuggerStepThrough]
	[DataContract(Name = "StrongAuthenticationDetails", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class StrongAuthenticationDetails : IExtensibleDataObject
	{
		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x0600369E RID: 13982 RVA: 0x001F919F File Offset: 0x001F739F
		// (set) Token: 0x0600369F RID: 13983 RVA: 0x001F91A7 File Offset: 0x001F73A7
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x060036A0 RID: 13984 RVA: 0x001F91B0 File Offset: 0x001F73B0
		// (set) Token: 0x060036A1 RID: 13985 RVA: 0x001F91B8 File Offset: 0x001F73B8
		[DataMember]
		public int[] AvailableMFAMethods
		{
			get
			{
				return this.AvailableMFAMethodsField;
			}
			set
			{
				this.AvailableMFAMethodsField = value;
			}
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x060036A2 RID: 13986 RVA: 0x001F91C1 File Offset: 0x001F73C1
		// (set) Token: 0x060036A3 RID: 13987 RVA: 0x001F91C9 File Offset: 0x001F73C9
		[DataMember]
		public bool BlockApplicationPassword
		{
			get
			{
				return this.BlockApplicationPasswordField;
			}
			set
			{
				this.BlockApplicationPasswordField = value;
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x060036A4 RID: 13988 RVA: 0x001F91D2 File Offset: 0x001F73D2
		// (set) Token: 0x060036A5 RID: 13989 RVA: 0x001F91DA File Offset: 0x001F73DA
		[DataMember]
		public string PhoneFactorId
		{
			get
			{
				return this.PhoneFactorIdField;
			}
			set
			{
				this.PhoneFactorIdField = value;
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x060036A6 RID: 13990 RVA: 0x001F91E3 File Offset: 0x001F73E3
		// (set) Token: 0x060036A7 RID: 13991 RVA: 0x001F91EB File Offset: 0x001F73EB
		[DataMember]
		public bool PinEnabled
		{
			get
			{
				return this.PinEnabledField;
			}
			set
			{
				this.PinEnabledField = value;
			}
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x060036A8 RID: 13992 RVA: 0x001F91F4 File Offset: 0x001F73F4
		// (set) Token: 0x060036A9 RID: 13993 RVA: 0x001F91FC File Offset: 0x001F73FC
		[DataMember]
		public int PinMinimumLength
		{
			get
			{
				return this.PinMinimumLengthField;
			}
			set
			{
				this.PinMinimumLengthField = value;
			}
		}

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x060036AA RID: 13994 RVA: 0x001F9205 File Offset: 0x001F7405
		// (set) Token: 0x060036AB RID: 13995 RVA: 0x001F920D File Offset: 0x001F740D
		[DataMember]
		public int RememberDevicesDurationDays
		{
			get
			{
				return this.RememberDevicesDurationDaysField;
			}
			set
			{
				this.RememberDevicesDurationDaysField = value;
			}
		}

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x060036AC RID: 13996 RVA: 0x001F9216 File Offset: 0x001F7416
		// (set) Token: 0x060036AD RID: 13997 RVA: 0x001F921E File Offset: 0x001F741E
		[DataMember]
		public bool RememberDevicesEnabled
		{
			get
			{
				return this.RememberDevicesEnabledField;
			}
			set
			{
				this.RememberDevicesEnabledField = value;
			}
		}

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x060036AE RID: 13998 RVA: 0x001F9227 File Offset: 0x001F7427
		// (set) Token: 0x060036AF RID: 13999 RVA: 0x001F922F File Offset: 0x001F742F
		[DataMember]
		public DateTime RememberDevicesUpdateTimestamp
		{
			get
			{
				return this.RememberDevicesUpdateTimestampField;
			}
			set
			{
				this.RememberDevicesUpdateTimestampField = value;
			}
		}

		// Token: 0x0400257C RID: 9596
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400257D RID: 9597
		private int[] AvailableMFAMethodsField;

		// Token: 0x0400257E RID: 9598
		private bool BlockApplicationPasswordField;

		// Token: 0x0400257F RID: 9599
		private string PhoneFactorIdField;

		// Token: 0x04002580 RID: 9600
		private bool PinEnabledField;

		// Token: 0x04002581 RID: 9601
		private int PinMinimumLengthField;

		// Token: 0x04002582 RID: 9602
		private int RememberDevicesDurationDaysField;

		// Token: 0x04002583 RID: 9603
		private bool RememberDevicesEnabledField;

		// Token: 0x04002584 RID: 9604
		private DateTime RememberDevicesUpdateTimestampField;
	}
}
