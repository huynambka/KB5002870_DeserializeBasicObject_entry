using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C3 RID: 13763
	[KnownType(typeof(InvalidMetadataPropertyExceptionState))]
	[KnownType(typeof(ExceededMetadataObjectLimitExceptionState))]
	[KnownType(typeof(ConcurrentModificationExceptionState))]
	[KnownType(typeof(DuplicateMetadataObjectExceptionState))]
	[DataContract(Name = "MetadataException", Namespace = "Microsoft.BusinessData.SharePoint")]
	[KnownType(typeof(MetadataObjectNotFoundExceptionState))]
	[KnownType(typeof(InvalidMetadataObjectExceptionState))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class MetadataExceptionState
	{
		// Token: 0x1700A43B RID: 42043
		// (get) Token: 0x0601FFE4 RID: 131044 RVA: 0x00B15E9A File Offset: 0x00B1409A
		// (set) Token: 0x0601FFE5 RID: 131045 RVA: 0x00B15EA2 File Offset: 0x00B140A2
		public bool ExplicitMessage
		{
			get
			{
				return this.explicitMessage;
			}
			set
			{
				this.explicitMessage = value;
			}
		}

		// Token: 0x1700A43C RID: 42044
		// (get) Token: 0x0601FFE6 RID: 131046 RVA: 0x00B15EAB File Offset: 0x00B140AB
		// (set) Token: 0x0601FFE7 RID: 131047 RVA: 0x00B15EB3 File Offset: 0x00B140B3
		public string MetadataObjectTypeName
		{
			get
			{
				return this.metadataObjectTypeName;
			}
			set
			{
				this.metadataObjectTypeName = value;
			}
		}

		// Token: 0x1700A43D RID: 42045
		// (get) Token: 0x0601FFE8 RID: 131048 RVA: 0x00B15EBC File Offset: 0x00B140BC
		// (set) Token: 0x0601FFE9 RID: 131049 RVA: 0x00B15EC4 File Offset: 0x00B140C4
		public string ServerStackTrace
		{
			get
			{
				return this.serverStackTrace;
			}
			set
			{
				this.serverStackTrace = value;
			}
		}

		// Token: 0x1700A43E RID: 42046
		// (get) Token: 0x0601FFEA RID: 131050 RVA: 0x00B15ECD File Offset: 0x00B140CD
		// (set) Token: 0x0601FFEB RID: 131051 RVA: 0x00B15ED5 File Offset: 0x00B140D5
		public string InnerExceptionTypeFullName
		{
			get
			{
				return this.innerExceptionTypeFullName;
			}
			set
			{
				this.innerExceptionTypeFullName = value;
			}
		}

		// Token: 0x1700A43F RID: 42047
		// (get) Token: 0x0601FFEC RID: 131052 RVA: 0x00B15EDE File Offset: 0x00B140DE
		// (set) Token: 0x0601FFED RID: 131053 RVA: 0x00B15EE6 File Offset: 0x00B140E6
		public string InnerExceptionToStringed
		{
			get
			{
				return this.innerExceptionToStringed;
			}
			set
			{
				this.innerExceptionToStringed = value;
			}
		}

		// Token: 0x1700A440 RID: 42048
		// (get) Token: 0x0601FFEE RID: 131054 RVA: 0x00B15EEF File Offset: 0x00B140EF
		// (set) Token: 0x0601FFEF RID: 131055 RVA: 0x00B15EF7 File Offset: 0x00B140F7
		public string Message
		{
			get
			{
				return this.message;
			}
			set
			{
				this.message = value;
			}
		}

		// Token: 0x1700A441 RID: 42049
		// (get) Token: 0x0601FFF0 RID: 131056 RVA: 0x00B15F00 File Offset: 0x00B14100
		public virtual MetadataException ReconstructException
		{
			get
			{
				return new MetadataException(this);
			}
		}

		// Token: 0x0401A3D0 RID: 107472
		[DataMember]
		private bool explicitMessage;

		// Token: 0x0401A3D1 RID: 107473
		[DataMember]
		private string metadataObjectTypeName;

		// Token: 0x0401A3D2 RID: 107474
		[DataMember]
		private string serverStackTrace;

		// Token: 0x0401A3D3 RID: 107475
		[DataMember]
		private string innerExceptionTypeFullName;

		// Token: 0x0401A3D4 RID: 107476
		[DataMember]
		private string innerExceptionToStringed;

		// Token: 0x0401A3D5 RID: 107477
		[DataMember]
		private string message;
	}
}
