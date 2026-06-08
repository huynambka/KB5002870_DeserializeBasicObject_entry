using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPHubSite), TargetTypeId = "{2126d1ce-6a09-463b-80d3-532fc70bc0fe}")]
internal class SPHubSiteServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[9] { "Description", "ID", "LogoUrl", "SiteDesignId", "SiteId", "SiteUrl", "Targets", "TenantInstanceId", "Title" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{2126d1ce-6a09-463b-80d3-532fc70bc0fe}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPHubSite);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.HubSite";

	protected override string PatchUpdateMethodName => "UpdateWithFieldValues";

	protected override string DeleteMethodName => "Delete";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static void Delete_MethodProxy(SPHubSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void Update_MethodProxy(SPHubSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void UpdateWithFieldValues_MethodProxy(SPHubSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.UpdateWithFieldValues();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPHubSite val = (SPHubSite)((target is SPHubSite) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Delete":
			isVoid = true;
			CheckBlockedMethod("Delete", proxyContext);
			Delete_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UpdateWithFieldValues":
			isVoid = true;
			CheckBlockedMethod("UpdateWithFieldValues", proxyContext);
			UpdateWithFieldValues_MethodProxy(val, xmlargs, proxyContext);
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
		SPHubSite val = (SPHubSite)((target is SPHubSite) ? target : null);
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
		case "ID":
			CheckBlockedGetProperty("ID", proxyContext);
			return val.ID;
		case "LogoUrl":
			CheckBlockedGetProperty("LogoUrl", proxyContext);
			return val.LogoUrl;
		case "SiteDesignId":
			CheckBlockedGetProperty("SiteDesignId", proxyContext);
			return val.SiteDesignId;
		case "SiteId":
			CheckBlockedGetProperty("SiteId", proxyContext);
			return val.SiteId;
		case "SiteUrl":
			CheckBlockedGetProperty("SiteUrl", proxyContext);
			return val.SiteUrl;
		case "Targets":
			CheckBlockedGetProperty("Targets", proxyContext);
			return val.Targets;
		case "TenantInstanceId":
			CheckBlockedGetProperty("TenantInstanceId", proxyContext);
			return val.TenantInstanceId;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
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
		SPHubSite val = (SPHubSite)((target is SPHubSite) ? target : null);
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
		case "ID":
			CheckBlockedSetProperty("ID", proxyContext);
			val.ID = DataConverter.ToGuid(node, proxyContext);
			break;
		case "LogoUrl":
			CheckBlockedSetProperty("LogoUrl", proxyContext);
			val.LogoUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "SiteDesignId":
			CheckBlockedSetProperty("SiteDesignId", proxyContext);
			val.SiteDesignId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "SiteId":
			CheckBlockedSetProperty("SiteId", proxyContext);
			val.SiteId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "SiteUrl":
			CheckBlockedSetProperty("SiteUrl", proxyContext);
			val.SiteUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "Targets":
			CheckBlockedSetProperty("Targets", proxyContext);
			val.Targets = DataConverter.ToString(node, proxyContext);
			break;
		case "TenantInstanceId":
			CheckBlockedSetProperty("TenantInstanceId", proxyContext);
			val.TenantInstanceId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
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
		SPHubSite val = (SPHubSite)((target is SPHubSite) ? target : null);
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
		case "ID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ID", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			break;
		case "LogoUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LogoUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LogoUrl, proxyContext);
			break;
		case "SiteDesignId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteDesignId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.SiteDesignId, proxyContext);
			break;
		case "SiteId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.SiteId, proxyContext);
			break;
		case "SiteUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SiteUrl, proxyContext);
			break;
		case "Targets":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Targets", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Targets, proxyContext);
			break;
		case "TenantInstanceId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TenantInstanceId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.TenantInstanceId, proxyContext);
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
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPHubSite val = (SPHubSite)((target is SPHubSite) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("ID", proxyContext);
			writer.WriteName("ID");
			proxyContext.BeginPerformanceMarker("ID");
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("ID");
			CheckBlockedGetProperty("LogoUrl", proxyContext);
			writer.WriteName("LogoUrl");
			proxyContext.BeginPerformanceMarker("LogoUrl");
			DataConverter.WriteString(writer, val.LogoUrl, proxyContext);
			proxyContext.EndPerformanceMarker("LogoUrl");
			CheckBlockedGetProperty("SiteDesignId", proxyContext);
			writer.WriteName("SiteDesignId");
			proxyContext.BeginPerformanceMarker("SiteDesignId");
			DataConverter.WriteGuid(writer, val.SiteDesignId, proxyContext);
			proxyContext.EndPerformanceMarker("SiteDesignId");
			CheckBlockedGetProperty("SiteId", proxyContext);
			writer.WriteName("SiteId");
			proxyContext.BeginPerformanceMarker("SiteId");
			DataConverter.WriteGuid(writer, val.SiteId, proxyContext);
			proxyContext.EndPerformanceMarker("SiteId");
			CheckBlockedGetProperty("SiteUrl", proxyContext);
			writer.WriteName("SiteUrl");
			proxyContext.BeginPerformanceMarker("SiteUrl");
			DataConverter.WriteString(writer, val.SiteUrl, proxyContext);
			proxyContext.EndPerformanceMarker("SiteUrl");
			CheckBlockedGetProperty("Targets", proxyContext);
			writer.WriteName("Targets");
			proxyContext.BeginPerformanceMarker("Targets");
			DataConverter.WriteString(writer, val.Targets, proxyContext);
			proxyContext.EndPerformanceMarker("Targets");
			CheckBlockedGetProperty("TenantInstanceId", proxyContext);
			writer.WriteName("TenantInstanceId");
			proxyContext.BeginPerformanceMarker("TenantInstanceId");
			DataConverter.WriteGuid(writer, val.TenantInstanceId, proxyContext);
			proxyContext.EndPerformanceMarker("TenantInstanceId");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
		}
	}

	protected override string GetObjectVersion(object target)
	{
		SPHubSite val = (SPHubSite)((target is SPHubSite) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.Version;
	}

	protected override string GetObjectETag(object target)
	{
		SPHubSite val = (SPHubSite)((target is SPHubSite) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.Version;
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

	private static void Delete_MethodProxy(SPHubSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void Update_MethodProxy(SPHubSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void UpdateWithFieldValues_MethodProxy(SPHubSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.UpdateWithFieldValues();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPHubSite val = (SPHubSite)((target is SPHubSite) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Delete":
			isVoid = true;
			CheckBlockedMethod("Delete", proxyContext);
			Delete_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UpdateWithFieldValues":
			isVoid = true;
			CheckBlockedMethod("UpdateWithFieldValues", proxyContext);
			UpdateWithFieldValues_MethodProxy(val, xmlargs, proxyContext);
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
		SPHubSite val = (SPHubSite)((target is SPHubSite) ? target : null);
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
		case "ID":
			CheckBlockedSetProperty("ID", proxyContext);
			val.ID = node.ConvertTo<Guid>();
			break;
		case "LogoUrl":
			CheckBlockedSetProperty("LogoUrl", proxyContext);
			val.LogoUrl = node.ConvertTo<string>();
			break;
		case "SiteDesignId":
			CheckBlockedSetProperty("SiteDesignId", proxyContext);
			val.SiteDesignId = node.ConvertTo<Guid>();
			break;
		case "SiteId":
			CheckBlockedSetProperty("SiteId", proxyContext);
			val.SiteId = node.ConvertTo<Guid>();
			break;
		case "SiteUrl":
			CheckBlockedSetProperty("SiteUrl", proxyContext);
			val.SiteUrl = node.ConvertTo<string>();
			break;
		case "Targets":
			CheckBlockedSetProperty("Targets", proxyContext);
			val.Targets = node.ConvertTo<string>();
			break;
		case "TenantInstanceId":
			CheckBlockedSetProperty("TenantInstanceId", proxyContext);
			val.TenantInstanceId = node.ConvertTo<Guid>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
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
			Name = "Delete",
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
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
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
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LogoUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LogoUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteDesignId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SiteDesignId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SiteId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Targets",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Targets",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TenantInstanceId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TenantInstanceId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
