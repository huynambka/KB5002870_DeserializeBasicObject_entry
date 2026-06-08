using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldLookup), TargetTypeId = "{ee47ff61-3260-43a9-be22-829a1fa85b44}")]
public class SPFieldLookupServerStub : SPFieldServerStub
{
	private static string[] s_valueProperties = new string[10] { "AllowMultipleValues", "DependentLookupInternalNames", "IsDependentLookup", "IsRelationship", "LookupField", "LookupList", "LookupWebId", "PrimaryFieldId", "RelationshipDeleteBehavior", "UnlimitedLengthInDocumentLibrary" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{ee47ff61-3260-43a9-be22-829a1fa85b44}");

	protected override Type TargetType => typeof(SPFieldLookup);

	protected override Type TargetBaseType => typeof(SPField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldLookup";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldLookup val = (SPFieldLookup)((target is SPFieldLookup) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowMultipleValues":
			CheckBlockedGetProperty("AllowMultipleValues", proxyContext);
			return val.AllowMultipleValues;
		case "DependentLookupInternalNames":
			CheckBlockedGetProperty("DependentLookupInternalNames", proxyContext);
			return val.DependentLookupInternalNames;
		case "IsDependentLookup":
			CheckBlockedGetProperty("IsDependentLookup", proxyContext);
			return val.IsDependentLookup;
		case "IsRelationship":
			CheckBlockedGetProperty("IsRelationship", proxyContext);
			return val.IsRelationship;
		case "LookupField":
			CheckBlockedGetProperty("LookupField", proxyContext);
			return val.LookupField;
		case "LookupList":
			CheckBlockedGetProperty("LookupList", proxyContext);
			return val.LookupList;
		case "LookupWebId":
			CheckBlockedGetProperty("LookupWebId", proxyContext);
			return val.LookupWebId;
		case "PrimaryFieldId":
			CheckBlockedGetProperty("PrimaryFieldId", proxyContext);
			return val.PrimaryFieldId;
		case "RelationshipDeleteBehavior":
			CheckBlockedGetProperty("RelationshipDeleteBehavior", proxyContext);
			return val.RelationshipDeleteBehavior;
		case "UnlimitedLengthInDocumentLibrary":
			CheckBlockedGetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			return val.UnlimitedLengthInDocumentLibrary;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldLookup val = (SPFieldLookup)((target is SPFieldLookup) ? target : null);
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
		case "AllowMultipleValues":
			CheckBlockedSetProperty("AllowMultipleValues", proxyContext);
			val.AllowMultipleValues = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Indexed":
			CheckBlockedSetProperty("Indexed", proxyContext);
			((SPField)val).Indexed = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsRelationship":
			CheckBlockedSetProperty("IsRelationship", proxyContext);
			val.IsRelationship = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "LookupField":
			CheckBlockedSetProperty("LookupField", proxyContext);
			val.LookupField = DataConverter.ToString(node, proxyContext);
			break;
		case "LookupList":
			CheckBlockedSetProperty("LookupList", proxyContext);
			val.LookupList = DataConverter.ToString(node, proxyContext);
			break;
		case "LookupWebId":
			CheckBlockedSetProperty("LookupWebId", proxyContext);
			val.LookupWebId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "PrimaryFieldId":
			CheckBlockedSetProperty("PrimaryFieldId", proxyContext);
			val.PrimaryFieldId = DataConverter.ToString(node, proxyContext);
			break;
		case "RelationshipDeleteBehavior":
			CheckBlockedSetProperty("RelationshipDeleteBehavior", proxyContext);
			val.RelationshipDeleteBehavior = DataConverter.ToEnum<SPRelationshipDeleteBehavior>(node, proxyContext);
			break;
		case "UnlimitedLengthInDocumentLibrary":
			CheckBlockedSetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			val.UnlimitedLengthInDocumentLibrary = DataConverter.ToBoolean(node, proxyContext);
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
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPFieldLookup val = (SPFieldLookup)((target is SPFieldLookup) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowMultipleValues":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowMultipleValues", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowMultipleValues, proxyContext);
			break;
		case "DependentLookupInternalNames":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DependentLookupInternalNames", proxyContext);
			flag = true;
			DataConverter.WriteList(writer, val.DependentLookupInternalNames, proxyContext);
			break;
		case "IsDependentLookup":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsDependentLookup", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsDependentLookup, proxyContext);
			break;
		case "IsRelationship":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsRelationship", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsRelationship, proxyContext);
			break;
		case "LookupField":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupField", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LookupField, proxyContext);
			break;
		case "LookupList":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupList", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LookupList, proxyContext);
			break;
		case "LookupWebId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupWebId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.LookupWebId, proxyContext);
			break;
		case "PrimaryFieldId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PrimaryFieldId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PrimaryFieldId, proxyContext);
			break;
		case "RelationshipDeleteBehavior":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RelationshipDeleteBehavior", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPRelationshipDeleteBehavior>(writer, val.RelationshipDeleteBehavior, proxyContext);
			break;
		case "UnlimitedLengthInDocumentLibrary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.UnlimitedLengthInDocumentLibrary, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		SPFieldLookup val = (SPFieldLookup)((target is SPFieldLookup) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowMultipleValues", proxyContext);
			writer.WriteName("AllowMultipleValues");
			proxyContext.BeginPerformanceMarker("AllowMultipleValues");
			DataConverter.WriteBoolean(writer, val.AllowMultipleValues, proxyContext);
			proxyContext.EndPerformanceMarker("AllowMultipleValues");
			CheckBlockedGetProperty("DependentLookupInternalNames", proxyContext);
			writer.WriteName("DependentLookupInternalNames");
			proxyContext.BeginPerformanceMarker("DependentLookupInternalNames");
			DataConverter.WriteList(writer, val.DependentLookupInternalNames, proxyContext);
			proxyContext.EndPerformanceMarker("DependentLookupInternalNames");
			CheckBlockedGetProperty("IsDependentLookup", proxyContext);
			writer.WriteName("IsDependentLookup");
			proxyContext.BeginPerformanceMarker("IsDependentLookup");
			DataConverter.WriteBoolean(writer, val.IsDependentLookup, proxyContext);
			proxyContext.EndPerformanceMarker("IsDependentLookup");
			CheckBlockedGetProperty("IsRelationship", proxyContext);
			writer.WriteName("IsRelationship");
			proxyContext.BeginPerformanceMarker("IsRelationship");
			DataConverter.WriteBoolean(writer, val.IsRelationship, proxyContext);
			proxyContext.EndPerformanceMarker("IsRelationship");
			CheckBlockedGetProperty("LookupField", proxyContext);
			writer.WriteName("LookupField");
			proxyContext.BeginPerformanceMarker("LookupField");
			DataConverter.WriteString(writer, val.LookupField, proxyContext);
			proxyContext.EndPerformanceMarker("LookupField");
			CheckBlockedGetProperty("LookupList", proxyContext);
			writer.WriteName("LookupList");
			proxyContext.BeginPerformanceMarker("LookupList");
			DataConverter.WriteString(writer, val.LookupList, proxyContext);
			proxyContext.EndPerformanceMarker("LookupList");
			CheckBlockedGetProperty("LookupWebId", proxyContext);
			writer.WriteName("LookupWebId");
			proxyContext.BeginPerformanceMarker("LookupWebId");
			DataConverter.WriteGuid(writer, val.LookupWebId, proxyContext);
			proxyContext.EndPerformanceMarker("LookupWebId");
			CheckBlockedGetProperty("PrimaryFieldId", proxyContext);
			writer.WriteName("PrimaryFieldId");
			proxyContext.BeginPerformanceMarker("PrimaryFieldId");
			DataConverter.WriteString(writer, val.PrimaryFieldId, proxyContext);
			proxyContext.EndPerformanceMarker("PrimaryFieldId");
			CheckBlockedGetProperty("RelationshipDeleteBehavior", proxyContext);
			writer.WriteName("RelationshipDeleteBehavior");
			proxyContext.BeginPerformanceMarker("RelationshipDeleteBehavior");
			DataConverter.WriteEnum<SPRelationshipDeleteBehavior>(writer, val.RelationshipDeleteBehavior, proxyContext);
			proxyContext.EndPerformanceMarker("RelationshipDeleteBehavior");
			CheckBlockedGetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			writer.WriteName("UnlimitedLengthInDocumentLibrary");
			proxyContext.BeginPerformanceMarker("UnlimitedLengthInDocumentLibrary");
			DataConverter.WriteBoolean(writer, val.UnlimitedLengthInDocumentLibrary, proxyContext);
			proxyContext.EndPerformanceMarker("UnlimitedLengthInDocumentLibrary");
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
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldLookup val = (SPFieldLookup)((target is SPFieldLookup) ? target : null);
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
		case "AllowMultipleValues":
			CheckBlockedSetProperty("AllowMultipleValues", proxyContext);
			val.AllowMultipleValues = node.ConvertTo<bool>();
			break;
		case "Indexed":
			CheckBlockedSetProperty("Indexed", proxyContext);
			((SPField)val).Indexed = node.ConvertTo<bool>();
			break;
		case "IsRelationship":
			CheckBlockedSetProperty("IsRelationship", proxyContext);
			val.IsRelationship = node.ConvertTo<bool>();
			break;
		case "LookupField":
			CheckBlockedSetProperty("LookupField", proxyContext);
			val.LookupField = node.ConvertTo<string>();
			break;
		case "LookupList":
			CheckBlockedSetProperty("LookupList", proxyContext);
			val.LookupList = node.ConvertTo<string>();
			break;
		case "LookupWebId":
			CheckBlockedSetProperty("LookupWebId", proxyContext);
			val.LookupWebId = node.ConvertTo<Guid>();
			break;
		case "PrimaryFieldId":
			CheckBlockedSetProperty("PrimaryFieldId", proxyContext);
			val.PrimaryFieldId = node.ConvertTo<string>();
			break;
		case "RelationshipDeleteBehavior":
			CheckBlockedSetProperty("RelationshipDeleteBehavior", proxyContext);
			val.RelationshipDeleteBehavior = node.ConvertTo<SPRelationshipDeleteBehavior>();
			break;
		case "UnlimitedLengthInDocumentLibrary":
			CheckBlockedSetProperty("UnlimitedLengthInDocumentLibrary", proxyContext);
			val.UnlimitedLengthInDocumentLibrary = node.ConvertTo<bool>();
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
			Name = "AllowMultipleValues",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowMultipleValues",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DependentLookupInternalNames",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(List<string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DependentLookupInternalNames",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsDependentLookup",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDependentLookup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsRelationship",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsRelationship",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupField",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LookupField",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupList",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LookupList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupWebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "LookupWebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PrimaryFieldId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PrimaryFieldId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RelationshipDeleteBehavior",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRelationshipDeleteBehavior),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPRelationshipDeleteBehavior)0,
			OriginalName = "RelationshipDeleteBehavior",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UnlimitedLengthInDocumentLibrary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "UnlimitedLengthInDocumentLibrary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
