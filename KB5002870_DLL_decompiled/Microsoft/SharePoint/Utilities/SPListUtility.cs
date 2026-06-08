using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class SPListUtility
{
	internal static bool EnsureField(SPFieldCollection fields, string name, SPFieldType type, bool required)
	{
		bool result = false;
		SPField fieldByDisplayName = fields.GetFieldByDisplayName(name, bThrowException: false);
		if (fieldByDisplayName == null)
		{
			ULS.SendTraceTag(17637376u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureField: Adding field '{0}' of type '{1}' and required '{2}'.", name, type, required.ToString(CultureInfo.InvariantCulture));
			fields.Add(name, type, required);
			result = true;
		}
		return result;
	}

	internal static bool EnsureFieldType(SPFieldCollection fields, string name, SPFieldType type)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPListUtility.EnsureFieldType", TaggingUtilities.ReserveTag(17637377u), TaggingUtilities.ReserveTag(17637378u), TaggingUtilities.ReserveTag(17637379u));
		bool result = false;
		SPField fieldByDisplayName = fields.GetFieldByDisplayName(name, bThrowException: false);
		if (fieldByDisplayName == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17637380u), "Field not found in EnsureFieldType", new Dictionary<string, object> { { "FieldName", name } });
		}
		else if (fieldByDisplayName.Type != type)
		{
			fieldByDisplayName.Type = type;
			fieldByDisplayName.Update();
			result = true;
			sPReliabilityMonitor.Success();
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17637381u), "Field already have the right type, no need to update");
		}
		return result;
	}

	internal static bool EnsureFieldAsXml(SPFieldCollection fields, Guid fieldId, string schemaXml)
	{
		bool result = false;
		SPField fieldById = fields.GetFieldById(fieldId, bThrowException: false);
		if (fieldById == null)
		{
			ULS.SendTraceTag(17637382u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureFieldAsXml: Adding field id '{0}' with schema '{1}'.", fieldId.ToString("B"), schemaXml);
			fields.AddFieldAsXml(schemaXml, addToDefaultView: true, SPAddFieldOptions.AddFieldCheckDisplayName);
			result = true;
		}
		return result;
	}

	internal static bool EnsureFieldAsXml(SPFieldCollection fields, string name, string schemaXml)
	{
		bool result = false;
		SPField fieldByDisplayName = fields.GetFieldByDisplayName(name, bThrowException: false);
		if (fieldByDisplayName == null)
		{
			ULS.SendTraceTag(17637383u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureFieldAsXml: Adding field name '{0}' with schema '{1}'.", name, schemaXml);
			fields.AddFieldAsXml(schemaXml, addToDefaultView: true, SPAddFieldOptions.AddFieldCheckDisplayName);
			result = true;
		}
		return result;
	}

	internal static bool EnsureUniqueValuesColumn(SPList list, string internalName)
	{
		bool result = false;
		if (string.IsNullOrEmpty(internalName))
		{
			ULS.SendTraceTag(17637384u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListUtility.EnsureUniqueValuesColumn: the given column name [{0}] is null/blank, so just return with no-op", internalName);
			return false;
		}
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(internalName, bThrowException: false);
		if (fieldByInternalName == null)
		{
			ULS.SendTraceTag(17637385u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListUtility.EnsureUniqueValuesColumn: column with name [{0}] was not found, so just return with no-op", internalName);
			return false;
		}
		if (!fieldByInternalName.EnforceUniqueValues)
		{
			fieldByInternalName.Indexed = true;
			fieldByInternalName.EnforceUniqueValues = true;
			fieldByInternalName.Update();
			result = true;
		}
		return result;
	}

	internal static bool EnsureIndexedColumn(SPList list, string internalName)
	{
		bool result = false;
		if (string.IsNullOrEmpty(internalName))
		{
			ULS.SendTraceTag(17637386u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListUtility.EnsureIndexedColumn: the given column name [{0}] is null/blank, so just return with no-op", internalName);
			return false;
		}
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(internalName, bThrowException: false);
		if (fieldByInternalName == null)
		{
			ULS.SendTraceTag(17637387u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListUtility.EnsureIndexedColumn: column with name [{0}] was not found, so just return with no-op", internalName);
			return false;
		}
		if (!fieldByInternalName.Indexed)
		{
			fieldByInternalName.Indexed = true;
			fieldByInternalName.Update();
			result = true;
		}
		return result;
	}

	internal static bool EnsureEventReceiver(SPEventReceiverDefinitionCollection receivers, SPEventReceiverType type, string assemblyFullName, string className)
	{
		bool result = false;
		bool flag = false;
		foreach (SPEventReceiverDefinition receiver in receivers)
		{
			if (receiver.Type == type && receiver.Assembly == assemblyFullName && receiver.Class == className)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(17637388u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureEventReceiver: Adding event receiver of type '{0}', assembly '{1}, class '{2}'.", type.ToString(), assemblyFullName, className);
			receivers.Add(type, assemblyFullName, className);
			result = true;
		}
		return result;
	}

	internal static SPListItem RefreshListItem(SPWeb web, SPListItem targetListItem)
	{
		web.Invalidate();
		Guid listId;
		SPListItem result = (SPListItem)web.GetObjectForUrl(SPUrlUtility.CombineUrl(web.Url, targetListItem.Url), bExpandQuery: true, out listId);
		ULS.SendTraceTag(17637389u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.RefreshListItem: Updating targetListItem with most recent object");
		return result;
	}

	internal static SPField EnsureFieldOnWeb(SPWeb web, Guid fieldId, string fieldSchema, string fieldName)
	{
		SPField sPField = null;
		try
		{
			sPField = web.AvailableFields.GetFieldById(fieldId, bThrowException: false);
			if (sPField == null)
			{
				sPField = web.AvailableFields.GetFieldByInternalName(fieldName, bThrowException: false);
				if (sPField == null)
				{
					ULS.SendTraceTag(17637390u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPListUtility.EnsureFieldOnWeb: Cannot find the '{0} column on site '{1}', will attempt to add it", fieldName, web.Url);
					string strName = null;
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ManageWeb))
					{
						strName = web.Fields.AddFieldAsXml(fieldSchema, addToDefaultView: false, SPAddFieldOptions.Default);
						web.Update();
						web.Invalidate();
					}
					sPField = web.Fields.GetFieldByInternalName(strName, bThrowException: true);
				}
			}
		}
		catch (Exception ex)
		{
			if (web != null)
			{
				ULS.SendTraceTag(17637391u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPListUtility.EnsureFieldOnWeb: Failed to add '{0}' field as a site column on site '{1}'. Details: {2}", fieldName, web.Url, ex);
			}
		}
		return sPField;
	}

	internal static bool EnsureFieldOnList(SPList list, SPField siteColumn, out string fieldInternalName)
	{
		bool result = false;
		SPWeb parentWeb = list.ParentWeb;
		fieldInternalName = null;
		if (siteColumn != null)
		{
			SPField fieldById = list.Fields.GetFieldById(siteColumn.Id, bThrowException: false);
			if (fieldById == null)
			{
				ULS.SendTraceTag(17637392u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureFieldOnList: Cannot find the '{0}' column on list '{1}' under site '{2}', will attempt to add it from available site column", siteColumn.Title, list.Title, list.ParentWeb.Url);
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageLists))
				{
					bool allowUnsafeUpdates = parentWeb.AllowUnsafeUpdates;
					try
					{
						parentWeb.AllowUnsafeUpdates = true;
						fieldInternalName = list.Fields.Add(siteColumn);
						list.Update();
						result = true;
					}
					finally
					{
						parentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
			}
			else
			{
				fieldInternalName = fieldById.InternalName;
			}
		}
		return result;
	}
}
