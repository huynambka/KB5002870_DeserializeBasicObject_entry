using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ValueTypeConverter(typeof(SharedWithMeViewItemRemovalResult), TargetTypeId = "{418572c1-2347-4190-90bd-30a19a251c11}")]
internal class SharedWithMeViewItemRemovalResultValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SharedWithMeViewItemRemovalResult);

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.SharedWithMeViewItemRemovalResult";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharedWithMeViewItemRemovalResult obj = new SharedWithMeViewItemRemovalResult();
		return (object)(SharedWithMeViewItemRemovalResult)InitFromXml(obj, node, proxyContext);
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SharedWithMeViewItemRemovalResult target = new SharedWithMeViewItemRemovalResult();
		return (object)(SharedWithMeViewItemRemovalResult)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharedWithMeViewItemRemovalResult val = (SharedWithMeViewItemRemovalResult)((target is SharedWithMeViewItemRemovalResult) ? target : null);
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
			"ErrorCode" => val.ErrorCode, 
			"ErrorMessage" => val.ErrorMessage, 
			"Success" => val.Success, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SharedWithMeViewItemRemovalResult val = (SharedWithMeViewItemRemovalResult)((target is SharedWithMeViewItemRemovalResult) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("ErrorCode");
			DataConverter.WriteEnum<RemoveItemsFromSharedWithMeViewErrorCode>(writer, val.ErrorCode, proxyContext);
			writer.WriteName("ErrorMessage");
			DataConverter.WriteString(writer, val.ErrorMessage, proxyContext);
			writer.WriteName("Success");
			DataConverter.WriteBoolean(writer, val.Success, proxyContext);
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
			Name = "ErrorCode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(RemoveItemsFromSharedWithMeViewErrorCode),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(RemoveItemsFromSharedWithMeViewErrorCode)0,
			OriginalName = "ErrorCode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ErrorMessage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ErrorMessage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Success",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Success",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
