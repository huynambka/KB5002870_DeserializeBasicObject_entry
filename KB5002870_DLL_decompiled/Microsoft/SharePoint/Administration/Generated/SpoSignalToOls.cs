using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SpoSignalToOls : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid OlsCorrelationId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SignalActionType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SignalSuccessfullySent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AppTokenDispatchTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double SignalConversionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AppTokenWaitTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double MintTokenCreationTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double PostTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double TotalTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfAttempts { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ErrorCode { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool LogicalIdConstructedInSpo { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool TokenReadFromCache { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string HttpStatusCode { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string OlsServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double ActionToBatchTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double BatchToSignalTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double TotalTimeUserView { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EntitySet { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ActorId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ListId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UniqueId { get; private set; }

	public SpoSignalToOls(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("OlsCorrelationId", out var value) && value is Guid)
		{
			OlsCorrelationId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SignalActionType", out value))
		{
			SignalActionType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SignalSuccessfullySent", out value) && value is bool)
		{
			SignalSuccessfullySent = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("AppTokenDispatchTime", out value) && value is double)
		{
			AppTokenDispatchTime = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("SignalConversionTime", out value) && value is double)
		{
			SignalConversionTime = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AppTokenWaitTime", out value) && value is double)
		{
			AppTokenWaitTime = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("MintTokenCreationTime", out value) && value is double)
		{
			MintTokenCreationTime = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("PostTime", out value) && value is double)
		{
			PostTime = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalTime", out value) && value is double)
		{
			TotalTime = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfAttempts", out value) && value is int)
		{
			NumberOfAttempts = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ErrorCode", out value))
		{
			ErrorCode = value as string;
		}
		if (entry.CustomProperties.TryGetValue("LogicalIdConstructedInSpo", out value) && value is bool)
		{
			LogicalIdConstructedInSpo = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("TokenReadFromCache", out value) && value is bool)
		{
			TokenReadFromCache = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("HttpStatusCode", out value))
		{
			HttpStatusCode = value as string;
		}
		if (entry.CustomProperties.TryGetValue("OlsServerName", out value))
		{
			OlsServerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TenantId", out value))
		{
			TenantId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ActionToBatchTime", out value) && value is double)
		{
			ActionToBatchTime = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("BatchToSignalTime", out value) && value is double)
		{
			BatchToSignalTime = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalTimeUserView", out value) && value is double)
		{
			TotalTimeUserView = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value))
		{
			SiteId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EntitySet", out value))
		{
			EntitySet = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ActorId", out value))
		{
			ActorId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAgent", out value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ListId", out value))
		{
			ListId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WebId", out value))
		{
			WebId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UniqueId", out value))
		{
			UniqueId = value as string;
		}
	}
}
