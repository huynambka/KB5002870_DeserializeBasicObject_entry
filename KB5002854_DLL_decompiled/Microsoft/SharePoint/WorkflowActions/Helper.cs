#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.Runtime;
using System.Workflow.Runtime.Hosting;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

public class Helper
{
	private enum ToExtract
	{
		ID,
		Data,
		All
	}

	private const string MultiSep = ";#";

	private const string strModerationStatus = "_ModerationStatus";

	private const string strModerationComments = "_ModerationComments";

	internal const string CHOICE_DELIMITER = ";#";

	internal const string WORKFLOWCOMPILER_AUTHORIZEDTYPES_SECTION = "System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes";

	internal const string VERSION = "4.0";

	private const int INT_E_CHECKOUT_REQUIRED = -2147024738;

	private const int TP_E_VERSIONCONFLICT = -2130575339;

	private const int TP_E_DOCUMENTLOCKED = -2130575306;

	private const int INT_E_CHECKED_OUT = -2130245362;

	private const int TP_E_INVALIDTEXTVALUE = -2130575336;

	private static string[] SplitMultiAndExtract(WorkflowContext context, object val, ToExtract toExtract)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (!(val is string text))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		string[] array = text.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
		if (toExtract == ToExtract.All)
		{
			return array;
		}
		if (array.Length % 2 != 0)
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		int num = array.Length / 2;
		string[] array2 = new string[num];
		for (int i = 0; i < num; i++)
		{
			array2[i] = array[i * 2 + ((toExtract != ToExtract.ID) ? 1 : 0)];
		}
		return array2;
	}

	private static string SplitIdDataPairAndExtract(WorkflowContext context, object val, ToExtract extract)
	{
		if (!(val is string text))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		string[] array = text.Split(new string[1] { ";#" }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2)
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		return array[(extract != ToExtract.ID) ? 1 : 0];
	}

	public static DateTime LookupColumnDataOnlyAsDateTime(WorkflowContext context, object val)
	{
		if (!DateTime.TryParse(SplitIdDataPairAndExtract(context, val, ToExtract.Data), CurrentCulture(context), DateTimeStyles.None, out var result))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		DateTime.SpecifyKind(result, DateTimeKind.Local);
		return result;
	}

	public static double LookupColumnDataOnlyAsDouble(WorkflowContext context, object val)
	{
		if (!double.TryParse(SplitIdDataPairAndExtract(context, val, ToExtract.Data), NumberStyles.Any, CurrentCulture(context), out var result))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		return result;
	}

	public static string LookupColumnDataOnlyAsString(WorkflowContext context, object val)
	{
		return SplitIdDataPairAndExtract(context, val, ToExtract.Data);
	}

	public static SPItemKey LookupColumnDataOnlyAsId(WorkflowContext context, object val)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		string text = SplitIdDataPairAndExtract(context, val, ToExtract.Data);
		if (!int.TryParse(text, NumberStyles.Any, CurrentCulture(context), out var result))
		{
			return new SPItemKey(text);
		}
		return new SPItemKey(result);
	}

	public static int LookupColumnDataOnlyAsInteger(WorkflowContext context, object val)
	{
		string s = SplitIdDataPairAndExtract(context, val, ToExtract.Data);
		if (!int.TryParse(s, NumberStyles.Any, CurrentCulture(context), out var result))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		return result;
	}

	public static SPItemKey LookupIdOnly(WorkflowContext context, object val)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		string text = SplitIdDataPairAndExtract(context, val, ToExtract.ID);
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return new SPItemKey(text);
		}
		return new SPItemKey(result);
	}

	public static int LookupIdOnlyAsInteger(WorkflowContext context, object val)
	{
		string s = SplitIdDataPairAndExtract(context, val, ToExtract.ID);
		if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		return result;
	}

	public static string MultiLookupColumnDataOnly(WorkflowContext context, object val)
	{
		return string.Join(",", SplitMultiAndExtract(context, val, ToExtract.Data));
	}

	public static string MultiLookupIdOnly(WorkflowContext context, object val)
	{
		return string.Join(",", SplitMultiAndExtract(context, val, ToExtract.ID));
	}

	public static string MultiChoiceCommaSeperated(WorkflowContext context, object val)
	{
		return string.Join(",", SplitMultiAndExtract(context, val, ToExtract.All));
	}

	public static string NoteAsPlainText(WorkflowContext context, object val)
	{
		string text = val as string;
		if (!string.IsNullOrEmpty(text))
		{
			return new Regex("<[^>]+>").Replace(text, "");
		}
		return string.Empty;
	}

	public static string URLAsDescriptionText(WorkflowContext context, object val)
	{
		if (val is string text)
		{
			int num = text.IndexOf(',');
			if (num >= 0 && num + 2 < text.Length)
			{
				return text.Substring(num + 2);
			}
		}
		return "";
	}

	public static string URLAsURLText(WorkflowContext context, object val)
	{
		if (val is string text)
		{
			int length = text.IndexOf(',');
			return text.Substring(0, length);
		}
		return "";
	}

	public static int UserIDAsInteger(WorkflowContext context, object val)
	{
		if (Contact.IsPersonXml(val))
		{
			return Contact.GetPrincipalIdFromPersonXml(val as string, context.Web);
		}
		return GetUserId(context, val);
	}

	public static double UserIDAsNumber(WorkflowContext context, object val)
	{
		if (Contact.IsPersonXml(val))
		{
			return Contact.GetPrincipalIdFromPersonXml(val as string, context.Web);
		}
		return GetUserId(context, val);
	}

	public static string UserIDAsText(WorkflowContext context, object val)
	{
		if (Contact.IsPersonXml(val))
		{
			return Contact.GetPrincipalIdFromPersonXml(val as string, context.Web).ToString();
		}
		return GetUserId(context, val).ToString();
	}

	public static string DisplayNameAsText(WorkflowContext context, object val)
	{
		if (Contact.IsPersonXml(val))
		{
			Contact[] array = Contact.ToContacts(val as string, context.Web);
			if (array.Length > 0 && array[0] != null)
			{
				return array[0].DisplayName;
			}
			return string.Empty;
		}
		return ResolveToDisplayName(context, val);
	}

	public static string LoginNameAsText(WorkflowContext context, object val)
	{
		if (Contact.IsPersonXml(val))
		{
			Contact[] array = Contact.ToContacts(val as string, context.Web);
			if (array.Length > 0 && array[0] != null)
			{
				return array[0].LoginName;
			}
			return string.Empty;
		}
		return (val != null) ? EnsureLooksLikeLoginName(val) : string.Empty;
	}

	public static string EmailAddressAsText(WorkflowContext context, object val)
	{
		if (Contact.IsPersonXml(val))
		{
			Contact[] array = Contact.ToContacts(val as string, context.Web);
			if (array.Length > 0 && array[0] != null)
			{
				return array[0].EmailAddress;
			}
			return string.Empty;
		}
		return (val != null) ? ResolveToEmailName(context, EnsureLooksLikeLoginName(val)) : string.Empty;
	}

	private static Contact[] SplitMultiUserToObjects(WorkflowContext context, object val)
	{
		if (Contact.IsPersonXml(val))
		{
			return Contact.ToContacts((string)val, context.Web);
		}
		string[] array = SplitMultiAndExtract(context, val, ToExtract.All);
		if (array.Length % 2 != 0)
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		List<Contact> list = new List<Contact>();
		int num = array.Length / 2;
		for (int i = 0; i < num; i++)
		{
			int result = -1;
			if (!int.TryParse(array[i * 2], NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
			{
				throw new CoercionException(context, "CoercionIncorrectFormat");
			}
			if (result != 0)
			{
				Contact contact = null;
				if (result == ((SPMember)context.SUSite.SystemAccount).ID)
				{
					contact = Contact.FromPrincipal((SPPrincipal)(object)context.SUSite.SystemAccount);
				}
				else if (result > 0)
				{
					contact = Contact.FromPrincipalID(result, context.Web);
				}
				else if (result == -1)
				{
					contact = Contact.FromName(array[i * 2 + 1], context.Web);
				}
				if (contact != null)
				{
					list.Add(contact);
				}
			}
		}
		return list.ToArray();
	}

	public static string MultiUserIDSemicolon(WorkflowContext context, object val)
	{
		if (Contact.IsPersonXml(val))
		{
			Contact[] array = SplitMultiUserToObjects(context, val);
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = ((array[i] != null) ? array[i].PrincipalID.ToString() : string.Empty);
			}
			return string.Join(";", array2);
		}
		return string.Join(";", SplitMultiAndExtract(context, val, ToExtract.ID));
	}

	public static string MultiDisplayNameSemicolon(WorkflowContext context, object val)
	{
		Contact[] array = SplitMultiUserToObjects(context, val);
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = ((array[i] != null) ? array[i].DisplayName : string.Empty);
		}
		return string.Join(";", array2);
	}

	public static string MultiLoginNameSemicolon(WorkflowContext context, object val)
	{
		Contact[] array = SplitMultiUserToObjects(context, val);
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = ((array[i] != null) ? array[i].LoginName : string.Empty);
		}
		return string.Join(";", array2);
	}

	public static string MultiEmailAddressSemicolon(WorkflowContext context, object val)
	{
		Contact[] array = SplitMultiUserToObjects(context, val);
		bool flag = false;
		bool flag2 = false;
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = ((array[i] != null) ? array[i].EmailAddress : string.Empty);
			if (array[i] == null)
			{
				flag2 = true;
			}
			else if (string.IsNullOrEmpty(array2[i]))
			{
				string value = array[i].LoginName;
				if (string.IsNullOrEmpty(value))
				{
					value = array[i].DisplayName;
				}
				if (flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(value);
				flag = true;
			}
		}
		if (flag || flag2)
		{
			string msg = SR.GetString(CurrentUICulture(context), "MultiEmailAddressSemicolonCoercionWarningLog");
			LogCoercionWarningToHistoryList(context, msg);
			if (flag2)
			{
				ULS.SendTraceTag(1681340728u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)50, "Coercion (MultiEmailAddressSemicolon) warning: Failed to resolve user or group");
			}
			if (flag)
			{
				ULS.SendTraceTag(1681340729u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)50, "Coercion (MultiEmailAddressSemicolon) warning: E-mail address not found for " + stringBuilder.ToString());
			}
		}
		return string.Join(";", array2);
	}

	private static DateTime AsDateForCoercion(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (val is DateTime)
		{
			return ConvertDateTimeToLocal(context, (DateTime)val);
		}
		throw new CoercionException(context, "CoercionIncorrectFormat");
	}

	public static string DateTimeToStringShortDate(WorkflowContext context, object val)
	{
		try
		{
			return AsDateForCoercion(context, val).ToString(CurrentCulture(context).DateTimeFormat.ShortDatePattern, CurrentCulture(context));
		}
		catch (ArgumentOutOfRangeException)
		{
			return AsDateForCoercion(context, val).ToString(CurrentCulture(context));
		}
	}

	public static string DateTimeToStringLongDate(WorkflowContext context, object val)
	{
		try
		{
			return AsDateForCoercion(context, val).ToString(CurrentCulture(context).DateTimeFormat.LongDatePattern, CurrentCulture(context));
		}
		catch (ArgumentOutOfRangeException)
		{
			return AsDateForCoercion(context, val).ToString(CurrentCulture(context));
		}
	}

	public static string DateTimeToStringShortTime(WorkflowContext context, object val)
	{
		return AsDateForCoercion(context, val).ToString(CurrentCulture(context).DateTimeFormat.ShortTimePattern, CurrentCulture(context));
	}

	public static string DateTimeToStringLongTime(WorkflowContext context, object val)
	{
		return AsDateForCoercion(context, val).ToString(CurrentCulture(context).DateTimeFormat.LongTimePattern, CurrentCulture(context));
	}

	public static string DateTimeToStringISO(WorkflowContext context, object val)
	{
		return SPUtility.CreateISO8601DateTimeFromSystemDateTime(ConvertDateTimeToUtc(context, AsDateForCoercion(context, val)));
	}

	private static double AsDoubleForCoercion(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (val is double)
		{
			return (double)val;
		}
		throw new CoercionException(context, "CoercionIncorrectFormat");
	}

	public static string FormattedCurrency(WorkflowContext context, object val)
	{
		return AsDoubleForCoercion(context, val).ToString("C", CurrentCulture(context));
	}

	public static DateTime SecondsDoubleToDateTime(WorkflowContext context, object val)
	{
		return DoubleToDateTimeAsSecondsExceptNull(context, val);
	}

	public static DateTime SecondsInt32ToDateTime(WorkflowContext context, object val)
	{
		return Int32ToDateTimeAsSecondsExceptNull(context, val);
	}

	public static DateTime SecondsInt64ToDateTime(WorkflowContext context, object val)
	{
		return Int64ToDateTimeAsSecondsExceptNull(context, val);
	}

	public static double DateTimeToSecondsDouble(WorkflowContext context, object val)
	{
		return DateTimeToDoubleAsSecondsExceptNull(context, val);
	}

	public static int DateTimeToSecondsInt32(WorkflowContext context, object val)
	{
		return DateTimeToInt32AsSecondsExceptNull(context, val);
	}

	public static int UseItemId(WorkflowContext context, object val)
	{
		return AsSPItemKeyExceptNullNoConvert(context, val).Id;
	}

	public static string UseItemKey(WorkflowContext context, object val)
	{
		return AsSPItemKeyExceptNullNoConvert(context, val).Key;
	}

	public static bool AsDNBoolean(WorkflowContext context, object val)
	{
		return IsNotNullZeroEmptyFalse(context, val);
	}

	public static DateTime AsDNDateTime(WorkflowContext context, object val)
	{
		return ToDateTime(context, val);
	}

	public static double AsDNDouble(WorkflowContext context, object val)
	{
		return ToDouble(context, val);
	}

	public static int AsDNInt32(WorkflowContext context, object val)
	{
		return ToInt32(context, val);
	}

	public static SPItemKey AsDNSPItemKey(WorkflowContext context, object val)
	{
		return ToSPItemKey(context, val);
	}

	public static string AsDNString(WorkflowContext context, object val)
	{
		return ToString(context, val);
	}

	internal static void LogCoercionWarningToHistoryList(WorkflowContext context, string msg)
	{
		if (context == null || string.IsNullOrEmpty(msg))
		{
			throw new ArgumentException();
		}
		LogError(context, string.Empty, string.Format(CurrentCulture(context), SR.GetString(CurrentUICulture(context), "CoercionWarningLogFormat"), new object[1] { msg }));
	}

	internal static void CopyListItem(IListItemService hostInterface, WorkflowContext __Context, string ListId, string ToListId, SPItemKey ListItem, bool Overwrite)
	{
		Guid listGuid = GetListGuid(__Context, ListId);
		Guid listGuid2 = GetListGuid(__Context, ToListId);
		if (__Context.Web.Lists[listGuid].HasExternalDataSource || __Context.Web.Lists[listGuid2].HasExternalDataSource)
		{
			throw new NotSupportedException();
		}
		hostInterface.CopyListItem(Guid.Empty, listGuid, ListItem.Id, listGuid2, Overwrite);
	}

	public static int Find(WorkflowContext context, string listIdOrName, int listItem, string fieldNameInAssociated, string externalListId, string fieldNameInExternal)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		return FindWithKey(context, GetListGuid(context, listIdOrName), new SPItemKey(listItem), fieldNameInAssociated, GetListGuid(context, externalListId), fieldNameInExternal).Id;
	}

	public static SPItemKey FindWithKey(WorkflowContext context, string listIdOrName, SPItemKey listItemSPItemKey, string fieldNameInAssociated, string externalListId, string fieldNameInExternal)
	{
		return FindWithKey(context, GetListGuid(context, listIdOrName), listItemSPItemKey, fieldNameInAssociated, GetListGuid(context, externalListId), fieldNameInExternal);
	}

	public static int Find(WorkflowContext context, Guid listId, int listItem, string fieldNameInAssociated, Guid externalListId, string fieldNameInExternal)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		return FindWithKey(context, listId, new SPItemKey(listItem), fieldNameInAssociated, externalListId, fieldNameInExternal).Id;
	}

	public static SPItemKey FindWithKey(WorkflowContext context, Guid listId, SPItemKey listItemSPItemKey, string fieldNameInAssociated, Guid externalListId, string fieldNameInExternal)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType type;
		object obj = GetFieldValue(context, listId, listItemSPItemKey, fieldNameInAssociated, out type);
		if (((int)type == 20 || (int)type == 7) && obj is string)
		{
			string text = (string)obj;
			int num = text.IndexOf('#');
			obj = text.Substring(num + 1);
			if ((int)type == 7)
			{
				type = (SPFieldType)2;
			}
		}
		else if ((int)type == 17)
		{
			SPField field = GetField(context, listId, fieldNameInAssociated);
			type = ((SPFieldCalculated)field).OutputType;
			obj = HandleCalculatedValue(context, obj);
		}
		return FindValueWithKey(context, externalListId, fieldNameInExternal, obj, type);
	}

	private static int FindValue(WorkflowContext context, Guid externalListId, string fieldNameInExternal, object fvalue, SPFieldType ftype)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return FindValueWithKey(context, externalListId, fieldNameInExternal, fvalue, ftype).Id;
	}

	internal static SPItemKey FindValueWithKey(WorkflowContext context, Guid externalListId, string fieldNameInExternal, object fvalue, SPFieldType ftype)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		SPList list = null;
		try
		{
			list = context.Web.Lists[externalListId];
		}
		catch
		{
		}
		return FindValueWithKey(context, list, fieldNameInExternal, fvalue, ftype);
	}

	internal static SPItemKey FindValueWithKey(WorkflowContext context, SPList list, string fieldNameInExternal, object fvalue, SPFieldType ftype)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		SPItemKey val = SPItemKey.Empty;
		if (null == list)
		{
			return val;
		}
		if (list.HasExternalDataSource)
		{
			try
			{
				val = context.GetMatchFromCache(list, fieldNameInExternal, fvalue);
				if (string.IsNullOrEmpty(val.Key))
				{
					val = FindValueInExternalDataList(context, list, fieldNameInExternal, fvalue);
				}
			}
			catch
			{
			}
		}
		else
		{
			SPQuery val2 = GenerateFindValueQuery(context, fieldNameInExternal, fvalue, ftype);
			int num = 0;
			SPListItemCollection val3 = null;
			try
			{
				val3 = list.GetItems(val2);
				num = ((SPBaseCollection)val3).Count;
			}
			catch
			{
				num = 0;
			}
			val = context.GetMatchFromCache(list, fieldNameInExternal, fvalue);
			if (0 == num)
			{
				return val;
			}
			for (int i = 0; i < num && (val.Id <= 0 || val.Id > ((SPItem)val3[i]).ID); i++)
			{
				if (!context.CacheNoLongerMatches(list, ((SPItem)val3[i]).ID, fieldNameInExternal, fvalue))
				{
					val = new SPItemKey(((SPItem)val3[i]).ID);
					break;
				}
			}
		}
		return val;
	}

	private static SPItemKey FindValueInExternalDataList(WorkflowContext context, SPList list, string fieldNameInExternal, object fvalue)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		SPItemKey empty = SPItemKey.Empty;
		if (list == null || !list.HasExternalDataSource)
		{
			return empty;
		}
		Identity val = null;
		SPListDataSource dataSource = list.DataSource;
		SPServiceContextNoHttpScope val2 = new SPServiceContextNoHttpScope(SPServiceContext.GetContext(list.ParentWeb.Site));
		try
		{
			if (!BdcClientUtil.CheckSupportedAuthConfiguration(dataSource.LobSystemInstance))
			{
				ULS.SendTraceTag(1731604587u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)50, "The security configuration of the LobSystemInstance does not permit running a workflow activity. Use Secure Store credentials for this LobSystemInstance to enable this scenario.");
				throw new NotSupportedException();
			}
			val = dataSource.FindMatchingEntity(fieldNameInExternal, fvalue, new CompareDelegate(Compare));
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (null != val)
		{
			empty.Key = EntityInstanceIdEncoder.EncodeEntityInstanceId(val.GetIdentifierValues());
		}
		return empty;
	}

	public static int FindValue(WorkflowContext context, Guid externalListId, string fieldNameInExternal, object value)
	{
		return FindValueWithKey(context, externalListId, fieldNameInExternal, value).Id;
	}

	public static SPItemKey FindValueWithKey(WorkflowContext context, Guid externalListId, string fieldNameInExternal, object value)
	{
		SPList val = null;
		try
		{
			val = context.Web.Lists[externalListId];
		}
		catch
		{
			return SPItemKey.Empty;
		}
		return FindValueWithKey(context, val, fieldNameInExternal, value);
	}

	private static SPItemKey FindValueWithKey(WorkflowContext context, SPList externalList, string fieldNameInExternal, object value)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		SPFieldType val = (SPFieldType)0;
		if (!externalList.HasExternalDataSource)
		{
			SPField field = GetField(externalList, fieldNameInExternal);
			if (null == field)
			{
				return SPItemKey.Empty;
			}
			val = field.Type;
			if ((int)val == 0)
			{
				return SPItemKey.Empty;
			}
			if ((int)val == 17)
			{
				val = ((SPFieldCalculated)field).OutputType;
			}
			if ((int)val == 5 && fieldNameInExternal == "ID" && value is int)
			{
				return new SPItemKey((int)value);
			}
		}
		return FindValueWithKey(context, externalList, fieldNameInExternal, value, val);
	}

	public static int FindValue(WorkflowContext context, string externalListId, string fieldNameInExternal, object value)
	{
		return FindValueWithKey(context, GetListGuid(context, externalListId), fieldNameInExternal, value).Id;
	}

	public static SPItemKey FindValueWithKey(WorkflowContext context, string externalListId, string fieldNameInExternal, object value)
	{
		return FindValueWithKey(context, GetListGuid(context, externalListId), fieldNameInExternal, value);
	}

	public static bool HTLookupBool(WorkflowContext context, Hashtable collection, string fieldName)
	{
		object fvalue = collection[fieldName];
		return HandleBoolReturn(context, fvalue, (SPFieldType)8);
	}

	public static DateTime HTLookupDateTime(WorkflowContext context, Hashtable collection, string fieldName)
	{
		object fvalue = collection[fieldName];
		return HandleDateTimeReturn(context, fvalue, (SPFieldType)4, setKindLocal: true);
	}

	public static double HTLookupDouble(WorkflowContext context, Hashtable collection, string fieldName)
	{
		object fvalue = collection[fieldName];
		return HandleDoubleReturn(context, fvalue, (SPFieldType)9);
	}

	public static string HTLookupFriendlyString(WorkflowContext context, Hashtable collection, string fieldName)
	{
		object fvalue = collection[fieldName];
		return HandleFriendlyStringReturn(context, fvalue, (SPFieldType)2, Guid.Empty, string.Empty);
	}

	public static int HTLookupInt(WorkflowContext context, Hashtable collection, string fieldName)
	{
		object fvalue = collection[fieldName];
		return HandleIntReturn(context, fvalue, (SPFieldType)1);
	}

	public static string HTLookupString(WorkflowContext context, Hashtable collection, string fieldName)
	{
		object fvalue = collection[fieldName];
		return HandleStringReturn(context, fvalue, (SPFieldType)2);
	}

	public static string HTLookupUser(WorkflowContext context, Hashtable collection, string fieldName)
	{
		object fvalue = collection[fieldName];
		return HandleUserReturn(context, fvalue, (SPFieldType)20);
	}

	public static bool CheckPermission(WorkflowContext context, string currentListId, int currentListItem, ArrayList users, ArrayList roles, string targetListId, int targetListItem)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001a: Expected O, but got Unknown
		return CheckPermission(context, currentListId, new SPItemKey(currentListItem), users, roles, targetListId, new SPItemKey(targetListItem));
	}

	public static bool CheckPermission(WorkflowContext context, string currentListId, SPItemKey currentListItem, ArrayList users, ArrayList roles, string targetListId, SPItemKey targetListItem)
	{
		return CheckPermission(context, GetListGuid(context, currentListId), currentListItem, users, roles, GetListGuid(context, targetListId), targetListItem, usePermissionLevel: false);
	}

	public static bool CheckPermissionExact(WorkflowContext context, string currentListId, int currentListItem, ArrayList users, ArrayList roles, string targetListId, int targetListItem)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001a: Expected O, but got Unknown
		return CheckPermissionExact(context, currentListId, new SPItemKey(currentListItem), users, roles, targetListId, new SPItemKey(targetListItem));
	}

	public static bool CheckPermissionExact(WorkflowContext context, string currentListId, SPItemKey currentListItem, ArrayList users, ArrayList roles, string targetListId, SPItemKey targetListItem)
	{
		return CheckPermission(context, GetListGuid(context, currentListId), currentListItem, users, roles, GetListGuid(context, targetListId), targetListItem, usePermissionLevel: true);
	}

	public static bool CheckPermission(WorkflowContext context, Guid currentListId, int currentListItem, ArrayList users, ArrayList roles, Guid targetListId, int targetListItem, bool usePermissionLevel)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001c: Expected O, but got Unknown
		return CheckPermission(context, currentListId, new SPItemKey(currentListItem), users, roles, targetListId, new SPItemKey(targetListItem), usePermissionLevel);
	}

	public static bool CheckPermission(WorkflowContext context, Guid currentListId, SPItemKey currentListItem, ArrayList users, ArrayList roles, Guid targetListId, SPItemKey targetListItem, bool usePermissionLevel)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		if (context == null || users == null || roles == null || users.Count == 0 || roles.Count == 0 || targetListId == Guid.Empty)
		{
			throw new ArgumentException();
		}
		try
		{
			SPList val = context.Web.Lists[targetListId];
			if (val.HasExternalDataSource)
			{
				throw new NotSupportedException();
			}
			if (targetListItem.Id == -1)
			{
				throw new ArgumentException();
			}
			SPBasePermissions requestedBasePerms = (SPBasePermissions)0;
			List<int> list = null;
			List<string> list2 = null;
			if (!usePermissionLevel)
			{
				list = new List<int>();
				list2 = new List<string>();
			}
			HybridDictionary cachedPermissions = context.GetCachedPermissions(val, targetListItem);
			PermissionsHelper permissionsHelper = new PermissionsHelper(context);
			ArrayList arrayList = permissionsHelper.ConvertUsers(users, list2, list);
			ArrayList roles2 = permissionsHelper.ConvertRoles(roles, ref requestedBasePerms);
			if (usePermissionLevel)
			{
				foreach (object item in arrayList)
				{
					if (!(cachedPermissions[item] is ArrayList { Count: not 0 } arrayList2))
					{
						return false;
					}
					if (!permissionsHelper.Contains(arrayList2, roles2, usePermissionLevel: true))
					{
						return false;
					}
				}
			}
			else
			{
				foreach (int item2 in list)
				{
					if (!(cachedPermissions[item2] is ArrayList { Count: not 0 } arrayList3))
					{
						return false;
					}
					if (!permissionsHelper.Contains(arrayList3, roles2, usePermissionLevel: false))
					{
						return false;
					}
				}
				SPListItem listItem = context.GetListItem(val, targetListItem);
				foreach (string item3 in list2)
				{
					SPBasePermissions val2 = ((SPSecurableObject)listItem).GetUserEffectivePermissions(item3);
					if (!context.Web.IsRootWeb)
					{
						requestedBasePerms = (SPBasePermissions)(requestedBasePerms & -4194305);
						val2 = (SPBasePermissions)(val2 & -4194305);
					}
					if ((SPBasePermissions)(val2 | requestedBasePerms) != val2)
					{
						return false;
					}
				}
			}
		}
		catch (Exception ex)
		{
			string errorString = SR.GetString(CurrentUICulture(context), "WorkflowCheckListItemSpecialPermissionsError");
			string text = string.Empty;
			if (ex is UnauthorizedAccessException)
			{
				text = SR.GetString(CurrentUICulture(context), "CheckPermissionAccessDeniedLogMessage");
				ULS.SendTraceTag(946696312u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)50, text);
			}
			else if (ex is NotSupportedException)
			{
				text = SPResource.GetString(CurrentUICulture(context), "WorkflowExternalListItemPermissionError", new object[0]);
			}
			LogError(context, text, errorString);
			if (ex is InvalidCastException)
			{
				throw new ArgumentException();
			}
			throw;
		}
		return true;
	}

	private static object WILookup(WorkflowContext context, string fieldName, out SPFieldType fType)
	{
		return WILookup(context, "", 0, fieldName, out fType);
	}

	private static object WILookup(WorkflowContext context, string ignorestr, int ignoreint, string fieldName, out SPFieldType fType)
	{
		object result;
		switch (fieldName)
		{
		case "AssociatorUser":
			result = context.AssociatorUser;
			fType = (SPFieldType)20;
			break;
		case "InitiatorUser":
			result = context.InitiatorUser;
			fType = (SPFieldType)20;
			break;
		case "CurrentUser":
			result = context.CurrentUser;
			fType = (SPFieldType)20;
			break;
		case "StartedDateTime":
			result = context.StartedDateTime;
			fType = (SPFieldType)4;
			break;
		case "LastRunDateTime":
			result = context.LastRunDateTime;
			fType = (SPFieldType)4;
			break;
		case "AssociationTitle":
			result = context.AssociationTitle;
			fType = (SPFieldType)2;
			break;
		case "WorkflowInstanceId":
			result = context.WorkflowInstanceId;
			fType = (SPFieldType)14;
			break;
		case "WorkflowStatusUrl":
			result = context.WorkflowStatusUrl;
			fType = (SPFieldType)2;
			break;
		case "ItemName":
			result = context.ItemName;
			fType = (SPFieldType)2;
			break;
		case "AllowManual":
			result = context.AllowManual;
			fType = (SPFieldType)8;
			break;
		case "PermissionsManual":
			result = context.PermissionsManual;
			fType = (SPFieldType)8;
			break;
		case "AutoStartCreate":
			result = context.AutoStartCreate;
			fType = (SPFieldType)8;
			break;
		case "AutoStartChange":
			result = context.AutoStartChange;
			fType = (SPFieldType)8;
			break;
		case "AllowDefaultContentApproval":
			result = context.AllowDefaultContentApproval;
			fType = (SPFieldType)8;
			break;
		case "CurrentWebUrl":
			result = context.CurrentWebUrl;
			fType = (SPFieldType)2;
			break;
		case "CurrentItemUrl":
			result = context.CurrentItemUrl;
			fType = (SPFieldType)2;
			break;
		default:
			result = null;
			fType = (SPFieldType)0;
			break;
		}
		return result;
	}

	public static string WILookupUser(WorkflowContext context, string fieldName)
	{
		return WILookupUser(context, "", SPItemKey.Empty, fieldName);
	}

	public static string WILookupUser(WorkflowContext context, string ignorestr, int ignoreint, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleUserReturn(context, fvalue, fType);
	}

	public static string WILookupUser(WorkflowContext context, string ignorestr, SPItemKey ignoreitemkey, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleUserReturn(context, fvalue, fType);
	}

	public static DateTime WILookupDateTime(WorkflowContext context, string fieldName)
	{
		return WILookupDateTime(context, "", SPItemKey.Empty, fieldName);
	}

	public static DateTime WILookupDateTime(WorkflowContext context, string ignorestr, int ignoreint, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleDateTimeReturn(context, fvalue, fType, setKindLocal: false);
	}

	public static DateTime WILookupDateTime(WorkflowContext context, string ignorestr, SPItemKey ignoreitemkey, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleDateTimeReturn(context, fvalue, fType, setKindLocal: false);
	}

	public static string WILookupString(WorkflowContext context, string fieldName)
	{
		return WILookupString(context, "", SPItemKey.Empty, fieldName);
	}

	public static string WILookupString(WorkflowContext context, string ignorestr, int ignoreint, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleStringReturn(context, fvalue, fType);
	}

	public static string WILookupString(WorkflowContext context, string ignorestr, SPItemKey ignoreitemkey, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleStringReturn(context, fvalue, fType);
	}

	public static string WILookupFriendlyString(WorkflowContext context, string fieldName)
	{
		return WILookupFriendlyString(context, "", SPItemKey.Empty, fieldName);
	}

	public static string WILookupFriendlyString(WorkflowContext context, string ignorestr, int ignoreint, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleFriendlyStringReturn(context, fvalue, fType, Guid.Empty, fieldName);
	}

	public static string WILookupFriendlyString(WorkflowContext context, string ignorestr, SPItemKey ignoreitemkey, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleFriendlyStringReturn(context, fvalue, fType, Guid.Empty, fieldName);
	}

	public static bool WILookupBool(WorkflowContext context, string fieldName)
	{
		return WILookupBool(context, "", SPItemKey.Empty, fieldName);
	}

	public static bool WILookupBool(WorkflowContext context, string ignorestr, int ignoreint, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleBoolReturn(context, fvalue, fType);
	}

	public static bool WILookupBool(WorkflowContext context, string ignorestr, SPItemKey ignoreitemkey, string fieldName)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType fType;
		object fvalue = WILookup(context, fieldName, out fType);
		return HandleBoolReturn(context, fvalue, fType);
	}

	public static string LookupUser(WorkflowContext context, string listIdOrName, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupUser(context, listIdOrName, new SPItemKey(listItem), fieldName);
	}

	public static string LookupUser(WorkflowContext context, string listIdOrName, SPItemKey listItem, string fieldName)
	{
		return LookupUser(context, GetListGuid(context, listIdOrName), listItem, fieldName);
	}

	private static object LookupByFieldType(WorkflowContext context, Guid listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupByFieldType(context, listId, new SPItemKey(listItem), fieldName);
	}

	private static object LookupByFieldType(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		SPFieldType type = GetFieldType(context, listId, fieldName);
		if ((int)type == 20)
		{
			return LookupUser(context, listId, listItem, fieldName);
		}
		if ((int)type == 4)
		{
			return LookupDateTime(context, listId, listItem, fieldName);
		}
		return GetFieldValue(context, listId, listItem, fieldName, out type);
	}

	public static string LookupUser(WorkflowContext context, Guid listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupUser(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static string LookupUser(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType type;
		object fieldValue = GetFieldValue(context, listId, listItem, fieldName, out type);
		return HandleUserReturn(context, fieldValue, type);
	}

	private static string HandleUserReturn(WorkflowContext context, object fvalue, SPFieldType fType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if ((int)fType == 20 && null != fvalue)
		{
			return ResolveUserField(context, fvalue);
		}
		return null;
	}

	public static string CustomLookupUser(WorkflowContext context, string listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return CustomLookupUser(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static string CustomLookupUser(WorkflowContext context, string listId, SPItemKey listItem, string fieldName)
	{
		return LookupUser(context, listId, listItem, fieldName);
	}

	public static DateTime LookupDateTime(WorkflowContext context, string listIdOrName, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupDateTime(context, listIdOrName, new SPItemKey(listItem), fieldName);
	}

	public static DateTime LookupDateTime(WorkflowContext context, string listIdOrName, SPItemKey listItem, string fieldName)
	{
		return LookupDateTime(context, GetListGuid(context, listIdOrName), listItem, fieldName);
	}

	public static DateTime LookupDateTime(WorkflowContext context, Guid listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupDateTime(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static DateTime LookupDateTime(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType type;
		object fieldValue = GetFieldValue(context, listId, listItem, fieldName, out type);
		return HandleDateTimeReturn(context, fieldValue, type, setKindLocal: true);
	}

	private static DateTime HandleDateTimeReturn(WorkflowContext context, object fvalue, SPFieldType fType, bool setKindLocal)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		DateTime result = DateTime.MinValue;
		if ((int)fType == 4 && null != fvalue)
		{
			if (fvalue is DateTime)
			{
				result = (DateTime)fvalue;
				if (setKindLocal)
				{
					result = DateTime.SpecifyKind(result, DateTimeKind.Local);
				}
			}
			else if (DateTime.TryParse(fvalue.ToString(), CurrentCulture(context), DateTimeStyles.RoundtripKind, out result))
			{
				if (setKindLocal)
				{
					result = DateTime.SpecifyKind(result, DateTimeKind.Local);
				}
			}
			else
			{
				result = DateTime.MinValue;
			}
		}
		else if ((int)fType == 17 && fvalue is string)
		{
			object obj = HandleCalculatedValue(context, fvalue);
			if (obj is DateTime)
			{
				result = (DateTime)obj;
			}
		}
		return result;
	}

	public static DateTime CustomLookupDateTime(WorkflowContext context, string listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return CustomLookupDateTime(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static DateTime CustomLookupDateTime(WorkflowContext context, string listId, SPItemKey listItem, string fieldName)
	{
		return LookupDateTime(context, listId, listItem, fieldName);
	}

	public static string LookupString(WorkflowContext context, string listIdOrName, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupString(context, listIdOrName, new SPItemKey(listItem), fieldName);
	}

	public static string LookupString(WorkflowContext context, string listIdOrName, SPItemKey listItem, string fieldName)
	{
		return LookupString(context, GetListGuid(context, listIdOrName), listItem, fieldName);
	}

	public static string LookupString(WorkflowContext context, Guid listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupString(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static string LookupString(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType type;
		object fieldValue = GetFieldValue(context, listId, listItem, fieldName, out type);
		return HandleStringReturn(context, fieldValue, type);
	}

	private static string HandleStringReturn(WorkflowContext context, object fvalue, SPFieldType fType)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (null == fvalue)
		{
			return null;
		}
		if ((int)fType == 17 && fvalue is string)
		{
			object obj = HandleCalculatedValue(context, fvalue);
			if (obj is string)
			{
				return obj as string;
			}
			return fvalue as string;
		}
		if (fvalue is string)
		{
			return fvalue as string;
		}
		return fvalue.ToString();
	}

	public static string CustomLookupString(WorkflowContext context, string listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return CustomLookupString(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static string CustomLookupString(WorkflowContext context, string listId, SPItemKey listItem, string fieldName)
	{
		return LookupString(context, listId, listItem, fieldName);
	}

	public static string LookupFriendlyString(WorkflowContext context, string listIdOrName, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupFriendlyString(context, listIdOrName, new SPItemKey(listItem), fieldName);
	}

	public static string LookupFriendlyString(WorkflowContext context, string listIdOrName, SPItemKey listItem, string fieldName)
	{
		return LookupFriendlyString(context, GetListGuid(context, listIdOrName), listItem, fieldName);
	}

	public static string LookupFriendlyString(WorkflowContext context, Guid listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupFriendlyString(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static string LookupFriendlyString(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType type;
		object fieldValue = GetFieldValue(context, listId, listItem, fieldName, out type);
		return HandleFriendlyStringReturn(context, fieldValue, type, listId, fieldName);
	}

	private static string HandleFriendlyStringReturn(WorkflowContext context, object fvalue, SPFieldType fType, Guid listId, string fieldName)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected I4, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Invalid comparison between Unknown and I4
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Invalid comparison between Unknown and I4
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Invalid comparison between Unknown and I4
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Invalid comparison between Unknown and I4
		if (null == fvalue)
		{
			return null;
		}
		string text = fvalue as string;
		if ((int)fType <= 7)
		{
			if ((int)fType != 4)
			{
				if ((int)fType == 7)
				{
					if (null != text)
					{
						int num = text.IndexOf(";#");
						if (num >= 0)
						{
							fvalue = text.Substring(num + 2);
						}
					}
					else if (fvalue is IList)
					{
						IList list = (IList)fvalue;
						StringBuilder stringBuilder = new StringBuilder();
						foreach (object item in list)
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append("; ");
							}
							text = item.ToString();
							int num = text.IndexOf(";#");
							if (num >= 0)
							{
								stringBuilder.Append(text.Substring(num + 2));
							}
							else
							{
								stringBuilder.Append(text);
							}
						}
						fvalue = stringBuilder.ToString();
					}
				}
			}
			else
			{
				DateTime dateTime = (DateTime)fvalue;
				bool flag = 1 == 0;
				SPWeb web = context.Web;
				fvalue = dateTime.ToString(web.Locale.DateTimeFormat);
			}
		}
		else if ((int)fType != 11)
		{
			switch (fType - 15)
			{
			default:
				if ((int)fType == 20)
				{
					fvalue = ResolveUserField(context, fvalue);
				}
				break;
			case 0:
				if (null != text)
				{
					if (text.StartsWith(";#"))
					{
						text = text.Substring(2);
					}
					if (text.EndsWith(";#"))
					{
						text = text.Substring(0, text.Length - 2);
					}
					fvalue = text.Replace(";#", "; ");
				}
				break;
			case 2:
			{
				SPFieldCalculated val = (SPFieldCalculated)GetField(context, listId, fieldName);
				object obj = HandleCalculatedValue(context, fvalue);
				if (obj != null)
				{
					SPWeb web = context.Web;
					if ((int)val.OutputType == 8)
					{
						return ((bool)obj).ToString(web.Locale);
					}
					if ((int)val.OutputType == 4)
					{
						return ((DateTime)obj).ToString(web.Locale.DateTimeFormat);
					}
					if ((int)val.OutputType == 9 || (int)val.OutputType == 10)
					{
						return ((double)obj).ToString(web.Locale);
					}
					return obj.ToString();
				}
				return string.Empty;
			}
			case 1:
				break;
			}
		}
		else if (null != text)
		{
			int num = text.IndexOf(',');
			fvalue = text.Substring(0, num);
		}
		return (null == fvalue) ? null : ((!(fvalue is string)) ? fvalue.ToString() : (fvalue as string));
	}

	private static bool LooksLikeInternal(SPFieldType fType, string fieldAsString)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if (null == fieldAsString)
		{
			return false;
		}
		if ((int)fType <= 11)
		{
			if ((int)fType == 7)
			{
				try
				{
					int num = fieldAsString.IndexOf(";#");
					if (num < 0)
					{
						return false;
					}
					string s = fieldAsString.Substring(0, num);
					int num2 = int.Parse(s);
					return num2 > 0;
				}
				catch (Exception)
				{
					return false;
				}
			}
			if ((int)fType == 11)
			{
				int num = fieldAsString.IndexOf(',');
				return num > 0;
			}
		}
		else
		{
			if ((int)fType == 15)
			{
				return fieldAsString.StartsWith(";#") && fieldAsString.EndsWith(";#");
			}
			if ((int)fType == 20)
			{
				return false;
			}
		}
		return true;
	}

	public static string CustomLookupFriendlyString(WorkflowContext context, string listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return CustomLookupFriendlyString(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static string CustomLookupFriendlyString(WorkflowContext context, string listId, SPItemKey listItem, string fieldName)
	{
		return LookupFriendlyString(context, listId, listItem, fieldName);
	}

	public static bool LookupBool(WorkflowContext context, string listIdOrName, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupBool(context, listIdOrName, new SPItemKey(listItem), fieldName);
	}

	public static bool LookupBool(WorkflowContext context, string listIdOrName, SPItemKey listItem, string fieldName)
	{
		return LookupBool(context, GetListGuid(context, listIdOrName), listItem, fieldName);
	}

	public static bool LookupBool(WorkflowContext context, Guid listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupBool(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static bool LookupBool(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType type;
		object fieldValue = GetFieldValue(context, listId, listItem, fieldName, out type);
		return HandleBoolReturn(context, fieldValue, type);
	}

	internal static bool HandleBoolReturn(WorkflowContext context, object fvalue, SPFieldType fType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		bool result = false;
		if (null == fvalue)
		{
			result = false;
		}
		else if (fvalue is bool)
		{
			result = (bool)fvalue;
		}
		else if ((int)fType == 17 && fvalue is string)
		{
			object obj = HandleCalculatedValue(context, fvalue);
			if (obj is bool)
			{
				result = (bool)obj;
			}
		}
		else
		{
			try
			{
				result = (fvalue as IConvertible).ToBoolean(CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				result = false;
			}
		}
		return result;
	}

	public static bool CustomLookupBool(WorkflowContext context, string listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return CustomLookupBool(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static bool CustomLookupBool(WorkflowContext context, string listId, SPItemKey listItem, string fieldName)
	{
		return LookupBool(context, listId, listItem, fieldName);
	}

	public static int LookupInt(WorkflowContext context, string listIdOrName, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupInt(context, listIdOrName, new SPItemKey(listItem), fieldName);
	}

	public static int LookupInt(WorkflowContext context, string listIdOrName, SPItemKey listItem, string fieldName)
	{
		return LookupInt(context, GetListGuid(context, listIdOrName), listItem, fieldName);
	}

	public static int LookupInt(WorkflowContext context, Guid listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupInt(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static int LookupInt(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType type;
		object fieldValue = GetFieldValue(context, listId, listItem, fieldName, out type);
		return HandleIntReturn(context, fieldValue, type);
	}

	internal static int HandleIntReturn(WorkflowContext context, object fvalue, SPFieldType fType)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (null == fvalue)
		{
			return 0;
		}
		if (!(fvalue is int result))
		{
			if ((int)fType == 7 && fvalue is string)
			{
				string text = (string)fvalue;
				int num = text.IndexOf(";#");
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
				return Convert.ToInt32(text, CultureInfo.InvariantCulture);
			}
			try
			{
				return (fvalue as IConvertible).ToInt32(CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
			}
			return 0;
		}
		return result;
	}

	public static int CustomLookupInt(WorkflowContext context, string listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return CustomLookupInt(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static int CustomLookupInt(WorkflowContext context, string listId, SPItemKey listItem, string fieldName)
	{
		return LookupInt(context, listId, listItem, fieldName);
	}

	public static double LookupDouble(WorkflowContext context, string listIdOrName, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupDouble(context, listIdOrName, new SPItemKey(listItem), fieldName);
	}

	public static double LookupDouble(WorkflowContext context, string listIdOrName, SPItemKey listItem, string fieldName)
	{
		return LookupDouble(context, GetListGuid(context, listIdOrName), listItem, fieldName);
	}

	public static double LookupDouble(WorkflowContext context, Guid listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return LookupDouble(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static double LookupDouble(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType type;
		object fieldValue = GetFieldValue(context, listId, listItem, fieldName, out type);
		return HandleDoubleReturn(context, fieldValue, type);
	}

	internal static double HandleDoubleReturn(WorkflowContext context, object fvalue, SPFieldType fType)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		if (null == fvalue)
		{
			return 0.0;
		}
		if (!(fvalue is double result))
		{
			if ((int)fType == 17 && fvalue is string)
			{
				if (HandleCalculatedValue(context, fvalue) is double result2)
				{
					return result2;
				}
			}
			else
			{
				try
				{
					return (fvalue as IConvertible).ToDouble(CultureInfo.InvariantCulture);
				}
				catch (Exception)
				{
				}
			}
			return 0.0;
		}
		return result;
	}

	public static double CustomLookupDouble(WorkflowContext context, string listId, int listItem, string fieldName)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return CustomLookupDouble(context, listId, new SPItemKey(listItem), fieldName);
	}

	public static double CustomLookupDouble(WorkflowContext context, string listId, SPItemKey listItem, string fieldName)
	{
		return LookupDouble(context, listId, listItem, fieldName);
	}

	private static object HandleCalculatedValue(WorkflowContext context, object inData)
	{
		if (inData != null && inData is string)
		{
			string text = (string)inData;
			int num = text.IndexOf(";#");
			if (num > 0)
			{
				string text2 = text.Substring(0, num).ToUpper();
				string text3 = text.Substring(num + 2);
				switch (text2)
				{
				case "STRING":
					return text3;
				case "BOOLEAN":
					if (text3 == "TRUE" || text3 == "-1" || text3 == "1")
					{
						return true;
					}
					return false;
				case "FLOAT":
					return Convert.ToDouble(text3, CultureInfo.InvariantCulture);
				case "DATETIME":
				{
					DateTime value = Convert.ToDateTime(text3, DateTimeFormatInfo.InvariantInfo);
					return DateTime.SpecifyKind(value, DateTimeKind.Local);
				}
				default:
					return inData;
				}
			}
		}
		return inData;
	}

	internal static void SetModerationStatus(IListItemService hostInterface, WorkflowContext __Context, string __ListId, SPItemKey __ListItem, string ModerationStatus, string Comments)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected I4, but got Unknown
		Hashtable hashtable = new Hashtable();
		SPModerationStatusType val = (SPModerationStatusType)Enum.Parse(typeof(SPModerationStatusType), ModerationStatus, ignoreCase: true);
		Guid listGuid = GetListGuid(__Context, __ListId);
		hashtable.Add("_ModerationStatus", (int)val);
		if (Comments != null)
		{
			hashtable.Add("_ModerationComments", Comments);
		}
		ActivityHelper.DoCorrectUpdateMethod(__Context, __ListItem, listGuid, hashtable, hostInterface);
		if (null != __Context)
		{
			SPWeb web = __Context.Web;
			SPList list = web.Lists[listGuid];
			__Context.CacheFieldValue(list, __ListItem, "_ModerationStatus", (int)val);
			if (Comments != null)
			{
				__Context.CacheFieldValue(list, __ListItem, "_ModerationComments", Comments);
			}
		}
	}

	internal static string SubmitFile(ISharePointService hostInterface, WorkflowContext __Context, string Action, string Destination, string Explanation, string __ListId, SPItemKey __ListItem, Guid WorkflowInstanceId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		TimeSpan timeSpan = TimeSpan.MaxValue;
		int num = -1;
		string empty = string.Empty;
		OfficialFileResult val = (OfficialFileResult)0;
		string text = null;
		string name = Enum.GetName(typeof(OfficialFileResult), (object)(OfficialFileResult)6);
		if (null == __Context)
		{
			throw new ArgumentException();
		}
		SPWeb web = __Context.Web;
		Guid empty2 = Guid.Empty;
		SPItemKey empty3 = SPItemKey.Empty;
		if (string.IsNullOrEmpty(__ListId))
		{
			empty2 = GetListGuid(__Context, __Context.ListId);
			empty3 = new SPItemKey(__Context.ItemId);
		}
		else
		{
			empty2 = GetListGuid(__Context, __ListId);
			empty3 = __ListItem;
		}
		SPList val2 = web.Lists[empty2];
		if (val2.HasExternalDataSource)
		{
			throw new NotSupportedException();
		}
		if (SPItemKey.IsEmpty(empty3))
		{
			return name;
		}
		SPListItem listItem = __Context.GetListItem(val2, empty3);
		try
		{
			if (listItem.File != null)
			{
				num = ((SPMember)__Context.CurrentUser).ID;
				string loginName = ((SPPrincipal)__Context.CurrentUser).LoginName;
				SPOfficialFileHost val3 = new SPOfficialFileHost(false);
				val3.OfficialFileUrl = new Uri(Destination);
				try
				{
					val3.Action = (SPOfficialFileAction)Enum.Parse(typeof(SPOfficialFileAction), Action);
				}
				catch (ArgumentException)
				{
					throw;
				}
				val3.Explanation = Explanation;
				DateTime utcNow = DateTime.UtcNow;
				val = listItem.File.SendToOfficialFile(string.Empty, val3, loginName, (SPOfficialFileSubmissionMode)2, ref text);
				name = Enum.GetName(typeof(OfficialFileResult), val);
				timeSpan = DateTime.UtcNow.Subtract(utcNow);
			}
		}
		catch (SPException)
		{
		}
		finally
		{
			hostInterface.LogToHistoryList(WorkflowInstanceId, (SPWorkflowHistoryEventType)11, num, timeSpan, name, string.Empty, string.Empty);
		}
		return name;
	}

	internal static bool IsWorkflowCompilerTypeAuthorized(Type type)
	{
		Dictionary<string, IList<AuthorizedType>> dictionary = (Dictionary<string, IList<AuthorizedType>>)ConfigurationManager.GetSection("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
		Version version = new Version("4.0");
		string key = string.Format(CultureInfo.InvariantCulture, "v{0}.{1}", new object[2] { version.Major, version.Minor });
		if (null != dictionary)
		{
			dictionary.TryGetValue(key, out var value);
			return isAuthorized(value, type);
		}
		return true;
	}

	private static bool isAuthorized(IList<AuthorizedType> authorizedTypes, Type typeToAuthorize)
	{
		if (typeToAuthorize == null)
		{
			throw new ArgumentNullException("typeToAuthorize");
		}
		bool result = false;
		if (authorizedTypes != null)
		{
			foreach (AuthorizedType authorizedType in authorizedTypes)
			{
				if (authorizedType.RegularExpression.IsMatch(typeToAuthorize.AssemblyQualifiedName))
				{
					if (string.Compare(bool.FalseString, authorizedType.Authorized, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return false;
					}
					if (string.Compare(bool.TrueString, authorizedType.Authorized, StringComparison.OrdinalIgnoreCase) == 0)
					{
						result = true;
					}
				}
			}
		}
		return result;
	}

	public static Guid GetListGuid(WorkflowContext context, string listNameOrId)
	{
		try
		{
			if (null == context)
			{
				return new Guid(listNameOrId);
			}
			SPWeb web = context.Web;
			if (null == web)
			{
				return new Guid(listNameOrId);
			}
			SPList val = null;
			try
			{
				Guid guid = new Guid(listNameOrId);
				val = web.Lists[guid];
			}
			catch (FormatException)
			{
				val = web.Lists[listNameOrId];
			}
			return val.ID;
		}
		catch (Exception)
		{
			return default(Guid);
		}
	}

	public static SPContentTypeId GetDefaultContentTypeId(SPList list)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId result = SPContentTypeId.Empty;
		if (list.AllowContentTypes)
		{
			IList<SPContentType> contentTypeOrder = list.RootFolder.ContentTypeOrder;
			if (contentTypeOrder.Count > 0 && contentTypeOrder[0] != null)
			{
				result = contentTypeOrder[0].Id;
			}
		}
		return result;
	}

	internal static string IntValueFromModStatValue(string modstatValue)
	{
		int num = modstatValue.IndexOf(";#");
		if (num > 0)
		{
			return modstatValue.Substring(0, num);
		}
		return modstatValue;
	}

	internal static string QualifiedModStatValueFromIntValue(SPWeb web, string intvalue)
	{
		string text = intvalue.ToString();
		text += ";#";
		CultureInfo cultureInfo = null;
		bool flag = false;
		try
		{
			int language = (int)web.Language;
			if (language != Thread.CurrentThread.CurrentUICulture.LCID)
			{
				cultureInfo = Thread.CurrentThread.CurrentUICulture;
				flag = true;
				Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(language);
			}
			text += SPFieldModStat.TextFieldValueFromValue((object)intvalue);
		}
		finally
		{
			if (flag && cultureInfo != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo;
			}
		}
		return text;
	}

	internal static string StringValueFromModStatValue(string modstatValue)
	{
		int num = modstatValue.IndexOf(";#");
		if (num >= 0)
		{
			modstatValue = modstatValue.Substring(num + 2);
		}
		return modstatValue;
	}

	public static string GetFieldDisplayName(WorkflowContext context, string listNameOrId, string fieldName)
	{
		string result = fieldName;
		try
		{
			Guid listGuid = GetListGuid(context, listNameOrId);
			SPList val = context.Web.Lists[listGuid];
			if (val.HasExternalDataSource)
			{
				throw new NotImplementedException();
			}
			result = val.Fields.GetField(fieldName).Title;
		}
		catch (NotImplementedException)
		{
			throw;
		}
		catch
		{
		}
		return result;
	}

	private static object GetFieldValue(WorkflowContext context, Guid listId, int listItem, string fieldName, out SPFieldType type)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return GetFieldValue(context, listId, new SPItemKey(listItem), fieldName, out type);
	}

	private static object GetFieldValue(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName, out SPFieldType type)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected I4, but got Unknown
		SPWeb web = context.Web;
		object obj;
		try
		{
			SPList val = web.Lists[listId];
			if (val.HasExternalDataSource)
			{
				object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(listItem.Key);
				Identity val2 = new Identity(array);
				SPServiceContextNoHttpScope val3 = new SPServiceContextNoHttpScope(SPServiceContext.GetContext(val.ParentWeb.Site));
				try
				{
					if (!BdcClientUtil.CheckSupportedAuthConfiguration(val.DataSource.LobSystemInstance))
					{
						ULS.SendTraceTag(1731604589u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)50, "The security configuration of the LobSystemInstance does not permit running a workflow activity. Use Secure Store credentials for this LobSystemInstance to enable this scenario.");
						throw new NotSupportedException();
					}
					obj = val.DataSource.GetFieldValue(val2, fieldName);
					type = (SPFieldType)(int)val.Fields.GetField(fieldName).Type;
					if ((int)type == 4 && obj is DateTime)
					{
						obj = ConvertDateTimeToLocal(context, (DateTime)obj);
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			else
			{
				SPListItem listItem2 = context.GetListItem(val, listItem);
				obj = ((SPItem)listItem2)[fieldName];
				type = (SPFieldType)(int)((SPItem)listItem2).Fields.GetField(fieldName).Type;
				if ((int)type == 4)
				{
					DateTime value = (DateTime)obj;
					bool flag = 1 == 0;
					obj = DateTime.SpecifyKind(value, DateTimeKind.Local);
				}
				else if ((int)type == 23 && obj != null)
				{
					obj = QualifiedModStatValueFromIntValue(web, obj.ToString());
				}
			}
		}
		catch (NotImplementedException)
		{
			throw;
		}
		catch
		{
			obj = null;
			type = (SPFieldType)0;
		}
		return obj;
	}

	private static SPField GetField(WorkflowContext context, Guid listId, string fieldName)
	{
		try
		{
			return GetField(context.Web.Lists[listId], fieldName);
		}
		catch (NotImplementedException)
		{
			throw;
		}
		catch
		{
			return null;
		}
	}

	internal static SPField GetField(SPList list, string fieldName)
	{
		try
		{
			if (list.HasExternalDataSource)
			{
				throw new NotImplementedException();
			}
			return list.Fields.GetField(fieldName);
		}
		catch (NotImplementedException)
		{
			throw;
		}
		catch
		{
			return null;
		}
	}

	internal static SPFieldType GetFieldType(WorkflowContext context, Guid listId, string fieldName)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SPField field = GetField(context, listId, fieldName);
		if (null == field)
		{
			return (SPFieldType)0;
		}
		return field.Type;
	}

	public static string ResolveUserField(WorkflowContext context, object fvalue)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (fvalue is string fieldAsString)
		{
			return ResolveUserField(context, fieldAsString);
		}
		if (fvalue is IList)
		{
			return ResolveUserField(context, (IList)fvalue);
		}
		if (fvalue is SPUser)
		{
			return ResolveUserField((SPUser)fvalue);
		}
		return null;
	}

	private static SPUser GetUserById(WorkflowContext context, int id)
	{
		if (id <= 0)
		{
			return null;
		}
		if (id == ((SPMember)context.SUSite.SystemAccount).ID)
		{
			return context.SUSite.SystemAccount;
		}
		return context.Web.SiteUsers.GetByID(id);
	}

	private static string ResolveUserField(WorkflowContext context, string fieldAsString)
	{
		string text = null;
		int num = fieldAsString.IndexOf(';');
		try
		{
			string s = fieldAsString.Substring(0, num);
			text = ((SPPrincipal)GetUserById(context, int.Parse(s))).LoginName;
		}
		catch (Exception)
		{
			if (num < 0)
			{
				return fieldAsString;
			}
			if (fieldAsString.IndexOf(";#") == num)
			{
				return fieldAsString.Substring(num + 2);
			}
			return fieldAsString;
		}
		return text;
	}

	private static string ResolveUserField(WorkflowContext context, IList list)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (object item in list)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("; ");
			}
			stringBuilder.Append(ResolveUserField(context, item.ToString()));
		}
		return stringBuilder.ToString();
	}

	private static string ResolveUserField(SPUser user)
	{
		return ((SPPrincipal)user).LoginName;
	}

	private static SPQuery GenerateFindValueQuery(WorkflowContext context, string fieldNameInExternal, object fvalue, SPFieldType ftype)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Invalid comparison between Unknown and I4
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Invalid comparison between Unknown and I4
		string text = "<Where><Eq><FieldRef Name=\"" + fieldNameInExternal;
		text += "\"/><Value Type=\"";
		text += ((object)ftype).ToString();
		text += "\">";
		if (null != fvalue)
		{
			if ((int)ftype == 4 && fvalue is DateTime)
			{
				text += SPUtility.CreateISO8601DateTimeFromSystemDateTime((DateTime)fvalue);
			}
			else if ((int)ftype == 8 || (int)ftype == 19)
			{
				bool flag = false;
				if (fvalue is bool)
				{
					flag = (bool)fvalue;
				}
				else if (fvalue is string)
				{
					flag = bool.Parse((string)fvalue);
				}
				text += (flag ? "1" : "0");
			}
			else if ((int)ftype == 20)
			{
				string text2 = ResolveToDisplayName(context, fvalue);
				text = (string.IsNullOrEmpty(text2) ? (text + fvalue.ToString()) : (text + text2.ToString()));
			}
			else if ((int)ftype == 23)
			{
				if (fvalue != null)
				{
					text += StringValueFromModStatValue(fvalue.ToString());
				}
			}
			else
			{
				text += fvalue.ToString();
			}
		}
		text += "</Value></Eq></Where>";
		SPQuery val = new SPQuery();
		val.Query = text;
		val.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		return val;
	}

	public static DateTime MinimumSharePointDate()
	{
		return new DateTime(1900, 1, 1, 0, 0, 0);
	}

	public static bool WordsInTitle(WorkflowContext context, string listId, int listItem, string words)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return WordsInTitle(context, listId, new SPItemKey(listItem), words);
	}

	public static bool WordsInTitle(WorkflowContext context, string listId, SPItemKey listItem, string words)
	{
		return LookupString(context, listId, listItem, "Title")?.Contains(words) ?? false;
	}

	public static bool ModifiedInRange(WorkflowContext context, string listId, int listItem, DateTime first, DateTime second)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return ModifiedInRange(context, listId, new SPItemKey(listItem), first, second);
	}

	public static bool ModifiedInRange(WorkflowContext context, string listId, SPItemKey listItem, DateTime first, DateTime second)
	{
		first = ConvertDateTimeToLocal(context, first);
		second = ConvertDateTimeToLocal(context, second);
		DateTime dtOrig = LookupDateTime(context, listId, listItem, "Modified");
		dtOrig = ConvertDateTimeToLocal(context, dtOrig);
		if (first < second)
		{
			return dtOrig >= first && dtOrig <= second;
		}
		return dtOrig >= second && dtOrig <= first;
	}

	public static bool ModifiedBy(WorkflowContext context, string listId, int listItem, string name)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return ModifiedBy(context, listId, new SPItemKey(listItem), name);
	}

	public static bool ModifiedBy(WorkflowContext context, string listId, SPItemKey listItem, string name)
	{
		string text = LookupUser(context, listId, listItem, "Editor");
		return text != null && text == ResolveUsernameOrNull(context, name);
	}

	public static bool IsValidUser(WorkflowContext context, string listId, SPItemKey listItem, string name)
	{
		return null != ResolveUsernameOrNull(context, name);
	}

	public static bool CreatedInRange(WorkflowContext context, string listId, int listItem, DateTime first, DateTime second)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return CreatedInRange(context, listId, new SPItemKey(listItem), first, second);
	}

	public static bool CreatedInRange(WorkflowContext context, string listId, SPItemKey listItem, DateTime first, DateTime second)
	{
		first = ConvertDateTimeToLocal(context, first);
		second = ConvertDateTimeToLocal(context, second);
		DateTime dtOrig = LookupDateTime(context, listId, listItem, "Created");
		dtOrig = ConvertDateTimeToLocal(context, dtOrig);
		if (first < second)
		{
			return dtOrig >= first && dtOrig <= second;
		}
		return dtOrig >= second && dtOrig <= first;
	}

	public static bool CreatedBy(WorkflowContext context, string listId, int listItem, string name)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return CreatedBy(context, listId, new SPItemKey(listItem), name);
	}

	public static bool CreatedBy(WorkflowContext context, string listId, SPItemKey listItem, string name)
	{
		string text = LookupUser(context, listId, listItem, "Author");
		string text2 = ResolveUsernameOrNull(context, name);
		return text == text2;
	}

	public static bool FileTypeIs(WorkflowContext context, string listId, int listItem, string name)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		return FileTypeIs(context, listId, new SPItemKey(listItem), name);
	}

	public static bool FileTypeIs(WorkflowContext context, string listId, SPItemKey listItem, string name)
	{
		string text = LookupString(context, listId, listItem, "DocIcon");
		return text != null && text == name;
	}

	public static bool FileSizeIs(WorkflowContext context, string listId, int listItem, double lower, double upper)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return FileSizeIs(context, listId, new SPItemKey(listItem), lower, upper);
	}

	public static bool FileSizeIs(WorkflowContext context, string listId, SPItemKey listItem, double lower, double upper)
	{
		double num = ((lower < upper) ? lower : upper);
		double num2 = ((lower < upper) ? upper : lower);
		int num3 = LookupInt(context, listId, listItem, "File_x0020_Size");
		return (double)num3 >= num * 1024.0 && (double)num3 <= num2 * 1024.0;
	}

	private static bool CompareAsDouble(string comparison, double lhs, double rhs)
	{
		return CompareAsDouble(null, comparison, lhs, rhs);
	}

	private static bool CompareAsDouble(WorkflowContext context, string comparison, double lhs, double rhs)
	{
		return comparison switch
		{
			"Equal" => lhs == rhs, 
			"NotEqual" => lhs != rhs, 
			"GreaterThan" => lhs > rhs, 
			"GreaterThanOrEqual" => lhs >= rhs, 
			"LessThan" => lhs < rhs, 
			"LessThanOrEqual" => lhs <= rhs, 
			_ => false, 
		};
	}

	private static bool CompareAsInt(string comparison, int lhs, int rhs)
	{
		return CompareAsInt(null, comparison, lhs, rhs);
	}

	private static bool CompareAsInt(WorkflowContext context, string comparison, int lhs, int rhs)
	{
		return comparison switch
		{
			"Equal" => lhs == rhs, 
			"NotEqual" => lhs != rhs, 
			"GreaterThan" => lhs > rhs, 
			"GreaterThanOrEqual" => lhs >= rhs, 
			"LessThan" => lhs < rhs, 
			"LessThanOrEqual" => lhs <= rhs, 
			_ => false, 
		};
	}

	private static bool CompareAsUint(string comparison, uint lhs, uint rhs)
	{
		return CompareAsUint(null, comparison, lhs, rhs);
	}

	private static bool CompareAsUint(WorkflowContext context, string comparison, uint lhs, uint rhs)
	{
		return comparison switch
		{
			"Equal" => lhs == rhs, 
			"NotEqual" => lhs != rhs, 
			"GreaterThan" => lhs > rhs, 
			"GreaterThanOrEqual" => lhs >= rhs, 
			"LessThan" => lhs < rhs, 
			"LessThanOrEqual" => lhs <= rhs, 
			_ => false, 
		};
	}

	private static bool CompareAsDateTime(string comparison, DateTime lhs, DateTime rhs)
	{
		return CompareAsDateTime(null, comparison, lhs, rhs);
	}

	private static bool CompareAsDateTime(WorkflowContext context, string comparison, DateTime lhs, DateTime rhs)
	{
		lhs = ConvertDateTimeToLocal(context, lhs);
		rhs = ConvertDateTimeToLocal(context, rhs);
		return comparison switch
		{
			"Equal" => lhs == rhs, 
			"NotEqual" => lhs != rhs, 
			"EqualNoTime" => lhs.Date == rhs.Date, 
			"NotEqualNoTime" => lhs.Date != rhs.Date, 
			"GreaterThan" => lhs > rhs, 
			"GreaterThanOrEqual" => lhs >= rhs, 
			"LessThan" => lhs < rhs, 
			"LessThanOrEqual" => lhs <= rhs, 
			_ => false, 
		};
	}

	internal static DateTime ConvertDateTimeToLocal(WorkflowContext context, DateTime dtOrig)
	{
		return ConvertDateTimeToLocal(context, dtOrig, useUserRegionalSettings: false);
	}

	internal static DateTime ConvertDateTimeToLocal(WorkflowContext context, DateTime dtOrig, bool useUserRegionalSettings)
	{
		if (dtOrig.Kind == DateTimeKind.Local || dtOrig == DateTime.MinValue)
		{
			return dtOrig;
		}
		if (context == null)
		{
			return dtOrig.ToLocalTime();
		}
		DateTime value = ((!useUserRegionalSettings || context.CurrentUser == null || context.CurrentUser.RegionalSettings == null) ? context.Web.RegionalSettings.TimeZone.UTCToLocalTime(dtOrig) : context.CurrentUser.RegionalSettings.TimeZone.UTCToLocalTime(dtOrig));
		return DateTime.SpecifyKind(value, DateTimeKind.Local);
	}

	internal static DateTime ConvertDateTimeToUtc(WorkflowContext context, DateTime dtOrig)
	{
		if (dtOrig.Kind != DateTimeKind.Local || dtOrig == DateTime.MinValue)
		{
			return dtOrig;
		}
		if (context == null)
		{
			return dtOrig.ToUniversalTime();
		}
		DateTime value = context.Web.RegionalSettings.TimeZone.LocalTimeToUTC(dtOrig);
		return DateTime.SpecifyKind(value, DateTimeKind.Utc);
	}

	private static bool CompareAsStringOne(string comparison, string lhs, string rhs)
	{
		return CompareAsStringOne(null, comparison, lhs, rhs);
	}

	private static bool CompareAsStringOne(WorkflowContext context, string comparison, string lhs, string rhs)
	{
		CultureInfo culture = CultureInfo.InvariantCulture;
		if (context != null)
		{
			culture = context.Web.Locale;
		}
		return comparison switch
		{
			"Equal" => 0 == string.Compare(lhs, rhs, ignoreCase: false, culture), 
			"EqualNoCase" => 0 == string.Compare(lhs, rhs, ignoreCase: true, culture), 
			"NotEqual" => 0 != string.Compare(lhs, rhs, ignoreCase: false, culture), 
			"NotEqualNoCase" => 0 != string.Compare(lhs, rhs, ignoreCase: true, culture), 
			"StartsWith" => rhs.Length == 0 || lhs.StartsWith(rhs, ignoreCase: false, culture), 
			"NotStartsWith" => rhs.Length != 0 && !lhs.StartsWith(rhs, ignoreCase: false, culture), 
			"EndsWith" => rhs.Length == 0 || lhs.EndsWith(rhs, ignoreCase: false, culture), 
			"NotEndsWith" => rhs.Length != 0 && !lhs.EndsWith(rhs, ignoreCase: false, culture), 
			"Contains" => rhs.Length == 0 || lhs.IndexOf(rhs) >= 0, 
			"NotContains" => rhs.Length != 0 && lhs.IndexOf(rhs) < 0, 
			"ContainsNoCase" => rhs.Length == 0 || lhs.IndexOf(rhs, StringComparison.InvariantCultureIgnoreCase) >= 0, 
			"Matches" => Regex.IsMatch(lhs, rhs), 
			"IsEmpty" => lhs == null || 0 == lhs.Length, 
			_ => false, 
		};
	}

	private static int opAt(string str, string op, out int opLength)
	{
		opLength = 0;
		int num = str.IndexOf(op);
		if (num >= 0)
		{
			opLength = op.Length;
			if (num > 0 && ' ' == str[num - 1])
			{
				num--;
				opLength++;
			}
			int num2 = num + opLength;
			if (num2 < str.Length - 1 && ' ' == str[num2])
			{
				opLength++;
			}
		}
		return num;
	}

	private static bool CompareAsString(string comparison, string lhs, string rhs)
	{
		return CompareAsString(null, comparison, lhs, rhs);
	}

	private static bool CompareAsString(WorkflowContext context, string comparison, string lhs, string rhs)
	{
		if ("IsEmpty" == comparison)
		{
			return 0 == lhs.Length;
		}
		if ("NotIsEmpty" == comparison)
		{
			return 0 != lhs.Length;
		}
		if ("Matches" == comparison || rhs.Length < 2)
		{
			return CompareAsStringOne(comparison, lhs, rhs);
		}
		bool flag = false;
		bool flag2 = true;
		string text = rhs;
		while (text.Length > 0)
		{
			int num = -1;
			int num2 = -1;
			int opLength = 0;
			int num3 = opAt(text, "||", out opLength);
			int opLength2 = 0;
			int num4 = opAt(text, "&&", out opLength2);
			if (num4 > 0 && (-1 == num3 || num4 < num3))
			{
				num = num4;
				num2 = opLength2;
			}
			else if (num3 > 0)
			{
				num = num3;
				num2 = opLength;
			}
			else
			{
				num = text.Length;
			}
			flag = ((!flag2) ? (flag & CompareAsStringOne(comparison, lhs, text.Substring(0, num))) : (flag | CompareAsStringOne(comparison, lhs, text.Substring(0, num))));
			if (num == text.Length)
			{
				break;
			}
			flag2 = num == num3;
			text = text.Substring(num + num2);
		}
		return flag;
	}

	public static bool Compare(string comparison, object lhsValue, object rhsValue)
	{
		return Compare(null, comparison, lhsValue, rhsValue);
	}

	public static bool Compare(WorkflowContext context, string comparison, object lhsValue, object rhsValue)
	{
		bool result = false;
		try
		{
			if (comparison == "IsNull")
			{
				return lhsValue == null;
			}
			if (comparison == "NotIsNull")
			{
				return lhsValue != null;
			}
			if (null == lhsValue)
			{
				if (comparison == "IsEmpty")
				{
					return true;
				}
				if (comparison == "NotIsEmpty")
				{
					return false;
				}
				if (rhsValue == null)
				{
					return comparison == "Equal";
				}
				return comparison == "NotEqual";
			}
			if (null == rhsValue)
			{
				if (!(comparison == "IsEmpty") && !(comparison == "NotIsEmpty"))
				{
					return comparison == "NotEqual";
				}
				rhsValue = "";
			}
			Debug.Assert(lhsValue != null && null != rhsValue);
			if (lhsValue is Enum)
			{
				lhsValue = lhsValue.ToString();
			}
			if (lhsValue is double lhs)
			{
				double rhs = (double)rhsValue;
				result = CompareAsDouble(context, comparison, lhs, rhs);
			}
			else if (lhsValue is uint lhs2)
			{
				uint rhs2 = (uint)rhsValue;
				result = CompareAsUint(context, comparison, lhs2, rhs2);
			}
			else if (lhsValue is int lhs3)
			{
				int rhs3 = (int)rhsValue;
				result = CompareAsInt(context, comparison, lhs3, rhs3);
			}
			else if (lhsValue is DateTime lhs4)
			{
				DateTime rhs4 = (DateTime)rhsValue;
				result = CompareAsDateTime(context, comparison, lhs4, rhs4);
			}
			else if (lhsValue is string)
			{
				string lhs5 = ((lhsValue is string) ? ((string)lhsValue) : lhsValue.ToString());
				string rhs5 = ((rhsValue is string) ? ((string)rhsValue) : rhsValue.ToString());
				result = CompareAsString(context, comparison, lhs5, rhs5);
			}
			else if (comparison == "Equal")
			{
				result = lhsValue.Equals(rhsValue);
			}
			else if (comparison == "NotEqual")
			{
				result = !lhsValue.Equals(rhsValue);
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static bool TestListItem(WorkflowContext context, string listIdOrName, int listItem, string fieldName, string comparison, object value)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		return TestListItem(context, listIdOrName, new SPItemKey(listItem), fieldName, comparison, value);
	}

	public static bool TestListItem(WorkflowContext context, string listIdOrName, SPItemKey listItem, string fieldName, string comparison, object value)
	{
		return TestListItem(context, GetListGuid(context, listIdOrName), listItem, fieldName, comparison, value);
	}

	public static bool TestListItem(WorkflowContext context, Guid listId, int listItem, string fieldName, string comparison, object value)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		return TestListItem(context, listId, new SPItemKey(listItem), fieldName, comparison, value);
	}

	public static bool TestListItem(WorkflowContext context, Guid listId, SPItemKey listItem, string fieldName, string comparison, object value)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Invalid comparison between Unknown and I4
		bool flag = false;
		object obj = null;
		SPFieldType type = GetFieldType(context, listId, fieldName);
		obj = ((!(value is string) || LooksLikeInternal(type, (string)value)) ? GetFieldValue(context, listId, listItem, fieldName, out type) : LookupFriendlyString(context, listId, listItem, fieldName));
		if (null == obj)
		{
			if (comparison == "IsNull" || comparison == "IsEmpty")
			{
				return true;
			}
			if (value == null)
			{
				return comparison == "Equal";
			}
			return comparison == "NotEqual";
		}
		if (null == value && comparison != "IsNull" && comparison != "IsEmpty")
		{
			return comparison == "NotEqual";
		}
		int result = -1;
		int result2 = -1;
		if ((int)type == 23 && (comparison == "Equal" || comparison == "NotEqual") && int.TryParse(IntValueFromModStatValue(obj.ToString()), out result) && int.TryParse(IntValueFromModStatValue(value.ToString()), out result2))
		{
			bool flag2 = result == result2;
			return (comparison == "Equal") ? flag2 : (!flag2);
		}
		CultureInfo provider = CultureInfo.InvariantCulture;
		if (context != null)
		{
			provider = CurrentCulture(context);
		}
		if (obj is uint)
		{
			uint rhs = uint.Parse(value.ToString(), provider);
			uint lhs = (uint)obj;
			flag = CompareAsUint(context, comparison, lhs, rhs);
		}
		else if (obj is int)
		{
			int rhs2 = int.Parse(value.ToString());
			int lhs2 = (int)obj;
			flag = CompareAsInt(context, comparison, lhs2, rhs2);
		}
		else if (obj is double)
		{
			double rhs3 = double.Parse(value.ToString(), provider);
			double lhs3 = (double)obj;
			flag = CompareAsDouble(context, comparison, lhs3, rhs3);
		}
		else if (obj is DateTime)
		{
			DateTime rhs4 = ((value is DateTime) ? ((DateTime)value) : DateTime.Parse(value.ToString(), provider));
			DateTime lhs4 = (DateTime)obj;
			flag = CompareAsDateTime(context, comparison, lhs4, rhs4);
		}
		else
		{
			string rhs5 = ((value is string) ? ((string)value) : value.ToString());
			string lhs5 = ((obj is string) ? ((string)obj) : obj.ToString());
			flag = CompareAsString(context, comparison, lhs5, rhs5);
		}
		return flag;
	}

	public static bool FileExistInWeb(WorkflowContext context, string strUrl)
	{
		SPWeb web = context.Web;
		try
		{
			SPFile file = web.GetFile(strUrl);
			if (file.Exists)
			{
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static string EnsureLooksLikeLoginName(object value)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (value is string)
		{
			return (string)value;
		}
		if (value is SPUser)
		{
			return ((SPPrincipal)(SPUser)value).LoginName;
		}
		return value.ToString();
	}

	public static string ResolveUsernameOrNull(WorkflowContext context, string username)
	{
		username = username.Trim();
		if (null == context)
		{
			return null;
		}
		SPWeb val = null;
		val = context.SUWeb;
		if (null == val)
		{
			return null;
		}
		SPUserCollection siteUsers = val.SiteUsers;
		if (null == siteUsers)
		{
			return null;
		}
		try
		{
			SPUser val2 = siteUsers[username];
			if (val2 != null && !string.IsNullOrEmpty(((SPPrincipal)val2).LoginName))
			{
				return ((SPPrincipal)val2).LoginName;
			}
		}
		catch (SPException)
		{
		}
		SPGroupCollection siteGroups = val.SiteGroups;
		SPGroup val3 = null;
		try
		{
			val3 = siteGroups[username];
		}
		catch (SPException)
		{
		}
		if (val3 != null && !string.IsNullOrEmpty(((SPPrincipal)val3).Name))
		{
			return ((SPPrincipal)val3).Name;
		}
		try
		{
			SPPrincipalInfo val4 = ResolveSPPrincipalInfoFromString(context, username);
			if (val4 != null && !string.IsNullOrEmpty(val4.LoginName))
			{
				return val4.LoginName;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static string ResolveToEmailName(WorkflowContext context, string username)
	{
		username = username.Trim();
		if (null == context)
		{
			return username;
		}
		SPWeb val = null;
		val = context.SUWeb;
		if (null == val)
		{
			return username;
		}
		SPUserCollection siteUsers = val.SiteUsers;
		try
		{
			SPUser val2 = siteUsers[username];
			if (val2 != null && !string.IsNullOrEmpty(val2.Email))
			{
				return val2.Email;
			}
		}
		catch (SPException)
		{
		}
		SPGroupCollection siteGroups = val.SiteGroups;
		SPGroup val3 = null;
		try
		{
			val3 = siteGroups[username];
		}
		catch (SPException)
		{
		}
		if (val3 != null)
		{
			string text = val3.DistributionGroupAlias;
			if (text == null || text.Length == 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				siteUsers = val3.Users;
				for (int i = 0; i < ((SPBaseCollection)val3.Users).Count; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(";");
					}
					stringBuilder.Append(val3.Users[i].Email);
				}
				text = stringBuilder.ToString();
			}
			return text;
		}
		try
		{
			SPPrincipalInfo val4 = ResolveSPPrincipalInfoFromString(context, username);
			if (val4 != null && !string.IsNullOrEmpty(val4.Email))
			{
				return val4.Email;
			}
		}
		catch
		{
		}
		return username;
	}

	internal static bool ResolveToUserNameInternal(WorkflowContext context, string emailAddress, out SPPrincipalInfo principal)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		principal = null;
		try
		{
			principal = ResolveSPPrincipalInfoFromString(context, emailAddress);
			if (principal == null)
			{
				return false;
			}
			if (principal.PrincipalId == -1 && context != null && ((int)principal.PrincipalType == 1 || (int)principal.PrincipalType == 4))
			{
				context.SUWeb.SiteUsers.Add(principal.LoginName, principal.Email, principal.DisplayName, (string)null);
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	public static string ResolveToUserName(WorkflowContext context, string emailAddress)
	{
		if (emailAddress == null)
		{
			return string.Empty;
		}
		if (ResolveToUserNameInternal(context, emailAddress, out var principal))
		{
			return principal.LoginName;
		}
		return emailAddress;
	}

	public static string ResolveToDisplayName(WorkflowContext context, object userNameObj)
	{
		if (userNameObj == null)
		{
			return string.Empty;
		}
		string text = userNameObj.ToString();
		try
		{
			SPPrincipalInfo val = ResolveSPPrincipalInfoFromString(context, text);
			if (val != null)
			{
				return val.DisplayName;
			}
		}
		catch (Exception)
		{
		}
		return text;
	}

	private static SPPrincipalInfo ResolveSPPrincipalInfoFromString(WorkflowContext context, string resolveFromString)
	{
		SPPrincipalInfo val = null;
		if (context != null && context.SUWeb != null)
		{
			return SPUtility.ResolvePrincipal(context.SUWeb, resolveFromString, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
		}
		return SPUtility.ResolveWindowsPrincipal((SPWebApplication)null, resolveFromString, (SPPrincipalType)15, true);
	}

	public static int GetUserId(WorkflowContext context, object userNameObj)
	{
		try
		{
			return ((SPMember)context.Web.AllUsers[(string)userNameObj]).ID;
		}
		catch (InvalidCastException)
		{
			return -1;
		}
		catch (SPException)
		{
			return -1;
		}
	}

	public static CultureInfo CurrentCulture(WorkflowContext context)
	{
		if (context != null)
		{
			return context.Web.Locale;
		}
		return CultureInfo.CurrentCulture;
	}

	public static CultureInfo CurrentUICulture(WorkflowContext context)
	{
		if (context != null)
		{
			return new CultureInfo((int)context.Web.Language, useUserOverride: false);
		}
		return CultureInfo.CurrentUICulture;
	}

	internal static string GetStringValue(string variableName, Activity activity, WorkflowContext context)
	{
		string text = null;
		try
		{
			Type type = activity.GetType();
			FieldInfo field = type.GetField(variableName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			object obj = null;
			if (field != null)
			{
				obj = field.GetValue(activity);
			}
			else
			{
				PropertyInfo property = type.GetProperty(variableName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
				obj = property.GetValue(activity, null);
			}
			text = ToString(context, obj);
		}
		catch (Exception ex)
		{
			text = string.Empty;
			string text2 = ((context == null) ? string.Format(CultureInfo.InvariantCulture, "Getting Workflow variable {0} caused an exception: {1}", new object[2]
			{
				variableName,
				ex.ToString()
			}) : string.Format(CultureInfo.InvariantCulture, "Getting Workflow variable {0} in workflow with Workflow Instance ID {1} caused an exception: {2}", new object[3]
			{
				variableName,
				context.WorkflowInstanceId.ToString(),
				ex.ToString()
			}));
			ULS.SendTraceTag(1650814262u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)100, text2);
		}
		if (null == text)
		{
			text = string.Empty;
			string text2 = ((context == null) ? string.Format(CultureInfo.InvariantCulture, "Workflow variable {0} was null when a value was expected.", new object[1] { variableName }) : string.Format(CultureInfo.InvariantCulture, "Workflow variable {0} was null when a value was expected in workflow with Workflow Instance ID {1}.", new object[2]
			{
				variableName,
				context.WorkflowInstanceId.ToString()
			}));
			ULS.SendTraceTag(1650814263u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)100, text2);
		}
		return text;
	}

	public static string DynamicStringForCondition(WorkflowContext context, Activity activity, string str, params object[] parameters)
	{
		return DynamicStringInternal(context, activity, str, forXml: false, forConditions: true, contextNullOk: false, parameters);
	}

	public static string DynamicStringForXml(WorkflowContext context, Activity activity, string str)
	{
		return DynamicStringInternal(context, activity, str, forXml: true, forConditions: false, contextNullOk: false, new object[0]);
	}

	public static string DynamicString(WorkflowContext context, Activity activity, string str)
	{
		return DynamicStringInternal(context, activity, str, forXml: false, forConditions: false, contextNullOk: false, new object[0]);
	}

	public static string DynamicString(Activity activity, string str)
	{
		return DynamicStringInternal(null, activity, str, forXml: false, forConditions: false, contextNullOk: true, new object[0]);
	}

	private static string DynamicStringInternal(WorkflowContext context, Activity activity, string str, bool forXml, bool forConditions, bool contextNullOk, object[] parameters)
	{
		if ((context == null && !contextNullOk) || activity == null)
		{
			return str;
		}
		Debug.Assert((forConditions && parameters != null) || (!forConditions && (parameters == null || parameters.Length == 0)));
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		Activity activity2 = activity;
		while (activity2.Parent != null)
		{
			activity2 = activity2.Parent;
		}
		CompositeActivity compositeActivity = null;
		if (activity != null)
		{
			compositeActivity = activity.Parent;
		}
		StringBuilder stringBuilder = new StringBuilder(str.Length);
		StringBuilder stringBuilder2 = new StringBuilder(str.Length);
		StringBuilder stringBuilder3 = stringBuilder;
		int num = 0;
		int num2 = str.Length - 1;
		int i;
		for (i = 0; i < num2; i++)
		{
			if (str[i] == '\\')
			{
				stringBuilder3.Append(str[i + 1]);
				i++;
			}
			else if ('[' == str[i] && '%' == str[i + 1])
			{
				stringBuilder2.Length = 0;
				stringBuilder3 = stringBuilder2;
				i++;
			}
			else if (stringBuilder3 == stringBuilder2 && '%' == str[i] && ']' == str[i + 1])
			{
				string text;
				if (forConditions)
				{
					text = parameters[num++].ToString();
				}
				else
				{
					string text2 = stringBuilder2.ToString();
					int num3 = text2.IndexOf('.');
					if (num3 == -1)
					{
						text = GetStringValue(text2, activity2, context);
					}
					else if (compositeActivity != null)
					{
						string activityQualifiedName = text2.Substring(0, num3);
						string variableName = text2.Substring(num3 + 1);
						Activity activityByName = compositeActivity.GetActivityByName(activityQualifiedName, withinThisActivityOnly: false);
						text = GetStringValue(variableName, activityByName, context);
					}
					else
					{
						text = string.Empty;
					}
				}
				if (forXml)
				{
					text = SPHttpUtility.XmlValueEncode(text);
				}
				stringBuilder.Append(text);
				stringBuilder3 = stringBuilder;
				i++;
			}
			else
			{
				stringBuilder3.Append(str[i]);
			}
		}
		if (i == num2)
		{
			stringBuilder.Append(str[i]);
		}
		return stringBuilder.ToString();
	}

	public static string ProcessStringField(string str, Activity activity, WorkflowContext context)
	{
		StringBuilder stringBuilder = new StringBuilder(str.Length);
		StringBuilder stringBuilder2 = new StringBuilder(str.Length);
		StringBuilder stringBuilder3 = stringBuilder;
		for (int i = 0; i < str.Length; i++)
		{
			if (str[i] == '\\')
			{
				stringBuilder3.Append(str[i + 1]);
				i++;
			}
			else if ('[' == str[i] && '%' == str[i + 1])
			{
				stringBuilder2.Length = 0;
				stringBuilder3 = stringBuilder2;
				i++;
			}
			else if (stringBuilder3 == stringBuilder2 && '%' == str[i] && ']' == str[i + 1])
			{
				stringBuilder.Append(GetStringValue(stringBuilder2.ToString(), activity, context));
				stringBuilder3 = stringBuilder;
				i++;
			}
			else
			{
				stringBuilder3.Append(str[i]);
			}
		}
		return stringBuilder.ToString();
	}

	public static DateTime CurrentDate(WorkflowContext context, Guid listId, int listItem)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		return CurrentDate(context, listId, new SPItemKey(listItem));
	}

	public static DateTime CurrentDate(WorkflowContext context, Guid listId, SPItemKey listItem)
	{
		DateTime utcNow = DateTime.UtcNow;
		return ConvertToLocalMidnight(context, utcNow);
	}

	public static DateTime CurrentDate()
	{
		return CurrentDate(null, Guid.Empty, 0);
	}

	private static DateTime ConvertToLocalMidnight(WorkflowContext context, DateTime dateIn)
	{
		dateIn = ConvertDateTimeToLocal(context, dateIn);
		return new DateTime(dateIn.Year, dateIn.Month, dateIn.Day, 0, 0, 0, DateTimeKind.Local);
	}

	public static DateTime CurrentDate(WorkflowContext context, string listIdOrName, int listItem)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		return CurrentDate(context, listIdOrName, new SPItemKey(listItem));
	}

	public static DateTime CurrentDate(WorkflowContext context, string listIdOrName, SPItemKey listItem)
	{
		return CurrentDate(context, GetListGuid(context, listIdOrName), listItem);
	}

	public static string ToString(WorkflowContext context, object val)
	{
		if (null == val)
		{
			return null;
		}
		if (val is string)
		{
			return (string)val;
		}
		if (val.GetType() == typeof(DateTime))
		{
			DateTime dtOrig = (DateTime)val;
			dtOrig = ConvertDateTimeToLocal(context, dtOrig);
			if (context != null)
			{
				return dtOrig.ToString(CurrentCulture(context));
			}
			return dtOrig.ToString();
		}
		return val.ToString();
	}

	public static ArrayList GetArrayList(WorkflowContext context, params object[] elements)
	{
		return new ArrayList(elements);
	}

	public static DateTime DoubleToDateTimeAsSecondsExceptNull(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (!(val is double))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		try
		{
			return MinimumSharePointDate().AddSeconds((double)val);
		}
		catch (ArgumentOutOfRangeException)
		{
			throw new CoercionException(context, "CoercionResultExceedsLimits");
		}
	}

	public static DateTime Int32ToDateTimeAsSecondsExceptNull(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (!(val is int))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		try
		{
			return MinimumSharePointDate().AddSeconds((int)val);
		}
		catch (ArgumentOutOfRangeException)
		{
			throw new CoercionException(context, "CoercionResultExceedsLimits");
		}
	}

	public static DateTime Int64ToDateTimeAsSecondsExceptNull(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (!(val is long))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		try
		{
			return MinimumSharePointDate().AddSeconds((long)val);
		}
		catch (ArgumentOutOfRangeException)
		{
			throw new CoercionException(context, "CoercionResultExceedsLimits");
		}
	}

	public static double DateTimeToDoubleAsSecondsExceptNull(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (!(val is DateTime))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		try
		{
			return ((DateTime)val - MinimumSharePointDate()).TotalSeconds;
		}
		catch (ArgumentOutOfRangeException)
		{
			throw new CoercionException(context, "CoercionResultExceedsLimits");
		}
	}

	public static int DateTimeToInt32AsSecondsExceptNull(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (!(val is DateTime))
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
		try
		{
			return (int)((DateTime)val - MinimumSharePointDate()).TotalSeconds;
		}
		catch (ArgumentOutOfRangeException)
		{
			throw new CoercionException(context, "CoercionResultExceedsLimits");
		}
	}

	public static string ToStringExceptNull(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (val is string)
		{
			return (string)val;
		}
		if (val.GetType() == typeof(DateTime))
		{
			DateTime dtOrig = (DateTime)val;
			dtOrig = ConvertDateTimeToLocal(context, dtOrig);
			if (context != null)
			{
				return dtOrig.ToString(CurrentCulture(context));
			}
			return dtOrig.ToString();
		}
		return val.ToString();
	}

	public static double ToDouble(WorkflowContext context, object val)
	{
		if (null == val)
		{
			return 0.0;
		}
		return ToDoubleExceptNull(context, val);
	}

	public static DateTime ToDateTime(WorkflowContext context, object val)
	{
		if (null == val)
		{
			return MinimumSharePointDate();
		}
		return ToDateTimeExceptNull(context, val);
	}

	public static int ToInt32(WorkflowContext context, object val)
	{
		if (null == val)
		{
			return 0;
		}
		return ToInt32ExceptNull(context, val);
	}

	public static SPItemKey ToSPItemKey(WorkflowContext context, object val)
	{
		if (null == val)
		{
			return SPItemKey.Empty;
		}
		return ToSPItemKeyExceptNull(context, val);
	}

	public static double ToDoubleExceptNull(WorkflowContext context, object val)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (val is string)
		{
			try
			{
				return double.Parse((string)val);
			}
			catch (FormatException)
			{
				throw new CoercionException(context, "CoercionIncorrectFormat");
			}
			catch (OverflowException)
			{
				throw new CoercionException(context, "CoercionResultExceedsLimits");
			}
		}
		if (val is bool)
		{
			return ((bool)val) ? 1 : 0;
		}
		if (val is SPItemKey)
		{
			return ((SPItemKey)val).Id;
		}
		if (val is DateTime)
		{
			return DateTimeToDoubleAsSecondsExceptNull(context, val);
		}
		Type type = Type.GetType("System.Double");
		try
		{
			if (type.IsAssignableFrom(val.GetType()))
			{
				return (double)val;
			}
			return (double)TypeDescriptor.GetConverter(val).ConvertTo(val, type);
		}
		catch (InvalidCastException)
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
	}

	public static int ToInt32ExceptNull(WorkflowContext context, object val)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (val is string)
		{
			try
			{
				if (!string.IsNullOrEmpty((string)val) && ((string)val).Contains(";#"))
				{
					SPFieldLookupValue val2 = new SPFieldLookupValue((string)val);
					return val2.LookupId;
				}
				return int.Parse((string)val);
			}
			catch (FormatException)
			{
				throw new CoercionException(context, "CoercionIncorrectFormat");
			}
			catch (OverflowException)
			{
				throw new CoercionException(context, "CoercionResultExceedsLimits");
			}
			catch (ArgumentException)
			{
				throw new CoercionException(context, "CoercionIncorrectFormat");
			}
		}
		if (val is bool)
		{
			return ((bool)val) ? 1 : 0;
		}
		if (val is SPItemKey)
		{
			return ((SPItemKey)val).Id;
		}
		if (val is DateTime)
		{
			return DateTimeToInt32AsSecondsExceptNull(context, val);
		}
		Type type = Type.GetType("System.Int32");
		try
		{
			if (type.IsAssignableFrom(val.GetType()))
			{
				return (int)val;
			}
			return (int)TypeDescriptor.GetConverter(val).ConvertTo(val, type);
		}
		catch (InvalidCastException)
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
	}

	public static bool ToBooleanExceptNull(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (val is string)
		{
			try
			{
				return bool.Parse((string)val);
			}
			catch (FormatException)
			{
				throw new CoercionException(context, "CoercionIncorrectFormat");
			}
			catch (OverflowException)
			{
				throw new CoercionException(context, "CoercionResultExceedsLimits");
			}
		}
		Type type = Type.GetType("System.Boolean");
		try
		{
			if (type.IsAssignableFrom(val.GetType()))
			{
				return (bool)val;
			}
			return (bool)TypeDescriptor.GetConverter(val).ConvertTo(val, type);
		}
		catch (InvalidCastException)
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
	}

	public static SPItemKey AsSPItemKeyExceptNullNoConvert(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (val is SPItemKey)
		{
			return (SPItemKey)((val is SPItemKey) ? val : null);
		}
		throw new CoercionException(context, "CoercionIncorrectFormat");
	}

	public static SPItemKey ToSPItemKeyExceptNull(WorkflowContext context, object val)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (val is SPItemKey)
		{
			return (SPItemKey)val;
		}
		if (val is int)
		{
			return new SPItemKey((int)val);
		}
		if (val is string)
		{
			return new SPItemKey((string)val);
		}
		throw new CoercionException(context, "CoercionIncorrectFormat");
	}

	public static bool IsNotNullZeroEmptyFalse(WorkflowContext context, object val)
	{
		if (null == val)
		{
			return false;
		}
		if (val is string)
		{
			if (((string)val).Length == 0)
			{
				return false;
			}
			try
			{
				return bool.Parse((string)val);
			}
			catch (FormatException)
			{
				return true;
			}
		}
		if (val is int)
		{
			return (int)val != 0;
		}
		if (val is long)
		{
			return (long)val != 0;
		}
		if (val is double)
		{
			return (double)val != 0.0;
		}
		if (val is DateTime dateTime)
		{
			return dateTime.CompareTo(MinimumSharePointDate()) != 0;
		}
		if (!(val is bool result))
		{
			Debug.Assert(condition: false, "Not all possible types covered!");
			return false;
		}
		return result;
	}

	public static DateTime ToDateTimeExceptNull(WorkflowContext context, object val)
	{
		if (null == val)
		{
			throw new CoercionException(context, "CoercionValueNullMessage");
		}
		if (val is string)
		{
			try
			{
				return DateTime.SpecifyKind(DateTime.Parse((string)val), DateTimeKind.Local);
			}
			catch (FormatException)
			{
				throw new CoercionException(context, "CoercionIncorrectFormat");
			}
			catch (OverflowException)
			{
				throw new CoercionException(context, "CoercionResultExceedsLimits");
			}
		}
		if (val is double)
		{
			return DoubleToDateTimeAsSecondsExceptNull(context, val);
		}
		if (val is int)
		{
			return Int32ToDateTimeAsSecondsExceptNull(context, val);
		}
		if (val is long)
		{
			return Int64ToDateTimeAsSecondsExceptNull(context, val);
		}
		Type typeFromHandle = typeof(DateTime);
		try
		{
			if (typeFromHandle.IsAssignableFrom(val.GetType()))
			{
				return (DateTime)val;
			}
			try
			{
				return (DateTime)TypeDescriptor.GetConverter(val).ConvertTo(val, typeFromHandle);
			}
			catch (NotSupportedException)
			{
				throw new CoercionException(context, "CoercionIncorrectFormat");
			}
		}
		catch (InvalidCastException)
		{
			throw new CoercionException(context, "CoercionIncorrectFormat");
		}
	}

	internal static T GetHostInterface<T>(ActivityExecutionContext provider)
	{
		T val = (T)provider.GetService(typeof(T));
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		return val;
	}

	public static bool ExceptionDoesNotDisableWorkflow(Exception e, ref string message)
	{
		if (e is PersistenceException && e.InnerException != null)
		{
			e = e.InnerException;
		}
		if (e is UnauthorizedAccessException)
		{
			return true;
		}
		if (e is CoercionException)
		{
			message = ((CoercionException)e).Message;
			return true;
		}
		if (e is SPException)
		{
			SPException ex = (SPException)(object)((e is SPException) ? e : null);
			if (ex.ErrorCode == -2130575339 || ex.ErrorCode == -2130575306 || ex.ErrorCode == -2130245362 || ex.ErrorCode == -2147024738 || ex.ErrorCode == -2130575336)
			{
				return true;
			}
		}
		return false;
	}

	internal static void LogError(WorkflowContext context, string outcome, string errorString)
	{
		if (context == null || outcome == null || string.IsNullOrEmpty(errorString))
		{
			throw new ArgumentException();
		}
		SPWorkflow.CreateHistoryEvent(context.Web, WorkflowEnvironment.WorkflowInstanceId, 10, (SPMember)(object)context.CurrentUser, TimeSpan.MinValue, outcome, errorString, string.Empty);
	}
}
