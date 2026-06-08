using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "0e9caf37-f6c7-40a9-9264-134a99bc0895", ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful), DeleteMethodClientName = "DeleteObject", FactoryType = typeof(EntityLinkObjectFactory), ObjectIdentityPropertyName = "ObjectId", ObjectUrlPathPropertyName = "UrlPath", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/EntityLinks('EntityLink.Id')")]
public class EntityLink : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/EntityLinks('EntityLink.Id')";

	private Uri _urlPath;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(4)
	{
		{ "PROPERTY_TYPE", "EntityLinkType" },
		{ "PROPERTY_VALUE", "Url" },
		{ "CREATED_DATE", "Created" },
		{ "ENTITY_LINK_LABEL", "Label" }
	});

	internal EntityLinksDataSet.EntityLinksRow EntityLinkRow { get; set; }

	internal EntityLinksCollection Collection { get; set; }

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Collection.ObjectId, Id);

	internal Uri UrlPath
	{
		get
		{
			if (_urlPath == null)
			{
				_urlPath = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { Collection.UrlPath, base.ClientId }), UriKind.Relative);
			}
			return _urlPath;
		}
	}

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public EntityLinks.EntityLinkType EntityLinkType => (EntityLinks.EntityLinkType)EntityLinkRow.PROPERTY_TYPE;

	[ClientCallableProperty]
	public string Url => EntityLinkRow.PROPERTY_VALUE;

	[ClientCallableProperty]
	public DateTime Created
	{
		get
		{
			if (!EntityLinkRow.IsCREATED_DATENull())
			{
				return EntityLinkRow.CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public string Label
	{
		get
		{
			if (!EntityLinkRow.IsENTITY_LINK_LABELNull())
			{
				return EntityLinkRow.ENTITY_LINK_LABEL;
			}
			return null;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (Collection.Remove(this))
		{
			Collection.Update();
		}
	}
}
