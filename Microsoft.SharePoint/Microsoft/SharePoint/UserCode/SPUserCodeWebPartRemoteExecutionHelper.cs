using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F5F RID: 8031
	internal class SPUserCodeWebPartRemoteExecutionHelper
	{
		// Token: 0x06013DB3 RID: 81331 RVA: 0x007B1590 File Offset: 0x007AF790
		private static WorkerRequestData GetWorkerRequestDataFromContext(HttpContext context)
		{
			WorkerRequestData workerRequestData = null;
			if (context != null)
			{
				List<string> list = new List<string>(context.Request.ServerVariables.AllKeys.Length);
				foreach (object obj in context.Request.ServerVariables)
				{
					string text = (string)obj;
					string text2;
					if ((text2 = text) == null || (!(text2 == "APPL_PHYSICAL_PATH") && !(text2 == "PATH_TRANSLATED")))
					{
						list.Add(text);
					}
				}
				string[] array = list.ToArray();
				string[] array2 = new string[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = context.Request.ServerVariables[array[i]];
				}
				NameValueCollection headers = context.Request.Headers;
				int num = -1;
				int num2 = 0;
				foreach (object obj2 in headers)
				{
					string text3 = (string)obj2;
					int knownRequestHeaderIndex = HttpWorkerRequest.GetKnownRequestHeaderIndex(text3);
					if (knownRequestHeaderIndex > num)
					{
						num = knownRequestHeaderIndex;
					}
					else
					{
						num2++;
					}
				}
				string[][] array3 = new string[num2][];
				string[] array4 = new string[num + 1];
				int num3 = 0;
				foreach (object obj3 in headers)
				{
					string text4 = (string)obj3;
					int knownRequestHeaderIndex2 = HttpWorkerRequest.GetKnownRequestHeaderIndex(text4);
					if (knownRequestHeaderIndex2 < 0)
					{
						array3[num3] = new string[2];
						array3[num3][0] = text4;
						array3[num3][1] = headers[text4];
						num3++;
					}
					else
					{
						array4[knownRequestHeaderIndex2] = headers[text4];
					}
				}
				bool flag = true;
				if (string.Compare(context.Request.HttpMethod, "POST", StringComparison.Ordinal) == 0)
				{
					try
					{
						flag = SPUtility.ValidateFormDigest();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(8914887U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Canary on the page is missing or invalid. {0}", new object[] { ex.ToString() });
						flag = false;
					}
				}
				bool flag2 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PTCCanaryCheck);
				bool flag3 = true;
				if (flag2 && !flag)
				{
					bool flag4 = false;
					string value = SPRequestParameterUtility.GetValue<string>(context.Request, "wa");
					if (!string.IsNullOrEmpty(value) && string.Compare(value, "wsignin1.0", StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag4 = true;
					}
					if (flag4)
					{
						flag3 = false;
						ULS.SendTraceTag(8914888U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Setting includeInputStream to false since this is the Signin Page.");
					}
					else
					{
						flag3 = true;
						ULS.SendTraceTag(8914889U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Invalid canary on page with PTC Sandbox WebParts.");
					}
				}
				byte[] array5 = null;
				if (flag3)
				{
					Stream inputStream = context.Request.InputStream;
					if (inputStream != null)
					{
						long position = inputStream.Position;
						inputStream.Seek(0L, SeekOrigin.Begin);
						array5 = new byte[inputStream.Length];
						inputStream.Read(array5, 0, array5.Length);
						inputStream.Seek(position, SeekOrigin.Begin);
					}
				}
				else
				{
					ULS.SendTraceTag(8914890U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Not including inputStream as part of request to PTC Sandbox.");
				}
				workerRequestData = new WorkerRequestData();
				workerRequestData._serverVariableKeys = array;
				workerRequestData._serverVariableValues = array2;
				workerRequestData._unknownHeaders = array3;
				workerRequestData._knownHeaders = array4;
				workerRequestData._inputStream = array5;
				workerRequestData._filePath = context.Request.FilePath;
				workerRequestData._rawUrl = context.Request.RawUrl;
				workerRequestData._pathInfo = context.Request.PathInfo;
				SPContext spcontext = SPContext.Current;
				if (spcontext != null)
				{
					workerRequestData._haveSPContext = true;
					workerRequestData._spContextListId = spcontext.ListId;
					workerRequestData._spContextItemId = spcontext.ItemId;
					workerRequestData._spContextIsDesignTime = spcontext.IsDesignTime;
				}
				else
				{
					workerRequestData._haveSPContext = false;
				}
			}
			return workerRequestData;
		}

		// Token: 0x06013DB4 RID: 81332 RVA: 0x007B19E0 File Offset: 0x007AFBE0
		internal static void ExecuteSerializeWebPartProperties(HttpContext context, SPWeb web, SPWebPartManager manager, SPUserCodeWebPart userCodeWebPart)
		{
			SPSite site = web.Site;
			SPUserCodeWebPartSerializePropertiesContext serializePropertiesContext = new SPUserCodeWebPartSerializePropertiesContext(site.DefaultPageUrl, web.IsAppWeb);
			SPUserCodeWebPartRemoteExecutionHelper.SetBaseSPUserCodeExecutionContextData(site, userCodeWebPart, serializePropertiesContext);
			object obj;
			object obj2;
			serializePropertiesContext.WebPartData = userCodeWebPart.GetWebPartDataForRemoteCall(out obj, out obj2);
			serializePropertiesContext.m_webPartManagerData = SPUserCodeWebPartRemoteExecutionHelper.GetWebPartManagerData(manager);
			serializePropertiesContext._workerRequestData = SPUserCodeWebPartRemoteExecutionHelper.GetWorkerRequestDataFromContext(context);
			SPUserCodeWebPartSerializePropertiesResponse responseData = null;
			SecurityContext.RunAsProcess(delegate
			{
				object obj3 = SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeWebPartWrapper), site, serializePropertiesContext);
				if (obj3 != null)
				{
					responseData = SPUserCodeExecutionManager.Deserialize<SPUserCodeWebPartSerializePropertiesResponse>((byte[])obj3);
				}
			});
			if (responseData != null)
			{
				UpdatePropertiesWebPartDataSet updatedPropertiesDataSet = responseData.m_updatedPropertiesDataSet;
				string text;
				string text2;
				string text3;
				string text4;
				userCodeWebPart.GetSolutionInfoHashInfo(site, out text, out text2, out text3, out text4);
				SPUserCodeWebPartRemoteExecutionHelper.UpdateWebPartProperties(manager, userCodeWebPart, responseData.AssemblyFullName, responseData.TypeFullName, userCodeWebPart.SolutionId, text, text2, text3, text4, updatedPropertiesDataSet);
			}
		}

		// Token: 0x06013DB5 RID: 81333 RVA: 0x007B1B2C File Offset: 0x007AFD2C
		internal static void ExecuteRemoteRenderInDesigner(HttpContext context, SPWeb web, SPUserCodeWebPart userCodeWebPart)
		{
			try
			{
				SPSite site = web.Site;
				SPUserCodeWebPartRenderInDesignerContext requestVariables = new SPUserCodeWebPartRenderInDesignerContext(site.DefaultPageUrl, web.IsAppWeb);
				requestVariables._workerRequestData = SPUserCodeWebPartRemoteExecutionHelper.GetWorkerRequestDataFromContext(context);
				object obj;
				object obj2;
				requestVariables.WebPartData = userCodeWebPart.GetWebPartDataForRemoteCall(out obj, out obj2);
				requestVariables.ServerRelativeUrl = web.GetServerRelativeUrlFromUrl(new Uri(site.DefaultPageUrl), false);
				WebPartZoneBase webPartZoneBase = userCodeWebPart.Parent as WebPartZoneBase;
				requestVariables.WebPartPageData = SPUserCodeWebPartRemoteExecutionHelper.GetWebPartPageData(userCodeWebPart.Page, null, null, null, webPartZoneBase, userCodeWebPart);
				SPUserCodeWebPartRemoteExecutionHelper.SetBaseSPUserCodeExecutionContextData(site, userCodeWebPart, requestVariables);
				SPUserCodeWebPartRenderInDesignerResponse responseData = null;
				SecurityContext.RunAsProcess(delegate
				{
					object obj3 = SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeWebPartWrapper), site, requestVariables);
					if (obj3 != null)
					{
						responseData = SPUserCodeExecutionManager.Deserialize<SPUserCodeWebPartRenderInDesignerResponse>((byte[])obj3);
					}
				});
				if (responseData != null)
				{
					userCodeWebPart.HtmlContent = responseData._htmlContent;
				}
			}
			catch (Exception ex)
			{
				userCodeWebPart.HtmlContent = Microsoft.SharePoint.WebPartPages.ErrorWebPart.ConvertExceptionToHtmlContent(null, ex, true);
			}
		}

		// Token: 0x06013DB6 RID: 81334 RVA: 0x007B1C90 File Offset: 0x007AFE90
		internal static SPUserCodeWebPart ImportUserCodeWebPart(SPWeb web, SPWebPartManager manager, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, string webPartXml)
		{
			SPUserCodeWebPart spuserCodeWebPart = null;
			SPUserCodeWebPartImportContext importContext = new SPUserCodeWebPartImportContext(web.Site.DefaultPageUrl, web.IsAppWeb);
			importContext.m_webPartManagerData = SPUserCodeWebPartRemoteExecutionHelper.GetWebPartManagerData(manager);
			importContext._webPartXml = webPartXml;
			SPUserCodeWebPartRemoteExecutionHelper.SetBaseSPUserCodeExecutionContextData(solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, importContext);
			SPUserCodeWebPartImportResponse importResponse = null;
			SecurityContext.RunAsProcess(delegate
			{
				object obj = SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeWebPartWrapper), web.Site, importContext);
				if (obj != null)
				{
					importResponse = SPUserCodeExecutionManager.Deserialize<SPUserCodeWebPartImportResponse>((byte[])obj);
				}
			});
			if (importResponse != null)
			{
				UpdatePropertiesWebPartDataSet webPartDataSet = importResponse._webPartDataSet;
				spuserCodeWebPart = new SPUserCodeWebPart();
				SPUserCodeWebPartRemoteExecutionHelper.UpdateWebPartProperties(manager, spuserCodeWebPart, importResponse.AssemblyFullName, importResponse.TypeFullName, solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, webPartDataSet);
				spuserCodeWebPart.SetSubtitle(importResponse.Subtitle);
			}
			return spuserCodeWebPart;
		}

		// Token: 0x06013DB7 RID: 81335 RVA: 0x007B1D70 File Offset: 0x007AFF70
		private static SPWebPartManagerData GetWebPartManagerData(SPWebPartManager manager)
		{
			SPWebPartManagerData spwebPartManagerData = null;
			if (manager != null)
			{
				spwebPartManagerData = new SPWebPartManagerData();
				spwebPartManagerData.PageUrl = manager.m_initialState.PageUrl.ToString();
				spwebPartManagerData.ServerRelativeUrl = manager.m_initialState.ServerRelativeUrl;
				spwebPartManagerData.PageView = (byte)manager.m_initialState.PageView;
				spwebPartManagerData.InitialUserMode = (byte)manager.m_initialState.InitialUserMode;
				spwebPartManagerData.ForRender = manager.m_initialState.ForRender;
				spwebPartManagerData.CanCustomizePages = manager.m_initialState.CanCustomizePages;
				spwebPartManagerData.CanPersonalizeWebParts = manager.m_initialState.CanPersonalizeWebParts;
				spwebPartManagerData.CanAddDeleteWebParts = manager.m_initialState.CanAddDeleteWebParts;
				spwebPartManagerData.InDesignMode = manager.InDesignMode;
			}
			return spwebPartManagerData;
		}

		// Token: 0x06013DB8 RID: 81336 RVA: 0x007B1E28 File Offset: 0x007B0028
		private static WebPartPageData GetWebPartPageData(Page page, object viewState, object controlState, SPWebPartManager manager, WebPartZoneBase zone, SPUserCodeWebPart userCodeWebPart)
		{
			WebPartPageData webPartPageData = null;
			if (page != null)
			{
				webPartPageData = new WebPartPageData();
				webPartPageData.EnablePageProperties = page.EnableViewState;
				webPartPageData.PageIDSeparator = page.IdSeparator;
				webPartPageData.PageProperties = viewState;
				webPartPageData.PageStateCache = controlState;
				if (page.Form != null)
				{
					string clientID = page.Form.ClientID;
					webPartPageData.FormID = page.Form.ID;
					webPartPageData.FormUniqueID = page.Form.UniqueID;
				}
				if (manager != null)
				{
					string clientID2 = manager.ClientID;
					webPartPageData.SPWebPartManagerID = manager.ID;
					webPartPageData.SPWebPartManagerUniqueID = manager.UniqueID;
				}
				WebPartZoneBase zone2 = userCodeWebPart.Zone;
				if (zone != null)
				{
					webPartPageData.ZoneId = zone.ID;
					webPartPageData.ZoneHeaderText = zone.HeaderText;
					webPartPageData.ZoneAllowLayoutChange = zone.AllowLayoutChange;
					webPartPageData.ZonePartChromeType = (byte)zone.PartChromeType;
					webPartPageData.ZoneLayoutOrientation = (byte)zone.LayoutOrientation;
					if (zone2 is Microsoft.SharePoint.WebPartPages.WebPartZone)
					{
						Microsoft.SharePoint.WebPartPages.WebPartZone webPartZone = zone as Microsoft.SharePoint.WebPartPages.WebPartZone;
						webPartPageData.ZoneAllowPersonalization = webPartZone.AllowPersonalization;
						webPartPageData.ZoneAllowCustomization = webPartZone.AllowCustomization;
						webPartPageData.ZoneContainerWidth = webPartZone.ContainerWidth;
					}
				}
				if (manager != null && userCodeWebPart != null && manager.toolPane != null && userCodeWebPart.SPUserCodeWebPartEditorPart != null)
				{
					SPUserCodeWebPartEditorPart spuserCodeWebPartEditorPart = userCodeWebPart.SPUserCodeWebPartEditorPart;
					webPartPageData.RenderToolPane = true;
					webPartPageData.EditorPartApplyCalled = userCodeWebPart.EditorPartApplyCalled;
					webPartPageData.EditorPartSyncChangesCalled = userCodeWebPart.EditorPartSyncChangesCalled;
					webPartPageData.ToolPaneID = spuserCodeWebPartEditorPart.ID;
					if (spuserCodeWebPartEditorPart.NamingContainer != null)
					{
						string clientID3 = spuserCodeWebPartEditorPart.NamingContainer.ClientID;
						webPartPageData.ToolPaneParentUniqueID = spuserCodeWebPartEditorPart.NamingContainer.UniqueID;
						webPartPageData.ToolPaneParentID = spuserCodeWebPartEditorPart.NamingContainer.ID;
					}
				}
			}
			return webPartPageData;
		}

		// Token: 0x06013DB9 RID: 81337 RVA: 0x007B1FCC File Offset: 0x007B01CC
		private static void SetBaseSPUserCodeExecutionContextData(SPSite site, SPUserCodeWebPart userCodeWebPart, SPUserCodeExecutionContext executionContext)
		{
			string text;
			string text2;
			string text3;
			string text4;
			userCodeWebPart.GetSolutionInfoHashInfo(site, out text, out text2, out text3, out text4);
			SPUserCodeWebPartRemoteExecutionHelper.SetBaseSPUserCodeExecutionContextData(userCodeWebPart.SolutionId, text, text2, text3, text4, executionContext);
		}

		// Token: 0x06013DBA RID: 81338 RVA: 0x007B1FF8 File Offset: 0x007B01F8
		private static void SetBaseSPUserCodeExecutionContextData(Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, SPUserCodeExecutionContext executionContext)
		{
			executionContext.SolutionId = solutionId;
			executionContext.SolutionHash = solutionHash;
			executionContext.SolutionValidatorsHash = solutionValidatorsHash;
			executionContext.SolutionValidationErrorUrl = solutionValidationErrorUrl;
			executionContext.SolutionValidationErrorMessage = solutionValidationErrorMessage;
		}

		// Token: 0x06013DBB RID: 81339 RVA: 0x007B2070 File Offset: 0x007B0270
		internal static void ExecuteRequestInSandBox(HttpContext context, SPWeb web, SPWebPartManager manager, SPUserCodeWebPart userCodeWebPart)
		{
			try
			{
				using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7426253U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeWebPartRemoteExecutionHelper.ExecuteRequestInSandBox"))
				{
					SPSite site = web.Site;
					SPUserCodeWebPartHttpRequestContext requestVariables = new SPUserCodeWebPartHttpRequestContext(site.DefaultPageUrl, web.IsAppWeb);
					requestVariables._workerRequestData = SPUserCodeWebPartRemoteExecutionHelper.GetWorkerRequestDataFromContext(context);
					requestVariables.m_webPartManagerData = SPUserCodeWebPartRemoteExecutionHelper.GetWebPartManagerData(manager);
					object obj;
					object obj2;
					requestVariables.WebPartData = userCodeWebPart.GetWebPartDataForRemoteCall(out obj, out obj2);
					requestVariables._webPartPageData = SPUserCodeWebPartRemoteExecutionHelper.GetWebPartPageData(userCodeWebPart.Page, obj, obj2, manager, userCodeWebPart.Zone, userCodeWebPart);
					SPUserCodeWebPartRemoteExecutionHelper.SetBaseSPUserCodeExecutionContextData(site, userCodeWebPart, requestVariables);
					SPUserCodeWebPartHttpResponse responseData = null;
					SecurityContext.RunAsProcess(delegate
					{
						object obj3 = SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeWebPartWrapper), site, requestVariables);
						if (obj3 != null)
						{
							responseData = SPUserCodeExecutionManager.Deserialize<SPUserCodeWebPartHttpResponse>((byte[])obj3);
						}
					});
					if (responseData != null)
					{
						userCodeWebPart.HtmlContent = responseData._htmlContent;
						userCodeWebPart.PersistedViewState = responseData.PageProperties;
						userCodeWebPart.PersistedControlState = responseData.PageStateCache;
						if (!requestVariables.WebPartData.IsPageStatic)
						{
							if (!string.IsNullOrEmpty(responseData.AssemblyFullName) && !string.IsNullOrEmpty(responseData.TypeFullName) && (string.Compare(userCodeWebPart.AssemblyFullName, responseData.AssemblyFullName, StringComparison.Ordinal) != 0 || string.Compare(userCodeWebPart.TypeFullName, responseData.TypeFullName, StringComparison.Ordinal) != 0))
							{
								userCodeWebPart.UpdateWebPartTypeInfo(responseData.AssemblyFullName, responseData.TypeFullName);
								if (manager != null && manager.Web != null)
								{
									WebPartTypeInfo webPartTypeInfo = WebPartTypeInfo.GetWebPartTypeInfo(userCodeWebPart);
									Guid storageKey = manager.GetStorageKey(userCodeWebPart);
									manager.Web.Request.UpdateWebPartTypeId(manager.Web.Url, storageKey.ToString().ToUpper(CultureInfo.InvariantCulture), webPartTypeInfo.TpWebPartTypeId, webPartTypeInfo.TpAssembly, webPartTypeInfo.TpClass, webPartTypeInfo.TpSolutionId, webPartTypeInfo.TpSolutionWebId);
								}
							}
							if (responseData._updatedPropertiesDataSet != null && manager != null)
							{
								UpdatePropertiesWebPartDataSet updatedPropertiesDataSet = responseData._updatedPropertiesDataSet;
								string text;
								string text2;
								string text3;
								string text4;
								userCodeWebPart.GetSolutionInfoHashInfo(site, out text, out text2, out text3, out text4);
								SPUserCodeWebPartRemoteExecutionHelper.UpdateWebPartProperties(manager, userCodeWebPart, responseData.AssemblyFullName, responseData.TypeFullName, userCodeWebPart.SolutionId, text, text2, text3, text4, updatedPropertiesDataSet);
								((SPWebPartPersonalization)manager.Personalization).SetWebPartDirty(userCodeWebPart);
							}
							userCodeWebPart.SetSubtitle(responseData.Subtitle);
							userCodeWebPart.EditorPartsSettings = responseData._editorPartsSettings;
							userCodeWebPart.CustomPropertyEditorPartsSettings = responseData._customPropertyGrid;
							if (responseData._partChromeDataSet != null && responseData._partChromeDataSet.WebPartVerbList != null)
							{
								List<WebPartVerb> list = new List<WebPartVerb>();
								foreach (WebPartVerbData webPartVerbData in responseData._partChromeDataSet.WebPartVerbList)
								{
									WebPartVerb webPartVerb;
									if (!string.IsNullOrEmpty(webPartVerbData.ClientClickHandler))
									{
										webPartVerb = new WebPartVerb(webPartVerbData.ID, webPartVerbData.ClientClickHandler);
									}
									else
									{
										WebPartEventHandler webPartEventHandler = new WebPartEventHandler(SPUserCodeWebPart.PlaceholderEventHandler);
										webPartVerb = new WebPartVerb(webPartVerbData.ID, webPartEventHandler);
									}
									webPartVerb.Text = webPartVerbData.Text;
									webPartVerb.Description = webPartVerbData.Description;
									webPartVerb.Enabled = webPartVerbData.Enabled;
									webPartVerb.Checked = webPartVerbData.Checked;
									webPartVerb.ImageUrl = webPartVerbData.ImageUrl;
									list.Add(webPartVerb);
								}
								userCodeWebPart.CustomVerbCollection = new WebPartVerbCollection(list);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2429700U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "ExecuteRequestInSandBox call failed. {0}", new object[] { ex.ToString() });
				if (userCodeWebPart.Page != null)
				{
					Utility.RegisterBrowserScriptFile(manager, userCodeWebPart.Page);
				}
				userCodeWebPart.HtmlContent = Microsoft.SharePoint.WebPartPages.ErrorWebPart.ConvertExceptionToHtmlContent(manager, ex, false);
			}
		}

		// Token: 0x06013DBC RID: 81340 RVA: 0x007B24DC File Offset: 0x007B06DC
		private static void UpdateWebPartProperties(SPWebPartManager manager, SPUserCodeWebPart webPart, string assemblyFullName, string typeFullName, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, UpdatePropertiesWebPartDataSet webPartDataSet)
		{
			webPart.Properties.Clear();
			Guid typeIDForUserCodeWebPart = SPUserCodeWebPart.GetTypeIDForUserCodeWebPart(assemblyFullName, typeFullName);
			PTCSerializationBinder ptcserializationBinder = new PTCSerializationBinder();
			SPUserCodeWebPartDeserializer spuserCodeWebPartDeserializer = new SPUserCodeWebPartDeserializer(manager, ptcserializationBinder, null, typeIDForUserCodeWebPart, assemblyFullName, typeFullName, solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, webPartDataSet.PerUserProperties, webPartDataSet.AllUsersProperties, webPartDataSet.WebPartIdProperty, null, new bool?(webPartDataSet.SafeAgainstScript), null, webPart, BinaryWebPartDeserializerFlag.ValidateDataIsNotVersion1);
			webPart = (SPUserCodeWebPart)spuserCodeWebPartDeserializer.Deserialize();
		}
	}
}
