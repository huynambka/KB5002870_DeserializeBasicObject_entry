using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class VariationsTranslationFacade
{
	internal interface IVariationsTranslation
	{
		bool ResetTranslationState(SPListItem item);

		IEnumerable<CultureInfo> GetMachineTranslationLanguages(SPServiceContext context);
	}

	private static Assembly translationAssembly = Assembly.Load("Microsoft.SharePoint.Translation, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

	private static IVariationsTranslation singleton = (IVariationsTranslation)translationAssembly.CreateInstance("Microsoft.SharePoint.Translation.VariationsTranslation");

	internal static bool ResetTranslationState(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull(item, "item");
		if (singleton != null)
		{
			return singleton.ResetTranslationState(item);
		}
		return false;
	}

	internal static IEnumerable<CultureInfo> GetMachineTranslationLanguages(SPServiceContext context)
	{
		CommonUtilities.ConfirmNotNull(context, "context");
		List<CultureInfo> list = new List<CultureInfo>();
		if (singleton != null)
		{
			list.AddRange(singleton.GetMachineTranslationLanguages(context));
		}
		return list;
	}
}
