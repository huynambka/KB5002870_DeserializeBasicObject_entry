using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class TranslatableList
{
	internal bool VendorTranslationEnabled => TranslatableWeb.VendorTranslationEnabled;

	internal bool MachineTranslationEnabled => TranslatableWeb.MachineTranslationEnabled;

	internal bool HasTranslationFields
	{
		get
		{
			SPFieldCollection fields = List.Fields;
			foreach (Guid translationListFieldId in TranslationListFieldIds)
			{
				if (!fields.Contains(translationListFieldId))
				{
					return false;
				}
			}
			return true;
		}
	}

	internal SPBasePermissions RightsRequiredToExportMultipleItems
	{
		get
		{
			if (!TranslatableWeb.IsVariationTarget)
			{
				return (SPBasePermissions)65799;
			}
			return (SPBasePermissions)65797;
		}
	}

	internal SPBasePermissions RightsRequiredToExportSingleItem
	{
		get
		{
			if (!TranslatableWeb.IsVariationTarget)
			{
				return (SPBasePermissions)65543;
			}
			return (SPBasePermissions)65541;
		}
	}

	internal SPBasePermissions RightsRequiredToImportMultipleItems => RightsRequiredToExportMultipleItems;

	internal SPBasePermissions RightsRequiredToImportSingleItem => RightsRequiredToExportSingleItem;

	internal TranslatableSite TranslatableSite => TranslatableWeb.TranslatableSite;

	internal TranslatableWeb TranslatableWeb { get; private set; }

	internal SPList List { get; private set; }

	internal static ReadOnlyCollection<Guid> TranslationListFieldIds => new ReadOnlyCollection<Guid>(new Guid[3]
	{
		TranslationFieldIds.TranslationLanguage,
		TranslationFieldIds.TranslationStatus,
		TranslationFieldIds.TranslatorName
	});

	internal static ReadOnlyCollection<SPListTemplateType> TranslatableListTemplateTypes => new ReadOnlyCollection<SPListTemplateType>((IList<SPListTemplateType>)(object)new SPListTemplateType[3]
	{
		(SPListTemplateType)100,
		(SPListTemplateType)101,
		(SPListTemplateType)104
	});

	private TranslatableList(SPList list, TranslatableWeb translatableWeb)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		CommonUtilities.ConfirmNotNull((object)translatableWeb, "translatableWeb");
		List = list;
		TranslatableWeb = translatableWeb;
	}

	internal static bool IsTranslatableList(SPList list, TranslatableWeb translatableWeb = null)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		if (translatableWeb != null && translatableWeb.Web != list.ParentWeb)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListWebNotParent"), "translatableWeb");
		}
		try
		{
			EnsureTranslationPreconditions(list, ref translatableWeb);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	internal static TranslatableList GetTranslatableList(SPList list, TranslatableWeb translatableWeb = null)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		if (translatableWeb != null && translatableWeb.Web != list.ParentWeb)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListWebNotParent"), "translatableWeb");
		}
		try
		{
			EnsureTranslationPreconditions(list, ref translatableWeb);
			return new TranslatableList(list, translatableWeb);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639183u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableList.GetTranslatableList: Failed to create TranslatableList.  (Title: {0}, Id: {1}, Web: {2}, Site: {3}, Exception: {4})", list.Title, list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID, ex);
			throw;
		}
	}

	internal void EnsureListHasTranslationFields()
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Invalid comparison between Unknown and I4
		if (!HasTranslationFields)
		{
			ULS.SendTraceTag(1639184u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableList.EnsureListHasTranslationFields: Attempting to add translation fields to list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, List.ParentWeb.ID, List.ParentWeb.Site.ID);
			bool isVariationTarget = TranslatableWeb.IsVariationTarget;
			SPFieldCollection availableFields = List.ParentWeb.AvailableFields;
			SPFieldCollection fields = List.Fields;
			foreach (Guid translationListFieldId in TranslationListFieldIds)
			{
				if (!fields.Contains(translationListFieldId))
				{
					bool flag = !isVariationTarget || translationListFieldId != TranslationFieldIds.TranslationLanguage;
					SPField val = availableFields[translationListFieldId];
					fields.AddFieldAsXml(val.SchemaXmlWithResourceTokens, flag, (SPAddFieldOptions)12);
					ULS.SendTraceTag(1639185u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableList.EnsureListHasTranslationFields: Added field {0} to list. (Title: {1}, Id: {2}, Web: {3}, Site: {4})", val.Title, List.Title, List.ID, List.ParentWeb.ID, List.ParentWeb.Site.ID);
				}
			}
			List.Update();
			bool flag2 = false;
			SPView defaultView = List.DefaultView;
			if ((int)List.BaseType == 1 || PublishingPage.IsPagesLibrary(List))
			{
				flag2 |= MoveFieldInView(defaultView, fields[TranslationFieldIds.TranslationStatus], 2);
				flag2 |= MoveFieldInView(defaultView, fields[TranslationFieldIds.TranslatorName], 3);
			}
			if (flag2)
			{
				defaultView.Update();
			}
			ULS.SendTraceTag(1639186u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableList.EnsureListHasTranslationFields: Successfully added translation fields to list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, List.ParentWeb.ID, List.ParentWeb.Site.ID);
		}
		else
		{
			ULS.SendTraceTag(1639187u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableList.EnsureListHasTranslationFields: List already has translation fields.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, List.ParentWeb.ID, List.ParentWeb.Site.ID);
		}
	}

	internal void EnsureUserMayExportSingleItem(SPUser user)
	{
		if (!MayUserExportSingleItem(user))
		{
			ULS.SendTraceTag(2431055u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableList.EnsureUserMayExportSingleItem: User does not have permission to export from this list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, List.ParentWeb.ID, List.ParentWeb.Site.ID);
			throw new UnauthorizedAccessException(TranslationResources.GetString("ErrorTranslatableListInsufficientExportPermissions"));
		}
	}

	internal void EnsureUserMayExportMultipleItems(SPUser user)
	{
		if (!MayUserExportMultipleItems(user))
		{
			ULS.SendTraceTag(2431056u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableList.EnsureUserMayExportMultipleItems: User does not have permission to export multiple items from this list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, List.ParentWeb.ID, List.ParentWeb.Site.ID);
			throw new UnauthorizedAccessException(TranslationResources.GetString("ErrorTranslatableListInsufficientExportPermissions"));
		}
	}

	internal void EnsureUserMayImportSingleItem(SPUser user)
	{
		if (!MayUserImportSingleItem(user))
		{
			ULS.SendTraceTag(2431057u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableList.EnsureUserMayImportMultipleItems: User does not have permission to import to this list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, List.ParentWeb.ID, List.ParentWeb.Site.ID);
			throw new UnauthorizedAccessException(TranslationResources.GetString("ErrorTranslatableListInsufficientImportPermissions"));
		}
	}

	internal void EnsureUserMayImportMultipleItems(SPUser user)
	{
		if (!MayUserImportMultipleItems(user))
		{
			ULS.SendTraceTag(2431058u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableList.EnsureUserMayImportMultipleItems: User does not have permission to import multiple items to this list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", List.Title, List.ID, List.ParentWeb.ID, List.ParentWeb.Site.ID);
			throw new UnauthorizedAccessException(TranslationResources.GetString("ErrorTranslatableListInsufficientImportPermissions"));
		}
	}

	internal bool MayUserExportSingleItem(SPUser user)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)user, "user");
		return List.DoesUserHavePermissions(user, RightsRequiredToExportSingleItem);
	}

	internal bool MayUserExportMultipleItems(SPUser user)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)user, "user");
		return List.DoesUserHavePermissions(user, RightsRequiredToExportMultipleItems);
	}

	internal bool MayUserImportSingleItem(SPUser user)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)user, "user");
		return List.DoesUserHavePermissions(user, RightsRequiredToImportSingleItem);
	}

	internal bool MayUserImportMultipleItems(SPUser user)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)user, "user");
		return List.DoesUserHavePermissions(user, RightsRequiredToImportMultipleItems);
	}

	internal void RequireVendorTranslationEnabled()
	{
		if (!VendorTranslationEnabled)
		{
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListVendorTranslationDisabled"));
		}
	}

	internal void RequireMachineTranslationEnabled()
	{
		if (!MachineTranslationEnabled)
		{
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListMachineTranslationDisabled"));
		}
	}

	private static bool MoveFieldInView(SPView view, SPField field, int index)
	{
		CommonUtilities.ConfirmNotNull((object)view, "view");
		CommonUtilities.ConfirmNotNull((object)field, "field");
		if (index >= ((SPBaseCollection)view.ViewFields).Count || index < 0)
		{
			ULS.SendTraceTag(2183955u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableList.MoveFieldInView: Index out of range for view, will not move. (Field: {0}, View: {1}, Index: {2})", field.InternalName, view.Title, index);
			return false;
		}
		if (view.ViewFields.Exists(field.InternalName) && view.ViewFields[index] != field.InternalName)
		{
			view.ViewFields.MoveFieldTo(field.InternalName, index);
			return true;
		}
		if (view.ViewFields.Exists(field.InternalName))
		{
			ULS.SendTraceTag(2130178u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableList.MoveFieldInView: Field already is located at the given index of the view.  (Field: {0}, View: {1}, Index: {2})", field.InternalName, view.Title, index);
		}
		else
		{
			ULS.SendTraceTag(2130179u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableList.MoveFieldInView: Field does not exist in the given view.  (Field: {0}, View: {1}, Index: {2})", field.InternalName, view.Title, index);
		}
		return false;
	}

	private static void EnsureTranslationPreconditions(SPList list, ref TranslatableWeb translatableWeb)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)list, "list");
		if (translatableWeb == null)
		{
			if (!TranslatableWeb.IsTranslatableWeb(list.ParentWeb))
			{
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListWebNotTranslatable"), "list");
			}
			translatableWeb = TranslatableWeb.GetTranslatableWeb(list.ParentWeb);
		}
		if (!IsSupportedTemplate(list.BaseTemplate, translatableWeb))
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListUnsupportedTemplate"), "list");
		}
		if (list.IrmEnabled)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListIrmEnabled"), "list");
		}
	}

	private static bool IsSupportedTemplate(SPListTemplateType template, TranslatableWeb translatableWeb)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		CommonUtilities.ConfirmNotNull((object)template, "template");
		CommonUtilities.ConfirmNotNull((object)translatableWeb, "translatableWeb");
		bool flag = TranslatableListTemplateTypes.Contains(template);
		if (!flag && (int)template == 850)
		{
			flag = translatableWeb.IsVariationTarget;
		}
		return flag;
	}
}
