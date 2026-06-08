using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class XsnItemEventReceiver : SPItemEventReceiver
{
	public override void ItemUpdating(SPItemEventProperties properties)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CancelForAdminTemplate(properties);
		if ((int)((SPEventPropertiesBase)properties).Status != 0)
		{
			ULS.SendTraceTag(1832018231u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Attempt to update admin deployed solution. Canceling. ({0})", properties.BeforeUrl);
		}
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CancelForAdminTemplate(properties);
		if ((int)((SPEventPropertiesBase)properties).Status != 0)
		{
			ULS.SendTraceTag(1832018232u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Attempt to delete admin deployed solution. Canceling. ({0})", properties.BeforeUrl);
		}
	}

	public override void ItemFileMoving(SPItemEventProperties properties)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CancelForAdminTemplate(properties);
		if ((int)((SPEventPropertiesBase)properties).Status != 0)
		{
			ULS.SendTraceTag(1832018233u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Attempt to move admin deployed solution. Canceling. ({0})", properties.BeforeUrl);
		}
	}

	private static void CancelForAdminTemplate(SPItemEventProperties properties)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (GenericUtils.FindMethodOnStack(typeof(XsnFeatureReceiver), null))
		{
			ULS.SendTraceTag(1832018273u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Operation on admin deployed solution allowed for known caller. ({0})", properties.BeforeUrl);
			return;
		}
		SPListItem listItem = properties.ListItem;
		if (listItem != null)
		{
			if ((int)((SPEventPropertiesBase)properties).EventType != 3 && CategoryChanged(properties))
			{
				return;
			}
			SPSite site = listItem.ParentList.ParentWeb.Site;
			FormTemplate formTemplate = TryGetFormTemplate(site, listItem);
			if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
			{
				SPFeatureDefinition val = ((SPPersistedObject)formTemplate).Farm.FeatureDefinitions[formTemplate.FeatureId];
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorItemModificationBlocked), new object[1] { val.Name });
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832018274u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Operation ({0}) is {1} for item in FTL: ({2})", ((object)((SPEventPropertiesBase)properties).EventType).ToString(), ((int)((SPEventPropertiesBase)properties).Status != 0) ? "CANCELED" : "ALLOWED", properties.BeforeUrl);
		}
	}

	private static bool CategoryChanged(SPItemEventProperties properties)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (object beforeProperty in properties.BeforeProperties)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)beforeProperty;
			dictionary[dictionaryEntry.Key.ToString()] = dictionaryEntry.Value.ToString();
		}
		foreach (object afterProperty in properties.AfterProperties)
		{
			DictionaryEntry dictionaryEntry2 = (DictionaryEntry)afterProperty;
			string text = dictionaryEntry2.Key.ToString();
			switch (text)
			{
			case "vti_timelastmodified":
			case "vti_modifiedby":
			case "vti_doclibmodstat":
			case "ShowInCatalog":
			case "FormCategory":
				continue;
			}
			if (!dictionary.TryGetValue(text, out var value) || !string.Equals(value, dictionaryEntry2.Value.ToString(), StringComparison.Ordinal))
			{
				return false;
			}
		}
		return true;
	}

	private static FormTemplate TryGetFormTemplate(SPSite site, SPListItem item)
	{
		string name = item.File.Name;
		FormsService local = FormsService.GetLocal();
		return local.FormTemplates.TryGetFormTemplate(site, name);
	}
}
