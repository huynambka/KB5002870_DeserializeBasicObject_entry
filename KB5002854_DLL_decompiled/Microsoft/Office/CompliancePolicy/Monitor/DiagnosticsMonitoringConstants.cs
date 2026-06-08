using System;

namespace Microsoft.Office.CompliancePolicy.Monitor;

public static class DiagnosticsMonitoringConstants
{
	public static class MonitoringStatuses
	{
		public const string Scheduled = "Scheduled";

		public const string Started = "Started";

		public const string Success = "Success";

		public const string Error = "Error";

		public const string Postponed = "Postponed";
	}

	public static class MonitoringMessages
	{
		private const string ApplyingStartedTemplate = "Applying Rule {0} of Version {1} to Scope {2} of Version {3}";

		private const string ApplyingPostponedTemplate = "Applying postponed for Rule {0} of Version {1} to Scope {2} of Version {3}";

		private const string AppliedSuccessTemplate = "Applied Rule {0} of Version {1} to Scope {2} of Version {3}";

		private const string AppliedErrorTemplate = "Failed to apply Rule {0} of Version {1} to Scope {2} of Version {3}. Error: {4}";

		public static string GetApplyingStartedMessage(Guid ruleId, Guid ruleVersion, Guid scopeId, Guid scopeVersion)
		{
			return $"Applying Rule {ruleId} of Version {ruleVersion} to Scope {scopeId} of Version {scopeVersion}";
		}

		public static string GetApplyingPostponedMessage(Guid ruleId, Guid ruleVersion, Guid scopeId, Guid scopeVersion)
		{
			return $"Applying postponed for Rule {ruleId} of Version {ruleVersion} to Scope {scopeId} of Version {scopeVersion}";
		}

		public static string GetAppliedSuccessMessage(Guid ruleId, Guid ruleVersion, Guid scopeId, Guid scopeVersion)
		{
			return $"Applied Rule {ruleId} of Version {ruleVersion} to Scope {scopeId} of Version {scopeVersion}";
		}

		public static string GetAppliedErrorMessage(Guid ruleId, Guid ruleVersion, Guid scopeId, Guid scopeVersion, string errorMessage)
		{
			return $"Failed to apply Rule {ruleId} of Version {ruleVersion} to Scope {scopeId} of Version {scopeVersion}. Error: {errorMessage}";
		}
	}
}
