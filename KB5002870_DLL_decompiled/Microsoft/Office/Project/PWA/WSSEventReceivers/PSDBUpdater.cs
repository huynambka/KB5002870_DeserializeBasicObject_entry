using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WSSEventReceivers;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PSDBUpdater : SPItemEventReceiver
{
	private SPItemEventProperties _properties;

	private SPWeb _web;

	private SPList _list;

	private SPListItem _item;

	private Guid _projectUid;

	public override void ItemAdded(SPItemEventProperties properties)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected I4, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)0;
		if (!ProcessThisEvent(properties))
		{
			return;
		}
		SPWeb val = properties.OpenWeb();
		try
		{
			using PJContext pJContext = PJContext.GetContextWithSecurityBypass(val, null, isProjectDetailPagesCall: false);
			PWSListTemplateType pWSListTemplateType = (PWSListTemplateType)_list.BaseTemplate;
			switch (pWSListTemplateType)
			{
			case PWSListTemplateType.Commitments:
				LinkCommitmentToProject(pJContext);
				break;
			case PWSListTemplateType.Issues:
				pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), _projectUid, pWSListTemplateType);
				ULS.SendTraceTag(19923652u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "WssSync Job, ItemAdded, Event Type: {0}", pWSListTemplateType.ToString());
				break;
			case PWSListTemplateType.Risks:
				pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), _projectUid, pWSListTemplateType);
				ULS.SendTraceTag(19923653u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "WssSync Job, ItemAdded, Event Type: {0}", pWSListTemplateType.ToString());
				break;
			case PWSListTemplateType.Documents:
				pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), _projectUid, pWSListTemplateType);
				ULS.SendTraceTag(19923654u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "WssSync Job, ItemAdded, Event Type: {0}", pWSListTemplateType.ToString());
				break;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected I4, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)0;
		if (!ProcessThisEvent(properties))
		{
			return;
		}
		SPWeb val = properties.OpenWeb();
		try
		{
			using PJContext pJContext = PJContext.GetContextWithSecurityBypass(val, null, isProjectDetailPagesCall: false);
			PWSListTemplateType pWSListTemplateType = (PWSListTemplateType)_list.BaseTemplate;
			switch (pWSListTemplateType)
			{
			case PWSListTemplateType.Issues:
				pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), _projectUid, pWSListTemplateType);
				ULS.SendTraceTag(19923655u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "WssSync Job, ItemUpdated, Event Type: {0}", pWSListTemplateType.ToString());
				break;
			case PWSListTemplateType.Risks:
				pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), _projectUid, pWSListTemplateType);
				ULS.SendTraceTag(19923656u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "WssSync Job, ItemUpdated, Event Type: {0}", pWSListTemplateType.ToString());
				break;
			case PWSListTemplateType.Documents:
				if (_item.File != null && (PropertyHasChanged(properties, "UrlPath") || PropertyHasChanged(properties, "vti_title") || PropertyHasChanged(properties, "vti_timelastmodified")))
				{
					pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), _projectUid, pWSListTemplateType);
					ULS.SendTraceTag(19923657u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "WssSync Job, ItemUpdated, Event Type: {0}", pWSListTemplateType.ToString());
				}
				break;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemDeleted(SPItemEventProperties properties)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected I4, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)0;
		if (!ProcessThisEvent(properties))
		{
			return;
		}
		SPWeb val = properties.OpenWeb();
		try
		{
			using PJContext pJContext = PJContext.GetContextWithSecurityBypass(val, null, isProjectDetailPagesCall: false);
			PWSListTemplateType pWSListTemplateType = (PWSListTemplateType)_list.BaseTemplate;
			switch (pWSListTemplateType)
			{
			case PWSListTemplateType.Issues:
				pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), _projectUid, pWSListTemplateType);
				ULS.SendTraceTag(19923658u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "WssSync Job, ItemDeleted, Event Type: {0}", pWSListTemplateType.ToString());
				break;
			case PWSListTemplateType.Risks:
				pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), _projectUid, pWSListTemplateType);
				ULS.SendTraceTag(19923659u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "WssSync Job, ItemDeleted, Event Type: {0}", pWSListTemplateType.ToString());
				break;
			case PWSListTemplateType.Documents:
				pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), _projectUid, pWSListTemplateType);
				ULS.SendTraceTag(19923660u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "WssSync Job, ItemDeleted, Event Type: {0}", pWSListTemplateType.ToString());
				break;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool PropertyHasChanged(SPItemEventProperties properties, string fieldName)
	{
		if (fieldName == "UrlPath")
		{
			return !string.Equals(properties.BeforeUrl, properties.AfterUrl);
		}
		if (fieldName == "vti_timelastmodified")
		{
			if (properties.BeforeProperties != null && properties.BeforeProperties[fieldName] != null)
			{
				DateTime dateTime = (DateTime)properties.BeforeProperties[fieldName];
				if ((DateTime.UtcNow - dateTime).TotalHours >= 24.0)
				{
					return true;
				}
			}
		}
		else if (properties.BeforeProperties != null && properties.AfterProperties != null)
		{
			string a = properties.BeforeProperties[fieldName] as string;
			string b = properties.AfterProperties[fieldName] as string;
			return !string.Equals(a, b);
		}
		return false;
	}

	private void LinkCommitmentToProject(PJContext context)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = context.PSI.ObjectLinkProviderWebService.ReadProjectWebObject(_projectUid, includeTaskObjects: false);
		if (objectLinkProviderDataSet.WebObjects.Count == 0)
		{
			ObjectLinkProviderDataSet.WebObjectsRow webObjectsRow = objectLinkProviderDataSet.WebObjects.NewWebObjectsRow();
			webObjectsRow.WOBJ_UID = PSUtility.NewSequentialUid();
			webObjectsRow.WOBJ_TYPE = 1;
			webObjectsRow.WOBJ_PROJ_UID = _projectUid;
			objectLinkProviderDataSet.WebObjects.AddWebObjectsRow(webObjectsRow);
		}
		PWSLinkDataSet pWSLinkDataSet = new PWSLinkDataSet();
		pWSLinkDataSet.LinkedItems.AddLinkedItemsRow(_item.UniqueId, _properties.ListItemId, _properties.ListId, string.Empty, 1, 1, PSUtility.NewSequentialUid(), 6, string.Empty);
		context.PSI.PWAWebService.ObjectLinkProviderUpdateItemLinks(objectLinkProviderDataSet, pWSLinkDataSet);
	}

	private bool ProcessThisEvent(SPItemEventProperties properties)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected I4, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Invalid comparison between Unknown and I4
		bool result = false;
		_properties = properties;
		SPWeb val = (_web = _properties.OpenWeb());
		try
		{
			try
			{
				string text = _web.AllProperties["MSPWAPROJUID"] as string;
				if (string.IsNullOrEmpty(text))
				{
					return false;
				}
				_projectUid = new Guid(text);
			}
			catch (FormatException)
			{
				return false;
			}
			_list = _web.Lists.GetList(_properties.ListId, false);
			_item = (((int)((SPEventPropertiesBase)_properties).EventType == 10003) ? null : _list.GetItemById(_properties.ListItemId));
			switch ((PWSListTemplateType)(int)_list.BaseTemplate)
			{
			case PWSListTemplateType.Documents:
			case PWSListTemplateType.Issues:
			case PWSListTemplateType.Risks:
				result = true;
				break;
			case PWSListTemplateType.Commitments:
				if ((int)((SPEventPropertiesBase)_properties).EventType == 10003 || ((int)((SPEventPropertiesBase)_properties).EventType == 10001 && !(bool)(((SPItem)_item)["SuppressCreateEvent"] ?? _list.Fields["SuppressCreateEvent"].DefaultValueTyped)))
				{
					result = true;
				}
				break;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}
}
