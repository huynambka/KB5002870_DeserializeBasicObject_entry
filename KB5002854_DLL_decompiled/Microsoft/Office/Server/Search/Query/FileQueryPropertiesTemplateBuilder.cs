using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query;

internal class FileQueryPropertiesTemplateBuilder : IQueryPropertiesTemplateBuilder
{
	private Uri uri;

	private bool? hasAccess;

	private QueryPropertiesTemplate queryPropertiesTemplate;

	public static readonly string UriScheme = "spfile";

	private string ListLocation = "/QueryPropertiesTemplate";

	public FileQueryPropertiesTemplateBuilder(Uri uri)
	{
		this.uri = uri;
	}

	private void init()
	{
		if (!hasAccess.HasValue)
		{
			hasAccess = false;
			SPWeb web = SPContext.Current.Web;
			SPListItem listItem = web.GetListItem(web.Url + ListLocation + uri.AbsolutePath);
			if (listItem != null && ((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)65536))
			{
				Stream stream = listItem.File.OpenBinaryStream();
				DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(QueryPropertiesTemplate));
				queryPropertiesTemplate = (QueryPropertiesTemplate)dataContractSerializer.ReadObject(stream);
				hasAccess = true;
			}
		}
	}

	void IQueryPropertiesTemplateBuilder.CheckPermissions()
	{
		init();
		if (!hasAccess.Value)
		{
			throw new SearchQueryException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Query_NoRightsToCreateQueryPropertiesTemplateFromUrlFormat), new object[2] { "The current user does not have permissions to create a QueryProperties template from &quot;{0}&quot;.", uri }));
		}
	}

	QueryPropertiesTemplate IQueryPropertiesTemplateBuilder.BuildTemplate()
	{
		init();
		return queryPropertiesTemplate;
	}
}
