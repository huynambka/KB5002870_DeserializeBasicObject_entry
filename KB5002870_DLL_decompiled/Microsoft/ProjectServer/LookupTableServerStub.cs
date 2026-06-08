using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(LookupTable), TargetTypeId = "{1cd4d39f-f5e6-45ef-af45-434e8d94473a}")]
internal class LookupTableServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[6] { "AppAlternateId", "FieldType", "Id", "Masks", "Name", "SortOrder" };

	private static string[] s_refProperties = new string[1] { "Entries" };

	private static Guid s_targetTypeId = new Guid("{1cd4d39f-f5e6-45ef-af45-434e8d94473a}");

	protected override Type TargetType => typeof(LookupTable);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.LookupTable";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void AddMask_MethodProxy(LookupTable target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		LookupMask mask = DataConverter.GetObject<LookupMask>(argument, proxyContext);
		target.AddMask(mask);
	}

	private static void UpdateMask_MethodProxy(LookupTable target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		LookupMask mask = DataConverter.GetObject<LookupMask>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		int level = DataConverter.ToInt32(argument, proxyContext);
		target.UpdateMask(mask, level);
	}

	private static void Update_MethodProxy(LookupTable target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(LookupTable target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupTable target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddMask":
			isVoid = true;
			CheckBlockedMethod("AddMask", proxyContext);
			AddMask_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateMask":
			isVoid = true;
			CheckBlockedMethod("UpdateMask", proxyContext);
			UpdateMask_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is LookupTable lookupTable))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AppAlternateId":
			CheckBlockedGetProperty("AppAlternateId", proxyContext);
			return lookupTable.AppAlternateId;
		case "Entries":
			CheckBlockedGetProperty("Entries", proxyContext);
			return lookupTable.Entries;
		case "FieldType":
			CheckBlockedGetProperty("FieldType", proxyContext);
			return lookupTable.FieldType;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return lookupTable.Id;
		case "Masks":
			CheckBlockedGetProperty("Masks", proxyContext);
			return lookupTable.Masks;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return lookupTable.Name;
		case "SortOrder":
			CheckBlockedGetProperty("SortOrder", proxyContext);
			return lookupTable.SortOrder;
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
		if (!(target is LookupTable lookupTable))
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
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			lookupTable.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "SortOrder":
			CheckBlockedSetProperty("SortOrder", proxyContext);
			lookupTable.SortOrder = DataConverter.ToEnum<LookupTables.SortOrder>(node, proxyContext);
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
		bool flag = false;
		if (!(target is LookupTable lookupTable))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AppAlternateId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppAlternateId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, lookupTable.AppAlternateId, proxyContext);
			break;
		case "Entries":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Entries", proxyContext);
			flag = true;
			WriteQueryResult(writer, lookupTable.Entries, field.ObjectQuery, proxyContext);
			break;
		case "FieldType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FieldType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, lookupTable.FieldType, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, lookupTable.Id, proxyContext);
			break;
		case "Masks":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Masks", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, lookupTable.Masks, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, lookupTable.Name, proxyContext);
			break;
		case "SortOrder":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SortOrder", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, lookupTable.SortOrder, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is LookupTable lookupTable)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AppAlternateId", proxyContext);
			writer.WriteName("AppAlternateId");
			proxyContext.BeginPerformanceMarker("AppAlternateId");
			DataConverter.WriteGuid(writer, lookupTable.AppAlternateId, proxyContext);
			proxyContext.EndPerformanceMarker("AppAlternateId");
			CheckBlockedGetProperty("FieldType", proxyContext);
			writer.WriteName("FieldType");
			proxyContext.BeginPerformanceMarker("FieldType");
			DataConverter.WriteEnum(writer, lookupTable.FieldType, proxyContext);
			proxyContext.EndPerformanceMarker("FieldType");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, lookupTable.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Masks", proxyContext);
			writer.WriteName("Masks");
			proxyContext.BeginPerformanceMarker("Masks");
			DataConverter.WriteAsJsonArray(writer, lookupTable.Masks, proxyContext);
			proxyContext.EndPerformanceMarker("Masks");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, lookupTable.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("SortOrder", proxyContext);
			writer.WriteName("SortOrder");
			proxyContext.BeginPerformanceMarker("SortOrder");
			DataConverter.WriteEnum(writer, lookupTable.SortOrder, proxyContext);
			proxyContext.EndPerformanceMarker("SortOrder");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is LookupTable lookupTable))
		{
			return null;
		}
		return "ff46bef0-8c2d-41ad-93ac-05719bdc8a2c:" + lookupTable.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is LookupTable lookupTable))
		{
			return null;
		}
		return lookupTable.UrlPath;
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

	private static void AddMask_MethodProxy(LookupTable target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		LookupMask mask = argument.ConvertTo<LookupMask>();
		target.AddMask(mask);
	}

	private static void UpdateMask_MethodProxy(LookupTable target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		LookupMask mask = argument.ConvertTo<LookupMask>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		int level = argument.ConvertTo<int>();
		target.UpdateMask(mask, level);
	}

	private static void Update_MethodProxy(LookupTable target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(LookupTable target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupTable target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddMask":
			isVoid = true;
			CheckBlockedMethod("AddMask", proxyContext);
			AddMask_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "UpdateMask":
			isVoid = true;
			CheckBlockedMethod("UpdateMask", proxyContext);
			UpdateMask_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is LookupTable lookupTable))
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
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			lookupTable.Name = node.ConvertTo<string>();
			break;
		case "SortOrder":
			CheckBlockedSetProperty("SortOrder", proxyContext);
			lookupTable.SortOrder = node.ConvertTo<LookupTables.SortOrder>();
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
		MethodInformation item = new MethodInformation
		{
			Name = "AddMask",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddMask",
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
			Name = "mask",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LookupMask),
			ParameterODataType = ODataType.ComplexType,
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
			OriginalName = "DeleteObject",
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
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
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
			Name = "UpdateMask",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateMask",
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
			Name = "mask",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(LookupMask),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "level",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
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
			Name = "AppAlternateId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "AppAlternateId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Entries",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupEntryCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Entries",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Microsoft.Office.Project.Server.Library.CustomField.Type),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Microsoft.Office.Project.Server.Library.CustomField.Type)0,
			OriginalName = "FieldType",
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
			Name = "Masks",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReadOnlyCollection<LookupMask>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Masks",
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
			Name = "SortOrder",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupTables.SortOrder),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = LookupTables.SortOrder.UserDefined,
			OriginalName = "SortOrder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
