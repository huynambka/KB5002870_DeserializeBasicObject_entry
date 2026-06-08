using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200206B RID: 8299
	internal class SPListUtility
	{
		// Token: 0x06014664 RID: 83556 RVA: 0x007E4604 File Offset: 0x007E2804
		internal static bool EnsureField(SPFieldCollection fields, string name, SPFieldType type, bool required)
		{
			bool flag = false;
			if (fields.GetFieldByDisplayName(name, false) == null)
			{
				ULS.SendTraceTag(17637376U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureField: Adding field '{0}' of type '{1}' and required '{2}'.", new object[]
				{
					name,
					type,
					required.ToString(CultureInfo.InvariantCulture)
				});
				fields.Add(name, type, required);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06014665 RID: 83557 RVA: 0x007E4668 File Offset: 0x007E2868
		internal static bool EnsureFieldType(SPFieldCollection fields, string name, SPFieldType type)
		{
			bool flag2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPListUtility.EnsureFieldType", TaggingUtilities.ReserveTag(17637377U), TaggingUtilities.ReserveTag(17637378U), TaggingUtilities.ReserveTag(17637379U), SPLogType.Engagement, null))
			{
				bool flag = false;
				SPField fieldByDisplayName = fields.GetFieldByDisplayName(name, false);
				if (fieldByDisplayName == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17637380U), "Field not found in EnsureFieldType", new Dictionary<string, object> { { "FieldName", name } });
				}
				else if (fieldByDisplayName.Type != type)
				{
					fieldByDisplayName.Type = type;
					fieldByDisplayName.Update();
					flag = true;
					spreliabilityMonitor.Success(null);
				}
				else
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17637381U), "Field already have the right type, no need to update", null);
				}
				flag2 = flag;
			}
			return flag2;
		}

		// Token: 0x06014666 RID: 83558 RVA: 0x007E4730 File Offset: 0x007E2930
		internal static bool EnsureFieldAsXml(SPFieldCollection fields, Guid fieldId, string schemaXml)
		{
			bool flag = false;
			if (fields.GetFieldById(fieldId, false) == null)
			{
				ULS.SendTraceTag(17637382U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureFieldAsXml: Adding field id '{0}' with schema '{1}'.", new object[]
				{
					fieldId.ToString("B"),
					schemaXml
				});
				fields.AddFieldAsXml(schemaXml, true, SPAddFieldOptions.AddFieldCheckDisplayName);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06014667 RID: 83559 RVA: 0x007E478C File Offset: 0x007E298C
		internal static bool EnsureFieldAsXml(SPFieldCollection fields, string name, string schemaXml)
		{
			bool flag = false;
			if (fields.GetFieldByDisplayName(name, false) == null)
			{
				ULS.SendTraceTag(17637383U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureFieldAsXml: Adding field name '{0}' with schema '{1}'.", new object[] { name, schemaXml });
				fields.AddFieldAsXml(schemaXml, true, SPAddFieldOptions.AddFieldCheckDisplayName);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06014668 RID: 83560 RVA: 0x007E47DC File Offset: 0x007E29DC
		internal static bool EnsureUniqueValuesColumn(SPList list, string internalName)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(internalName))
			{
				ULS.SendTraceTag(17637384U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListUtility.EnsureUniqueValuesColumn: the given column name [{0}] is null/blank, so just return with no-op", new object[] { internalName });
				return false;
			}
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(internalName, false);
			if (fieldByInternalName == null)
			{
				ULS.SendTraceTag(17637385U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListUtility.EnsureUniqueValuesColumn: column with name [{0}] was not found, so just return with no-op", new object[] { internalName });
				return false;
			}
			if (!fieldByInternalName.EnforceUniqueValues)
			{
				fieldByInternalName.Indexed = true;
				fieldByInternalName.EnforceUniqueValues = true;
				fieldByInternalName.Update();
				flag = true;
			}
			return flag;
		}

		// Token: 0x06014669 RID: 83561 RVA: 0x007E486C File Offset: 0x007E2A6C
		internal static bool EnsureIndexedColumn(SPList list, string internalName)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(internalName))
			{
				ULS.SendTraceTag(17637386U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListUtility.EnsureIndexedColumn: the given column name [{0}] is null/blank, so just return with no-op", new object[] { internalName });
				return false;
			}
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(internalName, false);
			if (fieldByInternalName == null)
			{
				ULS.SendTraceTag(17637387U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListUtility.EnsureIndexedColumn: column with name [{0}] was not found, so just return with no-op", new object[] { internalName });
				return false;
			}
			if (!fieldByInternalName.Indexed)
			{
				fieldByInternalName.Indexed = true;
				fieldByInternalName.Update();
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601466A RID: 83562 RVA: 0x007E48F4 File Offset: 0x007E2AF4
		internal static bool EnsureEventReceiver(SPEventReceiverDefinitionCollection receivers, SPEventReceiverType type, string assemblyFullName, string className)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (object obj in receivers)
			{
				SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
				if (speventReceiverDefinition.Type == type && speventReceiverDefinition.Assembly == assemblyFullName && speventReceiverDefinition.Class == className)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				ULS.SendTraceTag(17637388U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureEventReceiver: Adding event receiver of type '{0}', assembly '{1}, class '{2}'.", new object[]
				{
					type.ToString(),
					assemblyFullName,
					className
				});
				receivers.Add(type, assemblyFullName, className);
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601466B RID: 83563 RVA: 0x007E49BC File Offset: 0x007E2BBC
		internal static SPListItem RefreshListItem(SPWeb web, SPListItem targetListItem)
		{
			web.Invalidate();
			Guid guid;
			SPListItem splistItem = (SPListItem)web.GetObjectForUrl(SPUrlUtility.CombineUrl(web.Url, targetListItem.Url), true, out guid);
			ULS.SendTraceTag(17637389U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.RefreshListItem: Updating targetListItem with most recent object");
			return splistItem;
		}

		// Token: 0x0601466C RID: 83564 RVA: 0x007E4A08 File Offset: 0x007E2C08
		internal static SPField EnsureFieldOnWeb(SPWeb web, Guid fieldId, string fieldSchema, string fieldName)
		{
			SPField spfield = null;
			try
			{
				spfield = web.AvailableFields.GetFieldById(fieldId, false);
				if (spfield == null)
				{
					spfield = web.AvailableFields.GetFieldByInternalName(fieldName, false);
					if (spfield == null)
					{
						ULS.SendTraceTag(17637390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPListUtility.EnsureFieldOnWeb: Cannot find the '{0} column on site '{1}', will attempt to add it", new object[] { fieldName, web.Url });
						string text = null;
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ManageWeb))
						{
							text = web.Fields.AddFieldAsXml(fieldSchema, false, SPAddFieldOptions.Default);
							web.Update();
							web.Invalidate();
						}
						spfield = web.Fields.GetFieldByInternalName(text, true);
					}
				}
			}
			catch (Exception ex)
			{
				if (web != null)
				{
					ULS.SendTraceTag(17637391U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPListUtility.EnsureFieldOnWeb: Failed to add '{0}' field as a site column on site '{1}'. Details: {2}", new object[] { fieldName, web.Url, ex });
				}
			}
			return spfield;
		}

		// Token: 0x0601466D RID: 83565 RVA: 0x007E4B08 File Offset: 0x007E2D08
		internal static bool EnsureFieldOnList(SPList list, SPField siteColumn, out string fieldInternalName)
		{
			bool flag = false;
			SPWeb parentWeb = list.ParentWeb;
			fieldInternalName = null;
			if (siteColumn != null)
			{
				SPField fieldById = list.Fields.GetFieldById(siteColumn.Id, false);
				if (fieldById == null)
				{
					ULS.SendTraceTag(17637392U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListUtility.EnsureFieldOnList: Cannot find the '{0}' column on list '{1}' under site '{2}', will attempt to add it from available site column", new object[]
					{
						siteColumn.Title,
						list.Title,
						list.ParentWeb.Url
					});
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageLists))
					{
						bool allowUnsafeUpdates = parentWeb.AllowUnsafeUpdates;
						try
						{
							parentWeb.AllowUnsafeUpdates = true;
							fieldInternalName = list.Fields.Add(siteColumn);
							list.Update();
							flag = true;
						}
						finally
						{
							parentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
						}
						return flag;
					}
				}
				fieldInternalName = fieldById.InternalName;
			}
			return flag;
		}
	}
}
