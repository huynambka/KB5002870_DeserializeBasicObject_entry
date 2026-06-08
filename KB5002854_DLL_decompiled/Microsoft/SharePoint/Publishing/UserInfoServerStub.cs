using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(UserInfo), TargetTypeId = "{a4a306fe-9f8a-4f2e-834c-03605925b872}")]
internal class UserInfoServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[4] { "AccountName", "Acronym", "Color", "Name" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{a4a306fe-9f8a-4f2e-834c-03605925b872}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(UserInfo);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.UserInfo";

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
		UserInfo val = (UserInfo)((target is UserInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AccountName":
			CheckBlockedGetProperty("AccountName", proxyContext);
			return val.AccountName;
		case "Acronym":
			CheckBlockedGetProperty("Acronym", proxyContext);
			return val.Acronym;
		case "Color":
			CheckBlockedGetProperty("Color", proxyContext);
			return val.Color;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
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
		UserInfo val = (UserInfo)((target is UserInfo) ? target : null);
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
		case "AccountName":
			CheckBlockedSetProperty("AccountName", proxyContext);
			val.AccountName = DataConverter.ToString(node, proxyContext);
			break;
		case "Acronym":
			CheckBlockedSetProperty("Acronym", proxyContext);
			val.Acronym = DataConverter.ToString(node, proxyContext);
			break;
		case "Color":
			CheckBlockedSetProperty("Color", proxyContext);
			val.Color = DataConverter.ToString(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			val.Name = DataConverter.ToString(node, proxyContext);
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
		UserInfo val = (UserInfo)((target is UserInfo) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AccountName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AccountName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AccountName, proxyContext);
			break;
		case "Acronym":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Acronym", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Acronym, proxyContext);
			break;
		case "Color":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Color", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Color, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		UserInfo val = (UserInfo)((target is UserInfo) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AccountName", proxyContext);
			writer.WriteName("AccountName");
			proxyContext.BeginPerformanceMarker("AccountName");
			DataConverter.WriteString(writer, val.AccountName, proxyContext);
			proxyContext.EndPerformanceMarker("AccountName");
			CheckBlockedGetProperty("Acronym", proxyContext);
			writer.WriteName("Acronym");
			proxyContext.BeginPerformanceMarker("Acronym");
			DataConverter.WriteString(writer, val.Acronym, proxyContext);
			proxyContext.EndPerformanceMarker("Acronym");
			CheckBlockedGetProperty("Color", proxyContext);
			writer.WriteName("Color");
			proxyContext.BeginPerformanceMarker("Color");
			DataConverter.WriteString(writer, val.Color, proxyContext);
			proxyContext.EndPerformanceMarker("Color");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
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
		UserInfo val = (UserInfo)((target is UserInfo) ? target : null);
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
		case "AccountName":
			CheckBlockedSetProperty("AccountName", proxyContext);
			val.AccountName = node.ConvertTo<string>();
			break;
		case "Acronym":
			CheckBlockedSetProperty("Acronym", proxyContext);
			val.Acronym = node.ConvertTo<string>();
			break;
		case "Color":
			CheckBlockedSetProperty("Color", proxyContext);
			val.Color = node.ConvertTo<string>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			val.Name = node.ConvertTo<string>();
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
			Name = "AccountName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AccountName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Acronym",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Acronym",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Color",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Color",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
