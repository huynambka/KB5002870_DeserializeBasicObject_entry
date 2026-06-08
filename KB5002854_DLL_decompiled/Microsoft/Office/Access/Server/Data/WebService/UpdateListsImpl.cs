using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Access.Server.Application;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server.Data.WebService;

internal sealed class UpdateListsImpl
{
	private enum UpdateStatus
	{
		NoFieldsUpdated,
		SomeFieldsUpdated,
		Completed,
		Error,
		Pending
	}

	private const string BatchCommand = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch OnError=\"return\"><Method><SetList>{0}</SetList><SetVar Name=\"ID\">{1}</SetVar><SetVar Name=\"Cmd\">{2}</SetVar><SetVar Name=\"owshiddenversion\">{3}</SetVar></Method></Batch>";

	private static readonly TimeSpan UpdateListsTimeThrottle = new TimeSpan(0, 0, 45);

	private static readonly List<string> AlwaysReturnFields = new List<string>(new string[3] { "owshiddenversion", "Modified", "Editor" });

	private Dictionary<string, Guid> m_listNameToListId;

	private Dictionary<Guid, ListInfo> m_listIdToListInfo;

	private DataMacroInstanceToken m_currentToken;

	private AccessServerSession m_session;

	public UpdateListsImpl()
	{
		m_listNameToListId = new Dictionary<string, Guid>(10);
		m_listIdToListInfo = new Dictionary<Guid, ListInfo>(10);
	}

	public static DataMacroInstanceState GetDataMacroState(string macroToken)
	{
		try
		{
			DataMacroInstanceToken dataMacroInstanceToken = MacroInstanceTokenFromStringToken(macroToken);
			return DataMacroUIStateHelper.GetDataMacroState(dataMacroInstanceToken.SessionId, dataMacroInstanceToken.MacroInstanceId);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1718891109u, ULSCat.msoulscat_ACCSRV14_Data, ex);
			throw;
		}
	}

	public static string RunDataMacro(string macroName, KeyValuePair[] macroParameters)
	{
		try
		{
			ULS.SendTraceTag(1718891110u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Trying to start macro with name name '{0}', {1} parameters have been passed.", macroName, (macroParameters != null) ? macroParameters.Length.ToString(CultureInfo.InvariantCulture) : "no ");
			AccessServerSession session = AccessServerSession.CreateNewSession();
			DataMacroInstanceToken instanceToken = DataMacroUIStateHelper.RunDataMacro(session, macroName, macroParameters);
			return MacroInstanceTokenToString(instanceToken);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1718891111u, ULSCat.msoulscat_ACCSRV14_Data, ex, "Unhandled exception trying to run data macro '{0}'.", macroName);
			throw;
		}
	}

	internal Update[] UpdateLists(Collection<Update> updates, SPWeb web, UpdateListsOptions options)
	{
		return UpdateLists(updates, web, options, null, shouldTimeOut: false).Updates;
	}

	public UpdateListsResultInfo UpdateLists(Collection<Update> updates, UpdateListsOptions options, string macroToken)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		return UpdateLists(updates, contextWeb, options, macroToken, shouldTimeOut: true);
	}

	internal UpdateListsResultInfo UpdateLists(Collection<Update> updates, SPWeb web, UpdateListsOptions options, string macroToken, bool shouldTimeOut)
	{
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Expected O, but got Unknown
		if (updates == null)
		{
			throw new AccessWebServiceException(AccessServerMessageId.NullArgument, "Updates");
		}
		int num = 0;
		try
		{
			num = ServerSettings.GetApplication(web.Site).RecordsInTableMax;
		}
		catch (InvalidOperationException)
		{
			throw new AccessWebServiceException(StringManager.GetString(StringManager.StringId.Administration_ApplicationRetrieval_FailedToRetrieveAccessServiceApplication));
		}
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = utcNow + UpdateListsTimeThrottle;
		DataMacroInstanceToken dataMacroInstanceToken = (string.IsNullOrEmpty(macroToken) ? null : MacroInstanceTokenFromStringToken(macroToken));
		ULS.SendTraceTag(862663778u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "UpdateListsImpl.UpdateLists: ***** Start processing request. ***** Update Count: {0}, Mit: '{1}'. ", updates.Count, PrintDataMacroInstance(dataMacroInstanceToken));
		int num2 = 0;
		Update[] array = new Update[updates.Count];
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		bool flag = true;
		bool flag2 = (options & UpdateListsOptions.ReturnFieldsInResponse) == UpdateListsOptions.ReturnFieldsInResponse;
		bool flag3 = (options & UpdateListsOptions.TrackMacroState) == UpdateListsOptions.TrackMacroState;
		bool allowPartialUpdates = (options & UpdateListsOptions.AllowPartialUpdates) == UpdateListsOptions.AllowPartialUpdates;
		int num6;
		do
		{
			num6 = 0;
			List<Update> list = new List<Update>();
			foreach (Update update in updates)
			{
				ULS.SendTraceTag(1731426681u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateListsImpl.UpdateLists: *** Start update. Id = {0}. ***", update.Id);
				ListInfo listInfo = null;
				UpdateStatus updateStatus = UpdateStatus.Error;
				SPListItem val = null;
				if (update == null)
				{
					throw new AccessWebServiceException(AccessServerMessageId.NullArgument, "Updates.Update");
				}
				try
				{
					listInfo = SetUpListInfo(update, web, updates.Count);
					if (dataMacroInstanceToken != null && DateTime.UtcNow < dateTime)
					{
						DataMacroInstanceState dataMacroInstanceState = null;
						ULS.SendTraceTag(1731426682u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateListsImpl.UpdateLists: Polling status on datamacro '{0}'.", dataMacroInstanceToken.MacroInstanceId);
						try
						{
							bool flag4 = false;
							do
							{
								dataMacroInstanceState = DataMacroUIStateHelper.GetDataMacroState(dataMacroInstanceToken.SessionId, dataMacroInstanceToken.MacroInstanceId);
								flag4 = DateTime.UtcNow < dateTime && dataMacroInstanceState != null && dataMacroInstanceState.State == DataMacroState.Running;
								if (flag4)
								{
									Thread.Sleep(500);
								}
							}
							while (flag4);
						}
						catch (AccessServerSessionException ex2)
						{
							ULS.SendTraceTag(1731426864u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateListsImpl.UpdateLists: The sessioned used in the previous macroInstanceToken is timed out. {0}", ex2);
						}
						if (dataMacroInstanceState != null)
						{
							if (dataMacroInstanceState.State == DataMacroState.Running)
							{
								m_currentToken = dataMacroInstanceToken;
							}
							else
							{
								m_session = DataMacroUIStateHelper.PrepareSession(null, dataMacroInstanceToken.SessionId);
								m_currentToken = null;
							}
							ULS.SendTraceTag(1731426865u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateListsImpl.UpdateLists: Status of Datamacro '{0}' is '{1}'.", dataMacroInstanceToken.MacroInstanceId, dataMacroInstanceState.State);
						}
						else
						{
							ULS.SendTraceTag(1731426866u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "UpdateListsImpl.UpdateLists: Unable to obtain the status of Datamacro '{0}'. State is null.", dataMacroInstanceToken.MacroInstanceId);
						}
						dataMacroInstanceToken = null;
					}
					if (shouldTimeOut && DateTime.UtcNow > dateTime)
					{
						ULS.SendTraceTag(1731426867u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateListsImpl.UpdateLists: Update {0} is cancelled due to time out.", update.Id);
						updateStatus = UpdateStatus.Pending;
						throw new AccessWebServiceException();
					}
					if (listInfo.AfterEvents != AfterEvents.None && !listInfo.CannotStartAfterEvents)
					{
						try
						{
							m_session = DataMacroUIStateHelper.PrepareSession(m_session, (m_currentToken == null) ? null : m_currentToken.SessionId);
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(1731426868u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "Exception encountered when trying to obtain a live session. {{{0}}}.", ex3);
							listInfo.CannotStartAfterEvents = true;
						}
					}
					if (listInfo.CannotStartAfterEvents)
					{
						ULS.SendTraceTag(1731426869u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateListsImpl.UpdateLists: Update {0} is cancelled because datamacro cannot be started.", update.Id);
						updateStatus = UpdateStatus.Pending;
						throw new AccessWebServiceException();
					}
					string title = listInfo.List.Title;
					if (string.Equals(title, "UserInfo", StringComparison.Ordinal))
					{
						ULS.SendTraceTag(1664381542u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "UpdateListsImpl.UpdateLists: Attempting to update read-only User Information List.");
						throw new AccessWebServiceException(AccessServerMessageId.NotMemberOfRole);
					}
					if (HasUpdateIdConflict(update, listInfo))
					{
						ULS.SendTraceTag(1681011322u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "UpdateListsImpl.UpdateLists: Multiple updates on the same id '{0}'.", update.Id);
						throw new AccessWebServiceException(AccessServerMessageId.WebServiceUpdateIdConflict);
					}
					if (flag3 && listInfo.AfterEvents != AfterEvents.None)
					{
						MacroStartSettings macroStartSettings = new MacroStartSettings();
						macroStartSettings.AdsSessionId = m_session.SessionId;
						macroStartSettings.SetStartSettingsIntoContext(HttpContext.Current);
					}
					switch (update.Command)
					{
					case UpdateCommand.Update:
						try
						{
							val = listInfo.List.GetItemById(update.Id);
						}
						catch (ArgumentException ex4)
						{
							throw new SPException(ex4.Message, -2130575338);
						}
						updateStatus = PopulateAndUpdateItem(val, update, listInfo, allowPartialUpdates, flag3);
						break;
					case UpdateCommand.Insert:
						if (listInfo.ItemCount >= num && !MSysAso.Equals(listInfo.List))
						{
							ULS.SendTraceTag(1667985971u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateLists: Update denied because list {0} will exceed MaxRecordsInTable throttle. current size = {1}, limit = {2}", title, ((SPBaseCollection)listInfo.ListItems).Count, num);
							update.ErrorCode = -2147467259;
							update.ErrorMessage = StringManager.GetString(StringManager.StringId.MaxRecordsInTableExceeded, title);
							updateStatus = UpdateStatus.Error;
						}
						else
						{
							val = ((!update.HasPostponedFields) ? listInfo.ListItems.Add() : listInfo.List.GetItemById(update.Id));
							updateStatus = PopulateAndUpdateItem(val, update, listInfo, allowPartialUpdates, flag3);
						}
						break;
					case UpdateCommand.Delete:
						updateStatus = ProcessDelete(web, listInfo, update, flag3);
						break;
					default:
						throw new AccessWebServiceException(AccessServerMessageId.InvalidArgument, "Update.Command");
					}
				}
				catch (AccessWebServiceException ex5)
				{
					if (updateStatus != UpdateStatus.Pending)
					{
						updateStatus = UpdateStatus.Error;
						update.ErrorCode = -2147467259;
						update.ErrorMessage = ex5.Message;
					}
				}
				catch (SPException ex6)
				{
					SPException ex7 = ex6;
					updateStatus = UpdateStatus.Error;
					update.ErrorCode = ex7.ErrorCode;
					update.ErrorMessage = ((Exception)(object)ex7).Message;
					update.Exception = (Exception)(object)ex7;
				}
				catch (Exception ex8)
				{
					updateStatus = UpdateStatus.Error;
					update.ErrorCode = -2147467259;
					update.ErrorMessage = StringManager.GetString(StringManager.StringId.InternalError);
					if (ex8 is COMException ex9 && (ex9.ErrorCode == -2130575251 || ex9.ErrorCode == -2130575252))
					{
						ULS.SendTraceTag(5275777u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "UpdateListsImpl.UpdateLists: Canary validation exception.  Reason: {0}", (ex9.ErrorCode == -2130575252) ? "Timed out" : "Missing/Tampered");
					}
					else
					{
						ULS.SendExceptionTag(1731426870u, ULSCat.msoulscat_ACCSRV14_Publish, ex8, "UpdateListsImpl.UpdateLists: failed to update due to exception.");
					}
				}
				if (updateStatus != UpdateStatus.Error && updateStatus != UpdateStatus.Pending)
				{
					update.ErrorCode = 0;
					update.ErrorMessage = string.Empty;
					if (update.Command == UpdateCommand.Insert && val != null)
					{
						if (update.Id < 0)
						{
							listInfo.ClientIdToServerId.Add(update.Id, ((SPItem)val).ID);
						}
						update.Id = ((SPItem)val).ID;
						if (updateStatus == UpdateStatus.Completed)
						{
							listInfo.IncrementItemCount();
						}
					}
					else if (update.Command == UpdateCommand.Delete)
					{
						listInfo.DecrementItemCount();
						update.Fields = null;
					}
					if (!flag2)
					{
						update.Fields = null;
					}
				}
				switch (updateStatus)
				{
				case UpdateStatus.Completed:
					listInfo.SuccessfulUpdatesById.Add(update.Id, update);
					list.Add(update);
					num6++;
					break;
				case UpdateStatus.SomeFieldsUpdated:
					num6++;
					break;
				case UpdateStatus.Pending:
					update.ErrorMessage = StringManager.GetString(StringManager.StringId.MacroExecutionException_MacroLimitExceeded);
					update.ErrorCode = -2147483638;
					update.Fields = null;
					array[num2++] = update;
					num3++;
					list.Add(update);
					break;
				case UpdateStatus.Error:
				{
					bool flag5 = false;
					bool flag6 = false;
					switch (update.ErrorCode)
					{
					case -2130575339:
					case -2130575305:
						flag5 = HandleVersionConflict(listInfo, update);
						flag6 = true;
						break;
					case -2130575169:
						if (string.Equals(listInfo.List.Title, "MSysASO", StringComparison.Ordinal))
						{
							update.ErrorCode = -2147467259;
							update.ErrorMessage = StringManager.GetString(StringManager.StringId.MSysASO_NameTypeConflict);
						}
						break;
					case -2130575163:
					case -2130575162:
					case -2130575161:
					{
						Exception exception2 = update.Exception;
						SPListDataValidationException ex10 = (SPListDataValidationException)(object)((exception2 is SPListDataValidationException) ? exception2 : null);
						StringBuilder stringBuilder = new StringBuilder(64);
						stringBuilder.AppendLine();
						if (ex10.ItemFailure != null)
						{
							stringBuilder.AppendLine(ex10.ItemFailure.Message);
						}
						if (ex10.FieldFailures != null)
						{
							foreach (SPFailure fieldFailure in ex10.FieldFailures)
							{
								stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { fieldFailure.DisplayName, fieldFailure.Message });
								stringBuilder.AppendLine();
							}
						}
						update.ErrorMessage += stringBuilder.ToString();
						break;
					}
					case -2130575223:
					{
						if (DataMacrosHelper.TryGetExceptionFromCurrentContext(out var exception))
						{
							if (exception is MacroWorkflowLimitException || exception is AdsNotAvailableException)
							{
								update.ErrorCode = -2147483638;
								listInfo.CannotStartAfterEvents = true;
							}
							update.ErrorMessage = exception.Message;
						}
						break;
					}
					}
					ULS.SendTraceTag(1731276913u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "UpdateListsImpl.UpdateLists: Operation failed. Command: '{0}. ErrorCode: '{1}'. ErrorMessage: '{2}'. retryOnFailure: '{3}'. List Name: {4}. {{{5}}}", update.Command, update.ErrorCode, update.ErrorMessage, flag5, listInfo.List.Title, update.Exception);
					if (flag5)
					{
						num6++;
						if (flag)
						{
							num4++;
						}
						if (update.ErrorCode == 0)
						{
							update.ErrorCode = -2147467259;
							update.ErrorMessage = StringManager.GetString(StringManager.StringId.InternalError);
						}
						num5++;
					}
					else
					{
						if (!flag6 || !flag2)
						{
							update.Fields = null;
						}
						array[num2++] = update;
						num3++;
						list.Add(update);
					}
					break;
				}
				}
				dataMacroInstanceToken = m_currentToken;
				ULS.SendTraceTag(1731426871u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateListsImpl.UpdateLists: *** End update. Id = {0}. *** CurrentToken: '{1}'.", update.Id, PrintDataMacroInstance(m_currentToken));
			}
			flag = false;
			for (int num7 = list.Count - 1; num7 >= 0; num7--)
			{
				Update item = list[num7];
				updates.Remove(item);
			}
		}
		while (num6 > 0 && updates.Count > 0);
		foreach (ListInfo value in m_listIdToListInfo.Values)
		{
			if (flag2)
			{
				PopulateUpdatedFields(value);
			}
			value.SuccessfulUpdatesById.Values.CopyTo(array, num2);
			num2 += value.SuccessfulUpdatesById.Count;
		}
		foreach (Update update2 in updates)
		{
			if (update2.HasPostponedFields && update2.ErrorCode == 0)
			{
				SetInvalidLookupError(update2);
			}
			else
			{
				update2.Fields = null;
			}
			array[num2++] = update2;
		}
		ULS.SendTraceTag(862663779u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "UpdateLists completed. Duration: {0}. Updates: {1}, retries: {2}, retrieditems: {3}, errors: {4}", DateTime.UtcNow - utcNow, array.Length, num5, num4, num3);
		if (m_currentToken == null && m_session != null)
		{
			try
			{
				m_session.CloseSession();
			}
			catch (Exception ex11)
			{
				ULS.SendTraceTag(1731426872u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "UpdateListsImpl.UpdateLists: Encountered exception when closing the stored session. {{{0}}}", ex11);
			}
		}
		UpdateListsResultInfo result = new UpdateListsResultInfo(array, MacroInstanceTokenToString(m_currentToken));
		ULS.SendTraceTag(1731426873u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "UpdateListsImpl.UpdateLists: ***** Finished processing request. ***** Return mit: '{0}'.", PrintDataMacroInstance(m_currentToken));
		return result;
	}

	private static bool HasUpdateIdConflict(Update update, ListInfo listInfo)
	{
		UpdateCommand command = update.Command;
		if (command == UpdateCommand.Insert)
		{
			return listInfo.ClientIdToServerId.ContainsKey(update.Id);
		}
		return listInfo.SuccessfulUpdatesById.ContainsKey(update.Id);
	}

	private UpdateStatus ProcessDelete(SPWeb web, ListInfo listInfo, Update update, bool trackMacroState)
	{
		FieldValue[] fields = update.Fields;
		if (fields.Length < 1 || !string.Equals(fields[0].FieldName, "owshiddenversion", StringComparison.OrdinalIgnoreCase))
		{
			update.ErrorCode = -2147467259;
			update.ErrorMessage = StringManager.GetString(StringManager.StringId.AccessArgumentException_InvalidArgument, "Update.Fields");
			return UpdateStatus.Error;
		}
		string macroInstanceId = DataMacrosHelper.PrepareForAfterEvent(listInfo.AfterEvents, AfterEvents.AfterDelete, listInfo.List.Title, update.Id);
		string value = fields[0].Value;
		string markup = web.ProcessBatchData(string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch OnError=\"return\"><Method><SetList>{0}</SetList><SetVar Name=\"ID\">{1}</SetVar><SetVar Name=\"Cmd\">{2}</SetVar><SetVar Name=\"owshiddenversion\">{3}</SetVar></Method></Batch>", update.ListName, update.Id, "Delete", value));
		using (XmlReader xmlReader = XmlUtilities.CreateXmlReader(markup, null, validate: false))
		{
			try
			{
				while (xmlReader.Read())
				{
					if (xmlReader.IsStartElement() && xmlReader.Name.Equals("Result"))
					{
						string attribute = xmlReader.GetAttribute("Code");
						int result = 0;
						int.TryParse(attribute, out result);
						if (result != 0)
						{
							update.ErrorCode = result;
							xmlReader.Read();
							update.ErrorMessage = xmlReader.ReadString();
							DataMacrosHelper.OnAfterEventFailure(macroInstanceId);
							return UpdateStatus.Error;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1681011504u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "UpdateListsImpl.ProcessDelete: caught exception while reading ProcessBatchData result. {0}", ex);
				throw new AccessWebServiceException();
			}
		}
		if (trackMacroState)
		{
			TrackMacroState(macroInstanceId);
		}
		return UpdateStatus.Completed;
	}

	private static string MacroInstanceTokenToString(DataMacroInstanceToken instanceToken)
	{
		if (instanceToken == null)
		{
			return null;
		}
		string empty = string.Empty;
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, instanceToken);
		return Convert.ToBase64String(memoryStream.GetBuffer());
	}

	private static DataMacroInstanceToken MacroInstanceTokenFromStringToken(string token)
	{
		if (string.IsNullOrEmpty(token))
		{
			ULS.SendTraceTag(1698000228u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "String token from passed by Client to GetMacroState must not be null or empty string.");
			throw new AccessWebServiceException(AccessServerMessageId.NullArgument, "token");
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<DataMacroInstanceToken>("DataMacroInstanceToken Deserialization");
		using MemoryStream serializationStream = new MemoryStream(Convert.FromBase64String(token));
		Type[] allowList = new Type[2]
		{
			typeof(DataMacroInstanceToken),
			typeof(string)
		};
		if (!Microsoft.Office.Server.Security.SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(serializationStream, allowList, allowAllEnums: false, null, "MacroInstanceTokenFromStringToken"))
		{
			throw new AccessWebServiceException(AccessServerMessageId.InternalError);
		}
		object obj = binaryFormatter.Deserialize(serializationStream);
		return obj as DataMacroInstanceToken;
	}

	private static bool HandleVersionConflict(ListInfo listInfo, Update update)
	{
		//IL_0029: Expected O, but got Unknown
		//IL_0151: Expected O, but got Unknown
		if (listInfo == null || listInfo.List == null)
		{
			update.Fields = null;
			return false;
		}
		SPListItem itemById;
		try
		{
			itemById = listInfo.List.GetItemById(update.Id);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			update.Fields = null;
			ULS.SendTraceTag(946697527u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "UpdateListsImpl.HandleVersionConflict: Unable to retrieve the list item that caused the conflict: {0}", ex2);
			return false;
		}
		if (MSysAso.Equals(listInfo.List))
		{
			try
			{
				Dictionary<string, FieldValue> dictionary = update.Fields.ToDictionary((FieldValue fieldValue) => fieldValue.FieldName);
				int num = Convert.ToInt32(((SPItem)itemById)["Revision"], CultureInfo.InvariantCulture);
				int num2 = Convert.ToInt32(dictionary["Revision"].Value, CultureInfo.InvariantCulture);
				if (num2 == num + 1)
				{
					string value = dictionary["owshiddenversion"].Value;
					string text = ((SPItem)itemById)["owshiddenversion"].ToString();
					dictionary["owshiddenversion"].Value = text;
					ULS.SendTraceTag(1681209445u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateLists.HandleVersionConflict: Detected server generated save conflict. client owshiddenverion = {0}, server owshiddenversion = {1}, item name = {2}. ", value, text, dictionary["Title"].Value);
					return true;
				}
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendExceptionTag(1681209446u, ULSCat.msoulscat_ACCSRV14_Publish, (Exception)(object)ex4, "UpdateLists.HandleVersionConflict: Unable to resolve MSysASO conflict");
			}
		}
		FieldValue[] array = new FieldValue[listInfo.ClientFieldsToType.Count];
		int num3 = 0;
		foreach (string key in listInfo.ClientFieldsToType.Keys)
		{
			object newValue = ((SPItem)itemById)[key];
			string newValueString = GetNewValueString(newValue);
			array[num3++] = new FieldValue(key, newValueString);
		}
		update.Fields = array;
		return false;
	}

	private static void PopulateUpdatedItemFields(SPListItem item, ListInfo listInfo)
	{
		Update update = listInfo.SuccessfulUpdatesById[((SPItem)item).ID];
		try
		{
			switch (update.Command)
			{
			case UpdateCommand.Insert:
			{
				List<FieldValue> list = new List<FieldValue>(listInfo.ClientFieldsToType.Count);
				foreach (string key in listInfo.ClientFieldsToType.Keys)
				{
					object newValue2 = ((SPItem)item)[key];
					string newValueString2 = GetNewValueString(newValue2);
					list.Add(new FieldValue(key, newValueString2));
				}
				update.Fields = list.ToArray();
				break;
			}
			case UpdateCommand.Update:
			{
				List<FieldValue> list = new List<FieldValue>(update.Fields.Length);
				foreach (string key2 in listInfo.ClientFieldsToType.Keys)
				{
					object newValue = ((SPItem)item)[key2];
					object oldValue = update.OldFieldValues[key2];
					if (AlwaysReturnFields.Contains(key2) || FieldValueChanged(newValue, oldValue))
					{
						string newValueString = GetNewValueString(newValue);
						list.Add(new FieldValue(key2, newValueString));
					}
				}
				update.Fields = list.ToArray();
				break;
			}
			case UpdateCommand.Delete:
				update.Fields = new FieldValue[0];
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684956211u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "UpdateListsImpl.PopulateUpdatedItemFields: update {0} failed.", update.Id);
			update.ErrorCode = -2147467259;
			update.ErrorMessage = StringManager.GetString(StringManager.StringId.InternalError);
			update.Fields = new FieldValue[0];
		}
	}

	private static string GetNewValueString(object newValue)
	{
		string result = string.Empty;
		if (newValue != null)
		{
			result = Convert.ToString(newValue, CultureInfo.InvariantCulture);
		}
		return result;
	}

	private static bool FieldValueChanged(object newValue, object oldValue)
	{
		if (newValue != null)
		{
			return !newValue.Equals(oldValue);
		}
		return oldValue != null;
	}

	private static void PopulateUpdatedFields(ListInfo listInfo)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		if (listInfo.SuccessfulUpdatesById.Count <= 0)
		{
			return;
		}
		int num = listInfo.SuccessfulUpdatesById.Keys.Count;
		int num2 = 0;
		List<int> list = new List<int>(listInfo.SuccessfulUpdatesById.Keys);
		string viewFields = listInfo.GetViewFields();
		do
		{
			int num3 = Math.Min(50, num);
			CamlBuilder camlBuilder = new CamlBuilder();
			camlBuilder.WriteBeginWhere();
			camlBuilder.WriteIdListQuery(list.GetRange(num2, num3));
			camlBuilder.WriteEndWhere();
			SPQuery val = new SPQuery();
			val.Query = camlBuilder.ToString();
			val.ViewFields = viewFields;
			SPListItemCollection items = listInfo.List.GetItems(val);
			if (items != null)
			{
				for (int i = 0; i < ((SPBaseCollection)items).Count; i++)
				{
					PopulateUpdatedItemFields(items[i], listInfo);
				}
			}
			num -= num3;
			num2 += num3;
		}
		while (num > 0);
	}

	private static void SetListItem(SPListItem item, SPFieldCollection fields, FieldValue fieldValue)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between I4 and Unknown
		SPField field;
		try
		{
			field = fields.GetField(fieldValue.FieldName);
		}
		catch (ArgumentException ex)
		{
			throw new SPException(ex.Message, -2130575340);
		}
		if (AllowFieldUpdate(field))
		{
			if (4 == (int)field.Type && fieldValue.Value != null && fieldValue.Value.Length == 0)
			{
				fieldValue.Value = null;
			}
			((SPItem)item)[fieldValue.FieldName] = fieldValue.Value;
		}
	}

	private static bool AllowFieldUpdate(SPField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)field.Type != 5)
		{
			return (int)field.Type != 17;
		}
		return false;
	}

	private static void SetInvalidLookupError(Update update)
	{
		update.ErrorCode = -2130575331;
		update.ErrorMessage = StringManager.GetString(StringManager.StringId.InvalidLookUpField);
	}

	private static string PrintDataMacroInstance(DataMacroInstanceToken token)
	{
		if (token != null)
		{
			return "MacroId: '" + token.MacroInstanceId + "', SessionId: '" + token.SessionId + "'.";
		}
		return null;
	}

	private void TrackMacroState(string macroInstanceId)
	{
		if (!string.IsNullOrEmpty(macroInstanceId))
		{
			MacroStartSettings currentSettings = MacroStartSettings.CurrentSettings;
			if (currentSettings != null && m_session.SessionId != currentSettings.AdsSessionId)
			{
				m_currentToken = new DataMacroInstanceToken(currentSettings.AdsSessionId, macroInstanceId);
			}
			else
			{
				m_currentToken = new DataMacroInstanceToken(m_session.SessionId, macroInstanceId);
			}
			ULS.SendTraceTag(1731426914u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateListsImpl.TrackMacroState: currentToken is set to: '{0}'.", PrintDataMacroInstance(m_currentToken));
		}
		else
		{
			ULS.SendTraceTag(1731426915u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "UpdateListsImpl.TrackMacroState: currentToken is set to null.");
			m_currentToken = null;
		}
	}

	private UpdateStatus PopulateAndUpdateItem(SPListItem item, Update update, ListInfo listInfo, bool allowPartialUpdates, bool trackMacroState)
	{
		UpdateStatus updateStatus = PopulateFields(item, update, listInfo, allowPartialUpdates);
		if (updateStatus == UpdateStatus.Completed || updateStatus == UpdateStatus.SomeFieldsUpdated)
		{
			string macroInstanceId = null;
			try
			{
				macroInstanceId = DataMacrosHelper.PrepareForAfterEvent(listInfo.AfterEvents, (update.Command == UpdateCommand.Insert) ? AfterEvents.AfterInsert : AfterEvents.AfterUpdate, listInfo.List.Title, (update.Command == UpdateCommand.Insert) ? (-1) : update.Id);
				((SPItem)item).Update();
			}
			catch
			{
				DataMacrosHelper.OnAfterEventFailure(macroInstanceId);
				throw;
			}
			if (trackMacroState)
			{
				TrackMacroState(macroInstanceId);
			}
		}
		return updateStatus;
	}

	private UpdateStatus PopulateFields(SPListItem item, Update update, ListInfo listInfo, bool allowPartialUpdates)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		bool flag = false;
		if (update.Command == UpdateCommand.Update)
		{
			update.OldFieldValues = new Dictionary<string, object>(listInfo.ClientFieldsToType.Count);
			foreach (string key in listInfo.ClientFieldsToType.Keys)
			{
				object value = ((SPItem)item)[key];
				update.OldFieldValues.Add(key, value);
			}
		}
		if (listInfo.HasLookups)
		{
			List<FieldValue> list = null;
			bool hasPostponedFields = update.HasPostponedFields;
			IEnumerable<FieldValue> enumerable;
			if (hasPostponedFields)
			{
				enumerable = update.PostponedFields;
				list = new List<FieldValue>(update.PostponedFields.Count);
			}
			else
			{
				enumerable = update.Fields;
			}
			foreach (FieldValue item2 in enumerable)
			{
				string value2 = item2.Value;
				if (!string.IsNullOrEmpty(value2) && listInfo.FieldNameToListInfoLookup.TryGetValue(item2.FieldName, out var value3))
				{
					bool flag2 = false;
					ListInfo listInfoFromCache = GetListInfoFromCache(value3);
					SPFieldLookupValueCollection val = new SPFieldLookupValueCollection(value2);
					foreach (SPFieldLookupValue item3 in (List<SPFieldLookupValue>)(object)val)
					{
						int lookupId = item3.LookupId;
						if (lookupId < 0)
						{
							if (listInfoFromCache == null || !listInfoFromCache.ClientIdToServerId.TryGetValue(lookupId, out var value4))
							{
								if (allowPartialUpdates)
								{
									flag2 = true;
									break;
								}
								SetInvalidLookupError(update);
								return UpdateStatus.Error;
							}
							item3.LookupId = value4;
						}
						item2.Value = ((object)val).ToString();
					}
					if (flag2)
					{
						if (!hasPostponedFields)
						{
							if (update.PostponedFields == null)
							{
								update.PostponedFields = new List<FieldValue>(update.Fields.Length);
							}
							update.PostponedFields.Add(item2);
						}
						continue;
					}
					if (hasPostponedFields)
					{
						list.Add(item2);
					}
				}
				SetListItem(item, listInfo.List.Fields, item2);
				flag = true;
			}
			if (hasPostponedFields)
			{
				foreach (FieldValue item4 in list)
				{
					update.PostponedFields.Remove(item4);
				}
			}
		}
		else
		{
			for (int i = 0; i < update.Fields.Length; i++)
			{
				SetListItem(item, listInfo.List.Fields, update.Fields[i]);
			}
			flag = true;
		}
		if (update.Attachments != null)
		{
			SPAttachmentCollection attachments = item.Attachments;
			Attachment[] attachments2 = update.Attachments;
			foreach (Attachment attachment in attachments2)
			{
				attachments.Add(attachment.Name, attachment.Data);
			}
			flag = true;
		}
		if (flag)
		{
			if (!update.HasPostponedFields)
			{
				return UpdateStatus.Completed;
			}
			return UpdateStatus.SomeFieldsUpdated;
		}
		return UpdateStatus.NoFieldsUpdated;
	}

	private ListInfo GetListInfoFromCache(string listName)
	{
		if (!m_listNameToListId.TryGetValue(listName, out var value))
		{
			return null;
		}
		return GetListInfoFromCache(value);
	}

	private ListInfo GetListInfoFromCache(Guid listId)
	{
		if (!m_listIdToListInfo.TryGetValue(listId, out var value))
		{
			return null;
		}
		return value;
	}

	private ListInfo SetUpListInfo(Update update, SPWeb web, int updateCount)
	{
		string listName = update.ListName;
		ListInfo listInfo;
		SPList val;
		try
		{
			Guid guid = new Guid(listName);
			listInfo = GetListInfoFromCache(guid);
			val = ((listInfo != null) ? null : web.Lists[guid]);
		}
		catch (FormatException)
		{
			listInfo = GetListInfoFromCache(listName);
			val = ((listInfo != null) ? null : web.Lists[listName]);
		}
		if (listInfo == null && val != null)
		{
			listInfo = new ListInfo(val, updateCount);
			Guid guid = listInfo.List.ID;
			listName = listInfo.List.Title;
			m_listNameToListId.Add(listName, guid);
			m_listIdToListInfo.Add(guid, listInfo);
		}
		return listInfo;
	}
}
