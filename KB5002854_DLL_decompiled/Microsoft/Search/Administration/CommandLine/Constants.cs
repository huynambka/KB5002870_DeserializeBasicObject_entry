namespace Microsoft.Search.Administration.CommandLine;

internal class Constants
{
	internal const string SspNameParameter = "ssp";

	internal const string NewLocationParameter = "newlocation";

	internal const string SetStatus = "setstatus";

	internal const string NoReset = "noreset";

	internal const string Force = "force";

	internal const string F = "f";

	internal const string Action = "action";

	internal const string Role = "role";

	internal const string DefaultIndexLocation = "defaultindexlocation";

	internal const string IndexLocation = "indexlocation";

	internal const string FarmContactEMail = "farmcontactemail";

	internal const string FarmPerformanceLevel = "farmperformancelevel";

	internal const string FarmServiceAccount = "farmserviceaccount";

	internal const string FarmServicePassword = "farmservicepassword";

	internal const string FarmContentAccessAccount = "farmcontentaccessaccount";

	internal const string FarmContentAccessPassword = "farmcontentaccesspassword";

	internal const string AttachContentDatabase = "attachcontentdatabase";

	internal const string DetachContentDatabase = "detachcontentdatabase";

	internal const string SearchServer = "searchserver";

	internal const string DatabaseParameter = "database";

	internal const string DatabaseServerParameter = "databaseserver";

	internal const string DatabaseNameParameter = "databasename";

	internal const string SqlAuthLoginParameter = "sqlauthlogin";

	internal const string SqlAuthPasswordParameter = "sqlauthpassword";

	internal const string IdParameter = "id";

	internal const string PluggableSecurityTrimmerTypeNameParameter = "typename";

	internal const string PluggableSecurityTrimmerIsPrePhaseParameter = "isprephase";

	internal const string CrawlRuleParameter = "rulepath";

	internal const string ConfigurationPropertiesParameter = "configprops";

	internal const string REGEXP_PATH = "^[a-zA-Z]:(\\\\[a-zA-Z0-9-._ ]+)+\\\\?$";

	internal const string REGEXP_ACTION = "^list$|^start$|^stop$";

	internal const string REGEXP_ROLE = "^index$|^query$|^indexquery$";

	internal const string REGEXP_EMAIL = "^[^ \\r\\t\\n\\f@]+@[^ \\r\\t\\n\\f@]+$";

	internal const string REGEXP_PERFORMANCELEVEL = "^reduced$|^partlyreduced$|^maximum$";
}
