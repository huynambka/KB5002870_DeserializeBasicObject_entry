using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SpellerLanguages
{
	private static bool isInitialized;

	private static ICollection<int> languageList14;

	private static ICollection<int> languageList15;

	private static object lockObject = new object();

	public static int Default
	{
		get
		{
			Initialize();
			int result = -1;
			SPContext current = SPContext.Current;
			if (current == null)
			{
				return result;
			}
			checked
			{
				int num = (int)current.Web.RegionalSettings.LocaleId;
				int num2 = (int)current.Web.Language;
				int lCID = current.Web.RegionalSettings.ServerLanguage.LCID;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				ICollection<int> languageList = GetLanguageList(SPUtility.ContextCompatibilityLevel);
				foreach (int item in languageList)
				{
					if (item == num)
					{
						flag = true;
					}
					if (item == num2)
					{
						flag2 = true;
					}
					if (item == lCID)
					{
						flag3 = true;
					}
				}
				if (flag)
				{
					result = num;
				}
				else if (flag2)
				{
					result = num2;
				}
				else if (flag3)
				{
					result = lCID;
				}
				return result;
			}
		}
	}

	public static ICollection<int> List => GetLanguageList(SPUtility.ContextCompatibilityLevel);

	private SpellerLanguages()
	{
	}

	private static void Initialize()
	{
		if (isInitialized)
		{
			return;
		}
		lock (lockObject)
		{
			if (!isInitialized)
			{
				LanguageIdServices languageIdServices = new LanguageIdServices();
				languageList15 = languageIdServices.GetInstalledSpellers();
				languageList14 = languageIdServices.GetInstalledSpellers14();
				isInitialized = true;
			}
		}
	}

	internal static ICollection<int> GetLanguageList(int compatibilityLevel)
	{
		Initialize();
		if (compatibilityLevel >= 15)
		{
			return languageList15;
		}
		return languageList14;
	}
}
