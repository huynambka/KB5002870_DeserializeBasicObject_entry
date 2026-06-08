using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Workflow.Activities.Rules;
using System.Workflow.ComponentModel.Serialization;
using System.Xml;
using Microsoft.Office.Access.Server.Application;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Access.Server.Quickflow.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Access.Server;

[CLSCompliant(false)]
public class AccessServicesListEventReceiver : SPItemEventReceiver
{
	private sealed class UserContextScope : IDisposable
	{
		private IPrincipal m_savedUserPrincipal;

		public UserContextScope(IPrincipal userPrincipal)
		{
			m_savedUserPrincipal = Thread.CurrentPrincipal;
			Thread.CurrentPrincipal = userPrincipal;
		}

		public void Dispose()
		{
			Thread.CurrentPrincipal = m_savedUserPrincipal;
		}
	}

	[ThreadStatic]
	private static bool CloseSessionOnAfterEvent;

	private HttpContext m_currentContext;

	private IPrincipal m_currentPrincipal;

	private SPServiceContext m_currentServiceContext;

	private static string CurrentIdentityName
	{
		get
		{
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			if (currentPrincipal != null)
			{
				IIdentity identity = currentPrincipal.Identity;
				if (identity != null)
				{
					return identity.Name;
				}
			}
			return "{null}";
		}
	}

	public AccessServicesListEventReceiver()
	{
		try
		{
			m_currentContext = HttpContext.Current;
			m_currentPrincipal = Thread.CurrentPrincipal;
			m_currentServiceContext = SPServiceContext.Current;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1718890874u, ULSCat.msoulscat_ACCSRV14_Data, ex);
			throw;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdding(SPItemEventProperties properties)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.ListItemId > 0)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			return;
		}
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.MacroEvent, (SPEventReceiverType)1);
		try
		{
			using (new AutoThreadCulture(properties.Web))
			{
				if (CanStartAssociatedWorkflow(properties, (SPEventReceiverType)10001))
				{
					ExecuteQuickflows(properties, (SPEventReceiverType)1);
				}
				if ((int)((SPEventPropertiesBase)properties).Status == 0)
				{
					PrepareWorkflowInitiationData(properties);
				}
			}
		}
		catch (Exception ex)
		{
			requestMonitoredScope.SetErrorDetails(ex);
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(1718891056u, ULSCat.msoulscat_ACCSRV14_Data, ex, "Unexpected exception during processing of ItemAdding event on list {0}", properties.ListTitle);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemUpdating(SPItemEventProperties properties)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.MacroEvent, (SPEventReceiverType)2);
		try
		{
			using (new AutoThreadCulture(properties.Web))
			{
				if (CanStartAssociatedWorkflow(properties, (SPEventReceiverType)10002))
				{
					ExecuteQuickflows(properties, (SPEventReceiverType)2);
				}
				if ((int)((SPEventPropertiesBase)properties).Status == 0)
				{
					PrepareWorkflowInitiationData(properties);
				}
			}
		}
		catch (Exception ex)
		{
			requestMonitoredScope.SetErrorDetails(ex);
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(1718891057u, ULSCat.msoulscat_ACCSRV14_Data, ex, "Unexpected exception during processing of ItemUpdating event on list {0}", properties.ListTitle);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemDeleting(SPItemEventProperties properties)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(1735209078u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Running event ItemDeleting event receiver. List '{0}', ItemId '{1}'", properties.ListTitle, properties.ListItemId);
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.MacroEvent, (SPEventReceiverType)3);
		try
		{
			using (new AutoThreadCulture(properties.Web))
			{
				if (CanStartAssociatedWorkflow(properties, (SPEventReceiverType)10003))
				{
					ExecuteQuickflows(properties, (SPEventReceiverType)3);
				}
				if ((int)((SPEventPropertiesBase)properties).Status == 0)
				{
					PrepareWorkflowInitiationData(properties);
				}
			}
		}
		catch (Exception ex)
		{
			requestMonitoredScope.SetErrorDetails(ex);
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(1718891058u, ULSCat.msoulscat_ACCSRV14_Data, ex, "Unexpected exception during processing of ItemDeleting event on list {0}", properties.ListTitle);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdded(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.MacroEvent, (SPEventReceiverType)10001);
		try
		{
			using (new AutoThreadCulture(properties.Web))
			{
				StartAccessServicesWorkflow(properties, (SPEventReceiverType)10001);
				((SPItemEventReceiver)this).ItemAdded(properties);
			}
		}
		catch (Exception ex)
		{
			requestMonitoredScope.SetErrorDetails(ex);
			ULS.SendExceptionTag(1718891059u, ULSCat.msoulscat_ACCSRV14_Data, ex, "Unexpected exception during processing of ItemAdded event on list {0}", properties.ListTitle);
			throw;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemUpdated(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.MacroEvent, (SPEventReceiverType)10002);
		try
		{
			using (new AutoThreadCulture(properties.Web))
			{
				StartAccessServicesWorkflow(properties, (SPEventReceiverType)10002);
				((SPItemEventReceiver)this).ItemUpdated(properties);
			}
		}
		catch (Exception ex)
		{
			requestMonitoredScope.SetErrorDetails(ex);
			ULS.SendExceptionTag(1718891060u, ULSCat.msoulscat_ACCSRV14_Data, ex, "Unexpected exception during processing of ItemUpdated event on list {0}", properties.ListTitle);
			throw;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemDeleted(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(1735209079u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Running event ItemDeleted event receiver. List '{0}', ItemId '{1}'", properties.ListTitle, properties.ListItemId);
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.MacroEvent, (SPEventReceiverType)10003);
		try
		{
			using (new AutoThreadCulture(properties.Web))
			{
				StartAccessServicesWorkflow(properties, (SPEventReceiverType)10003);
				((SPItemEventReceiver)this).ItemDeleted(properties);
			}
		}
		catch (Exception ex)
		{
			requestMonitoredScope.SetErrorDetails(ex);
			ULS.SendExceptionTag(1718891061u, ULSCat.msoulscat_ACCSRV14_Data, ex, "Unexpected exception during processing of ItemDeleted event on list {0}", properties.ListTitle);
			throw;
		}
	}

	private static string GetContextSettingName(string listTitle, int itemID)
	{
		return "__AccessServicesMacroInitiationData_" + listTitle + "_" + itemID.ToString(CultureInfo.InvariantCulture);
	}

	private static string GetEventName(SPEventReceiverType eventType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		string result = null;
		if ((int)eventType == 10003)
		{
			result = "AfterDelete";
		}
		else if ((int)eventType == 10001)
		{
			result = "AfterInsert";
		}
		else if ((int)eventType == 10002 || (int)eventType == 10008)
		{
			result = "AfterUpdate";
		}
		return result;
	}

	private static SPWorkflowAssociation TryGetWorkflowAssociation(SPList list, SPEventReceiverType eventType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SPWorkflowAssociation result = null;
		string eventName = GetEventName(eventType);
		if (eventName != null)
		{
			ULS.SendTraceTag(1731228013u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Looking up workflow association: Event '{0}', List '{1}'.", eventName, list.Title);
			SPWorkflowAssociationCollection workflowAssociations = list.WorkflowAssociations;
			string workflowName = DataMacrosHelper.GetWorkflowName(list, eventName);
			result = workflowAssociations.GetAssociationByName(workflowName, CultureInfo.InvariantCulture);
		}
		return result;
	}

	private bool CanStartAssociatedWorkflow(SPItemEventProperties properties, SPEventReceiverType workflowReceiverType)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = properties.List.ParentWeb;
		ULS.SendTraceTag(5275719u, ULSCat.msoulscat_ACCSRV14_Macro, ULSTraceLevel.Medium, "AccessServicesListEventReceiver.CanStartAssociatedWorkflow - Checking compatibility of compile version for app.");
		if (ObjectCompilationEngine.HasIncompatibleCompileVersion(parentWeb))
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = StringManager.GetString(StringManager.StringId.CompilationInProgress);
			return false;
		}
		bool result = true;
		CloseSessionOnAfterEvent = false;
		SPWorkflowAssociation val = TryGetWorkflowAssociation(properties.List, workflowReceiverType);
		if (val != null && DataMacrosHelper.OpenResultSetDelegate == null)
		{
			HttpContext current = HttpContext.Current;
			HttpContext.Current = m_currentContext;
			try
			{
				using (new UserContextScope(m_currentPrincipal))
				{
					string currentIdentityName = CurrentIdentityName;
					AccessServerSession session = null;
					MacroStartSettings macroStartSettings = MacroStartSettings.CurrentSettings;
					if (macroStartSettings != null)
					{
						ULS.SendTraceTag(1731426672u, ULSCat.msoulscat_ACCSRV14_Macro, ULSTraceLevel.Verbose, "AccessServicesListEventReceiver.CanStartAssociatedWorkflow - Detected existing start settings on http context: ThreadIdentity '{0}'.", currentIdentityName);
						session = DataMacroUIStateHelper.PrepareSession(session, macroStartSettings.AdsSessionId);
					}
					else
					{
						ULS.SendTraceTag(1731426673u, ULSCat.msoulscat_ACCSRV14_Macro, ULSTraceLevel.Verbose, "AccessServicesListEventReceiver.CanStartAssociatedWorkflow - No existing start settings on http context. Try to create a new one: ThreadIdentity '{0}'.", currentIdentityName);
						macroStartSettings = (MacroStartSettings.CurrentSettings = new MacroStartSettings());
						session = DataMacroUIStateHelper.PrepareSession(session, null);
						CloseSessionOnAfterEvent = true;
					}
					macroStartSettings.AdsSessionId = session.SessionId;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731426674u, ULSCat.msoulscat_ACCSRV14_Macro, ULSTraceLevel.Medium, "AccessServicesListEventReceiver.CanStartAssociatedWorkflow: {{{0}}}.", ex);
				CancelRequestWithException(properties, new AdsNotAvailableException(), "There was no ADS available to process the upcoming data macro request");
				return false;
			}
			finally
			{
				HttpContext.Current = current;
			}
		}
		return result;
	}

	private void CancelRequestWithException(SPItemEventProperties properties, MacroExecutionException exception, string reason)
	{
		((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
		LogRequestCancellation(properties, reason);
		SetExceptionOnContext(exception);
	}

	private void ExecuteQuickflows(SPItemEventProperties properties, SPEventReceiverType eventType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Invalid comparison between Unknown and I4
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Invalid comparison between Unknown and I4
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Invalid comparison between Unknown and I4
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		string text = "";
		if ((int)eventType == 3)
		{
			text = "BeforeDelete";
		}
		else
		{
			if ((int)eventType != 1 && (int)eventType != 2)
			{
				throw new InvalidOperationException("Only ItemDeleting, ItemUpdating or ItemAdding events are processed by quickflows.");
			}
			text = "BeforeChange";
		}
		SPWeb val = properties.OpenWeb();
		try
		{
			SPList val2 = ((properties.ListItem == null) ? val.Lists.GetList(properties.ListId, true) : properties.ListItem.ParentList);
			ULS.SendTraceTag(1731228014u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Searching for quickflow association: Event '{0}', List '{1}'.", text, properties.ListTitle);
			SPWorkflowAssociationCollection workflowAssociations = val2.WorkflowAssociations;
			string workflowName = DataMacrosHelper.GetWorkflowName(properties.List, text);
			SPWorkflowAssociation associationByName = workflowAssociations.GetAssociationByName(workflowName, CultureInfo.InvariantCulture);
			if (associationByName != null)
			{
				if (!associationByName.Name.EndsWith(text, StringComparison.Ordinal))
				{
					return;
				}
				XmlTextReader xmlTextReader = null;
				QuickflowContext quickflowContext = null;
				HttpContext current = HttpContext.Current;
				HttpContext.Current = null;
				ULS.SendTraceTag(1731228015u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Found quickflow association: AssociationName '{0}', List '{1}'.", workflowName, properties.ListTitle);
				try
				{
					BeforeEventOperation beforeEventOperation = BeforeEventOperation.None;
					if ((int)eventType == 1)
					{
						beforeEventOperation = BeforeEventOperation.Insert;
					}
					else if ((int)eventType == 2)
					{
						beforeEventOperation = BeforeEventOperation.Update;
					}
					else if ((int)eventType == 3)
					{
						beforeEventOperation = BeforeEventOperation.Delete;
					}
					quickflowContext = new QuickflowContext(val2, properties, beforeEventOperation, workflowName);
					string text2 = null;
					string text3 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", new object[3] { "Macros", workflowName, "m.xoml.rules" });
					SPSite val3 = new SPSite(val.Url, SPUserToken.SystemAccount);
					try
					{
						SPWeb val4 = val3.OpenWeb();
						try
						{
							text2 = val4.GetFileAsString(text3);
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					SPUtility.InitializeWorkflowTypeAuthorizer();
					WorkflowMarkupSerializer workflowMarkupSerializer = new WorkflowMarkupSerializer();
					using StringReader input = new StringReader(text2);
					xmlTextReader = new XmlTextReader(input);
					if (!SPUtility.IsGoodWorkflow(text2, val))
					{
						string message = string.Format(CultureInfo.InvariantCulture, "Workflow: Web {0}, Site {1}, Error parsing rule file: {2}", new object[3]
						{
							val.Url,
							val.Site.Url,
							text3
						});
						throw new InvalidOperationException(message);
					}
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					RuleDefinitions ruleDefinitions = (RuleDefinitions)workflowMarkupSerializer.Deserialize(xmlTextReader);
					quickflowContext.RuleDefinitions = ruleDefinitions;
					ULS.SendTraceTag(1702312050u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Starting rules-only workflow on behalf of user '{0}', association ID '{1}', on '{2}', with context: SiteID '{3}', WebID '{4}', ListID '{5}', ItemID '{6}'.", StringUtilities.ToScrubUserName(((SPPrincipal)val.CurrentUser).Name), associationByName.Id, DateTime.Now, val.Site.ID, val.ID, val2.ID, quickflowContext.ExecContext.ItemID);
					SPWorkflowManager workflowManager = val.Site.WorkflowManager;
					workflowManager.StartWorkflow((object)quickflowContext, associationByName, (string)null, (SPWorkflowRunOptions)1);
					MacroErrorItemStackEntry macroError = quickflowContext.ExecContext.MacroError;
					if (macroError.IsUnhandledError)
					{
						((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
						((SPEventPropertiesBase)properties).ErrorMessage = macroError.ErrorMessage;
						LogRequestCancellation(properties, "Operation cancelled by Before event. Error message: " + ((SPEventPropertiesBase)properties).ErrorMessage);
						SetExceptionOnContext(new ValidationException(macroError.Number, macroError.ErrorMessage));
					}
					else
					{
						ULS.SendTraceTag(1718891065u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Quickflow succeeded: Association '{0}', List '{1}' .", associationByName.Name, properties.ListTitle);
					}
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1630877285u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Error when trying to validate changes via Quickflow: {0}", ex);
					LogRequestCancellation(properties, "Unexpected exception when running Quickflow.");
					SetExceptionOnContext(new ValidationException(-4002, StringManager.GetString(StringManager.StringId.MacroExecutionException_ExecutionFailed)));
					((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
					throw;
				}
				finally
				{
					HttpContext.Current = current;
					if (xmlTextReader != null && xmlTextReader.ReadState != ReadState.Closed)
					{
						xmlTextReader.Close();
					}
				}
			}
			ULS.SendTraceTag(1731228016u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "Quickflow association is not found, but is expected to be present: Association '{0}', List '{1}'.", workflowName, properties.ListTitle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SetExceptionOnContext(Exception exception)
	{
		if (m_currentContext != null)
		{
			if (m_currentContext.Items.Contains("__AccessServicesValidationException__"))
			{
				m_currentContext.Items["__AccessServicesValidationException__"] = exception;
			}
			else
			{
				m_currentContext.Items.Add("__AccessServicesValidationException__", exception);
			}
		}
	}

	private void PrepareWorkflowInitiationData(SPItemEventProperties properties)
	{
		int eventListItemId = GetEventListItemId(properties);
		WorkflowInitiationData workflowInitiationData = MacroStartSettings.GetWorkflowInitiationData(m_currentContext, properties.ListTitle, eventListItemId);
		if (workflowInitiationData == null)
		{
			workflowInitiationData = new WorkflowInitiationData();
			workflowInitiationData.MacroInstanceId = DataMacrosHelper.GenerateMacroInstanceId();
			MacroStartSettings.SetWorkflowInitiationData(m_currentContext, properties.ListTitle, eventListItemId, workflowInitiationData);
		}
		ULS.SendTraceTag(1731228017u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Preparing workflow initiation data for list '{0}' and item '{1}', for macro with instance ID '{2}'.", properties.List.ID, properties.ListItemId, workflowInitiationData.MacroInstanceId);
		workflowInitiationData.SetUserTokenBytes(properties.Web.CurrentUser.UserToken);
		PrepareOldValues(properties, workflowInitiationData);
		PrepareNewValues(properties, workflowInitiationData);
		ULS.SendTraceTag(1731228019u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Finished preparing workflow initiation data for list '{0}' and item '{1}', for macro with instance ID '{2}'.", properties.List.ID, properties.ListItemId, workflowInitiationData.MacroInstanceId);
	}

	internal static int GetEventListItemId(SPItemEventProperties properties)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((int)((SPEventPropertiesBase)properties).EventType == 1 || (int)((SPEventPropertiesBase)properties).EventType == 10001)
		{
			return -1;
		}
		return properties.ListItemId;
	}

	private static void PrepareNewValues(SPItemEventProperties properties, WorkflowInitiationData initData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		if ((int)((SPEventPropertiesBase)properties).EventType != 1 && (int)((SPEventPropertiesBase)properties).EventType != 2)
		{
			return;
		}
		NewFieldValueItemStackEntry newFieldValueItemStackEntry = new NewFieldValueItemStackEntry(properties.Web, properties.ListTitle, properties.ListId, properties.ListItem, properties.AfterProperties);
		SPFieldCollection fields = properties.List.Fields;
		List<KeyValuePair> list = new List<KeyValuePair>(((SPBaseCollection)fields).Count);
		List<string> list2 = new List<string>();
		foreach (DictionaryEntry afterProperty in properties.AfterProperties)
		{
			list2.Add(afterProperty.Key.ToString());
		}
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			if (!list2.Contains(val.InternalName) && (int)val.Type != 17)
			{
				continue;
			}
			object result = null;
			try
			{
				newFieldValueItemStackEntry.TryGetFieldValue(properties.Web, val.Title, out result);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1731491379u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.VerboseEx, "Not serializing field for New values for data macro: MacroInstanceId '{0}', ListName '{1}', FieldInternalName '{2}', Exception '{3}' ", initData.MacroInstanceId, fields.List.Title, val.InternalName, ex);
			}
			catch (MacroExecutionException ex2)
			{
				if (ex2.ErrorNumber != -8423)
				{
					throw;
				}
			}
			AddFieldValueIfSerializable(list, val, result);
		}
		initData.NewItemFields = list.ToArray();
	}

	private void PrepareOldValues(SPItemEventProperties properties, WorkflowInitiationData initData)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Invalid comparison between Unknown and I4
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Invalid comparison between Unknown and I4
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Invalid comparison between Unknown and I4
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		if (m_currentContext == null || properties.ListItem == null || (properties.ListItem.ParentList.WorkflowAssociations.GetAssociationByName(DataMacrosHelper.GetWorkflowName(properties.List, "AfterDelete"), CultureInfo.InvariantCulture) == null && properties.ListItem.ParentList.WorkflowAssociations.GetAssociationByName(DataMacrosHelper.GetWorkflowName(properties.List, "AfterUpdate"), CultureInfo.InvariantCulture) == null))
		{
			return;
		}
		SPListItem listItem = properties.ListItem;
		List<KeyValuePair> list = new List<KeyValuePair>(((SPBaseCollection)((SPItem)listItem).Fields).Count);
		ULS.SendTraceTag(1731228018u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Packaging '{0}' items for workflow initiation data for list '{1}' and item '{2}'.", ((SPBaseCollection)((SPItem)listItem).Fields).Count, properties.List.ID, properties.ListItemId);
		foreach (SPField item in (SPBaseCollection)((SPItem)listItem).Fields)
		{
			SPField val = item;
			object obj = ((SPItem)listItem)[val.InternalName];
			if ((int)val.Type == 17)
			{
				obj = MacroExecutionHelper.GetCalculatedFieldValue((string)obj);
			}
			else if ((int)val.Type == 7)
			{
				SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
				if (!val2.AllowMultipleValues)
				{
					string text = obj as string;
					if (!string.IsNullOrEmpty(text))
					{
						int num = text.IndexOf(";#", StringComparison.Ordinal);
						if (num > -1)
						{
							SPFieldLookupValue val3 = new SPFieldLookupValue(text);
							obj = val3.LookupId;
						}
						else
						{
							string s = text;
							int result = -1;
							if (int.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
							{
								obj = result;
							}
						}
					}
					else
					{
						ULS.SendTraceTag(1719040307u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Field '{0}' of the list '{1}' is a single-value lookup field but not represented by a string.", val.Title, val.ParentList.Title);
					}
				}
				else
				{
					ULS.SendTraceTag(1719040308u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Field '{0}' on the list '{1}' is a multi-value field and will not be used in data macro logic.", val.Title, val.ParentList.Title);
					obj = null;
				}
			}
			else if ((int)val.Type == 11)
			{
				obj = DataUtilities.PatchUrl(obj as string);
			}
			AddFieldValueIfSerializable(list, val, obj);
		}
		initData.OldItemFields = list.ToArray();
	}

	private static void AddFieldValueIfSerializable(List<KeyValuePair> fieldsList, SPField field, object value)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected I4, but got Unknown
		if (value == null || (value.GetType().Attributes & TypeAttributes.Serializable) != TypeAttributes.NotPublic)
		{
			SPFieldType type = field.Type;
			switch (type - 2)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 12:
			case 13:
			case 15:
				fieldsList.Add(new KeyValuePair
				{
					Key = field.InternalName,
					Value = value
				});
				break;
			case 11:
			case 14:
				break;
			}
		}
		else
		{
			ULS.SendTraceWithCallStackTag(1719040309u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Value of field '{0}' on the list '{1}' is not of serializable type '{2}'.", field.Title, field.ParentList.Title, value.GetType().AssemblyQualifiedName);
		}
	}

	private void StartAccessServicesWorkflow(SPItemEventProperties properties, SPEventReceiverType eventType)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected O, but got Unknown
		string eventName = GetEventName(eventType);
		IEnumerator enumerator = properties.AfterProperties.GetEnumerator();
		if (enumerator.MoveNext() || (int)eventType != 10002)
		{
			WorkflowInitiationData initData = MacroStartSettings.GetWorkflowInitiationData(m_currentContext, properties.ListTitle, GetEventListItemId(properties));
			MacroStartSettings.RemoveWorkflowInitiationData(m_currentContext, properties.ListTitle, GetEventListItemId(properties));
			ULS.SendTraceWithCallStackTag(1634023778u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Starting workflow: Event '{0}', List '{1}', InstanceId '{2}'", eventName, properties.ListTitle, initData.MacroInstanceId);
			MacroStartSettings macroStartSettings = MacroStartSettings.TryGetMacroSettingsFromContext(m_currentContext);
			if (macroStartSettings != null && macroStartSettings.IsStartSynchronous)
			{
				initData.MacroLimit = macroStartSettings.MacroLimit - 1;
			}
			initData.MacroName = eventName;
			initData.ListID = properties.ListId;
			if (properties.ListItemId > 0)
			{
				initData.ItemID = properties.ListItemId;
			}
			else
			{
				initData.ItemID = -1;
			}
			if (macroStartSettings == null || !macroStartSettings.IsStartSynchronous)
			{
				initData.MacroLimit = 9;
				if (macroStartSettings != null && DataMacrosHelper.RunDataMacroDelegate != null)
				{
					ULS.SendTraceTag(1634744177u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Starting workflow Asynchronously via Delegate: Event '{0}', List '{1}', ItemId '{2}, Session '{3}', InstanceId '{4}'.", eventName, properties.ListTitle, initData.ItemID, macroStartSettings.AdsSessionId, initData.MacroInstanceId);
					using (new DataMacroHttpContext(properties.Web.Site.HostName, properties.RelativeWebUrl, -1, macroStartSettings?.AdsSessionId))
					{
						DataMacrosHelper.RunDataMacroDelegate(macroStartSettings.AdsSessionId, ((SPEventPropertiesBase)properties).SiteId, properties.WebUrl, properties.ListTitle, eventName, initData);
					}
					ULS.SendTraceTag(1719089463u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Async workflow has been invoked via ADS Delegate: Event '{0}', List '{1}', ItemId '{2}, Session '{3}', MacroInstanceId '{4}'.", eventName, properties.ListTitle, initData.ItemID, macroStartSettings.AdsSessionId, initData.MacroInstanceId);
					return;
				}
				using (new UserContextScope(m_currentPrincipal))
				{
					string currentIdentityName = CurrentIdentityName;
					using (new DataMacroHttpContext(properties.Web, -1, macroStartSettings?.AdsSessionId))
					{
						SPServiceContextScope val = new SPServiceContextScope(m_currentServiceContext);
						try
						{
							AccessServerSession accessServerSession;
							if (macroStartSettings != null && !string.IsNullOrEmpty(macroStartSettings.AdsSessionId))
							{
								ULS.SendTraceTag(1634744179u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Calling ADS with existing session to start macro: Event '{0}', List '{1}', ItemId '{2}', Session '{3}', MacroInstanceId '{4}', ThreadIdentity '{5}'.", eventName, properties.ListTitle, initData.ItemID, macroStartSettings.AdsSessionId, initData.MacroInstanceId, currentIdentityName);
								try
								{
									accessServerSession = AccessServerSession.OpenExistingSession(macroStartSettings.AdsSessionId);
								}
								catch (Exception ex)
								{
									if (AccessServerSessionException.IsServerSessionException(ex))
									{
										ULS.SendTraceTag(1731557498u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Could not open existing session to start macro: Event '{0}', List '{1}', ItemId '{2}, Session '{3}', MacroInstanceId '{4}', ThreadIdentity '{5}', Exception {{{6}}}.", eventName, properties.ListTitle, initData.ItemID, macroStartSettings.AdsSessionId, initData.MacroInstanceId, currentIdentityName, ex);
									}
									throw;
								}
							}
							else
							{
								if (macroStartSettings == null && m_currentContext != null)
								{
									macroStartSettings = new MacroStartSettings();
									macroStartSettings.SetStartSettingsIntoContext(m_currentContext);
								}
								ULS.SendTraceTag(1634744180u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Calling ADS in new session to start macro: Event '{0}', List '{1}', MacroInstanceId '{2}', ThreadIdentity '{3}'.", eventName, properties.ListTitle, initData.MacroInstanceId, currentIdentityName);
								try
								{
									accessServerSession = AccessServerSession.CreateNewSession();
								}
								catch (Exception ex2)
								{
									if (AccessServerSessionException.IsServerSessionException(ex2))
									{
										ULS.SendTraceTag(1731557680u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "Failed to create a new session: Event '{0}', List '{1}', MacroInstanceId '{2}', ThreadIdentity '{3}', Exception {{{4}}}.", eventName, properties.ListTitle, initData.MacroInstanceId, currentIdentityName, ex2);
									}
									throw;
								}
							}
							try
							{
								accessServerSession.RunDataMacro(properties.WebUrl, properties.ListTitle, eventName, initData.ItemID, initData.OldItemFields, initData.NewItemFields, initData.MacroParameters, initData.MacroInstanceId);
							}
							catch (Exception ex3)
							{
								if (AccessServerSessionException.IsServerSessionException(ex3))
								{
									ULS.SendTraceTag(1731557681u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "ADS RunDataMacro call failed due to server session issue: Event '{0}', List '{1}', Session '{2}', MacroInstanceId '{3}', ThreadIdentity '{4}', Exception {{{5}}}.", eventName, properties.ListTitle, initData.SessionId, initData.MacroInstanceId, currentIdentityName, ex3);
								}
								else
								{
									ULS.SendTraceTag(1731557682u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Unrecognized failure in ADS RunDataMacro call: Event '{0}', List '{1}', Session '{2}', MacroInstanceId '{3}', ThreadIdentity '{4}', Exception {{{5}}}.", eventName, properties.ListTitle, initData.SessionId, initData.MacroInstanceId, currentIdentityName, ex3);
								}
								throw;
							}
							ULS.SendTraceTag(1634744181u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "RunDataMacro call to ADS succeeded: Event '{0}', List '{1}', MacroInstanceId '{2}', ThreadIdentity '{3}'.", eventName, properties.ListTitle, initData.MacroInstanceId, currentIdentityName);
							if (CloseSessionOnAfterEvent)
							{
								try
								{
									accessServerSession.CloseSession();
									macroStartSettings.AdsSessionId = null;
									ULS.SendTraceTag(1731426675u, ULSCat.msoulscat_ACCSRV14_Macro, ULSTraceLevel.Verbose, "AccessServicesEventReceiver.StartAccessServicesWorkflow. Closed a session that was opened during before events.");
								}
								catch (Exception ex4)
								{
									ULS.SendTraceTag(1731426676u, ULSCat.msoulscat_ACCSRV14_Macro, ULSTraceLevel.Medium, "AccessServicesEventReceiver.StartAccessServicesWorkflow. Encounted expection when trying to close session. '{0}'.", ex4);
								}
								CloseSessionOnAfterEvent = false;
							}
							else if (macroStartSettings != null)
							{
								macroStartSettings.AdsSessionId = accessServerSession.SessionId;
							}
							return;
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
				}
			}
			if (initData.MacroLimit >= 0)
			{
				bool flag = false;
				try
				{
					macroStartSettings.MacroLimit--;
					initData.SessionId = macroStartSettings.AdsSessionId;
					ULS.SendTraceTag(1634023781u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Starting workflow Synchronously: Event '{0}', List '{1}', MacroInstanceId '{2}', MacroLimit: '{3}'.", eventName, properties.ListTitle, initData.MacroInstanceId, initData.MacroLimit);
					string workflowInitData = DataMacrosHelper.SerializeWorkflowInitiationData(initData);
					AutoResetEvent workflowCompleteEvent = new AutoResetEvent(initialState: false);
					try
					{
						ValidationException syncMacroException = null;
						SPThreadPool.QueueUserWorkItemWithUserToken((WaitCallback)delegate
						{
							//IL_0040: Unknown result type (might be due to invalid IL or missing references)
							//IL_0046: Expected O, but got Unknown
							//IL_0078: Unknown result type (might be due to invalid IL or missing references)
							string name = Thread.CurrentThread.CurrentUICulture.Name;
							string name2 = Thread.CurrentThread.CurrentCulture.Name;
							try
							{
								SPSite val2 = new SPSite(properties.WebUrl, initData.GetUserToken());
								try
								{
									SPWeb val3 = val2.OpenWeb();
									try
									{
										GlobalizationUtilities.SetThreadCultures(val3);
										SPList list = val3.Lists[properties.ListId];
										SPWorkflowAssociation val4 = TryGetWorkflowAssociation(list, eventType);
										ULS.ShipAssertTag(1719089465u, ULSCat.msoulscat_ACCSRV14_Data, val4 != null, "We must get workflow association: Event '{0}', List '{1}', MacroInstanceId '{2}'.", eventName, properties.ListTitle, initData.MacroInstanceId);
										if (val4 != null)
										{
											if (DataMacrosHelper.OpenResultSetDelegate == null)
											{
												using (new UserContextScope(m_currentPrincipal))
												{
													val2.WorkflowManager.StartWorkflow((object)null, val4, workflowInitData, (SPWorkflowRunOptions)1);
												}
											}
											else
											{
												val2.WorkflowManager.StartWorkflow((object)null, val4, workflowInitData, (SPWorkflowRunOptions)1);
											}
											ULS.SendTraceTag(1634744182u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Synchronous workflow completed on its own thread: Event '{0}', List {1}, MacroInstanceId '{2}' .", eventName, properties.ListTitle, initData.MacroInstanceId);
										}
										using (new DataMacroHttpContext(val3, initData.MacroLimit, initData.Parameter))
										{
											DataMacrosHelper.GetMacroStateDelegate(initData.Parameter, initData.MacroInstanceId, out var instance);
											if (instance != null && instance.State == DataMacroState.Error)
											{
												syncMacroException = new ValidationException(instance.ErrorNumber, instance.ErrorDescription);
											}
										}
									}
									finally
									{
										((IDisposable)val3)?.Dispose();
									}
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							}
							catch (Exception ex5)
							{
								ULS.SendExceptionTag(1664118832u, ULSCat.msoulscat_ACCSRV14_Data, ex5, "Exception trying to start workflow Synchronously: Event '{0}', and list '{1}', MacroInstanceId '{2}' .", eventName, properties.ListTitle, initData.MacroInstanceId);
							}
							finally
							{
								try
								{
									workflowCompleteEvent.Set();
								}
								catch
								{
								}
								GlobalizationUtilities.RestoreThreadCultures(name, name2);
							}
						}, (object)null, initData.GetUserToken());
						if (workflowCompleteEvent.WaitOne(300000, exitContext: false))
						{
							flag = true;
						}
						else
						{
							ULS.SendTraceTag(1667970926u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Workflow thread did not complete within the 5 minute timeout period: Event '{0}', List '{1}', MacroInstanceId '{2}'.", eventName, properties.ListTitle, initData.MacroInstanceId);
						}
						if (syncMacroException != null)
						{
							SetExceptionOnContext(syncMacroException);
						}
					}
					finally
					{
						if (workflowCompleteEvent != null)
						{
							((IDisposable)workflowCompleteEvent).Dispose();
						}
					}
					ULS.SendTraceTag(1719089505u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Synchronous workflow completed: Event '{0}', List '{1}', MacroInstanceId '{2}'.", eventName, properties.ListTitle, initData.MacroInstanceId);
					return;
				}
				finally
				{
					if (flag)
					{
						macroStartSettings.MacroLimit++;
					}
				}
			}
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendTraceWithCallStackTag(1634023783u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Workflow was not started due to macro limit being exceeded: Event '{0}', List '{1}', MacroInstanceId '{2}'.", eventName, properties.ListTitle, initData.MacroInstanceId);
			MacroRecursionLimitException exceptionOnContext = new MacroRecursionLimitException(AccessServerMessageId.MacroExecutionException_MacroRecursionLimitExceeded);
			SetExceptionOnContext(exceptionOnContext);
		}
		else
		{
			ULS.SendTraceWithCallStackTag(1731228020u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Macro was not run macro due to no AfterProperties present: Event '{0}', List '{1}'.", eventName, properties.ListTitle);
		}
	}

	private void LogRequestCancellation(SPItemEventProperties properties, string reason)
	{
		WorkflowInitiationData workflowInitiationData = MacroStartSettings.GetWorkflowInitiationData(m_currentContext, properties.ListTitle, properties.ListItemId);
		if (workflowInitiationData != null)
		{
			ULS.SendTraceWithCallStackTag(1731224949u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Operation expected to trigger a macro with instance ID '{0}' is being cancelled. {1}.", workflowInitiationData.MacroInstanceId, reason);
		}
		else
		{
			ULS.SendTraceWithCallStackTag(1731224950u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Operation expected to trigger a macro is being cancelled. {0}.", reason);
		}
	}
}
