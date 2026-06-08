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

namespace Microsoft.SharePoint.UserCode;

internal class SPUserCodeWebPartRemoteExecutionHelper
{
	private static WorkerRequestData GetWorkerRequestDataFromContext(HttpContext context)
	{
		WorkerRequestData workerRequestData = null;
		if (context != null)
		{
			List<string> list = new List<string>(context.Request.ServerVariables.AllKeys.Length);
			foreach (string serverVariable in context.Request.ServerVariables)
			{
				switch (serverVariable)
				{
				case "APPL_PHYSICAL_PATH":
				case "PATH_TRANSLATED":
					continue;
				}
				list.Add(serverVariable);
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
			foreach (string item in headers)
			{
				int knownRequestHeaderIndex = HttpWorkerRequest.GetKnownRequestHeaderIndex(item);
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
			foreach (string item2 in headers)
			{
				int knownRequestHeaderIndex2 = HttpWorkerRequest.GetKnownRequestHeaderIndex(item2);
				if (knownRequestHeaderIndex2 < 0)
				{
					array3[num3] = new string[2];
					array3[num3][0] = item2;
					array3[num3][1] = headers[item2];
					num3++;
				}
				else
				{
					array4[knownRequestHeaderIndex2] = headers[item2];
				}
			}
			bool flag = true;
			if (string.Compare(context.Request.HttpMethod, "POST", StringComparison.Ordinal) == 0)
			{
				try
				{
					flag = (SPUtility.ValidateFormDigest() ? true : false);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8914887u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Canary on the page is missing or invalid. {0}", ex.ToString());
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
					ULS.SendTraceTag(8914888u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Setting includeInputStream to false since this is the Signin Page.");
				}
				else
				{
					flag3 = true;
					ULS.SendTraceTag(8914889u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Invalid canary on page with PTC Sandbox WebParts.");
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
				ULS.SendTraceTag(8914890u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Not including inputStream as part of request to PTC Sandbox.");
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
			SPContext current = SPContext.Current;
			if (current != null)
			{
				workerRequestData._haveSPContext = true;
				workerRequestData._spContextListId = current.ListId;
				workerRequestData._spContextItemId = current.ItemId;
				workerRequestData._spContextIsDesignTime = current.IsDesignTime;
			}
			else
			{
				workerRequestData._haveSPContext = false;
			}
		}
		return workerRequestData;
	}

	internal static void ExecuteSerializeWebPartProperties(HttpContext context, SPWeb web, SPWebPartManager manager, SPUserCodeWebPart userCodeWebPart)
	{
		SPSite site = web.Site;
		SPUserCodeWebPartSerializePropertiesContext serializePropertiesContext = new SPUserCodeWebPartSerializePropertiesContext(site.DefaultPageUrl, web.IsAppWeb);
		SetBaseSPUserCodeExecutionContextData(site, userCodeWebPart, serializePropertiesContext);
		serializePropertiesContext.WebPartData = userCodeWebPart.GetWebPartDataForRemoteCall(out var _, out var _);
		serializePropertiesContext.m_webPartManagerData = GetWebPartManagerData(manager);
		serializePropertiesContext._workerRequestData = GetWorkerRequestDataFromContext(context);
		SPUserCodeWebPartSerializePropertiesResponse responseData = null;
		SecurityContext.RunAsProcess(delegate
		{
			object obj = SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeWebPartWrapper), site, serializePropertiesContext);
			if (obj != null)
			{
				responseData = SPUserCodeExecutionManager.Deserialize<SPUserCodeWebPartSerializePropertiesResponse>((byte[])obj);
			}
		});
		if (responseData != null)
		{
			UpdatePropertiesWebPartDataSet updatedPropertiesDataSet = responseData.m_updatedPropertiesDataSet;
			userCodeWebPart.GetSolutionInfoHashInfo(site, out var solutionHash, out var validatorHash, out var validationErrorUrl, out var validationErrorMessage);
			UpdateWebPartProperties(manager, userCodeWebPart, responseData.AssemblyFullName, responseData.TypeFullName, userCodeWebPart.SolutionId, solutionHash, validatorHash, validationErrorUrl, validationErrorMessage, updatedPropertiesDataSet);
		}
	}

	internal static void ExecuteRemoteRenderInDesigner(HttpContext context, SPWeb web, SPUserCodeWebPart userCodeWebPart)
	{
		try
		{
			SPSite site = web.Site;
			SPUserCodeWebPartRenderInDesignerContext requestVariables = new SPUserCodeWebPartRenderInDesignerContext(site.DefaultPageUrl, web.IsAppWeb);
			requestVariables._workerRequestData = GetWorkerRequestDataFromContext(context);
			requestVariables.WebPartData = userCodeWebPart.GetWebPartDataForRemoteCall(out var _, out var _);
			requestVariables.ServerRelativeUrl = web.GetServerRelativeUrlFromUrl(new Uri(site.DefaultPageUrl), includeQueryString: false);
			WebPartZoneBase zone = userCodeWebPart.Parent as WebPartZoneBase;
			requestVariables.WebPartPageData = GetWebPartPageData(userCodeWebPart.Page, null, null, null, zone, userCodeWebPart);
			SetBaseSPUserCodeExecutionContextData(site, userCodeWebPart, requestVariables);
			SPUserCodeWebPartRenderInDesignerResponse responseData = null;
			SecurityContext.RunAsProcess(delegate
			{
				object obj = SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeWebPartWrapper), site, requestVariables);
				if (obj != null)
				{
					responseData = SPUserCodeExecutionManager.Deserialize<SPUserCodeWebPartRenderInDesignerResponse>((byte[])obj);
				}
			});
			if (responseData != null)
			{
				userCodeWebPart.HtmlContent = responseData._htmlContent;
			}
		}
		catch (Exception e)
		{
			userCodeWebPart.HtmlContent = Microsoft.SharePoint.WebPartPages.ErrorWebPart.ConvertExceptionToHtmlContent(null, e, renderForEdit: true);
		}
	}

	internal static SPUserCodeWebPart ImportUserCodeWebPart(SPWeb web, SPWebPartManager manager, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, string webPartXml)
	{
		SPUserCodeWebPart sPUserCodeWebPart = null;
		SPUserCodeWebPartImportContext importContext = new SPUserCodeWebPartImportContext(web.Site.DefaultPageUrl, web.IsAppWeb);
		importContext.m_webPartManagerData = GetWebPartManagerData(manager);
		importContext._webPartXml = webPartXml;
		SetBaseSPUserCodeExecutionContextData(solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, importContext);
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
			sPUserCodeWebPart = new SPUserCodeWebPart();
			UpdateWebPartProperties(manager, sPUserCodeWebPart, importResponse.AssemblyFullName, importResponse.TypeFullName, solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, webPartDataSet);
			sPUserCodeWebPart.SetSubtitle(importResponse.Subtitle);
		}
		return sPUserCodeWebPart;
	}

	private static SPWebPartManagerData GetWebPartManagerData(SPWebPartManager manager)
	{
		SPWebPartManagerData sPWebPartManagerData = null;
		if (manager != null)
		{
			sPWebPartManagerData = new SPWebPartManagerData();
			sPWebPartManagerData.PageUrl = manager.m_initialState.PageUrl.ToString();
			sPWebPartManagerData.ServerRelativeUrl = manager.m_initialState.ServerRelativeUrl;
			sPWebPartManagerData.PageView = (byte)manager.m_initialState.PageView;
			sPWebPartManagerData.InitialUserMode = (byte)manager.m_initialState.InitialUserMode;
			sPWebPartManagerData.ForRender = manager.m_initialState.ForRender;
			sPWebPartManagerData.CanCustomizePages = manager.m_initialState.CanCustomizePages;
			sPWebPartManagerData.CanPersonalizeWebParts = manager.m_initialState.CanPersonalizeWebParts;
			sPWebPartManagerData.CanAddDeleteWebParts = manager.m_initialState.CanAddDeleteWebParts;
			sPWebPartManagerData.InDesignMode = manager.InDesignMode;
		}
		return sPWebPartManagerData;
	}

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
				_ = page.Form.ClientID;
				webPartPageData.FormID = page.Form.ID;
				webPartPageData.FormUniqueID = page.Form.UniqueID;
			}
			if (manager != null)
			{
				_ = manager.ClientID;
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
				SPUserCodeWebPartEditorPart sPUserCodeWebPartEditorPart = userCodeWebPart.SPUserCodeWebPartEditorPart;
				webPartPageData.RenderToolPane = true;
				webPartPageData.EditorPartApplyCalled = userCodeWebPart.EditorPartApplyCalled;
				webPartPageData.EditorPartSyncChangesCalled = userCodeWebPart.EditorPartSyncChangesCalled;
				webPartPageData.ToolPaneID = sPUserCodeWebPartEditorPart.ID;
				if (sPUserCodeWebPartEditorPart.NamingContainer != null)
				{
					_ = sPUserCodeWebPartEditorPart.NamingContainer.ClientID;
					webPartPageData.ToolPaneParentUniqueID = sPUserCodeWebPartEditorPart.NamingContainer.UniqueID;
					webPartPageData.ToolPaneParentID = sPUserCodeWebPartEditorPart.NamingContainer.ID;
				}
			}
		}
		return webPartPageData;
	}

	private static void SetBaseSPUserCodeExecutionContextData(SPSite site, SPUserCodeWebPart userCodeWebPart, SPUserCodeExecutionContext executionContext)
	{
		userCodeWebPart.GetSolutionInfoHashInfo(site, out var solutionHash, out var validatorHash, out var validationErrorUrl, out var validationErrorMessage);
		SetBaseSPUserCodeExecutionContextData(userCodeWebPart.SolutionId, solutionHash, validatorHash, validationErrorUrl, validationErrorMessage, executionContext);
	}

	private static void SetBaseSPUserCodeExecutionContextData(Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, SPUserCodeExecutionContext executionContext)
	{
		executionContext.SolutionId = solutionId;
		executionContext.SolutionHash = solutionHash;
		executionContext.SolutionValidatorsHash = solutionValidatorsHash;
		executionContext.SolutionValidationErrorUrl = solutionValidationErrorUrl;
		executionContext.SolutionValidationErrorMessage = solutionValidationErrorMessage;
	}

	internal static void ExecuteRequestInSandBox(HttpContext context, SPWeb web, SPWebPartManager manager, SPUserCodeWebPart userCodeWebPart)
	{
		try
		{
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7426253u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeWebPartRemoteExecutionHelper.ExecuteRequestInSandBox"))
			{
				SPSite site = web.Site;
				SPUserCodeWebPartHttpRequestContext requestVariables = new SPUserCodeWebPartHttpRequestContext(site.DefaultPageUrl, web.IsAppWeb);
				requestVariables._workerRequestData = GetWorkerRequestDataFromContext(context);
				requestVariables.m_webPartManagerData = GetWebPartManagerData(manager);
				requestVariables.WebPartData = userCodeWebPart.GetWebPartDataForRemoteCall(out var viewState, out var controlState);
				requestVariables._webPartPageData = GetWebPartPageData(userCodeWebPart.Page, viewState, controlState, manager, userCodeWebPart.Zone, userCodeWebPart);
				SetBaseSPUserCodeExecutionContextData(site, userCodeWebPart, requestVariables);
				SPUserCodeWebPartHttpResponse responseData = null;
				SecurityContext.RunAsProcess(delegate
				{
					object obj = SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeWebPartWrapper), site, requestVariables);
					if (obj != null)
					{
						responseData = SPUserCodeExecutionManager.Deserialize<SPUserCodeWebPartHttpResponse>((byte[])obj);
					}
				});
				if (responseData == null)
				{
					return;
				}
				userCodeWebPart.HtmlContent = responseData._htmlContent;
				userCodeWebPart.PersistedViewState = responseData.PageProperties;
				userCodeWebPart.PersistedControlState = responseData.PageStateCache;
				if (requestVariables.WebPartData.IsPageStatic)
				{
					return;
				}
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
					userCodeWebPart.GetSolutionInfoHashInfo(site, out var solutionHash, out var validatorHash, out var validationErrorUrl, out var validationErrorMessage);
					UpdateWebPartProperties(manager, userCodeWebPart, responseData.AssemblyFullName, responseData.TypeFullName, userCodeWebPart.SolutionId, solutionHash, validatorHash, validationErrorUrl, validationErrorMessage, updatedPropertiesDataSet);
					((SPWebPartPersonalization)manager.Personalization).SetWebPartDirty(userCodeWebPart);
				}
				userCodeWebPart.SetSubtitle(responseData.Subtitle);
				userCodeWebPart.EditorPartsSettings = responseData._editorPartsSettings;
				userCodeWebPart.CustomPropertyEditorPartsSettings = responseData._customPropertyGrid;
				if (responseData._partChromeDataSet == null || responseData._partChromeDataSet.WebPartVerbList == null)
				{
					return;
				}
				List<WebPartVerb> list = new List<WebPartVerb>();
				WebPartVerbData[] webPartVerbList = responseData._partChromeDataSet.WebPartVerbList;
				foreach (WebPartVerbData webPartVerbData in webPartVerbList)
				{
					WebPartVerb webPartVerb = null;
					if (!string.IsNullOrEmpty(webPartVerbData.ClientClickHandler))
					{
						webPartVerb = new WebPartVerb(webPartVerbData.ID, webPartVerbData.ClientClickHandler);
					}
					else
					{
						WebPartEventHandler serverClickHandler = SPUserCodeWebPart.PlaceholderEventHandler;
						webPartVerb = new WebPartVerb(webPartVerbData.ID, serverClickHandler);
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
		catch (Exception ex)
		{
			ULS.SendTraceTag(2429700u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "ExecuteRequestInSandBox call failed. {0}", ex.ToString());
			if (userCodeWebPart.Page != null)
			{
				Utility.RegisterBrowserScriptFile(manager, userCodeWebPart.Page);
			}
			userCodeWebPart.HtmlContent = Microsoft.SharePoint.WebPartPages.ErrorWebPart.ConvertExceptionToHtmlContent(manager, ex, renderForEdit: false);
		}
	}

	private static void UpdateWebPartProperties(SPWebPartManager manager, SPUserCodeWebPart webPart, string assemblyFullName, string typeFullName, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, UpdatePropertiesWebPartDataSet webPartDataSet)
	{
		webPart.Properties.Clear();
		Guid typeIDForUserCodeWebPart = SPUserCodeWebPart.GetTypeIDForUserCodeWebPart(assemblyFullName, typeFullName);
		PTCSerializationBinder serializationBinder = new PTCSerializationBinder();
		SPUserCodeWebPartDeserializer sPUserCodeWebPartDeserializer = new SPUserCodeWebPartDeserializer(manager, serializationBinder, null, typeIDForUserCodeWebPart, assemblyFullName, typeFullName, solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, webPartDataSet.PerUserProperties, webPartDataSet.AllUsersProperties, webPartDataSet.WebPartIdProperty, null, webPartDataSet.SafeAgainstScript, null, webPart, BinaryWebPartDeserializerFlag.ValidateDataIsNotVersion1);
		webPart = (SPUserCodeWebPart)sPUserCodeWebPartDeserializer.Deserialize();
	}
}
