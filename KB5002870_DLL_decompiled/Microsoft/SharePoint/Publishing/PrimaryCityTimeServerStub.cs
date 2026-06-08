using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(PrimaryCityTime), TargetTypeId = "{c159d8dc-3ce2-4257-9c16-18592ef588ad}")]
internal class PrimaryCityTimeServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[3] { "Location", "Time", "UtcOffset" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{c159d8dc-3ce2-4257-9c16-18592ef588ad}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(PrimaryCityTime);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.PrimaryCityTime";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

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
		PrimaryCityTime val = (PrimaryCityTime)((target is PrimaryCityTime) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Location":
			CheckBlockedGetProperty("Location", proxyContext);
			return val.Location;
		case "Time":
			CheckBlockedGetProperty("Time", proxyContext);
			return val.Time;
		case "UtcOffset":
			CheckBlockedGetProperty("UtcOffset", proxyContext);
			return val.UtcOffset;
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
		PrimaryCityTime val = (PrimaryCityTime)((target is PrimaryCityTime) ? target : null);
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
		case "Location":
			CheckBlockedSetProperty("Location", proxyContext);
			val.Location = DataConverter.ToString(node, proxyContext);
			break;
		case "Time":
			CheckBlockedSetProperty("Time", proxyContext);
			val.Time = DataConverter.ToString(node, proxyContext);
			break;
		case "UtcOffset":
			CheckBlockedSetProperty("UtcOffset", proxyContext);
			val.UtcOffset = DataConverter.ToString(node, proxyContext);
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
		PrimaryCityTime val = (PrimaryCityTime)((target is PrimaryCityTime) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Location":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Location", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Location, proxyContext);
			break;
		case "Time":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Time", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Time, proxyContext);
			break;
		case "UtcOffset":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UtcOffset", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.UtcOffset, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		PrimaryCityTime val = (PrimaryCityTime)((target is PrimaryCityTime) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Location", proxyContext);
			writer.WriteName("Location");
			proxyContext.BeginPerformanceMarker("Location");
			DataConverter.WriteString(writer, val.Location, proxyContext);
			proxyContext.EndPerformanceMarker("Location");
			CheckBlockedGetProperty("Time", proxyContext);
			writer.WriteName("Time");
			proxyContext.BeginPerformanceMarker("Time");
			DataConverter.WriteString(writer, val.Time, proxyContext);
			proxyContext.EndPerformanceMarker("Time");
			CheckBlockedGetProperty("UtcOffset", proxyContext);
			writer.WriteName("UtcOffset");
			proxyContext.BeginPerformanceMarker("UtcOffset");
			DataConverter.WriteString(writer, val.UtcOffset, proxyContext);
			proxyContext.EndPerformanceMarker("UtcOffset");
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
		PrimaryCityTime val = (PrimaryCityTime)((target is PrimaryCityTime) ? target : null);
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
		case "Location":
			CheckBlockedSetProperty("Location", proxyContext);
			val.Location = node.ConvertTo<string>();
			break;
		case "Time":
			CheckBlockedSetProperty("Time", proxyContext);
			val.Time = node.ConvertTo<string>();
			break;
		case "UtcOffset":
			CheckBlockedSetProperty("UtcOffset", proxyContext);
			val.UtcOffset = node.ConvertTo<string>();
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
			Name = "Location",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Location",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Time",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Time",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UtcOffset",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UtcOffset",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
