using System;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server.Template;

[CLSCompliant(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SolutionGalleryFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		PerformFeatureOperation(delegate(SPList gallery)
		{
			Type typeFromHandle = typeof(SolutionGalleryEventReceiver);
			EventReceiverUtilities.AttachReceiver(gallery, (SPEventReceiverType)1, typeFromHandle);
			EventReceiverUtilities.AttachReceiver(gallery, (SPEventReceiverType)10001, typeFromHandle);
		}, properties);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		PerformFeatureOperation(delegate(SPList gallery)
		{
			EventReceiverUtilities.DetachAllReceivers(gallery, typeof(SolutionGalleryEventReceiver));
		}, properties);
	}

	private static void PerformFeatureOperation(Action<SPList> operation, SPFeatureReceiverProperties properties)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		SPSite val = (SPSite)properties.Feature.Parent;
		SPList catalog = val.GetCatalog((SPListTemplateType)121);
		SPWeb parentWeb = catalog.ParentWeb;
		bool allowUnsafeUpdates = parentWeb.AllowUnsafeUpdates;
		try
		{
			parentWeb.AllowUnsafeUpdates = true;
			operation(catalog);
		}
		finally
		{
			parentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}
}
