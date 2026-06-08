using System;
using System.Collections.Generic;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "columnLink", RequiredRight = ResourceRight.None, ServerTypeId = "b1517e3e-ce30-4f0c-8022-e63d061cbbf2", ClientLibraryTargets = ClientLibraryTargets.RESTful, DeleteMethodClientName = "Delete", EntityKeyPropertyNames = "Id", ObjectUrlPathPropertyName = "UrlPath")]
internal class ColumnLink
{
	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None)]
	public string Id { get; set; }

	[ClientCallableProperty(Name = "name", RequiredRight = ResourceRight.None)]
	public string Name { get; set; }

	public Uri UrlPath { get; private set; }

	internal ContentType ContentType { get; private set; }

	internal ISPFieldLinkWrapper FieldLinkWrapper { get; private set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ColumnLink()
	{
	}

	public ColumnLink(IDictionary<string, IClientValue> values)
		: this(new DictionaryAdapter<string, IClientValue, object>(values))
	{
	}

	public ColumnLink(IDictionary<string, object> values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		Id = FileServiceHelper.GetValueOrNull<string>(values, "id");
		Name = FileServiceHelper.GetValueOrNull<string>(values, "name");
	}

	public ColumnLink(ContentType contentType, ISPFieldLinkWrapper fieldLinkWrapper)
	{
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		if (fieldLinkWrapper == null)
		{
			throw new ArgumentNullException("fieldLinkWrapper");
		}
		Id = fieldLinkWrapper.Id.ToString();
		Name = fieldLinkWrapper.Name;
		if (contentType.UrlPath != null)
		{
			UrlPath = new Uri(SPUrlUtility.CombineUrl(new string[3]
			{
				contentType.UrlPath.OriginalString,
				"columnLinks",
				Id
			}), UriKind.Relative);
		}
		ContentType = contentType;
		FieldLinkWrapper = fieldLinkWrapper;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public void Delete()
	{
		ContentType.ContentTypeWrapper.DeleteFieldLink(FieldLinkWrapper);
		ContentType.ContentTypeWrapper.Update();
	}
}
