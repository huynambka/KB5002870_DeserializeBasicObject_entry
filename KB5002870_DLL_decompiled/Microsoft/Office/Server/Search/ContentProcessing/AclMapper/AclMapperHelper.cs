using System;
using System.Linq.Expressions;
using System.Net;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Search.ContentPush;
using Microsoft.SharePoint.FederatedDirectory;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

internal static class AclMapperHelper
{
	private const string TenantGroupIdState_PropertyPrefix = "TenantGroupIdState_";

	private const string TenantGroupIdStateDefault_Property = "TenantGroupIdState_Default";

	private const string TenantPortalUrl_PropertyPrefix = "TenantPortalUrl_";

	internal static GroupIdState? GetGroupIdState(Guid siteSubscriptionId)
	{
		return GetGroupIdState(siteSubscriptionId, null);
	}

	internal static GroupIdState? GetGroupIdState(Guid siteSubscriptionId, INodeLocal nodeLocal)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected O, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		int num = 1000;
		int num2 = 0;
		string text = "(not set)";
		while (true)
		{
			try
			{
				SPSiteSubscriptionIdentifier val = new SPSiteSubscriptionIdentifier(siteSubscriptionId);
				SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val);
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
				SPServiceContextScope val2 = new SPServiceContextScope(context);
				try
				{
					string text2 = null;
					if ((!settings.TryGetAdminProperty("PortalUrl", ref text2) || string.IsNullOrEmpty(text2)) && nodeLocal != null)
					{
						SearchServiceApplication searchServiceApplication = SsaUtil.GetSearchServiceApplication(nodeLocal);
						if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
						{
							PushTenantInformation pushTenantInfo = searchServiceApplication.GetPushTenantInfo(siteSubscriptionId);
							if (pushTenantInfo != null)
							{
								text2 = pushTenantInfo.PortalUrl;
							}
							if (string.IsNullOrEmpty(text2))
							{
								string text3 = "TenantPortalUrl_" + siteSubscriptionId.ToString();
								text2 = SsaUtil.GetStringProperty(searchServiceApplication, text3, null);
								if (string.IsNullOrEmpty(text2))
								{
									ULS.SendTraceTag(23597593u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Could not get group ID migration state for tenant {0}, couldn't get PortalURL from hybrid registration or SSA property {1}.", new object[2] { siteSubscriptionId, text3 });
								}
							}
						}
						else
						{
							ULS.SendTraceTag(23597594u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Could not get group ID migration state for tenant {0}, couldn't get PortalURL from SSA (no SSA).", new object[1] { siteSubscriptionId });
						}
					}
					if (string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(18957445u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Could not get group ID migration state for tenant {0}, PortalUrl not present in site subscription settings.", new object[1] { siteSubscriptionId });
						text = "PortalUrl not present in site subscription settings";
					}
					else
					{
						ClientContext val3 = new ClientContext(text2);
						try
						{
							ICredentials credentials = null;
							((ClientRuntimeContext)val3).ExecutingWebRequest += delegate(object sndr, WebRequestEventArgs request)
							{
								request.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
								request.WebRequestExecutor.WebRequest.PreAuthenticate = true;
							};
							SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
							{
								credentials = (ICredentials)SPOAuth2BearerCredentials.Create();
							});
							((ClientRuntimeContext)val3).Credentials = credentials;
							PushTenantManager val4 = new PushTenantManager((ClientRuntimeContext)(object)val3);
							PushTenantServiceInfo val5 = null;
							bool flag = false;
							try
							{
								val5 = val4.GetTenantInfo();
								((ClientRuntimeContext)val3).Load<PushTenantServiceInfo>(val5, new Expression<Func<PushTenantServiceInfo, object>>[0]);
								((ClientRuntimeContext)val3).ExecuteQuery();
								flag = true;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(23597595u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Could not get group ID migration state for tenant {0}, GetTenantInfo failed, falling back to GetPushServiceInfo: {1}", new object[2] { siteSubscriptionId, ex });
							}
							if (!flag || val5 == null || val5.ServiceProperties == null)
							{
								val5 = val4.GetPushServiceInfo();
								((ClientRuntimeContext)val3).Load<PushTenantServiceInfo>(val5, new Expression<Func<PushTenantServiceInfo, object>>[0]);
								((ClientRuntimeContext)val3).ExecuteQuery();
							}
							object value;
							if (val5.ServiceProperties == null)
							{
								ULS.SendTraceTag(18957446u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Could not get group ID migration state for tenant {0}, no tenant properties returned.", new object[1] { siteSubscriptionId });
								text = "no tenant properties returned";
							}
							else if (!val5.ServiceProperties.TryGetValue("GroupIdState", out value) || value == null)
							{
								if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
								{
									ULS.SendTraceTag(18957447u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Tenant {0} group ID state unset, default to SidTokenGroups", new object[1] { siteSubscriptionId });
								}
								text = "GroupIdState property not set";
							}
							else
							{
								if (Enum.TryParse<GroupIdState>(value.ToString(), ignoreCase: true, out GroupIdState result))
								{
									return result;
								}
								ULS.SendTraceTag(18957448u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Could not get group ID migration state for tenant {0}, invalid property value: {1}.", new object[2] { siteSubscriptionId, value });
								text = "invalid property value for GroupIdState";
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(18957449u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Could not get group ID migration state for tenant {0}, exception: {1}", new object[2] { siteSubscriptionId, ex4 });
				text = ex4.Message;
			}
			num2++;
			if (num2 >= 3)
			{
				break;
			}
			Thread.Sleep(num);
			num *= 2;
		}
		if (nodeLocal != null)
		{
			string text4 = null;
			string text5 = "TenantGroupIdState_" + siteSubscriptionId.ToString();
			text4 = SsaUtil.GetStringProperty(nodeLocal, text5, null);
			if (string.IsNullOrEmpty(text4))
			{
				text5 = "TenantGroupIdState_Default";
				text4 = SsaUtil.GetStringProperty(nodeLocal, text5, null);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				if (Enum.TryParse<GroupIdState>(text4, ignoreCase: true, out GroupIdState result2))
				{
					return result2;
				}
				ULS.SendTraceTag(23597596u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Could not get group ID migration state for tenant {0}, invalid property value: {1}={2}.", new object[3] { siteSubscriptionId, text5, text4 });
				text = "invalid property value for GroupIdState (fallback to SSA properties)";
			}
		}
		ULS.SendTraceTag(19928000u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Could not get group ID migration state for tenant {0} after {1} attempts, last error: {2}", new object[3] { siteSubscriptionId, num2, text });
		return null;
	}
}
