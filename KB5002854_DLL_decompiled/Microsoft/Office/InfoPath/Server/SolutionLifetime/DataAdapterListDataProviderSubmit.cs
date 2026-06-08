using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterListDataProviderSubmit : DataAdapterListDataProvider
{
	internal class SubmitErrorEntry
	{
		private int _itemId;

		private string _itemTitle;

		private Exception _submitException;

		internal int ItemId => _itemId;

		internal string ItemTitle => _itemTitle;

		internal Exception SubmitException => _submitException;

		internal SubmitErrorEntry(int itemId, string itemTitle, Exception exception)
		{
			_itemId = itemId;
			_itemTitle = itemTitle;
			_submitException = exception;
		}
	}

	public override DataAdapterKind Kind => DataAdapterKind.Submit;

	internal DataAdapterListDataProviderSubmit()
	{
	}

	internal DataAdapterListDataProviderSubmit(string name)
	{
		OverrideName(name);
	}

	internal DataAdapterListDataProviderSubmit(Solution solution, EnhancedBinaryReader reader)
		: this()
	{
		_solution = solution;
		Deserialize(reader);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterListDataProviderSubmit(this, document);
	}

	internal void Execute(ListProviderQueryInformation _queryInformation, Document document, XPathNavigator dataFields)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SPWeb val = SiteAndWebCache.Fetch().EnsureWeb(_queryInformation.AbsoluteWebUrl);
		SPList list = val.Lists[_queryInformation.ListId];
		ExecuteInternal(list, _queryInformation.ContentTypeId, _queryInformation.RootFolder, document, dataFields);
	}

	internal void Execute(string siteUrl, Guid listId, SPContentTypeId contentTypeId, Document document, XPathNavigator dataFields)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		bool isUrlSetThroughOM = true;
		if (string.IsNullOrEmpty(siteUrl))
		{
			siteUrl = base.SiteUrl;
			isUrlSetThroughOM = false;
		}
		string domainSafeUrl = DataAdapterUtil.GetDomainSafeUrl(this, document, siteUrl, isDcl: false);
		using WebHolder webHolder = new WebHolder();
		SPList list = GetList(webHolder, impersonatedIdentity: false, document, domainSafeUrl, isUrlSetThroughOM, listId);
		if (contentTypeId == SPContentTypeId.Empty)
		{
			contentTypeId = base.ContentTypeId;
		}
		ExecuteInternal(list, contentTypeId, null, document, dataFields);
	}

	private void ExecuteInternal(SPList list, SPContentTypeId contentTypeId, string folderServerRelativeUrl, Document document, XPathNavigator dataFields)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			List<SubmitErrorEntry> list2 = new List<SubmitErrorEntry>();
			Canary.CheckCanaryPassedValidation(document);
			CheckSchema(list, contentTypeId, out var _, out var existingFields);
			XPathNodeIterator xPathNodeIterator = dataFields.Select("*[local-name()='SharePointListItem_RW']");
			using (new AllowUnsafeUpdatesOnWeb(list.ParentWeb, allowUnsafeUpdates: true))
			{
				Dictionary<string, TrackingStatus> dictionary = new Dictionary<string, TrackingStatus>(StringComparer.OrdinalIgnoreCase);
				int count = xPathNodeIterator.Count;
				bool flag = count == 1;
				CollectTrackingInformation(dataFields, dictionary);
				if (dictionary.Count == 0 && count != 1 && !document.Dirty)
				{
					ULS.SendTraceTag(1831942521u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "There are no changes in the document. Failing submit.");
					DataAdapterException ex = CreateNoChangesException();
					throw ex;
				}
				RemoveItemsLocal(list, dictionary, list2);
				foreach (XPathNavigator item in xPathNodeIterator)
				{
					SPListItem val = null;
					InfoPathNodeMetadata metadata = DataAdapterListDataProvider.GetMetadata(item);
					XPathNavigator xPathNavigator2 = item.SelectSingleNode("*[local-name()='ID']");
					if (xPathNavigator2 == null)
					{
						ULS.ShipAssertTag(1831942522u, ULSCat.msoulscat_formservices_runtime_dataconnections, false, "ID field is missing from an item - solution is invalid...");
						continue;
					}
					string value = xPathNavigator2.Value;
					if (metadata.TryGetListItemVersion(out var itemId, out var version))
					{
						string text = itemId.ToString(CultureInfo.InvariantCulture);
						if (!string.Equals(value, text, StringComparison.Ordinal))
						{
							list2.Add(new SubmitErrorEntry(itemId, GetItemTitle(item), new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericWarning)));
							continue;
						}
						if (!flag && (!dictionary.TryGetValue(text, out var value2) || value2 != TrackingStatus.Modified))
						{
							continue;
						}
						try
						{
							val = list.GetItemById(itemId);
						}
						catch (ArgumentException)
						{
						}
						if (val == null)
						{
							ULS.SendTraceTag(1831952689u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Item with ID={0} not found in list {1}", itemId, list.Title);
							DataAdapterException exception = CreateItemDeletedException();
							list2.Add(new SubmitErrorEntry(itemId, GetItemTitle(item), exception));
							continue;
						}
						((SPItem)val)["owshiddenversion"] = version;
					}
					else
					{
						val = ((!string.IsNullOrEmpty(folderServerRelativeUrl)) ? list.AddItem(folderServerRelativeUrl, (SPFileSystemObjectType)0) : list.AddItem());
						if (contentTypeId != SPContentTypeId.Empty)
						{
							((SPItem)val)["ContentTypeId"] = base.ContentTypeId;
						}
					}
					UpdateListItemFromXmlLocal(document, item, val, existingFields, list2);
				}
				if (list2.Count != 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
					bool writeToSystemEventLog = false;
					foreach (SubmitErrorEntry item2 in list2)
					{
						if (item2.ItemId != 0)
						{
							dictionary2.Add(item2.ItemId, item2.ItemId);
						}
						if (count > 1)
						{
							InfoPathResourceManager.Ids eid = (string.IsNullOrEmpty(item2.ItemTitle) ? InfoPathResourceManager.Ids.DataAdapterListItemSubmitFailureId : InfoPathResourceManager.Ids.DataAdapterListItemSubmitFailureIdAndTitle);
							stringBuilder.AppendFormat(InfoPathResourceManager.GetString(eid), item2.ItemId, item2.ItemTitle);
							stringBuilder.AppendLine();
						}
						if (IsFieldValidationException(item2.SubmitException))
						{
							AppendFiledValidationInformation(stringBuilder, item2);
						}
						else
						{
							stringBuilder.Append(item2.SubmitException.Message);
							writeToSystemEventLog = true;
						}
						stringBuilder.Append("\n");
					}
					string text2 = string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterSubmitFailed, InfoPathResourceManager.Conversion.ConvertToManaged)) + "\n" + stringBuilder.ToString();
					DataAdapterException ex3 = new DataAdapterException(this, DataAdapterExceptionType.UseSubmitErrorMessage, null, text2);
					ex3.SafeUserMessage = text2;
					ex3.WriteToSystemEventLog = writeToSystemEventLog;
					RemoveTrackingInformation(dataFields, dictionary2);
					throw ex3;
				}
				if (string.IsNullOrEmpty(base.DataObjectName))
				{
					RemoveTrackingInformation(dataFields);
					document.Dirty = false;
				}
				document.WasSavedOrSubmitted = true;
			}
		}
	}

	private static string GetItemTitle(XPathNavigator itemFields)
	{
		XPathNavigator xPathNavigator = itemFields.SelectSingleNode("*[local-name()='Title']");
		return (xPathNavigator == null) ? string.Empty : xPathNavigator.Value;
	}

	private static void AppendFiledValidationInformation(StringBuilder submitErrorMessage, SubmitErrorEntry errorEntry)
	{
		submitErrorMessage.Append(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterListItemFieldsTypeMismatch));
		Exception submitException = errorEntry.SubmitException;
		SPListDataValidationException ex = (SPListDataValidationException)(object)((submitException is SPListDataValidationException) ? submitException : null);
		if (ex != null)
		{
			if (ex.ItemFailure != null)
			{
				submitErrorMessage.Append("\n");
				submitErrorMessage.Append(ex.ItemFailure.Message);
			}
			if (ex.FieldFailures == null)
			{
				return;
			}
			{
				foreach (SPFailure fieldFailure in ex.FieldFailures)
				{
					submitErrorMessage.Append("\n");
					submitErrorMessage.AppendFormat(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterListItemFieldsValidationMessage), fieldFailure.Name, fieldFailure.Message);
				}
				return;
			}
		}
		submitErrorMessage.Append("\n");
		submitErrorMessage.Append(errorEntry.SubmitException.Message);
	}

	private static void MarkNewlyAddedFilesAsServerFiles(XPathNavigator itemFields, SPListItem listItem)
	{
		XPathNavigator xPathNavigator = itemFields.SelectSingleNode("*[local-name()='Attachments']");
		if (xPathNavigator == null)
		{
			return;
		}
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("attachmentURL");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string value = item.Value;
			string fileName = Path.GetFileName(value);
			InfoPathNodeMetadata infoPathNodeMetadata = ((!(item is IInfoPathNodeMetadata infoPathNodeMetadata2)) ? null : infoPathNodeMetadata2.Metadata);
			if (infoPathNodeMetadata != null && !infoPathNodeMetadata.SPFileAttachmentIsServerUrl)
			{
				infoPathNodeMetadata.SPFileAttachmentIsServerUrl = true;
				infoPathNodeMetadata.SPFileAttachmentSessionStateKey = null;
				if (!string.IsNullOrEmpty(fileName))
				{
					string value2 = Path.Combine(listItem.Attachments.UrlPrefix, fileName);
					item.SetValue(value2);
				}
			}
		}
	}

	private void UpdateListItemFromXmlLocal(Document document, XPathNavigator itemFields, SPListItem listItem, Dictionary<string, SolutionToListFieldMapping> existingFields, List<SubmitErrorEntry> submitFailures)
	{
		//IL_00a3: Expected O, but got Unknown
		bool flag = ((SPItem)listItem).ID == 0;
		foreach (ListField listField in base.ListFields)
		{
			XPathNavigator nodeByField = listField.GetNodeByField(itemFields);
			if (existingFields != null && existingFields[listField.FieldInternalName].SharePointFieldInfo == null)
			{
				if (nodeByField == null)
				{
				}
			}
			else if (nodeByField == null)
			{
				ULS.SendTraceTag(1831952692u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field list {0} re-added while we were editing an item...", listField.FieldInternalName);
			}
			else
			{
				listField.SetPropertyFromXml(listItem, nodeByField, document);
			}
		}
		try
		{
			((SPItem)listItem).Update();
		}
		catch (SPException ex)
		{
			SPException exception = ex;
			submitFailures.Add(new SubmitErrorEntry(((SPItem)listItem).ID, GetItemTitle(itemFields), (Exception)(object)exception));
			return;
		}
		catch (PathTooLongException ex2)
		{
			document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileAttachmentSubmitPathTooLongError));
			ULS.SendTraceTag(1831952693u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, ex2.Message);
			return;
		}
		catch (UnauthorizedAccessException innerException)
		{
			submitFailures.Add(new SubmitErrorEntry((!flag) ? ((SPItem)listItem).ID : 0, GetItemTitle(itemFields), new InfoPathLocalizedException(InfoPathResourceManager.Ids.DataConnectionSubmitSPListAccessDenied, innerException)));
			return;
		}
		if (flag)
		{
			bool dirty = document.Dirty;
			XPathNavigator editableNode = itemFields.SelectSingleNode("*[local-name()='ID']");
			EventChange.SetValue(editableNode, ((SPItem)listItem).ID.ToString(CultureInfo.InvariantCulture));
			if (!dirty)
			{
				document.Dirty = false;
			}
		}
		InfoPathNodeMetadata metadata = DataAdapterListDataProvider.GetMetadata(itemFields);
		try
		{
			int version = int.Parse(((SPItem)listItem)["owshiddenversion"].ToString(), CultureInfo.InvariantCulture);
			metadata.SetListItemVersion(((SPItem)listItem).ID, version);
		}
		catch (UnauthorizedAccessException)
		{
			if (HttpContext.Current == null || HttpContext.Current.User == null || HttpContext.Current.User.Identity == null || HttpContext.Current.User.Identity.IsAuthenticated)
			{
				throw;
			}
		}
		MarkNewlyAddedFilesAsServerFiles(itemFields, listItem);
	}

	private void RemoveItemsLocal(SPList list, Dictionary<string, TrackingStatus> modifiedIds, List<SubmitErrorEntry> submitFailures)
	{
		bool recycleBinEnabled = list.ParentWeb.RecycleBinEnabled;
		foreach (KeyValuePair<string, TrackingStatus> modifiedId in modifiedIds)
		{
			if (modifiedId.Value != TrackingStatus.Deleted)
			{
				continue;
			}
			if (int.TryParse(modifiedId.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				SPListItem val = null;
				try
				{
					val = list.GetItemById(result);
				}
				catch (ArgumentException)
				{
				}
				if (val == null)
				{
					continue;
				}
				try
				{
					ULS.SendTraceTag(1831952694u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Deleting item {0} from list {1} using recycleBin:{2}", result, list.Title, recycleBinEnabled);
					if (recycleBinEnabled)
					{
						val.Recycle();
					}
					else
					{
						((SPItem)val).Delete();
					}
				}
				catch (UnauthorizedAccessException innerException)
				{
					submitFailures.Add(new SubmitErrorEntry(((SPItem)val).ID, val.Title, new InfoPathLocalizedException(InfoPathResourceManager.Ids.DataConnectionSubmitSPListAccessDenied, innerException)));
				}
			}
			else
			{
				ULS.SendTraceTag(1831952696u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Submt - invalid itemId = {0} for list {1} (solution: {2})", modifiedId.Key, list.Title, _solution.Information.SolutionId.DisplayValue);
			}
		}
	}

	private DataAdapterException CreateNoChangesException()
	{
		return new DataAdapterException(this, DataAdapterExceptionType.UserReadable, null, InfoPathResourceManager.Ids.DataAdapterSubmitFailed, InfoPathResourceManager.Ids.DataAdapterListItemSubmitNoChanges);
	}

	private DataAdapterException CreateItemDeletedException()
	{
		return new DataAdapterException(this, DataAdapterExceptionType.UserReadable, null, InfoPathResourceManager.Ids.DataAdapterListItemSubmitToDeletedItem);
	}

	private static bool IsFieldValidationException(Exception exception)
	{
		SPException ex = (SPException)(object)((exception is SPException) ? exception : null);
		if (ex != null && ((ex.ErrorCode >= -2130575336 && ex.ErrorCode <= -2130575327) || ex.ErrorCode == -2130575161 || ex.ErrorCode == -2130575162 || ex.ErrorCode == -2130575163 || ex.ErrorCode == -2130575169))
		{
			return true;
		}
		return false;
	}
}
