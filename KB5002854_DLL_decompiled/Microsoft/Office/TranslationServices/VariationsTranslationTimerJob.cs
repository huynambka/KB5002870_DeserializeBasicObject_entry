using System.Collections.Generic;
using System.Reflection;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.TranslationServices;

[ClientCallableType(ServerTypeId = "0E043428-89F2-4747-B485-BC6D77C90A11")]
public static class VariationsTranslationTimerJob
{
	internal interface IVariationsTranslationTimerJob
	{
		void ExportItems(SPList list, IEnumerable<int> itemIds, IEnumerable<string> addressesToEmail);

		void ExportItemsRequiringTranslation(SPList list, IEnumerable<string> addressesToEmail);

		void MachineTranslateItems(SPList list, IEnumerable<int> itemIds, IEnumerable<string> addressesToEmail);

		void MachineTranslateItemsRequiringTranslation(SPList list, IEnumerable<string> addressesToEmail);

		void ImportTranslationPackage(string translatorName, SPWeb targetWeb, int packageId, IEnumerable<string> addressesToEmail);
	}

	private static Assembly translationAssembly = Assembly.Load("Microsoft.SharePoint.Translation, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

	private static IVariationsTranslationTimerJob singleton = (IVariationsTranslationTimerJob)translationAssembly.CreateInstance("Microsoft.SharePoint.Translation.VariationsTranslationTimerJob");

	public static void ExportItems(SPList list, IEnumerable<int> itemIds, IEnumerable<string> addressesToEmail)
	{
		singleton.ExportItems(list, itemIds, addressesToEmail);
	}

	public static void ExportItems(SPList list, IEnumerable<int> itemIds)
	{
		ExportItems(list, itemIds, null);
	}

	[ClientCallableMethod(Name = "ExportItems")]
	internal static void ExportItemsClient(string list, int[] itemIds, string[] addressesToEmail)
	{
		ExportItems(SPContext.Current.Web.GetList(list), itemIds, addressesToEmail);
	}

	public static void ExportItemsRequiringTranslation(SPList list, IEnumerable<string> addressesToEmail)
	{
		singleton.ExportItemsRequiringTranslation(list, addressesToEmail);
	}

	public static void ExportItemsRequiringTranslation(SPList list)
	{
		ExportItemsRequiringTranslation(list, null);
	}

	[ClientCallableMethod(Name = "ExportItemsRequiringTranslation")]
	internal static void ExportItemsRequiringTranslationClient(string list, string[] addressesToEmail)
	{
		ExportItemsRequiringTranslation(SPContext.Current.Web.GetList(list), addressesToEmail);
	}

	public static void MachineTranslateItems(SPList list, IEnumerable<int> itemIds, IEnumerable<string> addressesToEmail)
	{
		singleton.MachineTranslateItems(list, itemIds, addressesToEmail);
	}

	public static void MachineTranslateItems(SPList list, IEnumerable<int> itemIds)
	{
		MachineTranslateItems(list, itemIds, null);
	}

	[ClientCallableMethod(Name = "MachineTranslateItems")]
	internal static void MachineTranslateItemsClient(string list, int[] itemIds, string[] addressesToEmail)
	{
		MachineTranslateItems(SPContext.Current.Web.GetList(list), itemIds, addressesToEmail);
	}

	public static void MachineTranslateItemsRequiringTranslation(SPList list, IEnumerable<string> addressesToEmail)
	{
		singleton.MachineTranslateItemsRequiringTranslation(list, addressesToEmail);
	}

	public static void MachineTranslateItemsRequiringTranslation(SPList list)
	{
		MachineTranslateItemsRequiringTranslation(list, null);
	}

	[ClientCallableMethod(Name = "MachineTranslateItemsRequiringTranslation")]
	internal static void MachineTranslateItemsRequiringTranslationClient(string list, string[] addressesToEmail)
	{
		MachineTranslateItemsRequiringTranslation(SPContext.Current.Web.GetList(list), addressesToEmail);
	}

	public static void ImportTranslationPackage(string translatorName, SPWeb targetWeb, int packageId, IEnumerable<string> addressesToEmail)
	{
		singleton.ImportTranslationPackage(translatorName, targetWeb, packageId, addressesToEmail);
	}

	public static void ImportTranslationPackage(string translatorName, SPWeb targetWeb, int packageId)
	{
		ImportTranslationPackage(translatorName, targetWeb, packageId, null);
	}

	[ClientCallableMethod(Name = "ImportTranslationPackage")]
	internal static void ImportTranslationPackageClient(string translatorName, int packageId, string[] addressesToEmail)
	{
		ImportTranslationPackage(translatorName, SPContext.Current.Web, packageId, addressesToEmail);
	}
}
