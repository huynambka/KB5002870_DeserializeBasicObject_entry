using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(EnterpriseResourceCostRateTable), TargetTypeId = "{ed6883c3-c5e8-491c-8893-b030dd04ba20}")]
internal class EnterpriseResourceCostRateTableServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[1] { "Name" };

	private static string[] s_refProperties = new string[1] { "CostRates" };

	private static Guid s_targetTypeId = new Guid("{ed6883c3-c5e8-491c-8893-b030dd04ba20}");

	protected override Type TargetType => typeof(EnterpriseResourceCostRateTable);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.EnterpriseResourceCostRateTable";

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
		if (!(target is EnterpriseResourceCostRateTable enterpriseResourceCostRateTable))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CostRates":
			CheckBlockedGetProperty("CostRates", proxyContext);
			return enterpriseResourceCostRateTable.CostRates;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return enterpriseResourceCostRateTable.Name;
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
		if (!(target is EnterpriseResourceCostRateTable enterpriseResourceCostRateTable))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CostRates":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostRates", proxyContext);
			flag = true;
			WriteQueryResult(writer, enterpriseResourceCostRateTable.CostRates, field.ObjectQuery, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, enterpriseResourceCostRateTable.Name, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is EnterpriseResourceCostRateTable enterpriseResourceCostRateTable)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteEnum(writer, enterpriseResourceCostRateTable.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is EnterpriseResourceCostRateTable enterpriseResourceCostRateTable))
		{
			return null;
		}
		return "24a50d09-b81d-47a5-8588-c2c051dfd6a6:" + enterpriseResourceCostRateTable.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is EnterpriseResourceCostRateTable enterpriseResourceCostRateTable))
		{
			return null;
		}
		return enterpriseResourceCostRateTable.UrlPath;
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
			Name = "CostRates",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseResourceCostRateCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CostRates",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CostRateTableName),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = CostRateTableName.A,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
