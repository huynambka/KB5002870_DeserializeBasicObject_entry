using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ServerStub(typeof(WebNavigationSettings), TargetTypeId = "{00ac02aa-86e2-4d48-aa73-341ed7962374}")]
internal class WebNavigationSettingsServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[2] { "AddNewPagesToNavigation", "CreateFriendlyUrlsForNewPages" };

	private static string[] s_refProperties = new string[2] { "CurrentNavigation", "GlobalNavigation" };

	private static Guid s_targetTypeId = new Guid("{00ac02aa-86e2-4d48-aa73-341ed7962374}");

	protected override Type TargetType => typeof(WebNavigationSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.Navigation.WebNavigationSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static void Update_MethodProxy(WebNavigationSettings target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		TaxonomySession taxonomySession = DataConverter.GetObject<TaxonomySession>(argument, proxyContext);
		target.Update(taxonomySession);
	}

	private static void ResetToDefaults_MethodProxy(WebNavigationSettings target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.ResetToDefaults();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		WebNavigationSettings val = (WebNavigationSettings)((target is WebNavigationSettings) ? target : null);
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
		case "ResetToDefaults":
			isVoid = true;
			CheckBlockedMethod("ResetToDefaults", proxyContext);
			ResetToDefaults_MethodProxy(val, xmlargs, proxyContext);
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
		WebNavigationSettings val = (WebNavigationSettings)((target is WebNavigationSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AddNewPagesToNavigation":
			CheckBlockedGetProperty("AddNewPagesToNavigation", proxyContext);
			return val.AddNewPagesToNavigation;
		case "CreateFriendlyUrlsForNewPages":
			CheckBlockedGetProperty("CreateFriendlyUrlsForNewPages", proxyContext);
			return val.CreateFriendlyUrlsForNewPages;
		case "CurrentNavigation":
			CheckBlockedGetProperty("CurrentNavigation", proxyContext);
			return val.CurrentNavigation;
		case "GlobalNavigation":
			CheckBlockedGetProperty("GlobalNavigation", proxyContext);
			return val.GlobalNavigation;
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
		WebNavigationSettings val = (WebNavigationSettings)((target is WebNavigationSettings) ? target : null);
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
		case "AddNewPagesToNavigation":
			CheckBlockedSetProperty("AddNewPagesToNavigation", proxyContext);
			val.AddNewPagesToNavigation = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "CreateFriendlyUrlsForNewPages":
			CheckBlockedSetProperty("CreateFriendlyUrlsForNewPages", proxyContext);
			val.CreateFriendlyUrlsForNewPages = DataConverter.ToBoolean(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	private static WebNavigationSettings WebNavigationSettings_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		return new WebNavigationSettings(val);
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return WebNavigationSettings_ConProxy(xmlargs, proxyContext);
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
		WebNavigationSettings val = (WebNavigationSettings)((target is WebNavigationSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AddNewPagesToNavigation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AddNewPagesToNavigation", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AddNewPagesToNavigation, proxyContext);
			break;
		case "CreateFriendlyUrlsForNewPages":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CreateFriendlyUrlsForNewPages", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CreateFriendlyUrlsForNewPages, proxyContext);
			break;
		case "CurrentNavigation":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrentNavigation", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CurrentNavigation, field.ObjectQuery, proxyContext);
			break;
		case "GlobalNavigation":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GlobalNavigation", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.GlobalNavigation, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		WebNavigationSettings val = (WebNavigationSettings)((target is WebNavigationSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AddNewPagesToNavigation", proxyContext);
			writer.WriteName("AddNewPagesToNavigation");
			proxyContext.BeginPerformanceMarker("AddNewPagesToNavigation");
			DataConverter.WriteBoolean(writer, val.AddNewPagesToNavigation, proxyContext);
			proxyContext.EndPerformanceMarker("AddNewPagesToNavigation");
			CheckBlockedGetProperty("CreateFriendlyUrlsForNewPages", proxyContext);
			writer.WriteName("CreateFriendlyUrlsForNewPages");
			proxyContext.BeginPerformanceMarker("CreateFriendlyUrlsForNewPages");
			DataConverter.WriteBoolean(writer, val.CreateFriendlyUrlsForNewPages, proxyContext);
			proxyContext.EndPerformanceMarker("CreateFriendlyUrlsForNewPages");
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

	private static void Update_MethodProxy(WebNavigationSettings target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		TaxonomySession taxonomySession = argument.ConvertTo<TaxonomySession>();
		target.Update(taxonomySession);
	}

	private static void ResetToDefaults_MethodProxy(WebNavigationSettings target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.ResetToDefaults();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		WebNavigationSettings val = (WebNavigationSettings)((target is WebNavigationSettings) ? target : null);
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
		case "ResetToDefaults":
			isVoid = true;
			CheckBlockedMethod("ResetToDefaults", proxyContext);
			ResetToDefaults_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static WebNavigationSettings WebNavigationSettings_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		return new WebNavigationSettings(val);
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return WebNavigationSettings_ConProxy(xmlargs, proxyContext);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		WebNavigationSettings val = (WebNavigationSettings)((target is WebNavigationSettings) ? target : null);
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
		case "AddNewPagesToNavigation":
			CheckBlockedSetProperty("AddNewPagesToNavigation", proxyContext);
			val.AddNewPagesToNavigation = node.ConvertTo<bool>();
			break;
		case "CreateFriendlyUrlsForNewPages":
			CheckBlockedSetProperty("CreateFriendlyUrlsForNewPages", proxyContext);
			val.CreateFriendlyUrlsForNewPages = node.ConvertTo<bool>();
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
		yield return item;
		yield return new MethodInformation
		{
			Name = "ResetToDefaults",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "ResetToDefaults",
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
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "taxonomySession",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(TaxonomySession),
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
			Name = "AddNewPagesToNavigation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AddNewPagesToNavigation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CreateFriendlyUrlsForNewPages",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CreateFriendlyUrlsForNewPages",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrentNavigation",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StandardNavigationSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CurrentNavigation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GlobalNavigation",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StandardNavigationSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GlobalNavigation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
