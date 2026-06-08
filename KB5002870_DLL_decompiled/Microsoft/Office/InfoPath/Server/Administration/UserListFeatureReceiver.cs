using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Threading;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Administration;

internal sealed class UserListFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_02e5: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected O, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		if ((int)properties.Definition.Scope != 2)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High))
			{
				ULS.SendTraceTag(1832007734u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "FormServer support feature: activated called for unexpected feature: {0}", properties.Definition.Name);
			}
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007735u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support feature: activated {0}", properties.Definition.Name);
		}
		SPSite val = null;
		try
		{
			SPSite val2 = (SPSite)properties.Feature.Parent;
			SPWeb rootWeb = val2.RootWeb;
			EnsureFeature(rootWeb.Features, FormTemplateFields.WssDocumentLibraryWebFeatureId);
			bool convertedFilesListDetected = false;
			bool formTemplatesListDetected = false;
			NonAdminSolution.AccessSiteUnderSystemAccount(val2, delegate(SPSite revertedSite)
			{
				SPList wellKnownList2 = FormsService.GetWellKnownList(revertedSite, FormsService.KnownListName.FormTemplateLibrary);
				SPList wellKnownList3 = FormsService.GetWellKnownList(revertedSite, FormsService.KnownListName.ConvertedFiles);
				convertedFilesListDetected = wellKnownList3 != null;
				formTemplatesListDetected = wellKnownList2 != null;
			});
			if (!formTemplatesListDetected)
			{
				try
				{
					SPFolder val3 = rootWeb.Folders["FormServerTemplates"];
					if (val3.Exists && ((SPBaseCollection)val3.Files).Count == 0)
					{
						val3.Delete();
						val2 = new SPSite(val2.Url);
						val = val2;
						rootWeb = val2.RootWeb;
					}
				}
				catch (ArgumentException)
				{
				}
			}
			if (!convertedFilesListDetected || !formTemplatesListDetected)
			{
				UnensureFeature(rootWeb.Features, FormTemplateFields.SupportFeatureForContentWebId);
			}
			EnsureFeature(rootWeb.Features, FormTemplateFields.SupportFeatureForContentWebId);
			try
			{
				SPList wellKnownList = FormsService.GetWellKnownList(val2, FormsService.KnownListName.FormTemplateLibrary);
				SPDocumentLibrary val4 = (SPDocumentLibrary)(object)((wellKnownList is SPDocumentLibrary) ? wellKnownList : null);
				if (wellKnownList == null || val4 == null)
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorSupportFilesConfiguration, "FormServerTemplates");
				}
				ULS.SendTraceTag(1832007736u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support: updating FTL events");
				Type typeFromHandle = typeof(XsnItemEventReceiver);
				EnsureEventReceiver(wellKnownList, typeFromHandle, "Item Deleting Event Handler Preventing Ghosted Entry Delete", (SPEventReceiverType)3);
				EnsureEventReceiver(wellKnownList, typeFromHandle, "Item Deleting Event Handler Preventing Ghosted Entry Move", (SPEventReceiverType)9);
				EnsureEventReceiver(wellKnownList, typeFromHandle, "Item Deleting Event Handler Preventing Ghosted Entry Unghosting or Editing", (SPEventReceiverType)2);
				wellKnownList.EnableVersioning = false;
				wellKnownList.ContentTypesEnabled = false;
				wellKnownList.EnableFolderCreation = false;
				wellKnownList.AllowDeletion = false;
				string documentTemplateUrl = val4.DocumentTemplateUrl;
				val4.DocumentTemplateUrl = string.Empty;
				wellKnownList.Hidden = false;
				wellKnownList.Update();
				SPContentType val5 = EnsureFormContentType(val2, wellKnownList, automaticallyInstantiate: true);
				if (val5 != null)
				{
					List<SPContentTypeId> list = new List<SPContentTypeId>();
					SPContentType val6 = val2.RootWeb.ContentTypes[FormTemplateFields.FormTemplateContentTypeId];
					foreach (SPContentType item in (SPBaseCollection)wellKnownList.ContentTypes)
					{
						SPContentType val7 = item;
						SPContentTypeId id = val7.Id;
						if (!((SPContentTypeId)(ref id)).IsChildOf(val6.Id))
						{
							list.Add(val7.Id);
						}
					}
					foreach (SPContentTypeId item2 in list)
					{
						try
						{
							wellKnownList.ContentTypes.Delete(item2);
						}
						catch (SPException ex2)
						{
							SPException ex3 = ex2;
							ULS.SendTraceTag(1832007737u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Exception during ativation of Forms Services support feature at {0}. Exception:{1}", val2.Url, ((object)ex3).ToString());
						}
					}
					wellKnownList.ContentTypesEnabled = false;
					wellKnownList.Update();
				}
				else
				{
					val4.DocumentTemplateUrl = documentTemplateUrl;
					wellKnownList.Update();
				}
				EnsureAllFormsView(rootWeb, wellKnownList, val5);
				if (!convertedFilesListDetected)
				{
					ConfigureConverterFormsList(val2);
				}
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1832007777u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support: ignoring argument exception");
			}
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	private static void EnsureAllFormsView(SPWeb rootWeb, SPList list, SPContentType instantiatedContentType)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPView val = null;
		foreach (SPView item in (SPBaseCollection)list.Views)
		{
			SPView val2 = item;
			if (val2.Url.IndexOf("All Forms", StringComparison.OrdinalIgnoreCase) != -1)
			{
				val = val2;
				break;
			}
		}
		if (val == null)
		{
			val = list.DefaultView.Clone("All Forms", list.DefaultView.RowLimit, list.DefaultView.Paged, true);
		}
		string stringByCultureInfo = InfoPathResourceManager.GetStringByCultureInfo(InfoPathResourceManager.Ids.FormTemplatesListViewName, rootWeb.Locale);
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		try
		{
			SPUtility.SetThreadCulture(rootWeb);
			val.Title = stringByCultureInfo;
			if (instantiatedContentType != null)
			{
				ConfigureDefaultView(val);
			}
			else
			{
				val.Update();
			}
		}
		finally
		{
			SPUtility.SetThreadCulture(currentCulture, currentUICulture);
		}
	}

	private static void EnsureEventReceiver(SPList list, Type receiverClass, string receiverName, SPEventReceiverType eventReceiverType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		string fullName = receiverClass.FullName;
		string fullName2 = receiverClass.Assembly.FullName;
		bool flag = false;
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)list.EventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (string.Compare(val.Assembly, fullName2, StringComparison.Ordinal) == 0 && string.Compare(val.Class, fullName, StringComparison.Ordinal) == 0 && string.Compare(val.Name, receiverName, StringComparison.Ordinal) == 0)
			{
				flag = true;
			}
		}
		if (flag)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(1832007778u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormServer support feature: eventReceiver is already present on FTL siteUrl={0}, name={1}", list.ParentWeb.Site.Url, receiverName);
			}
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832007779u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormServer support feature: adding eventReceiver to FTL siteUrl={0}, name={1}", list.ParentWeb.Site.Url, receiverName);
		}
		SPEventReceiverDefinition val2 = list.EventReceivers.Add();
		val2.Assembly = fullName2;
		val2.Class = fullName;
		val2.Name = receiverName;
		val2.Type = eventReceiverType;
		val2.Update();
	}

	internal static SPContentType EnsureFormContentType(SPSite site, SPList list, bool automaticallyInstantiate)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = null;
		SPContentType val2 = site.RootWeb.ContentTypes[FormTemplateFields.FormTemplateContentTypeId];
		if (val2 != null)
		{
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val3 = item;
				SPContentTypeId id = val3.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(val2.Id))
				{
					val = val3;
				}
			}
			if (automaticallyInstantiate && val == null)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
				{
					ULS.SendTraceTag(1832007780u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormServer support feature: adding content type to the FTL siteUrl={0}", site.Url);
				}
				list.ContentTypes.Add(val2);
				val = EnsureFormContentType(site, list, automaticallyInstantiate: false);
			}
			else if (val == null && ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High))
			{
				ULS.SendTraceTag(1832007781u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "FormServer support feature: no FormTemplate content found on siteUrl={0}", site.Url);
			}
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1832007782u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "FormServer support feature: activated but no content type created siteUrl={0}", site.Url);
		}
		return val;
	}

	private static void EnsureFeature(SPFeatureCollection features, Guid featureId)
	{
		bool flag = false;
		foreach (SPFeature item in (IEnumerable<SPFeature>)features)
		{
			if (item.DefinitionId == featureId)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(1832007784u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support: required feature with ID={0} is already present.", featureId.ToString());
			return;
		}
		ULS.SendTraceTag(1832007785u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormServer support: activating required feature with ID={0}.", featureId.ToString());
		try
		{
			features.Add(featureId, true);
		}
		catch (DuplicateNameException)
		{
			ULS.SendTraceTag(1832007786u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "FormServer support: required feature with ID={0} was already activated", featureId.ToString());
		}
	}

	private static void UnensureFeature(SPFeatureCollection features, Guid featureId)
	{
		bool flag = false;
		foreach (SPFeature item in (IEnumerable<SPFeature>)features)
		{
			if (item.DefinitionId == featureId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(1832007787u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support: feature with ID={0} is not present on site as expected.", featureId.ToString());
		}
		else
		{
			ULS.SendTraceTag(1832007788u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormServer support: deactivating feature with ID={0}.", featureId.ToString());
			features.Remove(featureId);
		}
	}

	private static void ConfigureDefaultView(SPView view)
	{
		string[] array = new string[2] { "FormName", "FormDescription" };
		string[] array2 = new string[3] { "Last_x0020_Modified", "Modified", "Editor" };
		string[] array3 = array;
		foreach (string text in array3)
		{
			if (!view.ViewFields.Exists(text))
			{
				view.ViewFields.Add(text);
			}
		}
		string[] array4 = array2;
		foreach (string text2 in array4)
		{
			if (view.ViewFields.Exists(text2))
			{
				view.ViewFields.Delete(text2);
			}
		}
		string query = "<GroupBy Collapse=\"FALSE\"><FieldRef Name=\"FormCategory\"/></GroupBy><OrderBy><FieldRef Name=\"FormName\"/></OrderBy><Where><Neq><FieldRef Name=\"ShowInCatalog\"/><Value Type=\"Boolean\">0</Value></Neq></Where>";
		view.Query = query;
		view.Update();
	}

	internal static void ConfigureConverterFormsList(SPSite site)
	{
		SPList wellKnownList = FormsService.GetWellKnownList(site, FormsService.KnownListName.ConvertedFiles);
		if (wellKnownList == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorSupportFilesConfiguration, "IWConvertedForms");
		}
		bool allowAutomaticASPXPageIndexing = site.RootWeb.AllowAutomaticASPXPageIndexing;
		try
		{
			((SPSecurableObject)wellKnownList).BreakRoleInheritance(false);
			ULS.SendTraceTag(1832007789u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support: marking converted files list as hidden on: {0}", site.Url);
			wellKnownList.Hidden = true;
			wellKnownList.AllowDeletion = false;
			wellKnownList.Update();
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1832007790u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support: ignoring argument exception");
		}
		finally
		{
			if (allowAutomaticASPXPageIndexing != site.RootWeb.AllowAutomaticASPXPageIndexing)
			{
				site.RootWeb.AllowAutomaticASPXPageIndexing = allowAutomaticASPXPageIndexing;
				site.RootWeb.Update();
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if ((int)properties.Definition.Scope != 2)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High))
			{
				ULS.SendTraceTag(1832007791u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "User List feature deactivating called for unexpected feature: {0}", properties.Definition.Name);
			}
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007792u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support feature: deactivating {0}", properties.Definition.Name);
		}
		SPSite val = (SPSite)properties.Feature.Parent;
		UnensureFeature(val.RootWeb.Features, FormTemplateFields.SupportFeatureForContentWebId);
		try
		{
			SPList list = FormsService.GetWellKnownList(val, FormsService.KnownListName.FormTemplateLibrary);
			if (list != null && list.ItemCount == 0)
			{
				list.AllowDeletion = true;
				list.Update();
				list.Delete();
			}
			NonAdminSolution.AccessSiteUnderSystemAccount(val, delegate(SPSite revertedSite)
			{
				list = FormsService.GetWellKnownList(revertedSite, FormsService.KnownListName.ConvertedFiles);
				if (list != null && list.ItemCount == 0)
				{
					list.AllowDeletion = true;
					list.Update();
					list.Delete();
				}
			});
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1832007793u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support: ignoring argument exception");
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007794u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support feature: Installing {0}", properties.Definition.Name);
		}
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832007795u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormServer support feature: Uninstalling {0}", properties.Definition.Name);
		}
	}
}
