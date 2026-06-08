using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.Services.ContentIntegrationEngine;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal sealed class AzureFeedingItem
{
	public enum OperationType
	{
		Insert,
		Delete,
		Update,
		OrphanDelete
	}

	internal string UniqueIdentifier => $"{TenantId}/{CallbackHref}";

	internal Callback Callback { get; set; }

	internal Guid TenantId { get; private set; }

	internal string CallbackHref { get; private set; }

	internal OperationType Type { get; private set; }

	internal Guid CorrelationId { get; private set; }

	internal long DocumentId { get; private set; }

	internal Guid SsaId { get; private set; }

	internal uint IndexSystem { get; private set; }

	internal long SequenceId { get; set; }

	internal DateTime? Received { get; set; }

	internal string Content { get; private set; }

	internal string Encryption { get; private set; }

	internal long Version { get; private set; }

	internal int Priority { get; private set; }

	internal char Origin { get; private set; }

	internal AzureFeedingStatus Status { get; set; }

	internal string TargetContentFarm { get; private set; }

	internal string IndexType { get; private set; }

	internal string IndexName { get; private set; }

	internal string ClientId { get; private set; }

	public string UpdateGroup { get; set; }

	internal bool Reencrypted { get; private set; }

	internal bool HideFromAnalytics { get; private set; }

	internal string SiteCollectionId { get; set; }

	internal string WebId { get; set; }

	internal string ListId { get; set; }

	internal string UniqueId { get; set; }

	internal bool AclMapped { get; private set; }

	internal DateTime Deadline { get; private set; }

	internal string GroupId { get; private set; }

	internal string CustomPayload { get; private set; }

	public bool? IsModernGroup { get; set; }

	public string GeoLocation { get; set; }

	internal bool IsThrottled
	{
		get
		{
			if (Status != null && Status.Status == AzureFeedingStatus.StatusType.Failure)
			{
				return Status.FailureType == AzureFeedingStatus.FailureTypeEnum.Throttled;
			}
			return false;
		}
	}

	public AzureFeedingItem(OperationType type, Guid tenantId, string callbackHref, Guid correlationId, uint indexSystem, long documentId, string content, string encryption, long version, int priority, char origin, Guid ssaId, string targetContentFarm, string indexType, string indexName, string clientId, string updateGroup, bool hideFromAnalytics, string siteCollectionId, string webId, string listId, string uniqueId, DateTime deadline, string groupId = null, string customPayload = null, bool? isModernGroup = null, string geoLocation = null)
	{
		Priority = priority;
		Version = version;
		if ((string.IsNullOrEmpty(encryption) && !string.IsNullOrEmpty(content)) || (!string.IsNullOrEmpty(encryption) && string.IsNullOrEmpty(content)))
		{
			throw new ArgumentException("Encryption and content should be always specified together or not specified at all");
		}
		Content = content;
		Encryption = encryption;
		Reencrypted = false;
		AclMapped = false;
		DocumentId = documentId;
		IndexSystem = indexSystem;
		CorrelationId = correlationId;
		CallbackHref = callbackHref;
		TenantId = tenantId;
		SsaId = ssaId;
		Origin = origin;
		Type = type;
		TargetContentFarm = targetContentFarm;
		IndexType = indexType;
		IndexName = indexName;
		ClientId = clientId;
		UpdateGroup = updateGroup;
		HideFromAnalytics = hideFromAnalytics;
		SiteCollectionId = siteCollectionId;
		WebId = webId;
		ListId = listId;
		UniqueId = uniqueId;
		Deadline = deadline;
		GroupId = groupId;
		CustomPayload = customPayload;
		IsModernGroup = isModernGroup;
		GeoLocation = geoLocation;
	}

	internal FeedingDocument ToFeedingDocument()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		FeedingDocument val = new FeedingDocument();
		val.AddGuidField("tenantId", (Guid?)TenantId);
		val.AddGuidField("correlationId", (Guid?)CorrelationId);
		val.AddLongField("documentId", (long?)DocumentId);
		val.AddStringField("operationCode", Type.ToString());
		val.AddGuidField("SSAID", (Guid?)SsaId);
		val.AddStringField("indexName", IndexName);
		val.AddStringField("indexType", IndexType);
		val.AddStringField("clientId", ClientId);
		val.AddStringField("updateGroup", UpdateGroup);
		val.AddBooleanField("hideFromAnalytics", (bool?)HideFromAnalytics);
		val.AddStringField("siteCollectionId", SiteCollectionId);
		val.AddStringField("webId", WebId);
		val.AddStringField("listId", ListId);
		val.AddStringField("uniqueId", UniqueId);
		bool value = IsExternalContent();
		val.AddBooleanField("IsExternalContent", (bool?)value);
		bool value2 = IsGraphIndexUpdate();
		val.AddBooleanField("IsGraphIndexUpdate", (bool?)value2);
		if (Content != null)
		{
			val.AddBlobField("binaryContent", Encoding.UTF8.GetBytes(TryToNormalizeString(Content)));
		}
		if (!string.IsNullOrEmpty(CustomPayload))
		{
			val.AddStringField("tws_ContentSignatureForSearchAlerts", CustomPayload);
			ULS.SendTraceTag(21627655u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)100, "Document {0} retrieved content signature from SCS: {1}", new object[2] { DocumentId, CustomPayload });
		}
		else
		{
			ULS.SendTraceTag(21627656u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)100, "Document {0} has no content signature in SCS", new object[1] { DocumentId });
		}
		return val;
	}

	private string TryToNormalizeString(string content)
	{
		try
		{
			content.Normalize(NormalizationForm.FormC);
		}
		catch (ArgumentException ex)
		{
			LogArgumentExceptionFromNormalization(ex, content, "trying to fix");
			char[] array = content.ToCharArray();
			bool flag = false;
			for (int i = 0; i < content.Length; i++)
			{
				if (IsInvalidCodePoint(content, i))
				{
					array[i] = ' ';
					flag = true;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(20321294u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, "Did not replace invalid code point but failed appending anyway. Param: " + ex.ParamName + " stack:" + ex.StackTrace);
				throw Extensions.PreserveStackTrace((Exception)ex);
			}
			try
			{
				content = new string(array);
				content.Normalize(NormalizationForm.FormC);
				ULS.SendTraceTag(20321293u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)50, "Normalized json after fixing invalid codepoints.");
			}
			catch (ArgumentException ex2)
			{
				LogArgumentExceptionFromNormalization(ex2, content, "giving up");
				throw Extensions.PreserveStackTrace((Exception)ex2);
			}
		}
		return content;
	}

	private static void LogArgumentExceptionFromNormalization(ArgumentException exception, string json, string message)
	{
		string message2 = exception.Message;
		if (message2.Contains("Invalid Unicode code point found at index "))
		{
			int num = message2.IndexOf("Invalid Unicode code point found at index ", StringComparison.InvariantCulture);
			int num2 = message2.IndexOf(".", num + "Invalid Unicode code point found at index ".Length, StringComparison.InvariantCulture);
			string s = message2.Substring(num + "Invalid Unicode code point found at index ".Length, num2 - num - "Invalid Unicode code point found at index ".Length);
			int.TryParse(s, out var result);
			ULS.SendTraceTag(20321295u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "Did not normalize correctly, invalid unicode found at index: {0} : 0x{1:X}, {2}", new object[3]
			{
				result,
				Convert.ToUInt32(json[result]),
				message
			}));
		}
		else
		{
			ULS.SendTraceTag(20321296u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, "Could not normalize content, argument: {0}, stacktrace: {1}, {2}", new object[3] { exception.ParamName, exception.StackTrace, message });
		}
	}

	private bool IsInvalidCodePoint(string str, int pos)
	{
		if (!IsNonCharacterCodePoint(str[pos]) && (!char.IsHighSurrogate(str[pos]) || (pos != str.Length - 1 && char.IsLowSurrogate(str[pos + 1]))))
		{
			if (char.IsLowSurrogate(str[pos]))
			{
				if (pos != 0)
				{
					return !char.IsHighSurrogate(str[pos - 1]);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private bool IsNonCharacterCodePoint(char c)
	{
		if (c != '\uffff' && c != '\ufffe')
		{
			if (c >= '\ufdd0')
			{
				return c <= '\ufdef';
			}
			return false;
		}
		return true;
	}

	internal bool IsExternalContent()
	{
		return Origin.Equals('E');
	}

	internal bool IsGraphIndexUpdate()
	{
		return Origin.Equals('G');
	}

	public void SetStatusFromCallback(string systemIdentifier)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Callback.CallbackType == 1)
		{
			string description = CreateErrorString(Callback.Errors);
			if ((int)Callback.TransienceLevel == 0)
			{
				Status = AzureFeedingStatus.PermanentError(systemIdentifier, IndexSystem, description, null, Callback.SourceOperator);
			}
			else
			{
				Status = AzureFeedingStatus.TransientError(systemIdentifier, IndexSystem, description, default(TimeSpan), null, Callback.SourceOperator);
			}
			return;
		}
		Status = AzureFeedingStatus.OK(systemIdentifier, IndexSystem);
		if (!string.IsNullOrEmpty(Callback.SearchAlertsData))
		{
			Status.CustomPayload = Callback.SearchAlertsData;
			ULS.SendTraceTag(21627657u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)100, "SCS reply on document {0} with content signature = {1}", new object[2] { DocumentId, Callback.SearchAlertsData });
		}
	}

	public void SetStatusFromIndexingApiResponse(HttpStatusCode httpStatusCode, DateTime retryAfter)
	{
		if (httpStatusCode == HttpStatusCode.Accepted || (httpStatusCode == HttpStatusCode.OK && Type == OperationType.Delete))
		{
			Status = AzureFeedingStatus.OK(TargetContentFarm, IndexSystem);
			return;
		}
		switch (httpStatusCode)
		{
		case (HttpStatusCode)429:
			Status = AzureFeedingStatus.ThrottledError(TargetContentFarm, IndexSystem, retryAfter);
			break;
		case HttpStatusCode.Unauthorized:
		case HttpStatusCode.ServiceUnavailable:
			Status = AzureFeedingStatus.TransientError(TargetContentFarm, IndexSystem, $"Submission to Migration Index API failed transiently. Http Error code: {httpStatusCode}");
			break;
		default:
			Status = AzureFeedingStatus.PermanentError(TargetContentFarm, IndexSystem, $"Submission to Migration Index API failed. Http Error code: {httpStatusCode}");
			break;
		}
	}

	private static string CreateErrorString(IEnumerable<CallbackMessage> errors)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CallbackMessage error in errors)
		{
			stringBuilder.Append(error.MessageCode).Append(" (");
			stringBuilder.Append(error.MessageInternalCode).Append("): ");
			stringBuilder.AppendLine(error.MessageText);
		}
		return stringBuilder.ToString();
	}

	internal void SetContentAclMapped(string updatedContent)
	{
		Content = updatedContent;
		AclMapped = true;
	}

	internal void Reencrypt()
	{
		if (string.IsNullOrEmpty(TargetContentFarm))
		{
			throw new InvalidOperationException("Can't reencrypt content because target content farm is not specified");
		}
		if (!Reencrypted)
		{
			Content = JsonReader.Reencrypt(Encryption, Content, TargetContentFarm);
			Reencrypted = true;
		}
	}

	public override string ToString()
	{
		return string.Format("Type: {0} Priority: {1}, Version: {2}, Content: {3}, Received: {4}, SequenceId: {5}, CorrelationId: {6}, DocumentId: {7}, CallbackHref: {8}, TenantId: {9}, Callback: {10}, SSA id: {11}, TargetContentFarm: {12}, IndexType: {13}, IndexName: {14}, ClientId: {15}, Encryption: {16}, Reencrypted: {17}, Deadline: {18}, GroupId: {19}, CustomPayload: {20}, IsModernGroup: {21}", Type, Priority, Version, Content, Received, SequenceId, CorrelationId, DocumentId, CallbackHref, TenantId, Callback, SsaId, TargetContentFarm, IndexType, IndexName, ClientId, Encryption, Reencrypted, Deadline, GroupId, CustomPayload, IsModernGroup.HasValue ? IsModernGroup.ToString() : "unknown");
	}

	private bool ContentEquals(AzureFeedingItem other)
	{
		if (Content != null)
		{
			return Content.Equals(other.Content);
		}
		return other.Content == null;
	}

	public bool Equals(AzureFeedingItem other)
	{
		if (Type == other.Type && Priority == other.Priority && Version == other.Version && ContentEquals(other) && Received.Equals(other.Received) && SequenceId == other.SequenceId && DocumentId == other.DocumentId && CorrelationId.Equals(other.CorrelationId) && TenantId.Equals(other.TenantId) && string.Equals(CallbackHref, other.CallbackHref) && SsaId == other.SsaId && string.Equals(TargetContentFarm, other.TargetContentFarm) && string.Equals(IndexType, other.IndexType) && string.Equals(IndexName, other.IndexName) && string.Equals(ClientId, other.ClientId) && string.Equals(Encryption, other.Encryption) && Reencrypted == other.Reencrypted && Deadline == other.Deadline && GroupId == other.GroupId && CustomPayload == other.CustomPayload)
		{
			return IsModernGroup == other.IsModernGroup;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((AzureFeedingItem)obj);
	}

	public override int GetHashCode()
	{
		int priority = Priority;
		priority = (priority * 397) ^ Type.GetHashCode();
		priority = (priority * 397) ^ Version.GetHashCode();
		priority = (priority * 397) ^ ((Content != null) ? Content.GetHashCode() : 0);
		priority = (priority * 397) ^ Received.GetHashCode();
		priority = (priority * 397) ^ SequenceId.GetHashCode();
		priority = (priority * 397) ^ DocumentId.GetHashCode();
		priority = (priority * 397) ^ CorrelationId.GetHashCode();
		priority = (priority * 397) ^ TenantId.GetHashCode();
		priority = (priority * 397) ^ ((CallbackHref != null) ? CallbackHref.GetHashCode() : 0);
		priority = (priority * 397) ^ SsaId.GetHashCode();
		priority = (priority * 397) ^ ((TargetContentFarm != null) ? TargetContentFarm.GetHashCode() : 0);
		priority = (priority * 397) ^ ((IndexType != null) ? IndexType.GetHashCode() : 0);
		priority = (priority * 397) ^ ((IndexName != null) ? IndexName.GetHashCode() : 0);
		priority = (priority * 397) ^ ((ClientId != null) ? ClientId.GetHashCode() : 0);
		priority = (priority * 397) ^ ((Encryption != null) ? Encryption.GetHashCode() : 0);
		int num = priority * 397;
		_ = Deadline;
		priority = num ^ Deadline.GetHashCode();
		priority = (priority * 397) ^ ((GroupId != null) ? GroupId.GetHashCode() : 0);
		priority = (priority * 397) ^ ((CustomPayload != null) ? CustomPayload.GetHashCode() : 0);
		return (priority * 397) ^ (IsModernGroup.HasValue ? IsModernGroup.Value.GetHashCode() : 0);
	}

	internal string GetDebugString()
	{
		string text = "";
		text = text + "CallbackHref: " + StrOrNull(CallbackHref) + ", ";
		text = text + "ClientId: " + StrOrNull(ClientId) + ", ";
		text = text + "Content length: " + ((Content == null) ? "0" : Content.Length.ToString(CultureInfo.InvariantCulture)) + ", ";
		text = text + "CorrelationId: " + StrOrNull(CorrelationId) + ", ";
		object obj = text;
		text = string.Concat(obj, "DocumentId: ", DocumentId, ", ");
		text = text + "Encryption: " + StrOrNull(Encryption) + ", ";
		text = text + "IndexName: " + StrOrNull(IndexName) + ", ";
		object obj2 = text;
		text = string.Concat(obj2, "IndexSystem: ", IndexSystem, ", ");
		text = text + "IndexType: " + StrOrNull(IndexType) + ", ";
		object obj3 = text;
		text = string.Concat(obj3, "IsThrottled: ", IsThrottled, ", ");
		text = text + "ListId: " + StrOrNull(ListId) + ", ";
		object obj4 = text;
		text = string.Concat(obj4, "Origin: '", Origin, "', ");
		object obj5 = text;
		text = string.Concat(obj5, "Priority: ", Priority, ", ");
		text = text + "Received: " + ((!Received.HasValue) ? "null" : Received.ToString()) + ", ";
		object obj6 = text;
		text = string.Concat(obj6, "Reencrypted: ", Reencrypted, ", ");
		object obj7 = text;
		text = string.Concat(obj7, "SequenceId: ", SequenceId, ", ");
		text = text + "SiteCollectionId: " + StrOrNull(SiteCollectionId) + ", ";
		text = text + "SsaId: " + StrOrNull(SsaId) + ", ";
		string text2;
		if (Status == null)
		{
			text2 = "null";
		}
		else
		{
			text2 = Status.Status.ToString();
			if (Status.Status == AzureFeedingStatus.StatusType.Failure)
			{
				object obj8 = text2;
				text2 = string.Concat(obj8, " (", Status.FailureType, ")");
			}
		}
		text = text + "Status: " + text2 + ", ";
		text = text + "TargetContentFarm: " + StrOrNull(TargetContentFarm) + ", ";
		text = text + "TenantId: " + StrOrNull(TenantId) + ", ";
		object obj9 = text;
		text = string.Concat(obj9, "Type: ", Type, ", ");
		text = text + "UniqueId: " + StrOrNull(UniqueId) + ", ";
		text = text + "UniqueIdentifier: " + StrOrNull(UniqueIdentifier) + ", ";
		object obj10 = text;
		text = string.Concat(obj10, "Version: ", Version, ", ");
		text = text + "WebId: " + StrOrNull(WebId);
		text = text + "Deadline: " + Deadline;
		text = text + "GroupId: " + StrOrNull(GroupId);
		text = text + "CustomPayload: " + StrOrNull(CustomPayload);
		return text + "IsModernGroup: " + StrOrNull(IsModernGroup);
	}

	private static string StrOrNull(string input)
	{
		if (input != null)
		{
			return input;
		}
		return "null";
	}

	private static string StrOrNull(Guid guid)
	{
		return guid.ToString();
	}

	private static string StrOrNull<T>(T? input) where T : struct
	{
		if (!input.HasValue)
		{
			return "null";
		}
		return input.Value.ToString();
	}
}
