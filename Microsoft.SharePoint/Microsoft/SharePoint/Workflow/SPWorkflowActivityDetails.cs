using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024AC RID: 9388
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWorkflowActivityDetails
	{
		// Token: 0x17006DC4 RID: 28100
		// (get) Token: 0x06016F0A RID: 93962 RVA: 0x008BF9AE File Offset: 0x008BDBAE
		// (set) Token: 0x06016F0B RID: 93963 RVA: 0x008BF9B6 File Offset: 0x008BDBB6
		public string Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x17006DC5 RID: 28101
		// (get) Token: 0x06016F0C RID: 93964 RVA: 0x008BF9BF File Offset: 0x008BDBBF
		// (set) Token: 0x06016F0D RID: 93965 RVA: 0x008BF9C7 File Offset: 0x008BDBC7
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x17006DC6 RID: 28102
		// (get) Token: 0x06016F0E RID: 93966 RVA: 0x008BF9D0 File Offset: 0x008BDBD0
		// (set) Token: 0x06016F0F RID: 93967 RVA: 0x008BF9D8 File Offset: 0x008BDBD8
		public SPWorkflowActivityStatus Status
		{
			get
			{
				return this.m_status;
			}
			set
			{
				this.m_status = value;
			}
		}

		// Token: 0x17006DC7 RID: 28103
		// (get) Token: 0x06016F10 RID: 93968 RVA: 0x008BF9E1 File Offset: 0x008BDBE1
		// (set) Token: 0x06016F11 RID: 93969 RVA: 0x008BF9E9 File Offset: 0x008BDBE9
		public string ShapeId
		{
			get
			{
				return this.m_shapeId;
			}
			set
			{
				this.m_shapeId = value;
			}
		}

		// Token: 0x17006DC8 RID: 28104
		// (get) Token: 0x06016F12 RID: 93970 RVA: 0x008BF9F2 File Offset: 0x008BDBF2
		// (set) Token: 0x06016F13 RID: 93971 RVA: 0x008BF9FA File Offset: 0x008BDBFA
		public string ExtendedActivityDetails
		{
			get
			{
				return this.m_extendedActivityDetails;
			}
			set
			{
				this.m_extendedActivityDetails = value;
			}
		}

		// Token: 0x0400EEC7 RID: 61127
		private string m_type;

		// Token: 0x0400EEC8 RID: 61128
		private string m_name;

		// Token: 0x0400EEC9 RID: 61129
		private SPWorkflowActivityStatus m_status;

		// Token: 0x0400EECA RID: 61130
		private string m_shapeId;

		// Token: 0x0400EECB RID: 61131
		private string m_extendedActivityDetails;
	}
}
