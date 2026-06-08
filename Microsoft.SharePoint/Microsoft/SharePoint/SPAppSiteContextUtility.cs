using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020006CB RID: 1739
	[ClientCallableType(ServerTypeId = "D6CBDC41-0A1E-4711-BB3B-69D81746A39B", Name = "AppSiteContextUtility")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPAppSiteContextUtility
	{
		// Token: 0x0600441D RID: 17437 RVA: 0x0021AC30 File Offset: 0x00218E30
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public static List<SPAppSiteContext> GetAppSiteContextCollection()
		{
			List<SPAppSiteContext> list = null;
			Guid subscriptionId = SPAppSiteContextUtility.GetSubscriptionId();
			Guid productId = SPAppSiteContextUtility.GetProductId();
			string userIdentity = SPAppSiteContextUtility.GetUserIdentity();
			ULS.SendTraceTag(9299220U, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetAppSiteContextCollection(): subscriptionId = {0}, productId = {1}, userIdentity {2} null.", new object[]
			{
				subscriptionId,
				productId,
				(userIdentity == null) ? "is" : "is not"
			});
			if (productId != Guid.Empty && userIdentity != null)
			{
				byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(subscriptionId, AppManagementDataSetType.AppSiteContexts, productId);
				AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
				using (new SPServiceContextScope(SPServiceContext.Current))
				{
					string text = null;
					try
					{
						text = proxy.GetAppSiteContexts(array, userIdentity);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(9299221U, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.High, "GetAppSiteContexts failed.  {0}", new object[] { ex.ToString() });
					}
					if (text != null)
					{
						try
						{
							SPAppSiteContexts dataContractObjectFromXmlString = SPUtilityInternal.GetDataContractObjectFromXmlString<SPAppSiteContexts>(text);
							list = dataContractObjectFromXmlString.SiteContexts;
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(9299222U, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.High, "SPAppSiteContexts deserialization failed.  Exception: [{0}].  Site contexts XML: [{1}].", new object[]
							{
								ex2.ToString(),
								text
							});
						}
					}
				}
			}
			if (list == null)
			{
				list = new List<SPAppSiteContext>();
			}
			return list;
		}

		// Token: 0x0600441E RID: 17438 RVA: 0x0021AD9C File Offset: 0x00218F9C
		private static Guid GetSubscriptionId()
		{
			Guid guid = Guid.Empty;
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (spserviceContext != null)
			{
				guid = spserviceContext.SiteSubscriptionId.Id;
			}
			else
			{
				ULS.SendTraceTag(9299223U, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetSubscriptionId(): The current SPServiceContext is null.");
			}
			return guid;
		}

		// Token: 0x0600441F RID: 17439 RVA: 0x0021ADE4 File Offset: 0x00218FE4
		private static Guid GetProductId()
		{
			Guid guid = Guid.Empty;
			SPAppRequestContext spappRequestContext = SPAppRequestContext.Current;
			if (spappRequestContext != null)
			{
				string appIdentifier = spappRequestContext.AppIdentifier;
				AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
				SPAppAttributionData appAttributionData = proxy.GetAppAttributionData(appIdentifier, CultureInfo.CurrentUICulture);
				if (appAttributionData != null && appAttributionData.AppInstanceMetadata != null)
				{
					guid = appAttributionData.AppInstanceMetadata.ProductId;
				}
				else
				{
					ULS.SendTraceTag(9299224U, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetProductId(): No AppInstanceMetadata.");
				}
			}
			else
			{
				ULS.SendTraceTag(9299225U, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetProductId(): The current SPAppRequestContext is null.");
			}
			return guid;
		}

		// Token: 0x06004420 RID: 17440 RVA: 0x0021AE6C File Offset: 0x0021906C
		private static string GetUserIdentity()
		{
			string text = null;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && httpContext.User != null && httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated)
			{
				IClaimsIdentity claimsIdentity = httpContext.User.Identity as IClaimsIdentity;
				if (claimsIdentity != null)
				{
					text = claimsIdentity.Name;
				}
				else
				{
					ULS.SendTraceTag(9299226U, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetUserIdentity(): The user identity is not a IClaimsIdentity.");
				}
			}
			else
			{
				ULS.SendTraceTag(9299227U, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetUserIdentity(): The HttpContext does not have an authenticated user.");
			}
			return text;
		}
	}
}
