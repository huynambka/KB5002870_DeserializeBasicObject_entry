using System;
using System.Configuration;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Linguistics;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class CentralAdminOMHelperBase : IDisposable
{
	private SearchServiceApplication ssa;

	protected string _lastError;

	protected int _numericErrorCode;

	protected SchemaContext _schemaContext;

	protected SpellCheckerContext _spellCheckerContext;

	protected EntityExtractorContext _entityExtractorContext;

	public string LastError => _lastError;

	public int NumericErrorCode => _numericErrorCode;

	public CentralAdminOMHelperBase()
	{
		_lastError = "";
		ssa = GetSearchServiceApplication(Guid.Empty);
	}

	public CentralAdminOMHelperBase(Guid appId)
	{
		_lastError = "";
		ssa = GetSearchServiceApplication(appId);
	}

	public virtual string GetLocalizedLanguageName(string shortLanguageName)
	{
		string result = shortLanguageName;
		switch (shortLanguageName)
		{
		case "EN":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_EN);
			break;
		case "AR":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_AR);
			break;
		case "DE":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_DE);
			break;
		case "ES":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_ES);
			break;
		case "FR":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_FR);
			break;
		case "IT":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_IT);
			break;
		case "JA":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_JA);
			break;
		case "KO":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_KO);
			break;
		case "NL":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_NL);
			break;
		case "NO":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_NO);
			break;
		case "PT":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_PT);
			break;
		case "RU":
			result = StringResourceManager.GetString(LocStringId.FSAdmin_Language_RU);
			break;
		}
		return result;
	}

	protected SchemaContext GetSchemaContext()
	{
		try
		{
			if (_schemaContext == null)
			{
				FASTAdminProxy fASTAdminProxy = ssa.FASTAdminProxy;
				if (fASTAdminProxy == null)
				{
					throw new ConfigurationException(StringResourceManager.GetString(LocStringId.FSAdmin_InValid_Configuration_Error_Message));
				}
				_schemaContext = ssa.FASTAdminProxy.SchemaContext;
			}
			return _schemaContext;
		}
		catch (NullReferenceException ex)
		{
			ULS.SendTraceTag(1731492194u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CentralAdminOMHhelperBase.GetSchemaContext - Schema Context context could not be retrieved. Exception Message: {0} Stacktrace:{1}", ex.Message, ex.StackTrace);
			throw new ConfigurationErrorsException(StringResourceManager.GetString(LocStringId.FSAdmin_InValid_Configuration_Error_Message));
		}
		catch (Exception ex2)
		{
			if (ex2 is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813669u, ULSCat.msoulscat_SEARCH_Admin, ex2);
			_lastError = "Exception thrown creating SchemaContext. Message: " + ex2.Message;
			throw;
		}
	}

	protected SpellCheckerContext GetSpellCheckerContext()
	{
		try
		{
			if (_spellCheckerContext == null)
			{
				_spellCheckerContext = ssa.FASTAdminProxy.SpellCheckerContext;
			}
			return _spellCheckerContext;
		}
		catch (NullReferenceException ex)
		{
			ULS.SendTraceTag(1731492195u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CentralAdminOMHhelperBase.GetSpellCheckerContext - Spell checker Context context could not be retrieved. Exception Message: {0} Stacktrace:{1}", ex.Message, ex.StackTrace);
			throw new ConfigurationErrorsException(StringResourceManager.GetString(LocStringId.FSAdmin_InValid_Configuration_Error_Message));
		}
		catch (Exception ex2)
		{
			if (ex2 is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813671u, ULSCat.msoulscat_SEARCH_Admin, ex2);
			_lastError = "Exception thrown creating SpellCheckerContext. Message: " + ex2.Message;
			throw;
		}
	}

	protected EntityExtractorContext GetEntityExtracorContext()
	{
		try
		{
			if (_entityExtractorContext == null)
			{
				_entityExtractorContext = ssa.FASTAdminProxy.EntityExtractorContext;
			}
			return _entityExtractorContext;
		}
		catch (NullReferenceException ex)
		{
			ULS.SendTraceTag(1731492196u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CentralAdminOMHhelperBase.GetEntityExtracorContext - entity extractor context could not be retrieved. Exception Message: {0} Stacktrace:{1}", ex.Message, ex.StackTrace);
			throw new ConfigurationErrorsException(StringResourceManager.GetString(LocStringId.FSAdmin_InValid_Configuration_Error_Message));
		}
		catch (Exception ex2)
		{
			if (ex2 is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813673u, ULSCat.msoulscat_SEARCH_Admin, ex2);
			_lastError = "Exception thrown creating EntityExtractorContext. Message: " + ex2.Message;
			throw;
		}
	}

	private static SearchServiceApplication GetSearchServiceApplication(Guid appId)
	{
		try
		{
			foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
			{
				if (FSMasterJobDefinition.ISFastSearchServiceApplication(item) && (appId.Equals(Guid.Empty) || appId.Equals(((SPPersistedObject)item).Id)))
				{
					return item;
				}
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(1684813674u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CentralAdminOHhelperBase.GetSearchServiceApplication - SearchServiceApplication could not be retrieved");
			throw;
		}
		return null;
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
	}

	protected static Language GetLanguageFromString(string languageStr)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		foreach (Language value in Enum.GetValues(typeof(Language)))
		{
			if (((object)value).ToString().Equals(languageStr))
			{
				return value;
			}
		}
		return (Language)0;
	}

	protected static string EscapeWildCards(string strToEscape)
	{
		string text = strToEscape.Replace("*", "[*]");
		text = text.Replace("'", "\\'");
		return text.Replace("%", "[%]");
	}

	protected static string GetYesNoLocalized(bool yesNo)
	{
		string result = SPResource.GetString("No", new object[0]);
		switch (yesNo)
		{
		case true:
			result = SPResource.GetString("Yes", new object[0]);
			break;
		case false:
			result = SPResource.GetString("No", new object[0]);
			break;
		}
		return result;
	}
}
