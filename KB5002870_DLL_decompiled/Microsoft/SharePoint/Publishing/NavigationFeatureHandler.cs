using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class NavigationFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Definition, "receiverProperties.Definition");
		if ((int)receiverProperties.Definition.Scope == 2)
		{
			SPSite val = (SPSite)receiverProperties.Feature.Parent;
			if (val == null)
			{
				return;
			}
			if (val.CompatibilityLevel >= 15)
			{
				CommonUtilities.ActivateFeature(val.Features, Microsoft.SharePoint.Taxonomy.FeatureIds.Taxonomy, "OSRV");
			}
		}
		else
		{
			if ((int)receiverProperties.Definition.Scope != 3)
			{
				ULS.SendTraceTag(909259627u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Feature definition scope was unexpected for navigation: {0}", ((object)receiverProperties.Definition.Scope).ToString());
				return;
			}
			SPWeb val2 = (SPWeb)receiverProperties.Feature.Parent;
			if (val2 == null)
			{
				return;
			}
			ApplyNavigationProperties(PublishingWeb.GetPublishingWeb(val2), receiverProperties.Feature.Properties);
		}
		ULS.SendTraceTag(909259628u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Portal navigation feature activation event handled successfully.");
	}

	private static void ApplyNavigationProperties(PublishingWeb publishingWeb, SPFeaturePropertyCollection properties)
	{
		if (publishingWeb.Web.AllProperties.ContainsKey("NavigationPropertiesSet"))
		{
			return;
		}
		CmsSecurityUtilities.RunWithWebCulture(publishingWeb.Web, delegate
		{
			CommonUtilities.ConfirmNotCentralAdminWebApp(publishingWeb.Web);
			for (int i = 0; i < properties.Count; i = checked(i + 1))
			{
				object obj = properties[i];
				SPFeatureProperty val = (SPFeatureProperty)((obj is SPFeatureProperty) ? obj : null);
				switch (val.Name)
				{
				case "InheritGlobalNavigation":
					publishingWeb.Navigation.InheritGlobal = bool.Parse(val.Value);
					break;
				case "InheritCurrentNavigation":
					publishingWeb.Navigation.InheritCurrent = bool.Parse(val.Value);
					break;
				case "ShowSiblings":
					publishingWeb.Navigation.ShowSiblings = bool.Parse(val.Value);
					break;
				case "IncludeSubSites":
				{
					bool flag2 = bool.Parse(val.Value);
					publishingWeb.Navigation.GlobalIncludeSubSites = flag2;
					publishingWeb.Navigation.CurrentIncludeSubSites = flag2;
					break;
				}
				case "IncludePages":
				{
					bool flag = bool.Parse(val.Value);
					publishingWeb.Navigation.GlobalIncludePages = flag;
					publishingWeb.Navigation.CurrentIncludePages = flag;
					break;
				}
				case "GlobalIncludeSubSites":
					publishingWeb.Navigation.GlobalIncludeSubSites = bool.Parse(val.Value);
					break;
				case "GlobalIncludePages":
					publishingWeb.Navigation.GlobalIncludePages = bool.Parse(val.Value);
					break;
				case "CurrentIncludeSubSites":
					publishingWeb.Navigation.CurrentIncludeSubSites = bool.Parse(val.Value);
					break;
				case "CurrentIncludePages":
					publishingWeb.Navigation.CurrentIncludePages = bool.Parse(val.Value);
					break;
				case "GlobalDynamicChildLimit":
					publishingWeb.Navigation.GlobalDynamicChildLimit = int.Parse(val.Value);
					break;
				case "CurrentDynamicChildLimit":
					publishingWeb.Navigation.CurrentDynamicChildLimit = int.Parse(val.Value);
					break;
				case "OrderingMethod":
					publishingWeb.Navigation.OrderingMethod = (OrderingMethod)Enum.Parse(typeof(OrderingMethod), val.Value);
					break;
				case "AutomaticSortingMathod":
				case "AutomaticSortingMethod":
					publishingWeb.Navigation.AutomaticSortingMethod = (AutomaticSortingMethod)Enum.Parse(typeof(AutomaticSortingMethod), val.Value);
					break;
				case "SortAscending":
					publishingWeb.Navigation.SortAscending = bool.Parse(val.Value);
					break;
				case "IncludeInGlobalNavigation":
					publishingWeb.IncludeInGlobalNavigation = bool.Parse(val.Value);
					break;
				case "IncludeInCurrentNavigation":
					publishingWeb.IncludeInCurrentNavigation = bool.Parse(val.Value);
					break;
				}
			}
			publishingWeb.SetBooleanProperty("NavigationPropertiesSet", newValue: true);
			publishingWeb.Update();
			if (publishingWeb.Web.Site.CompatibilityLevel >= 15)
			{
				FriendlyUrlUtilities.ActivateManagedNavigation(publishingWeb.Web);
			}
		});
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Definition, "receiverProperties.Definition");
		if ((int)receiverProperties.Definition.Scope == 3)
		{
			SPWeb val = (SPWeb)receiverProperties.Feature.Parent;
			if (val != null && val.AllProperties.ContainsKey("NavigationProperiesSet"))
			{
				val.AllProperties.Remove("NavigationPropertiesSet");
			}
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
