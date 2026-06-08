using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Translation;

internal class VariationsTranslation : IVariationsTranslation
{
	public bool ResetTranslationState(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		return TranslatableListItem.ResetTranslationState(item);
	}

	public IEnumerable<CultureInfo> GetMachineTranslationLanguages(SPServiceContext context)
	{
		//IL_0028: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)context, "context");
		List<CultureInfo> list = new List<CultureInfo>();
		try
		{
			if (TranslationJob.IsServiceEnabled(context))
			{
				list.AddRange(TranslationJob.EnumerateSupportedLanguages(context));
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2232712u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "VariationsTranslation.GetMachineTranslationLanguages: Caught SPException (Exception: {0})", ex2);
		}
		catch (InvalidOperationException ex3)
		{
			ULS.SendTraceTag(2232713u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "VariationsTranslation.GetMachineTranslationLanguages: Caught InvalidOperationException (Exception: {0})", ex3);
		}
		return list;
	}
}
