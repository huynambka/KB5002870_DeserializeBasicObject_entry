using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPSWebPartAdderFeatureReceiver : SPFeatureReceiver
{
	private const string QuickAddGroupGuid = "{5DD0612C-2EFB-4d1b-9A85-AB2C170B2B75}";

	private string[] GroupsToBeAdded = new string[3] { "Filters", "Dashboard", "My Site" };

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		try
		{
			SPDocumentLibrary webPartCatalog = getWebPartCatalog(properties);
			if (webPartCatalog == null)
			{
				return;
			}
			SPFieldMultiChoice val = (SPFieldMultiChoice)((SPList)webPartCatalog).Fields[new Guid("{5DD0612C-2EFB-4d1b-9A85-AB2C170B2B75}")];
			StringCollection choices = val.Choices;
			for (int i = 0; i < GroupsToBeAdded.Length; i = checked(i + 1))
			{
				if (!choices.Contains(GroupsToBeAdded[i]))
				{
					choices.Add(GroupsToBeAdded[i]);
				}
			}
			((SPField)val).Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946433328u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Failed to set groups in quickaddgroup column.  Exception: {0}", ex.ToString());
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		try
		{
			SPDocumentLibrary webPartCatalog = getWebPartCatalog(properties);
			if (webPartCatalog == null)
			{
				return;
			}
			SPFieldMultiChoice val = (SPFieldMultiChoice)((SPList)webPartCatalog).Fields[new Guid("{5DD0612C-2EFB-4d1b-9A85-AB2C170B2B75}")];
			StringCollection choices = val.Choices;
			for (int i = 0; i < GroupsToBeAdded.Length; i = checked(i + 1))
			{
				if (choices.Contains(GroupsToBeAdded[i]))
				{
					choices.Remove(GroupsToBeAdded[i]);
				}
			}
			((SPField)val).Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946433329u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Failed to set groups in quickaddgroup column.  Exception: {0}", ex.ToString());
		}
	}

	private SPDocumentLibrary getWebPartCatalog(SPFeatureReceiverProperties properties)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		SPDocumentLibrary result = null;
		try
		{
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			SPWeb rootWeb = val.RootWeb;
			foreach (SPList item in (SPBaseCollection)rootWeb.Lists)
			{
				SPList val2 = item;
				if ((int)val2.BaseTemplate == 113)
				{
					result = (SPDocumentLibrary)val2;
					break;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946433330u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot find the webpart gallery in the site.  Exception: {0}", ex);
			return null;
		}
	}
}
