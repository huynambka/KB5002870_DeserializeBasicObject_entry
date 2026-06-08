using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ClientWebPartProperty
{
	[Flags]
	private enum ClientWebPartPropertyFlag
	{
		None = 0,
		ValueSet = 1,
		NeedToFetchMetadata = 2
	}

	private string m_name;

	private string m_value;

	private SPClientWebPartElement.ClientWebPartPropertyMetadata m_clientPropertyMetadata;

	private ClientWebPart m_clientWebPart;

	private ClientWebPartPropertyFlag m_clientWebPartPropertyFlags;

	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			if (m_name != null || m_clientPropertyMetadata != null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_TryingTChangePropertyName", Name));
			}
			m_name = value;
		}
	}

	public string Value
	{
		get
		{
			string result = m_value;
			if (!m_clientWebPartPropertyFlags.HasFlag(ClientWebPartPropertyFlag.ValueSet) && m_clientPropertyMetadata != null)
			{
				result = m_clientPropertyMetadata.DefaultValue;
			}
			return result;
		}
		set
		{
			if (m_clientPropertyMetadata != null)
			{
				TestIfValidValue(value);
			}
			m_value = value;
			m_clientWebPartPropertyFlags |= ClientWebPartPropertyFlag.ValueSet;
		}
	}

	internal SPClientWebPartElement.ClientWebPartPropertyMetadata PropertyMetadata => m_clientPropertyMetadata;

	internal bool IsSensitive => m_clientPropertyMetadata.PersonalizableIsSensitive;

	internal PersonalizationScope Scope => m_clientPropertyMetadata.PersonalizationScope;

	internal bool ManagedLinkFixup => m_clientPropertyMetadata.ManagedLinkFixup;

	internal bool ManagedLinkConvertServerLinksToRelative => m_clientPropertyMetadata.ManagedLinkConvertServerLinksToRelative;

	internal bool Multilingual => m_clientPropertyMetadata.Multilingual;

	internal bool RequiresDesignerPermission => m_clientPropertyMetadata.RequiresDesignerPermission;

	internal bool WebBrowsable => m_clientPropertyMetadata.WebBrowsable;

	internal string WebDisplayName => m_clientPropertyMetadata.WebDisplayName;

	internal string WebCategory => m_clientPropertyMetadata.WebCategory;

	internal string WebDescription => m_clientPropertyMetadata.WebDescription;

	internal SPClientWebPartElement.ClientWebPartPropertyType PropertyType => m_clientPropertyMetadata.PropertyType;

	internal string DefaultValue => m_clientPropertyMetadata.DefaultValue;

	public ClientWebPartProperty()
	{
	}

	internal ClientWebPartProperty(ClientWebPart clientWebPart, string name, string value)
	{
		m_clientWebPart = clientWebPart;
		m_name = name;
		m_value = value;
		m_clientWebPartPropertyFlags |= ClientWebPartPropertyFlag.ValueSet;
	}

	internal void SetPropertyMetadata(ClientWebPart clientWebPart, SPClientWebPartElement.ClientWebPartPropertyMetadata metadata)
	{
		m_clientWebPart = clientWebPart;
		m_clientPropertyMetadata = metadata;
	}

	internal bool TestIfCurrentValueValid()
	{
		return TestIfValidValue(Value);
	}

	internal bool TestIfValidValue(string value)
	{
		bool flag = false;
		if (m_clientPropertyMetadata == null || m_clientWebPart == null)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_TryingToValidatePropertyValueWhenNoPropertyData", Name));
		}
		flag = m_clientPropertyMetadata.TestIfPropertyValueValid(value);
		if (!flag)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyValueCannotBeNull", Name, m_clientWebPart.WebPartName));
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyValueIsInvalid", value, Name, m_clientWebPart.WebPartName));
		}
		return flag;
	}

	internal List<SPEditorPartChoicePropertyItem> GetToolPaneChoiceItems()
	{
		List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
		Dictionary<string, string> clientPropertyEnumItems = m_clientPropertyMetadata.GetClientPropertyEnumItems();
		foreach (string key in clientPropertyEnumItems.Keys)
		{
			string displayName = clientPropertyEnumItems[key];
			list.Add(new SPEditorPartChoicePropertyItem(displayName, key));
		}
		return list;
	}
}
