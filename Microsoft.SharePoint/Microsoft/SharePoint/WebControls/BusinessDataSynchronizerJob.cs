using System;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003566 RID: 13670
	internal class BusinessDataSynchronizerJob : LongRunningOperationJob
	{
		// Token: 0x0601FCE5 RID: 130277 RVA: 0x00B04D44 File Offset: 0x00B02F44
		public BusinessDataSynchronizerJob()
		{
			this.serviceContext = SPServiceContext.Current;
		}

		// Token: 0x0601FCE6 RID: 130278 RVA: 0x00B04D74 File Offset: 0x00B02F74
		public override void DoWork()
		{
			using (new SPServiceContextScope(this.serviceContext))
			{
				SPSite spsite = null;
				SPWeb spweb = null;
				string text = null;
				ILobSystemInstance lobSystemInstance = null;
				IEntity entity = null;
				bool flag = false;
				AuthenticationException ex = null;
				try
				{
					spsite = new SPSite(base.SiteId);
					spweb = spsite.OpenWeb(this.WebId);
					SPList list = spweb.Lists.GetList(this.ListId, true);
					base.JobTitle = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_Title", new object[0]), new object[] { this.ColumnTitle }));
					base.TotalOperationsToBePerformed = list.ItemCount - list.Folders.Count;
					base.WaitMessage = SPResource.GetString("BusinessDataSync_Begin_Synchronizing", new object[0]);
					base.UpdateStatus();
					SPField fieldByInternalName = list.Fields.GetFieldByInternalName(this.ColumnName);
					if (!(fieldByInternalName is SPBusinessDataField))
					{
						throw new BusinessDataListConfigurationException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_NotABusinessColumn", new object[0]), new object[] { (fieldByInternalName != null) ? fieldByInternalName.InternalName : this.ColumnName }));
					}
					SPBusinessDataField spbusinessDataField = (SPBusinessDataField)fieldByInternalName;
					base.OperationsPerformed = 0;
					string[] secondaryFieldsNames = spbusinessDataField.GetSecondaryFieldsNames();
					string[] array = new string[0];
					string property = spbusinessDataField.GetProperty("SecondaryFieldWssNames");
					if (!string.IsNullOrEmpty(property))
					{
						array = BdcClientUtil.SplitStrings(property);
					}
					IMetadataCatalog metadataCatalog = BdcClientUtil.GetMetadataCatalog(spsite);
					entity = metadataCatalog.GetEntity(spbusinessDataField.EntityNamespace, spbusinessDataField.EntityName);
					lobSystemInstance = entity.GetLobSystem().GetLobSystemInstances()[spbusinessDataField.SystemInstanceName];
					if (!BdcClientUtil.CheckSupportedAuthConfiguration(lobSystemInstance))
					{
						ULS.SendTraceTag(299140U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "The security configuration of the LobSystemInstance does not permit updating the external data column values. Use Secure Store credentials for this LobSystemInstance to enable this scenario.");
						throw new BusinessDataListConfigurationException(SPResource.GetString("BusinessData_AuthenticationModeNotSupported", new object[0]));
					}
					IView defaultSpecificFinderView = entity.GetDefaultSpecificFinderView();
					SPQuery spquery = new SPQuery();
					string text2 = null;
					uint num = 2000U;
					bool flag2 = false;
					string text3 = "<FieldRef Name=\"ID\" />";
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.LoadXml(text3);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(text3);
					xmlDocument.DocumentElement.SetAttribute("Name", spbusinessDataField.RelatedField);
					stringBuilder.Append(xmlDocument.DocumentElement.OuterXml);
					xmlDocument.DocumentElement.SetAttribute("Name", spbusinessDataField.InternalName);
					stringBuilder.Append(xmlDocument.DocumentElement.OuterXml);
					foreach (string text4 in array)
					{
						xmlDocument.DocumentElement.SetAttribute("Name", text4);
						stringBuilder.Append(xmlDocument.DocumentElement.OuterXml);
					}
					spquery.RowLimit = num;
					spquery.ViewFields = stringBuilder.ToString();
					spquery.Folder = this.Folder;
					spquery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
					if (this.SyncRecursively)
					{
						spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
					}
					while (!flag2 && !flag)
					{
						if (text2 != null)
						{
							spquery.ListItemCollectionPosition = new SPListItemCollectionPosition(text2);
						}
						else
						{
							spquery.ListItemCollectionPosition = null;
						}
						SPListItemCollection items = list.GetItems(spquery);
						using (new SPServiceContextNoHttpScope(SPServiceContext.GetContext(list.ParentWeb.Site)))
						{
							foreach (object obj in items)
							{
								SPListItem splistItem = (SPListItem)obj;
								if (base.IsStatusUpdateNeeded)
								{
									if (SPUtility.IsCompatibilityLevel15Up)
									{
										base.WaitMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_UpdateProgress_Text_O15", new object[0]), new object[0]);
									}
									else
									{
										base.WaitMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_UpdateProgress_Text", new object[0]), new object[] { base.OperationsPerformed, base.TotalOperationsToBePerformed });
									}
									base.UpdateStatus();
								}
								this.UpdateListItem(splistItem, spbusinessDataField, lobSystemInstance, entity, defaultSpecificFinderView, secondaryFieldsNames, array, out flag, out ex);
								if (flag)
								{
									break;
								}
							}
						}
						if ((long)items.Count < (long)((ulong)num))
						{
							flag2 = true;
						}
						else
						{
							text2 = items.ListItemCollectionPosition.PagingInfo;
						}
					}
				}
				catch (BusinessDataListConfigurationException ex2)
				{
					text = ex2.Message;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(892498485U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while synchronizing business data " + ex3.ToString());
					text = BdcClientUtil.ConstructErrorMessage(ex3, lobSystemInstance, entity, true);
				}
				finally
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					if (flag)
					{
						text = BdcClientUtil.GetAccessDeniedErrorString(ex, true);
					}
					else
					{
						if (text == null)
						{
							stringBuilder2.Append(SPResource.GetString("BusinessDataSync_UpdateSuccess_Text", new object[0]));
						}
						stringBuilder2.Append("<br>");
						stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsUpdated_Text", new object[0]), new object[] { this.successCount }));
						if (this.failureCountObjNotFound > 0)
						{
							stringBuilder2.Append("<br>");
							stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsFailed_ObjNotFoundError", new object[0]), new object[]
							{
								this.failureCountObjNotFound,
								SPEncode.HtmlEncode(lobSystemInstance.Name)
							}));
						}
						if (this.failureCountUnauthorized > 0)
						{
							stringBuilder2.Append("<br>");
							stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsFailed_UnauthorizedError", new object[0]), new object[] { this.failureCountUnauthorized }));
						}
						if (this.failureCountAccessDenied > 0)
						{
							stringBuilder2.Append("<br>");
							stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsFailed_AccessDeniedError", new object[0]), new object[] { this.failureCountAccessDenied }));
						}
						if (this.failureCount > 0)
						{
							stringBuilder2.Append("<br>");
							stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsFailed_GenericError", new object[0]), new object[] { this.failureCount }));
						}
					}
					if (text != null)
					{
						stringBuilder2.Append("<br>");
						stringBuilder2.Append(text);
						if (SPUtility.IsCompatibilityLevel15Up)
						{
							stringBuilder2.Append("<br>");
							stringBuilder2.Append("<br>");
							stringBuilder2.Append(SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid", new object[0]) + ULS.CorrelationGetVisibleID().ToString()));
							stringBuilder2.Append("<br>");
						}
					}
					base.StatusDescription = stringBuilder2.ToString();
					if (spsite != null)
					{
						spsite.Close();
					}
					if (spweb != null)
					{
						spweb.Close();
					}
					base.Dispose();
				}
			}
		}

		// Token: 0x0601FCE7 RID: 130279 RVA: 0x00B05524 File Offset: 0x00B03724
		private void UpdateListItem(SPListItem item, SPBusinessDataField bizDataField, ILobSystemInstance sysinst, IEntity entity, IView view, string[] secondaryBdcFieldNames, string[] secondaryWssFieldNames, out bool isAuthenticationFailure, out AuthenticationException authenticationException)
		{
			bool flag = false;
			string bdcFieldName = bizDataField.BdcFieldName;
			isAuthenticationFailure = false;
			authenticationException = null;
			string text = null;
			try
			{
				try
				{
					text = (string)item[bizDataField.RelatedField];
					if (text == null)
					{
						base.OperationsPerformed++;
						return;
					}
					object[] array = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.DecodeEntityInstanceId(text);
					IEntityInstance entityInstance = entity.FindSpecific(new Identity(array), sysinst);
					object[] identifierValues = entityInstance.GetIdentity().GetIdentifierValues();
					string text2 = text;
					string text3 = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValues);
					if (text2 != text3)
					{
						flag = true;
						item[bizDataField.RelatedField] = text3;
					}
					foreach (IField field in view.Fields)
					{
						string name = field.Name;
						if (name == bdcFieldName)
						{
							text2 = Convert.ToString(item[bizDataField.InternalName], CultureInfo.InvariantCulture);
							text3 = Convert.ToString(BdcClientUtil.IfDateTimeConvertToString(entityInstance.GetFormatted(field)), CultureInfo.InvariantCulture);
							if (text2 != text3)
							{
								flag = true;
								item[bizDataField.InternalName] = text3;
							}
						}
						for (int i = 0; i < secondaryBdcFieldNames.Length; i++)
						{
							if (name == secondaryBdcFieldNames[i])
							{
								text2 = Convert.ToString(item[secondaryWssFieldNames[i]], CultureInfo.InvariantCulture);
								text3 = Convert.ToString(BdcClientUtil.IfDateTimeConvertToString(entityInstance.GetFormatted(field)), CultureInfo.InvariantCulture);
								if (text2 != text3)
								{
									flag = true;
									item[secondaryWssFieldNames[i]] = text3;
								}
							}
						}
					}
				}
				catch (ObjectNotFoundException ex)
				{
					ULS.SendTraceTag(892498529U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Object not found while synchronizing business data item with ID {0}, exception {1}", new object[]
					{
						text,
						ex.ToString()
					}));
					this.failureCountObjNotFound++;
				}
				if (flag)
				{
					item.Update();
					this.successCount++;
				}
			}
			catch (UnauthorizedAccessException ex2)
			{
				ULS.SendTraceTag(1667838327U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Unexpected exception synchronizing business data item with ID {0}, exception {1}", new object[]
				{
					text,
					ex2.ToString()
				}));
				this.failureCountUnauthorized++;
			}
			catch (AuthenticationException ex3)
			{
				ULS.SendTraceTag(1701476152U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Unexpected exception synchronizing business data item with ID {0}, exception {1}", new object[]
				{
					text,
					ex3.ToString()
				}));
				isAuthenticationFailure = true;
				authenticationException = ex3;
			}
			catch (AccessDeniedException ex4)
			{
				ULS.SendTraceTag(1701476153U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Unexpected exception synchronizing business data item with ID {0}, exception {1}", new object[]
				{
					text,
					ex4.ToString()
				}));
				this.failureCountAccessDenied++;
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(964126842U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Unexpected exception synchronizing business data item with ID {0}, exception {1}", new object[]
				{
					text,
					ex5.ToString()
				}));
				this.failureCount++;
			}
			base.OperationsPerformed++;
		}

		// Token: 0x04019F83 RID: 106371
		internal SPWeb Web;

		// Token: 0x04019F84 RID: 106372
		internal Guid WebId = Guid.Empty;

		// Token: 0x04019F85 RID: 106373
		internal Guid ListId = Guid.Empty;

		// Token: 0x04019F86 RID: 106374
		internal SPFolder Folder;

		// Token: 0x04019F87 RID: 106375
		internal bool SyncRecursively = true;

		// Token: 0x04019F88 RID: 106376
		internal string ColumnName;

		// Token: 0x04019F89 RID: 106377
		internal string ColumnTitle;

		// Token: 0x04019F8A RID: 106378
		private int failureCount;

		// Token: 0x04019F8B RID: 106379
		private int failureCountUnauthorized;

		// Token: 0x04019F8C RID: 106380
		private int failureCountObjNotFound;

		// Token: 0x04019F8D RID: 106381
		private int failureCountAccessDenied;

		// Token: 0x04019F8E RID: 106382
		private int successCount;

		// Token: 0x04019F8F RID: 106383
		private SPServiceContext serviceContext;
	}
}
