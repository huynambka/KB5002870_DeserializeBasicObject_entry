using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WSSEventReceivers;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PSDBListUpdater : SPListEventReceiver
{
	private Guid projectUid;

	public override void ListAdded(SPListEventProperties properties)
	{
		string fullName = ((object)this).GetType().Assembly.FullName;
		string fullName2 = ((object)this).GetType().FullName;
		SPEventReceiverDefinition val = properties.List.EventReceivers.Add();
		val.Name = "ListAddedEventReceiver";
		val.Synchronization = (SPEventReceiverSynchronization)1;
		val.Type = (SPEventReceiverType)10001;
		val.SequenceNumber = 4000;
		val.Assembly = fullName;
		val.Class = fullName2;
		val.Update();
		val = properties.List.EventReceivers.Add();
		val.Name = "ItemUpdatedEventReceiver";
		val.Synchronization = (SPEventReceiverSynchronization)1;
		val.Type = (SPEventReceiverType)10002;
		val.SequenceNumber = 4001;
		val.Assembly = fullName;
		val.Class = fullName2;
		val.Update();
		val = properties.List.EventReceivers.Add();
		val.Name = "ItemDeletedEventReceiver";
		val.Synchronization = (SPEventReceiverSynchronization)1;
		val.Type = (SPEventReceiverType)10003;
		val.SequenceNumber = 4002;
		val.Assembly = fullName;
		val.Class = fullName2;
		val.Update();
	}

	public override void ListDeleted(SPListEventProperties properties)
	{
		PopulateMembers(properties);
		using PJContext pJContext = PJContext.GetContextWithSecurityBypass(properties.Web, null, isProjectDetailPagesCall: false);
		PWSListTemplateType templateId = (PWSListTemplateType)properties.TemplateId;
		if (templateId == PWSListTemplateType.Issues || templateId == PWSListTemplateType.Risks || templateId == PWSListTemplateType.Documents)
		{
			pJContext.PSI.PWAWebService.ProjectQueueSynchronizeSPList(PSUtility.NewSequentialUid(), projectUid, templateId);
		}
	}

	private void PopulateMembers(SPListEventProperties properties)
	{
		string text = properties.Web.AllProperties["MSPWAPROJUID"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			projectUid = new Guid(text);
		}
	}
}
