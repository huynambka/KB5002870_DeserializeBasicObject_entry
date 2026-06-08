using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class DlcFeatureIds
{
	public static readonly Guid Ratings = new Guid("915c240e-a6cc-49b8-8b2c-0bff8b553ed3");

	public static readonly Guid WorkflowNoCodePublishingApproval = new Guid("A44D2AA3-AFFC-4d58-8DB4-F4A3AF053188");

	public static readonly Guid DocumentSet = new Guid("3BAE86A2-776D-499d-9DB8-FA4CDC7884F8");

	public static readonly Guid Reporting = new Guid("7094BD89-2CFE-490a-8C7E-FBACE37B4A34");

	public static readonly Guid CloudVideo = new Guid("281FB6A1-09B4-44C6-992B-11F76526FF4D");

	protected DlcFeatureIds()
	{
	}
}
