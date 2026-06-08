using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(LookupDuration), TargetTypeId = "{33a4abd4-cea1-4c09-9347-3760045f124d}")]
internal class LookupDurationServerStub : LookupEntryServerStub
{
	private static string[] s_valueProperties = new string[3] { "Value", "ValueMilliseconds", "ValueTimeSpan" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{33a4abd4-cea1-4c09-9347-3760045f124d}");

	protected override Type TargetType => typeof(LookupDuration);

	protected override Type TargetBaseType => typeof(LookupEntry);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.LookupDuration";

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
		if (!(target is LookupDuration lookupDuration))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Value":
			CheckBlockedGetProperty("Value", proxyContext);
			return lookupDuration.Value;
		case "ValueMilliseconds":
			CheckBlockedGetProperty("ValueMilliseconds", proxyContext);
			return lookupDuration.ValueMilliseconds;
		case "ValueTimeSpan":
			CheckBlockedGetProperty("ValueTimeSpan", proxyContext);
			return lookupDuration.ValueTimeSpan;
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
		if (!(target is LookupDuration lookupDuration))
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
		case "Value":
			CheckBlockedSetProperty("Value", proxyContext);
			lookupDuration.Value = DataConverter.ToString(node, proxyContext);
			break;
		case "ValueMilliseconds":
			CheckBlockedSetProperty("ValueMilliseconds", proxyContext);
			lookupDuration.ValueMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "ValueTimeSpan":
			CheckBlockedSetProperty("ValueTimeSpan", proxyContext);
			lookupDuration.ValueTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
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
		if (!(target is LookupDuration lookupDuration))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Value":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Value", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, lookupDuration.Value, proxyContext);
			break;
		case "ValueMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ValueMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, lookupDuration.ValueMilliseconds, proxyContext);
			break;
		case "ValueTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ValueTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, lookupDuration.ValueTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is LookupDuration lookupDuration)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Value", proxyContext);
			writer.WriteName("Value");
			proxyContext.BeginPerformanceMarker("Value");
			DataConverter.WriteString(writer, lookupDuration.Value, proxyContext);
			proxyContext.EndPerformanceMarker("Value");
			CheckBlockedGetProperty("ValueMilliseconds", proxyContext);
			writer.WriteName("ValueMilliseconds");
			proxyContext.BeginPerformanceMarker("ValueMilliseconds");
			DataConverter.WriteInt32(writer, lookupDuration.ValueMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ValueMilliseconds");
			CheckBlockedGetProperty("ValueTimeSpan", proxyContext);
			writer.WriteName("ValueTimeSpan");
			proxyContext.BeginPerformanceMarker("ValueTimeSpan");
			DataConverter.WriteTimeSpan(writer, lookupDuration.ValueTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ValueTimeSpan");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is LookupDuration lookupDuration))
		{
			return null;
		}
		return "17a4f5c5-e35e-4ff8-b05c-d74f2e12ed8b:" + lookupDuration.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is LookupDuration lookupDuration))
		{
			return null;
		}
		return lookupDuration.UrlPath;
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
		if (!(target is LookupDuration lookupDuration))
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
		case "Value":
			CheckBlockedSetProperty("Value", proxyContext);
			lookupDuration.Value = node.ConvertTo<string>();
			break;
		case "ValueMilliseconds":
			CheckBlockedSetProperty("ValueMilliseconds", proxyContext);
			lookupDuration.ValueMilliseconds = node.ConvertTo<int>();
			break;
		case "ValueTimeSpan":
			CheckBlockedSetProperty("ValueTimeSpan", proxyContext);
			lookupDuration.ValueTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Value",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ValueMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ValueMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ValueTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "ValueTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
