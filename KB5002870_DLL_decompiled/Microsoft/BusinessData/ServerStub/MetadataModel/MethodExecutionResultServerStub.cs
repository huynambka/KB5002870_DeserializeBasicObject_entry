using System;
using System.Collections.Generic;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.ServerStub.MetadataModel;

[ServerStub(typeof(MethodExecutionResult), TargetTypeId = "{ea36af83-3d6a-4ae3-9eb1-4ed8e85eb179}")]
internal class MethodExecutionResultServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[0];

	private static string[] s_refProperties = new string[1] { "ReturnParameterCollection" };

	private static Guid s_targetTypeId = new Guid("{ea36af83-3d6a-4ae3-9eb1-4ed8e85eb179}");

	protected override Type TargetType => typeof(MethodExecutionResult);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.MethodExecutionResult";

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
		MethodExecutionResult val = (MethodExecutionResult)((target is MethodExecutionResult) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "ReturnParameterCollection")
		{
			CheckBlockedGetProperty("ReturnParameterCollection", proxyContext);
			return val.ReturnParameterCollection;
		}
		return base.GetProperty(target, propName, proxyContext);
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
		MethodExecutionResult val = (MethodExecutionResult)((target is MethodExecutionResult) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		string name;
		if ((name = field.Name) != null && name == "ReturnParameterCollection")
		{
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReturnParameterCollection", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ReturnParameterCollection, field.ObjectQuery, proxyContext);
		}
		else
		{
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
		}
		return flag;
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
			Name = "ReturnParameterCollection",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ReturnParameterCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ReturnParameterCollection",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
