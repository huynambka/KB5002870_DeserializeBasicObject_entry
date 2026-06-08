using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020015B7 RID: 5559
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPPrincipalManagementException : Exception
	{
		// Token: 0x0600E2CD RID: 58061 RVA: 0x0059560C File Offset: 0x0059380C
		public SPPrincipalManagementException()
		{
		}

		// Token: 0x0600E2CE RID: 58062 RVA: 0x00595614 File Offset: 0x00593814
		public SPPrincipalManagementException(string message)
			: base(message)
		{
		}

		// Token: 0x0600E2CF RID: 58063 RVA: 0x0059561D File Offset: 0x0059381D
		public SPPrincipalManagementException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600E2D0 RID: 58064 RVA: 0x00595627 File Offset: 0x00593827
		private SPPrincipalManagementException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_Detail = (SPPrincipalManagementExceptionDetail)info.GetInt32("Detail");
		}

		// Token: 0x0600E2D1 RID: 58065 RVA: 0x00595650 File Offset: 0x00593850
		internal SPPrincipalManagementException(SPPrincipalManagementExceptionDetail detail, Exception innerException, string message)
			: base(message, innerException)
		{
			this.m_Detail = detail;
		}

		// Token: 0x17004525 RID: 17701
		// (get) Token: 0x0600E2D2 RID: 58066 RVA: 0x00595661 File Offset: 0x00593861
		public SPPrincipalManagementExceptionDetail Detail
		{
			get
			{
				return this.m_Detail;
			}
		}

		// Token: 0x0600E2D3 RID: 58067 RVA: 0x00595669 File Offset: 0x00593869
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("Detail", (int)this.Detail);
		}

		// Token: 0x04008EC5 RID: 36549
		private const string DetailPropertyName = "Detail";

		// Token: 0x04008EC6 RID: 36550
		private SPPrincipalManagementExceptionDetail m_Detail;
	}
}
