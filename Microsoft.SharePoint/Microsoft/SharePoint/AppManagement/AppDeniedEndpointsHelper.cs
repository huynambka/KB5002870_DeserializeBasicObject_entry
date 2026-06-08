using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003898 RID: 14488
	internal class AppDeniedEndpointsHelper
	{
		// Token: 0x060218A9 RID: 137385 RVA: 0x00BB1B05 File Offset: 0x00BAFD05
		public AppDeniedEndpointsHelper(List<string> appDeniedEndpoints)
		{
			if (appDeniedEndpoints == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1976156U, ULSCat.msoulscat_WSS_AppManagement, "appDeniedEndpoints", typeof(ArgumentNullException));
			}
			this.m_appDeniedEndpoints = appDeniedEndpoints;
		}

		// Token: 0x060218AA RID: 137386 RVA: 0x00BB1B38 File Offset: 0x00BAFD38
		public void Add(string endpoint)
		{
			if (string.IsNullOrEmpty(endpoint))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1976157U, ULSCat.msoulscat_WSS_AppManagement, "endpoint", typeof(ArgumentNullException));
			}
			string text = null;
			if (!this.Find(endpoint, out text))
			{
				this.m_appDeniedEndpoints.Add(text);
				ULS.SendTraceTag(1976158U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Added app denied endpoint {0}", new object[] { text });
			}
		}

		// Token: 0x060218AB RID: 137387 RVA: 0x00BB1BA8 File Offset: 0x00BAFDA8
		public void Remove(string endpoint)
		{
			if (string.IsNullOrEmpty(endpoint))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1976159U, ULSCat.msoulscat_WSS_AppManagement, "endpoint", typeof(ArgumentNullException));
			}
			string text = null;
			if (this.Find(endpoint, out text))
			{
				this.m_appDeniedEndpoints.Remove(text);
				ULS.SendTraceTag(1976160U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Removed app denied endpoint {0}", new object[] { text });
			}
		}

		// Token: 0x060218AC RID: 137388 RVA: 0x00BB1C18 File Offset: 0x00BAFE18
		public bool Contains(string endpoint)
		{
			if (string.IsNullOrEmpty(endpoint))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1976161U, ULSCat.msoulscat_WSS_AppManagement, "endpoint", typeof(ArgumentNullException));
			}
			string text = null;
			return this.Find(endpoint, out text);
		}

		// Token: 0x060218AD RID: 137389 RVA: 0x00BB1C56 File Offset: 0x00BAFE56
		public void Clear()
		{
			this.m_appDeniedEndpoints.Clear();
			ULS.SendTraceTag(1976162U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "All app denied endpoints have been removed.");
		}

		// Token: 0x060218AE RID: 137390 RVA: 0x00BB1C7C File Offset: 0x00BAFE7C
		public List<string> Copy()
		{
			List<string> list = new List<string>();
			foreach (string text in this.m_appDeniedEndpoints)
			{
				list.Add(text);
			}
			return list;
		}

		// Token: 0x060218AF RID: 137391 RVA: 0x00BB1CD8 File Offset: 0x00BAFED8
		private bool Find(string endpoint, out string endpointFormatted)
		{
			endpointFormatted = endpoint.ToUpperInvariant();
			foreach (string text in this.m_appDeniedEndpoints)
			{
				if (string.Compare(text, endpointFormatted, StringComparison.Ordinal) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0401B081 RID: 110721
		private List<string> m_appDeniedEndpoints;
	}
}
