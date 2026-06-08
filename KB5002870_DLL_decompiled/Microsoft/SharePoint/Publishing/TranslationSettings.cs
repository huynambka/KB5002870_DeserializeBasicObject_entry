using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TranslationSettings
{
	internal bool IsMachineTranslationEnabled { get; private set; }

	internal bool IsHumanTranslationEnabled { get; private set; }

	internal CultureInfo HumanTranslationLanguage { get; private set; }

	internal CultureInfo MachineTranslationLanguage { get; private set; }

	private TranslationSettings(SPListItem variationLabelListItem)
	{
		IsMachineTranslationEnabled = CommonUtilities.GetBoolProperty(variationLabelListItem[FieldId.IsMachineTranslationEnabledFieldId], defaultVal: false);
		IsHumanTranslationEnabled = CommonUtilities.GetBoolProperty(variationLabelListItem[FieldId.IsHumanTranslationEnabledFieldId], defaultVal: false);
		HumanTranslationLanguage = GenerateCultureInfoFromStringLcid(CommonUtilities.GetTextFieldValue(variationLabelListItem, FieldId.HumanTranslationLanguageFieldId));
		MachineTranslationLanguage = GenerateCultureInfoFromStringLcid(CommonUtilities.GetTextFieldValue(variationLabelListItem, FieldId.MachineTranslationLanguageFieldId));
	}

	internal static TranslationSettings GenerateTranslationSettings(SPListItem variationLabelListItem)
	{
		CommonUtilities.ConfirmNotNull(variationLabelListItem, "variationLabelListItem");
		if (!IsTranslationFeatureEnabled(variationLabelListItem))
		{
			return null;
		}
		return new TranslationSettings(variationLabelListItem);
	}

	internal static bool IsTranslationFeatureEnabled(SPListItem variationLabelListItem)
	{
		return null != variationLabelListItem.ParentList.ParentWeb.Site.Features[SmsFeatureIds.Translation];
	}

	private static CultureInfo GenerateCultureInfoFromStringLcid(string stringLcid)
	{
		CultureInfo result = null;
		try
		{
			if (string.IsNullOrEmpty(stringLcid))
			{
				return null;
			}
			int culture = int.Parse(stringLcid, CultureInfo.InvariantCulture);
			result = new CultureInfo(culture);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(791698u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TranslationSettings.GenerateCultureInfoFromStringLcid: Specified string Lcid is not a valid int: {0}", stringLcid);
		}
		catch (CultureNotFoundException)
		{
			ULS.SendTraceTag(791699u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TranslationSettings.GenerateCultureInfoFromStringLcid: Specified string Lcid is not a valid Culture: {0}", stringLcid);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(791700u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TranslationSettings.GenerateCultureInfoFromStringLcid: Specified string Lcid cannot be negative: {0}", stringLcid);
		}
		return result;
	}
}
