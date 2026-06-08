using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ServerStub(typeof(SiteDesignPrincipal), TargetTypeId = "{b2b6f227-ec09-48c6-8e98-2a668af1c9c7}")]
internal class SiteDesignPrincipalServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[3] { "DisplayName", "PrincipalName", "Rights" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{b2b6f227-ec09-48c6-8e98-2a668af1c9c7}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SiteDesignPrincipal);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Utilities.WebTemplateExtensions.SiteDesignPrincipal";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SiteDesignPrincipal val = (SiteDesignPrincipal)((target is SiteDesignPrincipal) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DisplayName":
			CheckBlockedGetProperty("DisplayName", proxyContext);
			return val.DisplayName;
		case "PrincipalName":
			CheckBlockedGetProperty("PrincipalName", proxyContext);
			return val.PrincipalName;
		case "Rights":
			CheckBlockedGetProperty("Rights", proxyContext);
			return val.Rights;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SiteDesignPrincipal val = (SiteDesignPrincipal)((target is SiteDesignPrincipal) ? target : null);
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
		case "DisplayName":
			CheckBlockedSetProperty("DisplayName", proxyContext);
			val.DisplayName = DataConverter.ToString(node, proxyContext);
			break;
		case "PrincipalName":
			CheckBlockedSetProperty("PrincipalName", proxyContext);
			val.PrincipalName = DataConverter.ToString(node, proxyContext);
			break;
		case "Rights":
			CheckBlockedSetProperty("Rights", proxyContext);
			val.Rights = DataConverter.ToEnum<SiteDesignPrincipalRights>(node, proxyContext);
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
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SiteDesignPrincipal val = (SiteDesignPrincipal)((target is SiteDesignPrincipal) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "DisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DisplayName, proxyContext);
			break;
		case "PrincipalName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PrincipalName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PrincipalName, proxyContext);
			break;
		case "Rights":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Rights", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SiteDesignPrincipalRights>(writer, val.Rights, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		SiteDesignPrincipal val = (SiteDesignPrincipal)((target is SiteDesignPrincipal) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DisplayName", proxyContext);
			writer.WriteName("DisplayName");
			proxyContext.BeginPerformanceMarker("DisplayName");
			DataConverter.WriteString(writer, val.DisplayName, proxyContext);
			proxyContext.EndPerformanceMarker("DisplayName");
			CheckBlockedGetProperty("PrincipalName", proxyContext);
			writer.WriteName("PrincipalName");
			proxyContext.BeginPerformanceMarker("PrincipalName");
			DataConverter.WriteString(writer, val.PrincipalName, proxyContext);
			proxyContext.EndPerformanceMarker("PrincipalName");
			CheckBlockedGetProperty("Rights", proxyContext);
			writer.WriteName("Rights");
			proxyContext.BeginPerformanceMarker("Rights");
			DataConverter.WriteEnum<SiteDesignPrincipalRights>(writer, val.Rights, proxyContext);
			proxyContext.EndPerformanceMarker("Rights");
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
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SiteDesignPrincipal val = (SiteDesignPrincipal)((target is SiteDesignPrincipal) ? target : null);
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
		case "DisplayName":
			CheckBlockedSetProperty("DisplayName", proxyContext);
			val.DisplayName = node.ConvertTo<string>();
			break;
		case "PrincipalName":
			CheckBlockedSetProperty("PrincipalName", proxyContext);
			val.PrincipalName = node.ConvertTo<string>();
			break;
		case "Rights":
			CheckBlockedSetProperty("Rights", proxyContext);
			val.Rights = node.ConvertTo<SiteDesignPrincipalRights>();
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
			Name = "DisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DisplayName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PrincipalName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PrincipalName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Rights",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SiteDesignPrincipalRights),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SiteDesignPrincipalRights)0,
			OriginalName = "Rights",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
