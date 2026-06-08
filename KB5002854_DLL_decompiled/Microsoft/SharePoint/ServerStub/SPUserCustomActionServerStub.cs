using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPUserCustomAction), TargetTypeId = "{232f8709-5dfd-44cf-a35b-7d8538c9336e}")]
internal class SPUserCustomActionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[19]
	{
		"ClientSideComponentId", "ClientSideComponentProperties", "CommandUIExtension", "Description", "Group", "Id", "ImageUrl", "Location", "Name", "RegistrationId",
		"RegistrationType", "Rights", "Scope", "ScriptBlock", "ScriptSrc", "Sequence", "Title", "Url", "VersionOfUserCustomAction"
	};

	private static string[] s_refProperties = new string[2] { "DescriptionResource", "TitleResource" };

	private static Guid s_targetTypeId = new Guid("{232f8709-5dfd-44cf-a35b-7d8538c9336e}");

	private static string[] s_keyProperties = new string[1] { "Id" };

	protected override Type TargetType => typeof(SPUserCustomAction);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.UserCustomAction";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(SPUserCustomAction target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPUserCustomAction target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUserCustomAction val = (SPUserCustomAction)((target is SPUserCustomAction) ? target : null);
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
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUserCustomAction val = (SPUserCustomAction)((target is SPUserCustomAction) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ClientSideComponentId":
			CheckBlockedGetProperty("ClientSideComponentId", proxyContext);
			return val.ClientSideComponentId;
		case "ClientSideComponentProperties":
			CheckBlockedGetProperty("ClientSideComponentProperties", proxyContext);
			return val.ClientSideComponentProperties;
		case "CommandUIExtension":
			CheckBlockedGetProperty("CommandUIExtension", proxyContext);
			return val.CommandUIExtension;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "DescriptionResource":
			CheckBlockedGetProperty("DescriptionResource", proxyContext);
			return val.DescriptionResource;
		case "Group":
			CheckBlockedGetProperty("Group", proxyContext);
			return val.Group;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "ImageUrl":
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			return val.ImageUrl;
		case "Location":
			CheckBlockedGetProperty("Location", proxyContext);
			return val.Location;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "RegistrationId":
			CheckBlockedGetProperty("RegistrationId", proxyContext);
			return val.RegistrationId;
		case "RegistrationType":
			CheckBlockedGetProperty("RegistrationType", proxyContext);
			return val.RegistrationType;
		case "Rights":
			CheckBlockedGetProperty("Rights", proxyContext);
			return val.Rights_Client;
		case "Scope":
			CheckBlockedGetProperty("Scope", proxyContext);
			return val.Scope;
		case "ScriptBlock":
			CheckBlockedGetProperty("ScriptBlock", proxyContext);
			return val.ScriptBlock;
		case "ScriptSrc":
			CheckBlockedGetProperty("ScriptSrc", proxyContext);
			return val.ScriptSrc;
		case "Sequence":
			CheckBlockedGetProperty("Sequence", proxyContext);
			return val.Sequence;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "TitleResource":
			CheckBlockedGetProperty("TitleResource", proxyContext);
			return val.TitleResource;
		case "Url":
			CheckBlockedGetProperty("Url", proxyContext);
			return val.Url;
		case "VersionOfUserCustomAction":
			CheckBlockedGetProperty("VersionOfUserCustomAction", proxyContext);
			return val.VersionOfUserCustomAction_Client;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUserCustomAction val = (SPUserCustomAction)((target is SPUserCustomAction) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ClientSideComponentId":
			CheckBlockedSetProperty("ClientSideComponentId", proxyContext);
			val.ClientSideComponentId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "ClientSideComponentProperties":
			CheckBlockedSetProperty("ClientSideComponentProperties", proxyContext);
			val.ClientSideComponentProperties = DataConverter.ToString(node, proxyContext);
			break;
		case "CommandUIExtension":
			CheckBlockedSetProperty("CommandUIExtension", proxyContext);
			val.CommandUIExtension = DataConverter.ToString(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			val.Group = DataConverter.ToString(node, proxyContext);
			break;
		case "ImageUrl":
			CheckBlockedSetProperty("ImageUrl", proxyContext);
			val.ImageUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "Location":
			CheckBlockedSetProperty("Location", proxyContext);
			val.Location = DataConverter.ToString(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			val.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "RegistrationId":
			CheckBlockedSetProperty("RegistrationId", proxyContext);
			val.RegistrationId = DataConverter.ToString(node, proxyContext);
			break;
		case "RegistrationType":
			CheckBlockedSetProperty("RegistrationType", proxyContext);
			val.RegistrationType = DataConverter.ToEnum<SPUserCustomActionRegistrationType>(node, proxyContext);
			break;
		case "Rights":
			CheckBlockedSetProperty("Rights", proxyContext);
			val.Rights_Client = DataConverter.GetObject<SPBasePermissions_Client>(node, proxyContext);
			break;
		case "ScriptBlock":
			CheckBlockedSetProperty("ScriptBlock", proxyContext);
			val.ScriptBlock = DataConverter.ToString(node, proxyContext);
			break;
		case "ScriptSrc":
			CheckBlockedSetProperty("ScriptSrc", proxyContext);
			val.ScriptSrc = DataConverter.ToString(node, proxyContext);
			break;
		case "Sequence":
			CheckBlockedSetProperty("Sequence", proxyContext);
			val.Sequence = DataConverter.ToInt32(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
			break;
		case "Url":
			CheckBlockedSetProperty("Url", proxyContext);
			val.Url = DataConverter.ToString(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPUserCustomAction val = (SPUserCustomAction)((target is SPUserCustomAction) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ClientSideComponentId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ClientSideComponentId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ClientSideComponentId, proxyContext);
			break;
		case "ClientSideComponentProperties":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ClientSideComponentProperties", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ClientSideComponentProperties, proxyContext);
			break;
		case "CommandUIExtension":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CommandUIExtension", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CommandUIExtension, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Description, proxyContext);
			break;
		case "DescriptionResource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DescriptionResource", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.DescriptionResource, field.ObjectQuery, proxyContext);
			break;
		case "Group":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Group", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Group, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			break;
		case "ImageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			break;
		case "Location":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Location", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Location, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
			break;
		case "RegistrationId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegistrationId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.RegistrationId, proxyContext);
			break;
		case "RegistrationType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegistrationType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPUserCustomActionRegistrationType>(writer, val.RegistrationType, proxyContext);
			break;
		case "Rights":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Rights", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPBasePermissions_Client>(writer, val.Rights_Client, proxyContext);
			break;
		case "Scope":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Scope", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPUserCustomActionScope>(writer, val.Scope, proxyContext);
			break;
		case "ScriptBlock":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScriptBlock", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ScriptBlock, proxyContext);
			break;
		case "ScriptSrc":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScriptSrc", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ScriptSrc, proxyContext);
			break;
		case "Sequence":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Sequence", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.Sequence, proxyContext);
			break;
		case "Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Title, proxyContext);
			break;
		case "TitleResource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TitleResource", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.TitleResource, field.ObjectQuery, proxyContext);
			break;
		case "Url":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Url", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Url, proxyContext);
			break;
		case "VersionOfUserCustomAction":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("VersionOfUserCustomAction", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.VersionOfUserCustomAction_Client, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		SPUserCustomAction val = (SPUserCustomAction)((target is SPUserCustomAction) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ClientSideComponentId", proxyContext);
			writer.WriteName("ClientSideComponentId");
			proxyContext.BeginPerformanceMarker("ClientSideComponentId");
			DataConverter.WriteGuid(writer, val.ClientSideComponentId, proxyContext);
			proxyContext.EndPerformanceMarker("ClientSideComponentId");
			CheckBlockedGetProperty("ClientSideComponentProperties", proxyContext);
			writer.WriteName("ClientSideComponentProperties");
			proxyContext.BeginPerformanceMarker("ClientSideComponentProperties");
			DataConverter.WriteString(writer, val.ClientSideComponentProperties, proxyContext);
			proxyContext.EndPerformanceMarker("ClientSideComponentProperties");
			CheckBlockedGetProperty("CommandUIExtension", proxyContext);
			writer.WriteName("CommandUIExtension");
			proxyContext.BeginPerformanceMarker("CommandUIExtension");
			DataConverter.WriteString(writer, val.CommandUIExtension, proxyContext);
			proxyContext.EndPerformanceMarker("CommandUIExtension");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("Group", proxyContext);
			writer.WriteName("Group");
			proxyContext.BeginPerformanceMarker("Group");
			DataConverter.WriteString(writer, val.Group, proxyContext);
			proxyContext.EndPerformanceMarker("Group");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			writer.WriteName("ImageUrl");
			proxyContext.BeginPerformanceMarker("ImageUrl");
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ImageUrl");
			CheckBlockedGetProperty("Location", proxyContext);
			writer.WriteName("Location");
			proxyContext.BeginPerformanceMarker("Location");
			DataConverter.WriteString(writer, val.Location, proxyContext);
			proxyContext.EndPerformanceMarker("Location");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("RegistrationId", proxyContext);
			writer.WriteName("RegistrationId");
			proxyContext.BeginPerformanceMarker("RegistrationId");
			DataConverter.WriteString(writer, val.RegistrationId, proxyContext);
			proxyContext.EndPerformanceMarker("RegistrationId");
			CheckBlockedGetProperty("RegistrationType", proxyContext);
			writer.WriteName("RegistrationType");
			proxyContext.BeginPerformanceMarker("RegistrationType");
			DataConverter.WriteEnum<SPUserCustomActionRegistrationType>(writer, val.RegistrationType, proxyContext);
			proxyContext.EndPerformanceMarker("RegistrationType");
			CheckBlockedGetProperty("Rights", proxyContext);
			writer.WriteName("Rights");
			proxyContext.BeginPerformanceMarker("Rights");
			DataConverter.WriteAsJson<SPBasePermissions_Client>(writer, val.Rights_Client, proxyContext);
			proxyContext.EndPerformanceMarker("Rights");
			CheckBlockedGetProperty("Scope", proxyContext);
			writer.WriteName("Scope");
			proxyContext.BeginPerformanceMarker("Scope");
			DataConverter.WriteEnum<SPUserCustomActionScope>(writer, val.Scope, proxyContext);
			proxyContext.EndPerformanceMarker("Scope");
			CheckBlockedGetProperty("ScriptBlock", proxyContext);
			writer.WriteName("ScriptBlock");
			proxyContext.BeginPerformanceMarker("ScriptBlock");
			DataConverter.WriteString(writer, val.ScriptBlock, proxyContext);
			proxyContext.EndPerformanceMarker("ScriptBlock");
			CheckBlockedGetProperty("ScriptSrc", proxyContext);
			writer.WriteName("ScriptSrc");
			proxyContext.BeginPerformanceMarker("ScriptSrc");
			DataConverter.WriteString(writer, val.ScriptSrc, proxyContext);
			proxyContext.EndPerformanceMarker("ScriptSrc");
			CheckBlockedGetProperty("Sequence", proxyContext);
			writer.WriteName("Sequence");
			proxyContext.BeginPerformanceMarker("Sequence");
			DataConverter.WriteInt32(writer, val.Sequence, proxyContext);
			proxyContext.EndPerformanceMarker("Sequence");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("Url", proxyContext);
			writer.WriteName("Url");
			proxyContext.BeginPerformanceMarker("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
			proxyContext.EndPerformanceMarker("Url");
			CheckBlockedGetProperty("VersionOfUserCustomAction", proxyContext);
			writer.WriteName("VersionOfUserCustomAction");
			proxyContext.BeginPerformanceMarker("VersionOfUserCustomAction");
			DataConverter.WriteString(writer, val.VersionOfUserCustomAction_Client, proxyContext);
			proxyContext.EndPerformanceMarker("VersionOfUserCustomAction");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPUserCustomAction val = (SPUserCustomAction)((target is SPUserCustomAction) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPUserCustomAction val = (SPUserCustomAction)((target is SPUserCustomAction) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.ObjectUrlPath;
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

	private static void Update_MethodProxy(SPUserCustomAction target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPUserCustomAction target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUserCustomAction val = (SPUserCustomAction)((target is SPUserCustomAction) ? target : null);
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
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPUserCustomAction val = (SPUserCustomAction)((target is SPUserCustomAction) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ClientSideComponentId":
			CheckBlockedSetProperty("ClientSideComponentId", proxyContext);
			val.ClientSideComponentId = node.ConvertTo<Guid>();
			break;
		case "ClientSideComponentProperties":
			CheckBlockedSetProperty("ClientSideComponentProperties", proxyContext);
			val.ClientSideComponentProperties = node.ConvertTo<string>();
			break;
		case "CommandUIExtension":
			CheckBlockedSetProperty("CommandUIExtension", proxyContext);
			val.CommandUIExtension = node.ConvertTo<string>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = node.ConvertTo<string>();
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			val.Group = node.ConvertTo<string>();
			break;
		case "ImageUrl":
			CheckBlockedSetProperty("ImageUrl", proxyContext);
			val.ImageUrl = node.ConvertTo<string>();
			break;
		case "Location":
			CheckBlockedSetProperty("Location", proxyContext);
			val.Location = node.ConvertTo<string>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			val.Name = node.ConvertTo<string>();
			break;
		case "RegistrationId":
			CheckBlockedSetProperty("RegistrationId", proxyContext);
			val.RegistrationId = node.ConvertTo<string>();
			break;
		case "RegistrationType":
			CheckBlockedSetProperty("RegistrationType", proxyContext);
			val.RegistrationType = node.ConvertTo<SPUserCustomActionRegistrationType>();
			break;
		case "Rights":
			CheckBlockedSetProperty("Rights", proxyContext);
			val.Rights_Client = node.ConvertTo<SPBasePermissions_Client>();
			break;
		case "ScriptBlock":
			CheckBlockedSetProperty("ScriptBlock", proxyContext);
			val.ScriptBlock = node.ConvertTo<string>();
			break;
		case "ScriptSrc":
			CheckBlockedSetProperty("ScriptSrc", proxyContext);
			val.ScriptSrc = node.ConvertTo<string>();
			break;
		case "Sequence":
			CheckBlockedSetProperty("Sequence", proxyContext);
			val.Sequence = node.ConvertTo<int>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
			break;
		case "Url":
			CheckBlockedSetProperty("Url", proxyContext);
			val.Url = node.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
			Name = "ClientSideComponentId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ClientSideComponentId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ClientSideComponentProperties",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ClientSideComponentProperties",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CommandUIExtension",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CommandUIExtension",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DescriptionResource",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserResource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DescriptionResource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Group",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Group",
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
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Location",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Location",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RegistrationId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RegistrationId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RegistrationType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserCustomActionRegistrationType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPUserCustomActionRegistrationType)0,
			OriginalName = "RegistrationType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Rights",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPBasePermissions_Client),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Rights_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Scope",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserCustomActionScope),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPUserCustomActionScope)0,
			OriginalName = "Scope",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ScriptBlock",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ScriptBlock",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ScriptSrc",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ScriptSrc",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Sequence",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Sequence",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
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
			Name = "TitleResource",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserResource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TitleResource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VersionOfUserCustomAction",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "VersionOfUserCustomAction_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
