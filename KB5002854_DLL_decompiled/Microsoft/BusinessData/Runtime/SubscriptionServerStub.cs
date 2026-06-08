using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.BusinessData;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime;

[ServerStub(typeof(Subscription), TargetTypeId = "{69aa7dd9-23a0-4e20-9464-0749fc0e6406}")]
internal class SubscriptionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "Hash", "ID" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{69aa7dd9-23a0-4e20-9464-0749fc0e6406}");

	protected override Type TargetType => typeof(Subscription);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.Runtime.Subscription";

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
		Subscription val = (Subscription)((target is Subscription) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Hash":
			CheckBlockedGetProperty("Hash", proxyContext);
			return val.Hash;
		case "ID":
			CheckBlockedGetProperty("ID", proxyContext);
			return val.ID;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	private static Subscription Subscription_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		IDictionary<string, object> dictionary = DataConverter.ToDictionary<object>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		return new Subscription(dictionary, text);
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return Subscription_ConProxy(xmlargs, proxyContext);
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
		Subscription val = (Subscription)((target is Subscription) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Hash":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Hash", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Hash, proxyContext);
			break;
		case "ID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ID", proxyContext);
			flag = true;
			DataConverter.WriteDictionary(writer, val.ID, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		Subscription val = (Subscription)((target is Subscription) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Hash", proxyContext);
			writer.WriteName("Hash");
			proxyContext.BeginPerformanceMarker("Hash");
			DataConverter.WriteString(writer, val.Hash, proxyContext);
			proxyContext.EndPerformanceMarker("Hash");
			CheckBlockedGetProperty("ID", proxyContext);
			writer.WriteName("ID");
			proxyContext.BeginPerformanceMarker("ID");
			DataConverter.WriteDictionary(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("ID");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		Subscription val = (Subscription)((target is Subscription) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "4da630b6-36c5-4f55-8e01-5cd40e96104d:" + BCSObjectFactory.GetSubscriptionCanonicalId(val);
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

	private static Subscription Subscription_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		IDictionary<string, object> dictionary = argument.ConvertTo<IDictionary<string, object>>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		return new Subscription(dictionary, text);
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return Subscription_ConProxy(xmlargs, proxyContext);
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
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(IDictionary<string, object>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "hash",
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
			Name = "Hash",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Hash",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ID",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IDictionary<string, object>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
