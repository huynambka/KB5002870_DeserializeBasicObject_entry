using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPContentType), TargetTypeId = "{91b5bd2d-e133-486f-b727-197ce5eb2c0d}")]
internal class SPContentTypeServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[23]
	{
		"Description", "DisplayFormTemplateName", "DisplayFormUrl", "DocumentTemplate", "DocumentTemplateUrl", "EditFormTemplateName", "EditFormUrl", "Group", "Hidden", "Id",
		"JSLink", "MobileDisplayFormUrl", "MobileEditFormUrl", "MobileNewFormUrl", "Name", "NewFormTemplateName", "NewFormUrl", "ReadOnly", "SchemaXml", "SchemaXmlWithResourceTokens",
		"Scope", "Sealed", "StringId"
	};

	private static string[] s_refProperties = new string[6] { "DescriptionResource", "FieldLinks", "Fields", "NameResource", "Parent", "WorkflowAssociations" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[1] { "SchemaXmlWithResourceTokens" };

	private static Guid s_targetTypeId = new Guid("{91b5bd2d-e133-486f-b727-197ce5eb2c0d}");

	private static string[] s_keyProperties = new string[1] { "StringId" };

	protected override Type TargetType => typeof(SPContentType);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ContentType";

	protected override string PutUpdateMethodName => "RestUpdate";

	protected override string PatchUpdateMethodName => "RestUpdate";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void RestUpdate_MethodProxy(SPContentType target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void Update_MethodProxy(SPContentType target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		target.Update(flag);
	}

	private static void DeleteObject_MethodProxy(SPContentType target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPContentType val = (SPContentType)((target is SPContentType) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "RestUpdate":
			isVoid = true;
			CheckBlockedMethod("RestUpdate", proxyContext);
			RestUpdate_MethodProxy(val, xmlargs, proxyContext);
			return null;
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
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPContentType val = (SPContentType)((target is SPContentType) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "DescriptionResource":
			CheckBlockedGetProperty("DescriptionResource", proxyContext);
			return val.DescriptionResource;
		case "DisplayFormTemplateName":
			CheckBlockedGetProperty("DisplayFormTemplateName", proxyContext);
			return val.DisplayFormTemplateName;
		case "DisplayFormUrl":
			CheckBlockedGetProperty("DisplayFormUrl", proxyContext);
			return val.DisplayFormUrl;
		case "DocumentTemplate":
			CheckBlockedGetProperty("DocumentTemplate", proxyContext);
			return val.DocumentTemplate;
		case "DocumentTemplateUrl":
			CheckBlockedGetProperty("DocumentTemplateUrl", proxyContext);
			return val.DocumentTemplateUrl;
		case "EditFormTemplateName":
			CheckBlockedGetProperty("EditFormTemplateName", proxyContext);
			return val.EditFormTemplateName;
		case "EditFormUrl":
			CheckBlockedGetProperty("EditFormUrl", proxyContext);
			return val.EditFormUrl;
		case "FieldLinks":
			CheckBlockedGetProperty("FieldLinks", proxyContext);
			return val.FieldLinks;
		case "Fields":
			CheckBlockedGetProperty("Fields", proxyContext);
			return val.Fields;
		case "Group":
			CheckBlockedGetProperty("Group", proxyContext);
			return val.Group;
		case "Hidden":
			CheckBlockedGetProperty("Hidden", proxyContext);
			return val.Hidden;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "JSLink":
			CheckBlockedGetProperty("JSLink", proxyContext);
			return val.JSLink;
		case "MobileDisplayFormUrl":
			CheckBlockedGetProperty("MobileDisplayFormUrl", proxyContext);
			return val.MobileDisplayFormUrl;
		case "MobileEditFormUrl":
			CheckBlockedGetProperty("MobileEditFormUrl", proxyContext);
			return val.MobileEditFormUrl;
		case "MobileNewFormUrl":
			CheckBlockedGetProperty("MobileNewFormUrl", proxyContext);
			return val.MobileNewFormUrl;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "NameResource":
			CheckBlockedGetProperty("NameResource", proxyContext);
			return val.NameResource;
		case "NewFormTemplateName":
			CheckBlockedGetProperty("NewFormTemplateName", proxyContext);
			return val.NewFormTemplateName;
		case "NewFormUrl":
			CheckBlockedGetProperty("NewFormUrl", proxyContext);
			return val.NewFormUrl;
		case "Parent":
			CheckBlockedGetProperty("Parent", proxyContext);
			return val.Parent_Client;
		case "ReadOnly":
			CheckBlockedGetProperty("ReadOnly", proxyContext);
			return val.ReadOnly;
		case "SchemaXml":
			CheckBlockedGetProperty("SchemaXml", proxyContext);
			return val.SchemaXml;
		case "SchemaXmlWithResourceTokens":
			CheckBlockedGetProperty("SchemaXmlWithResourceTokens", proxyContext);
			return val.SchemaXmlWithResourceTokens;
		case "Scope":
			CheckBlockedGetProperty("Scope", proxyContext);
			return val.Scope;
		case "Sealed":
			CheckBlockedGetProperty("Sealed", proxyContext);
			return val.Sealed;
		case "StringId":
			CheckBlockedGetProperty("StringId", proxyContext);
			return val.StringId;
		case "WorkflowAssociations":
			CheckBlockedGetProperty("WorkflowAssociations", proxyContext);
			return val.WorkflowAssociations;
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
		SPContentType val = (SPContentType)((target is SPContentType) ? target : null);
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
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "DisplayFormTemplateName":
			CheckBlockedSetProperty("DisplayFormTemplateName", proxyContext);
			val.DisplayFormTemplateName = DataConverter.ToString(node, proxyContext);
			break;
		case "DisplayFormUrl":
			CheckBlockedSetProperty("DisplayFormUrl", proxyContext);
			val.DisplayFormUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "DocumentTemplate":
			CheckBlockedSetProperty("DocumentTemplate", proxyContext);
			val.DocumentTemplate = DataConverter.ToString(node, proxyContext);
			break;
		case "EditFormTemplateName":
			CheckBlockedSetProperty("EditFormTemplateName", proxyContext);
			val.EditFormTemplateName = DataConverter.ToString(node, proxyContext);
			break;
		case "EditFormUrl":
			CheckBlockedSetProperty("EditFormUrl", proxyContext);
			val.EditFormUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			val.Group = DataConverter.ToString(node, proxyContext);
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "JSLink":
			CheckBlockedSetProperty("JSLink", proxyContext);
			val.JSLink = DataConverter.ToString(node, proxyContext);
			break;
		case "MobileDisplayFormUrl":
			CheckBlockedSetProperty("MobileDisplayFormUrl", proxyContext);
			val.MobileDisplayFormUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "MobileEditFormUrl":
			CheckBlockedSetProperty("MobileEditFormUrl", proxyContext);
			val.MobileEditFormUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "MobileNewFormUrl":
			CheckBlockedSetProperty("MobileNewFormUrl", proxyContext);
			val.MobileNewFormUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			val.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "NewFormTemplateName":
			CheckBlockedSetProperty("NewFormTemplateName", proxyContext);
			val.NewFormTemplateName = DataConverter.ToString(node, proxyContext);
			break;
		case "NewFormUrl":
			CheckBlockedSetProperty("NewFormUrl", proxyContext);
			val.NewFormUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "ReadOnly":
			CheckBlockedSetProperty("ReadOnly", proxyContext);
			val.ReadOnly = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "SchemaXmlWithResourceTokens":
			CheckBlockedSetProperty("SchemaXmlWithResourceTokens", proxyContext);
			val.SchemaXmlWithResourceTokens = DataConverter.ToString(node, proxyContext);
			break;
		case "Sealed":
			CheckBlockedSetProperty("Sealed", proxyContext);
			val.Sealed = DataConverter.ToBoolean(node, proxyContext);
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
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPContentType val = (SPContentType)((target is SPContentType) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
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
		case "DisplayFormTemplateName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayFormTemplateName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DisplayFormTemplateName, proxyContext);
			break;
		case "DisplayFormUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayFormUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DisplayFormUrl, proxyContext);
			break;
		case "DocumentTemplate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DocumentTemplate", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DocumentTemplate, proxyContext);
			break;
		case "DocumentTemplateUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DocumentTemplateUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DocumentTemplateUrl, proxyContext);
			break;
		case "EditFormTemplateName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EditFormTemplateName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.EditFormTemplateName, proxyContext);
			break;
		case "EditFormUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EditFormUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.EditFormUrl, proxyContext);
			break;
		case "FieldLinks":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FieldLinks", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.FieldLinks, field.ObjectQuery, proxyContext);
			break;
		case "Fields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Fields", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Fields, field.ObjectQuery, proxyContext);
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
		case "Hidden":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Hidden", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPContentTypeId>(writer, val.Id, proxyContext);
			break;
		case "JSLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("JSLink", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.JSLink, proxyContext);
			break;
		case "MobileDisplayFormUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MobileDisplayFormUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.MobileDisplayFormUrl, proxyContext);
			break;
		case "MobileEditFormUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MobileEditFormUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.MobileEditFormUrl, proxyContext);
			break;
		case "MobileNewFormUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MobileNewFormUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.MobileNewFormUrl, proxyContext);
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
		case "NameResource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NameResource", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.NameResource, field.ObjectQuery, proxyContext);
			break;
		case "NewFormTemplateName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NewFormTemplateName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.NewFormTemplateName, proxyContext);
			break;
		case "NewFormUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NewFormUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.NewFormUrl, proxyContext);
			break;
		case "Parent":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Parent", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Parent_Client, field.ObjectQuery, proxyContext);
			break;
		case "ReadOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReadOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ReadOnly, proxyContext);
			break;
		case "SchemaXml":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SchemaXml", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SchemaXml, proxyContext);
			break;
		case "SchemaXmlWithResourceTokens":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SchemaXmlWithResourceTokens", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SchemaXmlWithResourceTokens, proxyContext);
			break;
		case "Scope":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Scope", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Scope, proxyContext);
			break;
		case "Sealed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Sealed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Sealed, proxyContext);
			break;
		case "StringId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StringId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.StringId, proxyContext);
			break;
		case "WorkflowAssociations":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowAssociations", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.WorkflowAssociations, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = (SPContentType)((target is SPContentType) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("DisplayFormTemplateName", proxyContext);
			writer.WriteName("DisplayFormTemplateName");
			proxyContext.BeginPerformanceMarker("DisplayFormTemplateName");
			DataConverter.WriteString(writer, val.DisplayFormTemplateName, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayFormTemplateName");
			CheckBlockedGetProperty("DisplayFormUrl", proxyContext);
			writer.WriteName("DisplayFormUrl");
			proxyContext.BeginPerformanceMarker("DisplayFormUrl");
			DataConverter.WriteString(writer, val.DisplayFormUrl, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayFormUrl");
			CheckBlockedGetProperty("DocumentTemplate", proxyContext);
			writer.WriteName("DocumentTemplate");
			proxyContext.BeginPerformanceMarker("DocumentTemplate");
			DataConverter.WriteString(writer, val.DocumentTemplate, proxyContext);
			proxyContext.EndPerformanceMarker("DocumentTemplate");
			CheckBlockedGetProperty("DocumentTemplateUrl", proxyContext);
			writer.WriteName("DocumentTemplateUrl");
			proxyContext.BeginPerformanceMarker("DocumentTemplateUrl");
			DataConverter.WriteString(writer, val.DocumentTemplateUrl, proxyContext);
			proxyContext.EndPerformanceMarker("DocumentTemplateUrl");
			CheckBlockedGetProperty("EditFormTemplateName", proxyContext);
			writer.WriteName("EditFormTemplateName");
			proxyContext.BeginPerformanceMarker("EditFormTemplateName");
			DataConverter.WriteString(writer, val.EditFormTemplateName, proxyContext);
			proxyContext.EndPerformanceMarker("EditFormTemplateName");
			CheckBlockedGetProperty("EditFormUrl", proxyContext);
			writer.WriteName("EditFormUrl");
			proxyContext.BeginPerformanceMarker("EditFormUrl");
			DataConverter.WriteString(writer, val.EditFormUrl, proxyContext);
			proxyContext.EndPerformanceMarker("EditFormUrl");
			CheckBlockedGetProperty("Group", proxyContext);
			writer.WriteName("Group");
			proxyContext.BeginPerformanceMarker("Group");
			DataConverter.WriteString(writer, val.Group, proxyContext);
			proxyContext.EndPerformanceMarker("Group");
			CheckBlockedGetProperty("Hidden", proxyContext);
			writer.WriteName("Hidden");
			proxyContext.BeginPerformanceMarker("Hidden");
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			proxyContext.EndPerformanceMarker("Hidden");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteAsJson<SPContentTypeId>(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("JSLink", proxyContext);
			writer.WriteName("JSLink");
			proxyContext.BeginPerformanceMarker("JSLink");
			DataConverter.WriteString(writer, val.JSLink, proxyContext);
			proxyContext.EndPerformanceMarker("JSLink");
			CheckBlockedGetProperty("MobileDisplayFormUrl", proxyContext);
			writer.WriteName("MobileDisplayFormUrl");
			proxyContext.BeginPerformanceMarker("MobileDisplayFormUrl");
			DataConverter.WriteString(writer, val.MobileDisplayFormUrl, proxyContext);
			proxyContext.EndPerformanceMarker("MobileDisplayFormUrl");
			CheckBlockedGetProperty("MobileEditFormUrl", proxyContext);
			writer.WriteName("MobileEditFormUrl");
			proxyContext.BeginPerformanceMarker("MobileEditFormUrl");
			DataConverter.WriteString(writer, val.MobileEditFormUrl, proxyContext);
			proxyContext.EndPerformanceMarker("MobileEditFormUrl");
			CheckBlockedGetProperty("MobileNewFormUrl", proxyContext);
			writer.WriteName("MobileNewFormUrl");
			proxyContext.BeginPerformanceMarker("MobileNewFormUrl");
			DataConverter.WriteString(writer, val.MobileNewFormUrl, proxyContext);
			proxyContext.EndPerformanceMarker("MobileNewFormUrl");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("NewFormTemplateName", proxyContext);
			writer.WriteName("NewFormTemplateName");
			proxyContext.BeginPerformanceMarker("NewFormTemplateName");
			DataConverter.WriteString(writer, val.NewFormTemplateName, proxyContext);
			proxyContext.EndPerformanceMarker("NewFormTemplateName");
			CheckBlockedGetProperty("NewFormUrl", proxyContext);
			writer.WriteName("NewFormUrl");
			proxyContext.BeginPerformanceMarker("NewFormUrl");
			DataConverter.WriteString(writer, val.NewFormUrl, proxyContext);
			proxyContext.EndPerformanceMarker("NewFormUrl");
			CheckBlockedGetProperty("ReadOnly", proxyContext);
			writer.WriteName("ReadOnly");
			proxyContext.BeginPerformanceMarker("ReadOnly");
			DataConverter.WriteBoolean(writer, val.ReadOnly, proxyContext);
			proxyContext.EndPerformanceMarker("ReadOnly");
			CheckBlockedGetProperty("SchemaXml", proxyContext);
			writer.WriteName("SchemaXml");
			proxyContext.BeginPerformanceMarker("SchemaXml");
			DataConverter.WriteString(writer, val.SchemaXml, proxyContext);
			proxyContext.EndPerformanceMarker("SchemaXml");
			CheckBlockedGetProperty("Scope", proxyContext);
			writer.WriteName("Scope");
			proxyContext.BeginPerformanceMarker("Scope");
			DataConverter.WriteString(writer, val.Scope, proxyContext);
			proxyContext.EndPerformanceMarker("Scope");
			CheckBlockedGetProperty("Sealed", proxyContext);
			writer.WriteName("Sealed");
			proxyContext.BeginPerformanceMarker("Sealed");
			DataConverter.WriteBoolean(writer, val.Sealed, proxyContext);
			proxyContext.EndPerformanceMarker("Sealed");
			CheckBlockedGetProperty("StringId", proxyContext);
			writer.WriteName("StringId");
			proxyContext.BeginPerformanceMarker("StringId");
			DataConverter.WriteString(writer, val.StringId, proxyContext);
			proxyContext.EndPerformanceMarker("StringId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPContentType val = (SPContentType)((target is SPContentType) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPContentType val = (SPContentType)((target is SPContentType) ? target : null);
		if (val == null)
		{
			return null;
		}
		return SPObjectUrlPath.GetUrlPath(val);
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

	private static void RestUpdate_MethodProxy(SPContentType target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void Update_MethodProxy(SPContentType target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		target.Update(flag);
	}

	private static void DeleteObject_MethodProxy(SPContentType target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPContentType val = (SPContentType)((target is SPContentType) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "RestUpdate":
			isVoid = true;
			CheckBlockedMethod("RestUpdate", proxyContext);
			RestUpdate_MethodProxy(val, xmlargs, proxyContext);
			return null;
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
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPContentType val = (SPContentType)((target is SPContentType) ? target : null);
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
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = node.ConvertTo<string>();
			break;
		case "DisplayFormTemplateName":
			CheckBlockedSetProperty("DisplayFormTemplateName", proxyContext);
			val.DisplayFormTemplateName = node.ConvertTo<string>();
			break;
		case "DisplayFormUrl":
			CheckBlockedSetProperty("DisplayFormUrl", proxyContext);
			val.DisplayFormUrl = node.ConvertTo<string>();
			break;
		case "DocumentTemplate":
			CheckBlockedSetProperty("DocumentTemplate", proxyContext);
			val.DocumentTemplate = node.ConvertTo<string>();
			break;
		case "EditFormTemplateName":
			CheckBlockedSetProperty("EditFormTemplateName", proxyContext);
			val.EditFormTemplateName = node.ConvertTo<string>();
			break;
		case "EditFormUrl":
			CheckBlockedSetProperty("EditFormUrl", proxyContext);
			val.EditFormUrl = node.ConvertTo<string>();
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			val.Group = node.ConvertTo<string>();
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = node.ConvertTo<bool>();
			break;
		case "JSLink":
			CheckBlockedSetProperty("JSLink", proxyContext);
			val.JSLink = node.ConvertTo<string>();
			break;
		case "MobileDisplayFormUrl":
			CheckBlockedSetProperty("MobileDisplayFormUrl", proxyContext);
			val.MobileDisplayFormUrl = node.ConvertTo<string>();
			break;
		case "MobileEditFormUrl":
			CheckBlockedSetProperty("MobileEditFormUrl", proxyContext);
			val.MobileEditFormUrl = node.ConvertTo<string>();
			break;
		case "MobileNewFormUrl":
			CheckBlockedSetProperty("MobileNewFormUrl", proxyContext);
			val.MobileNewFormUrl = node.ConvertTo<string>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			val.Name = node.ConvertTo<string>();
			break;
		case "NewFormTemplateName":
			CheckBlockedSetProperty("NewFormTemplateName", proxyContext);
			val.NewFormTemplateName = node.ConvertTo<string>();
			break;
		case "NewFormUrl":
			CheckBlockedSetProperty("NewFormUrl", proxyContext);
			val.NewFormUrl = node.ConvertTo<string>();
			break;
		case "ReadOnly":
			CheckBlockedSetProperty("ReadOnly", proxyContext);
			val.ReadOnly = node.ConvertTo<bool>();
			break;
		case "SchemaXmlWithResourceTokens":
			CheckBlockedSetProperty("SchemaXmlWithResourceTokens", proxyContext);
			val.SchemaXmlWithResourceTokens = node.ConvertTo<string>();
			break;
		case "Sealed":
			CheckBlockedSetProperty("Sealed", proxyContext);
			val.Sealed = node.ConvertTo<bool>();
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
			Name = "RestUpdate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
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
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "updateChildren",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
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
			Name = "DisplayFormTemplateName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DisplayFormTemplateName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DisplayFormUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DisplayFormUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DocumentTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DocumentTemplate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DocumentTemplateUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DocumentTemplateUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EditFormTemplateName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EditFormTemplateName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EditFormUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EditFormUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldLinks",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldLinkCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FieldLinks",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Fields",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Fields",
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
			Name = "Hidden",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Hidden",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPContentTypeId),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)default(SPContentTypeId),
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "JSLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "JSLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MobileDisplayFormUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MobileDisplayFormUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MobileEditFormUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MobileEditFormUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MobileNewFormUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MobileNewFormUrl",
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
			Name = "NameResource",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserResource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NameResource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NewFormTemplateName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NewFormTemplateName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NewFormUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NewFormUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Parent",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPContentType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Parent_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ReadOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SchemaXml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SchemaXml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SchemaXmlWithResourceTokens",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SchemaXmlWithResourceTokens",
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
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Scope",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Sealed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Sealed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StringId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StringId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowAssociations",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWorkflowAssociationCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowAssociations",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
