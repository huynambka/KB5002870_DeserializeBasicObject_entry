using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.WebControls;

[ServerStub(typeof(ResourceManifestInformation), TargetTypeId = "{4faa3fed-379c-4f9f-b0c7-fe0451ddab7e}")]
internal class ResourceManifestInformationServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "RequireJsScriptBlock", "ScenarioMapping" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{4faa3fed-379c-4f9f-b0c7-fe0451ddab7e}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(ResourceManifestInformation);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.WebControls.ResourceManifestInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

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
		ResourceManifestInformation val = (ResourceManifestInformation)((target is ResourceManifestInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "RequireJsScriptBlock":
			CheckBlockedGetProperty("RequireJsScriptBlock", proxyContext);
			return val.RequireJsScriptBlock;
		case "ScenarioMapping":
			CheckBlockedGetProperty("ScenarioMapping", proxyContext);
			return val.ScenarioMapping;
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
		ResourceManifestInformation val = (ResourceManifestInformation)((target is ResourceManifestInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "RequireJsScriptBlock":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequireJsScriptBlock", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.RequireJsScriptBlock, proxyContext);
			break;
		case "ScenarioMapping":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ScenarioMapping", proxyContext);
			flag = true;
			DataConverter.WriteDictionary(writer, val.ScenarioMapping, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		ResourceManifestInformation val = (ResourceManifestInformation)((target is ResourceManifestInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("RequireJsScriptBlock", proxyContext);
			writer.WriteName("RequireJsScriptBlock");
			proxyContext.BeginPerformanceMarker("RequireJsScriptBlock");
			DataConverter.WriteString(writer, val.RequireJsScriptBlock, proxyContext);
			proxyContext.EndPerformanceMarker("RequireJsScriptBlock");
			CheckBlockedGetProperty("ScenarioMapping", proxyContext);
			writer.WriteName("ScenarioMapping");
			proxyContext.BeginPerformanceMarker("ScenarioMapping");
			DataConverter.WriteDictionary(writer, val.ScenarioMapping, proxyContext);
			proxyContext.EndPerformanceMarker("ScenarioMapping");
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
			Name = "RequireJsScriptBlock",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RequireJsScriptBlock",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ScenarioMapping",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IDictionary<string, string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ScenarioMapping",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
