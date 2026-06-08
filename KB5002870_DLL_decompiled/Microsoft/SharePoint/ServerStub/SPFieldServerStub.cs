using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPField), TargetTypeId = "{c4121b04-0f57-4b1d-a145-d25426b16480}")]
public class SPFieldServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[37]
	{
		"AutoIndexed", "CanBeDeleted", "ClientSideComponentId", "ClientSideComponentProperties", "CustomFormatter", "DefaultFormula", "DefaultValue", "Description", "Direction", "EnforceUniqueValues",
		"EntityPropertyName", "Filterable", "FromBaseType", "Group", "Hidden", "Id", "Indexed", "InternalName", "JSLink", "NoCrawl",
		"PinnedToFiltersPane", "ReadOnlyField", "Required", "SchemaXml", "SchemaXmlWithResourceTokens", "Scope", "Sealed", "ShowInFiltersPane", "Sortable", "StaticName",
		"Title", "FieldTypeKind", "TypeAsString", "TypeDisplayName", "TypeShortDescription", "ValidationFormula", "ValidationMessage"
	};

	private static string[] s_refProperties = new string[2] { "DescriptionResource", "TitleResource" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[2] { "NoCrawl", "SchemaXmlWithResourceTokens" };

	private static Guid s_targetTypeId = new Guid("{c4121b04-0f57-4b1d-a145-d25426b16480}");

	private static string[] s_keyProperties = new string[1] { "Id" };

	protected override Type TargetType => typeof(SPField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Field";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void ValidateSetValue_MethodProxy(SPField target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		target.ValidateParseAndSetValue(val, text);
	}

	private static void UpdateAndPushChanges_MethodProxy(SPField target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		target.Update(flag);
	}

	private static void Update_MethodProxy(SPField target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPField target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void SetShowInDisplayForm_MethodProxy(SPField target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool showInDisplayForm = DataConverter.ToBoolean(argument, proxyContext);
		target.SetShowInDisplayForm(showInDisplayForm);
	}

	private static void SetShowInEditForm_MethodProxy(SPField target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool showInEditForm = DataConverter.ToBoolean(argument, proxyContext);
		target.SetShowInEditForm(showInEditForm);
	}

	private static void SetShowInNewForm_MethodProxy(SPField target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool showInNewForm = DataConverter.ToBoolean(argument, proxyContext);
		target.SetShowInNewForm(showInNewForm);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPField val = (SPField)((target is SPField) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ValidateSetValue":
			isVoid = true;
			CheckBlockedMethod("ValidateSetValue", proxyContext);
			ValidateSetValue_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UpdateAndPushChanges":
			isVoid = true;
			CheckBlockedMethod("UpdateAndPushChanges", proxyContext);
			UpdateAndPushChanges_MethodProxy(val, xmlargs, proxyContext);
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
		case "SetShowInDisplayForm":
			isVoid = true;
			CheckBlockedMethod("SetShowInDisplayForm", proxyContext);
			SetShowInDisplayForm_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SetShowInEditForm":
			isVoid = true;
			CheckBlockedMethod("SetShowInEditForm", proxyContext);
			SetShowInEditForm_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SetShowInNewForm":
			isVoid = true;
			CheckBlockedMethod("SetShowInNewForm", proxyContext);
			SetShowInNewForm_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPField val = (SPField)((target is SPField) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AutoIndexed":
			CheckBlockedGetProperty("AutoIndexed", proxyContext);
			return val.AutoIndexed;
		case "CanBeDeleted":
			CheckBlockedGetProperty("CanBeDeleted", proxyContext);
			return val.CanBeDeleted;
		case "ClientSideComponentId":
			CheckBlockedGetProperty("ClientSideComponentId", proxyContext);
			return val.ClientSideComponentId;
		case "ClientSideComponentProperties":
			CheckBlockedGetProperty("ClientSideComponentProperties", proxyContext);
			return val.ClientSideComponentProperties;
		case "CustomFormatter":
			CheckBlockedGetProperty("CustomFormatter", proxyContext);
			return val.CustomFormatter;
		case "DefaultFormula":
			CheckBlockedGetProperty("DefaultFormula", proxyContext);
			return val.DefaultFormula;
		case "DefaultValue":
			CheckBlockedGetProperty("DefaultValue", proxyContext);
			return val.DefaultValue;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "DescriptionResource":
			CheckBlockedGetProperty("DescriptionResource", proxyContext);
			return val.DescriptionResource;
		case "Direction":
			CheckBlockedGetProperty("Direction", proxyContext);
			return val.Direction;
		case "EnforceUniqueValues":
			CheckBlockedGetProperty("EnforceUniqueValues", proxyContext);
			return val.EnforceUniqueValues;
		case "EntityPropertyName":
			CheckBlockedGetProperty("EntityPropertyName", proxyContext);
			return val.EntityPropertyName;
		case "Filterable":
			CheckBlockedGetProperty("Filterable", proxyContext);
			return val.Filterable;
		case "FromBaseType":
			CheckBlockedGetProperty("FromBaseType", proxyContext);
			return val.FromBaseType;
		case "Group":
			CheckBlockedGetProperty("Group", proxyContext);
			return val.Group;
		case "Hidden":
			CheckBlockedGetProperty("Hidden", proxyContext);
			return val.Hidden;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "Indexed":
			CheckBlockedGetProperty("Indexed", proxyContext);
			return val.Indexed;
		case "InternalName":
			CheckBlockedGetProperty("InternalName", proxyContext);
			return val.InternalName;
		case "JSLink":
			CheckBlockedGetProperty("JSLink", proxyContext);
			return val.JSLink;
		case "NoCrawl":
			CheckBlockedGetProperty("NoCrawl", proxyContext);
			return val.NoCrawl;
		case "PinnedToFiltersPane":
			CheckBlockedGetProperty("PinnedToFiltersPane", proxyContext);
			return val.PinnedToFiltersPane;
		case "ReadOnlyField":
			CheckBlockedGetProperty("ReadOnlyField", proxyContext);
			return val.ReadOnlyField;
		case "Required":
			CheckBlockedGetProperty("Required", proxyContext);
			return val.Required;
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
		case "ShowInFiltersPane":
			CheckBlockedGetProperty("ShowInFiltersPane", proxyContext);
			return val.ShowInFiltersPane;
		case "Sortable":
			CheckBlockedGetProperty("Sortable", proxyContext);
			return val.Sortable;
		case "StaticName":
			CheckBlockedGetProperty("StaticName", proxyContext);
			return val.StaticName;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "TitleResource":
			CheckBlockedGetProperty("TitleResource", proxyContext);
			return val.TitleResource;
		case "FieldTypeKind":
			CheckBlockedGetProperty("FieldTypeKind", proxyContext);
			return val.Type;
		case "TypeAsString":
			CheckBlockedGetProperty("TypeAsString", proxyContext);
			return val.TypeAsString;
		case "TypeDisplayName":
			CheckBlockedGetProperty("TypeDisplayName", proxyContext);
			return val.TypeDisplayName;
		case "TypeShortDescription":
			CheckBlockedGetProperty("TypeShortDescription", proxyContext);
			return val.TypeShortDescription;
		case "ValidationFormula":
			CheckBlockedGetProperty("ValidationFormula", proxyContext);
			return val.ValidationFormula;
		case "ValidationMessage":
			CheckBlockedGetProperty("ValidationMessage", proxyContext);
			return val.ValidationMessage;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPField val = (SPField)((target is SPField) ? target : null);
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
		case "CustomFormatter":
			CheckBlockedSetProperty("CustomFormatter", proxyContext);
			val.CustomFormatter = DataConverter.ToString(node, proxyContext);
			break;
		case "DefaultFormula":
			CheckBlockedSetProperty("DefaultFormula", proxyContext);
			val.DefaultFormula = DataConverter.ToString(node, proxyContext);
			break;
		case "DefaultValue":
			CheckBlockedSetProperty("DefaultValue", proxyContext);
			val.DefaultValue = DataConverter.ToString(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "Direction":
			CheckBlockedSetProperty("Direction", proxyContext);
			val.Direction = DataConverter.ToString(node, proxyContext);
			break;
		case "EnforceUniqueValues":
			CheckBlockedSetProperty("EnforceUniqueValues", proxyContext);
			val.EnforceUniqueValues = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			val.Group = DataConverter.ToString(node, proxyContext);
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Indexed":
			CheckBlockedSetProperty("Indexed", proxyContext);
			val.Indexed = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "JSLink":
			CheckBlockedSetProperty("JSLink", proxyContext);
			val.JSLink = DataConverter.ToString(node, proxyContext);
			break;
		case "NoCrawl":
			CheckBlockedSetProperty("NoCrawl", proxyContext);
			val.NoCrawl = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "PinnedToFiltersPane":
			CheckBlockedSetProperty("PinnedToFiltersPane", proxyContext);
			val.PinnedToFiltersPane = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ReadOnlyField":
			CheckBlockedSetProperty("ReadOnlyField", proxyContext);
			val.ReadOnlyField = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Required":
			CheckBlockedSetProperty("Required", proxyContext);
			val.Required = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "SchemaXml":
			CheckBlockedSetProperty("SchemaXml", proxyContext);
			val.SchemaXml = DataConverter.ToString(node, proxyContext);
			break;
		case "Sealed":
			CheckBlockedSetProperty("Sealed", proxyContext);
			val.Sealed = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ShowInFiltersPane":
			CheckBlockedSetProperty("ShowInFiltersPane", proxyContext);
			val.ShowInFiltersPane = DataConverter.ToEnum<ShowInFiltersPaneStatus>(node, proxyContext);
			break;
		case "StaticName":
			CheckBlockedSetProperty("StaticName", proxyContext);
			val.StaticName = DataConverter.ToString(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
			break;
		case "FieldTypeKind":
			CheckBlockedSetProperty("FieldTypeKind", proxyContext);
			val.Type = DataConverter.ToEnum<SPFieldType>(node, proxyContext);
			break;
		case "TypeAsString":
			CheckBlockedSetProperty("TypeAsString", proxyContext);
			val.TypeAsString = DataConverter.ToString(node, proxyContext);
			break;
		case "ValidationFormula":
			CheckBlockedSetProperty("ValidationFormula", proxyContext);
			val.ValidationFormula = DataConverter.ToString(node, proxyContext);
			break;
		case "ValidationMessage":
			CheckBlockedSetProperty("ValidationMessage", proxyContext);
			val.ValidationMessage = DataConverter.ToString(node, proxyContext);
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
		//IL_0b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPField val = (SPField)((target is SPField) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AutoIndexed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AutoIndexed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AutoIndexed, proxyContext);
			break;
		case "CanBeDeleted":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanBeDeleted", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanBeDeleted, proxyContext);
			break;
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
		case "CustomFormatter":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFormatter", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CustomFormatter, proxyContext);
			break;
		case "DefaultFormula":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultFormula", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DefaultFormula, proxyContext);
			break;
		case "DefaultValue":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultValue", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DefaultValue, proxyContext);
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
		case "Direction":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Direction", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Direction, proxyContext);
			break;
		case "EnforceUniqueValues":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnforceUniqueValues", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnforceUniqueValues, proxyContext);
			break;
		case "EntityPropertyName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EntityPropertyName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.EntityPropertyName, proxyContext);
			break;
		case "Filterable":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Filterable", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Filterable, proxyContext);
			break;
		case "FromBaseType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FromBaseType", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.FromBaseType, proxyContext);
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
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			break;
		case "Indexed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Indexed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Indexed, proxyContext);
			break;
		case "InternalName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InternalName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.InternalName, proxyContext);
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
		case "NoCrawl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NoCrawl", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.NoCrawl, proxyContext);
			break;
		case "PinnedToFiltersPane":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PinnedToFiltersPane", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.PinnedToFiltersPane, proxyContext);
			break;
		case "ReadOnlyField":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReadOnlyField", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ReadOnlyField, proxyContext);
			break;
		case "Required":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Required", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Required, proxyContext);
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
		case "ShowInFiltersPane":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowInFiltersPane", proxyContext);
			flag = true;
			DataConverter.WriteEnum<ShowInFiltersPaneStatus>(writer, val.ShowInFiltersPane, proxyContext);
			break;
		case "Sortable":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Sortable", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Sortable, proxyContext);
			break;
		case "StaticName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StaticName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.StaticName, proxyContext);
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
		case "FieldTypeKind":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FieldTypeKind", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPFieldType>(writer, val.Type, proxyContext);
			break;
		case "TypeAsString":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TypeAsString", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TypeAsString, proxyContext);
			break;
		case "TypeDisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TypeDisplayName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TypeDisplayName, proxyContext);
			break;
		case "TypeShortDescription":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TypeShortDescription", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TypeShortDescription, proxyContext);
			break;
		case "ValidationFormula":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ValidationFormula", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ValidationFormula, proxyContext);
			break;
		case "ValidationMessage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ValidationMessage", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ValidationMessage, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		SPField val = (SPField)((target is SPField) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AutoIndexed", proxyContext);
			writer.WriteName("AutoIndexed");
			proxyContext.BeginPerformanceMarker("AutoIndexed");
			DataConverter.WriteBoolean(writer, val.AutoIndexed, proxyContext);
			proxyContext.EndPerformanceMarker("AutoIndexed");
			CheckBlockedGetProperty("CanBeDeleted", proxyContext);
			writer.WriteName("CanBeDeleted");
			proxyContext.BeginPerformanceMarker("CanBeDeleted");
			DataConverter.WriteBoolean(writer, val.CanBeDeleted, proxyContext);
			proxyContext.EndPerformanceMarker("CanBeDeleted");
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
			CheckBlockedGetProperty("CustomFormatter", proxyContext);
			writer.WriteName("CustomFormatter");
			proxyContext.BeginPerformanceMarker("CustomFormatter");
			DataConverter.WriteString(writer, val.CustomFormatter, proxyContext);
			proxyContext.EndPerformanceMarker("CustomFormatter");
			CheckBlockedGetProperty("DefaultFormula", proxyContext);
			writer.WriteName("DefaultFormula");
			proxyContext.BeginPerformanceMarker("DefaultFormula");
			DataConverter.WriteString(writer, val.DefaultFormula, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultFormula");
			CheckBlockedGetProperty("DefaultValue", proxyContext);
			writer.WriteName("DefaultValue");
			proxyContext.BeginPerformanceMarker("DefaultValue");
			DataConverter.WriteString(writer, val.DefaultValue, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultValue");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("Direction", proxyContext);
			writer.WriteName("Direction");
			proxyContext.BeginPerformanceMarker("Direction");
			DataConverter.WriteString(writer, val.Direction, proxyContext);
			proxyContext.EndPerformanceMarker("Direction");
			CheckBlockedGetProperty("EnforceUniqueValues", proxyContext);
			writer.WriteName("EnforceUniqueValues");
			proxyContext.BeginPerformanceMarker("EnforceUniqueValues");
			DataConverter.WriteBoolean(writer, val.EnforceUniqueValues, proxyContext);
			proxyContext.EndPerformanceMarker("EnforceUniqueValues");
			CheckBlockedGetProperty("EntityPropertyName", proxyContext);
			writer.WriteName("EntityPropertyName");
			proxyContext.BeginPerformanceMarker("EntityPropertyName");
			DataConverter.WriteString(writer, val.EntityPropertyName, proxyContext);
			proxyContext.EndPerformanceMarker("EntityPropertyName");
			CheckBlockedGetProperty("Filterable", proxyContext);
			writer.WriteName("Filterable");
			proxyContext.BeginPerformanceMarker("Filterable");
			DataConverter.WriteBoolean(writer, val.Filterable, proxyContext);
			proxyContext.EndPerformanceMarker("Filterable");
			CheckBlockedGetProperty("FromBaseType", proxyContext);
			writer.WriteName("FromBaseType");
			proxyContext.BeginPerformanceMarker("FromBaseType");
			DataConverter.WriteBoolean(writer, val.FromBaseType, proxyContext);
			proxyContext.EndPerformanceMarker("FromBaseType");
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
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Indexed", proxyContext);
			writer.WriteName("Indexed");
			proxyContext.BeginPerformanceMarker("Indexed");
			DataConverter.WriteBoolean(writer, val.Indexed, proxyContext);
			proxyContext.EndPerformanceMarker("Indexed");
			CheckBlockedGetProperty("InternalName", proxyContext);
			writer.WriteName("InternalName");
			proxyContext.BeginPerformanceMarker("InternalName");
			DataConverter.WriteString(writer, val.InternalName, proxyContext);
			proxyContext.EndPerformanceMarker("InternalName");
			CheckBlockedGetProperty("JSLink", proxyContext);
			writer.WriteName("JSLink");
			proxyContext.BeginPerformanceMarker("JSLink");
			DataConverter.WriteString(writer, val.JSLink, proxyContext);
			proxyContext.EndPerformanceMarker("JSLink");
			CheckBlockedGetProperty("PinnedToFiltersPane", proxyContext);
			writer.WriteName("PinnedToFiltersPane");
			proxyContext.BeginPerformanceMarker("PinnedToFiltersPane");
			DataConverter.WriteBoolean(writer, val.PinnedToFiltersPane, proxyContext);
			proxyContext.EndPerformanceMarker("PinnedToFiltersPane");
			CheckBlockedGetProperty("ReadOnlyField", proxyContext);
			writer.WriteName("ReadOnlyField");
			proxyContext.BeginPerformanceMarker("ReadOnlyField");
			DataConverter.WriteBoolean(writer, val.ReadOnlyField, proxyContext);
			proxyContext.EndPerformanceMarker("ReadOnlyField");
			CheckBlockedGetProperty("Required", proxyContext);
			writer.WriteName("Required");
			proxyContext.BeginPerformanceMarker("Required");
			DataConverter.WriteBoolean(writer, val.Required, proxyContext);
			proxyContext.EndPerformanceMarker("Required");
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
			CheckBlockedGetProperty("ShowInFiltersPane", proxyContext);
			writer.WriteName("ShowInFiltersPane");
			proxyContext.BeginPerformanceMarker("ShowInFiltersPane");
			DataConverter.WriteEnum<ShowInFiltersPaneStatus>(writer, val.ShowInFiltersPane, proxyContext);
			proxyContext.EndPerformanceMarker("ShowInFiltersPane");
			CheckBlockedGetProperty("Sortable", proxyContext);
			writer.WriteName("Sortable");
			proxyContext.BeginPerformanceMarker("Sortable");
			DataConverter.WriteBoolean(writer, val.Sortable, proxyContext);
			proxyContext.EndPerformanceMarker("Sortable");
			CheckBlockedGetProperty("StaticName", proxyContext);
			writer.WriteName("StaticName");
			proxyContext.BeginPerformanceMarker("StaticName");
			DataConverter.WriteString(writer, val.StaticName, proxyContext);
			proxyContext.EndPerformanceMarker("StaticName");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("FieldTypeKind", proxyContext);
			writer.WriteName("FieldTypeKind");
			proxyContext.BeginPerformanceMarker("FieldTypeKind");
			DataConverter.WriteEnum<SPFieldType>(writer, val.Type, proxyContext);
			proxyContext.EndPerformanceMarker("FieldTypeKind");
			CheckBlockedGetProperty("TypeAsString", proxyContext);
			writer.WriteName("TypeAsString");
			proxyContext.BeginPerformanceMarker("TypeAsString");
			DataConverter.WriteString(writer, val.TypeAsString, proxyContext);
			proxyContext.EndPerformanceMarker("TypeAsString");
			CheckBlockedGetProperty("TypeDisplayName", proxyContext);
			writer.WriteName("TypeDisplayName");
			proxyContext.BeginPerformanceMarker("TypeDisplayName");
			DataConverter.WriteString(writer, val.TypeDisplayName, proxyContext);
			proxyContext.EndPerformanceMarker("TypeDisplayName");
			CheckBlockedGetProperty("TypeShortDescription", proxyContext);
			writer.WriteName("TypeShortDescription");
			proxyContext.BeginPerformanceMarker("TypeShortDescription");
			DataConverter.WriteString(writer, val.TypeShortDescription, proxyContext);
			proxyContext.EndPerformanceMarker("TypeShortDescription");
			CheckBlockedGetProperty("ValidationFormula", proxyContext);
			writer.WriteName("ValidationFormula");
			proxyContext.BeginPerformanceMarker("ValidationFormula");
			DataConverter.WriteString(writer, val.ValidationFormula, proxyContext);
			proxyContext.EndPerformanceMarker("ValidationFormula");
			CheckBlockedGetProperty("ValidationMessage", proxyContext);
			writer.WriteName("ValidationMessage");
			proxyContext.BeginPerformanceMarker("ValidationMessage");
			DataConverter.WriteString(writer, val.ValidationMessage, proxyContext);
			proxyContext.EndPerformanceMarker("ValidationMessage");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPField val = (SPField)((target is SPField) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPField val = (SPField)((target is SPField) ? target : null);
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

	private static void ValidateSetValue_MethodProxy(SPField target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		target.ValidateParseAndSetValue(val, text);
	}

	private static void UpdateAndPushChanges_MethodProxy(SPField target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		target.Update(flag);
	}

	private static void Update_MethodProxy(SPField target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(SPField target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void SetShowInDisplayForm_MethodProxy(SPField target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool showInDisplayForm = argument.ConvertTo<bool>();
		target.SetShowInDisplayForm(showInDisplayForm);
	}

	private static void SetShowInEditForm_MethodProxy(SPField target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool showInEditForm = argument.ConvertTo<bool>();
		target.SetShowInEditForm(showInEditForm);
	}

	private static void SetShowInNewForm_MethodProxy(SPField target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool showInNewForm = argument.ConvertTo<bool>();
		target.SetShowInNewForm(showInNewForm);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPField val = (SPField)((target is SPField) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ValidateSetValue":
			isVoid = true;
			CheckBlockedMethod("ValidateSetValue", proxyContext);
			ValidateSetValue_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UpdateAndPushChanges":
			isVoid = true;
			CheckBlockedMethod("UpdateAndPushChanges", proxyContext);
			UpdateAndPushChanges_MethodProxy(val, xmlargs, proxyContext);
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
		case "SetShowInDisplayForm":
			isVoid = true;
			CheckBlockedMethod("SetShowInDisplayForm", proxyContext);
			SetShowInDisplayForm_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SetShowInEditForm":
			isVoid = true;
			CheckBlockedMethod("SetShowInEditForm", proxyContext);
			SetShowInEditForm_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SetShowInNewForm":
			isVoid = true;
			CheckBlockedMethod("SetShowInNewForm", proxyContext);
			SetShowInNewForm_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPField val = (SPField)((target is SPField) ? target : null);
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
		case "CustomFormatter":
			CheckBlockedSetProperty("CustomFormatter", proxyContext);
			val.CustomFormatter = node.ConvertTo<string>();
			break;
		case "DefaultFormula":
			CheckBlockedSetProperty("DefaultFormula", proxyContext);
			val.DefaultFormula = node.ConvertTo<string>();
			break;
		case "DefaultValue":
			CheckBlockedSetProperty("DefaultValue", proxyContext);
			val.DefaultValue = node.ConvertTo<string>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = node.ConvertTo<string>();
			break;
		case "Direction":
			CheckBlockedSetProperty("Direction", proxyContext);
			val.Direction = node.ConvertTo<string>();
			break;
		case "EnforceUniqueValues":
			CheckBlockedSetProperty("EnforceUniqueValues", proxyContext);
			val.EnforceUniqueValues = node.ConvertTo<bool>();
			break;
		case "Group":
			CheckBlockedSetProperty("Group", proxyContext);
			val.Group = node.ConvertTo<string>();
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = node.ConvertTo<bool>();
			break;
		case "Indexed":
			CheckBlockedSetProperty("Indexed", proxyContext);
			val.Indexed = node.ConvertTo<bool>();
			break;
		case "JSLink":
			CheckBlockedSetProperty("JSLink", proxyContext);
			val.JSLink = node.ConvertTo<string>();
			break;
		case "NoCrawl":
			CheckBlockedSetProperty("NoCrawl", proxyContext);
			val.NoCrawl = node.ConvertTo<bool>();
			break;
		case "PinnedToFiltersPane":
			CheckBlockedSetProperty("PinnedToFiltersPane", proxyContext);
			val.PinnedToFiltersPane = node.ConvertTo<bool>();
			break;
		case "ReadOnlyField":
			CheckBlockedSetProperty("ReadOnlyField", proxyContext);
			val.ReadOnlyField = node.ConvertTo<bool>();
			break;
		case "Required":
			CheckBlockedSetProperty("Required", proxyContext);
			val.Required = node.ConvertTo<bool>();
			break;
		case "SchemaXml":
			CheckBlockedSetProperty("SchemaXml", proxyContext);
			val.SchemaXml = node.ConvertTo<string>();
			break;
		case "Sealed":
			CheckBlockedSetProperty("Sealed", proxyContext);
			val.Sealed = node.ConvertTo<bool>();
			break;
		case "ShowInFiltersPane":
			CheckBlockedSetProperty("ShowInFiltersPane", proxyContext);
			val.ShowInFiltersPane = node.ConvertTo<ShowInFiltersPaneStatus>();
			break;
		case "StaticName":
			CheckBlockedSetProperty("StaticName", proxyContext);
			val.StaticName = node.ConvertTo<string>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
			break;
		case "FieldTypeKind":
			CheckBlockedSetProperty("FieldTypeKind", proxyContext);
			val.Type = node.ConvertTo<SPFieldType>();
			break;
		case "TypeAsString":
			CheckBlockedSetProperty("TypeAsString", proxyContext);
			val.TypeAsString = node.ConvertTo<string>();
			break;
		case "ValidationFormula":
			CheckBlockedSetProperty("ValidationFormula", proxyContext);
			val.ValidationFormula = node.ConvertTo<string>();
			break;
		case "ValidationMessage":
			CheckBlockedSetProperty("ValidationMessage", proxyContext);
			val.ValidationMessage = node.ConvertTo<string>();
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
		MethodInformation item = new MethodInformation
		{
			Name = "SetShowInDisplayForm",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetShowInDisplayForm",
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
			Name = "SetShowInEditForm",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetShowInEditForm",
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
			Name = "SetShowInNewForm",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetShowInNewForm",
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
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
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
		item = new MethodInformation
		{
			Name = "UpdateAndPushChanges",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Update",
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
			Name = "pushChangesToLists",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ValidateSetValue",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ValidateParseAndSetValue",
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
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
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
			Name = "AutoIndexed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AutoIndexed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanBeDeleted",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanBeDeleted",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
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
			Name = "CustomFormatter",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomFormatter",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultFormula",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultFormula",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultValue",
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
			Name = "Direction",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Direction",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnforceUniqueValues",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnforceUniqueValues",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EntityPropertyName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EntityPropertyName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Filterable",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Filterable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FromBaseType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "FromBaseType",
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
			Name = "Indexed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Indexed",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "InternalName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InternalName",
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
			Name = "NoCrawl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "NoCrawl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PinnedToFiltersPane",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PinnedToFiltersPane",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReadOnlyField",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ReadOnlyField",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Required",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Required",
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
			ReadOnly = false,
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
			ReadOnly = true,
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
			Name = "ShowInFiltersPane",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ShowInFiltersPaneStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(ShowInFiltersPaneStatus)0,
			OriginalName = "ShowInFiltersPane",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Sortable",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Sortable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StaticName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StaticName",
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
			Name = "FieldTypeKind",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFieldType)0,
			OriginalName = "Type",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TypeAsString",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TypeAsString",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TypeDisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TypeDisplayName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TypeShortDescription",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TypeShortDescription",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ValidationFormula",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ValidationFormula",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ValidationMessage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ValidationMessage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
