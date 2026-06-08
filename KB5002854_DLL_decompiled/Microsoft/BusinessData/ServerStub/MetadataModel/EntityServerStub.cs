using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.ServerStub.MetadataModel;

[ServerStub(typeof(Entity), TargetTypeId = "{493fb354-e4a4-4577-b7f4-64bb868c128e}")]
internal class EntityServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[3] { "EstimatedInstanceCount", "Name", "Namespace" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{493fb354-e4a4-4577-b7f4-64bb868c128e}");

	protected override Type TargetType => typeof(Entity);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.Entity";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static IdentifierCollection GetIdentifiers_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetIdentifiers();
	}

	private static int GetIdentifierCount_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetIdentifierCount();
	}

	private static LobSystem GetLobSystem_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetLobSystem();
	}

	private static View GetCreatorView_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetCreatorView(text);
	}

	private static View GetUpdaterView_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetUpdaterView(text);
	}

	private static View GetFinderView_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFinderView(text);
	}

	private static View GetSpecificFinderView_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetSpecificFinderView(text);
	}

	private static View GetDefaultSpecificFinderView_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetDefaultSpecificFinderView();
	}

	private static AbstractEntityInstance FindSpecificDefault_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Identity val = DataConverter.GetObject<Identity>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		LobSystemInstance val2 = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		return target.FindSpecificDefault(val, val2);
	}

	private static AbstractEntityInstance FindSpecific_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Identity val = DataConverter.GetObject<Identity>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		LobSystemInstance val2 = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		return target.FindSpecific(val, text, val2);
	}

	private static AbstractEntityInstance FindSpecificDefaultByBdcId_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		LobSystemInstance val = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		return target.FindSpecificDefaultByBdcId(text, val);
	}

	private static AbstractEntityInstance FindSpecificByBdcId_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		LobSystemInstance val = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		return target.FindSpecificByBdcId(text, text2, val);
	}

	private static AbstractEntityInstanceCollection FindFiltered_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		FilterCollection val = DataConverter.GetObject<FilterCollection>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		LobSystemInstance val2 = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		return target.FindFiltered(val, text, val2);
	}

	private static AbstractEntityInstanceCollection FindAssociated_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		AbstractEntityInstance val = DataConverter.GetObject<AbstractEntityInstance>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		FilterCollection val2 = DataConverter.GetObject<FilterCollection>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		LobSystemInstance val3 = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		return target.FindAssociated(val, text, val2, val3);
	}

	private static FilterCollection GetFilters_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFilters(text);
	}

	private static MethodExecutionResult Execute_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		LobSystemInstance val = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		object[] objectArray = DataConverter.GetObjectArray<object>(argument, proxyContext);
		return target.Execute(text, val, objectArray);
	}

	private static View GetAssociationView_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetAssociationView(text);
	}

	private static Identity Create_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		FieldValueDictionary val = DataConverter.GetObject<FieldValueDictionary>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		LobSystemInstance val2 = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		return target.Create(val, val2);
	}

	private static Subscription Subscribe_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		EntityEventType_Client val = DataConverter.ToEnum<EntityEventType_Client>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		NotificationCallback val2 = DataConverter.GetObject<NotificationCallback>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		LobSystemInstance val3 = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		return target.Subscribe(val, val2, text, text2, val3);
	}

	private static void Unsubscribe_MethodProxy(Entity target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Subscription val = DataConverter.GetObject<Subscription>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		LobSystemInstance val2 = DataConverter.GetObject<LobSystemInstance>(argument, proxyContext);
		target.Unsubscribe(val, text, text2, val2);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		Entity val = (Entity)((target is Entity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetIdentifiers":
			isVoid = false;
			CheckBlockedMethod("GetIdentifiers", proxyContext);
			return GetIdentifiers_MethodProxy(val, xmlargs, proxyContext);
		case "GetIdentifierCount":
			isVoid = false;
			CheckBlockedMethod("GetIdentifierCount", proxyContext);
			return GetIdentifierCount_MethodProxy(val, xmlargs, proxyContext);
		case "GetLobSystem":
			isVoid = false;
			CheckBlockedMethod("GetLobSystem", proxyContext);
			return GetLobSystem_MethodProxy(val, xmlargs, proxyContext);
		case "GetCreatorView":
			isVoid = false;
			CheckBlockedMethod("GetCreatorView", proxyContext);
			return GetCreatorView_MethodProxy(val, xmlargs, proxyContext);
		case "GetUpdaterView":
			isVoid = false;
			CheckBlockedMethod("GetUpdaterView", proxyContext);
			return GetUpdaterView_MethodProxy(val, xmlargs, proxyContext);
		case "GetFinderView":
			isVoid = false;
			CheckBlockedMethod("GetFinderView", proxyContext);
			return GetFinderView_MethodProxy(val, xmlargs, proxyContext);
		case "GetSpecificFinderView":
			isVoid = false;
			CheckBlockedMethod("GetSpecificFinderView", proxyContext);
			return GetSpecificFinderView_MethodProxy(val, xmlargs, proxyContext);
		case "GetDefaultSpecificFinderView":
			isVoid = false;
			CheckBlockedMethod("GetDefaultSpecificFinderView", proxyContext);
			return GetDefaultSpecificFinderView_MethodProxy(val, xmlargs, proxyContext);
		case "FindSpecificDefault":
			isVoid = false;
			CheckBlockedMethod("FindSpecificDefault", proxyContext);
			return FindSpecificDefault_MethodProxy(val, xmlargs, proxyContext);
		case "FindSpecific":
			isVoid = false;
			CheckBlockedMethod("FindSpecific", proxyContext);
			return FindSpecific_MethodProxy(val, xmlargs, proxyContext);
		case "FindSpecificDefaultByBdcId":
			isVoid = false;
			CheckBlockedMethod("FindSpecificDefaultByBdcId", proxyContext);
			return FindSpecificDefaultByBdcId_MethodProxy(val, xmlargs, proxyContext);
		case "FindSpecificByBdcId":
			isVoid = false;
			CheckBlockedMethod("FindSpecificByBdcId", proxyContext);
			return FindSpecificByBdcId_MethodProxy(val, xmlargs, proxyContext);
		case "FindFiltered":
			isVoid = false;
			CheckBlockedMethod("FindFiltered", proxyContext);
			return FindFiltered_MethodProxy(val, xmlargs, proxyContext);
		case "FindAssociated":
			isVoid = false;
			CheckBlockedMethod("FindAssociated", proxyContext);
			return FindAssociated_MethodProxy(val, xmlargs, proxyContext);
		case "GetFilters":
			isVoid = false;
			CheckBlockedMethod("GetFilters", proxyContext);
			return GetFilters_MethodProxy(val, xmlargs, proxyContext);
		case "Execute":
			isVoid = false;
			CheckBlockedMethod("Execute", proxyContext);
			return Execute_MethodProxy(val, xmlargs, proxyContext);
		case "GetAssociationView":
			isVoid = false;
			CheckBlockedMethod("GetAssociationView", proxyContext);
			return GetAssociationView_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "Subscribe":
			isVoid = false;
			CheckBlockedMethod("Subscribe", proxyContext);
			return Subscribe_MethodProxy(val, xmlargs, proxyContext);
		case "Unsubscribe":
			isVoid = true;
			CheckBlockedMethod("Unsubscribe", proxyContext);
			Unsubscribe_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		Entity val = (Entity)((target is Entity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "EstimatedInstanceCount":
			CheckBlockedGetProperty("EstimatedInstanceCount", proxyContext);
			return val.EstimatedInstanceCount;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "Namespace":
			CheckBlockedGetProperty("Namespace", proxyContext);
			return val.Namespace;
		default:
			return base.GetProperty(target, propName, proxyContext);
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
		bool flag = false;
		Entity val = (Entity)((target is Entity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "EstimatedInstanceCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EstimatedInstanceCount", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, val.EstimatedInstanceCount, proxyContext);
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
		case "Namespace":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Namespace", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Namespace, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		Entity val = (Entity)((target is Entity) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("EstimatedInstanceCount", proxyContext);
			writer.WriteName("EstimatedInstanceCount");
			proxyContext.BeginPerformanceMarker("EstimatedInstanceCount");
			DataConverter.WriteInt64(writer, val.EstimatedInstanceCount, proxyContext);
			proxyContext.EndPerformanceMarker("EstimatedInstanceCount");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Namespace", proxyContext);
			writer.WriteName("Namespace");
			proxyContext.BeginPerformanceMarker("Namespace");
			DataConverter.WriteString(writer, val.Namespace, proxyContext);
			proxyContext.EndPerformanceMarker("Namespace");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		Entity val = (Entity)((target is Entity) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "4da630b6-36c5-4f55-8e01-5cd40e96104d:" + val.CanonicalId;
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

	private static IdentifierCollection GetIdentifiers_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetIdentifiers();
	}

	private static int GetIdentifierCount_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetIdentifierCount();
	}

	private static LobSystem GetLobSystem_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetLobSystem();
	}

	private static View GetCreatorView_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetCreatorView(text);
	}

	private static View GetUpdaterView_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetUpdaterView(text);
	}

	private static View GetFinderView_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFinderView(text);
	}

	private static View GetSpecificFinderView_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetSpecificFinderView(text);
	}

	private static View GetDefaultSpecificFinderView_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetDefaultSpecificFinderView();
	}

	private static AbstractEntityInstance FindSpecificDefault_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Identity val = argument.ConvertTo<Identity>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		LobSystemInstance val2 = argument.ConvertTo<LobSystemInstance>();
		return target.FindSpecificDefault(val, val2);
	}

	private static AbstractEntityInstance FindSpecific_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Identity val = argument.ConvertTo<Identity>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		LobSystemInstance val2 = argument.ConvertTo<LobSystemInstance>();
		return target.FindSpecific(val, text, val2);
	}

	private static AbstractEntityInstance FindSpecificDefaultByBdcId_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		LobSystemInstance val = argument.ConvertTo<LobSystemInstance>();
		return target.FindSpecificDefaultByBdcId(text, val);
	}

	private static AbstractEntityInstance FindSpecificByBdcId_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		LobSystemInstance val = argument.ConvertTo<LobSystemInstance>();
		return target.FindSpecificByBdcId(text, text2, val);
	}

	private static AbstractEntityInstanceCollection FindFiltered_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		FilterCollection val = argument.ConvertTo<FilterCollection>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		LobSystemInstance val2 = argument.ConvertTo<LobSystemInstance>();
		return target.FindFiltered(val, text, val2);
	}

	private static AbstractEntityInstanceCollection FindAssociated_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		AbstractEntityInstance val = argument.ConvertTo<AbstractEntityInstance>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		FilterCollection val2 = argument.ConvertTo<FilterCollection>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		LobSystemInstance val3 = argument.ConvertTo<LobSystemInstance>();
		return target.FindAssociated(val, text, val2, val3);
	}

	private static FilterCollection GetFilters_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFilters(text);
	}

	private static MethodExecutionResult Execute_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		LobSystemInstance val = argument.ConvertTo<LobSystemInstance>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		object[] array = argument.ConvertTo<object[]>();
		return target.Execute(text, val, array);
	}

	private static View GetAssociationView_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetAssociationView(text);
	}

	private static Identity Create_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		FieldValueDictionary val = argument.ConvertTo<FieldValueDictionary>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		LobSystemInstance val2 = argument.ConvertTo<LobSystemInstance>();
		return target.Create(val, val2);
	}

	private static Subscription Subscribe_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		EntityEventType_Client val = argument.ConvertTo<EntityEventType_Client>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		NotificationCallback val2 = argument.ConvertTo<NotificationCallback>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		LobSystemInstance val3 = argument.ConvertTo<LobSystemInstance>();
		return target.Subscribe(val, val2, text, text2, val3);
	}

	private static void Unsubscribe_MethodProxy(Entity target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Subscription val = argument.ConvertTo<Subscription>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		LobSystemInstance val2 = argument.ConvertTo<LobSystemInstance>();
		target.Unsubscribe(val, text, text2, val2);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		Entity val = (Entity)((target is Entity) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetIdentifiers":
			isVoid = false;
			CheckBlockedMethod("GetIdentifiers", proxyContext);
			return GetIdentifiers_MethodProxy(val, xmlargs, proxyContext);
		case "GetIdentifierCount":
			isVoid = false;
			CheckBlockedMethod("GetIdentifierCount", proxyContext);
			return GetIdentifierCount_MethodProxy(val, xmlargs, proxyContext);
		case "GetLobSystem":
			isVoid = false;
			CheckBlockedMethod("GetLobSystem", proxyContext);
			return GetLobSystem_MethodProxy(val, xmlargs, proxyContext);
		case "GetCreatorView":
			isVoid = false;
			CheckBlockedMethod("GetCreatorView", proxyContext);
			return GetCreatorView_MethodProxy(val, xmlargs, proxyContext);
		case "GetUpdaterView":
			isVoid = false;
			CheckBlockedMethod("GetUpdaterView", proxyContext);
			return GetUpdaterView_MethodProxy(val, xmlargs, proxyContext);
		case "GetFinderView":
			isVoid = false;
			CheckBlockedMethod("GetFinderView", proxyContext);
			return GetFinderView_MethodProxy(val, xmlargs, proxyContext);
		case "GetSpecificFinderView":
			isVoid = false;
			CheckBlockedMethod("GetSpecificFinderView", proxyContext);
			return GetSpecificFinderView_MethodProxy(val, xmlargs, proxyContext);
		case "GetDefaultSpecificFinderView":
			isVoid = false;
			CheckBlockedMethod("GetDefaultSpecificFinderView", proxyContext);
			return GetDefaultSpecificFinderView_MethodProxy(val, xmlargs, proxyContext);
		case "FindSpecificDefault":
			isVoid = false;
			CheckBlockedMethod("FindSpecificDefault", proxyContext);
			return FindSpecificDefault_MethodProxy(val, xmlargs, proxyContext);
		case "FindSpecific":
			isVoid = false;
			CheckBlockedMethod("FindSpecific", proxyContext);
			return FindSpecific_MethodProxy(val, xmlargs, proxyContext);
		case "FindSpecificDefaultByBdcId":
			isVoid = false;
			CheckBlockedMethod("FindSpecificDefaultByBdcId", proxyContext);
			return FindSpecificDefaultByBdcId_MethodProxy(val, xmlargs, proxyContext);
		case "FindSpecificByBdcId":
			isVoid = false;
			CheckBlockedMethod("FindSpecificByBdcId", proxyContext);
			return FindSpecificByBdcId_MethodProxy(val, xmlargs, proxyContext);
		case "FindFiltered":
			isVoid = false;
			CheckBlockedMethod("FindFiltered", proxyContext);
			return FindFiltered_MethodProxy(val, xmlargs, proxyContext);
		case "FindAssociated":
			isVoid = false;
			CheckBlockedMethod("FindAssociated", proxyContext);
			return FindAssociated_MethodProxy(val, xmlargs, proxyContext);
		case "GetFilters":
			isVoid = false;
			CheckBlockedMethod("GetFilters", proxyContext);
			return GetFilters_MethodProxy(val, xmlargs, proxyContext);
		case "Execute":
			isVoid = false;
			CheckBlockedMethod("Execute", proxyContext);
			return Execute_MethodProxy(val, xmlargs, proxyContext);
		case "GetAssociationView":
			isVoid = false;
			CheckBlockedMethod("GetAssociationView", proxyContext);
			return GetAssociationView_MethodProxy(val, xmlargs, proxyContext);
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "Subscribe":
			isVoid = false;
			CheckBlockedMethod("Subscribe", proxyContext);
			return Subscribe_MethodProxy(val, xmlargs, proxyContext);
		case "Unsubscribe":
			isVoid = true;
			CheckBlockedMethod("Unsubscribe", proxyContext);
			Unsubscribe_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
			Name = "Create",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Create",
			WildcardPath = false,
			ReturnType = typeof(Identity),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldValues",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(FieldValueDictionary),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Execute",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Execute",
			WildcardPath = false,
			ReturnType = typeof(MethodExecutionResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "methodInstanceName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "inputParams",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(object[]),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "FindAssociated",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "FindAssociated",
			WildcardPath = false,
			ReturnType = typeof(AbstractEntityInstanceCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "entityInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(AbstractEntityInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "associationName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "filterList",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(FilterCollection),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "FindFiltered",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "FindFiltered",
			WildcardPath = false,
			ReturnType = typeof(AbstractEntityInstanceCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "filterList",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(FilterCollection),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "nameOfFinder",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "FindSpecific",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "FindSpecific",
			WildcardPath = false,
			ReturnType = typeof(AbstractEntityInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "identity",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Identity),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "specificFinderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "FindSpecificByBdcId",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "FindSpecificByBdcId",
			WildcardPath = false,
			ReturnType = typeof(AbstractEntityInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bdcIdentity",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "specificFinderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "FindSpecificDefault",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "FindSpecificDefault",
			WildcardPath = false,
			ReturnType = typeof(AbstractEntityInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "identity",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Identity),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "FindSpecificDefaultByBdcId",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "FindSpecificDefaultByBdcId",
			WildcardPath = false,
			ReturnType = typeof(AbstractEntityInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bdcIdentity",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAssociationView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAssociationView",
			WildcardPath = false,
			ReturnType = typeof(View),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "associationName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetCreatorView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetCreatorView",
			WildcardPath = false,
			ReturnType = typeof(View),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "methodInstanceName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetDefaultSpecificFinderView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetDefaultSpecificFinderView",
			WildcardPath = false,
			ReturnType = typeof(View),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetFilters",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFilters",
			WildcardPath = false,
			ReturnType = typeof(FilterCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "methodInstanceName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFinderView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFinderView",
			WildcardPath = false,
			ReturnType = typeof(View),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "methodInstanceName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetIdentifierCount",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetIdentifierCount",
			WildcardPath = false,
			ReturnType = typeof(int),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetIdentifiers",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetIdentifiers",
			WildcardPath = false,
			ReturnType = typeof(IdentifierCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetLobSystem",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetLobSystem",
			WildcardPath = false,
			ReturnType = typeof(LobSystem),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetSpecificFinderView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetSpecificFinderView",
			WildcardPath = false,
			ReturnType = typeof(View),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "specificFinderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetUpdaterView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetUpdaterView",
			WildcardPath = false,
			ReturnType = typeof(View),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "updaterName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Subscribe",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Subscribe",
			WildcardPath = false,
			ReturnType = typeof(Subscription),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "eventType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(EntityEventType_Client),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "notificationCallback",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(NotificationCallback),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "onBehalfOfUser",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "subscriberName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Unsubscribe",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Unsubscribe",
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
			Name = "subscription",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Subscription),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "onBehalfOfUser",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "unsubscriberName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lobSystemInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LobSystemInstance),
			ParameterODataType = ODataType.Invalid,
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
			Name = "EstimatedInstanceCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "EstimatedInstanceCount",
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
			ReadOnly = true,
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
			Name = "Namespace",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Namespace",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
