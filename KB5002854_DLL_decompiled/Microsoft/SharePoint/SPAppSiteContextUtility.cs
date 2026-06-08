using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "D6CBDC41-0A1E-4711-BB3B-69D81746A39B", Name = "AppSiteContextUtility")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPAppSiteContextUtility
{
	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static List<SPAppSiteContext> GetAppSiteContextCollection()
	{
		List<SPAppSiteContext> list = null;
		Guid subscriptionId = GetSubscriptionId();
		Guid productId = GetProductId();
		string userIdentity = GetUserIdentity();
		ULS.SendTraceTag(9299220u, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetAppSiteContextCollection(): subscriptionId = {0}, productId = {1}, userIdentity {2} null.", subscriptionId, productId, (userIdentity == null) ? "is" : "is not");
		if (productId != Guid.Empty && userIdentity != null)
		{
			byte[] compositePartitionKey = AppManagementServiceDatabase.GenerateCompositeKey(subscriptionId, AppManagementDataSetType.AppSiteContexts, productId);
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			using (new SPServiceContextScope(SPServiceContext.Current))
			{
				string text = null;
				try
				{
					text = proxy.GetAppSiteContexts(compositePartitionKey, userIdentity);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(9299221u, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.High, "GetAppSiteContexts failed.  {0}", ex.ToString());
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
						ULS.SendTraceTag(9299222u, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.High, "SPAppSiteContexts deserialization failed.  Exception: [{0}].  Site contexts XML: [{1}].", ex2.ToString(), text);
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

	private static Guid GetSubscriptionId()
	{
		Guid result = Guid.Empty;
		SPServiceContext current = SPServiceContext.Current;
		if (current != null)
		{
			result = current.SiteSubscriptionId.Id;
		}
		else
		{
			ULS.SendTraceTag(9299223u, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetSubscriptionId(): The current SPServiceContext is null.");
		}
		return result;
	}

	private static Guid GetProductId()
	{
		Guid result = Guid.Empty;
		SPAppRequestContext current = SPAppRequestContext.Current;
		if (current != null)
		{
			string appIdentifier = current.AppIdentifier;
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			SPAppAttributionData appAttributionData = proxy.GetAppAttributionData(appIdentifier, CultureInfo.CurrentUICulture);
			if (appAttributionData != null && appAttributionData.AppInstanceMetadata != null)
			{
				result = appAttributionData.AppInstanceMetadata.ProductId;
			}
			else
			{
				ULS.SendTraceTag(9299224u, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetProductId(): No AppInstanceMetadata.");
			}
		}
		else
		{
			ULS.SendTraceTag(9299225u, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetProductId(): The current SPAppRequestContext is null.");
		}
		return result;
	}

	private static string GetUserIdentity()
	{
		string result = null;
		HttpContext current = HttpContext.Current;
		if (current != null && current.User != null && current.User.Identity != null && current.User.Identity.IsAuthenticated)
		{
			IIdentity identity = current.User.Identity;
			IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val != null)
			{
				result = ((IIdentity)val).Name;
			}
			else
			{
				ULS.SendTraceTag(9299226u, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetUserIdentity(): The user identity is not a IClaimsIdentity.");
			}
		}
		else
		{
			ULS.SendTraceTag(9299227u, ULSCat.msoulscat_WSS_AppSiteContexts, ULSTraceLevel.Medium, "In GetUserIdentity(): The HttpContext does not have an authenticated user.");
		}
		return result;
	}
}
