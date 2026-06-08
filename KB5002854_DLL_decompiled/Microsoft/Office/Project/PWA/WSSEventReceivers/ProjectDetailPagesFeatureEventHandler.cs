using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.WSSEventReceivers;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProjectDetailPagesFeatureEventHandler : SPFeatureReceiver
{
	private string ReceiverAssemblyName => Assembly.GetExecutingAssembly().FullName;

	private string ReceiverClassName => typeof(ProjectDetailPagesEventHandler).FullName;

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		VerifyIsTheOnlyPWAInSiteCollection(receiverProperties);
		SPList val = CheckParamsAndPrepPDPList(receiverProperties, "FeatureActivated");
		if (val == null)
		{
			return;
		}
		try
		{
			RemoveExistingEventReceivers(val);
			AddItemEventReceiver(val, "Project Detail Pages library item added event handler", (SPEventReceiverType)10001, 4000);
			AddItemEventReceiver(val, "Project Detail Pages library item deleting event handler", (SPEventReceiverType)3, 4001);
			AddItemEventReceiver(val, "Project Detail Pages library item updated event handler", (SPEventReceiverType)10002, 4002);
			ULS.SendTraceTag(1667577201u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProjectDetailPagesFeatureEventHandler: (FeatureActivated) Project Detail Pages event receivers configured successfully.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1667577202u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProjectDetailPagesFeatureEventHandler: (FeatureActivated) Cannot attach event receivers to Project Detail Pages list. Possible reason - {0}.", ex);
		}
	}

	private void AddItemEventReceiver(SPList pdpList, string name, SPEventReceiverType receiverType, int sequenceNumber)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SPEventReceiverDefinition val = pdpList.EventReceivers.Add();
		val.Name = name;
		val.Type = receiverType;
		val.SequenceNumber = sequenceNumber;
		val.Assembly = ReceiverAssemblyName;
		val.Class = ReceiverClassName;
		val.Synchronization = (SPEventReceiverSynchronization)1;
		val.Update();
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ProjectDetailPagesFeatureEventHandler.FeatureUpgrading: upgradeActionName={0}", new object[1] { upgradeActionName }));
		try
		{
			if (!(upgradeActionName == "RegisterPDPEventItemUpdated"))
			{
				return;
			}
			SPList val2 = CheckParamsAndPrepPDPList(properties, "FeatureActivated");
			if (val2 == null)
			{
				return;
			}
			bool flag = false;
			foreach (SPEventReceiverDefinition item in (SPBaseCollection)val2.EventReceivers)
			{
				SPEventReceiverDefinition val3 = item;
				if ((int)val3.Type == 10002 && val3.Class == ReceiverClassName && val3.Assembly == ReceiverAssemblyName)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				AddItemEventReceiver(val2, "Project Detail Pages library item updated event handler", (SPEventReceiverType)10002, 4002);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void VerifyIsTheOnlyPWAInSiteCollection(SPFeatureReceiverProperties receiverProperties)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		SPWeb currentWeb = default(SPWeb);
		ref SPWeb reference = ref currentWeb;
		object parent = receiverProperties.Feature.Parent;
		reference = (SPWeb)((parent is SPWeb) ? parent : null);
		if (currentWeb == null)
		{
			throw new InvalidOperationException();
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(currentWeb.Site.ID);
			try
			{
				foreach (SPWeb item in val.SafeEnumerateWebs())
				{
					if (item.WebTemplateId == 6221 && item.ID != currentWeb.ID)
					{
						throw new SPException("You cannot have more than one PWA site in a site collection");
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
		SPList val = CheckParamsAndPrepPDPList(receiverProperties, "FeatureDeactivating");
		if (val != null)
		{
			try
			{
				RemoveExistingEventReceivers(val);
				ULS.SendTraceTag(1668756273u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProjectDetailPagesFeatureEventHandler: (FeatureDeactivating) Project Detail Pages event receivers detached successfully.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668756274u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProjectDetailPagesFeatureEventHandler: (FeatureDeactivating) Cannot detach event receivers from Project Detail Pages list. Possible reason - {0}.", ex);
			}
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	private SPList CheckParamsAndPrepPDPList(SPFeatureReceiverProperties receiverProperties, string methodName)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1668756275u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProjectDetailPagesFeatureEventHandler: ({0}) Event receiver entered", methodName);
		ConfirmNotNull(receiverProperties, "receiverProperties");
		ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		ConfirmNotNull(receiverProperties.Definition, "receiverProperties.Definition");
		if ((int)receiverProperties.Definition.Scope != 3)
		{
			ULS.SendTraceTag(1668756276u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProjectDetailPagesFeatureEventHandler: ({0}) Feature definition scope was unexpected for Project Detail Pages: {1}", methodName, ((object)receiverProperties.Definition.Scope).ToString());
			return null;
		}
		SPWeb val = (SPWeb)receiverProperties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(1668756277u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProjectDetailPagesFeatureEventHandler: ({0}) Cannot obtain web object.", methodName);
			return null;
		}
		SPList pDPListObject = PDPUtility.GetPDPListObject(val);
		if (pDPListObject == null)
		{
			ULS.SendTraceTag(1668756278u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProjectDetailPagesFeatureEventHandler: ({0}) Project Detail Pages list cannot be obtained.", methodName);
			return null;
		}
		return pDPListObject;
	}

	private static void RemoveExistingEventReceivers(SPList pdpList)
	{
		while (((SPBaseCollection)pdpList.EventReceivers).Count > 0)
		{
			pdpList.EventReceivers[0].Delete();
		}
	}

	internal static void ConfirmNotNull(object value, string parameterName)
	{
		if (value == null)
		{
			throw new ArgumentNullException(parameterName);
		}
	}
}
