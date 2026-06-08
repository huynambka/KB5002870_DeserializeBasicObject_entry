using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.Utility", ServerTypeId = "{16f43e7e-bf35-475d-b677-9dc61e549339}")]
public static class Utility
{
	[Remote]
	public static File CreateWikiPageInContextWeb(ClientRuntimeContext context, WikiPageCreationInformation parameters)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null)
			{
				if (parameters.ServerRelativeUrl != null && parameters.ServerRelativeUrl.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("parameters.ServerRelativeUrl");
				}
				if (parameters.ServerRelativeUrl != null && (!parameters.ServerRelativeUrl.StartsWith("/", StringComparison.Ordinal) || !Uri.TryCreate(parameters.ServerRelativeUrl, UriKind.Relative, out var _)))
				{
					throw ClientUtility.CreateArgumentException("parameters.ServerRelativeUrl");
				}
			}
		}
		return new File(context, (ObjectPath)new ObjectPathStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "CreateWikiPageInContextWeb", new object[1] { parameters }));
	}

	[Remote]
	public static IList<PrincipalInfo> SearchPrincipals(ClientRuntimeContext context, Web web, string input, PrincipalType scopes, PrincipalSource sources, UserCollection usersContainer, int maxCount)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (web == null)
			{
				throw ClientUtility.CreateArgumentNullException("web");
			}
			if (input == null)
			{
				throw ClientUtility.CreateArgumentNullException("input");
			}
			if (input != null && input.Length > 255)
			{
				throw ClientUtility.CreateArgumentException("input");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "SearchPrincipals", new object[6] { web, input, scopes, sources, usersContainer, maxCount });
		context.AddQuery(val);
		IList<PrincipalInfo> list = new List<PrincipalInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<PrincipalInfo>(list));
		return list;
	}

	[Remote]
	public static ClientResult<PrincipalInfo> ResolvePrincipal(ClientRuntimeContext context, Web web, string input, PrincipalType scopes, PrincipalSource sources, UserCollection usersContainer, bool inputIsEmailOnly)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (web == null)
			{
				throw ClientUtility.CreateArgumentNullException("web");
			}
			if (input != null && input.Length > 255)
			{
				throw ClientUtility.CreateArgumentException("input");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "ResolvePrincipal", new object[6] { web, input, scopes, sources, usersContainer, inputIsEmailOnly });
		context.AddQuery(val);
		ClientResult<PrincipalInfo> val2 = new ClientResult<PrincipalInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientObjectList<ListItem> LocalizeWebPartGallery(ClientRuntimeContext context, ListItemCollection items)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ClientObjectList<ListItem>(context, (ObjectPath)new ObjectPathStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "LocalizeWebPartGallery", new object[1] { items }));
	}

	[Remote]
	public static ClientResult<AppLicenseCollection> GetAppLicenseInformation(ClientRuntimeContext context, Guid productId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "GetAppLicenseInformation", new object[1] { productId });
		context.AddQuery(val);
		ClientResult<AppLicenseCollection> val2 = new ClientResult<AppLicenseCollection>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static void ImportAppLicense(ClientRuntimeContext context, string licenseTokenToImport, string contentMarket, string billingMarket, string appName, string iconUrl, string providerName, int appSubtype)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "ImportAppLicense", new object[7] { licenseTokenToImport, contentMarket, billingMarket, appName, iconUrl, providerName, appSubtype });
		context.AddQuery(val);
	}

	[Remote]
	public static ClientResult<Guid> GetAppLicenseDeploymentId(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "GetAppLicenseDeploymentId", (object[])null);
		context.AddQuery(val);
		ClientResult<Guid> val2 = new ClientResult<Guid>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<LogAppErrorResult> LogCustomAppError(ClientRuntimeContext context, string error)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (error == null)
			{
				throw ClientUtility.CreateArgumentNullException("error");
			}
			if (error != null && error.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("error");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "LogCustomAppError", new object[1] { error });
		context.AddQuery(val);
		ClientResult<LogAppErrorResult> val2 = new ClientResult<LogAppErrorResult>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<LogAppErrorResult> LogCustomRemoteAppError(ClientRuntimeContext context, Guid productId, string error)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (productId == Guid.Empty)
			{
				throw ClientUtility.CreateArgumentException("productId");
			}
			if (error == null)
			{
				throw ClientUtility.CreateArgumentNullException("error");
			}
			if (error != null && error.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("error");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "LogCustomRemoteAppError", new object[2] { productId, error });
		context.AddQuery(val);
		ClientResult<LogAppErrorResult> val2 = new ClientResult<LogAppErrorResult>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ListItem CreateNewDiscussionReply(ClientRuntimeContext context, ListItem parent)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ListItem(context, (ObjectPath)new ObjectPathStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "CreateNewDiscussionReply", new object[1] { parent }));
	}

	[Remote]
	public static void MarkDiscussionAsFeatured(ClientRuntimeContext context, string listID, string topicIDs)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "MarkDiscussionAsFeatured", new object[2] { listID, topicIDs });
		context.AddQuery(val);
	}

	[Remote]
	public static void UnmarkDiscussionAsFeatured(ClientRuntimeContext context, string listID, string topicIDs)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "UnmarkDiscussionAsFeatured", new object[2] { listID, topicIDs });
		context.AddQuery(val);
	}

	[Remote]
	public static ClientResult<string> GetLocalizedString(ClientRuntimeContext context, string source, string defaultResourceFile, int language)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "GetLocalizedString", new object[3] { source, defaultResourceFile, language });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ListItem CreateNewDiscussion(ClientRuntimeContext context, List list, string title)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return new ListItem(context, (ObjectPath)new ObjectPathStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "CreateNewDiscussion", new object[2] { list, title }));
	}

	[Remote]
	public static ClientResult<string> GetCurrentUserEmailAddresses(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "GetCurrentUserEmailAddresses", (object[])null);
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<string> CreateEmailBodyForInvitation(ClientRuntimeContext context, string pageAddress)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "CreateEmailBodyForInvitation", new object[1] { pageAddress });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<string> GetPeoplePickerURL(ClientRuntimeContext context, Web web, FieldUser fieldUser)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (web == null)
			{
				throw ClientUtility.CreateArgumentNullException("web");
			}
			if (fieldUser == null)
			{
				throw ClientUtility.CreateArgumentNullException("fieldUser");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "GetPeoplePickerURL", new object[2] { web, fieldUser });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<bool> IsEmailServerSet(ClientRuntimeContext context, Web web)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "IsEmailServerSet", new object[1] { web });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<string> FormatDateTime(ClientRuntimeContext context, Web web, DateTime datetime, DateTimeFormat format)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "FormatDateTime", new object[3] { web, datetime, format });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<bool> IsUserLicensedForEntityInContext(ClientRuntimeContext context, string licensableEntity)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "IsUserLicensedForEntityInContext", new object[1] { licensableEntity });
		context.AddQuery(val);
		ClientResult<bool> val2 = new ClientResult<bool>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static ClientResult<string> GetLowerCaseString(ClientRuntimeContext context, string sourceValue, int lcid)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "GetLowerCaseString", new object[2] { sourceValue, lcid });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public static IList<string> GetUserPermissionLevels(ClientRuntimeContext context)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "GetUserPermissionLevels", (object[])null);
		context.AddQuery(val);
		IList<string> list = new List<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)new ClientListResultHandler<string>(list));
		return list;
	}

	[Remote]
	public static void SendEmail(ClientRuntimeContext context, EmailProperties properties)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{16f43e7e-bf35-475d-b677-9dc61e549339}", "SendEmail", new object[1] { properties });
		context.AddQuery(val);
	}
}
