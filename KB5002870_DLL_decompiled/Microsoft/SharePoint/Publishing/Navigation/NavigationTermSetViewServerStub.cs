using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ServerStub(typeof(NavigationTermSetView), TargetTypeId = "{097234e9-47da-431f-bd12-173c296b187b}")]
internal class NavigationTermSetViewServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[8] { "ExcludeDeprecatedTerms", "ExcludeTermsByPermissions", "ExcludeTermsByProvider", "ServerRelativeSiteUrl", "ServerRelativeWebUrl", "SiteMapProviderName", "WebId", "WebTitle" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{097234e9-47da-431f-bd12-173c296b187b}");

	protected override Type TargetType => typeof(NavigationTermSetView);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.Navigation.NavigationTermSetView";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static NavigationTermSetView GetCopy_MethodProxy(NavigationTermSetView target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetCopy();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSetView val = (NavigationTermSetView)((target is NavigationTermSetView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetCopy")
		{
			isVoid = false;
			CheckBlockedMethod("GetCopy", proxyContext);
			return GetCopy_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
		NavigationTermSetView val = (NavigationTermSetView)((target is NavigationTermSetView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ExcludeDeprecatedTerms":
			CheckBlockedGetProperty("ExcludeDeprecatedTerms", proxyContext);
			return val.ExcludeDeprecatedTerms;
		case "ExcludeTermsByPermissions":
			CheckBlockedGetProperty("ExcludeTermsByPermissions", proxyContext);
			return val.ExcludeTermsByPermissions;
		case "ExcludeTermsByProvider":
			CheckBlockedGetProperty("ExcludeTermsByProvider", proxyContext);
			return val.ExcludeTermsByProvider;
		case "ServerRelativeSiteUrl":
			CheckBlockedGetProperty("ServerRelativeSiteUrl", proxyContext);
			return val.ServerRelativeSiteUrl;
		case "ServerRelativeWebUrl":
			CheckBlockedGetProperty("ServerRelativeWebUrl", proxyContext);
			return val.ServerRelativeWebUrl;
		case "SiteMapProviderName":
			CheckBlockedGetProperty("SiteMapProviderName", proxyContext);
			return val.SiteMapProviderName;
		case "WebId":
			CheckBlockedGetProperty("WebId", proxyContext);
			return val.WebId;
		case "WebTitle":
			CheckBlockedGetProperty("WebTitle", proxyContext);
			return val.WebTitle;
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
		NavigationTermSetView val = (NavigationTermSetView)((target is NavigationTermSetView) ? target : null);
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
		case "ExcludeDeprecatedTerms":
			CheckBlockedSetProperty("ExcludeDeprecatedTerms", proxyContext);
			val.ExcludeDeprecatedTerms = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ExcludeTermsByPermissions":
			CheckBlockedSetProperty("ExcludeTermsByPermissions", proxyContext);
			val.ExcludeTermsByPermissions = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ExcludeTermsByProvider":
			CheckBlockedSetProperty("ExcludeTermsByProvider", proxyContext);
			val.ExcludeTermsByProvider = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "SiteMapProviderName":
			CheckBlockedSetProperty("SiteMapProviderName", proxyContext);
			val.SiteMapProviderName = DataConverter.ToString(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	private static NavigationTermSetView NavigationTermSetView_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		return new NavigationTermSetView(val, text);
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return NavigationTermSetView_ConProxy(xmlargs, proxyContext);
	}

	private static NavigationTermSetView CreateEmptyInstance_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return NavigationTermSetView.CreateEmptyInstanceCsom();
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "CreateEmptyInstance")
		{
			isVoid = false;
			CheckBlockedMethod("CreateEmptyInstance", proxyContext);
			return CreateEmptyInstance_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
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
		NavigationTermSetView val = (NavigationTermSetView)((target is NavigationTermSetView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ExcludeDeprecatedTerms":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExcludeDeprecatedTerms", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ExcludeDeprecatedTerms, proxyContext);
			break;
		case "ExcludeTermsByPermissions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExcludeTermsByPermissions", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ExcludeTermsByPermissions, proxyContext);
			break;
		case "ExcludeTermsByProvider":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExcludeTermsByProvider", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ExcludeTermsByProvider, proxyContext);
			break;
		case "ServerRelativeSiteUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRelativeSiteUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServerRelativeSiteUrl, proxyContext);
			break;
		case "ServerRelativeWebUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRelativeWebUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServerRelativeWebUrl, proxyContext);
			break;
		case "SiteMapProviderName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteMapProviderName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SiteMapProviderName, proxyContext);
			break;
		case "WebId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			break;
		case "WebTitle":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebTitle", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.WebTitle, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		NavigationTermSetView val = (NavigationTermSetView)((target is NavigationTermSetView) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ExcludeDeprecatedTerms", proxyContext);
			writer.WriteName("ExcludeDeprecatedTerms");
			proxyContext.BeginPerformanceMarker("ExcludeDeprecatedTerms");
			DataConverter.WriteBoolean(writer, val.ExcludeDeprecatedTerms, proxyContext);
			proxyContext.EndPerformanceMarker("ExcludeDeprecatedTerms");
			CheckBlockedGetProperty("ExcludeTermsByPermissions", proxyContext);
			writer.WriteName("ExcludeTermsByPermissions");
			proxyContext.BeginPerformanceMarker("ExcludeTermsByPermissions");
			DataConverter.WriteBoolean(writer, val.ExcludeTermsByPermissions, proxyContext);
			proxyContext.EndPerformanceMarker("ExcludeTermsByPermissions");
			CheckBlockedGetProperty("ExcludeTermsByProvider", proxyContext);
			writer.WriteName("ExcludeTermsByProvider");
			proxyContext.BeginPerformanceMarker("ExcludeTermsByProvider");
			DataConverter.WriteBoolean(writer, val.ExcludeTermsByProvider, proxyContext);
			proxyContext.EndPerformanceMarker("ExcludeTermsByProvider");
			CheckBlockedGetProperty("ServerRelativeSiteUrl", proxyContext);
			writer.WriteName("ServerRelativeSiteUrl");
			proxyContext.BeginPerformanceMarker("ServerRelativeSiteUrl");
			DataConverter.WriteString(writer, val.ServerRelativeSiteUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativeSiteUrl");
			CheckBlockedGetProperty("ServerRelativeWebUrl", proxyContext);
			writer.WriteName("ServerRelativeWebUrl");
			proxyContext.BeginPerformanceMarker("ServerRelativeWebUrl");
			DataConverter.WriteString(writer, val.ServerRelativeWebUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativeWebUrl");
			CheckBlockedGetProperty("SiteMapProviderName", proxyContext);
			writer.WriteName("SiteMapProviderName");
			proxyContext.BeginPerformanceMarker("SiteMapProviderName");
			DataConverter.WriteString(writer, val.SiteMapProviderName, proxyContext);
			proxyContext.EndPerformanceMarker("SiteMapProviderName");
			CheckBlockedGetProperty("WebId", proxyContext);
			writer.WriteName("WebId");
			proxyContext.BeginPerformanceMarker("WebId");
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			proxyContext.EndPerformanceMarker("WebId");
			CheckBlockedGetProperty("WebTitle", proxyContext);
			writer.WriteName("WebTitle");
			proxyContext.BeginPerformanceMarker("WebTitle");
			DataConverter.WriteString(writer, val.WebTitle, proxyContext);
			proxyContext.EndPerformanceMarker("WebTitle");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		NavigationTermSetView val = (NavigationTermSetView)((target is NavigationTermSetView) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "c9a9c738-3bb7-475b-83f4-7edbc963099e:" + val.CanonicalId;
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

	private static NavigationTermSetView GetCopy_MethodProxy(NavigationTermSetView target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetCopy();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSetView val = (NavigationTermSetView)((target is NavigationTermSetView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetCopy")
		{
			isVoid = false;
			CheckBlockedMethod("GetCopy", proxyContext);
			return GetCopy_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	private static NavigationTermSetView NavigationTermSetView_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		return new NavigationTermSetView(val, text);
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return NavigationTermSetView_ConProxy(xmlargs, proxyContext);
	}

	private static NavigationTermSetView CreateEmptyInstance_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return NavigationTermSetView.CreateEmptyInstanceCsom();
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "CreateEmptyInstance")
		{
			isVoid = false;
			CheckBlockedMethod("CreateEmptyInstance", proxyContext);
			return CreateEmptyInstance_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSetView val = (NavigationTermSetView)((target is NavigationTermSetView) ? target : null);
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
		case "ExcludeDeprecatedTerms":
			CheckBlockedSetProperty("ExcludeDeprecatedTerms", proxyContext);
			val.ExcludeDeprecatedTerms = node.ConvertTo<bool>();
			break;
		case "ExcludeTermsByPermissions":
			CheckBlockedSetProperty("ExcludeTermsByPermissions", proxyContext);
			val.ExcludeTermsByPermissions = node.ConvertTo<bool>();
			break;
		case "ExcludeTermsByProvider":
			CheckBlockedSetProperty("ExcludeTermsByProvider", proxyContext);
			val.ExcludeTermsByProvider = node.ConvertTo<bool>();
			break;
		case "SiteMapProviderName":
			CheckBlockedSetProperty("SiteMapProviderName", proxyContext);
			val.SiteMapProviderName = node.ConvertTo<string>();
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
			Name = ".ctor",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = ".ctor",
			WildcardPath = false,
			ReturnType = null,
			ReturnODataType = ODataType.Invalid,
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
			Name = "siteMapProviderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "CreateEmptyInstance",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "CreateEmptyInstanceCsom",
			WildcardPath = false,
			ReturnType = typeof(NavigationTermSetView),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetCopy",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetCopy",
			WildcardPath = false,
			ReturnType = typeof(NavigationTermSetView),
			ReturnODataType = ODataType.Entity,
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
			Name = "ExcludeDeprecatedTerms",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExcludeDeprecatedTerms",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExcludeTermsByPermissions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExcludeTermsByPermissions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExcludeTermsByProvider",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExcludeTermsByProvider",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRelativeSiteUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRelativeSiteUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRelativeWebUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRelativeWebUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteMapProviderName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteMapProviderName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebTitle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
