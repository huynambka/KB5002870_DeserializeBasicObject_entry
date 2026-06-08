using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(LookupNumber), TargetTypeId = "{3d9ab7cd-e571-4c22-abc6-78aa17fb4816}")]
internal class LookupNumberServerStub : LookupEntryServerStub
{
	private static string[] s_valueProperties = new string[1] { "Value" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{3d9ab7cd-e571-4c22-abc6-78aa17fb4816}");

	protected override Type TargetType => typeof(LookupNumber);

	protected override Type TargetBaseType => typeof(LookupEntry);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.LookupNumber";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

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
		if (!(target is LookupNumber lookupNumber))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Value")
		{
			CheckBlockedGetProperty("Value", proxyContext);
			return lookupNumber.Value;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is LookupNumber lookupNumber))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Value")
		{
			CheckBlockedSetProperty("Value", proxyContext);
			lookupNumber.Value = DataConverter.ToDecimal(node, proxyContext);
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
		if (!(target is LookupNumber lookupNumber))
		{
			throw new ArgumentNullException("target");
		}
		string name;
		if ((name = field.Name) != null && name == "Value")
		{
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Value", proxyContext);
			flag = true;
			DataConverter.WriteDecimal(writer, lookupNumber.Value, proxyContext);
		}
		else
		{
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is LookupNumber lookupNumber)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Value", proxyContext);
			writer.WriteName("Value");
			proxyContext.BeginPerformanceMarker("Value");
			DataConverter.WriteDecimal(writer, lookupNumber.Value, proxyContext);
			proxyContext.EndPerformanceMarker("Value");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is LookupNumber lookupNumber))
		{
			return null;
		}
		return "17a4f5c5-e35e-4ff8-b05c-d74f2e12ed8b:" + lookupNumber.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is LookupNumber lookupNumber))
		{
			return null;
		}
		return lookupNumber.UrlPath;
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
		if (!(target is LookupNumber lookupNumber))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "Value")
		{
			CheckBlockedSetProperty("Value", proxyContext);
			lookupNumber.Value = node.ConvertTo<decimal>();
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
			Name = "Value",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(decimal),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0m,
			OriginalName = "Value",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
