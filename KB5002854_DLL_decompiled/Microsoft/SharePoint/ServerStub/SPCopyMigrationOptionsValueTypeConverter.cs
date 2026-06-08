using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPCopyMigrationOptions), TargetTypeId = "{e9c85d2d-0451-4b77-ae22-76365a2e9f0c}")]
internal class SPCopyMigrationOptionsValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPCopyMigrationOptions);

	protected override string TargetTypeScriptClientFullName => "SP.CopyMigrationOptions";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPCopyMigrationOptions obj = new SPCopyMigrationOptions();
		return (object)(SPCopyMigrationOptions)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPCopyMigrationOptions val = (SPCopyMigrationOptions)((target is SPCopyMigrationOptions) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "AllowSchemaMismatch":
						val.AllowSchemaMismatch = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "AllowSmallerVersionLimitOnDestination":
						val.AllowSmallerVersionLimitOnDestination = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IgnoreVersionHistory":
						val.IgnoreVersionHistory = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "IsMoveMode":
						val.IsMoveMode = DataConverter.ToBoolean(item, proxyContext);
						break;
					case "NameConflictBehavior":
						val.NameConflictBehavior = DataConverter.ToEnum<SPMigrationNameConflictBehavior>(item, proxyContext);
						break;
					}
				}
			}
		}
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPCopyMigrationOptions target = new SPCopyMigrationOptions();
		return (object)(SPCopyMigrationOptions)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCopyMigrationOptions val = (SPCopyMigrationOptions)((target is SPCopyMigrationOptions) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		return propName switch
		{
			"AllowSchemaMismatch" => val.AllowSchemaMismatch, 
			"AllowSmallerVersionLimitOnDestination" => val.AllowSmallerVersionLimitOnDestination, 
			"IgnoreVersionHistory" => val.IgnoreVersionHistory, 
			"IsMoveMode" => val.IsMoveMode, 
			"NameConflictBehavior" => val.NameConflictBehavior, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPCopyMigrationOptions val = (SPCopyMigrationOptions)((target is SPCopyMigrationOptions) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (propValue == null)
		{
			throw new ArgumentNullException("propValue");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowSchemaMismatch":
			val.AllowSchemaMismatch = propValue.ConvertTo<bool>();
			break;
		case "AllowSmallerVersionLimitOnDestination":
			val.AllowSmallerVersionLimitOnDestination = propValue.ConvertTo<bool>();
			break;
		case "IgnoreVersionHistory":
			val.IgnoreVersionHistory = propValue.ConvertTo<bool>();
			break;
		case "IsMoveMode":
			val.IsMoveMode = propValue.ConvertTo<bool>();
			break;
		case "NameConflictBehavior":
			val.NameConflictBehavior = propValue.ConvertTo<SPMigrationNameConflictBehavior>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		SPCopyMigrationOptions val = (SPCopyMigrationOptions)((target is SPCopyMigrationOptions) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("AllowSchemaMismatch");
			DataConverter.WriteBoolean(writer, val.AllowSchemaMismatch, proxyContext);
			writer.WriteName("AllowSmallerVersionLimitOnDestination");
			DataConverter.WriteBoolean(writer, val.AllowSmallerVersionLimitOnDestination, proxyContext);
			writer.WriteName("IgnoreVersionHistory");
			DataConverter.WriteBoolean(writer, val.IgnoreVersionHistory, proxyContext);
			writer.WriteName("IsMoveMode");
			DataConverter.WriteBoolean(writer, val.IsMoveMode, proxyContext);
			writer.WriteName("NameConflictBehavior");
			DataConverter.WriteEnum<SPMigrationNameConflictBehavior>(writer, val.NameConflictBehavior, proxyContext);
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
			Name = "AllowSchemaMismatch",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowSchemaMismatch",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowSmallerVersionLimitOnDestination",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowSmallerVersionLimitOnDestination",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IgnoreVersionHistory",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IgnoreVersionHistory",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsMoveMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsMoveMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NameConflictBehavior",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPMigrationNameConflictBehavior),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPMigrationNameConflictBehavior)0,
			OriginalName = "NameConflictBehavior",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
