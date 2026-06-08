using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server;

[CLSCompliant(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MSysFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1630697333u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "MSysFeatureReceiver.FeatureActivated: Activating MSys Feature");
		if (properties == null || properties.Feature == null)
		{
			ULS.SendTraceTag(1630697334u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "MSysFeatureReceiver.FeatureActivated: Invalid properties.");
			return;
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(1630697335u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "MSysFeatureReceiver.FeatureActivated: Invalid web.");
			return;
		}
		SPList val2 = val.Lists["MSysASO"];
		if (val2 == null)
		{
			ULS.SendTraceTag(1630697336u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "MSysFeatureReceiver.FeatureActivated: Could not find MSysASO by name.");
			return;
		}
		try
		{
			MSysAso mSysAso = new MSysAso(val);
			mSysAso.ID = val2.ID;
			mSysAso.Update();
			ULS.SendTraceTag(1630697337u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "MSysFeatureReceiver.FeatureActivated: Updated MSysASO list ID with '{0}'", mSysAso.ID.ToString());
			EnsureApplicationFolders(val);
			if (mSysAso.List.ItemCount == 0)
			{
				mSysAso.AddItem("CompilationStatus", AccessServerObjectType.CompilationStatus, AccessServerObjectFlags.SystemObject, null);
				mSysAso.AddItem("UserInfo", AccessServerObjectType.Entity, AccessServerObjectFlags.SystemObject, null);
				mSysAso.AddItem("USysApplicationLog", AccessServerObjectType.Entity, AccessServerObjectFlags.None, null);
			}
			else
			{
				ObjectCompilationEngine.CompileObjectsInThread(val, forceRecompile: true);
			}
			ULSEvent.eventAccSrv14ApplicationCreationSucceeded_ss.Send(BrandStrings.AccessServices, val.Url);
		}
		catch (Exception ex)
		{
			ULSEvent.eventAccSrv14ApplicationCreationFailed_sss.Send(BrandStrings.AccessServices, val.Url, ex.Message);
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1630697338u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysFeatureReceiver.FeatureDeactivating: Deactivating MSys Feature.");
		if (properties == null || properties.Feature == null)
		{
			ULS.SendTraceTag(1630697520u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "MSysFeatureReceiver.FeatureDeactivating: Invalid properties.");
			return;
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(1630697521u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "MSysFeatureReceiver.FeatureDeactivating: Invalid web.");
			return;
		}
		MSysAso mSysAso = new MSysAso(val);
		mSysAso.ID = Guid.Empty;
		mSysAso.Update();
		ULS.SendTraceTag(1630697522u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysFeatureReceiver.FeatureDeactivating: Cleared MSysASO list ID.");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	private static void EnsureApplicationFolders(SPWeb web)
	{
		ULS.SendTraceTag(1630697523u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysFeatureReceiver.EnsureApplicationFolders called");
		SPFolderCollection folders = web.Folders;
		SPFolder val = folders.Add("AccessServices");
		folders = val.SubFolders;
		folders.Add("Forms");
		folders.Add("Reports");
		folders.Add("Macros");
		EnsureReportDocumentLibrary(web);
		EnsureStaticImagesLibrary(web);
		EnsureWorkFlowLists(web);
		ULS.SendTraceTag(1633760870u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MSysFeatureReceiver.EnsureApplicationFolders completed");
	}

	private static void EnsureReportDocumentLibrary(SPWeb web)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		SPList obj = web.Lists.TryGetList("Report Definitions");
		SPDocumentLibrary val = (SPDocumentLibrary)(object)((obj is SPDocumentLibrary) ? obj : null);
		if (val == null)
		{
			Guid guid = web.Lists.Add("Report Definitions", "Report Definitions", (SPListTemplateType)101);
			val = (SPDocumentLibrary)web.Lists[guid];
			EnsurePermissions((SPList)(object)val);
			((SPList)val).RootFolder.Files.Add("AccessDataSource.rsds", ReportObjectHandler.GenerateRsds(web));
		}
		else
		{
			SPFile fileInFolder = ContentIterator.GetFileInFolder(((SPList)val).RootFolder, "AccessDataSource.rsds");
			fileInFolder.SaveBinary(ReportObjectHandler.GenerateRsds(web));
		}
	}

	private static void EnsureStaticImagesLibrary(SPWeb web)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		if (web.Lists.TryGetList("AppImages") == null)
		{
			Guid guid = web.Lists.Add("AppImages", "AppImages", (SPListTemplateType)101);
			SPDocumentLibrary val = (SPDocumentLibrary)web.Lists[guid];
			EnsurePermissions((SPList)(object)val);
			ReportObjectHandler.WriteStaticReportImages(((SPList)val).RootFolder);
		}
	}

	private static void EnsureWorkFlowLists(SPWeb web)
	{
		if (web.Lists.TryGetList("Macros") == null)
		{
			web.Lists.Add("Macros", "Macros", (SPListTemplateType)117);
		}
		if (web.Lists.TryGetList("AccsrvWorkflowsTasks") == null)
		{
			Guid guid = web.Lists.Add("AccsrvWorkflowsTasks", "AccsrvWorkflowsTasks", (SPListTemplateType)107);
			SPList val = web.Lists[guid];
			val.Hidden = true;
			val.Update();
		}
		if (web.Lists.TryGetList("AccsrvWorkflowsHistory") == null)
		{
			Guid guid2 = web.Lists.Add("AccsrvWorkflowsHistory", "AccsrvWorkflowsHistory", (SPListTemplateType)140);
			SPList val2 = web.Lists[guid2];
			val2.Hidden = true;
			val2.Update();
		}
	}

	private static void EnsurePermissions(SPList docLib)
	{
		EventReceiverUtilities.AttachReceiver(docLib, (SPEventReceiverType)1, typeof(RestrictPermissionEventReceiver));
		EventReceiverUtilities.AttachReceiver(docLib, (SPEventReceiverType)2, typeof(RestrictPermissionEventReceiver));
		EventReceiverUtilities.AttachReceiver(docLib, (SPEventReceiverType)3, typeof(RestrictPermissionEventReceiver));
		EventReceiverUtilities.AttachReceiver(docLib, (SPEventReceiverType)5, typeof(RestrictPermissionEventReceiver));
	}
}
