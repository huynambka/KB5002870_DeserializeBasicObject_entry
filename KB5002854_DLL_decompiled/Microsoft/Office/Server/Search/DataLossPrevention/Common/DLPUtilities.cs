using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Compliance;
using Microsoft.Office.Server.Search.ContentProcessing.Operators;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.Office.Server.Search.DataLossPrevention.CTS;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

public static class DLPUtilities
{
	private const string UnifiedPolicyTestAuthRealmKey = "_unifiedpolicy_authenticationrealm";

	private const string MsoBucketFieldName = "Realm";

	private const uint ClassificationContextMaxCharacters = 100u;

	private const uint MaxClassificationContextRecords = 20u;

	private static MsodsTenantIdGetter TenantIdMap = new MsodsTenantIdGetter();

	private static Lazy<FASTClassificationStoreBase> ruleStoreForQueryLazy = new Lazy<FASTClassificationStoreBase>(delegate
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Create New Rule Store for Query", TaggingUtilities.ReserveTag(18466130u), TaggingUtilities.ReserveTag(18466131u), TaggingUtilities.ReserveTag(18466132u), (SPLogType)1);
		FASTClassificationRuleDbLoader fASTClassificationRuleDbLoader = new FASTClassificationRuleDbLoader();
		FASTClassificationConfigurationService fASTClassificationConfigurationService = new FASTClassificationConfigurationService();
		FASTClassificationStoreBase result = (FASTClassificationStoreBase)new FASTClassificationRuleStoreWithLoader((IClassificationRuleLoader)(object)fASTClassificationRuleDbLoader, (IClassificationConfigurationService)(object)fASTClassificationConfigurationService, Guid.Empty, false);
		sPReliabilityMonitor.Success();
		return result;
	});

	private static TenantClassificationAccessor classificationAccessor;

	private static object lockObject = new object();

	public static Guid GetMsoTenantId(Guid siteSubscriptionId, Guid defaultValue)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			Guid result = defaultValue;
			if (((SPPersistedObject)SPFarm.Local).Properties.ContainsKey("_unifiedpolicy_authenticationrealm"))
			{
				string text = (string)((SPPersistedObject)SPFarm.Local).Properties["_unifiedpolicy_authenticationrealm"];
				if (Guid.TryParse(text, out result) && result != ((SPPersistedObject)SPFarm.Local).Id && result != Guid.Empty)
				{
					ULS.SendTraceTag(19257295u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPUtilities.GetMsoTenantId :: got mso tenant Id {0}.", new object[1] { result });
				}
				else
				{
					ULS.SendTraceTag(19257296u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPUtilities.GetMsoTenantId :: failed to parse unified policy authentication realm {0}, return default value {1}.", new object[2] { text, defaultValue });
					result = defaultValue;
				}
			}
			else
			{
				ULS.SendTraceTag(19257297u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPUtilities.GetMsoTenantId :: hybrid is not set up, return default value {0}", new object[1] { defaultValue });
				result = defaultValue;
			}
			return result;
		}
		try
		{
			Guid msodsTenantId = TenantIdMap.GetMsodsTenantId(siteSubscriptionId);
			ULS.SendTraceTag(19257298u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPUtilities.GetMsoTenantId :: sitesubscription: {0}, tenant id: {1}", new object[2] { siteSubscriptionId, msodsTenantId });
			return msodsTenantId;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18970394u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPUtilities.GetMsoTenantId :: got exception when getting mso tenant id for site subscription {0}. Exception: {1}", new object[2] { siteSubscriptionId, ex });
			return defaultValue;
		}
	}

	public static Guid GetMsoTenantIdFromBucket(IUpdateableBucketField bucket, Guid defaultValue)
	{
		if (!SearchAdminUtils.IsSpo())
		{
			ULS.SendTraceTag(19247564u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPUtilities.GetMsoTenantIdFromBucket :: environment is not SPO, return default value {0}.", new object[1] { defaultValue });
			return defaultValue;
		}
		if (bucket == null)
		{
			throw new ArgumentNullException("bucket");
		}
		int num = ((IBucketField)bucket).Position("Realm");
		if (num >= 0)
		{
			IField obj = ((IBucketField)bucket)[num];
			IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
			if (val != null && val.GuidValue.HasValue)
			{
				return val.GuidValue.Value;
			}
		}
		return defaultValue;
	}

	internal static FASTClassificationStoreBase GetRuleStoreForQuery()
	{
		return ruleStoreForQueryLazy.Value;
	}

	internal static SearchServiceApplication GetSearchServiceApplication()
	{
		SearchService service = SearchService.Service;
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Failed to get SearchService instance.");
		}
		foreach (SearchServiceApplication searchServiceApplication in service.SearchServiceApplications)
		{
			if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
			{
				return searchServiceApplication;
			}
		}
		throw new InvalidOperationException("Failed to get SearchServiceApplication instance.");
	}

	internal static bool ShouldSaveClassificationContext(Guid siteSubscriptionId)
	{
		try
		{
			if (!Flighting.IsFeatureEnabled("IPSearchClassificationContext", TimeSpan.FromHours(3.0)))
			{
				ULS.SendTraceTag(19718730u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPUtilities.ShouldSaveClassificationContext: IPSearchClassificationContext flighting hasn't been enabled in the current farm.");
				return false;
			}
			if (classificationAccessor == null)
			{
				lock (lockObject)
				{
					if (classificationAccessor == null)
					{
						SearchServiceApplication searchServiceApplication = SsaUtil.GetSearchServiceApplication(CtsSharePointOperatorSource.LocalNode);
						if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
						{
							return false;
						}
						classificationAccessor = searchServiceApplication.TenantClassificationAccessor;
					}
				}
			}
			return classificationAccessor.GetConfiguration(Guid.Empty, siteSubscriptionId)?.SaveContext ?? false;
		}
		catch (ComplianceException ex)
		{
			ULS.SendTraceTag(19718731u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPUtilities.ShouldSaveClassificationContext: got exception when determing whether classification context should be saved for tenant with site subscription {0}. Exception: {1}", new object[2] { siteSubscriptionId, ex });
		}
		return false;
	}

	public static string SerializeLogData(Dictionary<string, object> logData)
	{
		try
		{
			Dictionary<string, object> dictionary = null;
			if (logData != null)
			{
				dictionary = new Dictionary<string, object>();
				foreach (KeyValuePair<string, object> logDatum in logData)
				{
					string key = logDatum.Key;
					object value = logDatum.Value;
					if (logDatum.Value is Exception)
					{
						Exception ex = value as Exception;
						dictionary[key] = ex.ToString();
					}
					else
					{
						dictionary[key] = value;
					}
				}
			}
			return new JavaScriptSerializer().Serialize(dictionary);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(18405578u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "SerializeLogData throw exception: {0}", new object[1] { ex2 });
			return string.Empty;
		}
	}

	internal static void LogUnexpectedFailure(SPReliabilityMonitor monitor, uint tag, string message, Dictionary<string, object> logData)
	{
		if (monitor == null)
		{
			throw new ArgumentNullException("monitor");
		}
		if (message == null)
		{
			message = string.Empty;
		}
		if (logData != null)
		{
			message = string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[2]
			{
				message,
				SerializeLogData(logData)
			});
		}
		monitor.UnexpectedFailure(tag, message);
	}

	internal static void LogExpectedFailure(SPReliabilityMonitor monitor, uint tag, string message, Dictionary<string, object> logData)
	{
		if (monitor == null)
		{
			throw new ArgumentNullException("monitor");
		}
		if (message == null)
		{
			message = string.Empty;
		}
		if (logData != null)
		{
			message = string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[2]
			{
				message,
				SerializeLogData(logData)
			});
		}
		monitor.ExpectedFailure(tag, message);
	}

	internal static Guid GetTenantIdFromRecord(IRecord record, int tenantIdFieldPosition, bool throwOnFailure)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		if (tenantIdFieldPosition < 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "DLPUtilities.GetTenantIdFromRecord :: Expect position for tenant id is non-negative, but the actual value is {0}.", new object[1] { tenantIdFieldPosition });
			ULS.SendTraceTag(18405579u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, text);
			if (throwOnFailure)
			{
				throw new ArgumentException(text);
			}
			return Guid.Empty;
		}
		Guid? fieldValue = GetFieldValue<Guid?>(((IFieldTuple)record)[tenantIdFieldPosition], "tenantId");
		if (!fieldValue.HasValue)
		{
			string text2 = "Failed to retrieve tenant id value from record";
			ULS.SendTraceTag(18490764u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, text2);
			if (throwOnFailure)
			{
				throw new InvalidOperationException(text2);
			}
			return Guid.Empty;
		}
		return fieldValue.Value;
	}

	public static Guid GetMsoTenantIdFromRecord(IRecord record, int realmFieldPosition)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		if (realmFieldPosition < 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "DLPUtilities.GetMsoTenantIdFromRecord :: Expect position for realm is non-negative, but the actual value is {0}.", new object[1] { realmFieldPosition });
			ULS.SendTraceTag(19247565u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, text);
			return Guid.Empty;
		}
		Guid? fieldValue = GetFieldValue<Guid?>(((IFieldTuple)record)[realmFieldPosition], "tenantId");
		if (!fieldValue.HasValue)
		{
			string text2 = "Failed to retrieve tenant id value from record, it has not been set";
			ULS.SendTraceTag(19247566u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, text2);
			return Guid.Empty;
		}
		return fieldValue.Value;
	}

	internal static IEnumerable<ClassificationContext> GetClassificationContextObjects(IEnumerable<KeyValuePair<string, string>> offsets, SeekableTextReader seekableReader, Guid siteSubscriptionId)
	{
		if (offsets == null)
		{
			throw new ArgumentNullException("classificationResult");
		}
		if (seekableReader == null)
		{
			throw new ArgumentNullException("seekableReader");
		}
		List<MatchEntryRange> matchRanges = new List<MatchEntryRange>();
		foreach (KeyValuePair<string, string> offset in offsets)
		{
			KeyValuePair<string, string> keyValuePair = offset;
			string sensitiveType = keyValuePair.Key;
			KeyValuePair<string, string> keyValuePair2 = offset;
			string offsetXml = keyValuePair2.Value;
			if (string.IsNullOrEmpty(sensitiveType) || string.IsNullOrEmpty(offsetXml))
			{
				continue;
			}
			using (StringReader input = new StringReader(offsetXml))
			{
				using XmlReader xmlReader = XmlReader.Create(input);
				bool flag = false;
				bool flag2 = false;
				while (!flag2 && xmlReader.Read())
				{
					if (xmlReader.NodeType != XmlNodeType.Element)
					{
						continue;
					}
					string name = xmlReader.Name;
					switch (name.ToUpperInvariant())
					{
					case "DETECTIONS":
					case "DETECTION":
					case "CORROBORATIVEEVIDENCES":
						flag = false;
						break;
					case "PRIMARYMATCH":
						flag = true;
						break;
					case "TEXTRANGE":
						if (flag)
						{
							xmlReader.MoveToAttribute("start");
							int num = xmlReader.ReadContentAsInt();
							xmlReader.MoveToAttribute("length");
							int num2 = xmlReader.ReadContentAsInt();
							if (num < 0 || num2 <= 0)
							{
								ULS.SendTraceTag(19718732u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "Bad primary match text range: start = {0}, length = {1}.", new object[2] { num, num2 });
							}
							else
							{
								matchRanges.Add(new MatchEntryRange((uint)num, (uint)num2));
								flag2 = (long)matchRanges.Count >= 20L;
							}
						}
						else
						{
							xmlReader.Skip();
						}
						break;
					default:
						xmlReader.Skip();
						flag = false;
						break;
					}
				}
			}
			if (matchRanges.Count > 0)
			{
				yield return new ClassificationContextFromSeekableTextReader(sensitiveType, seekableReader, 100u, matchRanges);
			}
		}
	}

	internal static IField GetRecordField(IRecord record, IRecordTypeDescriptor recordTypeDescriptor, string fieldName, bool throwOnFailure)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		if (recordTypeDescriptor == null)
		{
			throw new ArgumentNullException("recordTypeDescriptor");
		}
		if (string.IsNullOrWhiteSpace(fieldName))
		{
			throw new ArgumentNullException("fieldName");
		}
		int fieldPosition = GetFieldPosition(recordTypeDescriptor, fieldName, throwOnFailure);
		if (fieldPosition < 0)
		{
			ULS.SendTraceTag(18490765u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "GetRecordField: cannot find position for field {0}", new object[1] { fieldName });
			return null;
		}
		return ((IFieldTuple)record)[fieldPosition];
	}

	internal static int GetFieldPosition(IRecordTypeDescriptor recordTypeDescriptor, string fieldName, bool throwOnFailure)
	{
		if (recordTypeDescriptor == null)
		{
			throw new ArgumentNullException("recordTypeDescriptor");
		}
		if (string.IsNullOrWhiteSpace(fieldName))
		{
			throw new ArgumentNullException("fieldName");
		}
		if (!recordTypeDescriptor.Contains(fieldName))
		{
			if (throwOnFailure)
			{
				throw new ObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, "Cannot find field '{0}' in the record type descriptor.", new object[1] { fieldName }));
			}
			return -1;
		}
		FieldOccurrence val = recordTypeDescriptor[fieldName];
		if (val == null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Unable to find a field occurrence with name [{0}]", new object[1] { fieldName });
			ULS.SendTraceTag(18490766u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, text);
			if (throwOnFailure)
			{
				throw new ObjectNotFoundException(text);
			}
			return -1;
		}
		int position = val.Position;
		if (position < 0)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The position of the field is negative: {0}.", new object[1] { position }));
		}
		return position;
	}

	internal static T GetRecordFieldValue<T>(IRecord record, IRecordTypeDescriptor recordTypeDescriptor, string fieldName)
	{
		try
		{
			IField recordField = GetRecordField(record, recordTypeDescriptor, fieldName, throwOnFailure: true);
			return GetFieldValue<T>(recordField, fieldName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18490767u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "GetRecordField throw exception: {0}", new object[1] { ex });
			return default(T);
		}
	}

	internal static T GetBucketFieldValue<T>(IBucketField bucketField, string fieldName)
	{
		if (bucketField == null)
		{
			throw new ArgumentNullException("bucketField");
		}
		if (string.IsNullOrWhiteSpace(fieldName))
		{
			throw new ArgumentNullException("fieldName");
		}
		try
		{
			int num = bucketField.Position(fieldName);
			if (num < 0)
			{
				ULS.SendTraceTag(18490768u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "GetBucketFieldValue: field '{0}' does not exist in bucket", new object[1] { fieldName });
				return default(T);
			}
			return GetFieldValue<T>(bucketField[num], fieldName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18490769u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "GetBucketFieldValue: Get value for field '{0}' in bucket throw exception: {1}", new object[2] { fieldName, ex });
			return default(T);
		}
	}

	private static T GetFieldValue<T>(IField field, string fieldName)
	{
		if (field == null)
		{
			ULS.SendTraceTag(18490770u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "GetFieldValue: field '{0}' is null", new object[1] { fieldName });
			return default(T);
		}
		if (field.IsNull())
		{
			ULS.SendTraceTag(18490771u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "GetFieldValue: field '{0}' has null value", new object[1] { fieldName });
			return default(T);
		}
		if (typeof(T) == typeof(Guid?))
		{
			IGuidField val = (IGuidField)(object)((field is IGuidField) ? field : null);
			if (val != null)
			{
				return (T)(object)val.GuidValue;
			}
			IStringField val2 = (IStringField)(object)((field is IStringField) ? field : null);
			if (val2 != null)
			{
				return (T)(object)GetGuidFromStringField((IField)(object)val2, fieldName);
			}
			throw new ArgumentException("Cannot covert field " + fieldName + " under type " + ((object)field).GetType().FullName + " to Guid");
		}
		T val3 = (T)field.Value;
		if (val3 == null)
		{
			ULS.SendTraceTag(18490772u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "GetFieldValue: failed to convert field '{0}' from type '{1}' to type '{2}'", new object[3]
			{
				fieldName,
				((object)field).GetType().FullName,
				typeof(T).FullName
			});
			return default(T);
		}
		return val3;
	}

	private static Guid? GetGuidFromStringField(IField stringFieldToConvert, string fieldName)
	{
		if (stringFieldToConvert == null)
		{
			ULS.SendTraceTag(18490773u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "The field {0} for converting guid is null.", new object[1] { fieldName });
			return null;
		}
		IStringField val = (IStringField)(object)((stringFieldToConvert is IStringField) ? stringFieldToConvert : null);
		if (val == null)
		{
			ULS.SendTraceTag(18490774u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "The field {0} for converting guid has invalid type. Expected:{1}, Actual:{2}", new object[3]
			{
				fieldName,
				typeof(IStringField).FullName,
				((object)stringFieldToConvert).GetType().FullName
			});
			return null;
		}
		if (string.IsNullOrEmpty(val.StringValue))
		{
			ULS.SendTraceTag(18490775u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "The string field {0} for converting guid has empty value.", new object[1] { fieldName });
			return null;
		}
		if (!Guid.TryParse(val.StringValue, out var result))
		{
			ULS.SendTraceTag(18490776u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "Guid string {0} in field {1} has invalid value.", new object[2] { val.StringValue, fieldName });
			return null;
		}
		return result;
	}
}
