using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPListItem), TargetTypeId = "{53cc48c0-1777-47b7-99ca-729390f06602}")]
internal class SPListItemServerStub : SPSecurableObjectServerStub
{
	private static string[] s_valueProperties = new string[11]
	{
		"CommentsDisabled", "CommentsDisabledScope", "DisplayName", "EffectiveBasePermissions", "EffectiveBasePermissionsForUI", "FileSystemObjectType", "IconOverlay", "Id", "ServerRedirectedEmbedUri", "ServerRedirectedEmbedUrl",
		"Client_Title"
	};

	private static string[] s_refProperties = new string[13]
	{
		"Activities", "AttachmentFiles", "ContentType", "GetDlpPolicyTip", "FieldValuesAsHtml", "FieldValuesAsText", "FieldValuesForEdit", "File", "Folder", "LikedByInformation",
		"ParentList", "Properties", "Versions"
	};

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[7] { "CommentsDisabled", "CommentsDisabledScope", "DisplayName", "EffectiveBasePermissions", "EffectiveBasePermissionsForUI", "IconOverlay", "Client_Title" };

	private static Guid s_targetTypeId = new Guid("{53cc48c0-1777-47b7-99ca-729390f06602}");

	private static string[] s_checkVersionMethodNames = new string[2] { "Update", "SystemUpdate" };

	protected override Type TargetType => typeof(SPListItem);

	protected override Type TargetBaseType => typeof(SPSecurableObject);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ListItem";

	protected override bool HasExpandoFields => true;

	protected override string PatchUpdateMethodName => "UpdateWithFieldValues";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override bool CustomWrite(object value, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		SPListItem val = (SPListItem)((value is SPListItem) ? value : null);
		if (val == null)
		{
			return false;
		}
		return val.TryWriteAsOData((Microsoft.SharePoint.Client.ServerStub)this, path, writer, query, proxyContext);
	}

	protected override bool TryWriteToODataWriter(object value, Uri path, RESTfulODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		SPListItem val = (SPListItem)((value is SPListItem) ? value : null);
		if (val == null)
		{
			return false;
		}
		return val.TryWriteAsOData((Microsoft.SharePoint.Client.ServerStub)this, path, writer, query, proxyContext);
	}

	protected override bool TryGetObjectFromUrlPathSegment(object value, string pathSegment, ProxyContext proxyContext, out object result)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		result = null;
		SPListItem val = (SPListItem)((value is SPListItem) ? value : null);
		if (val == null)
		{
			return false;
		}
		SPListItemEntityMetadata val2 = new SPListItemEntityMetadata(val.ParentList);
		SPListItemEntityScalarPropertyInfo val3 = val2.ScalarFieldPropInfos.FirstOrDefault((SPListItemEntityScalarPropertyInfo p) => p.PropertyInfo.Name == pathSegment);
		if (val3 != null)
		{
			result = val.GetFieldValueAsNonLookup(val3.PropertyInfo.OriginalName, val2, 0);
			return true;
		}
		SPFieldLookup val4 = val2.NavigationFields.FirstOrDefault((SPFieldLookup f) => ((SPField)f).InternalName == pathSegment);
		if (val4 != null)
		{
			SPList val5 = null;
			SPWeb web = val.Web;
			Guid guid = default(Guid);
			if (SPUtility.TryParseGuid(val4.LookupList, ref guid))
			{
				if (guid == web.UserInfoListId)
				{
					val5 = web.SiteUserInfoList;
				}
				else
				{
					if (!(web.ID == val4.LookupWebId))
					{
						ULS.SendTraceTag(2216085u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "The lookup field target list is in another web.");
						throw new SPException(SPResource.GetString("REST_CannotCrossWebLookupAccess", new object[1] { ((SPField)val4).InternalName }));
					}
					val5 = web.Lists[guid];
				}
			}
			if (val4.AllowMultipleValues)
			{
				ULS.SendTraceTag(2216086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "The multiple lookup field navigation is not supported");
				throw new NotSupportedException();
			}
			object fieldValueAsNonLookup = val.GetFieldValueAsNonLookup(((SPField)val4).InternalName, val2, 0);
			if (fieldValueAsNonLookup == null)
			{
				result = null;
				return true;
			}
			int num = (int)fieldValueAsNonLookup;
			SPListItemEntityCollection val6 = new SPListItemEntityCollection(val5);
			result = val6.GetById(num);
			return true;
		}
		return false;
	}

	protected override string GetEntityTypeFullName(object value, ProxyContext proxyContext)
	{
		SPListItem val = (SPListItem)((value is SPListItem) ? value : null);
		if (val == null)
		{
			return null;
		}
		return val.ParentList.ListItemEntityTypeFullName;
	}

	private static void Update_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		((SPItem)target).Update();
	}

	private static void SystemUpdate_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.SystemUpdate_Client();
	}

	private static void UpdateOverwriteVersion_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.UpdateOverwriteVersion();
	}

	private static void UpdateWithFieldValues_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.UpdateWithFieldValues();
	}

	private static void DeleteObject_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		((SPItem)target).Delete();
	}

	private static Guid Recycle_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	private static SPBasePermissions_Client GetUserEffectivePermissions_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetUserEffectivePermissions_Client(text);
	}

	private static void SetCommentsDisabled_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool commentsDisabled = DataConverter.ToBoolean(argument, proxyContext);
		target.SetCommentsDisabled(commentsDisabled);
	}

	private static SPPolicyTipUserActionResult OverridePolicyTip_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPPolicyTipUserAction val = DataConverter.ToEnum<SPPolicyTipUserAction>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.OverridePolicyTip(val, text);
	}

	private static string GetWOPIFrameUrl_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWOPIFrameAction val = DataConverter.ToEnum<SPWOPIFrameAction>(argument, proxyContext);
		return target.GetWOPIFrameUrl(val);
	}

	private static void ResetRoleInheritance_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		((SPSecurableObject)target).ResetRoleInheritance();
	}

	private static void BreakRoleInheritance_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		((SPSecurableObject)target).BreakRoleInheritance(flag, flag2);
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = DataConverter.GetObject<SPChangeQuery>(argument, proxyContext);
		return target.GetChanges(val);
	}

	private static void SetFieldValue_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		object obj = DataConverter.ToObject(argument, proxyContext);
		target.SetFieldValue_Client(text, obj);
	}

	private static void ParseAndSetFieldValue_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		target.ParseAndSetFieldValue_Client(text, text2);
	}

	private static List<SPListItemFormUpdateValue> ValidateUpdateListItem_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		List<SPListItemFormUpdateValue> list = DataConverter.ToList<SPListItemFormUpdateValue>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.ValidateUpdateListItem_Client(list, flag, text);
	}

	private static object GetFieldValue_MethodProxy(SPListItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFieldValue_Client(text);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SystemUpdate":
			isVoid = true;
			CheckBlockedMethod("SystemUpdate", proxyContext);
			SystemUpdate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UpdateOverwriteVersion":
			isVoid = true;
			CheckBlockedMethod("UpdateOverwriteVersion", proxyContext);
			UpdateOverwriteVersion_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UpdateWithFieldValues":
			isVoid = true;
			CheckBlockedMethod("UpdateWithFieldValues", proxyContext);
			UpdateWithFieldValues_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		case "GetUserEffectivePermissions":
			isVoid = false;
			CheckBlockedMethod("GetUserEffectivePermissions", proxyContext);
			return GetUserEffectivePermissions_MethodProxy(val, xmlargs, proxyContext);
		case "SetCommentsDisabled":
			isVoid = true;
			CheckBlockedMethod("SetCommentsDisabled", proxyContext);
			SetCommentsDisabled_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "OverridePolicyTip":
			isVoid = false;
			CheckBlockedMethod("OverridePolicyTip", proxyContext);
			return OverridePolicyTip_MethodProxy(val, xmlargs, proxyContext);
		case "GetWOPIFrameUrl":
			isVoid = false;
			CheckBlockedMethod("GetWOPIFrameUrl", proxyContext);
			return GetWOPIFrameUrl_MethodProxy(val, xmlargs, proxyContext);
		case "ResetRoleInheritance":
			isVoid = true;
			CheckBlockedMethod("ResetRoleInheritance", proxyContext);
			ResetRoleInheritance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "BreakRoleInheritance":
			isVoid = true;
			CheckBlockedMethod("BreakRoleInheritance", proxyContext);
			BreakRoleInheritance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "SetFieldValue":
			isVoid = true;
			CheckBlockedMethod("SetFieldValue", proxyContext);
			SetFieldValue_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ParseAndSetFieldValue":
			isVoid = true;
			CheckBlockedMethod("ParseAndSetFieldValue", proxyContext);
			ParseAndSetFieldValue_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ValidateUpdateListItem":
			isVoid = false;
			CheckBlockedMethod("ValidateUpdateListItem", proxyContext);
			return ValidateUpdateListItem_MethodProxy(val, xmlargs, proxyContext);
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Activities":
			CheckBlockedGetProperty("Activities", proxyContext);
			return val.Activities;
		case "AttachmentFiles":
			CheckBlockedGetProperty("AttachmentFiles", proxyContext);
			return val.Attachments_Client;
		case "CommentsDisabled":
			CheckBlockedGetProperty("CommentsDisabled", proxyContext);
			return val.CommentsDisabled;
		case "CommentsDisabledScope":
			CheckBlockedGetProperty("CommentsDisabledScope", proxyContext);
			return val.CommentsDisabledScope;
		case "ContentType":
			CheckBlockedGetProperty("ContentType", proxyContext);
			return val.ContentType;
		case "DisplayName":
			CheckBlockedGetProperty("DisplayName", proxyContext);
			return val.DisplayName;
		case "GetDlpPolicyTip":
			CheckBlockedGetProperty("GetDlpPolicyTip", proxyContext);
			return val.DlpPolicyTip;
		case "EffectiveBasePermissions":
			CheckBlockedGetProperty("EffectiveBasePermissions", proxyContext);
			return val.EffectiveBasePermissions_Client;
		case "EffectiveBasePermissionsForUI":
			CheckBlockedGetProperty("EffectiveBasePermissionsForUI", proxyContext);
			return val.EffectiveBasePermissionsForUI_Client;
		case "FieldValuesAsHtml":
			CheckBlockedGetProperty("FieldValuesAsHtml", proxyContext);
			return val.FieldValuesAsHtml_Client;
		case "FieldValuesAsText":
			CheckBlockedGetProperty("FieldValuesAsText", proxyContext);
			return val.FieldValuesAsText_Client;
		case "FieldValuesForEdit":
			CheckBlockedGetProperty("FieldValuesForEdit", proxyContext);
			return val.FieldValuesForEdit_Client;
		case "File":
			CheckBlockedGetProperty("File", proxyContext);
			return val.File;
		case "FileSystemObjectType":
			CheckBlockedGetProperty("FileSystemObjectType", proxyContext);
			return val.FileSystemObjectType;
		case "Folder":
			CheckBlockedGetProperty("Folder", proxyContext);
			return val.Folder;
		case "HasUniqueRoleAssignments":
			CheckBlockedGetProperty("HasUniqueRoleAssignments", proxyContext);
			return ((SPSecurableObject)val).HasUniqueRoleAssignments;
		case "IconOverlay":
			CheckBlockedGetProperty("IconOverlay", proxyContext);
			return val.IconOverlay;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return ((SPItem)val).ID;
		case "LikedByInformation":
			CheckBlockedGetProperty("LikedByInformation", proxyContext);
			return val.LikedByInformation_Client;
		case "ParentList":
			CheckBlockedGetProperty("ParentList", proxyContext);
			return val.ParentList;
		case "Properties":
			CheckBlockedGetProperty("Properties", proxyContext);
			return val.Properties_Client;
		case "ServerRedirectedEmbedUri":
			CheckBlockedGetProperty("ServerRedirectedEmbedUri", proxyContext);
			return val.ServerRedirectedEmbedUri;
		case "ServerRedirectedEmbedUrl":
			CheckBlockedGetProperty("ServerRedirectedEmbedUrl", proxyContext);
			return val.ServerRedirectedEmbedUrl;
		case "Client_Title":
			CheckBlockedGetProperty("Client_Title", proxyContext);
			return val.Title;
		case "Versions":
			CheckBlockedGetProperty("Versions", proxyContext);
			return val.Versions;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "IconOverlay")
		{
			CheckBlockedSetProperty("IconOverlay", proxyContext);
			val.IconOverlay = DataConverter.ToString(node, proxyContext);
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
		}
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Activities":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Activities", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Activities, field.ObjectQuery, proxyContext);
			break;
		case "AttachmentFiles":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AttachmentFiles", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Attachments_Client, field.ObjectQuery, proxyContext);
			break;
		case "CommentsDisabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CommentsDisabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CommentsDisabled, proxyContext);
			break;
		case "CommentsDisabledScope":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CommentsDisabledScope", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPCommentsDisabledScope>(writer, val.CommentsDisabledScope, proxyContext);
			break;
		case "ContentType":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentType", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ContentType, field.ObjectQuery, proxyContext);
			break;
		case "DisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DisplayName, proxyContext);
			break;
		case "GetDlpPolicyTip":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GetDlpPolicyTip", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.DlpPolicyTip, field.ObjectQuery, proxyContext);
			break;
		case "EffectiveBasePermissions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EffectiveBasePermissions", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPBasePermissions_Client>(writer, val.EffectiveBasePermissions_Client, proxyContext);
			break;
		case "EffectiveBasePermissionsForUI":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EffectiveBasePermissionsForUI", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPBasePermissions_Client>(writer, val.EffectiveBasePermissionsForUI_Client, proxyContext);
			break;
		case "FieldValuesAsHtml":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FieldValuesAsHtml", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.FieldValuesAsHtml_Client, field.ObjectQuery, proxyContext);
			break;
		case "FieldValuesAsText":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FieldValuesAsText", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.FieldValuesAsText_Client, field.ObjectQuery, proxyContext);
			break;
		case "FieldValuesForEdit":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FieldValuesForEdit", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.FieldValuesForEdit_Client, field.ObjectQuery, proxyContext);
			break;
		case "File":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("File", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.File, field.ObjectQuery, proxyContext);
			break;
		case "FileSystemObjectType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FileSystemObjectType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPFileSystemObjectType>(writer, val.FileSystemObjectType, proxyContext);
			break;
		case "Folder":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Folder", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Folder, field.ObjectQuery, proxyContext);
			break;
		case "IconOverlay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IconOverlay", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.IconOverlay, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, ((SPItem)val).ID, proxyContext);
			break;
		case "LikedByInformation":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LikedByInformation", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.LikedByInformation_Client, field.ObjectQuery, proxyContext);
			break;
		case "ParentList":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ParentList", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ParentList, field.ObjectQuery, proxyContext);
			break;
		case "Properties":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Properties", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Properties_Client, field.ObjectQuery, proxyContext);
			break;
		case "ServerRedirectedEmbedUri":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRedirectedEmbedUri", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.ServerRedirectedEmbedUri, proxyContext);
			break;
		case "ServerRedirectedEmbedUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRedirectedEmbedUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServerRedirectedEmbedUrl, proxyContext);
			break;
		case "Client_Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Client_Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Title, proxyContext);
			break;
		case "Versions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Versions", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Versions, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("FileSystemObjectType", proxyContext);
			writer.WriteName("FileSystemObjectType");
			proxyContext.BeginPerformanceMarker("FileSystemObjectType");
			DataConverter.WriteEnum<SPFileSystemObjectType>(writer, val.FileSystemObjectType, proxyContext);
			proxyContext.EndPerformanceMarker("FileSystemObjectType");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteInt32(writer, ((SPItem)val).ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("ServerRedirectedEmbedUri", proxyContext);
			writer.WriteName("ServerRedirectedEmbedUri");
			proxyContext.BeginPerformanceMarker("ServerRedirectedEmbedUri");
			DataConverter.WriteAsJson(writer, val.ServerRedirectedEmbedUri, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRedirectedEmbedUri");
			CheckBlockedGetProperty("ServerRedirectedEmbedUrl", proxyContext);
			writer.WriteName("ServerRedirectedEmbedUrl");
			proxyContext.BeginPerformanceMarker("ServerRedirectedEmbedUrl");
			DataConverter.WriteString(writer, val.ServerRedirectedEmbedUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRedirectedEmbedUrl");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			return null;
		}
		return SPObjectUrlPath.GetUrlPath(val);
	}

	protected override string GetObjectVersion(object target)
	{
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.OwsHiddenVersion;
	}

	protected override string GetObjectETag(object target)
	{
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.OwsHiddenVersion;
	}

	protected override bool ShouldCheckObjectVersionForMethod(string methodName)
	{
		if (Array.IndexOf(s_checkVersionMethodNames, methodName) >= 0)
		{
			return true;
		}
		return base.ShouldCheckObjectVersionForMethod(methodName);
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

	protected override string[] GetExpandoFieldNames(object target)
	{
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.FieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.GetFieldValue_Client(fieldName);
	}

	private static void Update_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		((SPItem)target).Update();
	}

	private static void SystemUpdate_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.SystemUpdate_Client();
	}

	private static void UpdateOverwriteVersion_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.UpdateOverwriteVersion();
	}

	private static void UpdateWithFieldValues_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.UpdateWithFieldValues();
	}

	private static void DeleteObject_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		((SPItem)target).Delete();
	}

	private static Guid Recycle_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	private static SPBasePermissions_Client GetUserEffectivePermissions_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetUserEffectivePermissions_Client(text);
	}

	private static void SetCommentsDisabled_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool commentsDisabled = argument.ConvertTo<bool>();
		target.SetCommentsDisabled(commentsDisabled);
	}

	private static SPPolicyTipUserActionResult OverridePolicyTip_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPPolicyTipUserAction val = argument.ConvertTo<SPPolicyTipUserAction>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		return target.OverridePolicyTip(val, text);
	}

	private static string GetWOPIFrameUrl_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWOPIFrameAction val = argument.ConvertTo<SPWOPIFrameAction>();
		return target.GetWOPIFrameUrl(val);
	}

	private static void ResetRoleInheritance_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		((SPSecurableObject)target).ResetRoleInheritance();
	}

	private static void BreakRoleInheritance_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = argument.ConvertTo<bool>();
		((SPSecurableObject)target).BreakRoleInheritance(flag, flag2);
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = argument.ConvertTo<SPChangeQuery>();
		return target.GetChanges(val);
	}

	private static void SetFieldValue_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		object obj = argument.ConvertTo<object>();
		target.SetFieldValue_Client(text, obj);
	}

	private static void ParseAndSetFieldValue_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		target.ParseAndSetFieldValue_Client(text, text2);
	}

	private static List<SPListItemFormUpdateValue> ValidateUpdateListItem_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		List<SPListItemFormUpdateValue> list = argument.ConvertTo<List<SPListItemFormUpdateValue>>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = argument.ConvertTo<string>();
		return target.ValidateUpdateListItem_Client(list, flag, text);
	}

	private static object GetFieldValue_MethodProxy(SPListItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFieldValue_Client(text);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SystemUpdate":
			isVoid = true;
			CheckBlockedMethod("SystemUpdate", proxyContext);
			SystemUpdate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UpdateOverwriteVersion":
			isVoid = true;
			CheckBlockedMethod("UpdateOverwriteVersion", proxyContext);
			UpdateOverwriteVersion_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UpdateWithFieldValues":
			isVoid = true;
			CheckBlockedMethod("UpdateWithFieldValues", proxyContext);
			UpdateWithFieldValues_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		case "GetUserEffectivePermissions":
			isVoid = false;
			CheckBlockedMethod("GetUserEffectivePermissions", proxyContext);
			return GetUserEffectivePermissions_MethodProxy(val, xmlargs, proxyContext);
		case "SetCommentsDisabled":
			isVoid = true;
			CheckBlockedMethod("SetCommentsDisabled", proxyContext);
			SetCommentsDisabled_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "OverridePolicyTip":
			isVoid = false;
			CheckBlockedMethod("OverridePolicyTip", proxyContext);
			return OverridePolicyTip_MethodProxy(val, xmlargs, proxyContext);
		case "GetWOPIFrameUrl":
			isVoid = false;
			CheckBlockedMethod("GetWOPIFrameUrl", proxyContext);
			return GetWOPIFrameUrl_MethodProxy(val, xmlargs, proxyContext);
		case "ResetRoleInheritance":
			isVoid = true;
			CheckBlockedMethod("ResetRoleInheritance", proxyContext);
			ResetRoleInheritance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "BreakRoleInheritance":
			isVoid = true;
			CheckBlockedMethod("BreakRoleInheritance", proxyContext);
			BreakRoleInheritance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "SetFieldValue":
			isVoid = true;
			CheckBlockedMethod("SetFieldValue", proxyContext);
			SetFieldValue_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ParseAndSetFieldValue":
			isVoid = true;
			CheckBlockedMethod("ParseAndSetFieldValue", proxyContext);
			ParseAndSetFieldValue_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ValidateUpdateListItem":
			isVoid = false;
			CheckBlockedMethod("ValidateUpdateListItem", proxyContext);
			return ValidateUpdateListItem_MethodProxy(val, xmlargs, proxyContext);
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListItem val = (SPListItem)((target is SPListItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "IconOverlay")
		{
			CheckBlockedSetProperty("IconOverlay", proxyContext);
			val.IconOverlay = node.ConvertTo<string>();
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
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
			Name = "BreakRoleInheritance",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "BreakRoleInheritance",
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
			Name = "copyRoleAssignments",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "clearSubscopes",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Delete",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetChanges",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetChanges",
			WildcardPath = false,
			ReturnType = typeof(SPChangeCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.DefaultExceptAnonymous,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "query",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPChangeQuery),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.None,
			OriginalName = "GetFieldValue_Client",
			WildcardPath = false,
			ReturnType = typeof(object),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetUserEffectivePermissions",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetUserEffectivePermissions_Client",
			WildcardPath = false,
			ReturnType = typeof(SPBasePermissions_Client),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetWOPIFrameUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetWOPIFrameUrl",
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
			Name = "action",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWOPIFrameAction),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "OverridePolicyTip",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "OverridePolicyTip",
			WildcardPath = false,
			ReturnType = typeof(SPPolicyTipUserActionResult),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userAction",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPPolicyTipUserAction),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "justification",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ParseAndSetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ParseAndSetFieldValue_Client",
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
			Name = "fieldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Recycle",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Recycle",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "ResetRoleInheritance",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ResetRoleInheritance",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "SetCommentsDisabled",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetCommentsDisabled",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetFieldValue_Client",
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
			Name = "fieldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(object),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "SystemUpdate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SystemUpdate_Client",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "UpdateOverwriteVersion",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateOverwriteVersion",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "UpdateWithFieldValues",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "UpdateWithFieldValues",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "ValidateUpdateListItem",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ValidateUpdateListItem_Client",
			WildcardPath = false,
			ReturnType = typeof(List<SPListItemFormUpdateValue>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "formValues",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(List<SPListItemFormUpdateValue>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bNewDocumentUpdate",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkInComment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "Activities",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPActivityEntitySet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Activities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AttachmentFiles",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAttachmentCollection_Client),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Attachments_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CommentsDisabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CommentsDisabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CommentsDisabledScope",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPCommentsDisabledScope),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPCommentsDisabledScope)0,
			OriginalName = "CommentsDisabledScope",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentType",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPContentType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DisplayName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GetDlpPolicyTip",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPDlpPolicyTip),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DlpPolicyTip",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EffectiveBasePermissions",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPBasePermissions_Client),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EffectiveBasePermissions_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EffectiveBasePermissionsForUI",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPBasePermissions_Client),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EffectiveBasePermissionsForUI_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldValuesAsHtml",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldStringValues),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FieldValuesAsHtml_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldValuesAsText",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldStringValues),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FieldValuesAsText_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldValuesForEdit",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldStringValues),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FieldValuesForEdit_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "File",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFile),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "File",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FileSystemObjectType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFileSystemObjectType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFileSystemObjectType)0,
			OriginalName = "FileSystemObjectType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Folder",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFolder),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Folder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasUniqueRoleAssignments",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasUniqueRoleAssignments",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IconOverlay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IconOverlay",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LikedByInformation",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(LikedByInformation),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LikedByInformation_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ParentList",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPList),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ParentList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Properties",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPPropertyValues),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Properties_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRedirectedEmbedUri",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRedirectedEmbedUri",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRedirectedEmbedUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRedirectedEmbedUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Client_Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Versions",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListItemVersionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Versions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.SignInAnonymousUserOrDefault,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
