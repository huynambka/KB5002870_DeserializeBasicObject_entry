using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Internal.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[ServiceContract]
internal interface ISearchApplicationAdminWebService
{
	[OperationContract]
	void IncreaseRegistryVersion();

	[OperationContract]
	long ValidateApplicationPath(string path, long minFreeDiskSpace);

	[OperationContract]
	int GetVersion();

	[OperationContract]
	int GetRegistryVersion();

	[OperationContract]
	bool ReEncryptExistingPasswords(string oldMasterKey);

	[OperationContract]
	bool SetProperty(string propertyName, object value);

	[OperationContract]
	object GetProperty(string propertyName);

	[OperationContract]
	int GetCrawlComponentRegistryVersion(string applicationName);

	[OperationContract]
	int IncrementVersion(int versionIn);

	[OperationContract]
	int SetDefaultGatheringAccount(int versionIn, string account, string password);

	[OperationContract]
	ContentStateInternal GetContentState(int versionIn);

	[OperationContract]
	int SetRetryLimit(int versionIn, int retryLimit);

	[OperationContract]
	int SetContentSourcesMetadata(int versionIn, string metadata);

	[OperationContract]
	bool IsDeleteCrawlInProgress(int versionIn);

	[OperationContract]
	ContentSourceDynamicPropsInternal RefreshContentSource(int versionIn, int id);

	[OperationContract]
	int EditContentSource(int versionIn, string currentUser, int id, string name, string metadata, int hostDepth, int enumerationDepth, bool followDirectories, StartAddressInternal[] startAddresses, byte[] fullCrawlTrigger, byte[] incCrawlTrigger, int crawlPriority, int refreshCrawls, bool enableContinuousCrawls);

	[OperationContract]
	int EditContentSourceWithHttpProtocol(int versionIn, string currentUser, int id, string name, string metadata, int hostDepth, int enumerationDepth, bool followDirectories, StartAddressInternal[] startAddresses, byte[] fullCrawlTrigger, byte[] incCrawlTrigger, int crawlPriority, int refreshCrawls, bool enableContinuousCrawls, uint httpProtocol);

	[OperationContract]
	ContentSourceDynamicPropsInternal StartCrawl(int versionIn, string currentUser, int contentSource, int type);

	[OperationContract]
	ContentSourceDynamicPropsInternal PauseCrawl(int versionIn, string currentUser, int contentSource);

	[OperationContract]
	ContentSourceDynamicPropsInternal ResumeCrawl(int versionIn, string currentUser, int contentSource);

	[OperationContract]
	ContentSourceDynamicPropsInternal StopCrawl(int versionIn, string currentUser, int contentSource);

	[OperationContract]
	ContentSourceDynamicPropsInternal SetContentSourceProperty(int versionIn, int contentSource, string propertyName, object value);

	[OperationContract]
	object GetContentSourceProperty(int versionIn, int contentSource, string propertyName);

	[OperationContract]
	void InstallConnectionStrings(string gathererApplicationName);

	[OperationContract]
	void MountApp(string gathererApplicationName);

	[OperationContract]
	void DismountApp(string applicationName);

	[OperationContract]
	bool IsMounted(string applicationName);

	[OperationContract]
	void RemoveApp(string applicationName, string indexLocation, bool force);

	[OperationContract]
	List<string> GetGathererApplications();

	[OperationContract]
	bool AddApp(ComponentRole role, bool isInReadyState, int id, string localStoragePath, bool master, Guid partitionGuid);

	[OperationContract]
	int RemoveAllGathererApplications();

	[OperationContract]
	TriggerUpdate ValidateScheduleTrigger(int versionIn, byte[] trigger);

	[OperationContract]
	int AddExtension(int versionIn, string currentUser, string ext);

	[OperationContract]
	int RemoveExtension(int versionIn, string currentUser, string ext);

	[OperationContract]
	int ClearExtensionList(int versionIn, string currentUser);

	[OperationContract]
	string[] GetExtensionList(int versionIn);

	[OperationContract]
	int SetIsExtensionIncludeList(int versionIn, bool isInclude);

	[OperationContract]
	bool IsExtensionIncludeList(int versionIn);

	[OperationContract]
	string AddCrawlRule(int versionIn, string currentUser, bool isIncludeRule, string path);

	[OperationContract]
	string AddAdvancedCrawlRule(int versionIn, string currentUser, bool isIncludeRule, bool isAdvancedRegularExpression, string path);

	[OperationContract]
	int RemoveCrawlRule(int versionIn, string currentUser, string path);

	[OperationContract]
	CrawlRuleInternal[] GetCrawlRuleList(int versionIn);

	[OperationContract]
	string UpdateCrawlRule(int versionIn, string currentUser, string path, CrawlRuleInternal rule);

	[OperationContract]
	int ActivateCrawlRule(int versionIn, string path);

	[OperationContract]
	bool TestCrawlRule(int versionIn, string path, string url);

	[OperationContract]
	string TestCrawlRules(int versionIn, string url);

	[OperationContract]
	int SetCrawlRulePriority(int versionIn, string currentUser, string path, int currentPriority, int newPriority);

	[OperationContract]
	int SetCrawlRuleCredentials(int versionIn, string path, int authType, string authString1, string authString2);

	[OperationContract]
	int SetCrawlRuleCredentials2(int versionIn, string currentUser, string path, int authType, string authString1, string authString2, string authString3, string authString4, DateTime lastModified);

	[OperationContract]
	SiteRestrictionInternal[] GetSiteRestrictionList(int versionIn);

	[OperationContract]
	string AddSiteRestriction(int versionIn, string name);

	[OperationContract]
	int RemoveSiteRestriction(int versionIn, string name);

	[OperationContract]
	string AddSitePath(int versionIn, string restrictionName, string path, string contentClass);

	[OperationContract]
	int RemoveSitePath(int versionIn, string restrictionName, string path);

	[OperationContract]
	ContentSourcesInternal GetContentSources(int versionIn);

	[OperationContract]
	int AddContentSource(int versionIn, string currentUser, int type, SharePointCrawlBehavior wssCrawlStyle, string name);

	[OperationContract]
	int RemoveContentSource(int versionIn, string currentUser, int id);

	[OperationContract]
	CrawlMappingInternal[] GetCrawlMappings(int versionIn);

	[OperationContract]
	int AddCrawlMapping(int versionIn, string currentUser, string source, string target);

	[OperationContract]
	int RemoveCrawlMapping(int versionIn, string currentUser, string source);

	[OperationContract]
	string[] ListKnownLotusNotesDatabases(string serverName);

	[OperationContract]
	void DisableCrawlComponent(uint crawlComponentNumber);

	[OperationContract]
	string GetConnectorProperty(string name);

	[OperationContract]
	void SetConnectorProperty(string name, string value);
}
