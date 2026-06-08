using System;
using System.Collections.Generic;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub.ApplicationPages;

[ServerStub(typeof(PickerEntityInformation), TargetTypeId = "{2285517c-0162-4825-b2dd-87469eae3085}")]
internal class PickerEntityInformationServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "Entity", "TotalMemberCount" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{2285517c-0162-4825-b2dd-87469eae3085}");

	protected override Type TargetType => typeof(PickerEntityInformation);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.UI.ApplicationPages.PickerEntityInformation";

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
		PickerEntityInformation val = (PickerEntityInformation)((target is PickerEntityInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Entity":
			CheckBlockedGetProperty("Entity", proxyContext);
			return val.Entity;
		case "TotalMemberCount":
			CheckBlockedGetProperty("TotalMemberCount", proxyContext);
			return val.TotalMemberCount;
		default:
			return base.GetProperty(target, propName, proxyContext);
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
		PickerEntityInformation val = (PickerEntityInformation)((target is PickerEntityInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Entity":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Entity", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<PickerEntityInformationRequest>(writer, val.Entity, proxyContext);
			break;
		case "TotalMemberCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalMemberCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.TotalMemberCount, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		PickerEntityInformation val = (PickerEntityInformation)((target is PickerEntityInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Entity", proxyContext);
			writer.WriteName("Entity");
			proxyContext.BeginPerformanceMarker("Entity");
			DataConverter.WriteAsJson<PickerEntityInformationRequest>(writer, val.Entity, proxyContext);
			proxyContext.EndPerformanceMarker("Entity");
			CheckBlockedGetProperty("TotalMemberCount", proxyContext);
			writer.WriteName("TotalMemberCount");
			proxyContext.BeginPerformanceMarker("TotalMemberCount");
			DataConverter.WriteInt32(writer, val.TotalMemberCount, proxyContext);
			proxyContext.EndPerformanceMarker("TotalMemberCount");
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
			Name = "Entity",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PickerEntityInformationRequest),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Entity",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalMemberCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TotalMemberCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
