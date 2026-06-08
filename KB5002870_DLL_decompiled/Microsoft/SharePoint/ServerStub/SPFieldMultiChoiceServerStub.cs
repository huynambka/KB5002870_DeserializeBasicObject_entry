using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldMultiChoice), TargetTypeId = "{284c160f-3783-4344-a471-80e032719f26}")]
internal class SPFieldMultiChoiceServerStub : SPFieldServerStub
{
	private static string[] s_valueProperties = new string[3] { "FillInChoice", "Mappings", "Choices" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{284c160f-3783-4344-a471-80e032719f26}");

	protected override Type TargetType => typeof(SPFieldMultiChoice);

	protected override Type TargetBaseType => typeof(SPField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldMultiChoice";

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
		SPFieldMultiChoice val = (SPFieldMultiChoice)((target is SPFieldMultiChoice) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "FillInChoice":
			CheckBlockedGetProperty("FillInChoice", proxyContext);
			return val.FillInChoice;
		case "Mappings":
			CheckBlockedGetProperty("Mappings", proxyContext);
			return val.Mappings;
		case "Choices":
			CheckBlockedGetProperty("Choices", proxyContext);
			return val.MultiChoices;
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
		SPFieldMultiChoice val = (SPFieldMultiChoice)((target is SPFieldMultiChoice) ? target : null);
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
		case "FillInChoice":
			CheckBlockedSetProperty("FillInChoice", proxyContext);
			val.FillInChoice = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Choices":
			CheckBlockedSetProperty("Choices", proxyContext);
			val.MultiChoices = DataConverter.ToStringArray(node, proxyContext);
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
		SPFieldMultiChoice val = (SPFieldMultiChoice)((target is SPFieldMultiChoice) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "FillInChoice":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FillInChoice", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.FillInChoice, proxyContext);
			break;
		case "Mappings":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Mappings", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Mappings, proxyContext);
			break;
		case "Choices":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Choices", proxyContext);
			flag = true;
			DataConverter.WriteStringArray(writer, val.MultiChoices, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFieldMultiChoice val = (SPFieldMultiChoice)((target is SPFieldMultiChoice) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("FillInChoice", proxyContext);
			writer.WriteName("FillInChoice");
			proxyContext.BeginPerformanceMarker("FillInChoice");
			DataConverter.WriteBoolean(writer, val.FillInChoice, proxyContext);
			proxyContext.EndPerformanceMarker("FillInChoice");
			CheckBlockedGetProperty("Mappings", proxyContext);
			writer.WriteName("Mappings");
			proxyContext.BeginPerformanceMarker("Mappings");
			DataConverter.WriteString(writer, val.Mappings, proxyContext);
			proxyContext.EndPerformanceMarker("Mappings");
			CheckBlockedGetProperty("Choices", proxyContext);
			writer.WriteName("Choices");
			proxyContext.BeginPerformanceMarker("Choices");
			DataConverter.WriteStringArray(writer, val.MultiChoices, proxyContext);
			proxyContext.EndPerformanceMarker("Choices");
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
		SPFieldMultiChoice val = (SPFieldMultiChoice)((target is SPFieldMultiChoice) ? target : null);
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
		case "FillInChoice":
			CheckBlockedSetProperty("FillInChoice", proxyContext);
			val.FillInChoice = node.ConvertTo<bool>();
			break;
		case "Choices":
			CheckBlockedSetProperty("Choices", proxyContext);
			val.MultiChoices = node.ConvertTo<string[]>();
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
			Name = "FillInChoice",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "FillInChoice",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Mappings",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Mappings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Choices",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string[]),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MultiChoices",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
