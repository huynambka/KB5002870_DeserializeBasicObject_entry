using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PageLayout
{
	private static readonly string[] MasterExtensions = new string[3] { ".html", ".htm", ".master" };

	private string serverRelativeUrl;

	internal SPListItem baseListItem;

	public string ServerRelativeUrl
	{
		get
		{
			if (serverRelativeUrl == null)
			{
				serverRelativeUrl = ListItem.File.ServerRelativeUrl;
			}
			return serverRelativeUrl;
		}
	}

	public SPFolder Folder => ListItem.Folder;

	public string Name
	{
		get
		{
			return ListItem.Name;
		}
		set
		{
			ListItem[SPBuiltInFieldId.Name] = value;
		}
	}

	public string PreviewImageUrl
	{
		get
		{
			return CommonUtilities.GetUrlFieldValue(ListItem, FieldId.PreviewImage);
		}
		set
		{
			ListItem[FieldId.PreviewImage] = value;
		}
	}

	public SPContentType AssociatedContentType
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			SPContentTypeCollection contentTypes = ListItem.Web.Site.RootWeb.ContentTypes;
			return contentTypes[AssociatedContentTypeId];
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			ContentTypeIdFieldValue contentTypeIdFieldValue = new ContentTypeIdFieldValue(value);
			ListItem[FieldId.AssociatedContentType] = contentTypeIdFieldValue;
		}
	}

	internal SPContentTypeId AssociatedContentTypeId
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			ContentTypeIdFieldValue contentTypeIdFieldValue = (ContentTypeIdFieldValue)ListItem[FieldId.AssociatedContentType];
			if (contentTypeIdFieldValue == null || contentTypeIdFieldValue.IsEmpty)
			{
				return DefaultAssociatedContentTypeId;
			}
			return contentTypeIdFieldValue.Id;
		}
	}

	internal static SPContentTypeId DefaultAssociatedContentTypeId => ContentTypeId.Page;

	internal string[] AssociatedVariations
	{
		get
		{
			string[] array = null;
			string textFieldValue = CommonUtilities.GetTextFieldValue(ListItem, FieldId.AssociatedVariations);
			if (string.IsNullOrEmpty(textFieldValue))
			{
				array = new string[0];
			}
			else
			{
				array = textFieldValue.Split(',');
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					array[i] = array[i].Trim();
				}
			}
			return array;
		}
	}

	public int AnonymousCacheProfileId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			SPFieldLookupValue val = new SPFieldLookupValue(ListItem[FieldId.AnonymousCacheProfile] as string);
			return val.LookupId;
		}
	}

	public int AuthenticatedCacheProfileId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			SPFieldLookupValue val = new SPFieldLookupValue(ListItem[FieldId.AuthenticatedCacheProfile] as string);
			return val.LookupId;
		}
	}

	internal SPFile File => ListItem.File;

	internal string UIDisplayName
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			string url = ListItem.Url;
			if (ListItem.Web.Site.IsSmallBusinessWebsite() && url.IndexOf("Installed Designs", StringComparison.OrdinalIgnoreCase) != -1)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}/", new object[1] { Resources.GetString("InstalledDesignAssetPackageFriendlyName") }));
			}
			else
			{
				int num = url.LastIndexOf('/');
				int length = ListItem.ParentList.RootFolder.Url.Length;
				if (length < num)
				{
					stringBuilder.Append(checked(url.Substring(length + 1, num - length)));
				}
			}
			if (!string.IsNullOrEmpty(Title))
			{
				stringBuilder.Append(Title);
			}
			else
			{
				stringBuilder.Append(Name);
			}
			SPContentType associatedContentType = AssociatedContentType;
			string text = ((associatedContentType == null) ? Resources.GetString("PlaceHolderDisplayNameForInvalidAssociatedContentType") : associatedContentType.Name);
			return Resources.GetFormattedString("PageLayoutUIDisplayNameFormat", text, stringBuilder.ToString());
		}
	}

	internal string MasterPageUIDisplayName => GetMasterPageUIDisplayName(ListItem);

	public SPListItem ListItem => baseListItem;

	public SPUser CreatedBy => CommonUtilities.GetUserFieldValue(ListItem, FieldId.CreatedBy);

	public DateTime CreatedDate
	{
		get
		{
			DateTime minValue = DateTime.MinValue;
			return ((DateTime)ListItem[FieldId.CreatedDate]).ToUniversalTime();
		}
	}

	public string Description
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(ListItem, FieldId.Description);
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			ListItem[FieldId.Description] = value;
		}
	}

	public string Title
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(ListItem, FieldId.Title);
		}
		set
		{
			SetTextField(value, FieldId.Title);
		}
	}

	public PageLayout(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		baseListItem = listItem;
	}

	public void Update()
	{
		((SPItem)ListItem).Update();
	}

	internal static string GetMasterPageUIDisplayName(SPListItem listItem)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string url = listItem.Url;
		SPSite site = listItem.Web.Site;
		if (site.IsSmallBusinessWebsite() && DesignPackageUtilities.IsAssetPartOfInstalledDesigns(url))
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}/", new object[1] { Resources.GetString("InstalledDesignAssetPackageFriendlyName") }));
		}
		else
		{
			int num = url.LastIndexOf('/');
			int length = listItem.ParentList.RootFolder.Url.Length;
			if (length < num)
			{
				stringBuilder.Append(checked(url.Substring(length + 1, num - length)));
			}
		}
		string fileNameWithoutExtension = null;
		CommonUtilities.GetFileNameWithOutExtension(listItem.Name, MasterExtensions, out fileNameWithoutExtension);
		stringBuilder.Append(fileNameWithoutExtension);
		return stringBuilder.ToString();
	}

	internal void SetTextField(string newValue, Guid fieldId)
	{
		if (newValue == null)
		{
			newValue = string.Empty;
		}
		ListItem[fieldId] = newValue;
	}
}
