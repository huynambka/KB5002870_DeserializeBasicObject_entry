using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PostbackPage : Page, IHttpHandler, IRequiresCultureInfo
{
	internal const string CanaryQueryString = "canary";

	internal const int MaxEventLogs = 50;

	private UserMessages.ShowDialogServerMessage _showDialogServerMessage;

	private Document _document;

	private HtmlForm _htmlFormControl;

	bool IHttpHandler.IsReusable => false;

	public bool RequiresCultureInfo
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	private static void UpdateDocumentProperties(Document document, EventLogStart eventLogStart)
	{
		document.HostInformation.XmlLocation = eventLogStart.XmlLocation;
		document.HostInformation.XsnLocation = eventLogStart.XsnLocation;
		document.HostInformation.SaveLocation = eventLogStart.SaveLocation;
		if (document.SaveLocation == null)
		{
			document.SaveLocation = eventLogStart.SaveLocation;
		}
		document.HostInformation.FormID = eventLogStart.FormID;
		if (document.AfterFormIDLoadedCallback != null)
		{
			document.AfterFormIDLoadedCallback(eventLogStart.FormID);
		}
	}

	public override void ProcessRequest(HttpContext context)
	{
		if (!HandleCanaryUpdate(context))
		{
			HandleRegularPostback(context);
		}
	}

	private void HandleRegularPostback(HttpContext context)
	{
		if (context == null || context.Request == null || context.Response == null)
		{
			throw new ArgumentNullException("context");
		}
		ULS.SendWatsonOnExceptionTag(1831875175u, ULSCat.msoulscat_formservices_runtime, "Unhandled exception processing request for PostbackPage", fRethrowException: true, delegate
		{
			try
			{
				FormServer.InitializeStaticObjects(initalizeUls: true);
				ULS.SendTraceTag(1831875176u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Request: Posting back to the Postback Page (XmlHttp).");
				if (FormsService.HasTimeBombDetonated)
				{
					ErrorPageRenderer.RenderForInfoPathResource(Context, FormsService.TimeBombDetonationMessage);
				}
				else
				{
					BaseProcessRequest(context);
				}
			}
			catch (InsufficientMemoryException ex)
			{
				ULS.ShipAssertTag(1831875177u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected InsufficientMemory during postback: {0}", ex.Message);
				Monitoring.LogExceptionTag(1831875178u, MonitoringEvent.IpfsExceptionAsWarning, (_document != null) ? _document.Solution : null, ex);
				Send599(context, abort: true);
			}
			catch (OutOfMemoryException ex2)
			{
				try
				{
					Monitoring.LogExceptionTag(1831875179u, MonitoringEvent.IpfsExceptionAsWarning, (_document != null) ? _document.Solution : null, ex2);
					ULS.ShipAssertTag(1831875180u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected out of memory during postback: {0}. StackTrace: {1}", ex2.Message, ex2.StackTrace);
					Send599(context, abort: false);
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCLRESCALATIONCOUNT);
				}
				catch
				{
				}
				Environment.FailFast(DocumentReliability.OutOfMemoryEscalationErrorMessage);
			}
			catch (ThreadAbortException ex3)
			{
				ULS.ShipAssertTag(1831875181u, ULSCat.msoulscat_formservices_runtime, false, "Thread was aborted while processing postback: {0}", ex3.Message);
				Monitoring.LogExceptionTag(1831875182u, MonitoringEvent.IpfsExceptionAsWarning, (_document != null) ? _document.Solution : null, ex3);
				Send599(context, abort: true);
			}
		}, null, null);
	}

	private bool ProcessIndividual(HttpContext context, string eventLogText, bool firstEventLog)
	{
		Solution solution = null;
		Document document = null;
		SPSite val = null;
		Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog eventLog = new Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog();
		EventLogStart eventLogStart = null;
		GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value: false);
		using (RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope("PostbackPage", "ProcessIndividual"))
		{
			try
			{
				val = SiteAndWebCache.Fetch().EnsureRequestSite();
				if (string.IsNullOrEmpty(eventLogText))
				{
					return true;
				}
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKTYPEXMLHTTP);
				eventLog.LoadFromString(eventLogText);
				if (eventLog.Events.Count == 0)
				{
					return true;
				}
				eventLogStart = eventLog.StartEntry;
				if (eventLogStart == null || !eventLogStart.HasSolutionId)
				{
					return true;
				}
				if (firstEventLog)
				{
					CultureUtils.SetCultureForPostbackRequest(HttpContext.Current, eventLogStart);
					DateFormattingInfo.SetTimeZoneForRequest(eventLogStart.TimeZoneID);
				}
				solution = SolutionCache.GetSolutionById(val, eventLogStart.SolutionId);
				if (solution == null)
				{
					if (SolutionIsVersionStale(eventLogStart.SolutionId))
					{
						ErrorPageRenderer.RenderForInfoPathResource(context, InfoPathResourceManager.Ids.SolutionVersionIsStale);
						return false;
					}
					ErrorPageRenderer.RenderForInfoPathResource(context, InfoPathResourceManager.Ids.PostbackCannotFindSolution);
					return false;
				}
			}
			catch (Exception ex)
			{
				requestMonitoredScope.SetErrorDetails(ex);
				if (!ErrorPageRenderer.RenderForException(context, ex))
				{
					throw;
				}
				return false;
			}
			using AttachResolveHandlerHelper attachResolveHandlerHelper = new AttachResolveHandlerHelper(solution);
			try
			{
				try
				{
					document = (_document = Document.LoadFromSession(context, val, eventLogStart, solution));
				}
				catch (SerializationException ex2)
				{
					requestMonitoredScope.SetErrorDetails(ex2);
					ULS.ShipAssertTag(1831875187u, ULSCat.msoulscat_formservices_runtime, false, "Postback serialization exception: {0}", ex2.Message);
					Monitoring.LogExceptionTag(1831875188u, UserMessages.IsFatalException(ex2) ? MonitoringEvent.IpfsExceptionAsError : MonitoringEvent.IpfsExceptionAsWarning, solution, ex2);
					if (!ErrorPageRenderer.RenderForException(context, ex2, document, eventLogStart))
					{
						throw;
					}
					return false;
				}
				catch (InfoPathQuiescedException ex3)
				{
					requestMonitoredScope.SetErrorDetails(ex3);
					ULS.SendTraceTag(1831875189u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Postback failed because the form was quiesced");
					ErrorPageRenderer.RenderForErrorMessage(Context, ex3.Message, document, eventLogStart);
					return false;
				}
				catch (Microsoft.Office.InfoPath.Server.Util.ViewStateException ex4)
				{
					requestMonitoredScope.SetErrorDetails(ex4);
					ULS.ShipAssertTag(1831875190u, ULSCat.msoulscat_formservices_runtime, false, "ViewState error on postback: {0}", ex4.Message);
					ErrorPageRenderer.RenderForErrorMessage(Context, ex4.Message, document, eventLogStart);
					return false;
				}
				catch (SessionClosedException ex5)
				{
					requestMonitoredScope.SetErrorDetails(ex5);
					ULS.SendTraceTag(1831875191u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Postback failed because the session was closed");
					ErrorPageRenderer.RenderForErrorMessage(Context, ex5.Message, document, eventLogStart);
					return false;
				}
				catch (StateServiceLocalizedException ex6)
				{
					requestMonitoredScope.SetErrorDetails(ex6);
					ULS.SendTraceTag(1831875192u, ULSCat.msoulscat_formservices_runtime_stateservice, ULSTraceLevel.Medium, "MOSS StateService threw an exception: " + ex6.Message);
					ErrorPageRenderer.RenderForErrorMessage(Context, ex6.Message, document, eventLogStart);
					return false;
				}
				catch (Exception ex7)
				{
					requestMonitoredScope.SetErrorDetails(ex7);
					if (ex7 is InsufficientMemoryException || ex7 is OutOfMemoryException || ex7 is ThreadAbortException)
					{
						throw;
					}
					if (UserMessages.IsFatalException(ex7))
					{
						Monitoring.LogExceptionTag(1831875194u, MonitoringEvent.IpfsExceptionAsError, solution, ex7);
					}
					else
					{
						Monitoring.LogExceptionTag(1831875376u, MonitoringEvent.IpfsExceptionAsWarning, solution, ex7);
						if (ErrorPageRenderer.RenderForException(context, ex7, document, eventLogStart))
						{
							return false;
						}
					}
					throw;
				}
				if (document == null)
				{
					return true;
				}
				UpdateDocumentProperties(document, eventLogStart);
				string dataSourceControlID = string.Empty;
				bool flag = PotentialCustomControls();
				if (flag)
				{
					dataSourceControlID = CreateDataControls();
				}
				PartialTrustOptimizer partialTrustOptimizer = new PartialTrustOptimizer(document);
				if (_document.Solution.Information.IsPartialTrustEnabled && partialTrustOptimizer.RequiresPTCProcessing(eventLog))
				{
					Stopwatch stopwatch = Stopwatch.StartNew();
					document = PlayEventLogForPartialTrustSolutions(document, eventLogText, eventLog, val, flag, dataSourceControlID);
					ULS.SendTraceTag(1831875378u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "PostbackPage.PlayEventLogForPartialTrustSolutions:{0} finished in:{1}.", context.Request.Url, stopwatch.Elapsed);
				}
				else
				{
					Stopwatch stopwatch2 = Stopwatch.StartNew();
					RegisterCustomControlsDelegate(flag, dataSourceControlID, eventLog);
					dataSourceControlID = CreateDataControls();
					document.PlayEventLog(eventLog, partialPostback: true);
					ULS.SendTraceTag(1831875379u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "PostbackPage.PlayEventLog:{0} finished in:{1}.", context.Request.Url, stopwatch2.Elapsed);
				}
				if (PotentialCustomControls())
				{
					dataSourceControlID = CreateDataControls();
					CustomControlsState.AddNewDataBoundControlsToPage(_htmlFormControl, _document, _document.HostInformation.ReadOnlyRendering || _document.RenderPrintView);
				}
				string empty = string.Empty;
				PlayServerMessages(document);
				if (_showDialogServerMessage != null)
				{
					_showDialogServerMessage.Execute(context.Response.Output, document.Browser.RootBrowserType, document, onDemandRendering: true);
				}
				context.Response.Output.Write("var g_objCurrentFormData_" + document.HostInformation.FormID + " = ");
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				empty = document.PersistState(context, sessionStateTransitionPermitted: true);
				document.RenderResult(stringWriter, empty);
				stringWriter.Write(";");
				context.Response.Output.Write(stringWriter.GetStringBuilder().ToString());
				context.Response.Output.Write("CurrentFormData.SetFormData(\"");
				context.Response.Output.Write(document.HostInformation.FormID);
				context.Response.Output.Write("\", g_objCurrentFormData_");
				context.Response.Output.Write(document.HostInformation.FormID);
				context.Response.Output.Write(");");
				if ((document.WasSavedOrSubmitted && document.HostInformation.WebPartDetailsForm) || document.RoundtripFromWebPartConnection)
				{
					context.Response.Output.Write("_InfoPath.blnImmediateFullPostbackNeededForPartToPart = true;");
				}
				document.ShutdownGlobalState();
			}
			catch (SessionClosedException ex8)
			{
				requestMonitoredScope.SetErrorDetails(ex8);
				ULS.SendTraceTag(1831875380u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Postback failed because the session was closed");
				context.Response.ClearContent();
				ErrorPageRenderer.RenderForErrorMessage(context, ex8.Message, null, eventLogStart);
				return false;
			}
			catch (Exception ex9)
			{
				requestMonitoredScope.SetErrorDetails(ex9);
				if (ex9 is InsufficientMemoryException || ex9 is OutOfMemoryException || ex9 is ThreadAbortException)
				{
					throw;
				}
				context.Response.ClearContent();
				if (!ErrorPageRenderer.RenderForException(context, ex9, document, eventLogStart))
				{
					throw;
				}
				return false;
			}
			finally
			{
				((IDisposable)attachResolveHandlerHelper).Dispose();
			}
		}
		return true;
	}

	private bool PotentialCustomControls()
	{
		if (!_document.CurrentView.CustomControlsCollection.IsEmpty)
		{
			return _htmlFormControl != null;
		}
		return false;
	}

	private string CreateDataControls()
	{
		InfoPathDataSourceControl infoPathDataSourceControl = new InfoPathDataSourceControl();
		_document.DataSourceControlID = infoPathDataSourceControl.ID;
		if (FindControl(infoPathDataSourceControl.ID) == null)
		{
			infoPathDataSourceControl.InitDataSourceView(_document);
			_htmlFormControl.Controls.Add(infoPathDataSourceControl);
		}
		if (_document.DataBoundControlList == null)
		{
			_document.DataBoundControlList = new List<InfoPathDataBoundControl>();
		}
		return infoPathDataSourceControl.ID;
	}

	private void RegisterDataControls(string dataSourceControlId)
	{
		Control control = FindControl(dataSourceControlId);
		if (control != null)
		{
			if (!_document.HostInformation.IsFormServerHosted)
			{
				_htmlFormControl.ID = "aspnetForm";
			}
			if (!_document.CurrentView.CustomControlsCollection.IsEmpty)
			{
				CustomControlsState.AddNewDataBoundControlsToPage(_htmlFormControl, _document, _document.HostInformation.ReadOnlyRendering || _document.RenderPrintView);
			}
			else
			{
				ULS.SendTraceTag(1831875382u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Unexpected, "Unable to load ASP.net custom controls");
			}
		}
	}

	private static void Send599(HttpContext context, bool abort)
	{
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSTRYAGAINUIFROMESCALATIONCOUNT);
		context.Response.Clear();
		context.Response.StatusCode = 599;
		context.Response.Write("599");
		context.Response.Flush();
		if (abort)
		{
			context.Response.End();
		}
	}

	private void PlayServerMessages(Document document)
	{
		foreach (UserMessages.ServerMessage serverMessage in document.UserMessages.ServerMessages)
		{
			switch (serverMessage.MessageType)
			{
			case UserMessages.ServerMessageType.CloseDocument:
				document.AbandonCurrentSession(shouldCloseimmediately: false);
				break;
			case UserMessages.ServerMessageType.SubmitToHost:
				SubmitToHost(document, ((UserMessages.SubmitToHostServerMessage)serverMessage).AdapterName);
				break;
			case UserMessages.ServerMessageType.ShowDialog:
				_showDialogServerMessage = (UserMessages.ShowDialogServerMessage)serverMessage;
				break;
			}
		}
	}

	private void BaseProcessRequest(HttpContext context)
	{
		base.ProcessRequest(context);
	}

	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
		_htmlFormControl = FindHtmlForm();
		try
		{
			StreamReader streamReader = new StreamReader(Context.Request.InputStream);
			long length = Context.Request.InputStream.Length;
			GlobalStorage.SetItem(GlobalItems.GlobalPageObjectsRendered, value: false);
			int num = Convert.ToInt32(streamReader.ReadLine(), CultureInfo.InvariantCulture);
			if (num < 0 || num > 50)
			{
				throw new InfoPathFatalException();
			}
			for (int i = 0; i < num; i++)
			{
				string text = string.Empty;
				int num2 = Convert.ToInt32(streamReader.ReadLine(), CultureInfo.InvariantCulture);
				if (num2 > 0 && num2 < 1024)
				{
					char[] array = new char[num2];
					streamReader.Read(array, 0, num2);
					text = new string(array);
				}
				else
				{
					ULS.ShipAssertTag(1831875425u, ULSCat.msoulscat_formservices_runtime, false, "PostbackPage.ProcessRequest The form id is invalid");
					Send599(Context, abort: true);
				}
				int num3 = Convert.ToInt32(streamReader.ReadLine(), CultureInfo.InvariantCulture);
				if (num3 > 0 && num3 < length)
				{
					char[] array2 = new char[num3];
					streamReader.Read(array2, 0, num3);
					using (new GlobalStorageContext(text))
					{
						_showDialogServerMessage = null;
						_document = null;
						if (!ProcessIndividual(Context, new string(array2), i == 0))
						{
							Context.Response.Output.Write("CurrentFormData.SetFormData(\"");
							Context.Response.Output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
							Context.Response.Output.Write("\", g_objCurrentFormData_Error);");
						}
						if (i < num - 1)
						{
							GlobalStorage.RemoveAll(GlobalStorage.GlobalStorageItemType.DocumentGlobal);
						}
						else
						{
							GlobalStorage.RemoveAll();
						}
					}
				}
				else
				{
					ULS.ShipAssertTag(1831875426u, ULSCat.msoulscat_formservices_runtime, false, "PostbackPage.ProcessRequest The eventlog is invalid for form {0}", text);
					Send599(Context, abort: true);
				}
			}
		}
		catch (Exception exception)
		{
			if (!ErrorPageRenderer.RenderForException(Context, exception))
			{
				throw;
			}
			return;
		}
		if (_document != null)
		{
			CreateChildControls();
		}
	}

	private HtmlForm FindHtmlForm()
	{
		HtmlForm htmlForm = null;
		for (int i = 0; i < Controls.Count; i++)
		{
			if (Controls[i] is HtmlForm)
			{
				htmlForm = (HtmlForm)Controls[i];
				break;
			}
		}
		if (htmlForm == null)
		{
			ULS.SendTraceTag(1831875427u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Unexpected, "PostbackPage did not contain a HtmlForm control - unsupported modification was made to PostBack.FormServer.aspx");
		}
		return htmlForm;
	}

	private static void SubmitToHost(Document document, string adapterName)
	{
		document.HostInformation.PendingSubmitToHost.Add(adapterName);
		document.UserMessages.AddFormSubmitEvent();
	}

	private static bool SolutionIsVersionStale(SolutionIdentity solutionId)
	{
		if (solutionId.Model == SolutionDeploymentModel.Admin)
		{
			FormsService local = FormsService.GetLocal();
			FormTemplate formTemplate = local.FormTemplates.Item(solutionId.Id);
			if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null && formTemplate.SolutionVersions.TryGetValue(solutionId.Version, out var value))
			{
				return value.IsStaleVersion;
			}
		}
		return false;
	}

	private static bool HandleCanaryUpdate(HttpContext context)
	{
		string text = context.Request.QueryString["canary"];
		if (text == null)
		{
			return false;
		}
		ULS.SendWatsonOnExceptionTag(1831875428u, ULSCat.msoulscat_formservices_runtime, "Unhandled exception processing request for canary refresh", fRethrowException: true, delegate
		{
			ULS.SendTraceTag(1831875429u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "PostBackPage BeginProcessCanaryRefreshRequest: {0}", context.Request.Url.ToString());
			ProcessCanaryRefreshRequest(context);
			ULS.SendTraceTag(1831875430u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "PostBackPage EndProcessCanaryRefreshRequest: {0}", context.Request.Url.ToString());
		}, null, null);
		return true;
	}

	internal static void ProcessCanaryRefreshRequest(HttpContext context)
	{
		StringBuilder stringBuilder = new StringBuilder("{");
		using (StreamReader streamReader = new StreamReader(context.Request.InputStream))
		{
			try
			{
				SPSite contextSite = SiteAndWebCache.Fetch().EnsureRequestSite();
				while (!streamReader.EndOfStream)
				{
					string text = streamReader.ReadLine();
					if (string.IsNullOrEmpty(text) || streamReader.EndOfStream)
					{
						continue;
					}
					string text2 = streamReader.ReadLine();
					if (!string.IsNullOrEmpty(text2))
					{
						string value = Canary.VerifyAndCreate(context, contextSite, text, text2);
						if (!string.IsNullOrEmpty(value))
						{
							stringBuilder.Append("\"");
							stringBuilder.Append(text);
							stringBuilder.Append("\":\"");
							stringBuilder.Append(value);
							stringBuilder.Append("\",");
						}
					}
				}
			}
			finally
			{
				SiteAndWebCache.Clear();
			}
		}
		stringBuilder.Length--;
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Append("}");
		}
		else
		{
			stringBuilder.Append("null");
		}
		context.Response.Output.WriteLine("{{\"intActiveSessionsTimeout\":{0}, \"objNewCanaries\": {1}}}", FormsService.GetLocal().ActiveSessionsTimeout, stringBuilder.ToString());
	}

	private Document PlayEventLogForPartialTrustSolutions(Document document, string eventLogText, Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog eventLog, SPSite contextSite, bool potentialCustomControls, string dataSourceControlID)
	{
		Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog nonPTCEventLog = Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog.GetNonPTCEventLog(eventLog);
		EventLogStart startEntry = eventLog.StartEntry;
		RemoteExecutionContext remoteExecutionContext = null;
		if (nonPTCEventLog != null && nonPTCEventLog.Events.Count == eventLog.Events.Count)
		{
			RegisterCustomControlsDelegate(potentialCustomControls, dataSourceControlID, eventLog);
			document.PlayEventLog(eventLog, partialPostback: true);
		}
		else
		{
			SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite();
			PartialTrustExecutorHelper.EnsureUserCodeServiceAvailability(site);
			if (!_document.CanaryCheckPassed)
			{
				Canary.VerifyCanary(_document.Solution, contextSite, startEntry.UnverifiedCanaryValue);
			}
			if (potentialCustomControls)
			{
				RegisterDataControls(dataSourceControlID);
			}
			List<InfoPathDataBoundControl> dataBoundControlList = _document.DataBoundControlList;
			try
			{
				remoteExecutionContext = new RemoteExecutionContext(NonAdminSolution.GetPtcSolutionId(document), null);
				remoteExecutionContext.PrepareDataForRemote(document, Document.LoadingStatus.AfterLoadingEvent, partialPostback: true, startEntry.FormID, eventLogText, startEntry.SaveLocation, eventLog, null, null);
				RemoteExecutionResult remoteResult = PartialTrustExecutorHelper.PlayEventLogInRemote(_document.Solution.Information, _document.Solution.TemplateFingerprint, remoteExecutionContext, contextSite.ID);
				document = Document.RestoreFromRemoteContext(document, remoteResult, Document.WebUrlFromContext(Context));
				_document = document;
				if (potentialCustomControls)
				{
					_document.DataSourceControlID = dataSourceControlID;
					_document.CustomControlsState.RebindWebControls(dataBoundControlList);
				}
				if (nonPTCEventLog != null)
				{
					document.PlayEventLog(nonPTCEventLog, partialPostback: true);
				}
			}
			catch (UserCodeExecutionException ex)
			{
				if (remoteExecutionContext == null)
				{
					throw;
				}
				RemoteExecutionResult remoteResult2 = new RemoteExecutionResult(remoteExecutionContext.SerializedState, remoteExecutionContext.SerializedVersionState, new Dictionary<string, ChildStateData>(StringComparer.Ordinal), new List<string>(), document.UserMessages, document.SelectingControlId, document.RoundtripFromWebPartConnection);
				document = Document.RestoreFromRemoteContext(document, remoteResult2, Document.WebUrlFromContext(Context));
				document.UserMessages.AddWarningMessage(ex.Message);
			}
		}
		return document;
	}

	private void RegisterCustomControlsDelegate(bool potentialCustomControls, string dataSourceControlID, Microsoft.Office.InfoPath.Server.DocumentLifetime.EventLog eventLog)
	{
		if (potentialCustomControls)
		{
			eventLog.AfterStartEventLogCallback = delegate
			{
				RegisterDataControls(dataSourceControlID);
			};
		}
	}
}
