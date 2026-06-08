using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "WssInterop")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/", Name = "WssInterop", Description = "Contains the WssInterop web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class WssInteropImpl : BusinessObjectWrapperBase, IWssInterop
{
	internal WssInteropImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "WssInterop", errorConversionDelegate)
	{
	}

	internal WssInteropImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "WssInterop", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public WssServersDataSet ReadWssServerInfo()
	{
		WssServersDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWssServerInfo", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOn, PSSecurityGlobalPermission.ManageWindowsSharePointServices);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadWssServerInfo();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WssSettingsDataSet ReadWssSettings()
	{
		WssSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWssSettings", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadWssSettings();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateWssSettings(WssSettingsDataSet wssSettingsDataSet)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateWssSettings", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateWssSettings(wssSettingsDataSet);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectWSSInfoDataSet ReadWssData(Guid projectUID)
	{
		ProjectWSSInfoDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWssData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadWssData(projectUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string[] GetWSSVServerURLs()
	{
		string[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetWSSVServerURLs", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetWSSVServerURLs();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string GetWSSVServerURL(Guid wssServerUID)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetWSSVServerURL", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetWSSVServerURL(wssServerUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool WSSWebExists(string wssWebFullUrl)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("WSSWebExists", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.WSSWebExists(wssWebFullUrl);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateWssSite(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateWssSite", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.CreateWssSite(projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteWSSSite(Guid projectUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteWSSSite", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWindowsSharePointServices);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.DeleteWSSSite(projectUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueSynchronizeMembershipForWssSite(Guid projectUID, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueSynchronizeMembershipForWssSite", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueSynchronizeMembershipForWssSite(projectUID, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateMembershipForWssSite(Guid projectUID, int lastRevCounter)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateMembershipForWssSite", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateMembershipForWssSite(projectUID, lastRevCounter);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SynchronizeMembershipForPwaAppRootSite()
	{
		base.Invoker.InvokeBusinessObjectMethod("SynchronizeMembershipForPwaAppRootSite", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWindowsSharePointServices);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SynchronizeMembershipForPwaAppRootSite();
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WssServersDataSet ReadProjectSiteBaseUrls()
	{
		WssServersDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectSiteBaseUrls", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadProjectSiteBaseUrls();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateProjectSitePaths(Guid oldWebAppUid, string oldSitePath, Guid newWebAppUid, string newSitePath, bool updateContentTypes, bool synchronizeSitePermissions)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateProjectSitePaths", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateProjectSitePaths(oldWebAppUid, oldSitePath, newWebAppUid, newSitePath, updateContentTypes, synchronizeSitePermissions);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateWssSite2(Guid projectUID, string wssWebName)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateWssSite2", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.CreateWssSite2(projectUID, wssWebName);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateProjectWorkspaceAddress(Guid projectUid, string newWebName, Guid newWSSServerUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateProjectWorkspaceAddress", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWindowsSharePointServices);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.UpdateProjectWorkspaceAddress(projectUid, newWebName, newWSSServerUID);
			}
		});
	}
}
