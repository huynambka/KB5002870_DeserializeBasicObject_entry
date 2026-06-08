using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ServerStub(typeof(SPUtility), TargetTypeId = "{16f43e7e-bf35-475d-b677-9dc61e549339}")]
internal class SPUtilityServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{16f43e7e-bf35-475d-b677-9dc61e549339}");

	protected override Type TargetType => typeof(SPUtility);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.Utility";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPFile CreateWikiPageInContextWeb_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWikiPageCreationInformation val = DataConverter.GetObject<SPWikiPageCreationInformation>(argument, proxyContext);
		return SPUtility.CreateWikiPageInContextWeb(val);
	}

	private static IList<SPPrincipalInfo> SearchPrincipalsUsingContextWeb_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPPrincipalType val = DataConverter.ToEnum<SPPrincipalType>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPPrincipalSource val2 = DataConverter.ToEnum<SPPrincipalSource>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return SPUtility.SearchPrincipalsUsingContextWeb(text, val, val2, text2, num);
	}

	private static IList<SPPrincipalInfo> SearchPrincipals_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPPrincipalType val2 = DataConverter.ToEnum<SPPrincipalType>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPPrincipalSource val3 = DataConverter.ToEnum<SPPrincipalSource>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		SPUserCollection val4 = DataConverter.GetObject<SPUserCollection>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return SPUtility.SearchPrincipals_Client(val, text, val2, val3, val4, num);
	}

	private static SPPrincipalInfo ResolvePrincipalInCurrentContext_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPPrincipalType val = DataConverter.ToEnum<SPPrincipalType>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPPrincipalSource val2 = DataConverter.ToEnum<SPPrincipalSource>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		return SPUtility.ResolvePrincipalInCurrentContext(text, val, val2, flag, flag2, flag3);
	}

	private static SPPrincipalInfo ResolvePrincipal_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPPrincipalType val2 = DataConverter.ToEnum<SPPrincipalType>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPPrincipalSource val3 = DataConverter.ToEnum<SPPrincipalSource>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		SPUserCollection val4 = DataConverter.GetObject<SPUserCollection>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return SPUtility.ResolvePrincipal_Client(val, text, val2, val3, val4, flag);
	}

	private static List<SPListItem> LocalizeWebPartGallery_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCollection val = DataConverter.GetObject<SPListItemCollection>(argument, proxyContext);
		return SPUtility.LocalizeWebPartGallery(val);
	}

	private static SPAppLicenseCollection GetAppLicenseInformation_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPUtility.GetAppLicenseInformation(guid);
	}

	private static void ImportAppLicense_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text4 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		Uri uri = DataConverter.GetObject<Uri>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text5 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		int num = DataConverter.ToInt32(argument, proxyContext);
		SPUtility.ImportAppLicense(text, text2, text3, text4, uri, text5, num);
	}

	private static Guid GetAppLicenseDeploymentId_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPUtility.GetAppLicenseDeploymentId();
	}

	private static LogAppErrorResult LogCustomAppError_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPUtility.LogCustomAppError(text);
	}

	private static LogAppErrorResult LogCustomRemoteAppError_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPUtility.LogCustomRemoteAppError(guid, text);
	}

	private static SPListItem CreateNewDiscussion_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPList val = DataConverter.GetObject<SPList>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPUtility.CreateNewDiscussion(val, text);
	}

	private static SPListItem CreateNewDiscussionItem_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPUtility.CreateNewDiscussion_Client(guid, text);
	}

	private static SPListItem CreateNewDiscussionReply_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		return SPUtility.CreateNewDiscussionReply(val);
	}

	private static void MarkDiscussionAsFeatured_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		SPUtility.MarkDiscussionAsFeatured(text, text2);
	}

	private static void UnmarkDiscussionAsFeatured_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		SPUtility.UnmarkDiscussionAsFeatured(text, text2);
	}

	private static string GetLocalizedString_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return SPUtility.GetLocalizedString_Client(text, text2, num);
	}

	private static string GetCurrentUserEmailAddresses_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPUtility.GetCurrentUserEmailAddresses();
	}

	private static string CreateEmailBodyForInvitation_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPUtility.CreateEmailBodyForInvitation(text);
	}

	private static string GetPeoplePickerURL_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFieldUser val2 = DataConverter.GetObject<SPFieldUser>(argument, proxyContext);
		return SPUtility.GetPeoplePickerURL(val, val2);
	}

	private static SPPrincipalInfo[] ExpandGroupsToPrincipals_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string[] array = DataConverter.ToStringArray(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return SPUtility.ExpandGroupsToPrincipalsUsingCurrentContext(array, num);
	}

	private static bool IsEmailServerSet_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		return SPUtility.IsEmailServerSet(val);
	}

	private static string FormatDateTime_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		DateTime dateTime = DataConverter.ToDateTime(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPDateFormat val2 = DataConverter.ToEnum<SPDateFormat>(argument, proxyContext);
		return SPUtility.FormatDateTime_Client(val, dateTime, val2);
	}

	private static bool IsUserLicensedForEntityInContext_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPUtility.IsUserLicensedForEntityInContext(text);
	}

	private static string GetLowerCaseString_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return SPUtility.GetLowerCaseString(text, num);
	}

	private static List<string> GetUserPermissionLevels_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPUtility.GetUserPermissionLevels();
	}

	private static void SendEmail_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		EmailProperties val = DataConverter.GetObject<EmailProperties>(argument, proxyContext);
		SPUtility.SendEmail_Client(val);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "CreateWikiPageInContextWeb":
			isVoid = false;
			CheckBlockedMethod("CreateWikiPageInContextWeb", proxyContext);
			return CreateWikiPageInContextWeb_MethodProxy(xmlargs, proxyContext);
		case "SearchPrincipalsUsingContextWeb":
			isVoid = false;
			CheckBlockedMethod("SearchPrincipalsUsingContextWeb", proxyContext);
			return SearchPrincipalsUsingContextWeb_MethodProxy(xmlargs, proxyContext);
		case "SearchPrincipals":
			isVoid = false;
			CheckBlockedMethod("SearchPrincipals", proxyContext);
			return SearchPrincipals_MethodProxy(xmlargs, proxyContext);
		case "ResolvePrincipalInCurrentContext":
			isVoid = false;
			CheckBlockedMethod("ResolvePrincipalInCurrentContext", proxyContext);
			return ResolvePrincipalInCurrentContext_MethodProxy(xmlargs, proxyContext);
		case "ResolvePrincipal":
			isVoid = false;
			CheckBlockedMethod("ResolvePrincipal", proxyContext);
			return ResolvePrincipal_MethodProxy(xmlargs, proxyContext);
		case "LocalizeWebPartGallery":
			isVoid = false;
			CheckBlockedMethod("LocalizeWebPartGallery", proxyContext);
			return LocalizeWebPartGallery_MethodProxy(xmlargs, proxyContext);
		case "GetAppLicenseInformation":
			isVoid = false;
			CheckBlockedMethod("GetAppLicenseInformation", proxyContext);
			return GetAppLicenseInformation_MethodProxy(xmlargs, proxyContext);
		case "ImportAppLicense":
			isVoid = true;
			CheckBlockedMethod("ImportAppLicense", proxyContext);
			ImportAppLicense_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetAppLicenseDeploymentId":
			isVoid = false;
			CheckBlockedMethod("GetAppLicenseDeploymentId", proxyContext);
			return GetAppLicenseDeploymentId_MethodProxy(xmlargs, proxyContext);
		case "LogCustomAppError":
			isVoid = false;
			CheckBlockedMethod("LogCustomAppError", proxyContext);
			return LogCustomAppError_MethodProxy(xmlargs, proxyContext);
		case "LogCustomRemoteAppError":
			isVoid = false;
			CheckBlockedMethod("LogCustomRemoteAppError", proxyContext);
			return LogCustomRemoteAppError_MethodProxy(xmlargs, proxyContext);
		case "CreateNewDiscussion":
			isVoid = false;
			CheckBlockedMethod("CreateNewDiscussion", proxyContext);
			return CreateNewDiscussion_MethodProxy(xmlargs, proxyContext);
		case "CreateNewDiscussionItem":
			isVoid = false;
			CheckBlockedMethod("CreateNewDiscussionItem", proxyContext);
			return CreateNewDiscussionItem_MethodProxy(xmlargs, proxyContext);
		case "CreateNewDiscussionReply":
			isVoid = false;
			CheckBlockedMethod("CreateNewDiscussionReply", proxyContext);
			return CreateNewDiscussionReply_MethodProxy(xmlargs, proxyContext);
		case "MarkDiscussionAsFeatured":
			isVoid = true;
			CheckBlockedMethod("MarkDiscussionAsFeatured", proxyContext);
			MarkDiscussionAsFeatured_MethodProxy(xmlargs, proxyContext);
			return null;
		case "UnmarkDiscussionAsFeatured":
			isVoid = true;
			CheckBlockedMethod("UnmarkDiscussionAsFeatured", proxyContext);
			UnmarkDiscussionAsFeatured_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetLocalizedString":
			isVoid = false;
			CheckBlockedMethod("GetLocalizedString", proxyContext);
			return GetLocalizedString_MethodProxy(xmlargs, proxyContext);
		case "GetCurrentUserEmailAddresses":
			isVoid = false;
			CheckBlockedMethod("GetCurrentUserEmailAddresses", proxyContext);
			return GetCurrentUserEmailAddresses_MethodProxy(xmlargs, proxyContext);
		case "CreateEmailBodyForInvitation":
			isVoid = false;
			CheckBlockedMethod("CreateEmailBodyForInvitation", proxyContext);
			return CreateEmailBodyForInvitation_MethodProxy(xmlargs, proxyContext);
		case "GetPeoplePickerURL":
			isVoid = false;
			CheckBlockedMethod("GetPeoplePickerURL", proxyContext);
			return GetPeoplePickerURL_MethodProxy(xmlargs, proxyContext);
		case "ExpandGroupsToPrincipals":
			isVoid = false;
			CheckBlockedMethod("ExpandGroupsToPrincipals", proxyContext);
			return ExpandGroupsToPrincipals_MethodProxy(xmlargs, proxyContext);
		case "IsEmailServerSet":
			isVoid = false;
			CheckBlockedMethod("IsEmailServerSet", proxyContext);
			return IsEmailServerSet_MethodProxy(xmlargs, proxyContext);
		case "FormatDateTime":
			isVoid = false;
			CheckBlockedMethod("FormatDateTime", proxyContext);
			return FormatDateTime_MethodProxy(xmlargs, proxyContext);
		case "IsUserLicensedForEntityInContext":
			isVoid = false;
			CheckBlockedMethod("IsUserLicensedForEntityInContext", proxyContext);
			return IsUserLicensedForEntityInContext_MethodProxy(xmlargs, proxyContext);
		case "GetLowerCaseString":
			isVoid = false;
			CheckBlockedMethod("GetLowerCaseString", proxyContext);
			return GetLowerCaseString_MethodProxy(xmlargs, proxyContext);
		case "GetUserPermissionLevels":
			isVoid = false;
			CheckBlockedMethod("GetUserPermissionLevels", proxyContext);
			return GetUserPermissionLevels_MethodProxy(xmlargs, proxyContext);
		case "SendEmail":
			isVoid = true;
			CheckBlockedMethod("SendEmail", proxyContext);
			SendEmail_MethodProxy(xmlargs, proxyContext);
			return null;
		default:
			throw new ArgumentOutOfRangeException(methodName);
		}
	}

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}

	private static SPFile CreateWikiPageInContextWeb_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWikiPageCreationInformation val = argument.ConvertTo<SPWikiPageCreationInformation>();
		return SPUtility.CreateWikiPageInContextWeb(val);
	}

	private static IList<SPPrincipalInfo> SearchPrincipalsUsingContextWeb_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPPrincipalType val = argument.ConvertTo<SPPrincipalType>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPPrincipalSource val2 = argument.ConvertTo<SPPrincipalSource>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		int num = argument.ConvertTo<int>();
		return SPUtility.SearchPrincipalsUsingContextWeb(text, val, val2, text2, num);
	}

	private static IList<SPPrincipalInfo> SearchPrincipals_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPPrincipalType val2 = argument.ConvertTo<SPPrincipalType>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPPrincipalSource val3 = argument.ConvertTo<SPPrincipalSource>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		SPUserCollection val4 = argument.ConvertTo<SPUserCollection>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		int num = argument.ConvertTo<int>();
		return SPUtility.SearchPrincipals_Client(val, text, val2, val3, val4, num);
	}

	private static SPPrincipalInfo ResolvePrincipalInCurrentContext_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPPrincipalType val = argument.ConvertTo<SPPrincipalType>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPPrincipalSource val2 = argument.ConvertTo<SPPrincipalSource>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag3 = argument.ConvertTo<bool>();
		return SPUtility.ResolvePrincipalInCurrentContext(text, val, val2, flag, flag2, flag3);
	}

	private static SPPrincipalInfo ResolvePrincipal_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPPrincipalType val2 = argument.ConvertTo<SPPrincipalType>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPPrincipalSource val3 = argument.ConvertTo<SPPrincipalSource>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		SPUserCollection val4 = argument.ConvertTo<SPUserCollection>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag = argument.ConvertTo<bool>();
		return SPUtility.ResolvePrincipal_Client(val, text, val2, val3, val4, flag);
	}

	private static List<SPListItem> LocalizeWebPartGallery_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCollection val = argument.ConvertTo<SPListItemCollection>();
		return SPUtility.LocalizeWebPartGallery(val);
	}

	private static SPAppLicenseCollection GetAppLicenseInformation_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return SPUtility.GetAppLicenseInformation(guid);
	}

	private static void ImportAppLicense_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text4 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		Uri uri = argument.ConvertTo<Uri>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text5 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		int num = argument.ConvertTo<int>();
		SPUtility.ImportAppLicense(text, text2, text3, text4, uri, text5, num);
	}

	private static Guid GetAppLicenseDeploymentId_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPUtility.GetAppLicenseDeploymentId();
	}

	private static LogAppErrorResult LogCustomAppError_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPUtility.LogCustomAppError(text);
	}

	private static LogAppErrorResult LogCustomRemoteAppError_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		return SPUtility.LogCustomRemoteAppError(guid, text);
	}

	private static SPListItem CreateNewDiscussion_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPList val = argument.ConvertTo<SPList>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		return SPUtility.CreateNewDiscussion(val, text);
	}

	private static SPListItem CreateNewDiscussionItem_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		return SPUtility.CreateNewDiscussion_Client(guid, text);
	}

	private static SPListItem CreateNewDiscussionReply_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		return SPUtility.CreateNewDiscussionReply(val);
	}

	private static void MarkDiscussionAsFeatured_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		SPUtility.MarkDiscussionAsFeatured(text, text2);
	}

	private static void UnmarkDiscussionAsFeatured_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		SPUtility.UnmarkDiscussionAsFeatured(text, text2);
	}

	private static string GetLocalizedString_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = argument.ConvertTo<int>();
		return SPUtility.GetLocalizedString_Client(text, text2, num);
	}

	private static string GetCurrentUserEmailAddresses_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPUtility.GetCurrentUserEmailAddresses();
	}

	private static string CreateEmailBodyForInvitation_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPUtility.CreateEmailBodyForInvitation(text);
	}

	private static string GetPeoplePickerURL_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFieldUser val2 = argument.ConvertTo<SPFieldUser>();
		return SPUtility.GetPeoplePickerURL(val, val2);
	}

	private static SPPrincipalInfo[] ExpandGroupsToPrincipals_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string[] array = argument.ConvertTo<string[]>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		return SPUtility.ExpandGroupsToPrincipalsUsingCurrentContext(array, num);
	}

	private static bool IsEmailServerSet_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		return SPUtility.IsEmailServerSet(val);
	}

	private static string FormatDateTime_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		DateTime dateTime = argument.ConvertTo<DateTime>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPDateFormat val2 = argument.ConvertTo<SPDateFormat>();
		return SPUtility.FormatDateTime_Client(val, dateTime, val2);
	}

	private static bool IsUserLicensedForEntityInContext_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPUtility.IsUserLicensedForEntityInContext(text);
	}

	private static string GetLowerCaseString_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		return SPUtility.GetLowerCaseString(text, num);
	}

	private static List<string> GetUserPermissionLevels_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPUtility.GetUserPermissionLevels();
	}

	private static void SendEmail_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		EmailProperties val = argument.ConvertTo<EmailProperties>();
		SPUtility.SendEmail_Client(val);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "CreateWikiPageInContextWeb":
			isVoid = false;
			CheckBlockedMethod("CreateWikiPageInContextWeb", proxyContext);
			return CreateWikiPageInContextWeb_MethodProxy(xmlargs, proxyContext);
		case "SearchPrincipalsUsingContextWeb":
			isVoid = false;
			CheckBlockedMethod("SearchPrincipalsUsingContextWeb", proxyContext);
			return SearchPrincipalsUsingContextWeb_MethodProxy(xmlargs, proxyContext);
		case "SearchPrincipals":
			isVoid = false;
			CheckBlockedMethod("SearchPrincipals", proxyContext);
			return SearchPrincipals_MethodProxy(xmlargs, proxyContext);
		case "ResolvePrincipalInCurrentContext":
			isVoid = false;
			CheckBlockedMethod("ResolvePrincipalInCurrentContext", proxyContext);
			return ResolvePrincipalInCurrentContext_MethodProxy(xmlargs, proxyContext);
		case "ResolvePrincipal":
			isVoid = false;
			CheckBlockedMethod("ResolvePrincipal", proxyContext);
			return ResolvePrincipal_MethodProxy(xmlargs, proxyContext);
		case "LocalizeWebPartGallery":
			isVoid = false;
			CheckBlockedMethod("LocalizeWebPartGallery", proxyContext);
			return LocalizeWebPartGallery_MethodProxy(xmlargs, proxyContext);
		case "GetAppLicenseInformation":
			isVoid = false;
			CheckBlockedMethod("GetAppLicenseInformation", proxyContext);
			return GetAppLicenseInformation_MethodProxy(xmlargs, proxyContext);
		case "ImportAppLicense":
			isVoid = true;
			CheckBlockedMethod("ImportAppLicense", proxyContext);
			ImportAppLicense_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetAppLicenseDeploymentId":
			isVoid = false;
			CheckBlockedMethod("GetAppLicenseDeploymentId", proxyContext);
			return GetAppLicenseDeploymentId_MethodProxy(xmlargs, proxyContext);
		case "LogCustomAppError":
			isVoid = false;
			CheckBlockedMethod("LogCustomAppError", proxyContext);
			return LogCustomAppError_MethodProxy(xmlargs, proxyContext);
		case "LogCustomRemoteAppError":
			isVoid = false;
			CheckBlockedMethod("LogCustomRemoteAppError", proxyContext);
			return LogCustomRemoteAppError_MethodProxy(xmlargs, proxyContext);
		case "CreateNewDiscussion":
			isVoid = false;
			CheckBlockedMethod("CreateNewDiscussion", proxyContext);
			return CreateNewDiscussion_MethodProxy(xmlargs, proxyContext);
		case "CreateNewDiscussionItem":
			isVoid = false;
			CheckBlockedMethod("CreateNewDiscussionItem", proxyContext);
			return CreateNewDiscussionItem_MethodProxy(xmlargs, proxyContext);
		case "CreateNewDiscussionReply":
			isVoid = false;
			CheckBlockedMethod("CreateNewDiscussionReply", proxyContext);
			return CreateNewDiscussionReply_MethodProxy(xmlargs, proxyContext);
		case "MarkDiscussionAsFeatured":
			isVoid = true;
			CheckBlockedMethod("MarkDiscussionAsFeatured", proxyContext);
			MarkDiscussionAsFeatured_MethodProxy(xmlargs, proxyContext);
			return null;
		case "UnmarkDiscussionAsFeatured":
			isVoid = true;
			CheckBlockedMethod("UnmarkDiscussionAsFeatured", proxyContext);
			UnmarkDiscussionAsFeatured_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetLocalizedString":
			isVoid = false;
			CheckBlockedMethod("GetLocalizedString", proxyContext);
			return GetLocalizedString_MethodProxy(xmlargs, proxyContext);
		case "GetCurrentUserEmailAddresses":
			isVoid = false;
			CheckBlockedMethod("GetCurrentUserEmailAddresses", proxyContext);
			return GetCurrentUserEmailAddresses_MethodProxy(xmlargs, proxyContext);
		case "CreateEmailBodyForInvitation":
			isVoid = false;
			CheckBlockedMethod("CreateEmailBodyForInvitation", proxyContext);
			return CreateEmailBodyForInvitation_MethodProxy(xmlargs, proxyContext);
		case "GetPeoplePickerURL":
			isVoid = false;
			CheckBlockedMethod("GetPeoplePickerURL", proxyContext);
			return GetPeoplePickerURL_MethodProxy(xmlargs, proxyContext);
		case "ExpandGroupsToPrincipals":
			isVoid = false;
			CheckBlockedMethod("ExpandGroupsToPrincipals", proxyContext);
			return ExpandGroupsToPrincipals_MethodProxy(xmlargs, proxyContext);
		case "IsEmailServerSet":
			isVoid = false;
			CheckBlockedMethod("IsEmailServerSet", proxyContext);
			return IsEmailServerSet_MethodProxy(xmlargs, proxyContext);
		case "FormatDateTime":
			isVoid = false;
			CheckBlockedMethod("FormatDateTime", proxyContext);
			return FormatDateTime_MethodProxy(xmlargs, proxyContext);
		case "IsUserLicensedForEntityInContext":
			isVoid = false;
			CheckBlockedMethod("IsUserLicensedForEntityInContext", proxyContext);
			return IsUserLicensedForEntityInContext_MethodProxy(xmlargs, proxyContext);
		case "GetLowerCaseString":
			isVoid = false;
			CheckBlockedMethod("GetLowerCaseString", proxyContext);
			return GetLowerCaseString_MethodProxy(xmlargs, proxyContext);
		case "GetUserPermissionLevels":
			isVoid = false;
			CheckBlockedMethod("GetUserPermissionLevels", proxyContext);
			return GetUserPermissionLevels_MethodProxy(xmlargs, proxyContext);
		case "SendEmail":
			isVoid = true;
			CheckBlockedMethod("SendEmail", proxyContext);
			SendEmail_MethodProxy(xmlargs, proxyContext);
			return null;
		default:
			throw new ArgumentOutOfRangeException(methodName);
		}
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		MethodInformation item = new MethodInformation
		{
			Name = "CreateEmailBodyForInvitation",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateEmailBodyForInvitation",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "pageAddress",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateNewDiscussion",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "CreateNewDiscussion",
			WildcardPath = false,
			ReturnType = typeof(SPListItem),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "list",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPList),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "title",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateNewDiscussionItem",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "CreateNewDiscussion_Client",
			WildcardPath = false,
			ReturnType = typeof(SPListItem),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "title",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateNewDiscussionReply",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "CreateNewDiscussionReply",
			WildcardPath = false,
			ReturnType = typeof(SPListItem),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parent",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateWikiPageInContextWeb",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateWikiPageInContextWeb",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWikiPageCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ExpandGroupsToPrincipals",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ExpandGroupsToPrincipalsUsingCurrentContext",
			WildcardPath = false,
			ReturnType = typeof(SPPrincipalInfo[]),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "inputs",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "maxCount",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "FormatDateTime",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "FormatDateTime_Client",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "web",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "datetime",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "format",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPDateFormat),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetAppLicenseDeploymentId",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppLicenseDeploymentId",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetAppLicenseInformation",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppLicenseInformation",
			WildcardPath = false,
			ReturnType = typeof(SPAppLicenseCollection),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "productId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetCurrentUserEmailAddresses",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetCurrentUserEmailAddresses",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetLocalizedString",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetLocalizedString_Client",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "source",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "defaultResourceFile",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "language",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetLowerCaseString",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetLowerCaseString",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sourceValue",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lcid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetPeoplePickerURL",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetPeoplePickerURL",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "web",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldUser",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPFieldUser),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetUserPermissionLevels",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetUserPermissionLevels",
			WildcardPath = false,
			ReturnType = typeof(List<string>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "ImportAppLicense",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ImportAppLicense",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "licenseTokenToImport",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "contentMarket",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "billingMarket",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "iconUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Uri),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "providerName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appSubtype",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "IsEmailServerSet",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IsEmailServerSet",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "web",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "IsUserLicensedForEntityInContext",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IsUserLicensedForEntityInContext",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "licensableEntity",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "LocalizeWebPartGallery",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "LocalizeWebPartGallery",
			WildcardPath = false,
			ReturnType = typeof(List<SPListItem>),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "items",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItemCollection),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "LogCustomAppError",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "LogCustomAppError",
			WildcardPath = false,
			ReturnType = typeof(LogAppErrorResult),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "error",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "LogCustomRemoteAppError",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "LogCustomRemoteAppError",
			WildcardPath = false,
			ReturnType = typeof(LogAppErrorResult),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "productId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "error",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MarkDiscussionAsFeatured",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MarkDiscussionAsFeatured",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "topicIDs",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ResolvePrincipal",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "ResolvePrincipal_Client",
			WildcardPath = false,
			ReturnType = typeof(SPPrincipalInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "web",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "input",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "scopes",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipalType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sources",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipalSource),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "usersContainer",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPUserCollection),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "inputIsEmailOnly",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ResolvePrincipalInCurrentContext",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ResolvePrincipalInCurrentContext",
			WildcardPath = false,
			ReturnType = typeof(SPPrincipalInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "input",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "scopes",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipalType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sources",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipalSource),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "inputIsEmailOnly",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "addToUserInfoList",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "matchUserInfoList",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = false
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SearchPrincipals",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "SearchPrincipals_Client",
			WildcardPath = false,
			ReturnType = typeof(IList<SPPrincipalInfo>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "web",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "input",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "scopes",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipalType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sources",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipalSource),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "usersContainer",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPUserCollection),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "maxCount",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SearchPrincipalsUsingContextWeb",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SearchPrincipalsUsingContextWeb",
			WildcardPath = false,
			ReturnType = typeof(IList<SPPrincipalInfo>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "input",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "scopes",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipalType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sources",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPrincipalSource),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "groupName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "maxCount",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SendEmail",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful),
			OriginalName = "SendEmail_Client",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "properties",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(EmailProperties),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UnmarkDiscussionAsFeatured",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UnmarkDiscussionAsFeatured",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "topicIDs",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
