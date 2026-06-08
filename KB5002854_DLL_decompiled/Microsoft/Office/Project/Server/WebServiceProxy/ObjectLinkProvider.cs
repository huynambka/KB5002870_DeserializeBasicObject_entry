using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ObjectLinkProvider : WcfWorkflowProxyBase<IObjectLinkProvider>
{
	private IPlatformContext _context;

	private IObjectLinkProvider Impl => new ObjectLinkProviderImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public ObjectLinkProviderDataSet ReadLinkedWebObjects(Guid objectUid, int filterWebObjectTypes)
	{
		return Impl.ReadLinkedWebObjects(objectUid, filterWebObjectTypes);
	}

	public ObjectLinkProviderDataSet ReadProjectLinkedWebObjects(Guid projectUid, int filterWebObjectTypes, bool includeTaskLinkedObjects)
	{
		return Impl.ReadProjectLinkedWebObjects(projectUid, filterWebObjectTypes, includeTaskLinkedObjects);
	}

	public ObjectLinkProviderDataSet ReadTaskLinkedWebObjects(Guid taskUid, int filterWebObjectTypes)
	{
		return Impl.ReadTaskLinkedWebObjects(taskUid, filterWebObjectTypes);
	}

	public ObjectLinkProviderDataSet ReadSharePointItemLinkedWebObjects(int tpId, Guid sharePointListName, int filterWebObjectTypes)
	{
		return Impl.ReadSharePointItemLinkedWebObjects(tpId, sharePointListName, filterWebObjectTypes);
	}

	public ObjectLinkProviderDataSet ReadWebObject(Guid webObjectUid)
	{
		return Impl.ReadWebObject(webObjectUid);
	}

	public ObjectLinkProviderDataSet ReadProjectWebObject(Guid projectUid, bool includeTaskObjects)
	{
		return Impl.ReadProjectWebObject(projectUid, includeTaskObjects);
	}

	public ObjectLinkProviderDataSet ReadTaskWebObject(Guid taskUid)
	{
		return Impl.ReadTaskWebObject(taskUid);
	}

	public ObjectLinkProviderDataSet ReadSharePointWebObject(int tpId, Guid sharePointListName)
	{
		return Impl.ReadSharePointWebObject(tpId, sharePointListName);
	}

	public ObjectLinkProviderDataSet ReadObjectByDescription(string description)
	{
		return Impl.ReadObjectByDescription(description);
	}

	public int CreateWebObjectLinksByGuid(Guid webObjectUid, Guid[] webObjectUidsToLinkTo, WebObjectLinkType[] linkTypes)
	{
		return Impl.CreateWebObjectLinksByGuid(webObjectUid, webObjectUidsToLinkTo, linkTypes);
	}

	public int CreateWebObjectLinks(ObjectLinkProviderDataSet primaryDataSet, ObjectLinkProviderDataSet linkDataSet, WebObjectLinkType[] linkTypes)
	{
		return Impl.CreateWebObjectLinks(primaryDataSet, linkDataSet, linkTypes);
	}

	public void ReadOrCreateWebObjects(ref ObjectLinkProviderDataSet lookupDataSet)
	{
		Impl.ReadOrCreateWebObjects(ref lookupDataSet);
	}

	public int DeleteWebObjectLink(Guid webObjectUid1, Guid webObjectUid2)
	{
		return Impl.DeleteWebObjectLink(webObjectUid1, webObjectUid2);
	}

	public void DeleteProjectWebObjects(Guid projectUid)
	{
		Impl.DeleteProjectWebObjects(projectUid);
	}

	public void DeleteWebObject(Guid webObjectUid)
	{
		Impl.DeleteWebObject(webObjectUid);
	}

	public WebObjectLinkType ReadObjectLinkType(Guid object1, Guid object2)
	{
		return Impl.ReadObjectLinkType(object1, object2);
	}

	internal ObjectLinkProvider(IPlatformContext context)
	{
		_context = context;
	}
}
