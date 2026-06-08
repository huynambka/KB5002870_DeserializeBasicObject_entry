using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldCurrency), TargetTypeId = "{e03ca5f6-5f18-47f3-8ab4-74caba56ee1e}")]
internal class SPFieldCurrencyServerStub : SPFieldNumberServerStub
{
	private static string[] s_valueProperties = new string[1] { "CurrencyLocaleId" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{e03ca5f6-5f18-47f3-8ab4-74caba56ee1e}");

	protected override Type TargetType => typeof(SPFieldCurrency);

	protected override Type TargetBaseType => typeof(SPFieldNumber);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldCurrency";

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
		SPFieldCurrency val = (SPFieldCurrency)((target is SPFieldCurrency) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "CurrencyLocaleId")
		{
			CheckBlockedGetProperty("CurrencyLocaleId", proxyContext);
			return val.CurrencyLocaleId;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldCurrency val = (SPFieldCurrency)((target is SPFieldCurrency) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "CurrencyLocaleId")
		{
			CheckBlockedSetProperty("CurrencyLocaleId", proxyContext);
			val.CurrencyLocaleId = DataConverter.ToInt32(node, proxyContext);
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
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
		SPFieldCurrency val = (SPFieldCurrency)((target is SPFieldCurrency) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		string name;
		if ((name = field.Name) != null && name == "CurrencyLocaleId")
		{
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrencyLocaleId", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.CurrencyLocaleId, proxyContext);
		}
		else
		{
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFieldCurrency val = (SPFieldCurrency)((target is SPFieldCurrency) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CurrencyLocaleId", proxyContext);
			writer.WriteName("CurrencyLocaleId");
			proxyContext.BeginPerformanceMarker("CurrencyLocaleId");
			DataConverter.WriteInt32(writer, val.CurrencyLocaleId, proxyContext);
			proxyContext.EndPerformanceMarker("CurrencyLocaleId");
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

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldCurrency val = (SPFieldCurrency)((target is SPFieldCurrency) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "CurrencyLocaleId")
		{
			CheckBlockedSetProperty("CurrencyLocaleId", proxyContext);
			val.CurrencyLocaleId = node.ConvertTo<int>();
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
		}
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
			Name = "CurrencyLocaleId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "CurrencyLocaleId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
