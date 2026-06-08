using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal static class DocumentRouterProvisioner
{
	internal const string DropOffZoneRoutingForm = "DropOffZoneRoutingForm";

	internal const string DropOffZoneRecordSeriesName = "DropOffZoneRecordSeries";

	internal const string s_strWebProp_RRUGroupID = "_dlc_RepositoryUsersGroup";

	internal static readonly string RoutingListGroupByCTQuery = "<GroupBy Collapse=\"FALSE\"><FieldRef Name=\"" + RouterFieldNames.RoutingContentType + "\" /></GroupBy>\r\n            <OrderBy>\r\n                <FieldRef Name=\"" + RouterFieldNames.RoutingRulePriority + "\" />\r\n                <FieldRef Name=\"" + RouterFieldNames.RoutingRuleName + "\" />\r\n            </OrderBy>";

	internal static string RoutingListGroupByTargetQuery = "<GroupBy Collapse=\"FALSE\"><FieldRef Name=\"" + RouterFieldNames.RoutingTargetLibrary + "\" /></GroupBy><OrderBy><FieldRef Name=\"" + RouterFieldNames.RoutingTargetFolder + "\" /><FieldRef Name=\"" + RouterFieldNames.RoutingContentType + "\" /></OrderBy>";

	internal static string RoutingListGroupByCTViewName => Utility.GetResourceString(PolicyResourceManager.Ids.RoutingListGroupByCTViewName);

	internal static string RoutingListGroupByTargetViewName => Utility.GetResourceString(PolicyResourceManager.Ids.RoutingListGroupByTargetViewName);

	private static string[] RoutingListGroupByCTViewFields => new string[3]
	{
		"LinkTitle",
		RouterFieldNames.RoutingRulePriority,
		RouterFieldNames.RoutingTargetPath
	};

	private static string[] RoutingListGroupByTargetViewFields => new string[4]
	{
		"LinkTitle",
		RouterFieldNames.RoutingRulePriority,
		RouterFieldNames.RoutingContentType,
		RouterFieldNames.RoutingTargetPath
	};

	internal static void EnsureRoutingListContentTypes(SPList routingList)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)routingList, "routingList");
		SPContentTypeCollection contentTypes = routingList.ContentTypes;
		CommonUtilities.ConfirmNotNull((object)contentTypes, "rcts");
		List<SPContentTypeId> list = new List<SPContentTypeId>(((SPBaseCollection)contentTypes).Count);
		foreach (SPContentType item in (SPBaseCollection)contentTypes)
		{
			SPContentType val = item;
			if (val.Parent != null)
			{
				SPContentTypeId id = val.Parent.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.RoutingRule))
				{
					continue;
				}
			}
			list.Add(val.Id);
		}
		foreach (SPContentTypeId item2 in list)
		{
			contentTypes.Delete(item2);
		}
	}

	internal static void UpdateRouterFieldOnList(SPList routingList)
	{
		Router.UpdateRouterFieldOnList(routingList);
	}

	internal static void EnsureRoutingListViews(SPList routingList)
	{
		CommonUtilities.ConfirmNotNull((object)routingList, "routingList");
		SPView val = null;
		SPView val2 = null;
		SPViewCollection views = routingList.Views;
		if (views == null)
		{
			ULS.SendTraceTag(2020569714u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Unexpected Null Views returned from List {0} in {1}", routingList.Title, routingList.ParentWebUrl);
			return;
		}
		if (((SPBaseCollection)views).Count > 0)
		{
			try
			{
				val = views[RoutingListGroupByCTViewName];
			}
			catch (ArgumentException)
			{
				val = null;
			}
			try
			{
				val2 = views[RoutingListGroupByTargetViewName];
			}
			catch (ArgumentException)
			{
				val2 = null;
			}
		}
		if (val == null)
		{
			StringCollection stringCollection = new StringCollection();
			stringCollection.AddRange(RoutingListGroupByCTViewFields);
			views.Add(RoutingListGroupByCTViewName, stringCollection, RoutingListGroupByCTQuery, 100u, true, true);
		}
		if (val2 == null)
		{
			StringCollection stringCollection2 = new StringCollection();
			stringCollection2.AddRange(RoutingListGroupByTargetViewFields);
			views.Add(RoutingListGroupByTargetViewName, stringCollection2, RoutingListGroupByTargetQuery, 100u, true, false);
		}
	}

	internal static void EnsureDropOffZoneContentTypes(SPList dropOffZone)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)dropOffZone, "dropOffZone");
		SPContentTypeCollection contentTypes = dropOffZone.ContentTypes;
		CommonUtilities.ConfirmNotNull((object)contentTypes, "cts");
		foreach (SPContentType item in (SPBaseCollection)contentTypes)
		{
			SPContentType val = item;
			if (!val.Sealed && !val.ReadOnly)
			{
				val.EditFormTemplateName = "DropOffZoneRoutingForm";
				val.Update(false, true);
			}
		}
		dropOffZone.ContentTypesEnabled = true;
		SPField val2 = null;
		Guid routingExistingProperties = RouterFieldIds.RoutingExistingProperties;
		try
		{
			val2 = dropOffZone.Fields[routingExistingProperties];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1634546805u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Verbose, "Unable to retrieve {0} field", routingExistingProperties);
		}
		if (val2 == null)
		{
			string strFieldXml = string.Concat("<Field Type='Note' ID='", routingExistingProperties, "' DisplayName='$Resources:dlccore, DocumentRoutingExistingProperties_DisplayName;' StaticName='", RouterFieldNames.RoutingExistingProperties, "' Name='", RouterFieldNames.RoutingExistingProperties, "' Sealed='TRUE' ShowInDisplayForm='FALSE' ShowInNewForm='FALSE' ShowInEditForm='FALSE' ShowInFileDlg='FALSE' Required='FALSE'/>");
			val2 = CommonUtility.EnsureSetupListField(dropOffZone, RouterFieldNames.RoutingExistingProperties, strFieldXml, fAddToDefaultView: false, (SPAddFieldOptions)12);
		}
	}

	internal static void EnsureSetupOFUGroup(SPWeb web)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		ULS.SendTraceTag(963342386u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Verbose, "Setting records repository user group.");
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPGroupCollection siteGroups = web.SiteGroups;
		SPGroup val = null;
		if (((StringDictionary)(object)web.Properties).ContainsKey("_dlc_RepositoryUsersGroup"))
		{
			try
			{
				val = siteGroups.GetByID(int.Parse(((StringDictionary)(object)web.Properties)["_dlc_RepositoryUsersGroup"], NumberFormatInfo.InvariantInfo));
			}
			catch
			{
				ULSEvent.eventDlcRtgUserGroupGone_s.Send(web.Url);
			}
		}
		if (val != null)
		{
			return;
		}
		string text = Utility.FixSharePointGroupName(web.Name);
		string resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.RecordsRepository_UGroupName);
		string text2 = (string.IsNullOrEmpty(text) ? Utility.GetResourceString(PolicyResourceManager.Ids.RecordsRepository_UGroupName0) : string.Format(CultureInfo.InvariantCulture, resourceString, new object[1] { text }));
		string resourceString2 = Utility.GetResourceString(PolicyResourceManager.Ids.RecordsRepository_OFUGroupRoleName);
		SPRoleDefinition val2 = null;
		try
		{
			val2 = web.RoleDefinitions[resourceString2];
		}
		catch (SPException)
		{
			val2 = new SPRoleDefinition();
			val2.Name = resourceString2;
			val2.Description = Utility.GetResourceString(PolicyResourceManager.Ids.RecordsRepository_OFUGroupRoleDesc);
			val2.BasePermissions = (SPBasePermissions)137439019008L;
			SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
			firstUniqueRoleDefinitionWeb.RoleDefinitions.Add(val2);
			val2 = firstUniqueRoleDefinitionWeb.RoleDefinitions[resourceString2];
		}
		int num = 0;
		try
		{
			while (true)
			{
				val = siteGroups[text2];
				num++;
				text2 = string.Format(CultureInfo.InvariantCulture, Utility.GetResourceString(PolicyResourceManager.Ids.RecordsRepository_UGroupNameWithIndex), new object[2]
				{
					text,
					num.ToString(CultureInfo.InvariantCulture)
				});
			}
		}
		catch
		{
			SPUser systemAccount = web.Site.SystemAccount;
			siteGroups.Add(text2, (SPMember)(object)web.CurrentUser, systemAccount, Utility.GetResourceString(PolicyResourceManager.Ids.RecordsRepository_UGroupDesc));
			val = siteGroups[text2];
			if (web.AssociatedOwnerGroup != null)
			{
				val.Owner = (SPMember)(object)web.AssociatedOwnerGroup;
			}
			else
			{
				val.Owner = (SPMember)(object)val;
			}
			val.Update();
			if (val2 != null)
			{
				SPRoleAssignment val3 = new SPRoleAssignment((SPPrincipal)(object)val);
				SPRoleDefinitionBindingCollection val4 = new SPRoleDefinitionBindingCollection();
				val4.Add(val2);
				val3.ImportRoleDefinitionBindings(val4);
				((SPSecurableObject)web.FirstUniqueAncestorWeb).RoleAssignments.Add(val3);
			}
			((StringDictionary)(object)web.Properties)["_dlc_RepositoryUsersGroup"] = ((SPMember)val).ID.ToString(CultureInfo.InvariantCulture);
			web.Properties.Update();
		}
	}
}
