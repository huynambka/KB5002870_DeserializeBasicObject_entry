using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ContentType", ServerTypeId = "{91b5bd2d-e133-486f-b727-197ce5eb2c0d}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "StringId", PatchUpdateMethodClientName = "RestUpdate", PutUpdateMethodClientName = "RestUpdate", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPContentType
{
	internal delegate void CodeToPushDownChangesToDerivedCT(SPContentType ct);

	internal delegate void CodeToPushDownChangesToListCTs(SPContentTypeCollection cts, IEnumerable<SPContentTypeId> cids, bool throwOnSealedOrReadOnly);

	internal const string s_strSharePointNamespace = "http://schemas.microsoft.com/sharepoint/v3";

	private const string s_strFormNamespace = "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms";

	private const string s_strFormUrlNamespace = "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url";

	internal const int MaxGroupLength = 128;

	private SPContentTypeId m_id = SPContentTypeId.Root;

	private string m_strName = string.Empty;

	private string m_strDesc = string.Empty;

	private string m_strGroup = string.Empty;

	private string m_strJSLink = string.Empty;

	private SPFieldLinkCollection m_fldlnks;

	private SPContentTypeWorkflowAssociationCollection m_wac;

	private SPEventReceiverDefinitionCollection m_erdc;

	private string m_strTemplate = string.Empty;

	private string m_strNewDocumentControl = string.Empty;

	private bool m_bRequireClientRenderingOnNew = true;

	private SPResourcePath m_strFolder = SPResourcePath.EmptyPath;

	private SPResourcePath m_strScope = SPResourcePath.EmptyPath;

	private string m_strProgId = string.Empty;

	private bool m_bKeepResourceIfNewer;

	private SPFolder m_folder;

	private SPWeb m_web;

	private SPList m_list;

	private bool m_bDefault;

	private SPXmlDocumentCollection m_xdcol;

	private SPContentTypeCollection m_cts;

	private SPContentType m_ctParent;

	private byte m_bNextChild;

	private SPFieldCollection m_flds;

	private bool m_bLoading;

	private SPChangeMonitor m_cm;

	private bool m_Pushingdown;

	private bool m_upgrading;

	private bool m_bWebNeedClosing;

	private bool m_bSealed;

	private bool m_bSealedOld;

	private bool m_eventReceiversChanged;

	private int m_iVer;

	private bool m_bLinkedDocTmpl;

	private bool m_bEmptyDocTmpl;

	private bool m_bRenamed;

	private string m_strNewForm;

	private string m_strDispForm;

	private string m_strEditForm;

	private string m_strNewUrl;

	private string m_strDispUrl;

	private string m_strEditUrl;

	private string m_strMobileNewUrl;

	private string m_strMobileDispUrl;

	private string m_strMobileEditUrl;

	private bool m_bReadOnly;

	private bool m_bReadOnlyOld;

	private SPLocalizationCollection m_locs;

	private string m_strXmlNonLocalized = string.Empty;

	private bool m_bNotLocalized;

	private bool m_bHasLocs;

	private Guid m_featureId = Guid.Empty;

	private Guid m_solutionId = Guid.Empty;

	private bool m_bHidden;

	private SPUserResource m_nameResource;

	private SPUserResource m_descriptionResource;

	private static readonly char[] s_rgchInvalid = new char[16]
	{
		'\\', '/', ':', '*', '?', '"', '#', '%', '<', '>',
		'{', '}', '|', '\t', '~', '&'
	};

	private SPResourcePath m_resourceFolderServerRelativeUrl;

	private static readonly char[] s_rgchSlash = new char[1] { '/' };

	private SPContentType m_parent_client;

	internal bool WebNeedClosing
	{
		get
		{
			return m_bWebNeedClosing;
		}
		set
		{
			m_bWebNeedClosing = value;
		}
	}

	internal bool PushingDown
	{
		get
		{
			return m_Pushingdown;
		}
		set
		{
			m_Pushingdown = value;
		}
	}

	internal bool Upgrading
	{
		get
		{
			return m_upgrading;
		}
		set
		{
			m_upgrading = value;
		}
	}

	[ClientCallable]
	public bool Sealed
	{
		get
		{
			return m_bSealed;
		}
		set
		{
			if (!Web.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			SetSealed(value);
		}
	}

	public int Version => m_iVer;

	[ClientCallable]
	public string DisplayFormTemplateName
	{
		get
		{
			if (m_strDispForm == null)
			{
				ReadFormTemplates();
			}
			return m_strDispForm;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strDispForm, value, MethodBase.GetCurrentMethod());
			}
			m_strDispForm = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string EditFormTemplateName
	{
		get
		{
			if (m_strEditForm == null)
			{
				ReadFormTemplates();
			}
			return m_strEditForm;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strEditForm, value, MethodBase.GetCurrentMethod());
			}
			m_strEditForm = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string NewFormTemplateName
	{
		get
		{
			if (m_strNewForm == null)
			{
				ReadFormTemplates();
			}
			return m_strNewForm;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strNewForm, value, MethodBase.GetCurrentMethod());
			}
			m_strNewForm = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string NewFormUrl
	{
		get
		{
			if (m_strNewUrl == null)
			{
				ReadFormUrls();
			}
			return m_strNewUrl;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strNewUrl, value, MethodBase.GetCurrentMethod());
			}
			m_strNewUrl = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string MobileNewFormUrl
	{
		get
		{
			if (m_strMobileNewUrl == null)
			{
				ReadFormUrls();
			}
			return m_strMobileNewUrl;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strMobileNewUrl, value, MethodBase.GetCurrentMethod());
			}
			m_strMobileNewUrl = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string EditFormUrl
	{
		get
		{
			if (m_strEditUrl == null)
			{
				ReadFormUrls();
			}
			return m_strEditUrl;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strEditUrl, value, MethodBase.GetCurrentMethod());
			}
			m_strEditUrl = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string MobileEditFormUrl
	{
		get
		{
			if (m_strMobileEditUrl == null)
			{
				ReadFormUrls();
			}
			return m_strMobileEditUrl;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strMobileEditUrl, value, MethodBase.GetCurrentMethod());
			}
			m_strMobileEditUrl = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string DisplayFormUrl
	{
		get
		{
			if (m_strDispUrl == null)
			{
				ReadFormUrls();
			}
			return m_strDispUrl;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strDispUrl, value, MethodBase.GetCurrentMethod());
			}
			m_strDispUrl = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string MobileDisplayFormUrl
	{
		get
		{
			if (m_strMobileDispUrl == null)
			{
				ReadFormUrls();
			}
			return m_strMobileDispUrl;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strMobileDispUrl, value, MethodBase.GetCurrentMethod());
			}
			m_strMobileDispUrl = value;
			OnChanged(ce);
		}
	}

	[ClientCallableProperty]
	public SPContentTypeId Id => m_id;

	[ClientCallableProperty]
	internal string StringId
	{
		get
		{
			_ = Id;
			return Id.ToString();
		}
	}

	internal string CanonicalId => SPObjectFactory.GetContentTypeCanonicalId(this);

	[ClientCallable]
	public bool ReadOnly
	{
		get
		{
			return m_bReadOnly;
		}
		set
		{
			if (m_bReadOnly != value)
			{
				SetReadOnly(value);
			}
		}
	}

	internal bool ReadOnlyOld => m_bReadOnlyOld;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Name
	{
		get
		{
			string text = null;
			if (CultureInfo.CurrentUICulture.LCID == Web.UICulture.LCID || NameResource == null)
			{
				return NameLocalized;
			}
			return NameResource.Value;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value == m_strName)
			{
				return;
			}
			ValidateNameWithResource(value, out var strLocalized);
			if (SPUtility.StsCompareStrings(Name, strLocalized))
			{
				return;
			}
			if (Localized && NameResource != null)
			{
				NameResource.Value = value;
			}
			string text;
			if (CultureInfo.CurrentUICulture.LCID == Web.UICulture.LCID || m_bLoading || !Localized)
			{
				if (Collection != null && m_strName.Length > 0)
				{
					if (Collection[value] != null)
					{
						ULS.SendTraceTag(2408522u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type name. ID:{0}; Original name:{1}; Original localized name: {2}; New name:{3}; New localized name: {4}.", Id, m_strName, Name, value, strLocalized));
						throw new SPException(SPResource.GetString("DuplicateContentTypeName", value));
					}
					if (strLocalized != null && Collection[strLocalized] != null)
					{
						ULS.SendTraceTag(2408523u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type name. ID:{0}; Original name:{1}; Original localized name: {2}; New name:{3}; New localized name: {4}.", Id, m_strName, Name, value, strLocalized));
						throw new SPException(SPResource.GetString("DuplicateContentTypeName", strLocalized));
					}
					Collection.Rename(this, m_strName, value);
				}
				text = value;
			}
			else
			{
				text = NameLocalized;
			}
			if (m_strName.Length > 0)
			{
				m_bRenamed = true;
			}
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.UpdateNoPush, m_strName, text, MethodBase.GetCurrentMethod());
			}
			m_strName = text;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public SPUserResource NameResource
	{
		get
		{
			if (m_nameResource == null)
			{
				string strName = m_strName;
				if (List != null)
				{
					if (CultureInfo.CurrentUICulture.LCID != Web.UICulture.LCID && (string.IsNullOrEmpty(strName) || !strName.StartsWith("$Resources", StringComparison.Ordinal)))
					{
						m_nameResource = List.UserResources["_CTName" + Id.ToString()];
					}
					if (m_nameResource == null)
					{
						m_nameResource = new SPUserResource("_CTName" + Id.ToString(), NameLocalized, SPResourceType.SingleLine, List, strName, Web.UICulture);
					}
				}
				else if (Web != null)
				{
					if (CultureInfo.CurrentUICulture.LCID != Web.UICulture.LCID && (string.IsNullOrEmpty(strName) || !strName.StartsWith("$Resources", StringComparison.Ordinal)))
					{
						m_nameResource = Web.UserResources["_CTName" + Id.ToString()];
					}
					if (m_nameResource == null)
					{
						m_nameResource = new SPUserResource("_CTName" + Id.ToString(), NameLocalized, SPResourceType.SingleLine, Web, strName, Web.UICulture);
					}
				}
			}
			return m_nameResource;
		}
	}

	internal string NameLocalized
	{
		get
		{
			string text = m_strName;
			if (!string.IsNullOrEmpty(text) && SPLocalizationCollection.HasLocalizations(text))
			{
				text = Localize(text, Web.LanguageCulture);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = StringId;
				if (text == null)
				{
					text = string.Empty;
				}
			}
			return text;
		}
	}

	public Guid FeatureId
	{
		get
		{
			return m_featureId;
		}
		internal set
		{
			m_featureId = value;
		}
	}

	internal Guid SolutionId
	{
		get
		{
			return m_solutionId;
		}
		set
		{
			m_solutionId = value;
		}
	}

	internal string ProgId => m_strProgId;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Description
	{
		get
		{
			string text = null;
			if (CultureInfo.CurrentUICulture.LCID == Web.UICulture.LCID || DescriptionResource == null)
			{
				return DescriptionLocalized;
			}
			return DescriptionResource.Value;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (Localized && DescriptionResource != null)
			{
				DescriptionResource.Value = value;
			}
			string text = ((CultureInfo.CurrentUICulture.LCID != Web.UICulture.LCID && !m_bLoading && Localized) ? DescriptionLocalized : value);
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.UpdateNoPush, m_strDesc, text, MethodBase.GetCurrentMethod());
			}
			m_strDesc = text;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string JSLink
	{
		get
		{
			return m_strJSLink;
		}
		set
		{
			if (Web == null || SPWebPartManager.CanUserScript(Web))
			{
				string text = (string.IsNullOrEmpty(value) ? string.Empty : value);
				SPChangeEntry ce = null;
				if (!m_bLoading)
				{
					ce = new SPChangeEntry(SPChangeAction.UpdateNoPush, m_strJSLink, text, MethodBase.GetCurrentMethod());
				}
				m_strJSLink = text;
				OnChanged(ce);
			}
			else
			{
				ULS.SendTraceTag(9200709u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to Set SPContentType.JSLink for ContentType {0} in Web {1}", Id, Web.Url);
			}
		}
	}

	[ClientCallable]
	public SPUserResource DescriptionResource
	{
		get
		{
			if (m_descriptionResource == null)
			{
				string strDesc = m_strDesc;
				if (List != null)
				{
					if (CultureInfo.CurrentUICulture.LCID != Web.UICulture.LCID && (string.IsNullOrEmpty(strDesc) || !strDesc.StartsWith("$Resources", StringComparison.Ordinal)))
					{
						m_descriptionResource = List.UserResources["_CTDesc" + Id.ToString()];
					}
					if (m_descriptionResource == null)
					{
						m_descriptionResource = new SPUserResource("_CTDesc" + Id.ToString(), DescriptionLocalized, SPResourceType.MultiLine, List, strDesc, Web.UICulture);
					}
				}
				else if (Web != null)
				{
					if (CultureInfo.CurrentUICulture.LCID != Web.UICulture.LCID && (string.IsNullOrEmpty(strDesc) || !strDesc.StartsWith("$Resources", StringComparison.Ordinal)))
					{
						m_descriptionResource = Web.UserResources["_CTDesc" + Id.ToString()];
					}
					if (m_descriptionResource == null)
					{
						m_descriptionResource = new SPUserResource("_CTDesc" + Id.ToString(), DescriptionLocalized, SPResourceType.MultiLine, Web, strDesc, Web.UICulture);
					}
				}
			}
			return m_descriptionResource;
		}
	}

	private string DescriptionLocalized
	{
		get
		{
			string text = m_strDesc;
			if (!string.IsNullOrEmpty(text) && SPLocalizationCollection.HasLocalizations(text))
			{
				text = Localize(text, Web.LanguageCulture);
			}
			return text;
		}
	}

	[ClientCallable]
	public bool Hidden
	{
		get
		{
			return m_bHidden;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.UpdateNoPush, m_bHidden, value, MethodBase.GetCurrentMethod());
			}
			m_bHidden = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public string Scope => SPResourcePath.ToDecodedUrl(ScopePath);

	internal SPResourcePath ScopePath
	{
		get
		{
			if (m_strScope.DecodedUrl.Length == 0)
			{
				m_strScope = GetScope(List, Web);
			}
			return SPResourcePath.Concat(SPResourcePath.DirectorySeparator, m_strScope);
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	public string Group
	{
		get
		{
			string text = m_strGroup;
			if (string.IsNullOrEmpty(text))
			{
				text = "$Resources:core,CustomContentTypesGroup";
			}
			if (SPLocalizationCollection.HasLocalizations(text))
			{
				text = Localize(text, CultureInfo.CurrentUICulture);
			}
			return text;
		}
		set
		{
			if (value == null)
			{
				value = "$Resources:core,CustomContentTypesGroup";
			}
			value = value.Trim();
			if (value.Length == 0)
			{
				throw new SPException(SPResource.GetString("GroupCantBeEmpty"));
			}
			if (value.Length > 128)
			{
				throw new SPException(SPResource.GetString("StringValueTooLong", 128));
			}
			if (!value.Equals(m_strGroup, StringComparison.Ordinal))
			{
				SPChangeEntry ce = null;
				bool flag = !string.IsNullOrEmpty(m_strGroup);
				if (flag && !m_bLoading)
				{
					ce = new SPChangeEntry(SPChangeAction.Update, m_strGroup, value, MethodBase.GetCurrentMethod());
				}
				m_strGroup = value;
				if (flag)
				{
					OnChanged(ce);
				}
			}
		}
	}

	[Child(typeof(SPFieldLinkCollection))]
	[ClientCallable]
	public SPFieldLinkCollection FieldLinks => m_fldlnks;

	[Child(typeof(SPContentTypeWorkflowAssociationCollection))]
	[ClientCallable]
	public SPWorkflowAssociationCollection WorkflowAssociations
	{
		get
		{
			if (m_wac == null)
			{
				m_wac = new SPContentTypeWorkflowAssociationCollection(this);
				if (Localized)
				{
					m_wac.FetchData();
					if (m_cm != null)
					{
						m_wac.AttachMonitor(m_cm);
					}
				}
			}
			return m_wac;
		}
	}

	[ClientCallable]
	public string DocumentTemplateUrl
	{
		get
		{
			string documentTemplate = DocumentTemplate;
			if (string.IsNullOrEmpty(documentTemplate))
			{
				return string.Empty;
			}
			if (LinkedDocTempUrl(documentTemplate))
			{
				return documentTemplate;
			}
			return string.Concat(ResourceFolderServerRelativeUrl, "/", documentTemplate);
		}
	}

	internal string DocumentTemplateString => m_strTemplate;

	[ClientCallableConstraint(FixedId = "urlconstraint", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either absolute URL, server-relative URL, or relative to the content type resource folder for the content type")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use DocumentTemplatePath instead", ID = "43ca63e3-e573-4b98-877a-f70a14602c26", AlternateNotImplemented = true)]
	public string DocumentTemplate
	{
		get
		{
			if (m_strTemplate.Length == 0 && !m_bEmptyDocTmpl)
			{
				return DocumentTemplateFromDocLib();
			}
			return m_strTemplate;
		}
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130575338, Condition = "List is not found or has been deleted", ErrorType = typeof(SPException), ErrorValue = "Can not find list.")]
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.Length == 0)
			{
				SPChangeEntry ce = null;
				if (!m_bLoading)
				{
					ce = new SPChangeEntry(SPChangeAction.Update, m_strTemplate, value, MethodBase.GetCurrentMethod());
				}
				m_strTemplate = string.Empty;
				m_bEmptyDocTmpl = true;
				OnChanged(ce);
				return;
			}
			if (SPUtility.IsAbsoluteUrl(value))
			{
				value = Web.GetServerRelativeUrlFromUrl(value);
			}
			string newValue = value;
			bool flag = false;
			flag = List == null && SPLocalizationCollection.HasLocalizations(value);
			if (Localized && List == null && flag && Localizations != null)
			{
				Localizations.Localize(value, out value);
			}
			if (!Localized && flag)
			{
				SPChangeEntry ce2 = null;
				if (!m_bLoading)
				{
					ce2 = new SPChangeEntry(SPChangeAction.Update, m_strTemplate, newValue, MethodBase.GetCurrentMethod());
				}
				m_strTemplate = value;
				m_bEmptyDocTmpl = false;
				OnChanged(ce2);
				return;
			}
			SPFile sPFile = null;
			if (m_bDefault)
			{
				if (List != null && List is SPDocumentLibrary)
				{
					SPDocumentLibrary sPDocumentLibrary = List as SPDocumentLibrary;
					string documentTemplateUrl = sPDocumentLibrary.DocumentTemplateUrl;
					if (documentTemplateUrl != value)
					{
						m_bDefault = false;
					}
					else
					{
						string webRelativeUrlFromUrl = Web.GetWebRelativeUrlFromUrl(Scope);
						m_strTemplate = documentTemplateUrl.Substring(webRelativeUrlFromUrl.Length, documentTemplateUrl.Length - webRelativeUrlFromUrl.Length);
						sPFile = sPDocumentLibrary.ParentWeb.GetFile(documentTemplateUrl);
					}
				}
				else
				{
					m_bDefault = false;
				}
			}
			if (!m_bDefault)
			{
				SPChangeEntry ce3 = null;
				if (!m_bLoading)
				{
					ce3 = new SPChangeEntry(SPChangeAction.Update, m_strTemplate, newValue, MethodBase.GetCurrentMethod());
				}
				if (!SPUtility.IsValidLeafName(value))
				{
					m_bLinkedDocTmpl = true;
					if (!LinkedDocTempUrl(value))
					{
						sPFile = Web.GetFile(string.Concat(ResourceFolderServerRelativeUrl, "/", value));
						if (!sPFile.Exists)
						{
							throw new SPException(SPResource.GetString("HTNoFileAccess"));
						}
					}
				}
				else
				{
					sPFile = ResourceFolder.Files[ResourceFolder.Url + "/" + value];
					m_bLinkedDocTmpl = false;
				}
				m_strTemplate = value;
				m_bEmptyDocTmpl = false;
				OnChanged(ce3);
			}
			if (sPFile != null)
			{
				StampContentType(sPFile);
			}
		}
	}

	public string NewDocumentControl
	{
		get
		{
			if (m_strNewDocumentControl == null)
			{
				return string.Empty;
			}
			return m_strNewDocumentControl;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				value = string.Empty;
			}
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strNewDocumentControl, value, MethodBase.GetCurrentMethod());
			}
			m_strNewDocumentControl = value;
			OnChanged(ce);
		}
	}

	public bool RequireClientRenderingOnNew
	{
		get
		{
			return m_bRequireClientRenderingOnNew;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_bRequireClientRenderingOnNew, value, MethodBase.GetCurrentMethod());
			}
			m_bRequireClientRenderingOnNew = value;
			OnChanged(ce);
		}
	}

	internal SPResourcePath FolderPath
	{
		get
		{
			if (m_strFolder.DecodedUrl.Length == 0)
			{
				string text = SPUtility.SanitizeFilenameAndTruncate(Name, string.Empty, SPFile.MaxLeafName + 1, Web.IsPoundPercentLegalInStorePath);
				if (text.Length > SPFile.MaxLeafName)
				{
					throw new SPException(SPResource.GetString("NameTooLong", text, SPFile.MaxLeafName));
				}
				if (List != null && List is SPDocumentLibrary)
				{
					m_strFolder = SPResourcePath.FromDecodedUrl("Forms/" + text);
				}
				else if (List != null)
				{
					m_strFolder = SPResourcePath.FromDecodedUrl(text);
				}
				else
				{
					m_strFolder = SPResourcePath.FromDecodedUrl("_cts/" + text);
				}
				if (!Sealed)
				{
					EnsureNewFolder(Web, (List != null) ? WebRelativeUrlFromList(List) : SPResourcePath.EmptyPath, ref m_strFolder);
				}
			}
			return m_strFolder;
		}
	}

	internal string TemplatePath
	{
		get
		{
			if (m_strTemplate.Length > 0)
			{
				if (m_bDefault || m_bLinkedDocTmpl || (!Localized && SPLocalizationCollection.HasLocalizations(m_strTemplate)))
				{
					return m_strTemplate;
				}
				return SPResourcePath.ToDecodedUrl(m_strFolder) + "/" + m_strTemplate;
			}
			return "";
		}
	}

	private SPResourcePath ResourceFolderServerRelativeUrl
	{
		get
		{
			if (m_resourceFolderServerRelativeUrl == null)
			{
				if (List != null)
				{
					m_resourceFolderServerRelativeUrl = SPUrlUtility.CombineUrl(ScopeFromList(List, bRelative: false), FolderPath);
				}
				else
				{
					m_resourceFolderServerRelativeUrl = SPUrlUtility.CombineUrl(Web.ServerRelativePath, FolderPath);
				}
			}
			return m_resourceFolderServerRelativeUrl;
		}
	}

	public SPFolder ResourceFolder
	{
		get
		{
			if (m_folder == null)
			{
				bool allowUnsafeUpdates = Web.AllowUnsafeUpdates;
				try
				{
					Web.AllowUnsafeUpdates = true;
					m_folder = FolderEnsure(Web, ResourceFolderServerRelativeUrl);
				}
				catch
				{
					Web.AllowUnsafeUpdates = allowUnsafeUpdates;
					throw;
				}
				Web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return m_folder;
		}
	}

	[Child(typeof(SPXmlDocumentCollection))]
	public SPXmlDocumentCollection XmlDocuments
	{
		get
		{
			if (m_xdcol == null)
			{
				m_xdcol = new SPXmlDocumentCollection();
				if (m_cm != null)
				{
					m_xdcol.AttachMonitor(m_cm);
				}
				m_xdcol.Parent = this;
			}
			return m_xdcol;
		}
	}

	internal SPWeb Web
	{
		get
		{
			return m_web;
		}
		set
		{
			m_web = value;
		}
	}

	internal SPList List
	{
		get
		{
			return m_list;
		}
		set
		{
			m_list = value;
		}
	}

	public SPList ParentList => List;

	public SPWeb ParentWeb => Web;

	internal byte NextChildByte
	{
		get
		{
			return m_bNextChild;
		}
		set
		{
			m_bNextChild = value;
		}
	}

	internal bool IsAllowedInContentTypeOrder
	{
		get
		{
			SPContentTypeId parent = Id.Parent;
			if (parent == SPBuiltInContentTypeId.Folder || parent == SPBuiltInContentTypeId.UntypedDocument)
			{
				return false;
			}
			return true;
		}
	}

	[ClientCallable]
	public string SchemaXml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetSchemaXml(sPXmlTextWriter);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	internal XmlNode NodeLocalized
	{
		get
		{
			string text = null;
			XmlNode result = null;
			using (SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer())
			{
				using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
				{
					Serialize(sPXmlTextWriter, needsFields: false, isForDb: false, useParentContentTypeIdForList: false, includeOverwriteAttribute: false, includeVersionAttribute: true, tokenizeTemplatePath: false);
					sPXmlTextWriter.Flush();
				}
				text = sPChunkedStringBuffer.ToString();
			}
			if (!string.IsNullOrEmpty(text))
			{
				XmlDocument xmlDocument = new XmlDocument();
				try
				{
					using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				catch (Exception)
				{
					using XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(text)));
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader2);
				}
				result = xmlDocument.DocumentElement;
			}
			return result;
		}
	}

	internal bool HasLocs
	{
		get
		{
			if (!m_bHasLocs)
			{
				if (m_locs != null)
				{
					return m_locs.Count > 0;
				}
				return false;
			}
			return true;
		}
		set
		{
			m_bHasLocs = value;
		}
	}

	internal SPContentType NotLocalizedContentType
	{
		get
		{
			SPContentType sPContentType = null;
			if (m_strXmlNonLocalized.Length > 0)
			{
				sPContentType = new SPContentType(Id);
				sPContentType.m_bNotLocalized = true;
				sPContentType.m_folder = ResourceFolder;
				sPContentType.m_strFolder = m_strFolder;
				sPContentType.m_bDefault = m_bDefault;
				sPContentType.HasLocs = HasLocs;
				sPContentType.NextChildByte = NextChildByte;
				sPContentType.Web = Web;
				sPContentType.List = List;
				sPContentType.Upgrading = Upgrading;
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_strXmlNonLocalized));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				sPContentType.Load(xmlTextReader);
				sPContentType.m_strTemplate = m_strTemplate;
				sPContentType.m_iVer++;
				if (m_cm != null)
				{
					bool applyAll = !m_Pushingdown;
					sPContentType.m_Pushingdown = true;
					sPContentType.m_locs = m_locs;
					m_cm.ApplyChangesCore(sPContentType, applyAll, null, bFilterInclude: false);
				}
			}
			else
			{
				sPContentType = this;
			}
			return sPContentType;
		}
	}

	internal bool Localized => !m_bNotLocalized;

	public SPContentType Parent
	{
		get
		{
			if (m_ctParent != null)
			{
				return m_ctParent;
			}
			SPContentTypeId parent = Id.Parent;
			while (parent.Length > 0)
			{
				SPContentType sPContentType = Web.AvailableContentTypes[parent];
				if (sPContentType != null)
				{
					return sPContentType;
				}
				parent = parent.Parent;
			}
			return Web.AvailableContentTypes[SPBuiltInContentTypeId.System];
		}
	}

	[ClientCallableProperty(Name = "Parent")]
	internal SPContentType Parent_Client
	{
		get
		{
			if (m_parent_client == null)
			{
				if (Collection == null)
				{
					m_parent_client = Parent;
				}
				else
				{
					SPContentTypeId parent = Id.Parent;
					SPContentType sPContentType = null;
					while (parent.Length > 0)
					{
						SPContentType sPContentType2 = Collection.Web.AvailableContentTypes[parent];
						if (sPContentType2 != null)
						{
							sPContentType = sPContentType2;
							break;
						}
						parent = parent.Parent;
					}
					if (sPContentType == null)
					{
						sPContentType = Collection.Web.AvailableContentTypes[SPBuiltInContentTypeId.System];
					}
					m_parent_client = sPContentType;
				}
			}
			return m_parent_client;
		}
	}

	[ClientCallable]
	public SPFieldCollection Fields
	{
		get
		{
			if (m_flds != null)
			{
				return m_flds;
			}
			using (SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer())
			{
				using SPChunkedStringBuffer sPChunkedStringBuffer2 = new SPChunkedStringBuffer();
				GetFieldsXml(sPChunkedStringBuffer);
				int num = sPChunkedStringBuffer.IndexOf("<Fields>");
				if (num >= 0)
				{
					int num2 = sPChunkedStringBuffer.IndexOf("</Fields>", num + 8);
					if (num2 >= 0)
					{
						sPChunkedStringBuffer2.Append(sPChunkedStringBuffer, num, num2 - num + 9);
					}
				}
				else
				{
					int num3 = sPChunkedStringBuffer.IndexOf("<Fields/>");
					if (num3 == -1)
					{
						sPChunkedStringBuffer2.Append(sPChunkedStringBuffer);
					}
					else
					{
						sPChunkedStringBuffer2.Append("<Fields/>");
					}
				}
				m_flds = new SPFieldCollection(Web, sPChunkedStringBuffer2);
				m_flds.SetList(List);
				m_flds.FromContentType = true;
				foreach (SPField fld in m_flds)
				{
					SPFieldLink sPFieldLink = FieldLinks[fld.Id];
					if (sPFieldLink != null)
					{
						if (sPFieldLink.ExplicitRequired && sPFieldLink.Required != fld.Required)
						{
							fld.Required = sPFieldLink.Required;
						}
						if (sPFieldLink.ExplicitHidden && sPFieldLink.Hidden != fld.Hidden)
						{
							fld.SetHidden(sPFieldLink.Hidden);
						}
					}
				}
			}
			return m_flds;
		}
	}

	internal SPContentTypeCollection Collection
	{
		get
		{
			return m_cts;
		}
		set
		{
			m_cts = value;
		}
	}

	public SPEventReceiverDefinitionCollection EventReceivers
	{
		get
		{
			if (m_list == null)
			{
				return EventReceiversInternal;
			}
			return null;
		}
	}

	[Child(typeof(SPEventReceiverDefinitionCollection))]
	internal SPEventReceiverDefinitionCollection EventReceiversInternal
	{
		get
		{
			if (m_erdc == null)
			{
				m_erdc = GetEventReceivers();
				if (m_cm != null)
				{
					m_erdc.AttachMonitor(m_cm);
				}
			}
			return m_erdc;
		}
	}

	internal bool EventReceiversChanged
	{
		get
		{
			return m_eventReceiversChanged;
		}
		set
		{
			m_eventReceiversChanged = value;
		}
	}

	internal bool CanBeFileOrFolder => Id.CanBeFileOrFolder;

	internal SPLocalizationCollection Localizations
	{
		get
		{
			if (List != null)
			{
				return null;
			}
			if (m_locs != null && m_locs.Count > 0)
			{
				return m_locs;
			}
			if (HasLocs && m_locs == null && Web != null)
			{
				m_locs = GetLocalizations(Web.LanguageCulture);
			}
			return m_locs;
		}
	}

	internal Guid RootFeatureId
	{
		get
		{
			if (FeatureId != Guid.Empty)
			{
				return FeatureId;
			}
			SPContentTypeId parent = Id.Parent;
			while (parent.Length > 0)
			{
				SPContentType sPContentType = null;
				if (Collection != null)
				{
					sPContentType = Collection[parent];
				}
				if (sPContentType == null)
				{
					sPContentType = Web.AvailableContentTypes[parent];
				}
				if (sPContentType != null && sPContentType.FeatureId != Guid.Empty)
				{
					return sPContentType.FeatureId;
				}
				parent = parent.Parent;
			}
			return Guid.Empty;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string SchemaXmlWithResourceTokens
	{
		get
		{
			return m_strXmlNonLocalized;
		}
		set
		{
			m_strXmlNonLocalized = value;
		}
	}

	internal event EventHandler<SPChangeEntry> Changed;

	private void OnChanged(SPChangeEntry ce)
	{
		if (this.Changed != null && !m_bLoading)
		{
			this.Changed(this, ce);
		}
	}

	internal void AttachMonitor(SPChangeMonitor cm)
	{
		if (m_cm != null)
		{
			DetachMonitor();
		}
		m_cm = cm;
		if (m_cm != null)
		{
			if (m_fldlnks != null)
			{
				m_fldlnks.AttachMonitor(m_cm);
			}
			if (m_wac != null)
			{
				m_wac.AttachMonitor(m_cm);
			}
			if (m_erdc != null)
			{
				m_erdc.AttachMonitor(m_cm);
			}
			if (m_xdcol != null)
			{
				m_xdcol.AttachMonitor(m_cm);
			}
			m_cm.Attach(ref this.Changed);
		}
	}

	internal void DetachMonitor()
	{
		if (m_cm != null)
		{
			m_cm.Detach(ref this.Changed);
		}
		if (m_fldlnks != null)
		{
			m_fldlnks.DetachMonitor();
		}
		if (m_wac != null)
		{
			m_wac.DetachMonitor();
		}
		if (m_erdc != null)
		{
			m_erdc.DetachMonitor();
		}
		if (m_xdcol != null)
		{
			m_xdcol.DetachMonitor();
		}
		m_cm = null;
	}

	[Blank]
	internal SPContentType()
	{
		m_fldlnks = new SPFieldLinkCollection();
		m_fldlnks.Parent = this;
		AttachMonitor(new SPChangeMonitor());
	}

	public SPContentType(SPContentTypeId contentTypeId, SPContentTypeCollection contentTypes, string name)
		: this(contentTypeId, null, contentTypes)
	{
		Initialize(Parent, contentTypes, name);
	}

	internal SPContentType(SPContentTypeId id)
		: this()
	{
		m_id = id;
	}

	private SPContentType(SPContentTypeId contentTypeId, SPContentType parentContentType, SPContentTypeCollection cts)
	{
		if (cts.ReadOnly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		if (SPContentTypeManager.ContentTypesAndFieldActivationPending(cts.Web.Site))
		{
			SPContentTypeManager.TestParentContentTypeDeployment(contentTypeId, cts.Web.Site);
		}
		if (parentContentType == null && contentTypeId.Equals(SPContentTypeId.Empty))
		{
			parentContentType = cts.Web.AvailableContentTypes[SPBuiltInContentTypeId.Item];
		}
		if (parentContentType == null && contentTypeId.Equals(SPContentTypeId.Empty))
		{
			m_id = NewContentTypeId();
		}
		else if (parentContentType == null && !contentTypeId.Equals(SPContentTypeId.Empty))
		{
			SPContentType sPContentType = null;
			try
			{
				SPContentTypeId id = new SPContentTypeId(contentTypeId.Parent.ToString());
				sPContentType = cts.Web.AvailableContentTypes[id];
				if (sPContentType == null)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(947351403u, ULSCat.msoulscat_WSS_General, "ParentContentTypeNotFound", id.ToString());
				}
			}
			catch (ArgumentException)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(947351404u, ULSCat.msoulscat_WSS_General, "ContentTypeIdInvalidFormat", contentTypeId.ToString());
			}
			m_id = contentTypeId;
			m_bNextChild = 1;
			m_ctParent = sPContentType;
		}
		else
		{
			if (parentContentType.List != null)
			{
				throw new ArgumentException();
			}
			if (parentContentType.Collection[parentContentType.Id] == null)
			{
				throw new ArgumentException();
			}
			if (cts.List == null)
			{
				m_id = parentContentType.Id.CreateChild(parentContentType.NextChildByte);
			}
			else
			{
				m_id = parentContentType.Id.CreateChild(0);
				m_flds = parentContentType.Fields;
			}
			if (parentContentType.NextChildByte > 0)
			{
				if (parentContentType.NextChildByte == byte.MaxValue)
				{
					parentContentType.NextChildByte = 0;
				}
				else
				{
					parentContentType.NextChildByte++;
				}
			}
			m_bNextChild = 1;
			m_ctParent = parentContentType;
		}
		m_fldlnks = new SPFieldLinkCollection();
		m_fldlnks.Parent = this;
		AttachMonitor(new SPChangeMonitor());
	}

	private void Initialize(SPContentType parentContentType, SPContentTypeCollection collection, string name)
	{
		Collection = collection;
		List = collection.List;
		Web = collection.Web;
		m_bLoading = true;
		Name = name;
		m_bLoading = false;
		bool flag = false;
		if (parentContentType == null)
		{
			parentContentType = collection.Web.AvailableContentTypes[SPBuiltInContentTypeId.Item];
		}
		if (parentContentType != null)
		{
			string text = parentContentType.Scope.ToLower(CultureInfo.InvariantCulture);
			string text2 = Scope.ToLower(CultureInfo.InvariantCulture);
			if (text.Length > text2.Length || text2.IndexOf(text) < 0 || (text.Length > 1 && text2.Length > text.Length && text2[text.Length] != '/'))
			{
				throw new SPException(SPResource.GetString("ContentTypeOutOfScope"));
			}
		}
		EnsureInheritance();
		if (!m_bLoading)
		{
			m_bLoading = true;
			flag = true;
		}
		if (List == null)
		{
			Group = null;
		}
		if (flag)
		{
			m_bLoading = false;
		}
		string strXmlNonLocalized = parentContentType.m_strXmlNonLocalized;
		if (List == null && strXmlNonLocalized.Length > 0)
		{
			int num = strXmlNonLocalized.IndexOf(">") + 1;
			int num2 = strXmlNonLocalized.IndexOf("<Folder", num);
			if (num > 0)
			{
				if (num2 >= num)
				{
					num2 = strXmlNonLocalized.IndexOf(">", num2) + 1;
					num = num2;
				}
				StringBuilder stringBuilder = new StringBuilder(strXmlNonLocalized.Length);
				int num3 = strXmlNonLocalized.IndexOf("Description=\"", 0, num) + 13;
				int num4 = 0;
				string text3 = string.Empty;
				string text4 = string.Empty;
				if (num3 >= 13)
				{
					num4 = strXmlNonLocalized.IndexOf("\"", num3, num - num3);
					if (num4 > num3)
					{
						text3 = strXmlNonLocalized.Substring(num3, num4 - num3);
					}
				}
				if (!m_bRequireClientRenderingOnNew)
				{
					text4 = " RequireClientRenderingOnNew =\"FALSE\"";
				}
				string text5 = string.Empty;
				if (m_bKeepResourceIfNewer)
				{
					text5 = " PushDownChangedResourceFilesOnly =\"TRUE\"";
				}
				stringBuilder.AppendFormat("<ContentType ID=\"{0}\" Name=\"{1}\" Group=\"$Resources:CustomContentTypesGroup\" Description=\"{2}\" ProgId=\"{3}\" Version=\"{4}\"" + text4 + text5 + "><Folder TargetName=\"{5}\"/>", m_id, name, text3, m_strProgId, 0, SPResourcePath.ToDecodedUrl(m_strFolder));
				stringBuilder.Append(strXmlNonLocalized, num, strXmlNonLocalized.Length - num);
				m_strXmlNonLocalized = stringBuilder.ToString();
			}
		}
		m_fldlnks.Scope = ScopePath;
		m_iVer = 0;
	}

	public SPContentType(SPContentType parentContentType, SPContentTypeCollection collection, string name)
		: this(SPContentTypeId.Empty, parentContentType, collection)
	{
		Initialize(parentContentType, collection, name);
	}

	internal void CloseWebAsNecessary()
	{
		if (WebNeedClosing && m_web != null)
		{
			m_web.Close();
			m_web = null;
		}
	}

	private void SetSealed(bool value)
	{
		SPChangeEntry ce = null;
		if (!m_bLoading)
		{
			ce = new SPChangeEntry(SPChangeAction.Update, m_bSealed, value, MethodBase.GetCurrentMethod());
		}
		if (!m_bSealed)
		{
			m_bSealedOld = m_bSealed;
		}
		m_bSealed = value;
		OnChanged(ce);
	}

	internal void SetVersion(int value)
	{
		m_iVer = value;
	}

	internal void FixFolder(SPResourcePath folder)
	{
		if (m_strFolder.DecodedUrl.Length == 0 || m_strFolder == folder)
		{
			m_strFolder = SPResourcePath.FromDecodedUrl("_cts/" + SPResourcePath.ToDecodedUrl(folder));
		}
	}

	private void ReadFormTemplates()
	{
		string text = XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms"];
		if (text != null)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			bool flag = false;
			xmlTextReader.MoveToContent();
			xmlTextReader.Read();
			while (!flag && xmlTextReader.LocalName != "FormTemplates")
			{
				string localName = xmlTextReader.LocalName;
				string text2 = xmlTextReader.ReadInnerXml();
				switch (localName)
				{
				case "Display":
					if (m_strDispForm == null)
					{
						m_strDispForm = text2;
					}
					break;
				case "Edit":
					if (m_strEditForm == null)
					{
						m_strEditForm = text2;
					}
					break;
				case "New":
					if (m_strNewForm == null)
					{
						m_strNewForm = text2;
					}
					break;
				default:
					flag = true;
					break;
				}
			}
		}
		if (m_strDispForm == null)
		{
			m_strDispForm = string.Empty;
		}
		if (m_strEditForm == null)
		{
			m_strEditForm = string.Empty;
		}
		if (m_strNewForm == null)
		{
			m_strNewForm = string.Empty;
		}
	}

	private void SaveFormTemplates()
	{
		if (DisplayFormTemplateName.Length != 0 || EditFormTemplateName.Length != 0 || NewFormTemplateName.Length != 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("FormTemplates", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
			xmlTextWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
			if (m_strDispForm != null && m_strDispForm.Length > 0)
			{
				xmlTextWriter.WriteElementString("Display", m_strDispForm);
			}
			if (m_strEditForm != null && m_strEditForm.Length > 0)
			{
				xmlTextWriter.WriteElementString("Edit", m_strEditForm);
			}
			if (m_strNewForm != null && m_strNewForm.Length > 0)
			{
				xmlTextWriter.WriteElementString("New", m_strNewForm);
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			string s = stringBuilder.ToString();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			string text = XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms"];
			bool loading = XmlDocuments.SetLoading(bLoading: true);
			if (text != null)
			{
				XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
			}
			XmlDocuments.Add(xmlDocument);
			XmlDocuments.SetLoading(loading);
		}
	}

	private void ReadFormUrls()
	{
		string text = XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url"];
		if (text != null)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			bool flag = false;
			xmlTextReader.MoveToContent();
			xmlTextReader.Read();
			while (!flag && xmlTextReader.LocalName != "FormUrls")
			{
				string localName = xmlTextReader.LocalName;
				string text2 = xmlTextReader.ReadInnerXml();
				switch (localName)
				{
				case "Display":
					if (m_strDispUrl == null)
					{
						m_strDispUrl = Localize(text2, Web.UICulture);
					}
					break;
				case "Edit":
					if (m_strEditUrl == null)
					{
						m_strEditUrl = Localize(text2, Web.UICulture);
					}
					break;
				case "New":
					if (m_strNewUrl == null)
					{
						m_strNewUrl = Localize(text2, Web.UICulture);
					}
					break;
				case "MobileDisplay":
					if (m_strMobileDispUrl == null)
					{
						m_strMobileDispUrl = text2;
					}
					break;
				case "MobileEdit":
					if (m_strMobileEditUrl == null)
					{
						m_strMobileEditUrl = text2;
					}
					break;
				case "MobileNew":
					if (m_strMobileNewUrl == null)
					{
						m_strMobileNewUrl = text2;
					}
					break;
				default:
					flag = true;
					break;
				}
			}
		}
		if (m_strDispUrl == null)
		{
			m_strDispUrl = string.Empty;
		}
		if (m_strEditUrl == null)
		{
			m_strEditUrl = string.Empty;
		}
		if (m_strNewUrl == null)
		{
			m_strNewUrl = string.Empty;
		}
		if (m_strMobileDispUrl == null)
		{
			m_strMobileDispUrl = string.Empty;
		}
		if (m_strMobileEditUrl == null)
		{
			m_strMobileEditUrl = string.Empty;
		}
		if (m_strMobileNewUrl == null)
		{
			m_strMobileNewUrl = string.Empty;
		}
	}

	private void SaveFormUrls()
	{
		string text;
		bool loading;
		if (DisplayFormUrl.Length == 0 && EditFormUrl.Length == 0 && NewFormUrl.Length == 0 && MobileDisplayFormUrl.Length == 0 && MobileEditFormUrl.Length == 0 && MobileNewFormUrl.Length == 0)
		{
			text = XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url"];
			loading = XmlDocuments.SetLoading(bLoading: true);
			if (text != null)
			{
				XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url");
			}
			XmlDocuments.SetLoading(loading);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		xmlTextWriter.WriteStartElement("FormUrls", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url");
		xmlTextWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url");
		if (m_strDispUrl != null && m_strDispUrl.Length > 0)
		{
			xmlTextWriter.WriteElementString("Display", m_strDispUrl);
		}
		if (m_strEditUrl != null && m_strEditUrl.Length > 0)
		{
			xmlTextWriter.WriteElementString("Edit", m_strEditUrl);
		}
		if (m_strNewUrl != null && m_strNewUrl.Length > 0)
		{
			xmlTextWriter.WriteElementString("New", m_strNewUrl);
		}
		if (m_strMobileDispUrl != null && m_strMobileDispUrl.Length > 0)
		{
			xmlTextWriter.WriteElementString("MobileDisplay", m_strMobileDispUrl);
		}
		if (m_strMobileEditUrl != null && m_strMobileEditUrl.Length > 0)
		{
			xmlTextWriter.WriteElementString("MobileEdit", m_strMobileEditUrl);
		}
		if (m_strMobileNewUrl != null && m_strMobileNewUrl.Length > 0)
		{
			xmlTextWriter.WriteElementString("MobileNew", m_strMobileNewUrl);
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
		xmlTextWriter.Close();
		string s = stringBuilder.ToString();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		text = XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url"];
		loading = XmlDocuments.SetLoading(bLoading: true);
		if (text != null)
		{
			XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url");
		}
		XmlDocuments.Add(xmlDocument);
		XmlDocuments.SetLoading(loading);
	}

	private void SetReadOnly(bool value)
	{
		SPChangeEntry ce = null;
		if (!m_bLoading)
		{
			ce = new SPChangeEntry(SPChangeAction.Update, m_bReadOnly, value, MethodBase.GetCurrentMethod());
		}
		if (!m_bReadOnly)
		{
			m_bReadOnlyOld = m_bReadOnly;
		}
		m_bReadOnly = value;
		OnChanged(ce);
	}

	internal void AppendRenameProc(StringBuilder sb)
	{
		if (m_bRenamed)
		{
			sb.AppendFormat(" EXEC proc_RenameListItemContentType '{0}', '{1}', {2}, N'{3}';", List.ParentWeb.Site.ID.ToString("D"), List.ID.ToString("D"), Id.ToString(), Name.Replace("'", "''"));
		}
	}

	public static void ValidateName(string name)
	{
		if (name == null || name.Length == 0)
		{
			throw new SPException(SPResource.GetString("ContentTypeNameEmpty"));
		}
		if (name.IndexOfAny(s_rgchInvalid) > -1 || name[name.Length - 1] == '.' || name.IndexOf("..") != -1 || char.IsWhiteSpace(name, 0) || char.IsWhiteSpace(name, name.Length - 1))
		{
			ULS.SendTraceTag(1664643695u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Invalid Content Type Name: {0}", new object[1] { name }));
			throw new SPInvalidContentTypeNameException(name);
		}
		if (name.Length > SPFile.MaxLeafName)
		{
			throw new SPException(SPResource.GetString("StringValueTooLong", SPFile.MaxLeafName));
		}
	}

	private void ValidateNameWithResource(string strVal, out string strLocalized)
	{
		string strOut = strVal;
		bool flag = SPLocalizationCollection.HasLocalizations(strOut);
		strLocalized = null;
		if (flag && List == null)
		{
			if (Localizations != null)
			{
				Localizations.Localize(strOut, out strOut);
			}
			if (SPLocalizationCollection.HasLocalizations(strOut))
			{
				strOut = Web.Request.LocalizeText(strOut, Web.Language, null, fIsXml: false);
			}
			if (SPLocalizationCollection.HasLocalizations(strOut))
			{
				Guid rootFeatureId = RootFeatureId;
				strOut = Web.Request.LocalizeText(strOut, Web.Language, rootFeatureId.ToString("B"), fIsXml: false);
			}
		}
		strLocalized = strOut;
		ValidateName(strOut);
	}

	internal void SetScope(SPResourcePath strScope)
	{
		m_strScope = strScope;
	}

	internal static SPResourcePath GetScope(SPList list, SPWeb web)
	{
		if (list != null)
		{
			return ScopeFromList(list, bRelative: true);
		}
		return SPUtility.ServerRelativeUrlForStore(web.ServerRelativePath);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	private static SPResourcePath ScopeFromList(SPList list, bool bRelative)
	{
		string text = list.RootFolder.ServerRelativeUrl;
		if (text.Length > 0 && text[0] == '/' && bRelative)
		{
			text = text.Substring(1, text.Length - 1);
		}
		return SPResourcePath.FromDecodedUrl(text);
	}

	internal SPResourcePath WebRelativeUrlFromList(SPList list)
	{
		return Web.GetWebRelativeUrlFromUrl(ScopeFromList(list, bRelative: false), includeQueryString: true, canonicalizeUrl: false);
	}

	[Obsolete("Use WorkflowAssociations.Add() instead")]
	public SPWorkflowAssociation AddWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
	{
		if (SPWorkflowManager.IsLegacyWorkflowDisabled(Web.Site))
		{
			throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled"));
		}
		if (workflowAssociation == null)
		{
			throw new ArgumentNullException();
		}
		if (workflowAssociation.IsDeclarative && !Web.Site.UserDefinedWorkflowsEnabled)
		{
			throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled"));
		}
		if (Id.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationWithTaskContentTypeError"));
		}
		return WorkflowAssociations.Add(workflowAssociation);
	}

	[Obsolete("Use WorkflowAssociations.Remove() instead")]
	public void RemoveWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
	{
		if (workflowAssociation == null)
		{
			throw new ArgumentNullException();
		}
		SPContentTypeWorkflowAssociationCollection sPContentTypeWorkflowAssociationCollection = WorkflowAssociations as SPContentTypeWorkflowAssociationCollection;
		sPContentTypeWorkflowAssociationCollection.RemoveByParentId(workflowAssociation.ParentAssociationId);
	}

	[Obsolete("Use WorkflowAssociations.Update() instead")]
	public void UpdateWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
	{
		if (workflowAssociation == null)
		{
			throw new ArgumentNullException();
		}
		WorkflowAssociations.Update(workflowAssociation);
	}

	public void UpdateWorkflowAssociationsOnChildren()
	{
		UpdateWorkflowAssociationsOnChildren(bGenerateFullChangeList: true);
	}

	public void UpdateWorkflowAssociationsOnChildren(bool bGenerateFullChangeList)
	{
		UpdateWorkflowAssociationsOnChildren(bGenerateFullChangeList, bPushdownDerivedCT: true, bPushdownListCTs: true, bThrowOnSealedOrReadOnly: true);
	}

	public void UpdateWorkflowAssociationsOnChildren(bool bGenerateFullChangeList, bool bPushdownDerivedCT, bool bPushdownListCTs)
	{
		UpdateWorkflowAssociationsOnChildren(bGenerateFullChangeList, bPushdownDerivedCT, bPushdownListCTs, bThrowOnSealedOrReadOnly: false);
	}

	public void UpdateWorkflowAssociationsOnChildren(bool bGenerateFullChangeList, bool bPushdownDerivedCT, bool bPushdownListCTs, bool bThrowOnSealedOrReadOnly)
	{
		if (bGenerateFullChangeList)
		{
			SPContentTypeWorkflowAssociationCollection sPContentTypeWorkflowAssociationCollection = (SPContentTypeWorkflowAssociationCollection)WorkflowAssociations;
			sPContentTypeWorkflowAssociationCollection.GenerateFullChangeList();
		}
		if (m_cm != null)
		{
			CodeToPushDownChangesToDerivedCT derivedCTPushdownCode = null;
			CodeToPushDownChangesToListCTs listDerivedCTsPushdownCode = null;
			if (bPushdownDerivedCT)
			{
				derivedCTPushdownCode = PushDownWorkflowChangesToDerivedCT;
			}
			if (bPushdownListCTs)
			{
				listDerivedCTsPushdownCode = PushDownWorkflowChangesToListCTs;
			}
			PushDownChanges(derivedCTPushdownCode, listDerivedCTsPushdownCode, bThrowOnSealedOrReadOnly, null);
			m_cm.ResetFiltered(typeof(SPContentTypeWorkflowAssociationCollection), bFilterInclude: true);
		}
	}

	private void PushDownWorkflowChangesToDerivedCTCore(SPContentType ct, bool fCloseWebAsNecessary)
	{
		if (ct != null && m_cm != null)
		{
			SPChangeMonitor cm = ct.m_cm;
			ct.DetachMonitor();
			ct.m_Pushingdown = true;
			m_cm.ApplyChangesCore(ct, applyAll: false, typeof(SPContentTypeWorkflowAssociationCollection), bFilterInclude: true);
			ct.m_Pushingdown = false;
			ct.AttachMonitor(cm);
			if (fCloseWebAsNecessary)
			{
				ct.CloseWebAsNecessary();
			}
		}
	}

	private void PushDownWorkflowChangesToDerivedCT(SPContentType ct)
	{
		PushDownWorkflowChangesToDerivedCTCore(ct, fCloseWebAsNecessary: true);
	}

	private void PushDownWorkflowChangesToListCTs(SPContentTypeCollection cts, IEnumerable<SPContentTypeId> cids, bool throwOnSealedOrReadOnly)
	{
		if (cts == null || cids == null)
		{
			return;
		}
		foreach (SPContentTypeId cid in cids)
		{
			PushDownWorkflowChangesToDerivedCTCore(cts[cid], fCloseWebAsNecessary: false);
		}
	}

	private string DocumentTemplateFromDocLib()
	{
		SPDocumentLibrary sPDocumentLibrary = List as SPDocumentLibrary;
		if (Id.IsChildOf(SPBuiltInContentTypeId.Document) && sPDocumentLibrary != null)
		{
			if (string.IsNullOrEmpty(sPDocumentLibrary.DocumentTemplateUrl))
			{
				return string.Empty;
			}
			string serverRelativeUrl = List.ParentWeb.ServerRelativeUrl;
			if (serverRelativeUrl.EndsWith("/"))
			{
				return serverRelativeUrl + sPDocumentLibrary.DocumentTemplateUrl;
			}
			return serverRelativeUrl + "/" + sPDocumentLibrary.DocumentTemplateUrl;
		}
		return string.Empty;
	}

	internal static bool LinkedDocTempUrl(string str)
	{
		if (str != null)
		{
			if (!str.StartsWith("http://") && !str.StartsWith("https://"))
			{
				return str.StartsWith("/");
			}
			return true;
		}
		return false;
	}

	private void StampContentType(SPFile file)
	{
		try
		{
			string text = file.Properties["ContentTypeId"] as string;
			if (Id.ToString() != text)
			{
				file.Properties["ContentTypeId"] = Id.ToString();
				file.Update();
			}
		}
		catch (FileNotFoundException)
		{
		}
		catch (SPException)
		{
		}
	}

	private string GetTokenizedTemplatePath()
	{
		string templatePath = TemplatePath;
		if (List != null)
		{
			return templatePath;
		}
		if (Web == null)
		{
			return templatePath;
		}
		if (!string.IsNullOrEmpty(templatePath) && !SPUtility.IsAbsoluteUrl(templatePath))
		{
			string serverRelativeUrl = Web.ServerRelativeUrl;
			if (string.Compare(serverRelativeUrl, "/", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return templatePath;
			}
			string text = serverRelativeUrl + "/";
			if (SPUtilityInternal.StsCompareStrings(serverRelativeUrl, templatePath))
			{
				return "~site";
			}
			if (SPUtilityInternal.StsCompareStrings(text, templatePath))
			{
				return SPUtility.WebRelativeUrlPrefix;
			}
			if (SPUtility.StsStartsWith(templatePath, text))
			{
				templatePath = templatePath.Substring(serverRelativeUrl.Length);
				return "~site" + templatePath;
			}
		}
		return templatePath;
	}

	internal void SetResourceFolder(SPResourcePath folderPath)
	{
		int num = 0;
		string text = SPResourcePath.ToDecodedUrl(folderPath);
		string path = SPResourcePath.ToDecodedUrl(folderPath);
		if (List != null)
		{
			num = ((List.BaseType != SPBaseType.DocumentLibrary) ? 1 : 2);
			string[] array = folderPath.DecodedUrl.Split(s_rgchSlash);
			if (array.Length > num)
			{
				text = array[array.Length - num];
				for (int num2 = num - 1; num2 > 0; num2--)
				{
					text = text + "/" + array[array.Length - num2];
				}
			}
			path = SPResourcePath.ToDecodedUrl(WebRelativeUrlFromList(List)) + "/" + text;
		}
		SPFolder sPFolder = new SPFolder(Web, SPResourcePath.FromDecodedUrl(path), bServerRel: false, Guid.Empty);
		if (!sPFolder.Exists)
		{
			FolderEnsure(Web, sPFolder.Path);
		}
		m_strFolder = SPResourcePath.FromDecodedUrl(text);
		m_folder = null;
	}

	internal void DeleteFolder()
	{
		SPResourcePath strUrl = ((List == null) ? Web.GetWebRelativeUrlFromUrl(FolderPath, includeQueryString: true, canonicalizeUrl: false) : Web.GetWebRelativeUrlFromUrl(SPUrlUtility.CombineUrl(ScopePath, FolderPath), includeQueryString: true, canonicalizeUrl: false));
		if (m_folder == null)
		{
			m_folder = new SPFolder(Web, strUrl, bServerRel: false, Guid.Empty);
		}
		if (m_folder.Exists)
		{
			if (List != null)
			{
				List.CheckPermissions(SPBasePermissions.ManageLists);
			}
			else
			{
				Web.CheckPermissions(SPBasePermissions.ManageLists);
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				m_folder.Delete();
			}
		}
	}

	private SPFolder FolderEnsure(SPWeb web, SPResourcePath folderPath)
	{
		SPResourcePath webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(folderPath, includeQueryString: true, canonicalizeUrl: false);
		SPFolder sPFolder = new SPFolder(web, webRelativeUrlFromUrl, bServerRel: false, Guid.Empty);
		if (sPFolder.Exists)
		{
			return sPFolder;
		}
		string[] array = webRelativeUrlFromUrl.DecodedUrl.Split(s_rgchSlash);
		string text = string.Empty;
		sPFolder = new SPFolder(web, SPResourcePath.FromDecodedUrl(text), bServerRel: false, Guid.Empty);
		int num = 0;
		for (num = 0; num < array.Length; num++)
		{
			text = ((text.Length <= 0) ? (text + array[num]) : (text + "/" + array[num]));
			SPFolder sPFolder2 = new SPFolder(web, SPResourcePath.FromDecodedUrl(text), bServerRel: false, Guid.Empty);
			if (!sPFolder2.Exists)
			{
				break;
			}
			sPFolder = sPFolder2;
		}
		if (List != null)
		{
			List.CheckPermissions(SPBasePermissions.ManageLists);
		}
		else
		{
			Web.CheckPermissions(SPBasePermissions.ManageLists);
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
		{
			for (; num < array.Length; num++)
			{
				SPFolderCollection sPFolderCollection = new SPFolderCollection(web, sPFolder);
				sPFolder = sPFolderCollection.Add(SPResourcePath.FromDecodedUrl(array[num]), null);
			}
			return sPFolder;
		}
	}

	private void EnsureNewFolder(SPWeb web, SPResourcePath parent, ref SPResourcePath dir)
	{
		SPResourcePath url = ((parent.DecodedUrl.Length > 0) ? SPUrlUtility.CombineUrl(parent, dir) : dir);
		url = web.GetWebRelativeUrlFromUrl(url, includeQueryString: true, canonicalizeUrl: false);
		SPFolder sPFolder = new SPFolder(web, url, bServerRel: false, Guid.Empty);
		if (sPFolder.Exists)
		{
			dir = SPResourcePath.Concat(dir, SPResourcePath.FromDecodedUrl("(" + Id.GetHashCode() + ")"));
			if (dir.DecodedUrl.Length - (dir.DecodedUrl.LastIndexOf("/") + 1) > SPFile.MaxLeafName)
			{
				throw new SPException(SPResource.GetString("NameTooLong", dir.DecodedUrl, SPFile.MaxLeafName));
			}
		}
	}

	private static SPContentTypeId NewContentTypeId()
	{
		Guid guid = Guid.NewGuid();
		return ContentTypeIdFromGuid(guid);
	}

	internal static SPContentTypeId ContentTypeIdFromGuid(Guid guid)
	{
		return SPContentTypeId.Root.CreateChildFromGuid(guid);
	}

	internal static SPContentType BuildDefaultContentType(SPWeb web, SPList list, SPContentTypeCollection contentTypes)
	{
		SPContentType sPContentType = new SPContentType(ContentTypeIdFromGuid(list.ID));
		sPContentType.m_strName = list.TitleResource.GetValueForUICulture(web.UICulture);
		sPContentType.m_strDesc = list.DescriptionResource.GetValueForUICulture(web.UICulture);
		sPContentType.Web = web;
		sPContentType.List = list;
		sPContentType.Collection = contentTypes;
		sPContentType.m_bDefault = true;
		SPFieldLinkCollection fieldLinks = sPContentType.FieldLinks;
		fieldLinks.SetLoading(bLoading: true);
		foreach (SPField field in list.Fields)
		{
			SPFieldLink sPFieldLink = new SPFieldLink(field);
			sPFieldLink.Required = field.Required;
			sPFieldLink.Hidden = field.Hidden;
			sPFieldLink.ReadOnly = field.ReadOnlyField;
			fieldLinks.Add(sPFieldLink);
		}
		fieldLinks.SetLoading(bLoading: false);
		if (list is SPDocumentLibrary)
		{
			SPDocumentLibrary sPDocumentLibrary = list as SPDocumentLibrary;
			try
			{
				string documentTemplateUrl = sPDocumentLibrary.DocumentTemplateUrl;
				string webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(list.RootFolderUrl);
				if (documentTemplateUrl != null && documentTemplateUrl.StartsWith(webRelativeUrlFromUrl))
				{
					sPContentType.m_strTemplate = documentTemplateUrl.Substring(webRelativeUrlFromUrl.Length + 1, documentTemplateUrl.Length - webRelativeUrlFromUrl.Length - 1);
					SPFile file = web.GetFile(webRelativeUrlFromUrl + "/" + sPContentType.m_strTemplate);
					sPContentType.StampContentType(file);
				}
			}
			catch (NullReferenceException)
			{
			}
		}
		return sPContentType;
	}

	[LoadXml]
	internal void Load(XmlReader xrdr)
	{
		Load(xrdr, fMerge: false);
	}

	internal void Load(XmlReader xrdr, bool fMerge)
	{
		LoadWithFieldLinks(xrdr, null, bSyncUpVersion: true, fMerge);
	}

	internal static void SplitSchema(string strXml, out string strXmlCt, out string strXmlFlnks)
	{
		ExtractFieldLinks(strXml, bNeedXmlCt: true, 0, out strXmlCt, out strXmlFlnks);
	}

	internal static void ExtractFieldLinks(string strXml, bool bNeedXmlCt, int iStart, out string strXmlCt, out string strFlnks)
	{
		int num = strXml.IndexOf("<FieldRefs>", iStart);
		int num2 = 0;
		if (num < 0)
		{
			strFlnks = null;
			strXmlCt = null;
			return;
		}
		num2 = strXml.IndexOf("</FieldRefs>", num) + 12;
		int capacity = (bNeedXmlCt ? strXml.Length : (num2 - num + 1024));
		StringBuilder stringBuilder = new StringBuilder(capacity);
		if (bNeedXmlCt)
		{
			stringBuilder.Append(strXml, iStart, num);
			stringBuilder.Append("<FieldRefs/>");
			if (num2 < strXml.Length)
			{
				stringBuilder.Append(strXml, num2, strXml.Length - num2);
			}
			strXmlCt = stringBuilder.ToString();
			stringBuilder.Remove(0, strXmlCt.Length);
		}
		else
		{
			strXmlCt = null;
		}
		stringBuilder.Append(strXml, num, num2 - num);
		strFlnks = stringBuilder.ToString();
	}

	internal void LoadWithFieldLinks(XmlReader xrdr, string strFlnks, bool bSyncUpVersion)
	{
		LoadWithFieldLinks(xrdr, strFlnks, bSyncUpVersion, fMerge: false);
	}

	internal void LoadWithFieldLinks(XmlReader xrdr, string strFlnks, bool bSyncUpVersion, bool fMerge)
	{
		m_bLoading = !fMerge;
		xrdr.MoveToContent();
		if (m_id.Length == 0)
		{
			m_id = new SPContentTypeId(xrdr["ID"]);
		}
		if (xrdr.MoveToAttribute("Name"))
		{
			m_strName = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("FeatureId"))
		{
			m_featureId = new Guid(xrdr.Value);
		}
		if (xrdr.MoveToAttribute("Group"))
		{
			Group = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("Description"))
		{
			if (fMerge)
			{
				Description = xrdr.Value;
			}
			else
			{
				m_strDesc = xrdr.Value;
			}
		}
		if (xrdr.MoveToAttribute("JSLink"))
		{
			m_strJSLink = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("Hidden"))
		{
			Hidden = xrdr.Value == "TRUE";
		}
		if (xrdr.MoveToAttribute("NewDocumentControl"))
		{
			NewDocumentControl = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("RequireClientRenderingOnNew"))
		{
			m_bRequireClientRenderingOnNew = xrdr.Value == "TRUE";
		}
		else
		{
			m_bRequireClientRenderingOnNew = true;
		}
		bool flag = xrdr.MoveToAttribute("Sealed");
		if (fMerge && flag)
		{
			SetSealed(xrdr.Value == "TRUE");
		}
		else
		{
			m_bSealed = flag && xrdr.Value == "TRUE";
			m_bSealedOld = m_bSealed;
		}
		bool flag2 = xrdr.MoveToAttribute("ReadOnly");
		if (fMerge && flag2)
		{
			SetReadOnly(xrdr.Value == "TRUE");
		}
		else
		{
			m_bReadOnly = flag2 && xrdr.Value == "TRUE";
			m_bReadOnlyOld = m_bReadOnly;
		}
		m_bKeepResourceIfNewer = xrdr.MoveToAttribute("PushDownChangedResourceFilesOnly") && xrdr.Value == "TRUE";
		bool flag3 = xrdr.MoveToAttribute("Edited") && xrdr.Value == "TRUE";
		HasLocs = xrdr.MoveToAttribute("Locs") && xrdr.Value == "1";
		if (bSyncUpVersion && xrdr.MoveToAttribute("Version"))
		{
			m_iVer = (int)SPCodeReader.ValueFromString(typeof(int), xrdr.Value);
		}
		if (xrdr.MoveToAttribute("ProgId"))
		{
			m_strProgId = xrdr.Value;
		}
		xrdr.Read();
		while (xrdr.LocalName != "ContentType")
		{
			switch (xrdr.LocalName)
			{
			case "FieldRefs":
			{
				if (!flag3 || List == null)
				{
					if (!xrdr.IsEmptyElement)
					{
						if (fMerge)
						{
							m_fldlnks.Update(xrdr);
						}
						else if (strFlnks != null && strFlnks.Contains("<FieldRef"))
						{
							m_fldlnks.SetXml(strFlnks);
							xrdr.Skip();
						}
						else
						{
							m_fldlnks.SetXml(xrdr.ReadOuterXml());
						}
						continue;
					}
					if (strFlnks != null && strFlnks.Contains("<FieldRef"))
					{
						m_fldlnks.SetXml(strFlnks);
					}
					m_fldlnks.Parent = this;
					break;
				}
				SPFieldLink fldFound = null;
				m_fldlnks.SetLoading(bLoading: true);
				foreach (SPField field in List.Fields)
				{
					if (!m_fldlnks.Exists(field.InternalName, out fldFound))
					{
						SPFieldLink sPFieldLink = new SPFieldLink(field);
						sPFieldLink.SetLoading(bLoading: true);
						sPFieldLink.Required = field.Required;
						sPFieldLink.Hidden = field.Hidden;
						m_fldlnks.Add(sPFieldLink);
						sPFieldLink.SetLoading(bLoading: false);
					}
				}
				xrdr.Skip();
				m_fldlnks.SetLoading(bLoading: false);
				continue;
			}
			case "Folder":
				if (xrdr.MoveToAttribute("TargetName"))
				{
					m_strFolder = SPResourcePath.FromDecodedUrl(xrdr.Value);
				}
				break;
			case "DocumentTemplate":
				if (xrdr.MoveToAttribute("TargetName"))
				{
					string value = xrdr.Value;
					if (m_strFolder.DecodedUrl.Length > 0 && value.StartsWith(m_strFolder.DecodedUrl))
					{
						int num = value.LastIndexOf('/') + 1;
						m_strTemplate = value.Substring(num, value.Length - num);
						break;
					}
					m_bDefault = true;
					m_bLinkedDocTmpl = true;
					m_strTemplate = value;
					m_bEmptyDocTmpl = m_strTemplate.Length == 0;
				}
				break;
			case "XmlDocuments":
				XmlDocuments.Load(xrdr);
				break;
			}
			if (!xrdr.Read())
			{
				break;
			}
		}
		m_bLoading = false;
	}

	[SaveXml]
	internal void Save(XmlTextWriter xwtr)
	{
		Serialize(xwtr, needsFields: false, isForDb: true, useParentContentTypeIdForList: false, includeOverwriteAttribute: false, includeVersionAttribute: true, tokenizeTemplatePath: false);
	}

	internal void GetSchemaXml(XmlTextWriter xwtr)
	{
		Serialize(xwtr, needsFields: true, isForDb: false, useParentContentTypeIdForList: false, includeOverwriteAttribute: false, includeVersionAttribute: true, tokenizeTemplatePath: false);
	}

	internal void Serialize(XmlTextWriter xwtr, bool needsFields, bool isForDb, bool useParentContentTypeIdForList, bool includeOverwriteAttribute, bool includeVersionAttribute, bool tokenizeTemplatePath)
	{
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		GetLocalizedFieldsXml(sPChunkedStringBuffer);
		if (List != null && needsFields)
		{
			sPChunkedStringBuffer.WriteRaw(xwtr);
			return;
		}
		xwtr.WriteStartElement("ContentType");
		if (List != null && useParentContentTypeIdForList)
		{
			SPContentType sPContentType = null;
			sPContentType = Web.AvailableContentTypes[Id];
			if (sPContentType == null)
			{
				sPContentType = Web.AvailableContentTypes[Parent.Id];
				if (sPContentType != null)
				{
					xwtr.WriteAttributeString("ID", sPContentType.Id.ToString());
				}
				else
				{
					SPUtility.ThrowSPExceptionWithTraceTag(1635150393u, ULSCat.msoulscat_WSS_General, "FailedToExportListSchemaXmlSiteContentTypeNotFound", List.Title, Parent.Id.ToString());
				}
			}
			else
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1635150640u, ULSCat.msoulscat_WSS_General, "FailedToExportListSchemaXmlDuplicateSiteContentType", List.Title, sPContentType.Name, sPContentType.Id.ToString());
			}
		}
		else
		{
			xwtr.WriteAttributeString("ID", m_id.ToString());
		}
		SerializeAllAttributes(xwtr, isForDb, includeOverwriteAttribute, includeVersionAttribute);
		if (m_strFolder.DecodedUrl.Length > 0)
		{
			xwtr.WriteStartElement("Folder");
			xwtr.WriteAttributeString("TargetName", m_strFolder.DecodedUrl);
			xwtr.WriteEndElement();
		}
		if (needsFields)
		{
			sPChunkedStringBuffer.WriteRaw(xwtr);
		}
		else
		{
			m_fldlnks.Save(xwtr, isForDb);
		}
		if (TemplatePath.Length > 0 || m_bEmptyDocTmpl)
		{
			xwtr.WriteStartElement("DocumentTemplate");
			if (m_bEmptyDocTmpl)
			{
				xwtr.WriteAttributeString("TargetName", "");
			}
			else if (tokenizeTemplatePath)
			{
				xwtr.WriteAttributeString("TargetName", GetTokenizedTemplatePath());
			}
			else
			{
				xwtr.WriteAttributeString("TargetName", TemplatePath);
			}
			xwtr.WriteEndElement();
		}
		SaveFormTemplates();
		SaveFormUrls();
		if (XmlDocuments.Count > 0)
		{
			XmlDocuments.Save(xwtr, isForDb);
		}
		xwtr.WriteEndElement();
	}

	private void SerializeAllAttributes(XmlTextWriter xwtr, bool isForDb, bool includeOverwriteAttribute, bool includeVersionAttribute)
	{
		if (isForDb)
		{
			if (m_strName.Length > 0)
			{
				xwtr.WriteAttributeString("Name", m_strName);
			}
		}
		else if (NameLocalized.Length > 0)
		{
			xwtr.WriteAttributeString("Name", NameLocalized);
		}
		if (isForDb)
		{
			if (m_strGroup.Length > 0)
			{
				xwtr.WriteAttributeString("Group", m_strGroup);
			}
		}
		else if (Group.Length > 0)
		{
			xwtr.WriteAttributeString("Group", Group);
		}
		if (m_strJSLink.Length > 0)
		{
			xwtr.WriteAttributeString("JSLink", m_strJSLink);
		}
		if (isForDb)
		{
			if (m_strDesc.Length > 0)
			{
				xwtr.WriteAttributeString("Description", m_strDesc);
			}
		}
		else if (DescriptionLocalized.Length > 0)
		{
			xwtr.WriteAttributeString("Description", DescriptionLocalized);
		}
		if (m_bHidden)
		{
			xwtr.WriteAttributeString("Hidden", "TRUE");
		}
		if (m_strNewDocumentControl.Length > 0)
		{
			xwtr.WriteAttributeString("NewDocumentControl", m_strNewDocumentControl);
		}
		if (!m_bRequireClientRenderingOnNew)
		{
			xwtr.WriteAttributeString("RequireClientRenderingOnNew", "FALSE");
		}
		if (Sealed)
		{
			xwtr.WriteAttributeString("Sealed", "TRUE");
		}
		if (ReadOnly)
		{
			xwtr.WriteAttributeString("ReadOnly", "TRUE");
		}
		if (includeVersionAttribute)
		{
			xwtr.WriteAttributeString("Version", m_iVer.ToString(SPCodeReader.FormatProvider));
		}
		if (includeOverwriteAttribute)
		{
			xwtr.WriteAttributeString("Overwrite", "TRUE");
		}
		if (HasLocs)
		{
			xwtr.WriteAttributeString("Locs", "1");
		}
		if (FeatureId != Guid.Empty)
		{
			xwtr.WriteAttributeString("FeatureId", FeatureId.ToString("B"));
		}
		if (m_strProgId.Length > 0)
		{
			xwtr.WriteAttributeString("ProgId", m_strProgId);
		}
		if (m_bKeepResourceIfNewer)
		{
			xwtr.WriteAttributeString("PushDownChangedResourceFilesOnly", "TRUE");
		}
	}

	[ClientCallableMethod(Name = "RestUpdate", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public void Update()
	{
		Update(updateChildren: false);
	}

	[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
	public void Update(bool updateChildren)
	{
		Update(updateChildren, throwOnSealedOrReadOnly: true);
	}

	public void Update(bool updateChildren, bool throwOnSealedOrReadOnly)
	{
		Update(updateChildren, ignoreSealedOrReadOnly: false, throwOnSealedOrReadOnly);
	}

	public void UpdateIncludingSealedAndReadOnly(bool updateChildren)
	{
		Update(updateChildren, ignoreSealedOrReadOnly: true, throwOnSealedOrReadOnly: false);
	}

	internal void Update(bool updateChildren, bool ignoreSealedOrReadOnly, bool throwOnSealedOrReadOnly)
	{
		Update(updateChildren, ignoreSealedOrReadOnly, throwOnSealedOrReadOnly, null);
	}

	internal void Update(bool updateChildren, bool ignoreSealedOrReadOnly, bool throwOnSealedOrReadOnly, IList<Exception> exceptions)
	{
		if (!ignoreSealedOrReadOnly)
		{
			if (Sealed && m_bSealedOld)
			{
				if (throwOnSealedOrReadOnly)
				{
					throw new SPContentTypeSealedException(SPResource.GetString("ContentTypeSealed", Name, Scope));
				}
				return;
			}
			if (ReadOnly && m_bReadOnlyOld)
			{
				if (throwOnSealedOrReadOnly)
				{
					throw new SPContentTypeReadOnlyException(SPResource.GetString("ContentTypeReadOnly", Name, Scope));
				}
				return;
			}
		}
		SPContentTypeCollection.CheckListForContentTypeSupport(List, isMigration: false);
		if (!m_Pushingdown && Collection != null && Collection.ReadOnly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		if (Collection != null && Collection[Id] == null)
		{
			throw new SPException(SPResource.GetString("CannotUpdateContentType"));
		}
		if (List != null && updateChildren)
		{
			throw new SPException(SPResource.GetString("ContentTypeNoChildren"));
		}
		if (List != null && Collection != null)
		{
			m_iVer++;
			Collection.UpdateContentType(this, force: false);
		}
		if (List == null && Web != null)
		{
			UpdateOnWeb(updateChildren, ignoreSealedOrReadOnly, throwOnSealedOrReadOnly, bSetNextChildByteToZero: false, exceptions);
			Web.Invalidate(SPContentTypeClass.Type);
		}
		m_flds = null;
		m_bRenamed = false;
		Collection.WriteProfileChangeAuditEvent(SchemaXml);
		if (m_nameResource != null)
		{
			m_nameResource.UpdateInternal();
		}
		if (m_descriptionResource != null)
		{
			m_descriptionResource.UpdateInternal();
		}
	}

	internal void SaveNotLocalized(XmlTextWriter xwtr)
	{
		if (m_strXmlNonLocalized.Length > 0)
		{
			NotLocalizedContentType.Save(xwtr);
			return;
		}
		m_iVer++;
		Save(xwtr);
		m_iVer--;
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		Collection.Delete(Id);
	}

	internal void UpdateOnWeb(bool bPushdown, bool ignoreSealedOrReadOnly, bool bThrowOnSealedOrReadOnly)
	{
		UpdateOnWeb(bPushdown, ignoreSealedOrReadOnly, bThrowOnSealedOrReadOnly, bSetNextChildByteToZero: false, null);
	}

	internal void UpdateOnWeb(bool bPushdown, bool ignoreSealedOrReadOnly, bool bThrowOnSealedOrReadOnly, bool bSetNextChildByteToZero)
	{
		UpdateOnWeb(bPushdown, ignoreSealedOrReadOnly, bThrowOnSealedOrReadOnly, bSetNextChildByteToZero, null);
	}

	internal void UpdateOnWeb(bool bPushdown, bool ignoreSealedOrReadOnly, bool bThrowOnSealedOrReadOnly, bool bSetNextChildByteToZero, IList<Exception> exceptions)
	{
		Web.CheckAccessContentTypesPermission(update: true);
		SPSite site = Web.Site;
		SqlSession sqlSession = site.SqlSession;
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			sPSqlCommand.SetStoredProcedure("proc_UpdateContentTypeInScope");
			sPSqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
			sPSqlCommand.Parameters.AddWithValue("@Class", (byte)1);
			sPSqlCommand.Parameters.AddWithValue("@Scope", Web.StoreRelativeUrl);
			sPSqlCommand.Parameters.AddWithValue("@ContentTypeId", Id.ToByteArray());
			sPSqlCommand.Parameters.AddWithValue("@Version", Version);
			if (Guid.Empty != m_featureId)
			{
				sPSqlCommand.Parameters.AddWithValue("@FeatureId", m_featureId);
			}
			if (Guid.Empty != m_solutionId)
			{
				sPSqlCommand.Parameters.AddWithValue("@SolutionId", m_solutionId);
			}
			if (bSetNextChildByteToZero && Web.Site.ContentDatabase.SchemaVersion >= new Version(4, 1, 7, 0))
			{
				sPSqlCommand.Parameters.AddWithValue("@SetNextChildByteToZero", 1);
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			SaveNotLocalized(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			string text = stringBuilder.ToString();
			SqlParameter sqlParameter = new SqlParameter();
			sqlParameter.ParameterName = "@Definition";
			sqlParameter.SqlDbType = SqlDbType.NVarChar;
			sqlParameter.Value = text;
			sqlParameter.Size = -1;
			sPSqlCommand.Parameters.Add(sqlParameter);
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			int num = (int)sPSqlCommand.Parameters[0].Value;
			if (num == 1150)
			{
				SPException ex = new SPException(SPResource.GetString("UpdatedConcurrencyException"));
				ex.ErrorCode = -2130575339;
				throw ex;
			}
			SchemaXmlWithResourceTokens = text;
		}
		m_iVer++;
		using (SPSqlCommand sPSqlCommand2 = new SPSqlCommand())
		{
			sPSqlCommand2.SetQuery(m_fldlnks.SqlMapFieldsToContentType(this));
			((SqlCommand)sPSqlCommand2).CommandTimeout = 0;
			sqlSession.ExecuteNonQuery(sPSqlCommand2);
		}
		if (bPushdown && m_cm != null)
		{
			PushDownChanges(delegate(SPContentType ct)
			{
				SPChangeMonitor cm = ct.m_cm;
				ct.DetachMonitor();
				ct.m_Pushingdown = true;
				CopyResourcesToCore(ct, ignoreSealedOrReadOnly, bThrowOnSealedOrReadOnly, m_bKeepResourceIfNewer);
				ct.HasLocs = HasLocs;
				ct.Upgrading = Upgrading;
				m_cm.ApplyChanges(ct);
				ct.AttachMonitor(m_cm);
				ct.Update(updateChildren: false, ignoreSealedOrReadOnly, throwOnSealedOrReadOnly: true);
				ct.m_Pushingdown = false;
				ct.AttachMonitor(cm);
				ct.CloseWebAsNecessary();
			}, delegate(SPContentTypeCollection ctsT, IEnumerable<SPContentTypeId> cids, bool throwOnSealedOrReadOnly)
			{
				bool flag = false;
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (SPContentTypeId cid in cids)
				{
					SPContentType sPContentType = ctsT[cid];
					if (sPContentType != null)
					{
						if (!ignoreSealedOrReadOnly && ((sPContentType.ReadOnly && (ReadOnly == m_bReadOnlyOld || ReadOnly)) || (sPContentType.Sealed && (m_bSealed == m_bSealedOld || m_bSealed))))
						{
							if (throwOnSealedOrReadOnly)
							{
								if (sPContentType.ReadOnly)
								{
									stringBuilder2.Append(SPResource.GetString("ContentTypeReadOnly", sPContentType.Name, sPContentType.Scope));
								}
								else
								{
									stringBuilder2.Append(SPResource.GetString("ContentTypeSealed", sPContentType.Name, sPContentType.Scope));
								}
								stringBuilder2.Append("\n");
							}
						}
						else
						{
							SPChangeMonitor cm = sPContentType.m_cm;
							sPContentType.DetachMonitor();
							sPContentType.m_Pushingdown = true;
							sPContentType.Upgrading = Upgrading;
							CopyResourcesToCore(sPContentType, ignoreSealedOrReadOnly, throwOnSealedOrReadOnly, m_bKeepResourceIfNewer);
							sPContentType.HasLocs = HasLocs;
							m_cm.ApplyChanges(sPContentType);
							if (Version > sPContentType.Version)
							{
								sPContentType.SetVersion(Version);
							}
							sPContentType.m_Pushingdown = false;
							sPContentType.AttachMonitor(cm);
							flag = true;
						}
					}
				}
				if (flag)
				{
					ctsT.Update();
				}
				if (stringBuilder2.Length > 0)
				{
					throw new SPException(stringBuilder2.ToString());
				}
			}, bThrowOnSealedOrReadOnly, exceptions);
		}
		if (m_cm != null && !m_Pushingdown)
		{
			m_cm.Reset();
		}
	}

	internal void PushDownChanges(CodeToPushDownChangesToDerivedCT derivedCTPushdownCode, CodeToPushDownChangesToListCTs listDerivedCTsPushdownCode, bool throwOnSealedOrReadOnly, IList<Exception> exceptions)
	{
		if ((derivedCTPushdownCode == null && listDerivedCTsPushdownCode == null) || List != null)
		{
			return;
		}
		using SPSqlCommand cmd = new SPSqlCommand();
		using SqlDataReader sqlDataReader = GetSqlDataForPushdown(cmd);
		if (sqlDataReader == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			SPContentTypeCollection sPContentTypeCollection = null;
			HybridDictionary hybridDictionary = null;
			HybridDictionary hybridDictionary2 = null;
			Dictionary<SPContentTypeId, bool> dictionary = null;
			if (derivedCTPushdownCode != null)
			{
				sPContentTypeCollection = new SPContentTypeCollection();
				sPContentTypeCollection.FetchDerivedContentTypes(Web, sqlDataReader);
			}
			if (listDerivedCTsPushdownCode != null && sqlDataReader.NextResult())
			{
				hybridDictionary = new HybridDictionary();
				SPContentTypeId root = SPContentTypeId.Root;
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				while (sqlDataReader.Read())
				{
					root = new SPContentTypeId(sqlDataReader[0] as byte[]);
					Guid guid3 = (Guid)sqlDataReader[1];
					Guid guid4 = (Guid)sqlDataReader[2];
					if (guid != guid3)
					{
						hybridDictionary2 = new HybridDictionary();
						hybridDictionary[guid3] = hybridDictionary2;
						guid = guid3;
					}
					if (guid2 != guid4)
					{
						dictionary = new Dictionary<SPContentTypeId, bool>();
						hybridDictionary2[guid4] = dictionary;
						guid2 = guid4;
					}
					dictionary[root] = true;
				}
			}
			sqlDataReader.Close();
			if (derivedCTPushdownCode != null && sPContentTypeCollection != null)
			{
				foreach (SPContentType item in sPContentTypeCollection)
				{
					try
					{
						if (item.Web.Exists)
						{
							derivedCTPushdownCode(item);
						}
					}
					catch (Exception ex)
					{
						if (SPUtility.IsSaveConflictException(ex, out var hrErr) && ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable))
						{
							ULS.SendTraceTag(1698183017u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPContentType.PushDown/derived: SAVE CONFLICT, HR {0:X} - site {1}, web {2}, CTID {3}, stack: {4}", hrErr, Web.Site.Url, Web.Url, item.Id.ToString(), string.Empty);
						}
						HandlePushDownException(ex, stringBuilder, ignoreListDeleted: false, throwOnSealedOrReadOnly);
					}
				}
			}
			if (listDerivedCTsPushdownCode != null && hybridDictionary != null)
			{
				string serverRelativeUrl = Web.ServerRelativeUrl;
				foreach (Guid key in hybridDictionary.Keys)
				{
					using SPWeb sPWeb = Web.Site.OpenWeb(key);
					if (!sPWeb.Exists)
					{
						continue;
					}
					string serverRelativeUrl2 = sPWeb.ServerRelativeUrl;
					if (serverRelativeUrl2.IndexOf(serverRelativeUrl, StringComparison.InvariantCultureIgnoreCase) != 0 || (serverRelativeUrl.Length != 1 && serverRelativeUrl.Length < serverRelativeUrl2.Length && serverRelativeUrl2[serverRelativeUrl.Length] != '/'))
					{
						continue;
					}
					hybridDictionary2 = hybridDictionary[key] as HybridDictionary;
					foreach (Guid key2 in hybridDictionary2.Keys)
					{
						try
						{
							SPList listById = sPWeb.Lists.GetListById(key2, bThrowException: false);
							if (listById == null || !listById.AllowContentTypes)
							{
								continue;
							}
							dictionary = hybridDictionary2[key2] as Dictionary<SPContentTypeId, bool>;
							try
							{
								listDerivedCTsPushdownCode(listById.GetContentTypes(exceptions), dictionary.Keys, throwOnSealedOrReadOnly);
							}
							catch (Exception ex2)
							{
								if (!SPUtility.IsSaveConflictException(ex2, out var hrErr2))
								{
									throw;
								}
								if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
								{
									ULS.SendTraceTag(1698183018u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentType.PushDown: retrying on version conflict, HR {0:X} - site {1}, web {2}, list {3}, stack: {4}", hrErr2, Web.Site.Url, sPWeb.Url, listById.Title, string.Empty);
								}
								listById.ResetContentTypes();
								try
								{
									listDerivedCTsPushdownCode(listById.ContentTypes, dictionary.Keys, throwOnSealedOrReadOnly);
								}
								catch (Exception ex3)
								{
									if (SPUtility.IsSaveConflictException(ex3, out var hrErr3) && ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable))
									{
										ULS.SendTraceTag(1698183019u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPContentType.PushDown/list: SECOND SAVE CONFLICT, HR {0:X} - site {1}, web {2}, list {3}, stack: {4}", hrErr3, Web.Site.Url, sPWeb.Url, listById.Title, string.Empty);
									}
									throw;
								}
							}
						}
						catch (Exception e)
						{
							HandlePushDownException(e, stringBuilder, ignoreListDeleted: true, throwOnSealedOrReadOnly);
						}
					}
				}
			}
		}
		if (stringBuilder.Length <= 0)
		{
			return;
		}
		throw new SPException(stringBuilder.ToString());
	}

	private static void HandlePushDownException(Exception e, StringBuilder sbErr, bool ignoreListDeleted, bool throwOnSealedOrReadOnly)
	{
		if (e is TargetInvocationException { InnerException: not null } ex)
		{
			e = ex.InnerException;
		}
		if (!throwOnSealedOrReadOnly && (e is SPContentTypeSealedException || e is SPContentTypeReadOnlyException))
		{
			return;
		}
		if (ignoreListDeleted)
		{
			COMException ex2 = e as COMException;
			SPException ex3 = e as SPException;
			if ((ex2 != null && ex2.ErrorCode == -2130575322) || (ex3 != null && ex3.ErrorCode == -2130575322))
			{
				return;
			}
		}
		sbErr.Append(e.Message);
		sbErr.Append("\n");
	}

	private SqlDataReader GetSqlDataForPushdown(SPSqlCommand cmd)
	{
		SPSite site = Web.Site;
		SqlSession sqlSession = site.SqlSession;
		cmd.SetStoredProcedure("proc_ListDerivedContentTypes");
		cmd.Parameters.AddWithValue("@SiteId", site.ID);
		cmd.Parameters.AddWithValue("@ContentTypeId", Id.ToByteArray());
		return sqlSession.ExecuteReader(cmd);
	}

	internal void EnsureInheritance()
	{
		_ = ResourceFolder;
		if (m_ctParent != null)
		{
			m_ctParent.CopyResourcesTo(this);
			m_ctParent.CopyWorkflowAssociationsTo(this);
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
			string strName = m_strName;
			string strDesc = m_strDesc;
			string strJSLink = m_strJSLink;
			SPResourcePath strFolder = m_strFolder;
			SPContentTypeId id = m_id;
			Guid featureId = m_featureId;
			m_ctParent.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			LoadWithFieldLinks(xmlTextReader, null, bSyncUpVersion: false);
			m_bSealed = false;
			if (strName.Length > 0)
			{
				m_strName = strName;
			}
			if (strDesc.Length > 0)
			{
				m_strDesc = strDesc;
			}
			if (strJSLink.Length > 0)
			{
				m_strJSLink = strJSLink;
			}
			m_ctParent = null;
			m_strFolder = strFolder;
			m_id = id;
			m_featureId = featureId;
		}
	}

	private void GetLocalizedFieldsXml(SPChunkedStringBuffer chbuf)
	{
		SPChunkedStringCallback pLocalizedTextCallback = new SPChunkedStringCallback(chbuf);
		int length = chbuf.Length;
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		GetFieldsXml(sPChunkedStringBuffer);
		if (SPLocalizationCollection.HasLocalizations(sPChunkedStringBuffer))
		{
			using (SPBstrPtr sPBstrPtr = sPChunkedStringBuffer.ToSPBstrPtr())
			{
				Web.Request.LocalizeTextWithCallback(sPBstrPtr.ToInt64(), (uint)Web.UICulture.LCID, "core", fIsXml: true, (ISPDataCallback)(object)pLocalizedTextCallback);
			}
			if (SPLocalizationCollection.HasLocalizations(chbuf))
			{
				using (SPBstrPtr sPBstrPtr2 = chbuf.ToSPBstrPtr())
				{
					chbuf.SetLength(length);
					Web.Request.LocalizeTextWithCallback(sPBstrPtr2.ToInt64(), (uint)Web.UICulture.LCID, RootFeatureId.ToString("B"), fIsXml: true, (ISPDataCallback)(object)pLocalizedTextCallback);
					return;
				}
			}
		}
		else
		{
			chbuf.Append(sPChunkedStringBuffer);
		}
	}

	private void GetFieldsXml(SPChunkedStringBuffer chunkedBuf)
	{
		SPRequest request = Web.Request;
		int length = chunkedBuf.Length;
		if (List != null)
		{
			SPChunkedStringCallback pXMLCallback = new SPChunkedStringCallback(chunkedBuf);
			try
			{
				request.GetContentTypeSchema(m_list.Lists.Web.Url, m_list.InternalName, m_strName, (ISPDataCallback)(object)pXMLCallback);
				return;
			}
			catch (Exception)
			{
				chunkedBuf.SetLength(length);
				using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
				sPChunkedStringBuffer.Append("<Fields>");
				foreach (SPFieldLink fieldLink in FieldLinks)
				{
					SPField fieldById = List.Fields.GetFieldById(fieldLink.Id, bThrowException: false);
					if (fieldById != null)
					{
						sPChunkedStringBuffer.Append(fieldById.SchemaXmlWithResourceTokens);
					}
				}
				sPChunkedStringBuffer.Append("</Fields>");
				if (!FieldLinks.HasOverrides)
				{
					return;
				}
				using SPXmlTextReader rdr = new SPXmlTextReader(sPChunkedStringBuffer);
				using SPXmlTextWriter wtr = new SPXmlTextWriter(chunkedBuf);
				MergeFieldsWithFieldLinks(rdr, wtr);
				return;
			}
		}
		using SPChunkedStringBuffer sPChunkedStringBuffer2 = new SPChunkedStringBuffer();
		FetchFieldsXmlFromWeb(sPChunkedStringBuffer2);
		if (!FieldLinks.HasOverrides)
		{
			return;
		}
		using SPXmlTextReader rdr2 = new SPXmlTextReader(sPChunkedStringBuffer2);
		using SPXmlTextWriter wtr2 = new SPXmlTextWriter(chunkedBuf);
		MergeFieldsWithFieldLinks(rdr2, wtr2);
	}

	private void MergeFieldsWithFieldLinks(XmlTextReader rdr, XmlTextWriter wtr)
	{
		wtr.WriteStartElement("Fields");
		rdr.MoveToContent();
		rdr.Read();
		int num = 0;
		while (!rdr.EOF)
		{
			if (rdr.LocalName == "Field" && rdr.Depth == 1)
			{
				if (rdr.HasAttributes)
				{
					SPFieldLink sPFieldLink = ((num < FieldLinks.Count) ? FieldLinks[num] : null);
					num++;
					if (sPFieldLink != null && sPFieldLink.HasOverrides)
					{
						sPFieldLink.MergeField(rdr, wtr);
						rdr.Read();
						if (rdr.Depth == 1 && rdr.IsStartElement())
						{
							wtr.WriteEndElement();
						}
					}
					else
					{
						wtr.WriteNode(rdr, defattr: true);
					}
				}
				else
				{
					wtr.WriteEndElement();
					rdr.Read();
				}
			}
			else
			{
				wtr.WriteNode(rdr, defattr: true);
			}
		}
		wtr.Flush();
		wtr.Close();
	}

	private void FetchFieldsXmlFromWeb(SPChunkedStringBuffer csb)
	{
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
		{
			SPSite site = Web.Site;
			SqlSession sqlSession = site.SqlSession;
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			if (FieldLinks.Count > 0)
			{
				int i;
				for (i = 0; i < FieldLinks.Count; i++)
				{
					string str = SPUtility.ServerRelativeUrlForStore(Web.ServerRelativeUrl);
					SPFieldLink sPFieldLink = FieldLinks[i];
					sPSqlCommand.AppendQuery("EXEC proc_FetchContentTypeInScope ");
					sPSqlCommand.AppendGuid(site.ID, bAddComma: true);
					sPSqlCommand.AppendInt(0, bAddComma: true);
					sPSqlCommand.AppendLiteral(str, bAddComma: true);
					sPSqlCommand.AppendBinary(sPFieldLink.Id.ToByteArray());
					sPSqlCommand.AppendQuery("\n");
				}
				i = 0;
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
				csb.Append("<Fields>");
				while (true)
				{
					if (sqlDataReader.Read())
					{
						if (sqlDataReader.IsDBNull(0))
						{
							SPWeb web = Web;
							if (m_cts != null && m_cts.ReadOnly && m_cts.Web != null && m_cts.Web != web)
							{
								web = m_cts.Web;
							}
							try
							{
								csb.Append(web.Request.GetGlobalContentTypeXml(web.ServerRelativeUrl, 0, Web.Language, FieldLinks[i].Id.ToByteArray()));
							}
							catch (SPException ex)
							{
								ULS.SendTraceTag(926246450u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Unable to locate the ghosted xml-definition for field template, exception: {0}", new object[1] { ex.ToString() }));
							}
							continue;
						}
						string text = sqlDataReader[0].ToString();
						if (SPLocalizationCollection.HasLocalizations(text))
						{
							using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
							{
								try
								{
									SPLocalizationCollection fieldLocalizations = Web.FieldLocalizations;
									fieldLocalizations.Localize(text, out var strOut);
									csb.Append(strOut);
								}
								catch (UnauthorizedAccessException)
								{
									csb.Append(text);
								}
							}
						}
						else
						{
							csb.Append(text);
						}
					}
					else
					{
						i++;
						if (!sqlDataReader.NextResult())
						{
							break;
						}
					}
				}
				csb.Append("</Fields>");
				sqlDataReader.Close();
				return;
			}
			csb.Append("<Fields/>");
		}
	}

	internal bool CopyResourcesTo(SPContentType ct)
	{
		return CopyResourcesToCore(ct, ignoreSealedOrReadOnly: true, throwOnSealedOrReadOnly: false, keepNewerDestResources: false);
	}

	private bool CopyResourcesToCore(SPContentType ct, bool ignoreSealedOrReadOnly, bool throwOnSealedOrReadOnly, bool keepNewerDestResources)
	{
		bool flag = false;
		bool readCtResourceFolder = false;
		bool flag2 = false;
		if (ct.Web != null && ct.Web.Site.ID == Web.Site.ID)
		{
			string text = Web.ServerRelativeUrl.ToLower(CultureInfo.InvariantCulture);
			string text2 = ct.Web.ServerRelativeUrl.ToLower(CultureInfo.InvariantCulture);
			if (text2.IndexOf(text) == 0 && (text2.Length == text.Length || text.Length == 1 || text2[text.Length] == '/'))
			{
				ct.Web.CheckAccessContentTypesPermission(update: false);
				readCtResourceFolder = true;
				if (!Web.DoesUserHavePermissions(SPBasePermissions.ViewListItems | SPBasePermissions.Open))
				{
					ct.Web.ValidateFormDigest();
					flag2 = true;
				}
			}
		}
		if (!ignoreSealedOrReadOnly && ((ct.ReadOnly && (ReadOnlyOld == ReadOnly || ReadOnly)) || (ct.Sealed && (m_bSealed == m_bSealedOld || m_bSealed))))
		{
			if (throwOnSealedOrReadOnly)
			{
				if (ct.ReadOnly)
				{
					throw new SPContentTypeReadOnlyException(SPResource.GetString("ContentTypeReadOnly", ct.NameLocalized, ct.Scope));
				}
				throw new SPContentTypeSealedException(SPResource.GetString("ContentTypeSealed", ct.NameLocalized, ct.Scope));
			}
			return false;
		}
		try
		{
			Web.ReadCtResourceFolder = readCtResourceFolder;
			SPFolder resourceFolder = ct.ResourceFolder;
			string serverRelativeUrl = ct.ResourceFolder.ServerRelativeUrl;
			SPFolder resourceFolder2 = ResourceFolder;
			string url = resourceFolder2.Url;
			string serverRelativeUrl2 = Web.ServerRelativeUrl;
			if (flag2)
			{
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					using SPSite sPSite = new SPSite(Web.Site.ID, SPUserToken.SystemAccount);
					using SPWeb sPWeb = sPSite.OpenWeb(serverRelativeUrl2);
					sPWeb.ReadCtResourceFolder = readCtResourceFolder;
					SPFolder sPFolder = new SPFolder(sPWeb, url);
					foreach (SPFile file in sPFolder.Files)
					{
						file.CopyToFormsDir(serverRelativeUrl + "/" + file.Name, keepNewerDestResources);
						flag = true;
					}
				}
			}
			else
			{
				foreach (SPFile file2 in resourceFolder2.Files)
				{
					file2.CopyToFormsDir(serverRelativeUrl + "/" + file2.Name, keepNewerDestResources);
					flag = true;
				}
			}
			if (flag)
			{
				resourceFolder.DirtyThisFolderObject();
			}
		}
		finally
		{
			Web.ReadCtResourceFolder = false;
		}
		return flag;
	}

	internal void ProvisionFieldsOnList()
	{
		if (m_flds == null)
		{
			return;
		}
		List<SPField> list = new List<SPField>();
		foreach (SPField field in Fields)
		{
			if (field.Type == SPFieldType.Calculated || field.Type == SPFieldType.Computed)
			{
				list.Add(field);
			}
		}
		foreach (SPField field2 in Fields)
		{
			if (field2.Type != SPFieldType.Calculated && field2.Type != SPFieldType.Computed)
			{
				ProvisionFieldOnList(field2, bRecurAllowed: true);
			}
		}
		foreach (SPField item in list)
		{
			try
			{
				ProvisionFieldOnList(item, bRecurAllowed: true);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1667969908u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Unable to Add the field  '{0}' to list {1}, exception: {2}", new object[3]
				{
					item.StaticName,
					List.InternalName,
					ex.ToString()
				}));
			}
		}
		m_flds = null;
	}

	private void ProvisionFieldOnList(SPField field, bool bRecurAllowed)
	{
		SPField sPField = null;
		sPField = ((!(field.Id != Guid.Empty)) ? List.Fields.GetFieldByInternalName(field.InternalName, bThrowException: false) : List.Fields.GetFieldById(field.Id, bThrowException: false));
		string text;
		if (sPField != null)
		{
			text = sPField.InternalName;
		}
		else
		{
			bool flag = false;
			if (bRecurAllowed)
			{
				IList<Guid> fieldRefIds = field.FieldRefIds;
				if (fieldRefIds != null)
				{
					foreach (Guid item in fieldRefIds)
					{
						try
						{
							_ = Fields[item];
							ProvisionFieldOnList(Fields[item], bRecurAllowed: false);
						}
						catch (ArgumentException)
						{
						}
					}
				}
			}
			if (field.Required)
			{
				XmlNode node = field.Node;
				flag = true;
				if (node != null)
				{
					field.Required = false;
				}
			}
			if (field.Type != SPFieldType.Attachments)
			{
				Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>(List.Fields.Count);
				foreach (SPField field2 in List.Fields)
				{
					dictionary[field2.Id] = true;
				}
				if (field is SPFieldCalculated sPFieldCalculated)
				{
					sPFieldCalculated.Formula = sPFieldCalculated.Formula;
					text = List.Fields.AddFieldAsXmlFromContentType(sPFieldCalculated.SchemaXmlWithResourceTokens);
				}
				else
				{
					text = List.Fields.AddFieldAsXmlFromContentType(field.SchemaXmlWithResourceTokens);
				}
				if (List.BaseType == SPBaseType.DocumentLibrary && field.Type == SPFieldType.Note && (field as SPFieldMultiLineText).RichText && List.Fields[field.Id] is SPFieldMultiLineText { RichText: not false } sPFieldMultiLineText)
				{
					sPFieldMultiLineText.RichText = false;
					sPFieldMultiLineText.Update();
				}
				if (!field.TitleResource.ResxBased)
				{
					SPField sPField3 = List.Fields[field.Id];
					sPField3.TitleResource.CopyValues(field.TitleResource);
					sPField3.TitleResource.UpdateInternal();
				}
				if (!field.DescriptionResource.ResxBased && !string.IsNullOrEmpty(field.Description))
				{
					SPField sPField4 = List.Fields[field.Id];
					sPField4.DescriptionResource.CopyValues(field.DescriptionResource);
					sPField4.DescriptionResource.UpdateInternal();
				}
				if (dictionary.Count + 1 < List.Fields.Count)
				{
					UpdateFieldsCollection(dictionary, field.Id);
				}
			}
			else
			{
				text = null;
			}
			if (flag && !field.Required)
			{
				field.Required = flag;
			}
		}
		SPFieldLinkCollection fieldLinks = FieldLinks;
		SPFieldLink sPFieldLink = fieldLinks[field.Id];
		if (text != null && sPFieldLink != null && text != sPFieldLink.Name)
		{
			fieldLinks.Rename(sPFieldLink, text);
		}
	}

	private void UpdateFieldsCollection(Dictionary<Guid, bool> cachedFields, Guid addedField)
	{
		int num = List.Fields.Count - cachedFields.Count - 1;
		for (int num2 = List.Fields.Count - 1; num2 >= 0; num2--)
		{
			if (addedField != List.Fields[num2].Id && !cachedFields.TryGetValue(List.Fields[num2].Id, out var _))
			{
				SPFieldLink fieldLink = new SPFieldLink(List.Fields[num2]);
				FieldLinks.Add(fieldLink);
				num--;
				if (num == 0)
				{
					num2 = -1;
				}
			}
		}
	}

	internal void DeriveContentType(SPContentTypeCollection cts, out SPContentType ctNew)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
		Save(xmlTextWriter);
		xmlTextWriter.Flush();
		xmlTextWriter.Close();
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		SPContentTypeId id = Id.CreateChild(0);
		xmlTextReader.MoveToContent();
		ctNew = new SPContentType(id);
		ctNew.Collection = cts;
		SPList list = cts.List;
		ctNew.Web = list.Lists.Web;
		ctNew.List = list;
		ctNew.Load(xmlTextReader);
		if (cts.List == null)
		{
			ctNew.m_bSealed = false;
		}
		ctNew.m_strFolder = SPResourcePath.EmptyPath;
		cts.AddCore(ctNew);
		ctNew.m_flds = Fields;
		ctNew.ProvisionFieldsOnList();
		CopyResourcesTo(ctNew);
		CopyWorkflowAssociationsTo(ctNew);
	}

	internal void CopyWorkflowAssociationsTo(SPContentType ctDst)
	{
		try
		{
			Web.ReadCtResourceFolder = true;
			if (WorkflowAssociations == null)
			{
				return;
			}
			if (WorkflowAssociations.Count > 0)
			{
				WorkflowAssociations.UpdateAssociationsToLatestVersion();
			}
			if (WorkflowAssociations.Count <= 0)
			{
				return;
			}
			SPContentTypeWorkflowAssociationCollection sPContentTypeWorkflowAssociationCollection = ctDst.WorkflowAssociations as SPContentTypeWorkflowAssociationCollection;
			foreach (SPWorkflowAssociation workflowAssociation in WorkflowAssociations)
			{
				if (workflowAssociation.ContentTypePushDown)
				{
					sPContentTypeWorkflowAssociationCollection.CopyWorkflowAssociation(workflowAssociation);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1872283u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
		finally
		{
			Web.ReadCtResourceFolder = false;
		}
	}

	internal SPEventReceiverDefinitionCollection GetEventReceivers()
	{
		return new SPEventReceiverDefinitionCollection(this);
	}

	internal void SetEventReceiversXmlDoc(XmlDocument xd)
	{
		bool loading = XmlDocuments.SetLoading(bLoading: true);
		XmlDocuments.Delete(SPEventReceiverDefinitionCollection.NameSpace);
		XmlDocuments.Add(xd);
		XmlDocuments.SetLoading(loading);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPLocalizationCollection GetLocalizations(CultureInfo cultureInfo)
	{
		if (List != null)
		{
			return null;
		}
		if (m_locs != null && cultureInfo.LCID == Web.Language)
		{
			return m_locs;
		}
		string text = "_ctype." + cultureInfo.Name + ".resx";
		SPFile file = Web.GetFile(string.Concat(ResourceFolderServerRelativeUrl, "/", text));
		SPLocalizationCollection sPLocalizationCollection = new SPLocalizationCollection(file);
		if (file.Exists)
		{
			sPLocalizationCollection.Load(file);
		}
		if (cultureInfo == Web.Locale)
		{
			m_locs = sPLocalizationCollection;
			m_locs.Created += OnResourceCreated;
		}
		return sPLocalizationCollection;
	}

	private void OnResourceCreated(object sender, EventArgs args)
	{
		m_folder = null;
	}

	internal Guid GetRootFeatureIdFromDictionary(Hashtable dictId)
	{
		if (FeatureId != Guid.Empty)
		{
			return FeatureId;
		}
		SPContentTypeId parent = Id.Parent;
		while (parent.Length > 0)
		{
			SPContentType sPContentType = null;
			if (Collection != null)
			{
				sPContentType = Collection[parent];
			}
			if (sPContentType == null)
			{
				sPContentType = dictId[parent] as SPContentType;
			}
			if (sPContentType != null && sPContentType.FeatureId != Guid.Empty)
			{
				return sPContentType.FeatureId;
			}
			parent = parent.Parent;
		}
		return Guid.Empty;
	}

	internal void Translate(CultureInfo ci, SPContentTypeId cid, string strIn, out string strXml)
	{
		TranslateCore(ci, cid, strIn, null, out strXml);
	}

	internal void TranslateCore(CultureInfo ci, SPContentTypeId cid, string strIn, Hashtable dictId, out string strXml)
	{
		strXml = strIn;
		if (!SPLocalizationCollection.HasLocalizations(SchemaXmlWithResourceTokens))
		{
			return;
		}
		int num = SchemaXmlWithResourceTokens.IndexOf("<Folder TargetName=\"");
		if (num >= 0)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml.Substring(0, num) + "</ContentType>"));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			if (xmlTextReader.LocalName == "ContentType")
			{
				HasLocs = xmlTextReader.MoveToAttribute("Locs") && xmlTextReader.Value == "1";
				if (xmlTextReader.MoveToAttribute("FeatureId"))
				{
					m_featureId = new Guid(xmlTextReader.Value);
				}
			}
			if (HasLocs)
			{
				num += 20;
				int num2 = SchemaXmlWithResourceTokens.IndexOf("\"", num);
				if (num2 > num)
				{
					m_strFolder = SPResourcePath.FromDecodedUrl(SchemaXmlWithResourceTokens.Substring(num, num2 - num));
					SPLocalizationCollection localizations = GetLocalizations(ci);
					localizations.Localize(strIn, out strXml);
				}
			}
		}
		if (SPLocalizationCollection.HasLocalizations(strXml))
		{
			strXml = Web.Request.LocalizeText(strXml, (uint)ci.LCID, null, fIsXml: false);
		}
		if (SPLocalizationCollection.HasLocalizations(strXml))
		{
			Guid empty = Guid.Empty;
			empty = ((dictId != null) ? GetRootFeatureIdFromDictionary(dictId) : RootFeatureId);
			if (empty == Guid.Empty)
			{
				empty = RootFeatureId;
			}
			strXml = Web.Request.LocalizeText(strXml, (uint)ci.LCID, empty.ToString("B"), fIsXml: false);
		}
	}

	private string Localize(string str, CultureInfo ci)
	{
		if (Localized)
		{
			string text = str;
			if (SPLocalizationCollection.HasLocalizations(str))
			{
				text = (SPFarm.CheckFlag((ServerDebugFlags)50001) ? SPUtility.GetLocalizedString(str, "core", (uint)ci.LCID) : Web.Request.LocalizeText(str, (uint)ci.LCID, "core", fIsXml: false));
			}
			if (SPLocalizationCollection.HasLocalizations(text))
			{
				text = Web.Request.LocalizeText(text, (uint)ci.LCID, RootFeatureId.ToString("B"), fIsXml: false);
			}
			return text;
		}
		return str;
	}

	internal void Localize(string str, out string strOut)
	{
		string strOut2 = str;
		if (Localizations != null)
		{
			Localizations.Localize(str, out strOut2);
		}
		if (SPLocalizationCollection.HasLocalizations(strOut2) && Web != null)
		{
			strOut = Web.Request.LocalizeText(strOut2, Web.Language, null, fIsXml: false);
		}
		else
		{
			strOut = strOut2;
		}
	}

	internal static void SyncNewList(SPList list, bool bCreateFromSTP)
	{
		if (list.ContentTypes.Count == 0 || !list.AllowContentTypes)
		{
			return;
		}
		SPWeb parentWeb = list.ParentWeb;
		SPSite site = parentWeb.Site;
		SPContentTypeCollection sPContentTypeCollection = null;
		Dictionary<SPContentTypeId, KeyValuePair<SPContentTypeId, bool>> dictionary = new Dictionary<SPContentTypeId, KeyValuePair<SPContentTypeId, bool>>();
		bool flag = false;
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, list))
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			for (int i = 0; i < list.ContentTypes.Count; i++)
			{
				SPContentType sPContentType = list.ContentTypes[i];
				sPSqlCommand.AppendQuery("EXEC proc_IsContentTypeGhosted ");
				sPSqlCommand.AppendGuid(site.ID, bAddComma: true);
				sPSqlCommand.AppendInt(1, bAddComma: true);
				sPSqlCommand.AppendQuery(sPContentType.Id.Parent.ToString());
				sPSqlCommand.AppendQuery(" \n");
			}
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
			for (int j = 0; j < list.ContentTypes.Count; j++)
			{
				SPContentType sPContentType = list.ContentTypes[j];
				dictionary[sPContentType.Id] = new KeyValuePair<SPContentTypeId, bool>(sPContentType.Id.Parent, sqlDataReader.Read() && !sqlDataReader.IsDBNull(0) && (int)sqlDataReader[0] == 0);
				if (!sqlDataReader.NextResult())
				{
					break;
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return;
		}
		sPContentTypeCollection = parentWeb.AvailableContentTypes;
		foreach (SPContentTypeId key in dictionary.Keys)
		{
			SPContentType sPContentType = list.ContentTypes[key];
			KeyValuePair<SPContentTypeId, bool> keyValuePair = dictionary[key];
			SPContentType sPContentType2 = sPContentTypeCollection[keyValuePair.Key];
			if (sPContentType2 != null)
			{
				if (keyValuePair.Value)
				{
					flag = sPContentType2.Sync(sPContentType, bCreateFromSTP) || flag;
				}
				else if (!flag && list.BaseType == SPBaseType.DocumentLibrary && !SPBuiltInContentTypeId.Contains(keyValuePair.Key))
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			list.ContentTypes.Update();
		}
		foreach (SPContentTypeId key2 in dictionary.Keys)
		{
			SPContentType sPContentType = list.ContentTypes[key2];
			sPContentTypeCollection[dictionary[key2].Key]?.CopyWorkflowAssociationsTo(sPContentType);
		}
	}

	private bool Sync(SPContentType ct, bool bCreateFromSTP)
	{
		bool flag = false;
		SPList list = ct.List;
		flag = SyncFields(ct, bCreateFromSTP) || flag;
		if (list != null && flag)
		{
			ct = list.ContentTypes[ct.Id];
		}
		flag = CopyResourcesTo(ct) || flag;
		flag = SyncXmlDocs(ct) || flag;
		if (m_strTemplate != ct.m_strTemplate && !bCreateFromSTP)
		{
			ct.m_strTemplate = m_strTemplate;
			ct.m_bEmptyDocTmpl = m_bEmptyDocTmpl;
			ct.m_bDefault = m_bDefault;
			ct.m_bLinkedDocTmpl = m_bLinkedDocTmpl;
			flag = true;
		}
		return flag;
	}

	private bool SyncFields(SPContentType ct, bool bCreateFromSTP)
	{
		SPList list = ct.List;
		if (list == null)
		{
			return false;
		}
		bool flag = false;
		SPFieldCollection fields = list.Fields;
		List<Guid> list2 = null;
		foreach (SPFieldLink fieldLink in FieldLinks)
		{
			if (!fields.Contains(fieldLink.Id))
			{
				if (list2 == null)
				{
					list2 = new List<Guid>();
				}
				list2.Add(fieldLink.Id);
			}
		}
		if (list2 != null)
		{
			foreach (Guid item in list2)
			{
				SPField fieldById = Fields.GetFieldById(item, bThrowException: false);
				if (fieldById == null)
				{
					continue;
				}
				SPField fieldById2 = fields.GetFieldById(item, bThrowException: false);
				if (fieldById2 != null)
				{
					continue;
				}
				try
				{
					fields.AddFieldAsXmlInternal(fieldById.SchemaXmlWithResourceTokens, addToDefaultView: false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint, isMigration: false, fResetCTCol: false);
				}
				catch (SPException)
				{
					if (!(fieldById is SPFieldCalculated) && string.IsNullOrEmpty(fieldById.DefaultFormula))
					{
						throw;
					}
				}
				if (list.BaseType == SPBaseType.DocumentLibrary && fieldById.Type == SPFieldType.Note && (fieldById as SPFieldMultiLineText).RichText && list.Fields[fieldById.Id] is SPFieldMultiLineText { RichText: not false } sPFieldMultiLineText)
				{
					sPFieldMultiLineText.RichText = false;
					sPFieldMultiLineText.Update();
				}
				flag = true;
			}
		}
		ct = ct.List.ContentTypes[ct.Id];
		return SyncFieldLinks(ct, bCreateFromSTP) || flag;
	}

	private bool SyncFieldLinks(SPContentType ct, bool bCreateFromSTP)
	{
		bool flag = false;
		SPFieldLinkCollection fieldLinks = ct.FieldLinks;
		foreach (SPFieldLink item in fieldLinks)
		{
			if (FieldLinks[item.Id] == null)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			foreach (SPFieldLink fieldLink in FieldLinks)
			{
				SPFieldLink sPFieldLink3 = fieldLinks[fieldLink.Id];
				if (sPFieldLink3 == null)
				{
					flag = true;
					break;
				}
				if (!bCreateFromSTP && (fieldLink.Required != sPFieldLink3.Required || fieldLink.Hidden != sPFieldLink3.Hidden || fieldLink.ReadOnly != sPFieldLink3.ReadOnly || fieldLink.DisplayNameInternal != sPFieldLink3.DisplayNameInternal || fieldLink.XPath != sPFieldLink3.XPath || fieldLink.PIAttribute != sPFieldLink3.PIAttribute || fieldLink.PrimaryPIAttribute != sPFieldLink3.PrimaryPIAttribute || fieldLink.PITarget != sPFieldLink3.PITarget || fieldLink.PrimaryPITarget != sPFieldLink3.PrimaryPITarget || fieldLink.AggregationFunction != sPFieldLink3.AggregationFunction))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			SyncFieldLinksForReal(ct);
		}
		return flag;
	}

	private void SyncFieldLinksForReal(SPContentType ct)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		FieldLinks.Save(xmlTextWriter);
		xmlTextWriter.Flush();
		xmlTextWriter.Close();
		SPFieldLinkCollection sPFieldLinkCollection = new SPFieldLinkCollection();
		sPFieldLinkCollection.Parent = ct;
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.MoveToContent();
		sPFieldLinkCollection.Load(xmlTextReader);
		foreach (SPFieldLink fieldLink in ct.FieldLinks)
		{
			if (!sPFieldLinkCollection.Exists(fieldLink.Id, out var _))
			{
				sPFieldLinkCollection.Add(fieldLink);
			}
		}
		ct.m_fldlnks = sPFieldLinkCollection;
	}

	private bool SyncXmlDocs(SPContentType ct)
	{
		bool result = false;
		foreach (string @namespace in XmlDocuments.Namespaces)
		{
			if (ct.XmlDocuments.Contains(@namespace))
			{
				if (ct.XmlDocuments[@namespace] != XmlDocuments[@namespace])
				{
					ct.XmlDocuments.Delete(@namespace);
					ct.XmlDocuments.AddString(XmlDocuments[@namespace], @namespace);
					result = true;
				}
			}
			else
			{
				ct.XmlDocuments.AddString(XmlDocuments[@namespace], @namespace);
				result = true;
			}
		}
		return result;
	}
}
