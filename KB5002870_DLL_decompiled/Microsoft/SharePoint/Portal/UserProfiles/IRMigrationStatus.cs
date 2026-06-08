using System;
using System.Collections.Specialized;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal class IRMigrationStatus
{
	internal const int StaleTimeoutHours = 168;

	private const string MigrationStatusKey = "IRMigrationStatus";

	private const string CorrelationIdKey = "IRMigrationLastCorrelation";

	private const string MigrationStartDateTimeKey = "IRMigrationStartDateTime";

	private const char MigrationStringSeparator = '|';

	internal IRMigrationState MigrationState { get; set; }

	internal DateTime MigrationStateLastUpdatedDateTime { get; set; }

	internal int Retries { get; set; }

	private SPWeb ODBWeb { get; set; }

	internal DateTime MigrationStartDateTime
	{
		get
		{
			string value = ((StringDictionary)(object)ODBWeb.Properties)["IRMigrationStartDateTime"];
			if (!string.IsNullOrEmpty(value))
			{
				return Convert.ToDateTime(value);
			}
			return DateTime.MinValue;
		}
		set
		{
			((StringDictionary)(object)ODBWeb.Properties)["IRMigrationStartDateTime"] = value.ToString("O");
		}
	}

	private IRMigrationStatus(IRMigrationState migrationState, DateTime migrationStateLastUpdatedDateTime, int retries, SPWeb web)
	{
		MigrationState = migrationState;
		MigrationStateLastUpdatedDateTime = migrationStateLastUpdatedDateTime;
		Retries = retries;
		ODBWeb = web;
	}

	internal static IRMigrationStatus GetIRMigrationStatus(SPWeb web)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			throw new SPException("IRMigrationStatus.GetIRMigrationStatus - web is null");
		}
		IRMigrationState migrationState = IRMigrationState.NotStarted;
		DateTime migrationStateLastUpdatedDateTime = DateTime.MinValue;
		int retries = 0;
		if (!string.IsNullOrWhiteSpace(((StringDictionary)(object)web.Properties)["IRMigrationStatus"]))
		{
			try
			{
				string[] array = ((StringDictionary)(object)web.Properties)["IRMigrationStatus"].Split('|');
				migrationState = (IRMigrationState)Enum.Parse(typeof(IRMigrationState), array[0]);
				migrationStateLastUpdatedDateTime = Convert.ToDateTime(array[1]);
				retries = int.Parse(array[2]);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(33646083u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "IRMigrationStatus.GetIRMigrationStatus - Error parsing IR migration status for webId={0}, status={1}, ex={2}", web.ID, ((StringDictionary)(object)web.Properties)["IRMigrationStatus"], ex);
			}
		}
		return new IRMigrationStatus(migrationState, migrationStateLastUpdatedDateTime, retries, web);
	}

	private string Serialize()
	{
		return MigrationState.ToString() + '|'.ToString() + MigrationStateLastUpdatedDateTime.ToString("O") + '|'.ToString() + Retries;
	}

	public override string ToString()
	{
		return Serialize();
	}

	internal void Update()
	{
		bool allowUnsafeUpdates = ODBWeb.AllowUnsafeUpdates;
		ODBWeb.AllowUnsafeUpdates = true;
		try
		{
			MigrationStateLastUpdatedDateTime = DateTime.UtcNow;
			((StringDictionary)(object)ODBWeb.Properties)["IRMigrationStatus"] = Serialize();
			ODBWeb.Properties.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33646084u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "IRMigrationStatus.Update - Error updating IR migration state for webId={0}, status={1}, ex={2}", ODBWeb.ID, ((StringDictionary)(object)ODBWeb.Properties)["IRMigrationStatus"], ex);
			throw;
		}
		finally
		{
			ODBWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal void SetMigrationCorrelation(Guid correlationId)
	{
		try
		{
			((StringDictionary)(object)ODBWeb.Properties)["IRMigrationLastCorrelation"] = correlationId.ToString();
			ODBWeb.Properties.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33646085u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "IRMigrationStatus.SetMigrationCorrelation - Error setting IR migration correlation for webId={0}, correlation={1}, ex={2}", ODBWeb.ID, correlationId, ex);
			throw;
		}
	}
}
