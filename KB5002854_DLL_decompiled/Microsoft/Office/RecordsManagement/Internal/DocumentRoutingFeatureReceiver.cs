using System.Security.Permissions;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocumentRoutingFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		CommonUtilities.ConfirmNotNull((object)properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		SPWeb contextWeb = default(SPWeb);
		ref SPWeb reference = ref contextWeb;
		object parent = properties.Feature.Parent;
		reference = (SPWeb)((parent is SPWeb) ? parent : null);
		CommonUtilities.ConfirmNotNull((object)contextWeb, "contextWeb");
		EcmDocumentRoutingWeb routingWeb = new EcmDocumentRoutingWeb(contextWeb);
		if (routingWeb.IsRoutingEnabled)
		{
			CultureUtility.RunWithWebCulture(contextWeb, delegate
			{
				//IL_010f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0115: Expected O, but got Unknown
				routingWeb.RouterOwners = ((SPPrincipal)contextWeb.CurrentUser).LoginName;
				routingWeb.EnforceRouting = true;
				routingWeb.Update();
				SPList dropOffZone = routingWeb.DropOffZone;
				DocumentRouterProvisioner.EnsureDropOffZoneContentTypes(dropOffZone);
				dropOffZone.ForceCheckout = true;
				dropOffZone.EnableVersioning = false;
				dropOffZone.AllowDeletion = false;
				dropOffZone.NoCrawl = true;
				dropOffZone.Update();
				SPList routingRuleList = routingWeb.RoutingRuleList;
				DocumentRouterProvisioner.EnsureRoutingListContentTypes(routingRuleList);
				DocumentRouterProvisioner.UpdateRouterFieldOnList(routingRuleList);
				DocumentRouterProvisioner.EnsureRoutingListViews(routingRuleList);
				routingRuleList.Hidden = true;
				routingRuleList.AllowDeletion = false;
				routingRuleList.DisableGridEditing = true;
				if (!((SPSecurableObject)routingRuleList).HasUniqueRoleAssignments)
				{
					if (contextWeb.AssociatedOwnerGroup == null && ((SPSecurableObject)contextWeb).HasUniqueRoleAssignments)
					{
						contextWeb.CreateDefaultAssociatedGroups((string)null, (string)null, contextWeb.Title);
					}
					((SPSecurableObject)routingRuleList).BreakRoleInheritance(false);
					routingRuleList.AnonymousPermMask64 = (SPBasePermissions)0;
					if (contextWeb.AssociatedOwnerGroup != null)
					{
						SPRoleDefinition byType = contextWeb.RoleDefinitions.GetByType((SPRoleType)5);
						SPRoleAssignment val = new SPRoleAssignment((SPPrincipal)(object)contextWeb.AssociatedOwnerGroup);
						val.RoleDefinitionBindings.Add(byType);
						((SPSecurableObject)routingRuleList).RoleAssignments.Add(val);
					}
				}
				routingRuleList.Update();
				DocumentRouterProvisioner.EnsureSetupOFUGroup(contextWeb);
				MetadataNavigationFeatureReceiver.CommonActivateForRouting(contextWeb, bDeferUpdate: false);
			});
		}
		else
		{
			ULS.SendTraceTag(2004449385u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Routing Engine: Couldn't update routing in web, routing is not enabled in SPWeb {0}", contextWeb.Url);
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		CommonUtilities.ConfirmNotNull((object)properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		CommonUtilities.ConfirmNotNull((object)val, "contextWeb");
		EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(val);
		ecmDocumentRoutingWeb.EnforceRouting = false;
		ecmDocumentRoutingWeb.Update();
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
