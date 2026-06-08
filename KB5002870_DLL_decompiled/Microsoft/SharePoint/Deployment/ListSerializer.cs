using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class ListSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		using SPReliabilityMonitor sPReliabilityMonitor = (base.ImportSettings.IsMigrationJob ? new SPReliabilityMonitor("ListSerializer_SetObjectData", TaggingUtilities.ReserveTag(9192326u), TaggingUtilities.ReserveTag(9192327u), TaggingUtilities.ReserveTag(9192328u), base.ImportSettings.JobId.ToString(), base.ImportSettings.SubscriptionId, null, null, SPLogType.Diagnostic) : null);
		if (HandleDelete(obj as DeploymentObject))
		{
			sPReliabilityMonitor?.Success();
			return null;
		}
		InitializeLoggerObject(SPDeploymentObjectType.List, "Title");
		bool flag = false;
		SPWeb sPWeb = null;
		SPList sPList = null;
		sPWeb = GetParentWeb();
		sPList = GetList(sPWeb);
		if (!SecurityCheck.OnListImport(base.ImportContext, sPWeb, sPList))
		{
			sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868882u), "Security Check Failed!");
			return null;
		}
		if (base.ImportObjectManager.IgnoreObjectInRootWebOnlyList(sPWeb, base.InfoHelper, base.LoggerObject, "Id"))
		{
			sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868883u), "Ignore Object in Root Web Only List");
			return null;
		}
		Dictionary<string, object> serializationInfoAsDictionary = GetSerializationInfoAsDictionary(info);
		if (sPList == null)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, "Creating");
			try
			{
				sPList = CreateList(sPWeb, serializationInfoAsDictionary, base.ImportObjectManager.ExportSettings.ExportPublicSchema);
			}
			catch (SPException ex)
			{
				if (sPReliabilityMonitor != null)
				{
					if (DeploymentLogger.IsExpectedFailure(ex))
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192329u), ex);
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9192330u), ex);
					}
				}
				if (ex.ErrorCode != -2130575237)
				{
					throw;
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, throwNewException: false);
				if (base.ExportSettings.HaltOnNonfatalError)
				{
					throw;
				}
			}
			if (sPList == null)
			{
				return null;
			}
			flag = true;
		}
		if (!flag)
		{
			SPListTemplateType sPListTemplateType;
			try
			{
				sPListTemplateType = (SPListTemplateType)Enum.Parse(typeof(SPListTemplateType), (string)serializationInfoAsDictionary["BaseTemplate"]);
			}
			catch (ArgumentException ex2)
			{
				string text = (string)serializationInfoAsDictionary["BaseTemplate"];
				if (!(text == "SolutionsCatalog"))
				{
					sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(9192331u), ex2);
					string message = SPResource.GetString("InvalidSPListBaseTemplate", text);
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.FatalError, base.LoggerObject, message);
					throw new ArgumentException(message);
				}
				sPListTemplateType = SPListTemplateType.SolutionCatalog;
			}
			if (sPList.BaseTemplate != sPListTemplateType)
			{
				SPException ex3 = new SPException(SPResource.GetString("ListTemplatesDoNotMatch", sPList.Title, sPListTemplateType.ToString(), sPList.BaseTemplate.ToString()));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex3, throwNewException: true);
				sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(16868884u), ex3);
				return sPList;
			}
		}
		UpdateListData(sPList, serializationInfoAsDictionary);
		if (base.ImportObjectManager.ShouldImportAuthorEditorInfo() && (serializationInfoAsDictionary.ContainsKey("Modified") || serializationInfoAsDictionary.ContainsKey("UserModified")))
		{
			DateTime? lastModified = null;
			DateTime? lastUserModified = null;
			if (serializationInfoAsDictionary.ContainsKey("Modified"))
			{
				lastModified = (DateTime)serializationInfoAsDictionary["Modified"];
			}
			if (serializationInfoAsDictionary.ContainsKey("UserModified"))
			{
				lastUserModified = (DateTime)serializationInfoAsDictionary["UserModified"];
			}
			base.ImportObjectManager.AddLastTimeModifiedLookup(new ListModifiedTimeLookupField(sPWeb.ID, sPList.ID, lastModified, lastUserModified));
		}
		if (!UpdateList(sPWeb, ref sPList, rethrow: false))
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, "Updating properties.");
			UpdateListData(sPList, serializationInfoAsDictionary);
			UpdateList(sPWeb, ref sPList, rethrow: false);
		}
		if (base.ImportObjectManager.ExportSettings.ExportMethod != SPExportMethodType.ExportChanges && base.ImportObjectManager.ImportSettings.IncludeSecurity != SPIncludeSecurity.None)
		{
			try
			{
				bool flag2 = false;
				if (base.InfoHelper.Contains("HasUniqueRoleAssignments"))
				{
					flag2 = base.InfoHelper.Info.GetBoolean("HasUniqueRoleAssignments");
				}
				try
				{
					if (!SPKillSwitch.IsActivated(new Guid("335477f5-26b5-465a-a5da-dac74a800633"), "02/02/2018", "HasUniqueRoleAssignmentsIsAlwaysTrueForSPMT") && !flag2 && base.ImportSettings.IsMigrationJob && sPWeb.WebTemplateId == 21)
					{
						if (!SPKillSwitch.IsActivated(new Guid("37909d3d-7c57-4932-a3c0-36ed3b4b4bb4"), "02/02/2018", "HasUniqueRoleAssignmentsIsAlwaysTrueForODB"))
						{
							flag2 = true;
							ULS.SendTraceTag(36282388u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Set breakRoleAssignmentInheritance as true for {0} in {1}.", new object[2] { sPList.Title, sPWeb.Url }));
						}
						else
						{
							_ = base.ImportSettings.MigrationType;
							_ = 1;
						}
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(35668190u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Could not set breakRoleAssignmentInheritance as true. Exception: {0}", new object[1] { ex4.Message }));
				}
				if (flag2 && !sPList.HasUniqueRoleAssignments)
				{
					sPList.BreakRoleInheritance(copyRoleAssignments: false);
				}
				else if (!flag2 && sPList.HasUniqueRoleAssignments)
				{
					sPList.ResetRoleInheritance();
				}
			}
			catch (Exception exception)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, "Cannot update security properties.");
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
			}
		}
		if (serializationInfoAsDictionary.ContainsKey("EmailAlias"))
		{
			sPList.SilentlyIgnoreUnavailableEmailAliases = true;
			sPList.EmailAlias = (string)serializationInfoAsDictionary["EmailAlias"];
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, "Updating e-mail alias.");
			UpdateList(sPWeb, ref sPList, rethrow: false);
		}
		if (!flag)
		{
			if (!sPList.ContentTypes.ReadOnly)
			{
				UpdateListContentTypes(sPList, sPWeb, serializationInfoAsDictionary);
			}
			if (!sPList.Fields.ReadOnly)
			{
				UpdateListFields(sPList, serializationInfoAsDictionary);
			}
			UpdateListViews(sPList, serializationInfoAsDictionary, context, selector);
		}
		UpdateListEventReceivers(sPList, serializationInfoAsDictionary, context, selector);
		UpdateListUserCustomActions(sPList, serializationInfoAsDictionary, context, selector);
		UpdateListUserResources(sPList, serializationInfoAsDictionary, context, selector);
		bool flag3 = false;
		if (!sPList.HasExternalDataSource && serializationInfoAsDictionary.ContainsKey("EnableModeration") && sPList.EnableModeration != (bool)serializationInfoAsDictionary["EnableModeration"])
		{
			sPList.EnableModeration = (bool)serializationInfoAsDictionary["EnableModeration"];
			flag3 = true;
		}
		if (sPList.EnableModeration && serializationInfoAsDictionary.ContainsKey("MajorWithMinorVersionsLimit"))
		{
			sPList.MajorWithMinorVersionsLimit = (int)serializationInfoAsDictionary["MajorWithMinorVersionsLimit"];
			flag3 = true;
		}
		if (serializationInfoAsDictionary.ContainsKey("ValidationFormula"))
		{
			sPList.ValidationFormula = (string)serializationInfoAsDictionary["ValidationFormula"];
			flag3 = true;
		}
		if (serializationInfoAsDictionary.ContainsKey("ValidationMessage"))
		{
			sPList.ValidationMessage = (string)serializationInfoAsDictionary["ValidationMessage"];
			flag3 = true;
		}
		if (flag3)
		{
			sPList.Update(bFromMigration: true);
		}
		if (serializationInfoAsDictionary.ContainsKey("FieldIndexes"))
		{
			string strDeploymentXml = (string)serializationInfoAsDictionary["FieldIndexes"];
			if (!SPFieldIndexCollection.AddAsXml(sPWeb, sPList, strDeploymentXml))
			{
				base.ImportObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Errors encountered for indexed fields for list {0}.", new object[1] { sPList.RootFolder.ServerRelativeUrl }));
			}
		}
		if (serializationInfoAsDictionary.ContainsKey("ListDefaultComplianceTag"))
		{
			string text2 = info.GetString("ListDefaultComplianceTag");
			int result = 0;
			int result2 = 0;
			DateTime complianceTagWrittentime = DateTime.MinValue;
			if (!string.IsNullOrEmpty(text2))
			{
				if (!int.TryParse(info.GetString("ListDefaultComplianceFlags"), out result))
				{
					result = 0;
				}
				if (!int.TryParse(info.GetString("ListDefaultComplianceTagUserId"), out result2))
				{
					result2 = 0;
				}
				if (serializationInfoAsDictionary.ContainsKey("ListDefaultComplianceTagWrittenTime"))
				{
					complianceTagWrittentime = info.GetDateTime("ListDefaultComplianceTagWrittenTime");
				}
				sPList.SetListDefaultComplianceTagInternal(text2, result, result2, complianceTagWrittentime, bSyncToItems: false);
			}
		}
		base.ImportObjectManager.FixBrokenLookupsForList(new Guid((string)serializationInfoAsDictionary["Id"]));
		try
		{
			sPList.Lists.SetListsStateAsDirty();
			sPReliabilityMonitor?.Success();
		}
		catch (Exception ex5)
		{
			if (sPReliabilityMonitor != null)
			{
				if (DeploymentLogger.IsExpectedFailure(ex5))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192332u), ex5);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9192333u), ex5);
				}
			}
			ULS.SendTraceTag(1718695281u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Could not dirty the list state with error: {0}", new object[1] { ex5.Message }));
		}
		return sPList;
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportObject exportObject = (ExportObject)obj;
		InitializeExport(info, context.Context as ExportStreamingContext);
		InitializeLoggerObject(SPDeploymentObjectType.List, exportObject);
		DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
		SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		if (web == null || !SecurityCheck.OnListExport(base.ExportContext, dataRow.ItemArray[29]))
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		string text = (string)dataRow.ItemArray[3];
		base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("ListImportExport", SPResource.GetString("Exporting"), text));
		GetListMetaDataFromDataSet(exportObject, dataRow, info);
		try
		{
			GetFieldsFromDataSet(exportObject, dataRow, info, !base.ExportSettings.ExportPublicSchema);
			GetContentTypesFromDataSet(exportObject, dataRow, info);
			GetViewsAndFormsFromDataSet(dataRow, info);
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode != -2130575237 && ex.ErrorCode != -2146232832 && ex.ErrorCode != -2147467259)
			{
				throw;
			}
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, throwNewException: false);
			exportObject.IgnoreForExport = true;
			if (base.ExportSettings.HaltOnNonfatalError)
			{
				throw;
			}
		}
		DataRow[] childRows = dataRow.GetChildRows("EventReceiversRelation");
		if (childRows.Length > 0)
		{
			info.AddValue("EventReceivers", childRows, typeof(SPEventReceiverDefinitionCollection));
		}
		DataRow[] childRows2 = dataRow.GetChildRows("DeletedFieldsRelation");
		if (childRows2.Length > 0)
		{
			info.AddValue("DeletedFields", childRows2, typeof(ListDeletedFields));
		}
		DataRow[] childRows3 = dataRow.GetChildRows("DeletedViewsRelation");
		if (childRows3.Length > 0)
		{
			info.AddValue("DeletedViews", childRows3, typeof(ListDeletedViews));
		}
		DataRow[] childRows4 = dataRow.GetChildRows("DeletedContentTypesRelation");
		if (childRows4.Length > 0)
		{
			info.AddValue("DeletedContentTypes", childRows4, typeof(ListDeletedContentTypes));
		}
		DataRow[] childRows5 = dataRow.GetChildRows("UserCustomActionRelation");
		if (childRows5.Length > 0)
		{
			info.AddValue("UserCustomActions", childRows5, typeof(SPUserCustomActionCollection));
		}
		DataRow[] childRows6 = dataRow.GetChildRows("ResourcesRelation");
		if (childRows6.Length > 0)
		{
			info.AddValue("Resources", childRows6, typeof(SPUserResourceCollection));
		}
	}

	private void GetListMetaDataFromDataSet(ExportObject exportObject, DataRow listMetaData, SerializationInfo info)
	{
		SPWeb sPWeb = null;
		base.InfoHelper.AddValue("Id", exportObject.Id);
		base.InfoHelper.AddValue("RootFolderUrl", exportObject.Url);
		if (!base.ExportObjectManager.ListToRootFolderMap.ContainsKey(exportObject.Id))
		{
			base.ExportObjectManager.ListToRootFolderMap.Add(exportObject.Id, exportObject.Url);
		}
		base.InfoHelper.AddValue("ParentWebId", exportObject.ParentWebId);
		sPWeb = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		base.InfoHelper.AddValue("ParentWebUrl", sPWeb.ServerRelativeUrl);
		base.InfoHelper.AddValue("RootFolderId", 11, listMetaData, nullable: false);
		base.InfoHelper.AddValue("Title", 3, listMetaData, nullable: false);
		base.InfoHelper.AddValue("Description", 4, listMetaData, nullable: true);
		if (!(listMetaData.ItemArray[16] is DBNull))
		{
			switch ((int)listMetaData.ItemArray[16])
			{
			case 0:
				info.AddValue("Direction", "none");
				break;
			case 1:
				info.AddValue("Direction", "ltr");
				break;
			case 2:
				info.AddValue("Direction", "rtl");
				break;
			}
		}
		SPBaseType sPBaseType = (SPBaseType)listMetaData.ItemArray[8];
		base.InfoHelper.AddValue("BaseType", sPBaseType.ToString());
		base.InfoHelper.AddValue("ImageUrl", 21, listMetaData, nullable: false);
		base.InfoHelper.AddValue("EventSinkAssembly", 23, listMetaData, nullable: true);
		base.InfoHelper.AddValue("EventSinkClass", 24, listMetaData, nullable: true);
		base.InfoHelper.AddValue("EventSinkData", 25, listMetaData, nullable: true);
		SPListTemplateType sPListTemplateType = (SPListTemplateType)listMetaData.ItemArray[10];
		info.AddValue("BaseTemplate", sPListTemplateType.ToString());
		base.InfoHelper.AddValue("TemplateFeatureId", 9, listMetaData, nullable: true);
		base.InfoHelper.AddValue("DocumentTemplateId", 12, listMetaData, nullable: true);
		Guid scopeId = (Guid)listMetaData.ItemArray[39];
		SecurityObjectSerializer.ExportListSecurityAttributes(sPWeb, scopeId, base.ExportSettings, info);
		long num = Convert.ToInt64(listMetaData.ItemArray[17], CultureInfo.InvariantCulture);
		long num2 = 0L;
		if (sPWeb != null && sPWeb.Site.ContentDatabase.SupportsAllListsFlags2)
		{
			num2 = Convert.ToInt64(listMetaData.ItemArray[41], CultureInfo.InvariantCulture);
		}
		info.AddValue("Flags", num);
		info.AddValue("Flags2", num2);
		if ((num & 0x4000) != 0)
		{
			base.ExportObjectManager.RootWebOnlyList.Add(exportObject.Id, value: true);
		}
		info.AddValue("AllowDeletion", (num & 4) == 0);
		info.AddValue("AllowMultiResponses", (num & 0x800) != 0);
		if (sPBaseType != SPBaseType.DocumentLibrary && sPBaseType != SPBaseType.Survey)
		{
			info.AddValue("EnableAttachments", (num & 8) == 0);
		}
		bool flag = (num & 0x400) != 0;
		info.AddValue("EnableModeration", flag);
		if (!base.ExportObjectManager.NonDocLibListWithModeration.ContainsKey(exportObject.Id))
		{
			base.ExportObjectManager.NonDocLibListWithModeration.Add(exportObject.Id, sPBaseType != SPBaseType.DocumentLibrary && flag);
		}
		info.AddValue("EnableVersioning", (num & 0x80) != 0);
		info.AddValue("EnableMinorVersions", (num & 0x80000) != 0);
		DraftVisibilityType draftVisibilityType = DraftVisibilityType.Reader;
		if ((num & 0x80000) != 0 || (num & 0x400) != 0)
		{
			if ((num & 0x100000) != 0)
			{
				draftVisibilityType = DraftVisibilityType.Author;
			}
			else if ((num & 0x200000) != 0)
			{
				draftVisibilityType = DraftVisibilityType.Approver;
			}
		}
		info.AddValue("RequestAccessEnabled", (num & 0x200) == 0);
		info.AddValue("DraftVersionVisibility", draftVisibilityType.ToString());
		info.AddValue("ForceCheckout", (num & 0x40000) != 0);
		info.AddValue("ExcludeFromTemplate", (num & 0x2000) != 0);
		info.AddValue("Hidden", (num & 0x100) != 0);
		info.AddValue("MultipleDataList", (num & 0x20) != 0);
		info.AddValue("EnableContentTypes", (num & 0x400000) != 0);
		info.AddValue("NavigateForFormsPages", (num & 0x80000000000000L) != 0);
		info.AddValue("NeedUpdateSiteClientTag", (num & 0x400000000000000L) != 0);
		info.AddValue("Ordered", (num & 1) != 0);
		info.AddValue("ForceDefaultContentType", (num & 0x100000000L) != 0);
		info.AddValue("FetchPropertyBagForListView", (num & 0x40000000000L) != 0);
		info.AddValue("ShowUser", (num & 0x1000) != 0);
		info.AddValue("EnablePeopleSelector", (num & 0x80000000000L) != 0);
		info.AddValue("EnableResourceSelector", (num & 0x200000000000L) != 0);
		info.AddValue("NoThrottleListOperations", listMetaData.ItemArray[33]);
		info.AddValue("ReadSecurity", listMetaData.ItemArray[13]);
		info.AddValue("WriteSecurity", listMetaData.ItemArray[14]);
		base.InfoHelper.AddValue("EmailAlias", 26, listMetaData, nullable: true);
		base.InfoHelper.AddValue("Version", 7, listMetaData, nullable: false);
		base.InfoHelper.AddValue("MajorVersionLimit", 30, listMetaData, 0);
		base.InfoHelper.AddValue("MajorWithMinorVersionsLimit", 31, listMetaData, 0);
		base.InfoHelper.AddValue("Created", 6, listMetaData, nullable: false);
		base.InfoHelper.AddValue("Modified", 5, listMetaData, nullable: false);
		base.InfoHelper.AddValue("Author", 22, listMetaData, nullable: false);
		base.InfoHelper.AddValue("TitleResource", 34, listMetaData, nullable: false);
		base.InfoHelper.AddValue("DescriptionResource", 35, listMetaData, nullable: false);
		base.InfoHelper.AddValue("DataSource", 36, listMetaData, nullable: true);
		string text = listMetaData.ItemArray[37] as string;
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				string entryValue = sPWeb.Request.CallCalcEngine(4, sPWeb.Url, exportObject.Id.ToString("B"), text, null);
				base.InfoHelper.AddValue("ValidationFormula", entryValue);
			}
			catch (Exception exception)
			{
				base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
				if (base.ExportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
		base.InfoHelper.AddValue("ValidationMessage", 38, listMetaData, nullable: true);
		if (!(listMetaData.ItemArray[22] is DBNull) && int.TryParse(listMetaData.ItemArray[22].ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			base.ExportObjectManager.AddUserGroupLookup(result, bIsGroup: false);
		}
		info.AddValue("EnableDeployWithDependentList", (num & 0x8000000) == 0);
		info.AddValue("EnableFolderCreation", (num & 0x20000000) == 0);
		info.AddValue("DefaultItemOpenUseListSetting", (num & 0x8000000000000L) == 1);
		info.AddValue("DefaultItemOpen", ((num & 0x10000000) != 0) ? DefaultItemOpen.Browser.ToString() : DefaultItemOpen.PreferClient.ToString());
		bool value = false;
		DataRow[] childRows = listMetaData.GetChildRows("WebPartsRelation");
		if (childRows.Length > 0)
		{
			DataRow[] array = childRows;
			foreach (DataRow dataRow in array)
			{
				if (Convert.ToInt32((byte)dataRow.ItemArray[2]) == 0 && (int)dataRow.ItemArray[27] == 1)
				{
					value = true;
					break;
				}
			}
		}
		info.AddValue("OnQuickLaunch", value);
		if (!(listMetaData.ItemArray[32] is DBNull))
		{
			string text2 = (string)listMetaData.ItemArray[32];
			string[] array2 = text2.Split('|');
			if (array2.Length == 2)
			{
				info.AddValue("SendToLocationName", array2[0]);
				info.AddValue("SendToLocationUrl", array2[1]);
			}
		}
		info.AddValue("EnableAssignToEmail", (num & 0x40) != 0);
		info.AddValue("EnableSyndication", (num & 0x4000000000L) == 0);
		bool flag2 = (num & 0x8000000000L) != 0;
		info.AddValue("IrmEnabled", flag2);
		info.AddValue("IrmExpire", flag2 && (num & 0x10000000000L) != 0);
		info.AddValue("IrmReject", flag2 && (num & 0x20000000000L) != 0);
		info.AddValue("NoCrawl", (num & 0x800000000L) != 0);
		info.AddValue("ParserDisabled", (num2 & 1) != 0);
		info.AddValue("CrawlNonDefaultViews", (num2 & 2) != 0);
		info.AddValue("Followable", listMetaData.ItemArray[40]);
		info.AddValue("PreserveEmptyValues", (num & 0x800000000000L) != 0);
		info.AddValue("StrictTypeCoercion", (num & 0x100000000000000L) != 0);
		info.AddValue("EnforceDataValidation", (num & 0x4000000000000L) != 0);
		info.AddValue("ExcludeFromOfflineClient", (num & 0x2000000000000L) != 0);
		info.AddValue("DisableGridEditing", (num & 0x20000000000000L) != 0);
		if ((num & 0x40000000000000L) != 0)
		{
			info.AddValue("BrowserFileHandling", SPBrowserFileHandling.Strict);
		}
		else
		{
			info.AddValue("BrowserFileHandling", SPBrowserFileHandling.Permissive);
		}
		info.AddValue("ReadOnlyUI", (num & 0x800000000000000L) != 0);
		info.AddValue("RestrictUserUpdates", (num & 0x1000000000000000L) != 0);
		info.AddValue("IncludedInMyFilesScope", (num & 0x2000000000000000L) != 0);
		info.AddValue("EnableManagedIndexes", (num & 0x4000000000000000L) == 0);
		info.AddValue("FileSavePostProcessingEnabled", (num & 8) != 0);
		if ((num2 & 0x10) != 0)
		{
			info.AddValue("Experience", "New");
		}
		else if ((num2 & 0x20) != 0)
		{
			info.AddValue("Experience", "Classic");
		}
		else
		{
			info.AddValue("Experience", "Auto");
		}
		info.AddValue("ExemptFromBlockDownloadOfNonViewableFiles", (num2 & 0x40) != 0);
		if (sPWeb.Site.ContentDatabase.SupportsPrimeForComplianceTag)
		{
			object obj = listMetaData.ItemArray[42];
			object obj2 = listMetaData.ItemArray[43];
			object obj3 = listMetaData.ItemArray[44];
			object obj4 = listMetaData.ItemArray[45];
			string empty = string.Empty;
			int num3 = 0;
			int num4 = 0;
			DateTime minValue = DateTime.MinValue;
			if (obj != null && obj != DBNull.Value)
			{
				empty = obj.ToString();
				info.AddValue("ListDefaultComplianceTag", empty);
			}
			if (obj2 != null && obj2 != DBNull.Value)
			{
				num3 = (int)obj2;
				info.AddValue("ListDefaultComplianceFlags", num3);
			}
			if (obj3 != null && obj3 != DBNull.Value)
			{
				num4 = (int)obj3;
				info.AddValue("ListDefaultComplianceTagUserId", num4);
			}
			if (obj4 != null && obj4 != DBNull.Value)
			{
				minValue = (DateTime)obj4;
				info.AddValue("ListDefaultComplianceTagWrittenTime", minValue);
			}
		}
		if (sPWeb.Site.ContentDatabase.SupportsAllListAuxUserModified)
		{
			base.InfoHelper.AddValue("UserModified", 46, listMetaData, nullable: false);
		}
	}

	private void GetContentTypesFromDataSet(ExportObject exportObject, DataRow listMetaData, SerializationInfo info)
	{
		if (listMetaData.ItemArray[28] is DBNull)
		{
			return;
		}
		byte[] varCompressedBytes = (byte[])listMetaData.ItemArray[28];
		string pbstrFullSchema = null;
		SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		web.Request.UnCompressListSchemaForExport(web.Url, varCompressedBytes, out pbstrFullSchema);
		StringBuilder stringBuilder = new StringBuilder(pbstrFullSchema.Length);
		stringBuilder.Append(pbstrFullSchema);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml("<p>" + pbstrFullSchema + "</p>");
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlNode childNode in documentElement.ChildNodes)
		{
			XmlNodeList xmlNodeList = childNode.SelectNodes("//Field");
			foreach (XmlNode item in xmlNodeList)
			{
				XmlElement xmlElement = (XmlElement)item;
				if (xmlElement.HasAttribute("ID"))
				{
					string attribute = xmlElement.GetAttribute("ID");
					stringBuilder.Replace(attribute, attribute.ToLowerInvariant());
				}
			}
		}
		info.AddValue("ContentTypes", new XmlString(stringBuilder.ToString(), XmlStringType.Fragment), typeof(XmlString));
	}

	private void GetFieldsFromDataSet(ExportObject exportObject, DataRow listMetaData, SerializationInfo info, bool compressedXml)
	{
		if (listMetaData.ItemArray[15] is DBNull)
		{
			return;
		}
		byte[] varCompressedBytes = (byte[])listMetaData.ItemArray[15];
		string pbstrFullSchema = null;
		string text = null;
		SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		web.Request.UnCompressListSchemaForExport(web.Url, varCompressedBytes, out pbstrFullSchema);
		if (!compressedXml)
		{
			string bstrTitle = (string)listMetaData.ItemArray[3];
			SPListTemplateType lTemplateID = (SPListTemplateType)listMetaData.ItemArray[10];
			string bstrFeatureId = null;
			if (!(listMetaData.ItemArray[9] is DBNull))
			{
				bstrFeatureId = listMetaData[9].ToString();
			}
			string pbstrFullSchema2 = null;
			string pbstrIndexSchema = null;
			ImportObjectManager.RemoveLookupDefaultValue(ref pbstrFullSchema);
			web.Request.ExpandListSchemaForExport(web.Url, bstrTitle, (int)lTemplateID, bstrFeatureId, pbstrFullSchema, out pbstrFullSchema2, out pbstrIndexSchema);
			pbstrFullSchema = pbstrFullSchema2;
			text = pbstrIndexSchema;
		}
		info.AddValue("Fields", new XmlString(pbstrFullSchema, XmlStringType.Fragment), typeof(XmlString));
		ParseLookups(pbstrFullSchema);
		if (!string.IsNullOrEmpty(text))
		{
			info.AddValue("FieldIndexes", new XmlString(text, XmlStringType.Fragment), typeof(XmlString));
		}
	}

	private void ParseLookups(string fieldsXml)
	{
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer(fieldsXml.Length + 20);
		sPChunkedStringBuffer.Append("<_Fields>");
		sPChunkedStringBuffer.Append(fieldsXml);
		sPChunkedStringBuffer.Append("</_Fields>");
		using SPXmlTextReader sPXmlTextReader = new SPXmlTextReader(sPChunkedStringBuffer);
		while (sPXmlTextReader.Read())
		{
			if (!sPXmlTextReader.IsStartElement("Field"))
			{
				continue;
			}
			string attribute = sPXmlTextReader.GetAttribute("Type");
			if (attribute == null)
			{
				continue;
			}
			SPFieldType fieldType = SPField.GetFieldType(attribute);
			if (fieldType != SPFieldType.Lookup && string.IsNullOrEmpty(sPXmlTextReader.GetAttribute("List")))
			{
				continue;
			}
			string attribute2 = sPXmlTextReader.GetAttribute("List");
			if (!ContentTypeSerializer.IsPossibleListGuidLookup(attribute2))
			{
				continue;
			}
			Guid guid = new Guid(attribute2);
			if (!base.ExportObjectManager.LookupListMap.ContainsKey(guid))
			{
				string text = null;
				if (base.ExportObjectManager.ListToRootFolderMap.ContainsKey(guid))
				{
					text = base.ExportObjectManager.ListToRootFolderMap[guid];
				}
				base.ExportObjectManager.LookupListMap.Add(guid, new DeploymentLookupList(guid, text, text != null));
			}
		}
	}

	private void GetViewsAndFormsFromDataSet(DataRow listMetaData, SerializationInfo info)
	{
		ArrayList arrayList = null;
		ArrayList arrayList2 = null;
		DataRow[] childRows = listMetaData.GetChildRows("WebPartsRelation");
		if (childRows.Length <= 0)
		{
			return;
		}
		arrayList = new ArrayList();
		arrayList2 = new ArrayList();
		DataRow[] array = childRows;
		foreach (DataRow dataRow in array)
		{
			PAGETYPE pAGETYPE = (PAGETYPE)Convert.ToInt32((byte)dataRow.ItemArray[2]);
			if (pAGETYPE >= PAGETYPE.PAGE_DEFAULTVIEW && pAGETYPE < PAGETYPE.PAGE_DISPLAYFORM)
			{
				arrayList.Add(dataRow);
			}
			else if (pAGETYPE != PAGETYPE.PAGE_INVALID)
			{
				arrayList2.Add(dataRow);
			}
		}
		if (arrayList.Count > 0)
		{
			info.AddValue("Views", arrayList, typeof(SPViewCollection));
		}
		if (arrayList2.Count > 0)
		{
			info.AddValue("Forms", arrayList2, typeof(SPFormCollection));
		}
	}

	protected SPWeb GetParentWeb()
	{
		SPWeb sPWeb = null;
		Guid parentId = Guid.Empty;
		string text = null;
		SerializationInfo info = base.InfoHelper.Info;
		Guid objectId = new Guid(info.GetString("ParentWebId"));
		if (!base.ImportObjectManager.IsSystemObject(objectId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
		{
			Guid targetId = base.ImportObjectManager.GetTargetId(objectId);
			sPWeb = base.ImportObjectManager.GetWeb(targetId);
		}
		else
		{
			Guid objectId2 = new Guid(info.GetString("Id"));
			if (base.InfoHelper.Contains("RootFolderId"))
			{
				parentId = new Guid(info.GetString("RootFolderId"));
			}
			string targetParentUrl = base.ImportObjectManager.GetTargetParentUrl(objectId2, parentId);
			if (targetParentUrl != null)
			{
				sPWeb = base.ImportObjectManager.GetParentWeb(targetParentUrl, typeof(SPFolder));
				if (sPWeb == null)
				{
					sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(objectId));
				}
			}
			else if (base.InfoHelper.Contains("ParentWebUrl"))
			{
				string sourceUrl = info.GetString("ParentWebUrl");
				text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(sourceUrl);
				sPWeb = base.ImportObjectManager.GetWeb(text);
			}
		}
		if (sPWeb == null)
		{
			string text2 = SPResource.GetString("ReqAccList");
			string text3 = info.GetString("Title");
			if (text == null && base.ImportSettings.RetainObjectIdentity)
			{
				text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(info.GetString("ParentWebUrl"));
			}
			SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", text2, text3, (text == null) ? string.Empty : text));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			throw ex;
		}
		return sPWeb;
	}

	private SPList GetList(SPWeb parentWeb)
	{
		SPList sPList = null;
		SerializationInfo info = base.InfoHelper.Info;
		Guid guid = new Guid(info.GetString("Id"));
		Guid folderId = Guid.Empty;
		if (base.InfoHelper.Contains("RootFolderId"))
		{
			folderId = new Guid(info.GetString("RootFolderId"));
		}
		string folderUrl = info.GetString("RootFolderUrl");
		if (base.ImportObjectManager.IsSystemObject(guid, SPObjectType.List) || !base.ImportSettings.RetainObjectIdentity)
		{
			string folderUrl2 = SPResourcePath.ToDecodedUrl(FolderSerializer.GetFolderUrl(folderId, folderUrl, Guid.Empty, guid, parentWeb, base.ImportObjectManager));
			sPList = base.ImportObjectManager.GetListFromFolderUrl(folderUrl2, parentWeb);
			if (sPList != null)
			{
				base.ImportObjectManager.MapObjectId(guid, sPList.ID);
				base.ImportObjectManager.MapParentId(guid, parentWeb.ID);
				WebPartSerializer.FixWebParts(base.ImportObjectManager, guid, sPList.ID);
			}
		}
		else
		{
			sPList = base.ImportObjectManager.GetList(parentWeb, guid, fetchMetaData: true);
			if (sPList != null && base.ImportObjectManager.LookupListMap.ContainsKey(guid))
			{
				base.ImportObjectManager.MapObjectId(guid, sPList.ID);
				base.ImportObjectManager.MapParentId(guid, parentWeb.ID);
			}
		}
		return sPList;
	}

	protected SPList CreateList(SPWeb parentWeb, Dictionary<string, object> listMetaData, bool usingPublicSchema)
	{
		SPList sPList = null;
		Guid empty = Guid.Empty;
		Guid guidRootFolderId = Guid.Empty;
		empty = new Guid((string)listMetaData["Id"]);
		Guid pguidListId = (base.ImportSettings.RetainObjectIdentity ? empty : Guid.NewGuid());
		if (listMetaData.ContainsKey("RootFolderId"))
		{
			guidRootFolderId = new Guid((string)listMetaData["RootFolderId"]);
			guidRootFolderId = base.ImportObjectManager.GetTargetId(guidRootFolderId);
		}
		string bstrTitle = ((!listMetaData.ContainsKey("TitleResource")) ? ((string)listMetaData["Title"]) : ((string)listMetaData["TitleResource"]));
		string bstrDescription = ((!listMetaData.ContainsKey("DescriptionResource")) ? ((string)listMetaData["Description"]) : ((string)listMetaData["DescriptionResource"]));
		SPListTemplateType lTemplateID = (SPListTemplateType)Enum.Parse(typeof(SPListTemplateType), (string)listMetaData["BaseTemplate"]);
		string bstrFeatureId = null;
		if (listMetaData.ContainsKey("TemplateFeatureId"))
		{
			bstrFeatureId = (string)listMetaData["TemplateFeatureId"];
		}
		long num = 0L;
		if (listMetaData.ContainsKey("Flags"))
		{
			num = Convert.ToInt64(listMetaData["Flags"], CultureInfo.InvariantCulture);
		}
		else
		{
			if (listMetaData.ContainsKey("AllowDeletion") && !(bool)listMetaData["AllowDeletion"])
			{
				num |= 4;
			}
			if (listMetaData.ContainsKey("ExcludeFromTemplate") && (bool)listMetaData["ExcludeFromTemplate"])
			{
				num |= 0x2000;
			}
			if (listMetaData.ContainsKey("EnableAttachments") && !(bool)listMetaData["EnableAttachments"])
			{
				num |= 8;
			}
			if (listMetaData.ContainsKey("MultipleDataList") && (bool)listMetaData["MultipleDataList"])
			{
				num |= (long)listMetaData["MultipleDataList"];
			}
		}
		long value = 0L;
		if (listMetaData.ContainsKey("Flags2"))
		{
			value = Convert.ToInt64(listMetaData["Flags2"], CultureInfo.InvariantCulture);
		}
		int iVersion = 0;
		if (listMetaData.ContainsKey("Version"))
		{
			iVersion = Convert.ToInt32(listMetaData["Version"], CultureInfo.InvariantCulture) + 1;
		}
		string bstrImageUrl = null;
		if (listMetaData.ContainsKey("ImageUrl"))
		{
			bstrImageUrl = (string)listMetaData["ImageUrl"];
		}
		string bstrEventSinkAssembly = null;
		if (listMetaData.ContainsKey("EventSinkAssembly"))
		{
			bstrEventSinkAssembly = (string)listMetaData["EventSinkAssembly"];
		}
		string bstrEventSinkClass = null;
		if (listMetaData.ContainsKey("EventSinkClass"))
		{
			bstrEventSinkClass = (string)listMetaData["EventSinkClass"];
		}
		string bstrEventSinkData = null;
		if (listMetaData.ContainsKey("EventSinkData"))
		{
			bstrEventSinkData = (string)listMetaData["EventSinkData"];
		}
		bool compressedXml = !usingPublicSchema;
		string fieldsXml = GetFieldsXml(listMetaData, pguidListId, parentWeb, ref compressedXml);
		string bstrContentTypes = null;
		if (listMetaData.ContainsKey("ContentTypes"))
		{
			bstrContentTypes = (string)listMetaData["ContentTypes"];
		}
		Guid guid = Guid.Empty;
		if (listMetaData.ContainsKey("DocumentTemplateId"))
		{
			guid = new Guid((string)listMetaData["DocumentTemplateId"]);
			if (!base.ImportSettings.RetainObjectIdentity)
			{
				guid = base.ImportObjectManager.GetTargetId(guid);
			}
		}
		DateTime dtTimeCreated = DateTime.UtcNow;
		if (base.ImportObjectManager.ShouldImportAuthorEditorInfo() && listMetaData.ContainsKey("Created"))
		{
			dtTimeCreated = (DateTime)listMetaData["Created"];
		}
		int iAuthor = 0;
		if (base.ImportObjectManager.ShouldImportAuthorEditorInfo() && listMetaData.ContainsKey("Author") && int.TryParse(listMetaData["Author"].ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			iAuthor = base.ImportObjectManager.ConvertToDestUserId(result);
		}
		string viewsXml = GetViewsXml(listMetaData, pguidListId);
		string formsXml = GetFormsXml(listMetaData);
		parentWeb.Request.CreateListOnImport(parentWeb.Url, ref pguidListId, bstrTitle, bstrDescription, (int)lTemplateID, bstrFeatureId, guidRootFolderId, Convert.ToInt64(num), Convert.ToInt64(value), iVersion, iAuthor, fieldsXml, bstrContentTypes, bstrImageUrl, bstrEventSinkAssembly, bstrEventSinkClass, bstrEventSinkData, guid, viewsXml, formsXml, compressedXml, dtTimeCreated);
		if (listMetaData.ContainsKey("DataSource"))
		{
			string xml = (string)listMetaData["DataSource"];
			string text = null;
			if (listMetaData.ContainsKey("RootFolderUrl"))
			{
				text = (string)listMetaData["RootFolderUrl"];
			}
			SPListDataSource datasrc = new SPListDataSource(null, xml);
			SPExternalList.SetListDataSource(parentWeb, pguidListId, parentWeb.Url + text, datasrc, fIgnoreEntityNotFoundException: true);
		}
		parentWeb.Lists.SetListsStateAsDirty();
		sPList = parentWeb.Lists[pguidListId];
		if (!base.ImportSettings.RetainObjectIdentity || base.ImportObjectManager.LookupListMap.ContainsKey(empty))
		{
			base.ImportObjectManager.MapObjectId(empty, pguidListId);
			base.ImportObjectManager.MapParentId(empty, parentWeb.ID);
			WebPartSerializer.FixWebParts(base.ImportObjectManager, empty, pguidListId);
		}
		base.ImportObjectManager.SetCurrentList(sPList);
		return sPList;
	}

	private string GetFieldsXml(Dictionary<string, object> listMetaData, Guid listId, SPWeb parentWeb, ref bool compressedXml)
	{
		string result = null;
		if (listMetaData.ContainsKey("Fields"))
		{
			result = (string)listMetaData["Fields"];
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(result)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
			{
				if (childNode.NodeType != XmlNodeType.Element || !(childNode.Name != "FieldRef"))
				{
					continue;
				}
				string namedStringItem = SPGlobal.GetNamedStringItem(childNode, "Type");
				string namedStringItem2 = SPGlobal.GetNamedStringItem(childNode, "Name");
				if (string.IsNullOrEmpty(namedStringItem))
				{
					continue;
				}
				SPFieldType fieldType = SPField.GetFieldType(namedStringItem);
				string namedStringItem3 = SPGlobal.GetNamedStringItem(childNode, "ID");
				if (string.IsNullOrEmpty(namedStringItem3))
				{
					continue;
				}
				if (ImportObjectManager.IsLookupField(fieldType, childNode))
				{
					FixLookupFieldSchema(childNode, listId, parentWeb.ID);
					AddToPendingRIFieldUpdateListIfNecessary(parentWeb, childNode, null, listId, null);
				}
				else if (namedStringItem2 == "ContentType" && fieldType != SPFieldType.Computed)
				{
					XmlDocument xmlDocument2 = new XmlDocument();
					using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(parentWeb.AvailableFields.GetFieldByInternalName(namedStringItem2).SchemaXml)))
					{
						xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument2.Load(xmlTextReader2);
					}
					XmlNode documentElement = xmlDocument2.DocumentElement;
					childNode.InnerXml = documentElement.InnerXml;
					childNode.Attributes.RemoveNamedItem("ColName");
					childNode.Attributes.RemoveNamedItem("RowOrdinal");
					SPGlobal.SetNamedStringItem(childNode.OwnerDocument, childNode, "Type", "Computed");
				}
			}
			result = xmlDocument.DocumentElement.InnerXml;
		}
		else
		{
			compressedXml = true;
		}
		return result;
	}

	private string GetViewsXml(Dictionary<string, object> listMetaData, Guid listId)
	{
		string result = null;
		if (listMetaData.ContainsKey("Views"))
		{
			result = (string)listMetaData["Views"];
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(result)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
			{
				if (!base.ImportSettings.RetainObjectIdentity)
				{
					RegenerateWebPartId(childNode);
				}
			}
			result = xmlDocument.OuterXml;
		}
		return result;
	}

	private string GetFormsXml(Dictionary<string, object> listMetaData)
	{
		string result = null;
		if (listMetaData.ContainsKey("Forms"))
		{
			result = (string)listMetaData["Forms"];
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(result)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
			{
				if (!base.ImportSettings.RetainObjectIdentity)
				{
					RegenerateWebPartId(childNode);
				}
			}
			result = xmlDocument.OuterXml;
		}
		return result;
	}

	protected virtual void UpdateListData(SPList list, Dictionary<string, object> listMetaData)
	{
		if (listMetaData.ContainsKey("Title"))
		{
			list.Title = (string)listMetaData["Title"];
		}
		if (listMetaData.ContainsKey("Description"))
		{
			list.Description = (string)listMetaData["Description"];
		}
		if (listMetaData.ContainsKey("Direction"))
		{
			list.Direction = (string)listMetaData["Direction"];
		}
		if (listMetaData.ContainsKey("EventSinkAssembly"))
		{
			list.EventSinkAssembly = (string)listMetaData["EventSinkAssembly"];
		}
		if (listMetaData.ContainsKey("EventSinkClass"))
		{
			list.EventSinkClass = (string)listMetaData["EventSinkClass"];
		}
		if (listMetaData.ContainsKey("EventSinkData"))
		{
			list.EventSinkData = (string)listMetaData["EventSinkData"];
		}
		if (listMetaData.ContainsKey("AllowMultiResponses"))
		{
			list.AllowMultiResponses = (bool)listMetaData["AllowMultiResponses"];
		}
		if (!list.HasExternalDataSource)
		{
			if (listMetaData.ContainsKey("EnableAttachments"))
			{
				list.EnableAttachments = (bool)listMetaData["EnableAttachments"];
			}
			if (listMetaData.ContainsKey("EnableVersioning") && list.BaseType != SPBaseType.Survey)
			{
				list.EnableVersioning = (bool)listMetaData["EnableVersioning"];
			}
			if (listMetaData.ContainsKey("EnableMinorVersions"))
			{
				list.EnableMinorVersions = (bool)listMetaData["EnableMinorVersions"];
			}
		}
		if (listMetaData.ContainsKey("RequestAccessEnabled") && list.RequestAccessEnabled != (bool)listMetaData["RequestAccessEnabled"] && base.ImportSettings.IncludeSecurity != SPIncludeSecurity.None)
		{
			list.SetRequestAccessOnImport((bool)listMetaData["RequestAccessEnabled"]);
		}
		if (listMetaData.ContainsKey("DraftVersionVisibility"))
		{
			list.DraftVersionVisibility = (DraftVisibilityType)Enum.Parse(typeof(DraftVisibilityType), (string)listMetaData["DraftVersionVisibility"]);
		}
		if (!list.HasExternalDataSource && listMetaData.ContainsKey("ForceCheckout"))
		{
			list.ForceCheckout = (bool)listMetaData["ForceCheckout"];
		}
		if (listMetaData.ContainsKey("Hidden"))
		{
			list.Hidden = (bool)listMetaData["Hidden"];
		}
		if (listMetaData.ContainsKey("Ordered") && list.BaseType == SPBaseType.GenericList)
		{
			list.Ordered = (bool)listMetaData["Ordered"];
		}
		if (listMetaData.ContainsKey("ShowUser"))
		{
			list.ShowUser = (bool)listMetaData["ShowUser"];
		}
		if (listMetaData.ContainsKey("EnablePeopleSelector"))
		{
			list.EnablePeopleSelector = (bool)listMetaData["EnablePeopleSelector"];
		}
		if (listMetaData.ContainsKey("EnableResourceSelector"))
		{
			list.EnableResourceSelector = (bool)listMetaData["EnableResourceSelector"];
		}
		if (listMetaData.ContainsKey("NoThrottleListOperations"))
		{
			if (list.ParentWeb.Site.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				bool flag = (bool)listMetaData["NoThrottleListOperations"];
				list.EnableThrottling = !flag;
			}
			else
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("CannotSetEnableThrottle"));
			}
		}
		if (listMetaData.ContainsKey("ReadSecurity"))
		{
			list.ReadSecurity = (int)listMetaData["ReadSecurity"];
		}
		if (listMetaData.ContainsKey("WriteSecurity"))
		{
			list.WriteSecurity = (int)listMetaData["WriteSecurity"];
		}
		if (list.EnableVersioning && listMetaData.ContainsKey("MajorVersionLimit"))
		{
			list.MajorVersionLimit = (int)listMetaData["MajorVersionLimit"];
		}
		if (list.EnableMinorVersions && listMetaData.ContainsKey("MajorWithMinorVersionsLimit"))
		{
			list.MajorWithMinorVersionsLimit = (int)listMetaData["MajorWithMinorVersionsLimit"];
		}
		if (listMetaData.ContainsKey("EnableContentTypes"))
		{
			list.ContentTypesEnabled = (bool)listMetaData["EnableContentTypes"];
		}
		if (listMetaData.ContainsKey("NavigateForFormsPages"))
		{
			list.NavigateForFormsPages = (bool)listMetaData["NavigateForFormsPages"];
		}
		if (listMetaData.ContainsKey("NeedUpdateSiteClientTag"))
		{
			list.NeedUpdateSiteClientTag = (bool)listMetaData["NeedUpdateSiteClientTag"];
		}
		if (listMetaData.ContainsKey("EnableDeployWithDependentList"))
		{
			list.EnableDeployWithDependentList = (bool)listMetaData["EnableDeployWithDependentList"];
		}
		if (listMetaData.ContainsKey("EnableFolderCreation"))
		{
			try
			{
				bool flag2 = (bool)listMetaData["EnableFolderCreation"];
				if (list.EnableFolderCreation != flag2)
				{
					list.EnableFolderCreation = flag2;
				}
			}
			catch (SPException ex)
			{
				if (!string.Equals(ex.Message, SPResource.GetString("FoldersNotAllowed")))
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
					throw;
				}
			}
		}
		bool flag3 = false;
		if (listMetaData.ContainsKey("DefaultItemOpenUseListSetting") && listMetaData["DefaultItemOpenUseListSetting"] is bool)
		{
			flag3 = true;
			if ((bool)listMetaData["DefaultItemOpenUseListSetting"] && listMetaData.ContainsKey("DefaultItemOpen"))
			{
				list.DefaultItemOpen = (DefaultItemOpen)Enum.Parse(typeof(DefaultItemOpen), (string)listMetaData["DefaultItemOpen"]);
			}
		}
		if (!flag3 && listMetaData.ContainsKey("DefaultItemOpen"))
		{
			DefaultItemOpen defaultItemOpen = (DefaultItemOpen)Enum.Parse(typeof(DefaultItemOpen), (string)listMetaData["DefaultItemOpen"]);
			if (defaultItemOpen == DefaultItemOpen.Browser)
			{
				list.DefaultItemOpen = defaultItemOpen;
			}
		}
		if (listMetaData.ContainsKey("OnQuickLaunch"))
		{
			if (listMetaData["OnQuickLaunch"] is bool)
			{
				list.OnQuickLaunch = (bool)listMetaData["OnQuickLaunch"];
			}
			else
			{
				list.OnQuickLaunch = bool.Parse(listMetaData["OnQuickLaunch"].ToString());
			}
		}
		if (listMetaData.ContainsKey("SendToLocationName"))
		{
			list.SendToLocationName = (string)listMetaData["SendToLocationName"];
		}
		if (listMetaData.ContainsKey("SendToLocationUrl"))
		{
			list.SendToLocationUrl = (string)listMetaData["SendToLocationUrl"];
		}
		if (listMetaData.ContainsKey("EnableAssignToEmail"))
		{
			if (listMetaData["EnableAssignToEmail"] is bool)
			{
				list.EnableAssignToEmail = (bool)listMetaData["EnableAssignToEmail"];
			}
			else
			{
				list.EnableAssignToEmail = bool.Parse(listMetaData["EnableAssignToEmail"].ToString());
			}
		}
		if (!list.HasExternalDataSource)
		{
			if (listMetaData.ContainsKey("EnableSyndication"))
			{
				if (listMetaData["EnableSyndication"] is bool)
				{
					list.EnableSyndication = (bool)listMetaData["EnableSyndication"];
				}
				else
				{
					list.EnableSyndication = bool.Parse(listMetaData["EnableSyndication"].ToString());
				}
			}
			if (listMetaData.ContainsKey("IrmEnabled"))
			{
				if (listMetaData["IrmEnabled"] is bool)
				{
					list.IrmEnabled = (bool)listMetaData["IrmEnabled"];
				}
				else
				{
					list.IrmEnabled = bool.Parse(listMetaData["IrmEnabled"].ToString());
				}
			}
			if (listMetaData.ContainsKey("IrmExpire"))
			{
				if (listMetaData["IrmExpire"] is bool)
				{
					list.IrmExpire = (bool)listMetaData["IrmExpire"];
				}
				else
				{
					list.IrmExpire = bool.Parse(listMetaData["IrmExpire"].ToString());
				}
			}
			if (listMetaData.ContainsKey("IrmReject"))
			{
				if (listMetaData["IrmReject"] is bool)
				{
					list.IrmReject = (bool)listMetaData["IrmReject"];
				}
				else
				{
					list.IrmReject = bool.Parse(listMetaData["IrmReject"].ToString());
				}
			}
			if (listMetaData.ContainsKey("NoCrawl"))
			{
				if (listMetaData["NoCrawl"] is bool)
				{
					list.NoCrawl = (bool)listMetaData["NoCrawl"];
				}
				else
				{
					list.NoCrawl = bool.Parse(listMetaData["NoCrawl"].ToString());
				}
			}
			if (listMetaData.ContainsKey("ParserDisabled"))
			{
				if (listMetaData["ParserDisabled"] is bool)
				{
					list.ParserDisabled = (bool)listMetaData["ParserDisabled"];
				}
				else
				{
					list.ParserDisabled = bool.Parse(listMetaData["ParserDisabled"].ToString());
				}
			}
			if (listMetaData.ContainsKey("CrawlNonDefaultViews"))
			{
				if (listMetaData["CrawlNonDefaultViews"] is bool)
				{
					list.CrawlNonDefaultViews = (bool)listMetaData["CrawlNonDefaultViews"];
				}
				else
				{
					list.CrawlNonDefaultViews = bool.Parse(listMetaData["CrawlNonDefaultViews"].ToString());
				}
			}
			if (listMetaData.ContainsKey("Followable"))
			{
				if (listMetaData["Followable"] is bool)
				{
					list.Followable = (bool)listMetaData["Followable"];
				}
				else
				{
					list.Followable = bool.Parse(listMetaData["Followable"].ToString());
				}
			}
			if (listMetaData.ContainsKey("EnforceDataValidation"))
			{
				if (listMetaData["EnforceDataValidation"] is bool)
				{
					list.EnforceDataValidation = (bool)listMetaData["EnforceDataValidation"];
				}
				else
				{
					list.EnforceDataValidation = bool.Parse(listMetaData["EnforceDataValidation"].ToString());
				}
			}
			if (listMetaData.ContainsKey("FileSavePostProcessingEnabled"))
			{
				if (listMetaData["FileSavePostProcessingEnabled"] is bool)
				{
					list.FileSavePostProcessingEnabled = (bool)listMetaData["FileSavePostProcessingEnabled"];
				}
				else
				{
					list.FileSavePostProcessingEnabled = bool.Parse(listMetaData["FileSavePostProcessingEnabled"].ToString());
				}
			}
			if (listMetaData.ContainsKey("ExemptFromBlockDownloadOfNonViewableFiles"))
			{
				if (listMetaData["ExemptFromBlockDownloadOfNonViewableFiles"] is bool)
				{
					list.ExemptFromBlockDownloadOfNonViewableFiles = (bool)listMetaData["ExemptFromBlockDownloadOfNonViewableFiles"];
				}
				else
				{
					list.ExemptFromBlockDownloadOfNonViewableFiles = bool.Parse(listMetaData["ExemptFromBlockDownloadOfNonViewableFiles"].ToString());
				}
			}
		}
		if (listMetaData.ContainsKey("Experience"))
		{
			switch ((string)listMetaData["Experience"])
			{
			case "New":
				list.ListExperienceOptions = SPListExperience.NewExperience;
				break;
			case "Classic":
				list.ListExperienceOptions = SPListExperience.ClassicExperience;
				break;
			case "Auto":
				list.ListExperienceOptions = SPListExperience.Auto;
				break;
			}
		}
		if (listMetaData.ContainsKey("ExcludeFromOfflineClient"))
		{
			if (listMetaData["ExcludeFromOfflineClient"] is bool)
			{
				list.ExcludeFromOfflineClient = (bool)listMetaData["ExcludeFromOfflineClient"];
			}
			else
			{
				list.ExcludeFromOfflineClient = bool.Parse(listMetaData["ExcludeFromOfflineClient"].ToString());
			}
		}
		SPCalculationOptions sPCalculationOptions = SPCalculationOptions.None;
		if (listMetaData.ContainsKey("PreserveEmptyValues"))
		{
			if (listMetaData["PreserveEmptyValues"] is bool)
			{
				if ((bool)listMetaData["PreserveEmptyValues"])
				{
					sPCalculationOptions |= SPCalculationOptions.PreserveEmptyValues;
				}
			}
			else if (bool.Parse(listMetaData["PreserveEmptyValues"].ToString()))
			{
				sPCalculationOptions |= SPCalculationOptions.PreserveEmptyValues;
			}
		}
		if (listMetaData.ContainsKey("StrictTypeCoercion"))
		{
			if (listMetaData["StrictTypeCoercion"] is bool)
			{
				if ((bool)listMetaData["StrictTypeCoercion"])
				{
					sPCalculationOptions |= SPCalculationOptions.StrictTypeCoercion;
				}
			}
			else if (bool.Parse(listMetaData["StrictTypeCoercion"].ToString()))
			{
				sPCalculationOptions |= SPCalculationOptions.StrictTypeCoercion;
			}
		}
		list.CalculationOptions = sPCalculationOptions;
		if (!list.HasExternalDataSource && GetBooleanListProperty(listMetaData, "DisableGridEditing", out var returnValue))
		{
			list.DisableGridEditing = returnValue;
		}
		if (listMetaData.ContainsKey("BrowserFileHandling"))
		{
			SPBrowserFileHandling browserFileHandling = (SPBrowserFileHandling)Enum.Parse(typeof(SPBrowserFileHandling), (string)listMetaData["BrowserFileHandling"]);
			list.BrowserFileHandling = browserFileHandling;
		}
		if (GetBooleanListProperty(listMetaData, "ReadOnlyUI", out var returnValue2))
		{
			list.ReadOnlyUI = returnValue2;
		}
		if (GetBooleanListProperty(listMetaData, "RestrictUserUpdates", out var returnValue3) && !list.RestrictUserUpdates)
		{
			list.RestrictUserUpdates = returnValue3;
		}
		if (GetBooleanListProperty(listMetaData, "IncludedInMyFilesScope", out var returnValue4) && !list.IncludedInMyFilesScope)
		{
			list.IncludedInMyFilesScope = returnValue4;
		}
		if (listMetaData.ContainsKey("EnableManagedIndexes"))
		{
			list.EnableManagedIndexes = (bool)listMetaData["EnableManagedIndexes"];
		}
	}

	private bool GetBooleanListProperty(Dictionary<string, object> listMetaData, string lookup, out bool returnValue)
	{
		bool result = false;
		returnValue = false;
		if (listMetaData.ContainsKey(lookup))
		{
			result = true;
			if (listMetaData[lookup] is bool)
			{
				returnValue = (bool)listMetaData[lookup];
			}
			else
			{
				returnValue = bool.Parse(listMetaData[lookup].ToString());
			}
		}
		return result;
	}

	protected void UpdateListFields(SPList list, Dictionary<string, object> listMetaData)
	{
		if (listMetaData.ContainsKey("DeletedFields") && base.ImportSettings.RetainObjectIdentity)
		{
			HandleDeletedFields(list, listMetaData);
		}
		if (!listMetaData.ContainsKey("Fields"))
		{
			return;
		}
		Dictionary<string, XmlNode> dictionary = new Dictionary<string, XmlNode>();
		Dictionary<string, object> existingFields = new Dictionary<string, object>();
		List<string> list2 = new List<string>();
		string s = (string)listMetaData["Fields"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		SPSecurity.SetListInHttpContext(HttpContext.Current, list.InternalName);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			string namedStringItem = SPGlobal.GetNamedStringItem(childNode, "Name");
			string namedStringItem2 = SPGlobal.GetNamedStringItem(childNode, "DisplayName");
			list2.Add(namedStringItem);
			if (childNode.Name != "FieldRef" && namedStringItem != "ContentType")
			{
				string namedStringItem3 = SPGlobal.GetNamedStringItem(childNode, "Type");
				if (string.IsNullOrEmpty(namedStringItem3))
				{
					continue;
				}
				SPFieldType fieldType = SPField.GetFieldType(namedStringItem3);
				string namedStringItem4 = SPGlobal.GetNamedStringItem(childNode, "ID");
				if (!string.IsNullOrEmpty(namedStringItem4))
				{
					new Guid(namedStringItem4);
					if (ImportObjectManager.IsLookupField(fieldType, childNode))
					{
						FixLookupFieldSchema(childNode, list.ID, list.ParentWeb.ID);
					}
					if (fieldType == SPFieldType.Calculated && !dictionary.ContainsKey(namedStringItem) && !CheckFormulaFieldsExist(childNode, existingFields))
					{
						dictionary.Add(namedStringItem, childNode);
						continue;
					}
					CreateOrUpdateField(list, namedStringItem, childNode);
					AddExistingField(namedStringItem, namedStringItem2, existingFields);
				}
			}
			else
			{
				AddExistingField(namedStringItem, namedStringItem2, existingFields);
			}
		}
		FixCalculatedFields(list, existingFields, dictionary);
		if (list.BaseType == SPBaseType.Survey && !list.Fields.ReadOnly)
		{
			ReorderFields(list, list2);
		}
	}

	private void ReorderFields(SPList list, List<string> sourceFieldNames)
	{
		HashSet<string> hashSet = new HashSet<string>(sourceFieldNames);
		StringBuilder stringBuilder = new StringBuilder(list.Fields.SchemaXml.Length);
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[1] { "Fields" }));
		int i = 0;
		foreach (SPField field in list.Fields)
		{
			if (!hashSet.Contains(field.InternalName))
			{
				stringBuilder.Append(field.SchemaXml);
				continue;
			}
			for (; i < sourceFieldNames.Count && !list.Fields.ContainsField(sourceFieldNames[i]); i++)
			{
			}
			if (i < sourceFieldNames.Count)
			{
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName(sourceFieldNames[i++]);
				stringBuilder.Append(fieldByInternalName.SchemaXml);
			}
		}
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "</{0}>", new object[1] { "Fields" }));
		if (string.Compare(list.Fields.SchemaXml, stringBuilder.ToString(), ignoreCase: false, CultureInfo.InvariantCulture) != 0)
		{
			try
			{
				ULS.SendTraceTag(8786460u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Reorder fields for list {0}", new object[1] { list.ID }));
				SPWeb parentWeb = list.ParentWeb;
				parentWeb.Request.ReorderFields(parentWeb.Url, list.InternalName, stringBuilder.ToString());
				list.Lists.SetListsStateAsDirty();
				list = parentWeb.Lists[list.ID];
				base.ImportObjectManager.SetCurrentList(list);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8786461u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Failed to reorder the fields and clear the cache for list {0} with error: {1}", new object[2] { list.ID, ex.Message }));
				throw;
			}
		}
	}

	private void AddExistingField(string fieldName, string displayName, Dictionary<string, object> existingFields)
	{
		if (!existingFields.ContainsKey(fieldName))
		{
			existingFields.Add(fieldName, null);
		}
		if (IsValidDisplayName(displayName) && !existingFields.ContainsKey(displayName))
		{
			existingFields.Add(displayName, null);
		}
	}

	private bool IsValidDisplayName(string displayName)
	{
		if (!string.IsNullOrEmpty(displayName))
		{
			return !displayName.StartsWith("$Resources", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool UpdateList(SPWeb web, ref SPList list, bool rethrow)
	{
		try
		{
			list.Update(bFromMigration: true);
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode == -2130575305)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Debug, base.LoggerObject, ex.Message);
				list = GetList(web);
				return false;
			}
			if (rethrow)
			{
				throw;
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, throwNewException: false);
		}
		catch (Exception exception)
		{
			if (rethrow)
			{
				throw;
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
		}
		return true;
	}

	private void HandleDeletedFields(SPList list, Dictionary<string, object> listMetaData)
	{
		string s = (string)listMetaData["DeletedFields"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting fields."));
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(childNode, "FieldId");
			if (string.IsNullOrEmpty(namedStringItem))
			{
				continue;
			}
			Guid fieldId = new Guid(namedStringItem);
			SPField fieldById = list.Fields.GetFieldById(fieldId, bThrowException: false);
			if (fieldById == null)
			{
				continue;
			}
			try
			{
				fieldById.Delete();
			}
			catch (Exception exception)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
	}

	private void HandleDeletedViews(SPList list, Dictionary<string, object> listMetaData)
	{
		string s = (string)listMetaData["DeletedViews"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting views."));
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(childNode, "Id");
			if (string.IsNullOrEmpty(namedStringItem))
			{
				continue;
			}
			try
			{
				Guid id = new Guid(namedStringItem);
				list.Views.Delete(id);
			}
			catch (ArgumentException)
			{
			}
			catch (Exception exception)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
	}

	private void HandleDeletedContentTypes(SPList list, Dictionary<string, object> listMetaData)
	{
		string s = (string)listMetaData["DeletedContentTypes"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting content types."));
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(childNode, "ContentTypeId");
			if (string.IsNullOrEmpty(namedStringItem))
			{
				continue;
			}
			SPContentTypeId sPContentTypeId = SPContentTypeId.Empty;
			try
			{
				sPContentTypeId = new SPContentTypeId(namedStringItem);
				SPContentType sPContentType = list.ContentTypes[sPContentTypeId];
				if (sPContentType != null)
				{
					list.ContentTypes.Delete(sPContentTypeId);
				}
			}
			catch (ArgumentException)
			{
			}
			catch (Exception ex2)
			{
				if (sPContentTypeId != SPContentTypeId.Empty)
				{
					base.ImportObjectManager.AddToBeDeleted(new ContentTypeLookupField(list.ParentWeb.ID, list.ID, sPContentTypeId));
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, ex2.Message);
				}
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
	}

	protected void UpdateListViews(SPList list, Dictionary<string, object> listMetaData, StreamingContext context, ISurrogateSelector selector)
	{
		if (listMetaData.ContainsKey("DeletedViews") && base.ImportSettings.RetainObjectIdentity)
		{
			HandleDeletedViews(list, listMetaData);
		}
		if (!listMetaData.ContainsKey("Views"))
		{
			return;
		}
		string s = (string)listMetaData["Views"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		ViewSerializer viewSerializer = new ViewSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (!base.ImportSettings.RetainObjectIdentity)
			{
				RegenerateWebPartId(childNode);
			}
			XmlDocument xmlDocument2 = new XmlDocument();
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(childNode.OuterXml)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument2.Load(xmlTextReader2);
			}
			SerializationInfo serializationInfo = new SerializationInfo(typeof(SPView), new FormatterConverter());
			serializationInfo.AddValue("Schema", xmlDocument2);
			serializationInfo.AddValue("SourceListId", listMetaData["Id"]);
			viewSerializer.SetObjectData(list, serializationInfo, context, selector);
		}
	}

	protected void UpdateListContentTypes(SPList list, SPWeb web, Dictionary<string, object> listMetaData)
	{
		if (listMetaData.ContainsKey("DeletedContentTypes") && base.ImportSettings.RetainObjectIdentity)
		{
			HandleDeletedContentTypes(list, listMetaData);
		}
		if (!listMetaData.ContainsKey("ContentTypes"))
		{
			return;
		}
		string s = (string)listMetaData["ContentTypes"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			SPContentType sPContentType = null;
			bool flag = childNode.Name == "ContentTypeRef";
			string namedStringItem = SPGlobal.GetNamedStringItem(childNode, "ID");
			string namedStringItem2 = SPGlobal.GetNamedStringItem(childNode, "Name");
			if (flag || namedStringItem2 == null)
			{
				continue;
			}
			SPContentTypeId id = new SPContentTypeId(namedStringItem);
			sPContentType = new SPContentType(id);
			sPContentType.List = list;
			sPContentType.Web = web;
			Guid objectId = new Guid((string)listMetaData["Id"]);
			bool isParentSystemObject = base.ImportObjectManager.IsSystemObject(objectId, SPObjectType.List);
			XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(childNode.OuterXml));
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			sPContentType.Load(xmlTextReader2);
			try
			{
				ContentTypeSerializer.ProcessContentType(sPContentType, childNode.OuterXml, base.ImportObjectManager, isParentSystemObject);
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode != 183 && ex.ErrorCode != -2147020589 && ex.ErrorCode != -2146232832 && ex.ErrorCode != 327754)
				{
					throw;
				}
			}
		}
	}

	private void UpdateListEventReceivers(SPList list, Dictionary<string, object> listMetaData, StreamingContext context, ISurrogateSelector selector)
	{
		if (!listMetaData.ContainsKey("EventReceivers"))
		{
			return;
		}
		string s = (string)listMetaData["EventReceivers"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		EventReceiverSerializer eventReceiverSerializer = new EventReceiverSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("EventReceiver", value);
			eventReceiverSerializer.SetObjectData(list, serializationInfo, context, selector);
		}
	}

	private static void UpdateListUserCustomActions(SPList list, Dictionary<string, object> listMetaData, StreamingContext context, ISurrogateSelector selector)
	{
		if (list == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603058u, ULSCat.msoulscat_WSS_Topology, "list", typeof(ArgumentNullException));
		}
		if (listMetaData == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603059u, ULSCat.msoulscat_WSS_Topology, "listMetaData", typeof(ArgumentNullException));
		}
		if (!listMetaData.ContainsKey("UserCustomActions"))
		{
			return;
		}
		string s = (string)listMetaData["UserCustomActions"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		UserCustomActionSerializer userCustomActionSerializer = new UserCustomActionSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("UserCustomAction", value);
			userCustomActionSerializer.SetObjectData(list, serializationInfo, context, selector);
		}
	}

	private void UpdateListUserResources(SPList list, Dictionary<string, object> listMetaData, StreamingContext context, ISurrogateSelector selector)
	{
		if (!listMetaData.ContainsKey("Resources"))
		{
			return;
		}
		string s = (string)listMetaData["Resources"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		ResourceSerializer resourceSerializer = new ResourceSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("Resource", value);
			resourceSerializer.SetObjectData(list, serializationInfo, context, selector);
		}
	}

	private void RegenerateWebPartId(XmlNode webPartNode)
	{
		if (SPGlobal.GetNamedStringItem(webPartNode, "Name") != null)
		{
			SPGlobal.SetNamedStringItem(webPartNode.OwnerDocument, webPartNode, "Name", Guid.NewGuid().ToString());
		}
		string namedStringItem = SPGlobal.GetNamedStringItem(webPartNode, "FileId");
		if (namedStringItem != null)
		{
			Guid targetId = base.ImportObjectManager.GetTargetId(new Guid(namedStringItem));
			SPGlobal.SetNamedStringItem(webPartNode.OwnerDocument, webPartNode, "FileId", targetId.ToString());
		}
	}

	private void AddToPendingRIFieldUpdateListIfNecessary(SPWeb parentWeb, XmlNode fieldNode, SPList list, Guid listId, SPField existingField)
	{
		string namedStringItem = SPGlobal.GetNamedStringItem(fieldNode, "RelationshipDeleteBehavior");
		SPRelationshipDeleteBehavior sPRelationshipDeleteBehavior = SPRelationshipDeleteBehavior.None;
		if (!string.IsNullOrEmpty(namedStringItem))
		{
			sPRelationshipDeleteBehavior = (SPRelationshipDeleteBehavior)Enum.Parse(typeof(SPRelationshipDeleteBehavior), namedStringItem);
		}
		if (sPRelationshipDeleteBehavior != SPRelationshipDeleteBehavior.None)
		{
			if (existingField is SPFieldLookup field)
			{
				ImportObjectManager.FieldRIUpdate fldUpdate = new ImportObjectManager.FieldRIUpdate(parentWeb, list, field, sPRelationshipDeleteBehavior);
				base.ImportObjectManager.AddToPendingRIFields(fldUpdate);
				SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "RelationshipDeleteBehavior", "None");
				return;
			}
			string namedStringItem2 = SPGlobal.GetNamedStringItem(fieldNode, "ID");
			Guid guid = Guid.Empty;
			SPUtility.TryParseGuid(namedStringItem2, out guid);
			ImportObjectManager.FieldRIUpdate fieldRIUpdate = null;
			fieldRIUpdate = ((list != null) ? new ImportObjectManager.FieldRIUpdate(parentWeb, list, guid, sPRelationshipDeleteBehavior) : new ImportObjectManager.FieldRIUpdate(parentWeb, listId, guid, sPRelationshipDeleteBehavior));
			base.ImportObjectManager.AddToPendingRIFields(fieldRIUpdate);
			SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "RelationshipDeleteBehavior", "None");
		}
	}

	private bool FixLookupFieldSchema(XmlNode fieldNode, Guid listId, Guid parentWebId)
	{
		bool flag = false;
		string namedStringItem = SPGlobal.GetNamedStringItem(fieldNode, "List");
		if (!ContentTypeSerializer.IsPossibleListGuidLookup(namedStringItem))
		{
			return true;
		}
		Guid guid = new Guid(namedStringItem);
		string namedStringItem2 = SPGlobal.GetNamedStringItem(fieldNode, "WebId");
		Guid webId = ((!string.IsNullOrEmpty(namedStringItem2)) ? new Guid(namedStringItem2) : parentWebId);
		Guid targetListId = Guid.Empty;
		Guid targetWebId = Guid.Empty;
		if ((fieldNode.Attributes["CountRelated"] == null || !(fieldNode.Attributes["CountRelated"].Value == "TRUE")) && base.ImportObjectManager.CheckLookupListExists(guid, webId, ref targetListId, ref targetWebId))
		{
			if (targetListId != Guid.Empty && targetWebId != Guid.Empty)
			{
				ImportObjectManager.ReplaceListIdAndWebIdInFieldDefinition(fieldNode, namedStringItem, targetListId, targetWebId);
			}
		}
		else
		{
			string namedStringItem3 = SPGlobal.GetNamedStringItem(fieldNode, "Name");
			ListLookupField lookupInfo = new ListLookupField(parentWebId, listId, guid, namedStringItem3, fieldNode);
			base.ImportObjectManager.AddBrokenLookup(listId, namedStringItem3, lookupInfo);
			flag = true;
		}
		return !flag;
	}

	private bool CheckFormulaFieldsExist(XmlNode fieldNode, Dictionary<string, object> existingFields)
	{
		XmlNode xmlNode = null;
		if (!fieldNode.HasChildNodes)
		{
			return true;
		}
		XmlNodeList childNodes = fieldNode.ChildNodes;
		for (int i = 0; i < childNodes.Count; i++)
		{
			if (childNodes.Item(i).Name == "FieldRefs")
			{
				xmlNode = childNodes.Item(i);
				break;
			}
		}
		if (xmlNode == null)
		{
			return true;
		}
		foreach (XmlNode item in xmlNode)
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(item, "Name");
			if (!existingFields.ContainsKey(namedStringItem))
			{
				return false;
			}
		}
		return true;
	}

	private void CreateOrUpdateField(SPList list, string fieldName, XmlNode fieldNode)
	{
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName, bThrowException: false);
		string namedStringItem = SPGlobal.GetNamedStringItem(fieldNode, "EnforceUniqueValues");
		if (!string.IsNullOrEmpty(namedStringItem) && SPUtility.StsCompareStrings(namedStringItem, "True") && fieldByInternalName != null && !fieldByInternalName.EnforceUniqueValues)
		{
			base.ImportObjectManager.AddToPendingUniqueFields(fieldByInternalName);
			SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "EnforceUniqueValues", "False");
		}
		AddToPendingRIFieldUpdateListIfNecessary(list.ParentWeb, fieldNode, list, list.ID, fieldByInternalName);
		if (fieldByInternalName == null)
		{
			try
			{
				list.Fields.AddFieldAsXmlInternal(fieldNode.OuterXml, addToDefaultView: false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint);
				return;
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130575273 || ex.ErrorCode == -2130575270 || ex.ErrorCode == -2130575295)
				{
					base.ImportObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Formula may contain an invalid column. Please check formula in list {0} is correct.", new object[1] { list.RootFolder.ServerRelativeUrl }));
					list.ParentWeb.Request.SetVar(list.ParentWeb.Url, "IgnoreInvalidFormula", "TRUE");
					list.Fields.AddFieldAsXmlInternal(fieldNode.OuterXml, addToDefaultView: false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint);
					list.ParentWeb.Request.SetVar(list.ParentWeb.Url, "IgnoreInvalidFormula", null);
					return;
				}
				throw;
			}
		}
		try
		{
			if (!ImportObjectManager.FieldSchemaEquals(fieldNode, fieldByInternalName))
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, string.Format(CultureInfo.InvariantCulture, "Updating field {0}.", new object[1] { fieldByInternalName.InternalName }));
				fieldByInternalName.SchemaXml = fieldNode.OuterXml;
			}
		}
		catch
		{
			if (fieldByInternalName.Type != SPFieldType.Calculated && fieldByInternalName.Type != SPFieldType.Text)
			{
				throw;
			}
			XmlNodeList childNodes = fieldNode.ChildNodes;
			XmlNode xmlNode = null;
			for (int i = 0; i < childNodes.Count; i++)
			{
				if (childNodes.Item(i).Name == "Formula" || childNodes.Item(i).Name == "DefaultFormula")
				{
					xmlNode = childNodes.Item(i);
					break;
				}
			}
			if (xmlNode == null)
			{
				throw;
			}
			string text = SPGlobal.HtmlDecode(xmlNode.InnerText);
			if (text == null)
			{
				throw;
			}
			if (list == null)
			{
				throw;
			}
			SPWeb parentWeb = list.ParentWeb;
			text = parentWeb.Request.CallCalcEngine(1, parentWeb.Url, list.InternalName, text, null);
			xmlNode.InnerText = text;
			fieldByInternalName.SchemaXml = fieldNode.OuterXml;
		}
	}

	private void FixCalculatedFields(SPList list, Dictionary<string, object> existingFields, Dictionary<string, XmlNode> calculatedFields)
	{
		bool flag = calculatedFields.Count > 0;
		int num = 0;
		while (flag && num < 3)
		{
			flag = false;
			num++;
			foreach (KeyValuePair<string, XmlNode> calculatedField in calculatedFields)
			{
				XmlNode value = calculatedField.Value;
				string namedStringItem = SPGlobal.GetNamedStringItem(value, "Name");
				if (!existingFields.ContainsKey(namedStringItem))
				{
					if (CheckFormulaFieldsExist(value, existingFields))
					{
						CreateOrUpdateField(list, namedStringItem, value);
						existingFields.Add(namedStringItem, null);
					}
					else
					{
						flag = true;
					}
				}
			}
		}
	}

	protected override void DeleteObject(DeploymentObject deployObject)
	{
		SPList sPList = null;
		base.ImportObjectManager.EnsureParentWebId(deployObject);
		if (deployObject.ParentWebId != Guid.Empty)
		{
			SPWeb parentWeb = GetParentWeb(deployObject);
			if (!base.ImportObjectManager.IsSystemObject(deployObject.Id, SPObjectType.List) && base.ImportSettings.RetainObjectIdentity)
			{
				sPList = base.ImportObjectManager.GetList(parentWeb, deployObject.Id);
			}
			else
			{
				string strUrl = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.Url);
				string strUrl2 = SPUtility.ConvertToServiceRelUrl(strUrl, parentWeb.ServerRelativeUrl);
				SPFolder folder = parentWeb.GetFolder(strUrl2);
				if (folder.Exists)
				{
					Guid containingDocumentLibrary = folder.ContainingDocumentLibrary;
					sPList = base.ImportObjectManager.GetList(parentWeb, containingDocumentLibrary);
				}
			}
		}
		if (sPList != null)
		{
			if (!sPList.AllowDeletion)
			{
				sPList.AllowDeletion = true;
				sPList.Update();
			}
			sPList.Recycle();
		}
		else
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", SPResource.GetString("ListObject"), deployObject.Id.ToString()));
		}
	}

	protected SPWeb GetParentWeb(DeploymentObject deployObject)
	{
		SPWeb sPWeb = null;
		if (!base.ImportObjectManager.IsSystemObject(deployObject.ParentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
		{
			Guid targetId = base.ImportObjectManager.GetTargetId(deployObject.ParentWebId);
			sPWeb = base.ImportObjectManager.GetWeb(targetId);
		}
		else
		{
			string targetParentUrl = base.ImportObjectManager.GetTargetParentUrl(deployObject.Id, deployObject.ParentId);
			sPWeb = ((targetParentUrl == null) ? base.ImportObjectManager.GetWeb(base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.ParentWebUrl)) : base.ImportObjectManager.GetParentWeb(targetParentUrl, typeof(SPFolder)));
		}
		if (sPWeb == null)
		{
			string text = SPResource.GetString("WebObject");
			SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", text, deployObject.Url, string.Empty));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			if (base.ImportSettings.HaltOnNonfatalError)
			{
				throw ex;
			}
		}
		return sPWeb;
	}
}
