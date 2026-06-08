using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebServices;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/publishing/soap/", Name = "CMS Content Area Toolbox Info service", Description = "This web service is designed for FrontPage client to use")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class SharepointPublishingToolboxService : WebService
{
	private class TagInfo
	{
		public string name;

		public string assemblyName;

		public string namespaceName;

		public TagInfo(string name, string assemblyName, string namespaceName)
		{
			this.name = name;
			this.assemblyName = assemblyName;
			this.namespaceName = namespaceName;
		}
	}

	private class TagNameCreator
	{
		private const string CustomTagFormat = "CustomTag_{0}";

		private List<TagInfo> tagList;

		private static TagInfo[] builtInTags = new TagInfo[3]
		{
			new TagInfo("wss", typeof(FormField).Assembly.FullName, typeof(FormField).Namespace),
			new TagInfo("cmsf", typeof(BaseRichFieldType).Assembly.FullName, typeof(BaseRichFieldType).Namespace),
			new TagInfo("cmsc", typeof(BaseRichField).Assembly.FullName, typeof(BaseRichField).Namespace)
		};

		public TagInfo GetTag(Type type)
		{
			TagInfo tagInfo = FindTag(type, builtInTags);
			if (tagInfo == null)
			{
				tagInfo = FindTag(type, tagList);
			}
			if (tagInfo == null)
			{
				return CreateNewTag(type);
			}
			return tagInfo;
		}

		private static TagInfo FindTag(Type type, IEnumerable enumerable)
		{
			if (enumerable != null)
			{
				foreach (TagInfo item in enumerable)
				{
					if (string.Equals(type.Assembly.FullName, item.assemblyName, StringComparison.Ordinal) && string.Equals(type.Namespace, item.namespaceName, StringComparison.Ordinal))
					{
						return item;
					}
				}
			}
			return null;
		}

		private TagInfo CreateNewTag(Type type)
		{
			if (tagList == null)
			{
				tagList = new List<TagInfo>();
			}
			string name = string.Format(CultureInfo.InvariantCulture, "CustomTag_{0}", new object[1] { tagList.Count });
			TagInfo tagInfo = new TagInfo(name, type.Assembly.FullName, type.Namespace);
			tagList.Add(tagInfo);
			return tagInfo;
		}
	}

	private IContainer components;

	private static int pageControlspanelTypeIdentifier = 0;

	private static int publishingControlspanelTypeIdentifier = 1;

	private static int contentTypepanelTypeIdentifier = 2;

	public SharepointPublishingToolboxService()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private PanelInfo[] FetchPanelsInformation(string contentTypeId, string cultureName)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(contentTypeId, "contentTypeId");
		CommonUtilities.ConfirmNotNull(cultureName, "cultureName");
		ULS.SendTraceTag(913323369u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SharepointPublishingToolboxService.FetchPanelsInformation({0}, {1})", contentTypeId, cultureName);
		SPUtility.EnsureAuthentication(SPContext.Current.Site.RootWeb);
		CultureInfo culture = new CultureInfo(cultureName);
		SPContentTypeCollection contentTypes = GetContentTypes();
		PanelInfo[] result = new PanelInfo[2]
		{
			GetPageControlsPanelInfo(contentTypes, culture),
			GetContentTypeControlsPanelInfo(contentTypes, contentTypeId, culture)
		};
		ULS.SendTraceTag(913323370u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SharepointPublishingToolboxService.FetchPanelsInformation ends", contentTypeId, cultureName);
		return result;
	}

	[WebMethod]
	public PanelInfo[] FetchPanelsInformationByUrl(string pageLayoutUrl, string cultureName)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNullOrEmptyString(pageLayoutUrl, "pageLayoutUrl");
		CommonUtilities.ConfirmNotNull(cultureName, "cultureName");
		ULS.SendTraceTag(913323371u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SharepointPublishingToolboxService.FetchPanelsInformationByUrl({0}, {1})", pageLayoutUrl, cultureName);
		PanelInfo[] result = null;
		SPSite val = SPContext.Current.Site;
		SPUtility.EnsureAuthentication();
		Uri uri = new Uri(pageLayoutUrl);
		string url = CommonUtilities.ConvertToAbsoluteUrl(uri.PathAndQuery, val);
		SPWeb val2 = null;
		try
		{
			val2 = val.OpenWeb();
			SPFile fileFromUrl = CommonUtilities.GetFileFromUrl(url, val2);
			ContentTypeIdFieldValue contentTypeIdFieldValue;
			string text;
			if (fileFromUrl != null && fileFromUrl.Exists)
			{
				SPListItem item = fileFromUrl.Item;
				SPContentTypeCollection contentTypes = GetContentTypes();
				try
				{
					contentTypeIdFieldValue = (ContentTypeIdFieldValue)item[FieldId.AssociatedContentType];
				}
				catch (ArgumentException)
				{
					SPContentType val3 = item.ContentType;
					while (contentTypes[val3.Id] == null && val3.Parent != null)
					{
						val3 = val3.Parent;
					}
					contentTypeIdFieldValue = new ContentTypeIdFieldValue(val3);
				}
				text = ((object)contentTypeIdFieldValue.Id/*cast due to .constrained prefix*/).ToString();
				SPContentType val4 = GetContentTypes()[contentTypeIdFieldValue.Id];
				if (val4 == null)
				{
					goto IL_0135;
				}
				SPContentTypeId id = val4.Id;
				if (!((SPContentTypeId)(ref id)).IsChildOf(ContentTypeId.Page))
				{
					goto IL_0135;
				}
				result = FetchPanelsInformation(text, cultureName);
			}
			goto end_IL_006a;
			IL_0135:
			CultureInfo culture = new CultureInfo(cultureName);
			string formattedStringEx = Resources.GetFormattedStringEx("ErrorInvalidAssociatedContentTypeId", culture, text, contentTypeIdFieldValue.StoredName, pageLayoutUrl);
			throw new SoapException(formattedStringEx, SoapException.ServerFaultCode);
			end_IL_006a:;
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close();
			}
		}
		ULS.SendTraceTag(913323372u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SharepointPublishingToolboxService.FetchPanelsInformationByUrl ends");
		return result;
	}

	[WebMethod]
	public string[] FetchControlLists(string[] controlListIds, string cultureName)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(cultureName, "cultureName");
		ULS.SendTraceTag(913323373u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SharepointPublishingToolboxService.FetchControlLists(, {0})", cultureName);
		SPUtility.EnsureAuthentication(SPContext.Current.Site.RootWeb);
		CultureInfo culture = new CultureInfo(cultureName);
		CommonUtilities.ConfirmNotNull(controlListIds, "controlListIds");
		SPContentTypeCollection contentTypes = GetContentTypes();
		TagNameCreator tagCreator = new TagNameCreator();
		string[] array = new string[controlListIds.Length];
		SPContentTypeId val = default(SPContentTypeId);
		for (int i = 0; i < controlListIds.Length; i = checked(i + 1))
		{
			string text = controlListIds[i];
			if (text == publishingControlspanelTypeIdentifier.ToString())
			{
				array[i] = "";
			}
			else if (contentTypes != null)
			{
				((SPContentTypeId)(ref val))._002Ector(text);
				SPContentType val2 = contentTypes[val];
				if (val2 == null)
				{
					string formattedStringEx = Resources.GetFormattedStringEx("ErrorContentTypeNotFound", culture, text);
					ULS.SendTraceTag(913323374u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "The content type {0} is not found", text);
					SoapException ex = new SoapException(formattedStringEx, SoapException.ClientFaultCode);
					throw ex;
				}
				array[i] = GetInfoFromCT(val2, contentTypes, tagCreator, culture);
			}
		}
		ULS.SendTraceTag(913323375u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SharepointPublishingToolboxService.GetCustomControlLists ends");
		return array;
	}

	private static ArrayList GetFilteredFields(SPFieldCollection fields, SPFieldCollection referenceFields)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		ArrayList arrayList = new ArrayList();
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			if (!CommonUtilities.DoesFieldExists(referenceFields, val.Id))
			{
				arrayList.Add(val);
			}
		}
		return arrayList;
	}

	internal static ArrayList FilterOutPageFields(SPContentType contentType, SPContentTypeCollection contentTypes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (contentType.Id != ContentTypeId.Page)
		{
			SPContentTypeId id = contentType.Id;
			if (((SPContentTypeId)(ref id)).IsChildOf(ContentTypeId.Page))
			{
				SPContentType val = contentTypes[ContentTypeId.Page];
				return GetFilteredFields(contentType.Fields, val.Fields);
			}
		}
		return new ArrayList((ICollection)contentType.Fields);
	}

	private static string GetInfoFromCT(SPContentType contentType, SPContentTypeCollection contentTypes, TagNameCreator tagCreator, CultureInfo culture)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		StringWriter stringWriter = new StringWriter(new StringBuilder(), CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		try
		{
			xmlTextWriter.WriteStartDocument();
			xmlTextWriter.WriteStartElement("ControlsList");
			TagInfo tagInfo = null;
			TagInfo tagInfo2 = null;
			ArrayList arrayList = FilterOutPageFields(contentType, contentTypes);
			foreach (SPField item in arrayList)
			{
				SPField val = item;
				if (val.Hidden)
				{
					continue;
				}
				Type fieldRenderingControlType = GetFieldRenderingControlType(val);
				tagInfo2 = tagCreator.GetTag(fieldRenderingControlType);
				if (tagInfo != tagInfo2)
				{
					if (tagInfo != null)
					{
						xmlTextWriter.WriteEndElement();
					}
					tagInfo = tagInfo2;
					xmlTextWriter.WriteStartElement("Assembly");
					xmlTextWriter.WriteAttributeString("Name", tagInfo2.assemblyName);
					xmlTextWriter.WriteAttributeString("Namespace", tagInfo2.namespaceName);
					xmlTextWriter.WriteAttributeString("TagPrefix", tagInfo2.name);
				}
				xmlTextWriter.WriteStartElement("Control");
				string title = val.Title;
				string text = val.Id.ToString();
				xmlTextWriter.WriteAttributeString("Name", title);
				xmlTextWriter.WriteAttributeString("Title", val.Title);
				string formattedStringEx = Resources.GetFormattedStringEx("ToolboxControlDescription", culture, val.Title, val.TypeAsString);
				xmlTextWriter.WriteAttributeString("Description", formattedStringEx);
				xmlTextWriter.WriteAttributeString("Template", string.Format(culture, "<{{0}}:{0} FieldName=\"{1}\" runat=\"server\"></{{0}}:{0}>", new object[2] { fieldRenderingControlType.Name, text }));
				xmlTextWriter.WriteEndElement();
			}
			if (tagInfo2 != null)
			{
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndDocument();
			return stringWriter.GetStringBuilder().ToString();
		}
		finally
		{
			xmlTextWriter?.Close();
			stringWriter?.Close();
		}
	}

	internal static Type GetFieldRenderingControlType(SPField field)
	{
		if (field.FieldRenderingControl != null)
		{
			BaseFieldControl fieldRenderingControl = field.FieldRenderingControl;
			if (((object)fieldRenderingControl).GetType().Equals(typeof(RichTextField)))
			{
				return typeof(NoteField);
			}
			return ((object)fieldRenderingControl).GetType();
		}
		return typeof(FormField);
	}

	private PanelInfo GetContentTypeControlsPanelInfo(SPContentTypeCollection contentTypes, string contentTypeIdString, CultureInfo culture)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeIdString);
		SPContentType val2 = contentTypes[val];
		PanelInfo panelInfo = default(PanelInfo);
		return new PanelInfo
		{
			displayName = Resources.GetFormattedStringEx("ToolboxPanelNameContentTypeControls", culture, val2.Name),
			controlListId = contentTypeIdString,
			panelTypeIdentifier = contentTypepanelTypeIdentifier
		};
	}

	private PanelInfo GetPageControlsPanelInfo(SPContentTypeCollection contentTypes, CultureInfo culture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = contentTypes[ContentTypeId.Page];
		PanelInfo panelInfo = default(PanelInfo);
		return new PanelInfo
		{
			displayName = Resources.GetStringEx("ToolboxPanelNamePageControls", culture),
			controlListId = ((object)val.Id/*cast due to .constrained prefix*/).ToString(),
			panelTypeIdentifier = pageControlspanelTypeIdentifier
		};
	}

	private SPContentTypeCollection GetContentTypes()
	{
		return SPContext.Current.Site.RootWeb.ContentTypes;
	}
}
