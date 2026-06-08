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

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001779 RID: 6009
	internal class ListSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F90D RID: 63757 RVA: 0x00611F3C File Offset: 0x0061013C
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			object obj2;
			using (SPReliabilityMonitor spreliabilityMonitor = (base.ImportSettings.IsMigrationJob ? new SPReliabilityMonitor("ListSerializer_SetObjectData", TaggingUtilities.ReserveTag(9192326U), TaggingUtilities.ReserveTag(9192327U), TaggingUtilities.ReserveTag(9192328U), base.ImportSettings.JobId.ToString(), base.ImportSettings.SubscriptionId, null, null, SPLogType.Diagnostic, null) : null))
			{
				if (base.HandleDelete(obj as DeploymentObject))
				{
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.Success(null);
					}
					obj2 = null;
				}
				else
				{
					base.InitializeLoggerObject(SPDeploymentObjectType.List, "Title");
					bool flag = false;
					SPWeb spweb = null;
					SPList splist = null;
					spweb = this.GetParentWeb();
					splist = this.GetList(spweb);
					if (!SecurityCheck.OnListImport(base.ImportContext, spweb, splist))
					{
						if (spreliabilityMonitor != null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868882U), "Security Check Failed!", null);
						}
						obj2 = null;
					}
					else if (base.ImportObjectManager.IgnoreObjectInRootWebOnlyList(spweb, base.InfoHelper, base.LoggerObject, "Id"))
					{
						if (spreliabilityMonitor != null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868883U), "Ignore Object in Root Web Only List", null);
						}
						obj2 = null;
					}
					else
					{
						Dictionary<string, object> serializationInfoAsDictionary = this.GetSerializationInfoAsDictionary(info);
						if (splist == null)
						{
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, "Creating");
							try
							{
								splist = this.CreateList(spweb, serializationInfoAsDictionary, base.ImportObjectManager.ExportSettings.ExportPublicSchema);
							}
							catch (SPException ex)
							{
								if (spreliabilityMonitor != null)
								{
									if (DeploymentLogger.IsExpectedFailure(ex))
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192329U), ex, null);
									}
									else
									{
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9192330U), ex, null);
									}
								}
								if (ex.ErrorCode != -2130575237)
								{
									throw;
								}
								base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
								if (base.ExportSettings.HaltOnNonfatalError)
								{
									throw;
								}
							}
							if (splist == null)
							{
								return null;
							}
							flag = true;
						}
						if (!flag)
						{
							SPListTemplateType splistTemplateType;
							try
							{
								splistTemplateType = (SPListTemplateType)Enum.Parse(typeof(SPListTemplateType), (string)serializationInfoAsDictionary["BaseTemplate"]);
							}
							catch (ArgumentException ex2)
							{
								string text = (string)serializationInfoAsDictionary["BaseTemplate"];
								if (!(text == "SolutionsCatalog"))
								{
									if (spreliabilityMonitor != null)
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192331U), ex2, null);
									}
									string @string = SPResource.GetString("InvalidSPListBaseTemplate", new object[] { text });
									base.ImportSettings.Logger.Log(DeploymentLogSeverity.FatalError, base.LoggerObject, @string);
									throw new ArgumentException(@string);
								}
								splistTemplateType = SPListTemplateType.SolutionCatalog;
							}
							if (splist.BaseTemplate != splistTemplateType)
							{
								SPException ex3 = new SPException(SPResource.GetString("ListTemplatesDoNotMatch", new object[]
								{
									splist.Title,
									splistTemplateType.ToString(),
									splist.BaseTemplate.ToString()
								}));
								base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex3, true);
								if (spreliabilityMonitor != null)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868884U), ex3, null);
								}
								return splist;
							}
						}
						this.UpdateListData(splist, serializationInfoAsDictionary);
						if (base.ImportObjectManager.ShouldImportAuthorEditorInfo() && (serializationInfoAsDictionary.ContainsKey("Modified") || serializationInfoAsDictionary.ContainsKey("UserModified")))
						{
							DateTime? dateTime = null;
							DateTime? dateTime2 = null;
							if (serializationInfoAsDictionary.ContainsKey("Modified"))
							{
								dateTime = new DateTime?((DateTime)serializationInfoAsDictionary["Modified"]);
							}
							if (serializationInfoAsDictionary.ContainsKey("UserModified"))
							{
								dateTime2 = new DateTime?((DateTime)serializationInfoAsDictionary["UserModified"]);
							}
							base.ImportObjectManager.AddLastTimeModifiedLookup(new ListModifiedTimeLookupField(spweb.ID, splist.ID, dateTime, dateTime2));
						}
						if (!this.UpdateList(spweb, ref splist, false))
						{
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, "Updating properties.");
							this.UpdateListData(splist, serializationInfoAsDictionary);
							this.UpdateList(spweb, ref splist, false);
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
									if (!SPKillSwitch.IsActivated(new Guid("335477f5-26b5-465a-a5da-dac74a800633"), "02/02/2018", "HasUniqueRoleAssignmentsIsAlwaysTrueForSPMT") && !flag2 && base.ImportSettings.IsMigrationJob && spweb.WebTemplateId == 21)
									{
										if (!SPKillSwitch.IsActivated(new Guid("37909d3d-7c57-4932-a3c0-36ed3b4b4bb4"), "02/02/2018", "HasUniqueRoleAssignmentsIsAlwaysTrueForODB"))
										{
											flag2 = true;
											ULS.SendTraceTag(36282388U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Set breakRoleAssignmentInheritance as true for {0} in {1}.", new object[] { splist.Title, spweb.Url }));
										}
										else
										{
											SPMigrationType migrationType = base.ImportSettings.MigrationType;
										}
									}
								}
								catch (Exception ex4)
								{
									ULS.SendTraceTag(35668190U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Could not set breakRoleAssignmentInheritance as true. Exception: {0}", new object[] { ex4.Message }));
								}
								if (flag2 && !splist.HasUniqueRoleAssignments)
								{
									splist.BreakRoleInheritance(false);
								}
								else if (!flag2 && splist.HasUniqueRoleAssignments)
								{
									splist.ResetRoleInheritance();
								}
							}
							catch (Exception ex5)
							{
								base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, "Cannot update security properties.");
								base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex5, false);
							}
						}
						if (serializationInfoAsDictionary.ContainsKey("EmailAlias"))
						{
							splist.SilentlyIgnoreUnavailableEmailAliases = true;
							splist.EmailAlias = (string)serializationInfoAsDictionary["EmailAlias"];
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, "Updating e-mail alias.");
							this.UpdateList(spweb, ref splist, false);
						}
						if (!flag)
						{
							if (!splist.ContentTypes.ReadOnly)
							{
								this.UpdateListContentTypes(splist, spweb, serializationInfoAsDictionary);
							}
							if (!splist.Fields.ReadOnly)
							{
								this.UpdateListFields(splist, serializationInfoAsDictionary);
							}
							this.UpdateListViews(splist, serializationInfoAsDictionary, context, selector);
						}
						this.UpdateListEventReceivers(splist, serializationInfoAsDictionary, context, selector);
						ListSerializer.UpdateListUserCustomActions(splist, serializationInfoAsDictionary, context, selector);
						this.UpdateListUserResources(splist, serializationInfoAsDictionary, context, selector);
						bool flag3 = false;
						if (!splist.HasExternalDataSource && serializationInfoAsDictionary.ContainsKey("EnableModeration") && splist.EnableModeration != (bool)serializationInfoAsDictionary["EnableModeration"])
						{
							splist.EnableModeration = (bool)serializationInfoAsDictionary["EnableModeration"];
							flag3 = true;
						}
						if (splist.EnableModeration && serializationInfoAsDictionary.ContainsKey("MajorWithMinorVersionsLimit"))
						{
							splist.MajorWithMinorVersionsLimit = (int)serializationInfoAsDictionary["MajorWithMinorVersionsLimit"];
							flag3 = true;
						}
						if (serializationInfoAsDictionary.ContainsKey("ValidationFormula"))
						{
							splist.ValidationFormula = (string)serializationInfoAsDictionary["ValidationFormula"];
							flag3 = true;
						}
						if (serializationInfoAsDictionary.ContainsKey("ValidationMessage"))
						{
							splist.ValidationMessage = (string)serializationInfoAsDictionary["ValidationMessage"];
							flag3 = true;
						}
						if (flag3)
						{
							splist.Update(true);
						}
						if (serializationInfoAsDictionary.ContainsKey("FieldIndexes"))
						{
							string text2 = (string)serializationInfoAsDictionary["FieldIndexes"];
							if (!SPFieldIndexCollection.AddAsXml(spweb, splist, text2))
							{
								base.ImportObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Errors encountered for indexed fields for list {0}.", new object[] { splist.RootFolder.ServerRelativeUrl }));
							}
						}
						if (serializationInfoAsDictionary.ContainsKey("ListDefaultComplianceTag"))
						{
							string string2 = info.GetString("ListDefaultComplianceTag");
							int num = 0;
							int num2 = 0;
							DateTime dateTime3 = DateTime.MinValue;
							if (!string.IsNullOrEmpty(string2))
							{
								if (!int.TryParse(info.GetString("ListDefaultComplianceFlags"), out num))
								{
									num = 0;
								}
								if (!int.TryParse(info.GetString("ListDefaultComplianceTagUserId"), out num2))
								{
									num2 = 0;
								}
								if (serializationInfoAsDictionary.ContainsKey("ListDefaultComplianceTagWrittenTime"))
								{
									dateTime3 = info.GetDateTime("ListDefaultComplianceTagWrittenTime");
								}
								splist.SetListDefaultComplianceTagInternal(string2, num, num2, dateTime3, false);
							}
						}
						base.ImportObjectManager.FixBrokenLookupsForList(new Guid((string)serializationInfoAsDictionary["Id"]));
						try
						{
							splist.Lists.SetListsStateAsDirty();
							if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.Success(null);
							}
						}
						catch (Exception ex6)
						{
							if (spreliabilityMonitor != null)
							{
								if (DeploymentLogger.IsExpectedFailure(ex6))
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192332U), ex6, null);
								}
								else
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9192333U), ex6, null);
								}
							}
							ULS.SendTraceTag(1718695281U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Could not dirty the list state with error: {0}", new object[] { ex6.Message }));
						}
						obj2 = splist;
					}
				}
			}
			return obj2;
		}

		// Token: 0x0600F90E RID: 63758 RVA: 0x006128CC File Offset: 0x00610ACC
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = (ExportObject)obj;
			base.InitializeExport(info, context.Context as ExportStreamingContext);
			base.InitializeLoggerObject(SPDeploymentObjectType.List, exportObject);
			DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
			SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
			if (web == null || !SecurityCheck.OnListExport(base.ExportContext, dataRow.ItemArray[29]))
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			string text = (string)dataRow.ItemArray[3];
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("ListImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				text
			}));
			this.GetListMetaDataFromDataSet(exportObject, dataRow, info);
			try
			{
				this.GetFieldsFromDataSet(exportObject, dataRow, info, !base.ExportSettings.ExportPublicSchema);
				this.GetContentTypesFromDataSet(exportObject, dataRow, info);
				this.GetViewsAndFormsFromDataSet(dataRow, info);
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode != -2130575237 && ex.ErrorCode != -2146232832 && ex.ErrorCode != -2147467259)
				{
					throw;
				}
				base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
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

		// Token: 0x0600F90F RID: 63759 RVA: 0x00612B48 File Offset: 0x00610D48
		private void GetListMetaDataFromDataSet(ExportObject exportObject, DataRow listMetaData, SerializationInfo info)
		{
			SPWeb spweb = null;
			base.InfoHelper.AddValue("Id", exportObject.Id);
			base.InfoHelper.AddValue("RootFolderUrl", exportObject.Url);
			if (!base.ExportObjectManager.ListToRootFolderMap.ContainsKey(exportObject.Id))
			{
				base.ExportObjectManager.ListToRootFolderMap.Add(exportObject.Id, exportObject.Url);
			}
			base.InfoHelper.AddValue("ParentWebId", exportObject.ParentWebId);
			spweb = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
			base.InfoHelper.AddValue("ParentWebUrl", spweb.ServerRelativeUrl);
			base.InfoHelper.AddValue("RootFolderId", 11, listMetaData, false);
			base.InfoHelper.AddValue("Title", 3, listMetaData, false);
			base.InfoHelper.AddValue("Description", 4, listMetaData, true);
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
			SPBaseType spbaseType = (SPBaseType)listMetaData.ItemArray[8];
			base.InfoHelper.AddValue("BaseType", spbaseType.ToString());
			base.InfoHelper.AddValue("ImageUrl", 21, listMetaData, false);
			base.InfoHelper.AddValue("EventSinkAssembly", 23, listMetaData, true);
			base.InfoHelper.AddValue("EventSinkClass", 24, listMetaData, true);
			base.InfoHelper.AddValue("EventSinkData", 25, listMetaData, true);
			SPListTemplateType splistTemplateType = (SPListTemplateType)listMetaData.ItemArray[10];
			info.AddValue("BaseTemplate", splistTemplateType.ToString());
			base.InfoHelper.AddValue("TemplateFeatureId", 9, listMetaData, true);
			base.InfoHelper.AddValue("DocumentTemplateId", 12, listMetaData, true);
			Guid guid = (Guid)listMetaData.ItemArray[39];
			SecurityObjectSerializer.ExportListSecurityAttributes(spweb, guid, base.ExportSettings, info);
			long num = Convert.ToInt64(listMetaData.ItemArray[17], CultureInfo.InvariantCulture);
			long num2 = 0L;
			if (spweb != null && spweb.Site.ContentDatabase.SupportsAllListsFlags2)
			{
				num2 = Convert.ToInt64(listMetaData.ItemArray[41], CultureInfo.InvariantCulture);
			}
			info.AddValue("Flags", num);
			info.AddValue("Flags2", num2);
			if ((num & 16384L) != 0L)
			{
				base.ExportObjectManager.RootWebOnlyList.Add(exportObject.Id, true);
			}
			info.AddValue("AllowDeletion", (num & 4L) == 0L);
			info.AddValue("AllowMultiResponses", (num & 2048L) != 0L);
			if (spbaseType != SPBaseType.DocumentLibrary && spbaseType != SPBaseType.Survey)
			{
				info.AddValue("EnableAttachments", (num & 8L) == 0L);
			}
			bool flag = (num & 1024L) != 0L;
			info.AddValue("EnableModeration", flag);
			if (!base.ExportObjectManager.NonDocLibListWithModeration.ContainsKey(exportObject.Id))
			{
				base.ExportObjectManager.NonDocLibListWithModeration.Add(exportObject.Id, spbaseType != SPBaseType.DocumentLibrary && flag);
			}
			info.AddValue("EnableVersioning", (num & 128L) != 0L);
			info.AddValue("EnableMinorVersions", (num & 524288L) != 0L);
			DraftVisibilityType draftVisibilityType = DraftVisibilityType.Reader;
			if ((num & 524288L) != 0L || (num & 1024L) != 0L)
			{
				if ((num & 1048576L) != 0L)
				{
					draftVisibilityType = DraftVisibilityType.Author;
				}
				else if ((num & 2097152L) != 0L)
				{
					draftVisibilityType = DraftVisibilityType.Approver;
				}
			}
			info.AddValue("RequestAccessEnabled", (num & 512L) == 0L);
			info.AddValue("DraftVersionVisibility", draftVisibilityType.ToString());
			info.AddValue("ForceCheckout", (num & 262144L) != 0L);
			info.AddValue("ExcludeFromTemplate", (num & 8192L) != 0L);
			info.AddValue("Hidden", (num & 256L) != 0L);
			info.AddValue("MultipleDataList", (num & 32L) != 0L);
			info.AddValue("EnableContentTypes", (num & 4194304L) != 0L);
			info.AddValue("NavigateForFormsPages", (num & 36028797018963968L) != 0L);
			info.AddValue("NeedUpdateSiteClientTag", (num & 288230376151711744L) != 0L);
			info.AddValue("Ordered", (num & 1L) != 0L);
			info.AddValue("ForceDefaultContentType", (num & 4294967296L) != 0L);
			info.AddValue("FetchPropertyBagForListView", (num & 4398046511104L) != 0L);
			info.AddValue("ShowUser", (num & 4096L) != 0L);
			info.AddValue("EnablePeopleSelector", (num & 8796093022208L) != 0L);
			info.AddValue("EnableResourceSelector", (num & 35184372088832L) != 0L);
			info.AddValue("NoThrottleListOperations", listMetaData.ItemArray[33]);
			info.AddValue("ReadSecurity", listMetaData.ItemArray[13]);
			info.AddValue("WriteSecurity", listMetaData.ItemArray[14]);
			base.InfoHelper.AddValue("EmailAlias", 26, listMetaData, true);
			base.InfoHelper.AddValue("Version", 7, listMetaData, false);
			base.InfoHelper.AddValue("MajorVersionLimit", 30, listMetaData, 0);
			base.InfoHelper.AddValue("MajorWithMinorVersionsLimit", 31, listMetaData, 0);
			base.InfoHelper.AddValue("Created", 6, listMetaData, false);
			base.InfoHelper.AddValue("Modified", 5, listMetaData, false);
			base.InfoHelper.AddValue("Author", 22, listMetaData, false);
			base.InfoHelper.AddValue("TitleResource", 34, listMetaData, false);
			base.InfoHelper.AddValue("DescriptionResource", 35, listMetaData, false);
			base.InfoHelper.AddValue("DataSource", 36, listMetaData, true);
			string text = listMetaData.ItemArray[37] as string;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					string text2 = spweb.Request.CallCalcEngine(4, spweb.Url, exportObject.Id.ToString("B"), text, null);
					base.InfoHelper.AddValue("ValidationFormula", text2);
				}
				catch (Exception ex)
				{
					base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
					if (base.ExportSettings.HaltOnWarning)
					{
						throw;
					}
				}
			}
			base.InfoHelper.AddValue("ValidationMessage", 38, listMetaData, true);
			int num3;
			if (!(listMetaData.ItemArray[22] is DBNull) && int.TryParse(listMetaData.ItemArray[22].ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out num3))
			{
				base.ExportObjectManager.AddUserGroupLookup(num3, false);
			}
			info.AddValue("EnableDeployWithDependentList", (num & 134217728L) == 0L);
			info.AddValue("EnableFolderCreation", (num & 536870912L) == 0L);
			info.AddValue("DefaultItemOpenUseListSetting", (num & 2251799813685248L) == 1L);
			info.AddValue("DefaultItemOpen", ((num & 268435456L) != 0L) ? DefaultItemOpen.Browser.ToString() : DefaultItemOpen.PreferClient.ToString());
			bool flag2 = false;
			DataRow[] childRows = listMetaData.GetChildRows("WebPartsRelation");
			if (childRows.Length > 0)
			{
				foreach (DataRow dataRow in childRows)
				{
					if (Convert.ToInt32((byte)dataRow.ItemArray[2]) == 0 && (int)dataRow.ItemArray[27] == 1)
					{
						flag2 = true;
						break;
					}
				}
			}
			info.AddValue("OnQuickLaunch", flag2);
			if (!(listMetaData.ItemArray[32] is DBNull))
			{
				string text3 = (string)listMetaData.ItemArray[32];
				string[] array2 = text3.Split(new char[] { '|' });
				if (array2.Length == 2)
				{
					info.AddValue("SendToLocationName", array2[0]);
					info.AddValue("SendToLocationUrl", array2[1]);
				}
			}
			info.AddValue("EnableAssignToEmail", (num & 64L) != 0L);
			info.AddValue("EnableSyndication", (num & 274877906944L) == 0L);
			bool flag3 = (num & 549755813888L) != 0L;
			info.AddValue("IrmEnabled", flag3);
			info.AddValue("IrmExpire", flag3 && (num & 1099511627776L) != 0L);
			info.AddValue("IrmReject", flag3 && (num & 2199023255552L) != 0L);
			info.AddValue("NoCrawl", (num & 34359738368L) != 0L);
			info.AddValue("ParserDisabled", (num2 & 1L) != 0L);
			info.AddValue("CrawlNonDefaultViews", (num2 & 2L) != 0L);
			info.AddValue("Followable", listMetaData.ItemArray[40]);
			info.AddValue("PreserveEmptyValues", (num & 140737488355328L) != 0L);
			info.AddValue("StrictTypeCoercion", (num & 72057594037927936L) != 0L);
			info.AddValue("EnforceDataValidation", (num & 1125899906842624L) != 0L);
			info.AddValue("ExcludeFromOfflineClient", (num & 562949953421312L) != 0L);
			info.AddValue("DisableGridEditing", (num & 9007199254740992L) != 0L);
			if ((num & 18014398509481984L) != 0L)
			{
				info.AddValue("BrowserFileHandling", SPBrowserFileHandling.Strict);
			}
			else
			{
				info.AddValue("BrowserFileHandling", SPBrowserFileHandling.Permissive);
			}
			info.AddValue("ReadOnlyUI", (num & 576460752303423488L) != 0L);
			info.AddValue("RestrictUserUpdates", (num & 1152921504606846976L) != 0L);
			info.AddValue("IncludedInMyFilesScope", (num & 2305843009213693952L) != 0L);
			info.AddValue("EnableManagedIndexes", (num & 4611686018427387904L) == 0L);
			info.AddValue("FileSavePostProcessingEnabled", (num & 8L) != 0L);
			if ((num2 & 16L) != 0L)
			{
				info.AddValue("Experience", "New");
			}
			else if ((num2 & 32L) != 0L)
			{
				info.AddValue("Experience", "Classic");
			}
			else
			{
				info.AddValue("Experience", "Auto");
			}
			info.AddValue("ExemptFromBlockDownloadOfNonViewableFiles", (num2 & 64L) != 0L);
			if (spweb.Site.ContentDatabase.SupportsPrimeForComplianceTag)
			{
				object obj = listMetaData.ItemArray[42];
				object obj2 = listMetaData.ItemArray[43];
				object obj3 = listMetaData.ItemArray[44];
				object obj4 = listMetaData.ItemArray[45];
				string text4 = string.Empty;
				DateTime dateTime = DateTime.MinValue;
				if (obj != null && obj != DBNull.Value)
				{
					text4 = obj.ToString();
					info.AddValue("ListDefaultComplianceTag", text4);
				}
				if (obj2 != null && obj2 != DBNull.Value)
				{
					int num4 = (int)obj2;
					info.AddValue("ListDefaultComplianceFlags", num4);
				}
				if (obj3 != null && obj3 != DBNull.Value)
				{
					int num5 = (int)obj3;
					info.AddValue("ListDefaultComplianceTagUserId", num5);
				}
				if (obj4 != null && obj4 != DBNull.Value)
				{
					dateTime = (DateTime)obj4;
					info.AddValue("ListDefaultComplianceTagWrittenTime", dateTime);
				}
			}
			if (spweb.Site.ContentDatabase.SupportsAllListAuxUserModified)
			{
				base.InfoHelper.AddValue("UserModified", 46, listMetaData, false);
			}
		}

		// Token: 0x0600F910 RID: 63760 RVA: 0x006137A8 File Offset: 0x006119A8
		private void GetContentTypesFromDataSet(ExportObject exportObject, DataRow listMetaData, SerializationInfo info)
		{
			if (listMetaData.ItemArray[28] is DBNull)
			{
				return;
			}
			byte[] array = (byte[])listMetaData.ItemArray[28];
			string text = null;
			SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
			web.Request.UnCompressListSchemaForExport(web.Url, array, out text);
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			stringBuilder.Append(text);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<p>" + text + "</p>");
			XmlElement documentElement = xmlDocument.DocumentElement;
			foreach (object obj in documentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("//Field");
				foreach (object obj2 in xmlNodeList)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					XmlElement xmlElement = (XmlElement)xmlNode2;
					if (xmlElement.HasAttribute("ID"))
					{
						string attribute = xmlElement.GetAttribute("ID");
						stringBuilder.Replace(attribute, attribute.ToLowerInvariant());
					}
				}
			}
			info.AddValue("ContentTypes", new XmlString(stringBuilder.ToString(), XmlStringType.Fragment), typeof(XmlString));
		}

		// Token: 0x0600F911 RID: 63761 RVA: 0x00613938 File Offset: 0x00611B38
		private void GetFieldsFromDataSet(ExportObject exportObject, DataRow listMetaData, SerializationInfo info, bool compressedXml)
		{
			if (listMetaData.ItemArray[15] is DBNull)
			{
				return;
			}
			byte[] array = (byte[])listMetaData.ItemArray[15];
			string text = null;
			string text2 = null;
			SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
			web.Request.UnCompressListSchemaForExport(web.Url, array, out text);
			if (!compressedXml)
			{
				string text3 = (string)listMetaData.ItemArray[3];
				SPListTemplateType splistTemplateType = (SPListTemplateType)listMetaData.ItemArray[10];
				string text4 = null;
				if (!(listMetaData.ItemArray[9] is DBNull))
				{
					text4 = listMetaData[9].ToString();
				}
				string text5 = null;
				string text6 = null;
				ImportObjectManager.RemoveLookupDefaultValue(ref text);
				web.Request.ExpandListSchemaForExport(web.Url, text3, (int)splistTemplateType, text4, text, out text5, out text6);
				text = text5;
				text2 = text6;
			}
			info.AddValue("Fields", new XmlString(text, XmlStringType.Fragment), typeof(XmlString));
			this.ParseLookups(text);
			if (!string.IsNullOrEmpty(text2))
			{
				info.AddValue("FieldIndexes", new XmlString(text2, XmlStringType.Fragment), typeof(XmlString));
			}
		}

		// Token: 0x0600F912 RID: 63762 RVA: 0x00613A4C File Offset: 0x00611C4C
		private void ParseLookups(string fieldsXml)
		{
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer(fieldsXml.Length + 20))
			{
				spchunkedStringBuffer.Append("<_Fields>");
				spchunkedStringBuffer.Append(fieldsXml);
				spchunkedStringBuffer.Append("</_Fields>");
				using (SPXmlTextReader spxmlTextReader = new SPXmlTextReader(spchunkedStringBuffer))
				{
					while (spxmlTextReader.Read())
					{
						if (spxmlTextReader.IsStartElement("Field"))
						{
							string attribute = spxmlTextReader.GetAttribute("Type");
							if (attribute != null)
							{
								SPFieldType fieldType = SPField.GetFieldType(attribute);
								if (fieldType == SPFieldType.Lookup || !string.IsNullOrEmpty(spxmlTextReader.GetAttribute("List")))
								{
									string attribute2 = spxmlTextReader.GetAttribute("List");
									if (ContentTypeSerializer.IsPossibleListGuidLookup(attribute2))
									{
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
							}
						}
					}
				}
			}
		}

		// Token: 0x0600F913 RID: 63763 RVA: 0x00613BAC File Offset: 0x00611DAC
		private void GetViewsAndFormsFromDataSet(DataRow listMetaData, SerializationInfo info)
		{
			DataRow[] childRows = listMetaData.GetChildRows("WebPartsRelation");
			if (childRows.Length > 0)
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				foreach (DataRow dataRow in childRows)
				{
					PAGETYPE pagetype = (PAGETYPE)Convert.ToInt32((byte)dataRow.ItemArray[2]);
					if (pagetype >= PAGETYPE.PAGE_DEFAULTVIEW && pagetype < PAGETYPE.PAGE_DISPLAYFORM)
					{
						arrayList.Add(dataRow);
					}
					else if (pagetype != PAGETYPE.PAGE_INVALID)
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
		}

		// Token: 0x0600F914 RID: 63764 RVA: 0x00613C70 File Offset: 0x00611E70
		protected SPWeb GetParentWeb()
		{
			SPWeb spweb = null;
			Guid empty = Guid.Empty;
			string text = null;
			SerializationInfo info = base.InfoHelper.Info;
			Guid guid = new Guid(info.GetString("ParentWebId"));
			if (!base.ImportObjectManager.IsSystemObject(guid, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
			{
				Guid targetId = base.ImportObjectManager.GetTargetId(guid);
				spweb = base.ImportObjectManager.GetWeb(targetId);
			}
			else
			{
				Guid guid2 = new Guid(info.GetString("Id"));
				if (base.InfoHelper.Contains("RootFolderId"))
				{
					empty = new Guid(info.GetString("RootFolderId"));
				}
				string targetParentUrl = base.ImportObjectManager.GetTargetParentUrl(guid2, empty);
				if (targetParentUrl != null)
				{
					spweb = base.ImportObjectManager.GetParentWeb(targetParentUrl, typeof(SPFolder));
					if (spweb == null)
					{
						spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(guid));
					}
				}
				else if (base.InfoHelper.Contains("ParentWebUrl"))
				{
					string @string = info.GetString("ParentWebUrl");
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(@string);
					spweb = base.ImportObjectManager.GetWeb(text);
				}
			}
			if (spweb == null)
			{
				string string2 = SPResource.GetString("ReqAccList", new object[0]);
				string string3 = info.GetString("Title");
				if (text == null && base.ImportSettings.RetainObjectIdentity)
				{
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(info.GetString("ParentWebUrl"));
				}
				SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", new object[]
				{
					string2,
					string3,
					(text == null) ? string.Empty : text
				}));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				throw ex;
			}
			return spweb;
		}

		// Token: 0x0600F915 RID: 63765 RVA: 0x00613E44 File Offset: 0x00612044
		private SPList GetList(SPWeb parentWeb)
		{
			SerializationInfo info = base.InfoHelper.Info;
			Guid guid = new Guid(info.GetString("Id"));
			Guid empty = Guid.Empty;
			if (base.InfoHelper.Contains("RootFolderId"))
			{
				empty = new Guid(info.GetString("RootFolderId"));
			}
			string @string = info.GetString("RootFolderUrl");
			SPList splist;
			if (base.ImportObjectManager.IsSystemObject(guid, SPObjectType.List) || !base.ImportSettings.RetainObjectIdentity)
			{
				string text = SPResourcePath.ToDecodedUrl(FolderSerializer.GetFolderUrl(empty, @string, Guid.Empty, guid, parentWeb, base.ImportObjectManager));
				splist = base.ImportObjectManager.GetListFromFolderUrl(text, parentWeb);
				if (splist != null)
				{
					base.ImportObjectManager.MapObjectId(guid, splist.ID);
					base.ImportObjectManager.MapParentId(guid, parentWeb.ID);
					WebPartSerializer.FixWebParts(base.ImportObjectManager, guid, splist.ID);
				}
			}
			else
			{
				splist = base.ImportObjectManager.GetList(parentWeb, guid, true);
				if (splist != null && base.ImportObjectManager.LookupListMap.ContainsKey(guid))
				{
					base.ImportObjectManager.MapObjectId(guid, splist.ID);
					base.ImportObjectManager.MapParentId(guid, parentWeb.ID);
				}
			}
			return splist;
		}

		// Token: 0x0600F916 RID: 63766 RVA: 0x00613F78 File Offset: 0x00612178
		protected SPList CreateList(SPWeb parentWeb, Dictionary<string, object> listMetaData, bool usingPublicSchema)
		{
			Guid empty = Guid.Empty;
			Guid guid = Guid.Empty;
			empty = new Guid((string)listMetaData["Id"]);
			Guid guid2 = (base.ImportSettings.RetainObjectIdentity ? empty : Guid.NewGuid());
			if (listMetaData.ContainsKey("RootFolderId"))
			{
				guid = new Guid((string)listMetaData["RootFolderId"]);
				guid = base.ImportObjectManager.GetTargetId(guid);
			}
			string text;
			if (listMetaData.ContainsKey("TitleResource"))
			{
				text = (string)listMetaData["TitleResource"];
			}
			else
			{
				text = (string)listMetaData["Title"];
			}
			string text2;
			if (listMetaData.ContainsKey("DescriptionResource"))
			{
				text2 = (string)listMetaData["DescriptionResource"];
			}
			else
			{
				text2 = (string)listMetaData["Description"];
			}
			SPListTemplateType splistTemplateType = (SPListTemplateType)Enum.Parse(typeof(SPListTemplateType), (string)listMetaData["BaseTemplate"]);
			string text3 = null;
			if (listMetaData.ContainsKey("TemplateFeatureId"))
			{
				text3 = (string)listMetaData["TemplateFeatureId"];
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
					num |= 4L;
				}
				if (listMetaData.ContainsKey("ExcludeFromTemplate") && (bool)listMetaData["ExcludeFromTemplate"])
				{
					num |= 8192L;
				}
				if (listMetaData.ContainsKey("EnableAttachments") && !(bool)listMetaData["EnableAttachments"])
				{
					num |= 8L;
				}
				if (listMetaData.ContainsKey("MultipleDataList") && (bool)listMetaData["MultipleDataList"])
				{
					num |= (long)listMetaData["MultipleDataList"];
				}
			}
			long num2 = 0L;
			if (listMetaData.ContainsKey("Flags2"))
			{
				num2 = Convert.ToInt64(listMetaData["Flags2"], CultureInfo.InvariantCulture);
			}
			int num3 = 0;
			if (listMetaData.ContainsKey("Version"))
			{
				num3 = Convert.ToInt32(listMetaData["Version"], CultureInfo.InvariantCulture) + 1;
			}
			string text4 = null;
			if (listMetaData.ContainsKey("ImageUrl"))
			{
				text4 = (string)listMetaData["ImageUrl"];
			}
			string text5 = null;
			if (listMetaData.ContainsKey("EventSinkAssembly"))
			{
				text5 = (string)listMetaData["EventSinkAssembly"];
			}
			string text6 = null;
			if (listMetaData.ContainsKey("EventSinkClass"))
			{
				text6 = (string)listMetaData["EventSinkClass"];
			}
			string text7 = null;
			if (listMetaData.ContainsKey("EventSinkData"))
			{
				text7 = (string)listMetaData["EventSinkData"];
			}
			bool flag = !usingPublicSchema;
			string fieldsXml = this.GetFieldsXml(listMetaData, guid2, parentWeb, ref flag);
			string text8 = null;
			if (listMetaData.ContainsKey("ContentTypes"))
			{
				text8 = (string)listMetaData["ContentTypes"];
			}
			Guid guid3 = Guid.Empty;
			if (listMetaData.ContainsKey("DocumentTemplateId"))
			{
				guid3 = new Guid((string)listMetaData["DocumentTemplateId"]);
				if (!base.ImportSettings.RetainObjectIdentity)
				{
					guid3 = base.ImportObjectManager.GetTargetId(guid3);
				}
			}
			DateTime dateTime = DateTime.UtcNow;
			if (base.ImportObjectManager.ShouldImportAuthorEditorInfo() && listMetaData.ContainsKey("Created"))
			{
				dateTime = (DateTime)listMetaData["Created"];
			}
			int num4 = 0;
			int num5;
			if (base.ImportObjectManager.ShouldImportAuthorEditorInfo() && listMetaData.ContainsKey("Author") && int.TryParse(listMetaData["Author"].ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out num5))
			{
				num4 = base.ImportObjectManager.ConvertToDestUserId(num5);
			}
			string viewsXml = this.GetViewsXml(listMetaData, guid2);
			string formsXml = this.GetFormsXml(listMetaData);
			parentWeb.Request.CreateListOnImport(parentWeb.Url, ref guid2, text, text2, (int)splistTemplateType, text3, guid, Convert.ToInt64(num), Convert.ToInt64(num2), num3, num4, fieldsXml, text8, text4, text5, text6, text7, guid3, viewsXml, formsXml, flag, dateTime);
			if (listMetaData.ContainsKey("DataSource"))
			{
				string text9 = (string)listMetaData["DataSource"];
				string text10 = null;
				if (listMetaData.ContainsKey("RootFolderUrl"))
				{
					text10 = (string)listMetaData["RootFolderUrl"];
				}
				SPListDataSource splistDataSource = new SPListDataSource(null, text9);
				SPExternalList.SetListDataSource(parentWeb, guid2, parentWeb.Url + text10, splistDataSource, true);
			}
			parentWeb.Lists.SetListsStateAsDirty();
			SPList splist = parentWeb.Lists[guid2];
			if (!base.ImportSettings.RetainObjectIdentity || base.ImportObjectManager.LookupListMap.ContainsKey(empty))
			{
				base.ImportObjectManager.MapObjectId(empty, guid2);
				base.ImportObjectManager.MapParentId(empty, parentWeb.ID);
				WebPartSerializer.FixWebParts(base.ImportObjectManager, empty, guid2);
			}
			base.ImportObjectManager.SetCurrentList(splist);
			return splist;
		}

		// Token: 0x0600F917 RID: 63767 RVA: 0x00614474 File Offset: 0x00612674
		private string GetFieldsXml(Dictionary<string, object> listMetaData, Guid listId, SPWeb parentWeb, ref bool compressedXml)
		{
			string text = null;
			if (listMetaData.ContainsKey("Fields"))
			{
				text = (string)listMetaData["Fields"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.Name != "FieldRef")
					{
						string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "Type");
						string namedStringItem2 = SPGlobal.GetNamedStringItem(xmlNode, "Name");
						if (!string.IsNullOrEmpty(namedStringItem))
						{
							SPFieldType fieldType = SPField.GetFieldType(namedStringItem);
							string namedStringItem3 = SPGlobal.GetNamedStringItem(xmlNode, "ID");
							if (!string.IsNullOrEmpty(namedStringItem3))
							{
								if (ImportObjectManager.IsLookupField(fieldType, xmlNode))
								{
									this.FixLookupFieldSchema(xmlNode, listId, parentWeb.ID);
									this.AddToPendingRIFieldUpdateListIfNecessary(parentWeb, xmlNode, null, listId, null);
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
									xmlNode.InnerXml = documentElement.InnerXml;
									xmlNode.Attributes.RemoveNamedItem("ColName");
									xmlNode.Attributes.RemoveNamedItem("RowOrdinal");
									SPGlobal.SetNamedStringItem(xmlNode.OwnerDocument, xmlNode, "Type", "Computed");
								}
							}
						}
					}
				}
				text = xmlDocument.DocumentElement.InnerXml;
			}
			else
			{
				compressedXml = true;
			}
			return text;
		}

		// Token: 0x0600F918 RID: 63768 RVA: 0x006146B8 File Offset: 0x006128B8
		private string GetViewsXml(Dictionary<string, object> listMetaData, Guid listId)
		{
			string text = null;
			if (listMetaData.ContainsKey("Views"))
			{
				text = (string)listMetaData["Views"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (!base.ImportSettings.RetainObjectIdentity)
					{
						this.RegenerateWebPartId(xmlNode);
					}
				}
				text = xmlDocument.OuterXml;
			}
			return text;
		}

		// Token: 0x0600F919 RID: 63769 RVA: 0x00614790 File Offset: 0x00612990
		private string GetFormsXml(Dictionary<string, object> listMetaData)
		{
			string text = null;
			if (listMetaData.ContainsKey("Forms"))
			{
				text = (string)listMetaData["Forms"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (!base.ImportSettings.RetainObjectIdentity)
					{
						this.RegenerateWebPartId(xmlNode);
					}
				}
				text = xmlDocument.OuterXml;
			}
			return text;
		}

		// Token: 0x0600F91A RID: 63770 RVA: 0x00614868 File Offset: 0x00612A68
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
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("CannotSetEnableThrottle", new object[0]));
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
					if (!string.Equals(ex.Message, SPResource.GetString("FoldersNotAllowed", new object[0])))
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
						throw;
					}
				}
			}
			bool flag3 = false;
			if (listMetaData.ContainsKey("DefaultItemOpenUseListSetting") && listMetaData["DefaultItemOpenUseListSetting"] is bool)
			{
				flag3 = true;
				bool flag4 = (bool)listMetaData["DefaultItemOpenUseListSetting"];
				if (flag4 && listMetaData.ContainsKey("DefaultItemOpen"))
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
			string text;
			if (listMetaData.ContainsKey("Experience") && (text = (string)listMetaData["Experience"]) != null)
			{
				if (!(text == "New"))
				{
					if (!(text == "Classic"))
					{
						if (text == "Auto")
						{
							list.ListExperienceOptions = SPListExperience.Auto;
						}
					}
					else
					{
						list.ListExperienceOptions = SPListExperience.ClassicExperience;
					}
				}
				else
				{
					list.ListExperienceOptions = SPListExperience.NewExperience;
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
			SPCalculationOptions spcalculationOptions = SPCalculationOptions.None;
			if (listMetaData.ContainsKey("PreserveEmptyValues"))
			{
				if (listMetaData["PreserveEmptyValues"] is bool)
				{
					if ((bool)listMetaData["PreserveEmptyValues"])
					{
						spcalculationOptions |= SPCalculationOptions.PreserveEmptyValues;
					}
				}
				else if (bool.Parse(listMetaData["PreserveEmptyValues"].ToString()))
				{
					spcalculationOptions |= SPCalculationOptions.PreserveEmptyValues;
				}
			}
			if (listMetaData.ContainsKey("StrictTypeCoercion"))
			{
				if (listMetaData["StrictTypeCoercion"] is bool)
				{
					if ((bool)listMetaData["StrictTypeCoercion"])
					{
						spcalculationOptions |= SPCalculationOptions.StrictTypeCoercion;
					}
				}
				else if (bool.Parse(listMetaData["StrictTypeCoercion"].ToString()))
				{
					spcalculationOptions |= SPCalculationOptions.StrictTypeCoercion;
				}
			}
			list.CalculationOptions = spcalculationOptions;
			bool flag5;
			if (!list.HasExternalDataSource && this.GetBooleanListProperty(listMetaData, "DisableGridEditing", out flag5))
			{
				list.DisableGridEditing = flag5;
			}
			if (listMetaData.ContainsKey("BrowserFileHandling"))
			{
				SPBrowserFileHandling spbrowserFileHandling = (SPBrowserFileHandling)Enum.Parse(typeof(SPBrowserFileHandling), (string)listMetaData["BrowserFileHandling"]);
				list.BrowserFileHandling = spbrowserFileHandling;
			}
			bool flag6;
			if (this.GetBooleanListProperty(listMetaData, "ReadOnlyUI", out flag6))
			{
				list.ReadOnlyUI = flag6;
			}
			bool flag7;
			if (this.GetBooleanListProperty(listMetaData, "RestrictUserUpdates", out flag7) && !list.RestrictUserUpdates)
			{
				list.RestrictUserUpdates = flag7;
			}
			bool flag8;
			if (this.GetBooleanListProperty(listMetaData, "IncludedInMyFilesScope", out flag8) && !list.IncludedInMyFilesScope)
			{
				list.IncludedInMyFilesScope = flag8;
			}
			if (listMetaData.ContainsKey("EnableManagedIndexes"))
			{
				list.EnableManagedIndexes = (bool)listMetaData["EnableManagedIndexes"];
			}
		}

		// Token: 0x0600F91B RID: 63771 RVA: 0x006154CC File Offset: 0x006136CC
		private bool GetBooleanListProperty(Dictionary<string, object> listMetaData, string lookup, out bool returnValue)
		{
			bool flag = false;
			returnValue = false;
			if (listMetaData.ContainsKey(lookup))
			{
				flag = true;
				if (listMetaData[lookup] is bool)
				{
					returnValue = (bool)listMetaData[lookup];
				}
				else
				{
					returnValue = bool.Parse(listMetaData[lookup].ToString());
				}
			}
			return flag;
		}

		// Token: 0x0600F91C RID: 63772 RVA: 0x0061551C File Offset: 0x0061371C
		protected void UpdateListFields(SPList list, Dictionary<string, object> listMetaData)
		{
			if (listMetaData.ContainsKey("DeletedFields") && base.ImportSettings.RetainObjectIdentity)
			{
				this.HandleDeletedFields(list, listMetaData);
			}
			if (listMetaData.ContainsKey("Fields"))
			{
				Dictionary<string, XmlNode> dictionary = new Dictionary<string, XmlNode>();
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				List<string> list2 = new List<string>();
				string text = (string)listMetaData["Fields"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, list.InternalName);
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.NodeType == XmlNodeType.Element)
					{
						string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "Name");
						string namedStringItem2 = SPGlobal.GetNamedStringItem(xmlNode, "DisplayName");
						list2.Add(namedStringItem);
						if (xmlNode.Name != "FieldRef" && namedStringItem != "ContentType")
						{
							string namedStringItem3 = SPGlobal.GetNamedStringItem(xmlNode, "Type");
							if (!string.IsNullOrEmpty(namedStringItem3))
							{
								SPFieldType fieldType = SPField.GetFieldType(namedStringItem3);
								string namedStringItem4 = SPGlobal.GetNamedStringItem(xmlNode, "ID");
								if (!string.IsNullOrEmpty(namedStringItem4))
								{
									new Guid(namedStringItem4);
									if (ImportObjectManager.IsLookupField(fieldType, xmlNode))
									{
										this.FixLookupFieldSchema(xmlNode, list.ID, list.ParentWeb.ID);
									}
									if (fieldType == SPFieldType.Calculated && !dictionary.ContainsKey(namedStringItem) && !this.CheckFormulaFieldsExist(xmlNode, dictionary2))
									{
										dictionary.Add(namedStringItem, xmlNode);
									}
									else
									{
										this.CreateOrUpdateField(list, namedStringItem, xmlNode);
										this.AddExistingField(namedStringItem, namedStringItem2, dictionary2);
									}
								}
							}
						}
						else
						{
							this.AddExistingField(namedStringItem, namedStringItem2, dictionary2);
						}
					}
				}
				this.FixCalculatedFields(list, dictionary2, dictionary);
				if (list.BaseType == SPBaseType.Survey && !list.Fields.ReadOnly)
				{
					this.ReorderFields(list, list2);
				}
			}
		}

		// Token: 0x0600F91D RID: 63773 RVA: 0x00615770 File Offset: 0x00613970
		private void ReorderFields(SPList list, List<string> sourceFieldNames)
		{
			HashSet<string> hashSet = new HashSet<string>(sourceFieldNames);
			StringBuilder stringBuilder = new StringBuilder(list.Fields.SchemaXml.Length);
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[] { "Fields" }));
			int num = 0;
			foreach (object obj in list.Fields)
			{
				SPField spfield = (SPField)obj;
				if (!hashSet.Contains(spfield.InternalName))
				{
					stringBuilder.Append(spfield.SchemaXml);
				}
				else
				{
					while (num < sourceFieldNames.Count && !list.Fields.ContainsField(sourceFieldNames[num]))
					{
						num++;
					}
					if (num < sourceFieldNames.Count)
					{
						SPField fieldByInternalName = list.Fields.GetFieldByInternalName(sourceFieldNames[num++]);
						stringBuilder.Append(fieldByInternalName.SchemaXml);
					}
				}
			}
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "</{0}>", new object[] { "Fields" }));
			if (string.Compare(list.Fields.SchemaXml, stringBuilder.ToString(), false, CultureInfo.InvariantCulture) != 0)
			{
				try
				{
					ULS.SendTraceTag(8786460U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Reorder fields for list {0}", new object[] { list.ID }));
					SPWeb parentWeb = list.ParentWeb;
					parentWeb.Request.ReorderFields(parentWeb.Url, list.InternalName, stringBuilder.ToString());
					list.Lists.SetListsStateAsDirty();
					list = parentWeb.Lists[list.ID];
					base.ImportObjectManager.SetCurrentList(list);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8786461U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Failed to reorder the fields and clear the cache for list {0} with error: {1}", new object[] { list.ID, ex.Message }));
					throw;
				}
			}
		}

		// Token: 0x0600F91E RID: 63774 RVA: 0x006159AC File Offset: 0x00613BAC
		private void AddExistingField(string fieldName, string displayName, Dictionary<string, object> existingFields)
		{
			if (!existingFields.ContainsKey(fieldName))
			{
				existingFields.Add(fieldName, null);
			}
			if (this.IsValidDisplayName(displayName) && !existingFields.ContainsKey(displayName))
			{
				existingFields.Add(displayName, null);
			}
		}

		// Token: 0x0600F91F RID: 63775 RVA: 0x006159D9 File Offset: 0x00613BD9
		private bool IsValidDisplayName(string displayName)
		{
			return !string.IsNullOrEmpty(displayName) && !displayName.StartsWith("$Resources", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600F920 RID: 63776 RVA: 0x006159F4 File Offset: 0x00613BF4
		private bool UpdateList(SPWeb web, ref SPList list, bool rethrow)
		{
			try
			{
				list.Update(true);
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130575305)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Debug, base.LoggerObject, ex.Message);
					list = this.GetList(web);
					return false;
				}
				if (rethrow)
				{
					throw;
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
			}
			catch (Exception ex2)
			{
				if (rethrow)
				{
					throw;
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex2, false);
			}
			return true;
		}

		// Token: 0x0600F921 RID: 63777 RVA: 0x00615AA8 File Offset: 0x00613CA8
		private void HandleDeletedFields(SPList list, Dictionary<string, object> listMetaData)
		{
			string text = (string)listMetaData["DeletedFields"];
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting fields.", new object[0]));
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "FieldId");
				if (!string.IsNullOrEmpty(namedStringItem))
				{
					Guid guid = new Guid(namedStringItem);
					SPField fieldById = list.Fields.GetFieldById(guid, false);
					if (fieldById != null)
					{
						try
						{
							fieldById.Delete();
						}
						catch (Exception ex)
						{
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
							if (base.ImportSettings.HaltOnWarning)
							{
								throw;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600F922 RID: 63778 RVA: 0x00615BF4 File Offset: 0x00613DF4
		private void HandleDeletedViews(SPList list, Dictionary<string, object> listMetaData)
		{
			string text = (string)listMetaData["DeletedViews"];
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting views.", new object[0]));
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "Id");
				if (!string.IsNullOrEmpty(namedStringItem))
				{
					try
					{
						Guid guid = new Guid(namedStringItem);
						list.Views.Delete(guid);
					}
					catch (ArgumentException)
					{
					}
					catch (Exception ex)
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
						if (base.ImportSettings.HaltOnWarning)
						{
							throw;
						}
					}
				}
			}
		}

		// Token: 0x0600F923 RID: 63779 RVA: 0x00615D40 File Offset: 0x00613F40
		private void HandleDeletedContentTypes(SPList list, Dictionary<string, object> listMetaData)
		{
			string text = (string)listMetaData["DeletedContentTypes"];
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting content types.", new object[0]));
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "ContentTypeId");
				if (!string.IsNullOrEmpty(namedStringItem))
				{
					SPContentTypeId spcontentTypeId = SPContentTypeId.Empty;
					try
					{
						spcontentTypeId = new SPContentTypeId(namedStringItem);
						SPContentType spcontentType = list.ContentTypes[spcontentTypeId];
						if (spcontentType != null)
						{
							list.ContentTypes.Delete(spcontentTypeId);
						}
					}
					catch (ArgumentException)
					{
					}
					catch (Exception ex)
					{
						if (spcontentTypeId != SPContentTypeId.Empty)
						{
							base.ImportObjectManager.AddToBeDeleted(new ContentTypeLookupField(list.ParentWeb.ID, list.ID, spcontentTypeId));
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, ex.Message);
						}
						if (base.ImportSettings.HaltOnWarning)
						{
							throw;
						}
					}
				}
			}
		}

		// Token: 0x0600F924 RID: 63780 RVA: 0x00615EE4 File Offset: 0x006140E4
		protected void UpdateListViews(SPList list, Dictionary<string, object> listMetaData, StreamingContext context, ISurrogateSelector selector)
		{
			if (listMetaData.ContainsKey("DeletedViews") && base.ImportSettings.RetainObjectIdentity)
			{
				this.HandleDeletedViews(list, listMetaData);
			}
			if (listMetaData.ContainsKey("Views"))
			{
				string text = (string)listMetaData["Views"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				ViewSerializer viewSerializer = new ViewSerializer();
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (!base.ImportSettings.RetainObjectIdentity)
					{
						this.RegenerateWebPartId(xmlNode);
					}
					XmlDocument xmlDocument2 = new XmlDocument();
					using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(xmlNode.OuterXml)))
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
		}

		// Token: 0x0600F925 RID: 63781 RVA: 0x0061606C File Offset: 0x0061426C
		protected void UpdateListContentTypes(SPList list, SPWeb web, Dictionary<string, object> listMetaData)
		{
			if (listMetaData.ContainsKey("DeletedContentTypes") && base.ImportSettings.RetainObjectIdentity)
			{
				this.HandleDeletedContentTypes(list, listMetaData);
			}
			if (listMetaData.ContainsKey("ContentTypes"))
			{
				string text = (string)listMetaData["ContentTypes"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					bool flag = xmlNode.Name == "ContentTypeRef";
					string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "ID");
					string namedStringItem2 = SPGlobal.GetNamedStringItem(xmlNode, "Name");
					if (!flag && namedStringItem2 != null)
					{
						SPContentTypeId spcontentTypeId = new SPContentTypeId(namedStringItem);
						SPContentType spcontentType = new SPContentType(spcontentTypeId);
						spcontentType.List = list;
						spcontentType.Web = web;
						Guid guid = new Guid((string)listMetaData["Id"]);
						bool flag2 = base.ImportObjectManager.IsSystemObject(guid, SPObjectType.List);
						spcontentType.Load(new XmlTextReader(new StringReader(xmlNode.OuterXml))
						{
							DtdProcessing = DtdProcessing.Prohibit
						});
						try
						{
							ContentTypeSerializer.ProcessContentType(spcontentType, xmlNode.OuterXml, base.ImportObjectManager, flag2);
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
			}
		}

		// Token: 0x0600F926 RID: 63782 RVA: 0x0061627C File Offset: 0x0061447C
		private void UpdateListEventReceivers(SPList list, Dictionary<string, object> listMetaData, StreamingContext context, ISurrogateSelector selector)
		{
			if (listMetaData.ContainsKey("EventReceivers"))
			{
				string text = (string)listMetaData["EventReceivers"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				EventReceiverSerializer eventReceiverSerializer = new EventReceiverSerializer();
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					serializationInfo.AddValue("EventReceiver", xmlElement);
					eventReceiverSerializer.SetObjectData(list, serializationInfo, context, selector);
				}
			}
		}

		// Token: 0x0600F927 RID: 63783 RVA: 0x00616374 File Offset: 0x00614574
		private static void UpdateListUserCustomActions(SPList list, Dictionary<string, object> listMetaData, StreamingContext context, ISurrogateSelector selector)
		{
			if (list == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603058U, ULSCat.msoulscat_WSS_Topology, "list", typeof(ArgumentNullException));
			}
			if (listMetaData == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603059U, ULSCat.msoulscat_WSS_Topology, "listMetaData", typeof(ArgumentNullException));
			}
			if (listMetaData.ContainsKey("UserCustomActions"))
			{
				string text = (string)listMetaData["UserCustomActions"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				UserCustomActionSerializer userCustomActionSerializer = new UserCustomActionSerializer();
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					serializationInfo.AddValue("UserCustomAction", xmlElement);
					userCustomActionSerializer.SetObjectData(list, serializationInfo, context, selector);
				}
			}
		}

		// Token: 0x0600F928 RID: 63784 RVA: 0x006164B0 File Offset: 0x006146B0
		private void UpdateListUserResources(SPList list, Dictionary<string, object> listMetaData, StreamingContext context, ISurrogateSelector selector)
		{
			if (listMetaData.ContainsKey("Resources"))
			{
				string text = (string)listMetaData["Resources"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				ResourceSerializer resourceSerializer = new ResourceSerializer();
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					serializationInfo.AddValue("Resource", xmlElement);
					resourceSerializer.SetObjectData(list, serializationInfo, context, selector);
				}
			}
		}

		// Token: 0x0600F929 RID: 63785 RVA: 0x006165A8 File Offset: 0x006147A8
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

		// Token: 0x0600F92A RID: 63786 RVA: 0x00616628 File Offset: 0x00614828
		private void AddToPendingRIFieldUpdateListIfNecessary(SPWeb parentWeb, XmlNode fieldNode, SPList list, Guid listId, SPField existingField)
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(fieldNode, "RelationshipDeleteBehavior");
			SPRelationshipDeleteBehavior sprelationshipDeleteBehavior = SPRelationshipDeleteBehavior.None;
			if (!string.IsNullOrEmpty(namedStringItem))
			{
				sprelationshipDeleteBehavior = (SPRelationshipDeleteBehavior)Enum.Parse(typeof(SPRelationshipDeleteBehavior), namedStringItem);
			}
			if (sprelationshipDeleteBehavior != SPRelationshipDeleteBehavior.None)
			{
				SPFieldLookup spfieldLookup = existingField as SPFieldLookup;
				if (spfieldLookup != null)
				{
					ImportObjectManager.FieldRIUpdate fieldRIUpdate = new ImportObjectManager.FieldRIUpdate(parentWeb, list, spfieldLookup, sprelationshipDeleteBehavior);
					base.ImportObjectManager.AddToPendingRIFields(fieldRIUpdate);
					SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "RelationshipDeleteBehavior", "None");
					return;
				}
				string namedStringItem2 = SPGlobal.GetNamedStringItem(fieldNode, "ID");
				Guid empty = Guid.Empty;
				SPUtility.TryParseGuid(namedStringItem2, out empty);
				ImportObjectManager.FieldRIUpdate fieldRIUpdate2;
				if (list == null)
				{
					fieldRIUpdate2 = new ImportObjectManager.FieldRIUpdate(parentWeb, listId, empty, sprelationshipDeleteBehavior);
				}
				else
				{
					fieldRIUpdate2 = new ImportObjectManager.FieldRIUpdate(parentWeb, list, empty, sprelationshipDeleteBehavior);
				}
				base.ImportObjectManager.AddToPendingRIFields(fieldRIUpdate2);
				SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "RelationshipDeleteBehavior", "None");
			}
		}

		// Token: 0x0600F92B RID: 63787 RVA: 0x00616704 File Offset: 0x00614904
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
			Guid guid2 = ((!string.IsNullOrEmpty(namedStringItem2)) ? new Guid(namedStringItem2) : parentWebId);
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			if ((fieldNode.Attributes["CountRelated"] == null || !(fieldNode.Attributes["CountRelated"].Value == "TRUE")) && base.ImportObjectManager.CheckLookupListExists(guid, guid2, ref empty, ref empty2))
			{
				if (empty != Guid.Empty && empty2 != Guid.Empty)
				{
					ImportObjectManager.ReplaceListIdAndWebIdInFieldDefinition(fieldNode, namedStringItem, empty, empty2);
				}
			}
			else
			{
				string namedStringItem3 = SPGlobal.GetNamedStringItem(fieldNode, "Name");
				ListLookupField listLookupField = new ListLookupField(parentWebId, listId, guid, namedStringItem3, fieldNode);
				base.ImportObjectManager.AddBrokenLookup(listId, namedStringItem3, listLookupField);
				flag = true;
			}
			return !flag;
		}

		// Token: 0x0600F92C RID: 63788 RVA: 0x0061680C File Offset: 0x00614A0C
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
			foreach (object obj in xmlNode)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode2, "Name");
				if (!existingFields.ContainsKey(namedStringItem))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600F92D RID: 63789 RVA: 0x006168CC File Offset: 0x00614ACC
		private void CreateOrUpdateField(SPList list, string fieldName, XmlNode fieldNode)
		{
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName, false);
			string namedStringItem = SPGlobal.GetNamedStringItem(fieldNode, "EnforceUniqueValues");
			bool flag = !string.IsNullOrEmpty(namedStringItem) && SPUtility.StsCompareStrings(namedStringItem, "True");
			if (flag && fieldByInternalName != null && !fieldByInternalName.EnforceUniqueValues)
			{
				base.ImportObjectManager.AddToPendingUniqueFields(fieldByInternalName);
				SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "EnforceUniqueValues", "False");
			}
			this.AddToPendingRIFieldUpdateListIfNecessary(list.ParentWeb, fieldNode, list, list.ID, fieldByInternalName);
			if (fieldByInternalName == null)
			{
				try
				{
					list.Fields.AddFieldAsXmlInternal(fieldNode.OuterXml, false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint);
					return;
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode == -2130575273 || ex.ErrorCode == -2130575270 || ex.ErrorCode == -2130575295)
					{
						base.ImportObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Formula may contain an invalid column. Please check formula in list {0} is correct.", new object[] { list.RootFolder.ServerRelativeUrl }));
						list.ParentWeb.Request.SetVar(list.ParentWeb.Url, "IgnoreInvalidFormula", "TRUE");
						list.Fields.AddFieldAsXmlInternal(fieldNode.OuterXml, false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint);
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
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, string.Format(CultureInfo.InvariantCulture, "Updating field {0}.", new object[] { fieldByInternalName.InternalName }));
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

		// Token: 0x0600F92E RID: 63790 RVA: 0x00616B80 File Offset: 0x00614D80
		private void FixCalculatedFields(SPList list, Dictionary<string, object> existingFields, Dictionary<string, XmlNode> calculatedFields)
		{
			bool flag = calculatedFields.Count > 0;
			int num = 0;
			while (flag && num < 3)
			{
				flag = false;
				num++;
				foreach (KeyValuePair<string, XmlNode> keyValuePair in calculatedFields)
				{
					XmlNode value = keyValuePair.Value;
					string namedStringItem = SPGlobal.GetNamedStringItem(value, "Name");
					if (!existingFields.ContainsKey(namedStringItem))
					{
						if (this.CheckFormulaFieldsExist(value, existingFields))
						{
							this.CreateOrUpdateField(list, namedStringItem, value);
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

		// Token: 0x0600F92F RID: 63791 RVA: 0x00616C24 File Offset: 0x00614E24
		protected override void DeleteObject(DeploymentObject deployObject)
		{
			SPList splist = null;
			base.ImportObjectManager.EnsureParentWebId(deployObject);
			if (deployObject.ParentWebId != Guid.Empty)
			{
				SPWeb parentWeb = this.GetParentWeb(deployObject);
				if (!base.ImportObjectManager.IsSystemObject(deployObject.Id, SPObjectType.List) && base.ImportSettings.RetainObjectIdentity)
				{
					splist = base.ImportObjectManager.GetList(parentWeb, deployObject.Id);
				}
				else
				{
					string text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.Url);
					string text2 = SPUtility.ConvertToServiceRelUrl(text, parentWeb.ServerRelativeUrl);
					SPFolder folder = parentWeb.GetFolder(text2);
					if (folder.Exists)
					{
						Guid containingDocumentLibrary = folder.ContainingDocumentLibrary;
						splist = base.ImportObjectManager.GetList(parentWeb, containingDocumentLibrary);
					}
				}
			}
			if (splist != null)
			{
				if (!splist.AllowDeletion)
				{
					splist.AllowDeletion = true;
					splist.Update();
				}
				splist.Recycle();
				return;
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", new object[]
			{
				SPResource.GetString("ListObject", new object[0]),
				deployObject.Id.ToString()
			}));
		}

		// Token: 0x0600F930 RID: 63792 RVA: 0x00616D54 File Offset: 0x00614F54
		protected SPWeb GetParentWeb(DeploymentObject deployObject)
		{
			SPWeb spweb;
			if (!base.ImportObjectManager.IsSystemObject(deployObject.ParentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
			{
				Guid targetId = base.ImportObjectManager.GetTargetId(deployObject.ParentWebId);
				spweb = base.ImportObjectManager.GetWeb(targetId);
			}
			else
			{
				string targetParentUrl = base.ImportObjectManager.GetTargetParentUrl(deployObject.Id, deployObject.ParentId);
				if (targetParentUrl != null)
				{
					spweb = base.ImportObjectManager.GetParentWeb(targetParentUrl, typeof(SPFolder));
				}
				else
				{
					spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.ParentWebUrl));
				}
			}
			if (spweb == null)
			{
				string @string = SPResource.GetString("WebObject", new object[0]);
				SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", new object[]
				{
					@string,
					deployObject.Url,
					string.Empty
				}));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				if (base.ImportSettings.HaltOnNonfatalError)
				{
					throw ex;
				}
			}
			return spweb;
		}
	}
}
