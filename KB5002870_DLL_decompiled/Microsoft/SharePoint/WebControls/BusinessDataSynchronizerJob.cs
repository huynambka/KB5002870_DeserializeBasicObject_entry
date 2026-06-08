using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class BusinessDataSynchronizerJob : LongRunningOperationJob
{
	internal SPWeb Web;

	internal Guid WebId = Guid.Empty;

	internal Guid ListId = Guid.Empty;

	internal SPFolder Folder;

	internal bool SyncRecursively = true;

	internal string ColumnName;

	internal string ColumnTitle;

	private int failureCount;

	private int failureCountUnauthorized;

	private int failureCountObjNotFound;

	private int failureCountAccessDenied;

	private int successCount;

	private SPServiceContext serviceContext;

	public BusinessDataSynchronizerJob()
	{
		serviceContext = SPServiceContext.Current;
	}

	public override void DoWork()
	{
		using (new SPServiceContextScope(serviceContext))
		{
			SPSite sPSite = null;
			SPWeb sPWeb = null;
			string text = null;
			ILobSystemInstance val = null;
			IEntity val2 = null;
			bool isAuthenticationFailure = false;
			AuthenticationException authenticationException = null;
			try
			{
				sPSite = new SPSite(base.SiteId);
				sPWeb = sPSite.OpenWeb(WebId);
				SPList list = sPWeb.Lists.GetList(ListId, fetchMetadata: true);
				base.JobTitle = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_Title"), new object[1] { ColumnTitle }));
				base.TotalOperationsToBePerformed = list.ItemCount - list.Folders.Count;
				base.WaitMessage = SPResource.GetString("BusinessDataSync_Begin_Synchronizing");
				UpdateStatus();
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName(ColumnName);
				if (!(fieldByInternalName is SPBusinessDataField))
				{
					throw new BusinessDataListConfigurationException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_NotABusinessColumn"), new object[1] { (fieldByInternalName != null) ? fieldByInternalName.InternalName : ColumnName }));
				}
				SPBusinessDataField sPBusinessDataField = (SPBusinessDataField)fieldByInternalName;
				base.OperationsPerformed = 0;
				string[] secondaryFieldsNames = sPBusinessDataField.GetSecondaryFieldsNames();
				string[] array = new string[0];
				string property = sPBusinessDataField.GetProperty("SecondaryFieldWssNames");
				if (!string.IsNullOrEmpty(property))
				{
					array = BdcClientUtil.SplitStrings(property);
				}
				IMetadataCatalog metadataCatalog = BdcClientUtil.GetMetadataCatalog(sPSite);
				val2 = metadataCatalog.GetEntity(sPBusinessDataField.EntityNamespace, sPBusinessDataField.EntityName);
				val = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)val2).GetLobSystem().GetLobSystemInstances())[sPBusinessDataField.SystemInstanceName];
				if (!BdcClientUtil.CheckSupportedAuthConfiguration(val))
				{
					ULS.SendTraceTag(299140u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "The security configuration of the LobSystemInstance does not permit updating the external data column values. Use Secure Store credentials for this LobSystemInstance to enable this scenario.");
					throw new BusinessDataListConfigurationException(SPResource.GetString("BusinessData_AuthenticationModeNotSupported"));
				}
				IView defaultSpecificFinderView = val2.GetDefaultSpecificFinderView();
				SPQuery sPQuery = new SPQuery();
				string text2 = null;
				uint num = 2000u;
				bool flag = false;
				string text3 = "<FieldRef Name=\"ID\" />";
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(text3);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(text3);
				xmlDocument.DocumentElement.SetAttribute("Name", sPBusinessDataField.RelatedField);
				stringBuilder.Append(xmlDocument.DocumentElement.OuterXml);
				xmlDocument.DocumentElement.SetAttribute("Name", sPBusinessDataField.InternalName);
				stringBuilder.Append(xmlDocument.DocumentElement.OuterXml);
				string[] array2 = array;
				foreach (string value in array2)
				{
					xmlDocument.DocumentElement.SetAttribute("Name", value);
					stringBuilder.Append(xmlDocument.DocumentElement.OuterXml);
				}
				sPQuery.RowLimit = num;
				sPQuery.ViewFields = stringBuilder.ToString();
				sPQuery.Folder = Folder;
				sPQuery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
				if (SyncRecursively)
				{
					sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
				}
				while (!flag && !isAuthenticationFailure)
				{
					if (text2 != null)
					{
						sPQuery.ListItemCollectionPosition = new SPListItemCollectionPosition(text2);
					}
					else
					{
						sPQuery.ListItemCollectionPosition = null;
					}
					SPListItemCollection items = list.GetItems(sPQuery);
					using (new SPServiceContextNoHttpScope(SPServiceContext.GetContext(list.ParentWeb.Site)))
					{
						foreach (SPListItem item in items)
						{
							if (base.IsStatusUpdateNeeded)
							{
								if (SPUtility.IsCompatibilityLevel15Up)
								{
									base.WaitMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_UpdateProgress_Text_O15"));
								}
								else
								{
									base.WaitMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_UpdateProgress_Text"), new object[2] { base.OperationsPerformed, base.TotalOperationsToBePerformed });
								}
								UpdateStatus();
							}
							UpdateListItem(item, sPBusinessDataField, val, val2, defaultSpecificFinderView, secondaryFieldsNames, array, out isAuthenticationFailure, out authenticationException);
							if (isAuthenticationFailure)
							{
								break;
							}
						}
					}
					if (items.Count < num)
					{
						flag = true;
					}
					else
					{
						text2 = items.ListItemCollectionPosition.PagingInfo;
					}
				}
			}
			catch (BusinessDataListConfigurationException ex)
			{
				text = ex.Message;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(892498485u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while synchronizing business data " + ex2.ToString());
				text = BdcClientUtil.ConstructErrorMessage(ex2, val, val2, execution: true);
			}
			finally
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				if (isAuthenticationFailure)
				{
					text = BdcClientUtil.GetAccessDeniedErrorString(authenticationException, displayCredentialsLink: true);
				}
				else
				{
					if (text == null)
					{
						stringBuilder2.Append(SPResource.GetString("BusinessDataSync_UpdateSuccess_Text"));
					}
					stringBuilder2.Append("<br>");
					stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsUpdated_Text"), new object[1] { successCount }));
					if (failureCountObjNotFound > 0)
					{
						stringBuilder2.Append("<br>");
						stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsFailed_ObjNotFoundError"), new object[2]
						{
							failureCountObjNotFound,
							SPEncode.HtmlEncode(((IMetadataStruct)val).Name)
						}));
					}
					if (failureCountUnauthorized > 0)
					{
						stringBuilder2.Append("<br>");
						stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsFailed_UnauthorizedError"), new object[1] { failureCountUnauthorized }));
					}
					if (failureCountAccessDenied > 0)
					{
						stringBuilder2.Append("<br>");
						stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsFailed_AccessDeniedError"), new object[1] { failureCountAccessDenied }));
					}
					if (failureCount > 0)
					{
						stringBuilder2.Append("<br>");
						stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_ItemsFailed_GenericError"), new object[1] { failureCount }));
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
						stringBuilder2.Append(SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid") + ULS.CorrelationGetVisibleID().ToString()));
						stringBuilder2.Append("<br>");
					}
				}
				base.StatusDescription = stringBuilder2.ToString();
				sPSite?.Close();
				sPWeb?.Close();
				Dispose();
			}
		}
	}

	private void UpdateListItem(SPListItem item, SPBusinessDataField bizDataField, ILobSystemInstance sysinst, IEntity entity, IView view, string[] secondaryBdcFieldNames, string[] secondaryWssFieldNames, out bool isAuthenticationFailure, out AuthenticationException authenticationException)
	{
		//IL_0189: Expected O, but got Unknown
		//IL_0242: Expected O, but got Unknown
		//IL_028d: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		bool flag = false;
		string text = null;
		string text2 = null;
		string bdcFieldName = bizDataField.BdcFieldName;
		isAuthenticationFailure = false;
		authenticationException = null;
		string text3 = null;
		try
		{
			try
			{
				text3 = (string)item[bizDataField.RelatedField];
				if (text3 == null)
				{
					base.OperationsPerformed++;
					return;
				}
				object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(text3);
				IEntityInstance val = entity.FindSpecific(new Identity(array), sysinst);
				object[] identifierValues = val.GetIdentity().GetIdentifierValues();
				text = text3;
				text2 = EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValues);
				if (text != text2)
				{
					flag = true;
					item[bizDataField.RelatedField] = text2;
				}
				foreach (IField item2 in (IEnumerable<IField>)view.Fields)
				{
					string name = item2.Name;
					if (name == bdcFieldName)
					{
						text = Convert.ToString(item[bizDataField.InternalName], CultureInfo.InvariantCulture);
						text2 = Convert.ToString(BdcClientUtil.IfDateTimeConvertToString(val.GetFormatted(item2)), CultureInfo.InvariantCulture);
						if (text != text2)
						{
							flag = true;
							item[bizDataField.InternalName] = text2;
						}
					}
					for (int i = 0; i < secondaryBdcFieldNames.Length; i++)
					{
						if (name == secondaryBdcFieldNames[i])
						{
							text = Convert.ToString(item[secondaryWssFieldNames[i]], CultureInfo.InvariantCulture);
							text2 = Convert.ToString(BdcClientUtil.IfDateTimeConvertToString(val.GetFormatted(item2)), CultureInfo.InvariantCulture);
							if (text != text2)
							{
								flag = true;
								item[secondaryWssFieldNames[i]] = text2;
							}
						}
					}
				}
			}
			catch (ObjectNotFoundException ex)
			{
				ObjectNotFoundException ex2 = ex;
				ULS.SendTraceTag(892498529u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Object not found while synchronizing business data item with ID {0}, exception {1}", new object[2]
				{
					text3,
					((object)ex2).ToString()
				}));
				failureCountObjNotFound++;
			}
			if (flag)
			{
				item.Update();
				successCount++;
			}
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(1667838327u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Unexpected exception synchronizing business data item with ID {0}, exception {1}", new object[2]
			{
				text3,
				ex3.ToString()
			}));
			failureCountUnauthorized++;
		}
		catch (AuthenticationException ex4)
		{
			AuthenticationException ex5 = ex4;
			ULS.SendTraceTag(1701476152u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Unexpected exception synchronizing business data item with ID {0}, exception {1}", new object[2]
			{
				text3,
				((object)ex5).ToString()
			}));
			isAuthenticationFailure = true;
			authenticationException = ex5;
		}
		catch (AccessDeniedException ex6)
		{
			AccessDeniedException ex7 = ex6;
			ULS.SendTraceTag(1701476153u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Unexpected exception synchronizing business data item with ID {0}, exception {1}", new object[2]
			{
				text3,
				((object)ex7).ToString()
			}));
			failureCountAccessDenied++;
		}
		catch (Exception ex8)
		{
			ULS.SendTraceTag(964126842u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Unexpected exception synchronizing business data item with ID {0}, exception {1}", new object[2]
			{
				text3,
				ex8.ToString()
			}));
			failureCount++;
		}
		base.OperationsPerformed++;
	}
}
