namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHekatonSlowParamPassReason
{
	ReasonNone,
	ParameterDefaults,
	NamedParameters,
	ParameterConversion,
	ParameterError
}
