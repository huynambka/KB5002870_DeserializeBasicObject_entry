using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(AddinSettings), TargetTypeId = "{7bc23bc0-cb63-4523-b967-a910c8b43668}")]
internal class AddinSettingsServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[9] { "Description", "Enabled", "HeadScript", "HtmlEndBody", "HtmlStartBody", "Id", "MetaTagPagePropertyMappings", "Namespace", "Title" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{7bc23bc0-cb63-4523-b967-a910c8b43668}");

	protected override Type TargetType => typeof(AddinSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.AddinSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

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
		AddinSettings val = (AddinSettings)((target is AddinSettings) ? target : null);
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
		case "Enabled":
			CheckBlockedGetProperty("Enabled", proxyContext);
			return val.Enabled;
		case "HeadScript":
			CheckBlockedGetProperty("HeadScript", proxyContext);
			return val.HeadScript;
		case "HtmlEndBody":
			CheckBlockedGetProperty("HtmlEndBody", proxyContext);
			return val.HtmlEndBody;
		case "HtmlStartBody":
			CheckBlockedGetProperty("HtmlStartBody", proxyContext);
			return val.HtmlStartBody;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "MetaTagPagePropertyMappings":
			CheckBlockedGetProperty("MetaTagPagePropertyMappings", proxyContext);
			return val.MetaTagPagePropertyMappings;
		case "Namespace":
			CheckBlockedGetProperty("Namespace", proxyContext);
			return val.Namespace;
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
		AddinSettings val = (AddinSettings)((target is AddinSettings) ? target : null);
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
		case "Enabled":
			CheckBlockedSetProperty("Enabled", proxyContext);
			val.Enabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "HeadScript":
			CheckBlockedSetProperty("HeadScript", proxyContext);
			val.HeadScript = DataConverter.ToString(node, proxyContext);
			break;
		case "HtmlEndBody":
			CheckBlockedSetProperty("HtmlEndBody", proxyContext);
			val.HtmlEndBody = DataConverter.ToString(node, proxyContext);
			break;
		case "HtmlStartBody":
			CheckBlockedSetProperty("HtmlStartBody", proxyContext);
			val.HtmlStartBody = DataConverter.ToString(node, proxyContext);
			break;
		case "MetaTagPagePropertyMappings":
			CheckBlockedSetProperty("MetaTagPagePropertyMappings", proxyContext);
			val.MetaTagPagePropertyMappings = DataConverter.ToDictionary<string>(node, proxyContext);
			break;
		case "Namespace":
			CheckBlockedSetProperty("Namespace", proxyContext);
			val.Namespace = DataConverter.ToString(node, proxyContext);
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

	private static AddinSettings AddinSettings_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return new AddinSettings(guid);
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return AddinSettings_ConProxy(xmlargs, proxyContext);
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
		AddinSettings val = (AddinSettings)((target is AddinSettings) ? target : null);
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
		case "Enabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Enabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Enabled, proxyContext);
			break;
		case "HeadScript":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HeadScript", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.HeadScript, proxyContext);
			break;
		case "HtmlEndBody":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HtmlEndBody", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.HtmlEndBody, proxyContext);
			break;
		case "HtmlStartBody":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HtmlStartBody", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.HtmlStartBody, proxyContext);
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
		case "MetaTagPagePropertyMappings":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MetaTagPagePropertyMappings", proxyContext);
			flag = true;
			DataConverter.WriteDictionary(writer, (IDictionary<string, string>)val.MetaTagPagePropertyMappings, proxyContext);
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
		AddinSettings val = (AddinSettings)((target is AddinSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("Enabled", proxyContext);
			writer.WriteName("Enabled");
			proxyContext.BeginPerformanceMarker("Enabled");
			DataConverter.WriteBoolean(writer, val.Enabled, proxyContext);
			proxyContext.EndPerformanceMarker("Enabled");
			CheckBlockedGetProperty("HeadScript", proxyContext);
			writer.WriteName("HeadScript");
			proxyContext.BeginPerformanceMarker("HeadScript");
			DataConverter.WriteString(writer, val.HeadScript, proxyContext);
			proxyContext.EndPerformanceMarker("HeadScript");
			CheckBlockedGetProperty("HtmlEndBody", proxyContext);
			writer.WriteName("HtmlEndBody");
			proxyContext.BeginPerformanceMarker("HtmlEndBody");
			DataConverter.WriteString(writer, val.HtmlEndBody, proxyContext);
			proxyContext.EndPerformanceMarker("HtmlEndBody");
			CheckBlockedGetProperty("HtmlStartBody", proxyContext);
			writer.WriteName("HtmlStartBody");
			proxyContext.BeginPerformanceMarker("HtmlStartBody");
			DataConverter.WriteString(writer, val.HtmlStartBody, proxyContext);
			proxyContext.EndPerformanceMarker("HtmlStartBody");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("MetaTagPagePropertyMappings", proxyContext);
			writer.WriteName("MetaTagPagePropertyMappings");
			proxyContext.BeginPerformanceMarker("MetaTagPagePropertyMappings");
			DataConverter.WriteDictionary(writer, (IDictionary<string, string>)val.MetaTagPagePropertyMappings, proxyContext);
			proxyContext.EndPerformanceMarker("MetaTagPagePropertyMappings");
			CheckBlockedGetProperty("Namespace", proxyContext);
			writer.WriteName("Namespace");
			proxyContext.BeginPerformanceMarker("Namespace");
			DataConverter.WriteString(writer, val.Namespace, proxyContext);
			proxyContext.EndPerformanceMarker("Namespace");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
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

	private static AddinSettings AddinSettings_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return new AddinSettings(guid);
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return AddinSettings_ConProxy(xmlargs, proxyContext);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		AddinSettings val = (AddinSettings)((target is AddinSettings) ? target : null);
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
		case "Enabled":
			CheckBlockedSetProperty("Enabled", proxyContext);
			val.Enabled = node.ConvertTo<bool>();
			break;
		case "HeadScript":
			CheckBlockedSetProperty("HeadScript", proxyContext);
			val.HeadScript = node.ConvertTo<string>();
			break;
		case "HtmlEndBody":
			CheckBlockedSetProperty("HtmlEndBody", proxyContext);
			val.HtmlEndBody = node.ConvertTo<string>();
			break;
		case "HtmlStartBody":
			CheckBlockedSetProperty("HtmlStartBody", proxyContext);
			val.HtmlStartBody = node.ConvertTo<string>();
			break;
		case "MetaTagPagePropertyMappings":
			CheckBlockedSetProperty("MetaTagPagePropertyMappings", proxyContext);
			val.MetaTagPagePropertyMappings = node.ConvertTo<Dictionary<string, string>>();
			break;
		case "Namespace":
			CheckBlockedSetProperty("Namespace", proxyContext);
			val.Namespace = node.ConvertTo<string>();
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
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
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
			Name = "Enabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Enabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HeadScript",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HeadScript",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HtmlEndBody",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HtmlEndBody",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HtmlStartBody",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HtmlStartBody",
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
			Name = "MetaTagPagePropertyMappings",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Dictionary<string, string>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MetaTagPagePropertyMappings",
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
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Namespace",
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
	}
}
