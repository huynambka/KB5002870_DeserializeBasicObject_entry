using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class WssInterop : WcfWorkflowProxyBase<IWssInterop>
{
	private IPlatformContext _context;

	private IWssInterop Impl => new WssInteropImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public WssServersDataSet ReadWssServerInfo()
	{
		return Impl.ReadWssServerInfo();
	}

	public WssSettingsDataSet ReadWssSettings()
	{
		return Impl.ReadWssSettings();
	}

	public void UpdateWssSettings(WssSettingsDataSet wssSettingsDataSet)
	{
		Impl.UpdateWssSettings(wssSettingsDataSet);
	}

	public ProjectWSSInfoDataSet ReadWssData(Guid projectUID)
	{
		return Impl.ReadWssData(projectUID);
	}

	public string[] GetWSSVServerURLs()
	{
		return Impl.GetWSSVServerURLs();
	}

	public string GetWSSVServerURL(Guid wssServerUID)
	{
		return Impl.GetWSSVServerURL(wssServerUID);
	}

	public bool WSSWebExists(string wssWebFullUrl)
	{
		return Impl.WSSWebExists(wssWebFullUrl);
	}

	public void CreateWssSite(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName)
	{
		Impl.CreateWssSite(projectUID, wssServerUID, wssWebFullUrl, webTemplateLcid, webTemplateName);
	}

	public void DeleteWSSSite(Guid projectUID)
	{
		Impl.DeleteWSSSite(projectUID);
	}

	public void QueueSynchronizeMembershipForWssSite(Guid projectUID, Guid jobUid)
	{
		Impl.QueueSynchronizeMembershipForWssSite(projectUID, jobUid);
	}

	public void UpdateMembershipForWssSite(Guid projectUID, int lastRevCounter)
	{
		Impl.UpdateMembershipForWssSite(projectUID, lastRevCounter);
	}

	public void SynchronizeMembershipForPwaAppRootSite()
	{
		Impl.SynchronizeMembershipForPwaAppRootSite();
	}

	public WssServersDataSet ReadProjectSiteBaseUrls()
	{
		return Impl.ReadProjectSiteBaseUrls();
	}

	public void UpdateProjectSitePaths(Guid oldWebAppUid, string oldSitePath, Guid newWebAppUid, string newSitePath, bool updateContentTypes, bool synchronizeSitePermissions)
	{
		Impl.UpdateProjectSitePaths(oldWebAppUid, oldSitePath, newWebAppUid, newSitePath, updateContentTypes, synchronizeSitePermissions);
	}

	public void CreateWssSite2(Guid projectUID, string wssWebName)
	{
		Impl.CreateWssSite2(projectUID, wssWebName);
	}

	public void UpdateProjectWorkspaceAddress(Guid projectUid, string newWebName, Guid newWSSServerUID)
	{
		Impl.UpdateProjectWorkspaceAddress(projectUid, newWebName, newWSSServerUID);
	}

	internal WssInterop(IPlatformContext context)
	{
		_context = context;
	}
}
