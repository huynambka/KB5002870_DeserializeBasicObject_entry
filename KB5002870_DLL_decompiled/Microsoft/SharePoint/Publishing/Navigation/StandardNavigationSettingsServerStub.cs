using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ServerStub(typeof(StandardNavigationSettings), TargetTypeId = "{5ebdd423-1350-43f9-ad8c-cbe0887c7c42}")]
internal class StandardNavigationSettingsServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[3] { "Source", "TermSetId", "TermStoreId" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{5ebdd423-1350-43f9-ad8c-cbe0887c7c42}");

	protected override Type TargetType => typeof(StandardNavigationSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.Navigation.StandardNavigationSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		StandardNavigationSettings val = (StandardNavigationSettings)((target is StandardNavigationSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Source":
			CheckBlockedGetProperty("Source", proxyContext);
			return val.Source;
		case "TermSetId":
			CheckBlockedGetProperty("TermSetId", proxyContext);
			return val.TermSetId;
		case "TermStoreId":
			CheckBlockedGetProperty("TermStoreId", proxyContext);
			return val.TermStoreId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		StandardNavigationSettings val = (StandardNavigationSettings)((target is StandardNavigationSettings) ? target : null);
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
		case "Source":
			CheckBlockedSetProperty("Source", proxyContext);
			val.Source = DataConverter.ToEnum<StandardNavigationSource>(node, proxyContext);
			break;
		case "TermSetId":
			CheckBlockedSetProperty("TermSetId", proxyContext);
			val.TermSetId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "TermStoreId":
			CheckBlockedSetProperty("TermStoreId", proxyContext);
			val.TermStoreId = DataConverter.ToGuid(node, proxyContext);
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
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		StandardNavigationSettings val = (StandardNavigationSettings)((target is StandardNavigationSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Source":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Source", proxyContext);
			flag = true;
			DataConverter.WriteEnum<StandardNavigationSource>(writer, val.Source, proxyContext);
			break;
		case "TermSetId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TermSetId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.TermSetId, proxyContext);
			break;
		case "TermStoreId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TermStoreId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.TermStoreId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		StandardNavigationSettings val = (StandardNavigationSettings)((target is StandardNavigationSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Source", proxyContext);
			writer.WriteName("Source");
			proxyContext.BeginPerformanceMarker("Source");
			DataConverter.WriteEnum<StandardNavigationSource>(writer, val.Source, proxyContext);
			proxyContext.EndPerformanceMarker("Source");
			CheckBlockedGetProperty("TermSetId", proxyContext);
			writer.WriteName("TermSetId");
			proxyContext.BeginPerformanceMarker("TermSetId");
			DataConverter.WriteGuid(writer, val.TermSetId, proxyContext);
			proxyContext.EndPerformanceMarker("TermSetId");
			CheckBlockedGetProperty("TermStoreId", proxyContext);
			writer.WriteName("TermStoreId");
			proxyContext.BeginPerformanceMarker("TermStoreId");
			DataConverter.WriteGuid(writer, val.TermStoreId, proxyContext);
			proxyContext.EndPerformanceMarker("TermStoreId");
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
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		StandardNavigationSettings val = (StandardNavigationSettings)((target is StandardNavigationSettings) ? target : null);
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
		case "Source":
			CheckBlockedSetProperty("Source", proxyContext);
			val.Source = node.ConvertTo<StandardNavigationSource>();
			break;
		case "TermSetId":
			CheckBlockedSetProperty("TermSetId", proxyContext);
			val.TermSetId = node.ConvertTo<Guid>();
			break;
		case "TermStoreId":
			CheckBlockedSetProperty("TermStoreId", proxyContext);
			val.TermStoreId = node.ConvertTo<Guid>();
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
			Name = "Source",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StandardNavigationSource),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(StandardNavigationSource)0,
			OriginalName = "Source",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TermSetId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TermSetId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TermStoreId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TermStoreId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
