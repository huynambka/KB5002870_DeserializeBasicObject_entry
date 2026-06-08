using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(LookupText), TargetTypeId = "{de66d57e-c57b-495c-9ddf-fd383b41d818}")]
internal class LookupTextServerStub : LookupEntryServerStub
{
	private static string[] s_valueProperties = new string[3] { "HasChildren", "Mask", "Value" };

	private static string[] s_refProperties = new string[1] { "Parent" };

	private static Guid s_targetTypeId = new Guid("{de66d57e-c57b-495c-9ddf-fd383b41d818}");

	protected override Type TargetType => typeof(LookupText);

	protected override Type TargetBaseType => typeof(LookupEntry);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.LookupText";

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
		if (!(target is LookupText lookupText))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "HasChildren":
			CheckBlockedGetProperty("HasChildren", proxyContext);
			return lookupText.HasChildren;
		case "Mask":
			CheckBlockedGetProperty("Mask", proxyContext);
			return lookupText.Mask;
		case "Parent":
			CheckBlockedGetProperty("Parent", proxyContext);
			return lookupText.Parent;
		case "Value":
			CheckBlockedGetProperty("Value", proxyContext);
			return lookupText.Value;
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
		if (!(target is LookupText lookupText))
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
		case "Parent":
			CheckBlockedSetProperty("Parent", proxyContext);
			lookupText.Parent = DataConverter.GetObject<LookupText>(node, proxyContext);
			break;
		case "Value":
			CheckBlockedSetProperty("Value", proxyContext);
			lookupText.Value = DataConverter.ToString(node, proxyContext);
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
		if (!(target is LookupText lookupText))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "HasChildren":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasChildren", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, lookupText.HasChildren, proxyContext);
			break;
		case "Mask":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Mask", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, lookupText.Mask, proxyContext);
			break;
		case "Parent":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Parent", proxyContext);
			flag = true;
			WriteQueryResult(writer, lookupText.Parent, field.ObjectQuery, proxyContext);
			break;
		case "Value":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Value", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, lookupText.Value, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is LookupText lookupText)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("HasChildren", proxyContext);
			writer.WriteName("HasChildren");
			proxyContext.BeginPerformanceMarker("HasChildren");
			DataConverter.WriteBoolean(writer, lookupText.HasChildren, proxyContext);
			proxyContext.EndPerformanceMarker("HasChildren");
			CheckBlockedGetProperty("Mask", proxyContext);
			writer.WriteName("Mask");
			proxyContext.BeginPerformanceMarker("Mask");
			DataConverter.WriteAsJson(writer, lookupText.Mask, proxyContext);
			proxyContext.EndPerformanceMarker("Mask");
			CheckBlockedGetProperty("Value", proxyContext);
			writer.WriteName("Value");
			proxyContext.BeginPerformanceMarker("Value");
			DataConverter.WriteString(writer, lookupText.Value, proxyContext);
			proxyContext.EndPerformanceMarker("Value");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is LookupText lookupText))
		{
			return null;
		}
		return "17a4f5c5-e35e-4ff8-b05c-d74f2e12ed8b:" + lookupText.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is LookupText lookupText))
		{
			return null;
		}
		return lookupText.UrlPath;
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
		if (!(target is LookupText lookupText))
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
		case "Parent":
			CheckBlockedSetProperty("Parent", proxyContext);
			lookupText.Parent = node.ConvertTo<LookupText>();
			break;
		case "Value":
			CheckBlockedSetProperty("Value", proxyContext);
			lookupText.Value = node.ConvertTo<string>();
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
			Name = "HasChildren",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasChildren",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Mask",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupMask),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Mask",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Parent",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupText),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Parent",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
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
	}
}
