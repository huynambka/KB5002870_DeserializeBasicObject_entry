using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPAudit), TargetTypeId = "{1307502c-2a94-4c1e-8ba6-30da4b0391f1}")]
internal class SPAuditServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[1] { "AuditFlags" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{1307502c-2a94-4c1e-8ba6-30da4b0391f1}");

	protected override Type TargetType => typeof(SPAudit);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Audit";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(SPAudit target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAudit val = (SPAudit)((target is SPAudit) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Update")
		{
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAudit val = (SPAudit)((target is SPAudit) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "AuditFlags")
		{
			CheckBlockedGetProperty("AuditFlags", proxyContext);
			return val.AuditFlags;
		}
		return base.GetProperty(target, propName, proxyContext);
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAudit val = (SPAudit)((target is SPAudit) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "AuditFlags")
		{
			CheckBlockedSetProperty("AuditFlags", proxyContext);
			val.AuditFlags = DataConverter.ToEnum<SPAuditMaskType>(node, proxyContext);
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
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
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPAudit val = (SPAudit)((target is SPAudit) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		string name;
		if ((name = field.Name) != null && name == "AuditFlags")
		{
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AuditFlags", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPAuditMaskType>(writer, val.AuditFlags, proxyContext);
		}
		else
		{
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SPAudit val = (SPAudit)((target is SPAudit) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AuditFlags", proxyContext);
			writer.WriteName("AuditFlags");
			proxyContext.BeginPerformanceMarker("AuditFlags");
			DataConverter.WriteEnum<SPAuditMaskType>(writer, val.AuditFlags, proxyContext);
			proxyContext.EndPerformanceMarker("AuditFlags");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPAudit val = (SPAudit)((target is SPAudit) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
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

	private static void Update_MethodProxy(SPAudit target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAudit val = (SPAudit)((target is SPAudit) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Update")
		{
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAudit val = (SPAudit)((target is SPAudit) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "AuditFlags")
		{
			CheckBlockedSetProperty("AuditFlags", proxyContext);
			val.AuditFlags = node.ConvertTo<SPAuditMaskType>();
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
		}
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
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			Name = "AuditFlags",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAuditMaskType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPAuditMaskType)0,
			OriginalName = "AuditFlags",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
