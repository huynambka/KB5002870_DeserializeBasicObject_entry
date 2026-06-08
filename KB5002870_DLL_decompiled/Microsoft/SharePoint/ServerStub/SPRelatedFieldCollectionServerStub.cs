using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPRelatedFieldCollection), TargetTypeId = "{4703193f-e3ed-445b-8612-7c6218e0eb5a}")]
internal class SPRelatedFieldCollectionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{4703193f-e3ed-445b-8612-7c6218e0eb5a}");

	protected override Type TargetType => typeof(SPRelatedFieldCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.RelatedFieldCollection";

	protected override Type CollectionChildItemType => typeof(SPRelatedField);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetByFieldId";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPRelatedField GetByFieldId_MethodProxy(SPRelatedFieldCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetByFieldId(guid);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRelatedFieldCollection val = (SPRelatedFieldCollection)((target is SPRelatedFieldCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetByFieldId")
		{
			isVoid = false;
			CheckBlockedMethod("GetByFieldId", proxyContext);
			return GetByFieldId_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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

	private static SPRelatedField GetByFieldId_MethodProxy(SPRelatedFieldCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetByFieldId(guid);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRelatedFieldCollection val = (SPRelatedFieldCollection)((target is SPRelatedFieldCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetByFieldId")
		{
			isVoid = false;
			CheckBlockedMethod("GetByFieldId", proxyContext);
			return GetByFieldId_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		MethodInformation item = new MethodInformation
		{
			Name = "GetByFieldId",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetByFieldId",
			WildcardPath = false,
			ReturnType = typeof(SPRelatedField),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
