using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(PageSizes), TargetTypeId = "{154360b4-899f-4237-b0ed-3e35f014c748}")]
internal class PageSizesServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[3] { "EngagementsTimephased", "EnterpriseResources", "Projects" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{154360b4-899f-4237-b0ed-3e35f014c748}");

	protected override Type TargetType => typeof(PageSizes);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.PageSizes";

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
		if (!(target is PageSizes pageSizes))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "EngagementsTimephased":
			CheckBlockedGetProperty("EngagementsTimephased", proxyContext);
			return pageSizes.EngagementsTimephased;
		case "EnterpriseResources":
			CheckBlockedGetProperty("EnterpriseResources", proxyContext);
			return pageSizes.EnterpriseResources;
		case "Projects":
			CheckBlockedGetProperty("Projects", proxyContext);
			return pageSizes.Projects;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	private static PageSizes PageSizes_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		PSContext server = DataConverter.GetObject<PSContext>(argument, proxyContext);
		return new PageSizes(server);
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return PageSizes_ConProxy(xmlargs, proxyContext);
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
		if (!(target is PageSizes pageSizes))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "EngagementsTimephased":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EngagementsTimephased", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, pageSizes.EngagementsTimephased, proxyContext);
			break;
		case "EnterpriseResources":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnterpriseResources", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, pageSizes.EnterpriseResources, proxyContext);
			break;
		case "Projects":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Projects", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, pageSizes.Projects, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is PageSizes pageSizes)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("EngagementsTimephased", proxyContext);
			writer.WriteName("EngagementsTimephased");
			proxyContext.BeginPerformanceMarker("EngagementsTimephased");
			DataConverter.WriteInt32(writer, pageSizes.EngagementsTimephased, proxyContext);
			proxyContext.EndPerformanceMarker("EngagementsTimephased");
			CheckBlockedGetProperty("EnterpriseResources", proxyContext);
			writer.WriteName("EnterpriseResources");
			proxyContext.BeginPerformanceMarker("EnterpriseResources");
			DataConverter.WriteInt32(writer, pageSizes.EnterpriseResources, proxyContext);
			proxyContext.EndPerformanceMarker("EnterpriseResources");
			CheckBlockedGetProperty("Projects", proxyContext);
			writer.WriteName("Projects");
			proxyContext.BeginPerformanceMarker("Projects");
			DataConverter.WriteInt32(writer, pageSizes.Projects, proxyContext);
			proxyContext.EndPerformanceMarker("Projects");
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

	private static PageSizes PageSizes_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		PSContext server = argument.ConvertTo<PSContext>();
		return new PageSizes(server);
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return PageSizes_ConProxy(xmlargs, proxyContext);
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
			ClientLibraryTargets = ClientLibraryTargets.All,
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
			Name = "server",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(PSContext),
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
			Name = "EngagementsTimephased",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "EngagementsTimephased",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnterpriseResources",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "EnterpriseResources",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Projects",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Projects",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
