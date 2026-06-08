using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

internal abstract class BaseExpirationAction : IExpirationActionWithPostActions, IExpirationAction
{
	private Guid m_siteId;

	private Guid m_webId;

	private Guid m_listId;

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public virtual void OnExpiration(SPListItem item, XmlNode parametersData, DateTime expireDate)
	{
		throw new NotImplementedException();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	ExpirationPostActions IExpirationActionWithPostActions.OnExpirationWithPostActions(SPListItem item, XmlNode parametersData, DateTime expireDate)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		SPList parentList = item.ParentList;
		SPWeb parentWeb = parentList.ParentWeb;
		SPSite site = parentWeb.Site;
		if (m_siteId != site.ID)
		{
			PrepareForSite(site);
			m_siteId = site.ID;
		}
		if (m_webId != parentWeb.ID)
		{
			PrepareForWeb(parentWeb);
			m_webId = parentWeb.ID;
		}
		if (m_listId != parentList.ID)
		{
			PrepareForList(parentList);
			m_listId = parentList.ID;
		}
		return RunExpirationWithPostActions(item, parametersData, expireDate);
	}

	protected virtual void PrepareForSite(SPSite site)
	{
	}

	protected virtual void PrepareForWeb(SPWeb web)
	{
	}

	protected virtual void PrepareForList(SPList list)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected abstract ExpirationPostActions RunExpirationWithPostActions(SPListItem item, XmlNode parametersData, DateTime expireDate);

	public virtual bool ShouldPreservePriorToExpiration(SPListItem item, XmlNode parametersData, DateTime expiredDate)
	{
		return true;
	}

	internal static ExpirationPostActions GetDefaultExpirationPostActions(SPListItem item)
	{
		if (Records.IsRecord(item))
		{
			return ExpirationPostActions.Default | ExpirationPostActions.UndoCheckOutBeforeUpdate | ExpirationPostActions.KeepCheckedOutToSystem;
		}
		return ExpirationPostActions.Default;
	}
}
