using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Publishing.Internal.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDeploymentPath : DisposableListItemWrapper
{
	internal static class FieldNames
	{
		internal const string Name = "Name";

		internal const string Title = "Title";

		internal const string Description = "Description";

		internal const string IdGuid = "ItemId_Guid";

		internal const string IsPathEnabled = "IsPathEnabled";

		internal const string SourceServerUrl = "SourceServerUrl";

		internal const string SourceSiteCollection = "SourceSiteCollection";

		internal const string AuthenticationType = "AuthenticationType";

		internal const string CredentialId = "CredentialId";

		internal const string QuickDeployJobId = "QuickDeployJobId";

		internal const string DestinationAdminServerUrl = "DestinationAdminServerUrl";

		internal const string DestinationServerUrl = "DestinationServerUrl";

		internal const string DestinationSiteCollection = "DestinationSiteCollection";

		internal const string IncludeUserInfoDateTime = "includeUserInfoDateTime";

		internal const string IncludeSecurity = "IncludeSecurity";

		internal const string DeploymentStatus = "DeploymentStatus";

		internal const string KeepTemporaryFiles = "KeepTemporaryFiles";

		internal const string EnableEventReceivers = "EnableEventReceivers";

		internal const string EnableCompression = "EnableCompression";
	}

	internal static class DeprecatedFieldNames
	{
		internal const string IncludeAuthorEditInfo = "IncludeAuthorEditInfo";

		internal const string Id = "ItemId";
	}

	internal const int PathNameMaxLength = 60;

	internal const string AuthenticationTypeWindows = "ntlm";

	internal const string RootSiteCollectionUrl = "/";

	private SPListItem pathItem;

	private ContentDeploymentPathCredential credential;

	private ContentDeploymentJob quickDeployJob;

	private DeploymentStatusDictionary deploymentStatusDictionary;

	private bool isNewlyCreated;

	private bool isPathRenamed;

	private ContentDeploymentPathCollection parentCollection;

	internal override SPListItem ListItem => pathItem;

	public string Name
	{
		get
		{
			object obj = ((SPItem)pathItem)["Name"];
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}
		set
		{
			if (string.Compare(Name, value, StringComparison.Ordinal) != 0)
			{
				ValidateName(value, isPathRenamed: true);
				((SPItem)pathItem)["Name"] = value;
				((SPItem)pathItem)["Title"] = value;
				if (QuickDeployJob != null)
				{
					string formattedString = Resources.GetFormattedString("CDQuickDeployJobName", value);
					QuickDeployJob.Name = formattedString;
				}
				isPathRenamed = true;
			}
		}
	}

	public string Description
	{
		get
		{
			object obj = ((SPItem)pathItem)["Description"];
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}
		set
		{
			((SPItem)pathItem)["Description"] = value;
		}
	}

	public Guid Id
	{
		get
		{
			return GetPathId(pathItem);
		}
		private set
		{
			((SPItem)pathItem)["ItemId_Guid"] = value;
		}
	}

	public bool IsPathEnabled
	{
		get
		{
			object fieldValue = ((SPItem)pathItem)["IsPathEnabled"];
			return Store.GetBooleanFromWssBooleanFieldValue(fieldValue);
		}
		set
		{
			((SPItem)pathItem)["IsPathEnabled"] = Store.GetWssBooleanFieldValueFromBoolean(value);
		}
	}

	internal Guid QuickDeployJobId
	{
		get
		{
			if (((SPItem)pathItem)["QuickDeployJobId"] == null || string.IsNullOrEmpty(((SPItem)pathItem)["QuickDeployJobId"].ToString()))
			{
				return Guid.Empty;
			}
			return new Guid(((SPItem)pathItem)["QuickDeployJobId"].ToString());
		}
		private set
		{
			((SPItem)pathItem)["QuickDeployJobId"] = value;
		}
	}

	public ContentDeploymentJob QuickDeployJob
	{
		get
		{
			if (quickDeployJob == null && QuickDeployJobId != Guid.Empty)
			{
				quickDeployJob = ContentDeploymentJob.GetInstance(QuickDeployJobId);
			}
			return quickDeployJob;
		}
	}

	public ContentDeploymentPathCollection ParentCollection => parentCollection;

	public ContentDeploymentJobCollection Jobs
	{
		get
		{
			ULS.SendTraceTag(895841896u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Jobs(): Begin: pathName: '{0}'.", Name);
			SPList cDJobsList = DeploymentFeatureHandler.GetCDJobsList(pathItem.ParentList.ParentWeb);
			SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "PathId", (SPFieldType)2, Id.ToString());
			camlQuery.RowLimit = 2000u;
			SPListItemCollection items = cDJobsList.GetItems(camlQuery);
			ContentDeploymentJobCollection result = new ContentDeploymentJobCollection(items);
			ULS.SendTraceTag(895841897u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Jobs(): End: pathName: '{0}'.", Name);
			return result;
		}
	}

	public Uri SourceServerUri
	{
		get
		{
			object obj = ((SPItem)pathItem)["SourceServerUrl"];
			return new Uri((obj == null) ? string.Empty : obj.ToString());
		}
		set
		{
			ValidateEditModeChanges("SourceServerUri");
			CommonUtilities.ConfirmNotNull(value, "SourceServerUri");
			string text = value.ToString();
			CommonUtilities.ConfirmNotNullOrEmpty(text, "SourceServerUri");
			((SPItem)pathItem)["SourceServerUrl"] = text;
		}
	}

	public string SourceSiteCollection
	{
		get
		{
			object obj = ((SPItem)pathItem)["SourceSiteCollection"];
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}
		set
		{
			ValidateEditModeChanges("SourceSiteCollection");
			CommonUtilities.ConfirmNotNull(value, "SourceSiteCollection");
			string text = value.ToString();
			CommonUtilities.ConfirmNotNullOrEmpty(text, "SourceSiteCollection");
			((SPItem)pathItem)["SourceSiteCollection"] = text;
		}
	}

	internal string SourceSiteUrl
	{
		get
		{
			Uri uri = new Uri(SourceServerUri, SourceSiteCollection);
			return uri.ToString();
		}
	}

	public Uri DestinationAdminServerUri
	{
		get
		{
			object obj = ((SPItem)pathItem)["DestinationAdminServerUrl"];
			return new Uri((obj == null) ? string.Empty : obj.ToString());
		}
		set
		{
			ValidateEditModeChanges("DestinationAdminServerUri");
			CommonUtilities.ConfirmNotNull(value, "DestinationAdminServerUri");
			string text = value.ToString();
			CommonUtilities.ConfirmNotNullOrEmpty(text, "DestinationAdminServerUri");
			((SPItem)pathItem)["DestinationAdminServerUrl"] = text;
		}
	}

	public Uri DestinationServerUri
	{
		get
		{
			object obj = ((SPItem)pathItem)["DestinationServerUrl"];
			return new Uri((obj == null) ? string.Empty : obj.ToString());
		}
		set
		{
			ValidateEditModeChanges("DestinationServerUri");
			CommonUtilities.ConfirmNotNull(value, "DestinationServerUri");
			string text = value.ToString();
			CommonUtilities.ConfirmNotNullOrEmpty(text, "DestinationServerUri");
			((SPItem)pathItem)["DestinationServerUrl"] = text;
		}
	}

	public string DestinationSiteCollection
	{
		get
		{
			object obj = ((SPItem)pathItem)["DestinationSiteCollection"];
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}
		set
		{
			ValidateEditModeChanges("DestinationSiteCollection");
			CommonUtilities.ConfirmNotNull(value, "DestinationSiteCollection");
			string text = value.ToString();
			CommonUtilities.ConfirmNotNullOrEmpty(text, "DestinationSiteCollection");
			((SPItem)pathItem)["DestinationSiteCollection"] = text;
		}
	}

	internal string DestinationSiteUrl
	{
		get
		{
			Uri uri = new Uri(DestinationServerUri, DestinationSiteCollection);
			return uri.ToString();
		}
	}

	public string AuthenticationType
	{
		get
		{
			object obj = ((SPItem)pathItem)["AuthenticationType"];
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "AuthenticationType");
			string text = value.ToString();
			((SPItem)pathItem)["AuthenticationType"] = text;
		}
	}

	public string UserId
	{
		get
		{
			return Credential.UserId;
		}
		set
		{
			Credential.UserId = value;
		}
	}

	public string Password
	{
		get
		{
			return "******";
		}
		set
		{
			Credential.Password = SPSecureString.FromString(value);
		}
	}

	public SPImportUserInfoDateTimeOption IncludeUserInfoDateTime
	{
		get
		{
			return (SPImportUserInfoDateTimeOption)int.Parse(((SPItem)pathItem)["includeUserInfoDateTime"].ToString(), CultureInfo.InvariantCulture);
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected I4, but got Unknown
			((SPItem)pathItem)["includeUserInfoDateTime"] = (int)value;
		}
	}

	public SPIncludeSecurity IncludeSecurity
	{
		get
		{
			return (SPIncludeSecurity)int.Parse(((SPItem)pathItem)["IncludeSecurity"].ToString(), CultureInfo.InvariantCulture);
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected I4, but got Unknown
			((SPItem)pathItem)["IncludeSecurity"] = (int)value;
		}
	}

	public DeploymentStatusDictionary DeploymentStatusDictionary
	{
		get
		{
			if (deploymentStatusDictionary == null)
			{
				object obj = ((SPItem)pathItem)["DeploymentStatus"];
				if (obj == null)
				{
					deploymentStatusDictionary = new DeploymentStatusDictionary();
				}
				else
				{
					string serializedXml = obj.ToString();
					deploymentStatusDictionary = DeploymentStatusDictionary.DeserializeFromXml(serializedXml);
				}
			}
			return deploymentStatusDictionary;
		}
	}

	public bool EnableEventReceivers
	{
		get
		{
			object fieldValue = ((SPItem)pathItem)["EnableEventReceivers"];
			return Store.GetBooleanFromWssBooleanFieldValue(fieldValue);
		}
		set
		{
			((SPItem)pathItem)["EnableEventReceivers"] = Store.GetWssBooleanFieldValueFromBoolean(value);
		}
	}

	public bool EnableCompression
	{
		get
		{
			object fieldValue = ((SPItem)pathItem)["EnableCompression"];
			return Store.GetBooleanFromWssBooleanFieldValue(fieldValue);
		}
		set
		{
			((SPItem)pathItem)["EnableCompression"] = Store.GetWssBooleanFieldValueFromBoolean(value);
		}
	}

	public TemporaryFilesOption KeepTemporaryFiles
	{
		get
		{
			if (((SPItem)pathItem)["KeepTemporaryFiles"] == null)
			{
				return TemporaryFilesOption.Never;
			}
			return (TemporaryFilesOption)int.Parse(((SPItem)pathItem)["KeepTemporaryFiles"].ToString(), CultureInfo.InvariantCulture);
		}
		set
		{
			((SPItem)pathItem)["KeepTemporaryFiles"] = (int)value;
		}
	}

	private Guid CredentialId
	{
		get
		{
			return new Guid(((SPItem)pathItem)["CredentialId"].ToString());
		}
		set
		{
			((SPItem)pathItem)["CredentialId"] = value;
		}
	}

	private ContentDeploymentPathCredential Credential
	{
		get
		{
			if ((SPPersistedObject)(object)credential == (SPPersistedObject)null)
			{
				credential = ContentDeploymentPathCredential.GetInstance(CredentialId);
			}
			return credential;
		}
	}

	internal override void Initialize(SPListItem pathItem)
	{
		Initialize(pathItem, isNewlyCreated: false);
	}

	internal override void Initialize(SPListItem pathItem, bool isNewlyCreated)
	{
		ULS.SendTraceTag(895841892u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Initialize(): Begin.");
		this.pathItem = pathItem;
		this.isNewlyCreated = isNewlyCreated;
		if (this.isNewlyCreated)
		{
			ULS.SendTraceTag(895841893u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Initialize(): Initializing a newly created path.");
			Id = Guid.NewGuid();
			IsPathEnabled = true;
			credential = ContentDeploymentPathCredential.CreateNew(Id);
			CredentialId = ((SPPersistedObject)credential).Id;
			AuthenticationType = "ntlm";
			IncludeUserInfoDateTime = (SPImportUserInfoDateTimeOption)0;
			IncludeSecurity = (SPIncludeSecurity)2;
			EnableCompression = true;
			EnableEventReceivers = false;
			ULS.SendTraceTag(895841894u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Initialize(): Creating a quick-deploy job.");
		}
		ULS.SendTraceTag(895841895u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Initialize(): End.");
	}

	internal ContentDeploymentPath(ContentDeploymentPathCollection inParentCollection)
	{
		parentCollection = inParentCollection;
		isNewlyCreated = true;
	}

	internal ContentDeploymentPath(SPListItem pathItem, ContentDeploymentPathCollection inParentCollection)
	{
		parentCollection = inParentCollection;
		Initialize(pathItem, isNewlyCreated: false);
	}

	private ContentDeploymentPath(SPListItem pathItem, bool isNewlyCreated)
	{
		Initialize(pathItem, isNewlyCreated);
	}

	private void ValidateEditModeChanges(string propertyName)
	{
		if (!isNewlyCreated)
		{
			throw new ContentDeploymentException(Resources.GetFormattedString("ErrorCannotEditCDPathPropertyForAnExistingPath", Name, propertyName));
		}
	}

	private void ValidateSourceDestinationPipe()
	{
		CamlQueryHelper camlQueryHelper = new CamlQueryHelper();
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "SourceServerUrl", (SPFieldType)2, SourceServerUri.ToString());
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "SourceSiteCollection", (SPFieldType)2, SourceSiteCollection);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "DestinationServerUrl", (SPFieldType)2, DestinationServerUri.ToString());
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "DestinationSiteCollection", (SPFieldType)2, DestinationSiteCollection);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "DestinationAdminServerUrl", (SPFieldType)2, DestinationAdminServerUri.ToString());
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		SPQuery query = camlQueryHelper.Query;
		query.RowLimit = 2u;
		SPListItemCollection items = pathItem.ParentList.GetItems(query);
		if ((isNewlyCreated && ((SPBaseCollection)items).Count >= 1) || (!isNewlyCreated && ((SPBaseCollection)items).Count > 1))
		{
			throw new ArgumentException(Resources.GetString("CDErrorDuplicateSourceDestTuple"));
		}
		camlQueryHelper = new CamlQueryHelper();
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "SourceServerUrl", (SPFieldType)2, DestinationServerUri.ToString());
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "SourceSiteCollection", (SPFieldType)2, DestinationSiteCollection);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "DestinationServerUrl", (SPFieldType)2, SourceServerUri.ToString());
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "DestinationSiteCollection", (SPFieldType)2, SourceSiteCollection);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		query = camlQueryHelper.Query;
		query.RowLimit = 2u;
		items = pathItem.ParentList.GetItems(query);
		if (((SPBaseCollection)items).Count >= 1)
		{
			throw new ArgumentException(Resources.GetFormattedString("CDErrorCircularDeployment", CommonUtilities.ConcatUrls(DestinationServerUri.ToString(), DestinationSiteCollection), CommonUtilities.ConcatUrls(SourceServerUri.ToString(), SourceSiteCollection)));
		}
		camlQueryHelper = new CamlQueryHelper();
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "DestinationServerUrl", (SPFieldType)2, DestinationServerUri.ToString());
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "DestinationSiteCollection", (SPFieldType)2, DestinationSiteCollection);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "DestinationAdminServerUrl", (SPFieldType)2, DestinationAdminServerUri.ToString());
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
		query = camlQueryHelper.Query;
		query.RowLimit = 2u;
		items = pathItem.ParentList.GetItems(query);
		if (((SPBaseCollection)items).Count > 1 || (((SPBaseCollection)items).Count == 1 && !RepresentsSamePath(items[0], Id)))
		{
			throw new ArgumentException(Resources.GetFormattedString("CDErrorDuplicateTargetDeployment", CommonUtilities.ConcatUrls(DestinationServerUri.ToString(), DestinationSiteCollection)));
		}
	}

	private static bool RepresentsSamePath(SPListItem listItem, Guid pathId)
	{
		bool result = false;
		if (listItem != null && ((SPItem)listItem).Fields.ContainsField("ItemId_Guid"))
		{
			result = pathId == GetPathId(listItem);
		}
		return result;
	}

	private static Guid GetPathId(SPListItem listItem)
	{
		return new Guid(((SPItem)listItem)["ItemId_Guid"].ToString());
	}

	private void ValidateName(string pathName, bool isPathRenamed)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(pathName, "Name");
		if (pathName.Length > 60)
		{
			throw new ArgumentException(Resources.GetString("CDErrorPathNameTooLOng"));
		}
		SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "Name", (SPFieldType)2, pathName);
		camlQuery.RowLimit = 2u;
		SPListItemCollection items = pathItem.ParentList.GetItems(camlQuery);
		if (((isNewlyCreated || isPathRenamed) && ((SPBaseCollection)items).Count >= 1) || (!isNewlyCreated && ((SPBaseCollection)items).Count > 1))
		{
			throw new ArgumentException(Resources.GetString("CDErrorDuplicateCDPathName"));
		}
	}

	private void Validate()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		ValidateName(Name, isPathRenamed);
		ValidateSourceDestinationPipe();
		CommonUtilities.ConfirmNotNullOrEmpty(SourceServerUri.ToString(), "SourceServerUri");
		CommonUtilities.ConfirmNotNullOrEmpty(SourceSiteCollection.ToString(), "SourceSiteCollection");
		CommonUtilities.ConfirmNotNullOrEmpty(DestinationAdminServerUri.ToString(), "DestinationAdminServerUri");
		CommonUtilities.ConfirmNotNullOrEmpty(DestinationServerUri.ToString(), "DestinationServerUri");
		CommonUtilities.ConfirmNotNullOrEmpty(DestinationSiteCollection.ToString(), "DestinationSiteCollection");
		if (string.Compare(SourceSiteUrl, DestinationSiteUrl, StringComparison.OrdinalIgnoreCase) == 0)
		{
			throw new ContentDeploymentException(Resources.GetString("CDErrorInvalidSiteCollection"));
		}
		Guid guid = Guid.Empty;
		SPSite val = new SPSite(SourceSiteUrl);
		try
		{
			if ((SPPersistedObject)(object)val.ContentDatabase != (SPPersistedObject)null)
			{
				guid = ((SPPersistedObject)val.ContentDatabase).Id;
			}
			CheckSourceStatusAndThrow();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		GetRemoteAdminServerUrlToUse();
		try
		{
			SPSite val2 = new SPSite(DestinationSiteUrl);
			try
			{
				if ((SPPersistedObject)(object)val2.ContentDatabase != (SPPersistedObject)null && ((SPPersistedObject)val2.ContentDatabase).Id == guid)
				{
					throw new ContentDeploymentException(Resources.GetString("CDErrorSameContentDBDeployment"));
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
		}
		catch (SPException)
		{
		}
	}

	private static NetworkCredential GetRemoteCredential(string userId, string password)
	{
		NetworkCredential networkCredential = null;
		CommonUtilities.SplitDomainUserNames(userId, out var domainName, out var userName);
		if (string.IsNullOrEmpty(domainName))
		{
			return new NetworkCredential(userId, password);
		}
		return new NetworkCredential(userName, password, domainName);
	}

	internal CredentialCache GetCredentialCache(string url)
	{
		return GetCredentialCache(url, Credential.UserId, SPSecureString.ToString(Credential.Password), AuthenticationType);
	}

	internal static CredentialCache GetCredentialCache(string url, string userName, string password, string authenticationType)
	{
		NetworkCredential remoteCredential = GetRemoteCredential(userName, password);
		CredentialCache credentialCache = new CredentialCache();
		credentialCache.Add(new Uri(url), authenticationType, remoteCredential);
		return credentialCache;
	}

	internal string GetRemoteAdminServerUrlToUse()
	{
		ContentDeploymentRemoteImportSoapClient contentDeploymentRemoteImportSoapClient = null;
		try
		{
			string text = DestinationAdminServerUri.ToString();
			contentDeploymentRemoteImportSoapClient = new ContentDeploymentRemoteImportSoapClient(text);
			contentDeploymentRemoteImportSoapClient.Credentials = GetCredentialCache(text);
			contentDeploymentRemoteImportSoapClient.PreAuthenticate = true;
			string remoteAdminServerUrl = contentDeploymentRemoteImportSoapClient.GetRemoteAdminServerUrl();
			if (string.IsNullOrEmpty(remoteAdminServerUrl))
			{
				return text;
			}
			return remoteAdminServerUrl;
		}
		finally
		{
			contentDeploymentRemoteImportSoapClient?.Dispose();
		}
	}

	public VirtualServerInformation[] GetVirtualServersInformation()
	{
		string text = DestinationAdminServerUri.ToString();
		CredentialCache credentialCache = GetCredentialCache(text);
		return GetVirtualServersInformation(text, credentialCache);
	}

	public static VirtualServerInformation[] GetVirtualServersInformation(string destinationAdminServerUrl, ICredentials credentials)
	{
		ContentDeploymentRemoteImportSoapClient contentDeploymentRemoteImportSoapClient = null;
		try
		{
			contentDeploymentRemoteImportSoapClient = new ContentDeploymentRemoteImportSoapClient(destinationAdminServerUrl);
			contentDeploymentRemoteImportSoapClient.Credentials = credentials;
			contentDeploymentRemoteImportSoapClient.PreAuthenticate = true;
			return contentDeploymentRemoteImportSoapClient.GetVirtualServersInformation();
		}
		finally
		{
			contentDeploymentRemoteImportSoapClient?.Dispose();
		}
	}

	public string[] GetSiteCollectionNames(string virtualServerUrl)
	{
		string text = DestinationAdminServerUri.ToString();
		CredentialCache credentialCache = GetCredentialCache(text);
		return GetSiteCollectionNames(virtualServerUrl, text, credentialCache);
	}

	public static string[] GetSiteCollectionNames(string virtualServerUrl, string destinationAdminServerUrl, ICredentials credentials)
	{
		ContentDeploymentRemoteImportSoapClient contentDeploymentRemoteImportSoapClient = null;
		try
		{
			contentDeploymentRemoteImportSoapClient = new ContentDeploymentRemoteImportSoapClient(destinationAdminServerUrl);
			contentDeploymentRemoteImportSoapClient.Credentials = credentials;
			contentDeploymentRemoteImportSoapClient.PreAuthenticate = true;
			return contentDeploymentRemoteImportSoapClient.GetSiteCollectionNames(virtualServerUrl);
		}
		finally
		{
			contentDeploymentRemoteImportSoapClient?.Dispose();
		}
	}

	public void Update()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		ULS.SendTraceTag(895841898u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Update(): Begin: Updating pathName: '{0}'.", Name);
		ULS.SendTraceTag(895841899u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Update(): Validating path settings");
		Validate();
		bool flag = false;
		if (QuickDeployJob != null)
		{
			SPSite val = new SPSite(SourceSiteUrl);
			try
			{
				if (!PublishingSite.IsPublishingSite(val))
				{
					quickDeployJob.Delete();
					QuickDeployJobId = Guid.Empty;
					quickDeployJob = null;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else
		{
			SPSite val2 = new SPSite(SourceSiteUrl);
			try
			{
				if (PublishingSite.IsPublishingSite(val2))
				{
					quickDeployJob = ContentDeploymentJob.GetAllJobs().Add();
					string formattedString = Resources.GetFormattedString("CDQuickDeployJobName", Name);
					quickDeployJob.Name = formattedString;
					quickDeployJob.Description = formattedString;
					quickDeployJob.IsEnabled = false;
					quickDeployJob.IsQuickDeployJob = true;
					quickDeployJob.JobType = ContentDeploymentJobType.ServerToServer;
					quickDeployJob.Path = this;
					quickDeployJob.ExportMethod = (SPExportMethodType)0;
					quickDeployJob.NotificationSettings = ContentDeploymentNotificationSettings.None;
					QuickDeployJobId = quickDeployJob.Id;
					flag = true;
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		((SPItem)pathItem)["DeploymentStatus"] = DeploymentStatusDictionary.SerializeToXml();
		((SPPersistedObject)Credential).Update();
		((SPItem)pathItem).Update();
		if (flag)
		{
			ULS.SendTraceTag(896219235u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Update(): Creating quick-deploy job: '{0}'.", quickDeployJob.Name);
			quickDeployJob.Update();
			quickDeployJob.TimerJobDefinition.Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
			quickDeployJob.Update();
		}
		else if (isPathRenamed)
		{
			if (quickDeployJob != null)
			{
				quickDeployJob.Update();
			}
			isPathRenamed = false;
		}
		if (isNewlyCreated)
		{
			isNewlyCreated = false;
		}
		ULS.SendTraceTag(896219236u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Update(): End: Updating pathName: '{0}'.", Name);
	}

	public void Delete()
	{
		ULS.SendTraceTag(895841902u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Delete(): Begin: Deleting PathName: '{0}'", Name);
		ListItemBasedReadOnlyCollection<ContentDeploymentJob> jobs = Jobs;
		checked
		{
			for (int num = jobs.Count - 1; num >= 0; num--)
			{
				try
				{
					Jobs[num].Delete();
				}
				catch (Exception ex)
				{
					ULSEvent.eventCmsCDDeleteJobFailed_ss.Send(Name, ex.ToString());
				}
			}
			try
			{
				((SPPersistedObject)Credential).Delete();
			}
			catch (Exception ex2)
			{
				ULSEvent.eventCmsCDDeleteCredFailed_ss.Send(Name, ex2.ToString());
			}
			((SPItem)pathItem).Delete();
			ULS.SendTraceTag(895841903u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.Delete(): End:");
		}
	}

	public ContentDeploymentSourceError[] CheckSourceStatus(int maxErrors)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPSite val = new SPSite(SourceSiteUrl);
		try
		{
			return ContentDeploymentSourceStatus.CheckSourceStatus(val, maxErrors);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void CheckSourceStatusAndThrow()
	{
		if (ContentDeploymentConfiguration.GetInstance().EnableSourceStatusCheck)
		{
			ContentDeploymentSourceError[] array = CheckSourceStatus(1);
			if (array != null && array.Length > 0)
			{
				throw new ContentDeploymentException(string.Format(CultureInfo.InvariantCulture, Resources.GetString("CDErrorSourceStatusCheck"), new object[1] { SourceSiteUrl }));
			}
		}
	}

	public static ContentDeploymentPath GetInstance(string pathName)
	{
		CmsSecurityUtilities.EnsureFarmAdministrator();
		ULS.SendTraceTag(896219237u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.GetInstance(): Begin: pathName: '{0}'", pathName);
		CommonUtilities.ConfirmNotNullOrEmpty(pathName, "pathName");
		SPWeb adminRootWeb = Store.GetAdminRootWeb();
		try
		{
			SPList cDPathList = DeploymentFeatureHandler.GetCDPathList(adminRootWeb);
			SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "Name", (SPFieldType)2, pathName);
			camlQuery.RowLimit = 2u;
			SPListItemCollection items = cDPathList.GetItems(camlQuery);
			if (((SPBaseCollection)items).Count != 1)
			{
				throw new ArgumentOutOfRangeException("pathName", Resources.GetFormattedString("CDErrorPathNotFound", pathName));
			}
			ContentDeploymentPath result = new ContentDeploymentPath(items[0], isNewlyCreated: false);
			ULS.SendTraceTag(895841905u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.GetInstance(): End: pathName: '{0}'", pathName);
			return result;
		}
		catch
		{
			if (adminRootWeb != null)
			{
				adminRootWeb.Dispose();
			}
			throw;
		}
	}

	public static ContentDeploymentPath GetInstance(Guid pathId)
	{
		CmsSecurityUtilities.EnsureFarmAdministrator();
		ULS.SendTraceTag(896219238u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.GetInstance(): Begin: pathId: '{0}'", pathId.ToString());
		SPWeb adminRootWeb = Store.GetAdminRootWeb();
		try
		{
			SPList cDPathList = DeploymentFeatureHandler.GetCDPathList(adminRootWeb);
			SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "ItemId_Guid", (SPFieldType)14, pathId.ToString());
			camlQuery.RowLimit = 2u;
			SPListItemCollection items = cDPathList.GetItems(camlQuery);
			if (((SPBaseCollection)items).Count != 1)
			{
				throw new ArgumentOutOfRangeException("pathId", Resources.GetFormattedString("CDErrorPathNotFound", pathId));
			}
			ContentDeploymentPath result = new ContentDeploymentPath(items[0], isNewlyCreated: false);
			ULS.SendTraceTag(895841907u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.GetInstance(): End: pathId: '{0}'", pathId.ToString());
			return result;
		}
		catch
		{
			if (adminRootWeb != null)
			{
				adminRootWeb.Dispose();
			}
			throw;
		}
	}

	public static ContentDeploymentPathCollection GetAllPaths()
	{
		CmsSecurityUtilities.EnsureFarmAdministrator();
		ULS.SendTraceTag(896219239u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.GetAllPaths(): Begin");
		SPWeb adminRootWeb = Store.GetAdminRootWeb();
		try
		{
			DeploymentFeatureHandler.EnsureFeatureEnabled();
			SPList cDPathList = DeploymentFeatureHandler.GetCDPathList(adminRootWeb);
			ContentDeploymentPathCollection result = new ContentDeploymentPathCollection(cDPathList.Items);
			ULS.SendTraceTag(895841909u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentPath.GetAllPaths(): End");
			return result;
		}
		catch
		{
			if (adminRootWeb != null)
			{
				adminRootWeb.Dispose();
			}
			throw;
		}
	}
}
