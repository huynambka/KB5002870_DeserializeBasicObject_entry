using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001804 RID: 6148
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPDeploymentErrorEventArgs : EventArgs
	{
		// Token: 0x0600FE24 RID: 65060 RVA: 0x006400A5 File Offset: 0x0063E2A5
		public SPDeploymentErrorEventArgs(SPDeploymentErrorType errorType, SPDeploymentObject deployObject, string errorMessage, string recommendation)
		{
			this.m_errorType = errorType;
			this.m_deployObject = deployObject;
			this.m_errorMessage = errorMessage;
			this.m_recommendation = recommendation;
		}

		// Token: 0x17004DF0 RID: 19952
		// (get) Token: 0x0600FE25 RID: 65061 RVA: 0x006400CA File Offset: 0x0063E2CA
		public SPDeploymentErrorType ErrorType
		{
			get
			{
				return this.m_errorType;
			}
		}

		// Token: 0x17004DF1 RID: 19953
		// (get) Token: 0x0600FE26 RID: 65062 RVA: 0x006400D2 File Offset: 0x0063E2D2
		public SPDeploymentObject DeploymentObject
		{
			get
			{
				return this.m_deployObject;
			}
		}

		// Token: 0x17004DF2 RID: 19954
		// (get) Token: 0x0600FE27 RID: 65063 RVA: 0x006400DA File Offset: 0x0063E2DA
		public string ErrorMessage
		{
			get
			{
				return this.m_errorMessage;
			}
		}

		// Token: 0x17004DF3 RID: 19955
		// (get) Token: 0x0600FE28 RID: 65064 RVA: 0x006400E2 File Offset: 0x0063E2E2
		public string Recommendation
		{
			get
			{
				return this.m_recommendation;
			}
		}

		// Token: 0x04009CAD RID: 40109
		private SPDeploymentErrorType m_errorType;

		// Token: 0x04009CAE RID: 40110
		private SPDeploymentObject m_deployObject;

		// Token: 0x04009CAF RID: 40111
		private string m_errorMessage;

		// Token: 0x04009CB0 RID: 40112
		private string m_recommendation;
	}
}
