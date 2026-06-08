using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ServerStub(typeof(SPCorporateCatalogAppMetadata), TargetTypeId = "{ef80960b-b867-4a71-b55e-fb0179608e09}")]
internal class SPCorporateCatalogAppMetadataServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[8] { "AppCatalogVersion", "CanUpgrade", "CurrentVersionDeployed", "Deployed", "ID", "InstalledVersion", "IsClientSideSolution", "Title" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{ef80960b-b867-4a71-b55e-fb0179608e09}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPCorporateCatalogAppMetadata);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Marketplace.CorporateCuratedGallery.CorporateCatalogAppMetadata";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static void Deploy_MethodProxy(SPCorporateCatalogAppMetadata target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		target.Deploy(flag);
	}

	private static void Retract_MethodProxy(SPCorporateCatalogAppMetadata target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Retract();
	}

	private static void Install_MethodProxy(SPCorporateCatalogAppMetadata target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Install();
	}

	private static void Uninstall_MethodProxy(SPCorporateCatalogAppMetadata target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Uninstall();
	}

	private static void Upgrade_MethodProxy(SPCorporateCatalogAppMetadata target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Upgrade();
	}

	private static void Remove_MethodProxy(SPCorporateCatalogAppMetadata target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Remove();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCorporateCatalogAppMetadata val = (SPCorporateCatalogAppMetadata)((target is SPCorporateCatalogAppMetadata) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Deploy":
			isVoid = true;
			CheckBlockedMethod("Deploy", proxyContext);
			Deploy_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Retract":
			isVoid = true;
			CheckBlockedMethod("Retract", proxyContext);
			Retract_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Install":
			isVoid = true;
			CheckBlockedMethod("Install", proxyContext);
			Install_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Uninstall":
			isVoid = true;
			CheckBlockedMethod("Uninstall", proxyContext);
			Uninstall_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Upgrade":
			isVoid = true;
			CheckBlockedMethod("Upgrade", proxyContext);
			Upgrade_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Remove":
			isVoid = true;
			CheckBlockedMethod("Remove", proxyContext);
			Remove_MethodProxy(val, xmlargs, proxyContext);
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
		SPCorporateCatalogAppMetadata val = (SPCorporateCatalogAppMetadata)((target is SPCorporateCatalogAppMetadata) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AppCatalogVersion":
			CheckBlockedGetProperty("AppCatalogVersion", proxyContext);
			return val.AppCatalogVersion;
		case "CanUpgrade":
			CheckBlockedGetProperty("CanUpgrade", proxyContext);
			return val.CanUpgrade;
		case "CurrentVersionDeployed":
			CheckBlockedGetProperty("CurrentVersionDeployed", proxyContext);
			return val.CurrentVersionDeployed_Client;
		case "Deployed":
			CheckBlockedGetProperty("Deployed", proxyContext);
			return val.Deployed_Client;
		case "ID":
			CheckBlockedGetProperty("ID", proxyContext);
			return val.ID_Client;
		case "InstalledVersion":
			CheckBlockedGetProperty("InstalledVersion", proxyContext);
			return val.InstalledVersion;
		case "IsClientSideSolution":
			CheckBlockedGetProperty("IsClientSideSolution", proxyContext);
			return val.IsClientSideSolution_Client;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title_Client;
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
		SPCorporateCatalogAppMetadata val = (SPCorporateCatalogAppMetadata)((target is SPCorporateCatalogAppMetadata) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AppCatalogVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppCatalogVersion", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AppCatalogVersion, proxyContext);
			break;
		case "CanUpgrade":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanUpgrade", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanUpgrade, proxyContext);
			break;
		case "CurrentVersionDeployed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrentVersionDeployed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CurrentVersionDeployed_Client, proxyContext);
			break;
		case "Deployed":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Deployed", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Deployed_Client, proxyContext);
			break;
		case "ID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ID", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ID_Client, proxyContext);
			break;
		case "InstalledVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InstalledVersion", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.InstalledVersion, proxyContext);
			break;
		case "IsClientSideSolution":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsClientSideSolution", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsClientSideSolution_Client, proxyContext);
			break;
		case "Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Title_Client, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPCorporateCatalogAppMetadata val = (SPCorporateCatalogAppMetadata)((target is SPCorporateCatalogAppMetadata) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AppCatalogVersion", proxyContext);
			writer.WriteName("AppCatalogVersion");
			proxyContext.BeginPerformanceMarker("AppCatalogVersion");
			DataConverter.WriteString(writer, val.AppCatalogVersion, proxyContext);
			proxyContext.EndPerformanceMarker("AppCatalogVersion");
			CheckBlockedGetProperty("CanUpgrade", proxyContext);
			writer.WriteName("CanUpgrade");
			proxyContext.BeginPerformanceMarker("CanUpgrade");
			DataConverter.WriteBoolean(writer, val.CanUpgrade, proxyContext);
			proxyContext.EndPerformanceMarker("CanUpgrade");
			CheckBlockedGetProperty("CurrentVersionDeployed", proxyContext);
			writer.WriteName("CurrentVersionDeployed");
			proxyContext.BeginPerformanceMarker("CurrentVersionDeployed");
			DataConverter.WriteBoolean(writer, val.CurrentVersionDeployed_Client, proxyContext);
			proxyContext.EndPerformanceMarker("CurrentVersionDeployed");
			CheckBlockedGetProperty("Deployed", proxyContext);
			writer.WriteName("Deployed");
			proxyContext.BeginPerformanceMarker("Deployed");
			DataConverter.WriteBoolean(writer, val.Deployed_Client, proxyContext);
			proxyContext.EndPerformanceMarker("Deployed");
			CheckBlockedGetProperty("ID", proxyContext);
			writer.WriteName("ID");
			proxyContext.BeginPerformanceMarker("ID");
			DataConverter.WriteString(writer, val.ID_Client, proxyContext);
			proxyContext.EndPerformanceMarker("ID");
			CheckBlockedGetProperty("InstalledVersion", proxyContext);
			writer.WriteName("InstalledVersion");
			proxyContext.BeginPerformanceMarker("InstalledVersion");
			DataConverter.WriteString(writer, val.InstalledVersion, proxyContext);
			proxyContext.EndPerformanceMarker("InstalledVersion");
			CheckBlockedGetProperty("IsClientSideSolution", proxyContext);
			writer.WriteName("IsClientSideSolution");
			proxyContext.BeginPerformanceMarker("IsClientSideSolution");
			DataConverter.WriteBoolean(writer, val.IsClientSideSolution_Client, proxyContext);
			proxyContext.EndPerformanceMarker("IsClientSideSolution");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title_Client, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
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

	private static void Deploy_MethodProxy(SPCorporateCatalogAppMetadata target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		target.Deploy(flag);
	}

	private static void Retract_MethodProxy(SPCorporateCatalogAppMetadata target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Retract();
	}

	private static void Install_MethodProxy(SPCorporateCatalogAppMetadata target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Install();
	}

	private static void Uninstall_MethodProxy(SPCorporateCatalogAppMetadata target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Uninstall();
	}

	private static void Upgrade_MethodProxy(SPCorporateCatalogAppMetadata target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Upgrade();
	}

	private static void Remove_MethodProxy(SPCorporateCatalogAppMetadata target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Remove();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCorporateCatalogAppMetadata val = (SPCorporateCatalogAppMetadata)((target is SPCorporateCatalogAppMetadata) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Deploy":
			isVoid = true;
			CheckBlockedMethod("Deploy", proxyContext);
			Deploy_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Retract":
			isVoid = true;
			CheckBlockedMethod("Retract", proxyContext);
			Retract_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Install":
			isVoid = true;
			CheckBlockedMethod("Install", proxyContext);
			Install_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Uninstall":
			isVoid = true;
			CheckBlockedMethod("Uninstall", proxyContext);
			Uninstall_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Upgrade":
			isVoid = true;
			CheckBlockedMethod("Upgrade", proxyContext);
			Upgrade_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Remove":
			isVoid = true;
			CheckBlockedMethod("Remove", proxyContext);
			Remove_MethodProxy(val, xmlargs, proxyContext);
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
			Name = "Deploy",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Deploy",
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
			Name = "skipFeatureDeployment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Install",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Install",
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
			Name = "Remove",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Remove",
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
			Name = "Retract",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Retract",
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
			Name = "Uninstall",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Uninstall",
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
			Name = "Upgrade",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Upgrade",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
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
			Name = "AppCatalogVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AppCatalogVersion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanUpgrade",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanUpgrade",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrentVersionDeployed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CurrentVersionDeployed_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Deployed",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Deployed_Client",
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
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ID_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "InstalledVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InstalledVersion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsClientSideSolution",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsClientSideSolution_Client",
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
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
