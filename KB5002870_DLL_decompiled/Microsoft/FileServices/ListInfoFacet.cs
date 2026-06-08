using System;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "listInfo", RequiredRight = ResourceRight.None, ServerTypeId = "09FF23D2-E0E2-4E60-A886-F5C66199BC3E", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class ListInfoFacet
{
	private bool? m_contentTypesEnabled;

	private bool? m_hidden;

	[ClientCallableProperty(Name = "contentTypesEnabled", RequiredRight = ResourceRight.None)]
	public bool ContentTypesEnabled
	{
		get
		{
			return m_contentTypesEnabled == true;
		}
		set
		{
			m_contentTypesEnabled = value;
		}
	}

	[ClientCallableProperty(Name = "hidden", RequiredRight = ResourceRight.None)]
	public bool Hidden
	{
		get
		{
			return m_hidden == true;
		}
		set
		{
			m_hidden = value;
		}
	}

	[ClientCallableProperty(Name = "template", RequiredRight = ResourceRight.None)]
	public string Template { get; set; }

	[ClientCallableProperty(Name = "type", RequiredRight = ResourceRight.None)]
	public string Type { get; set; }

	internal bool ContentTypesEnabledSpecified => m_contentTypesEnabled.HasValue;

	internal bool HiddenSpecified => m_hidden.HasValue;

	public ListInfoFacet()
	{
	}

	public ListInfoFacet(ISPListWrapper spListWrapper)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (spListWrapper == null)
		{
			throw new ArgumentNullException("spListWrapper");
		}
		m_contentTypesEnabled = spListWrapper.ContentTypesEnabled;
		m_hidden = spListWrapper.Hidden;
		Template = FileServiceHelper.ToLowerCamelCase(((object)spListWrapper.BaseTemplate).ToString());
		Type = FileServiceHelper.ToLowerCamelCase(((object)spListWrapper.BaseType).ToString());
	}
}
