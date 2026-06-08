namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverDbMirrorState
{
	AutomaticFailover = 8,
	Disabled = 9,
	ManualFailover = 7,
	NoQuorum = 10,
	NotificationCount = 14,
	NullNotification = 0,
	PrimaryCatchingUp = 13,
	PrimaryDied = 5,
	PrimaryRunningExposed = 12,
	SecondaryCatchingUp = 11,
	SecondaryDied = 6,
	ShippingAsPrimary = 1,
	ShippingAsPrimaryNoWitness = 2,
	ShippingAsSecondary = 3,
	ShippingAsSecondaryNoWitness = 4
}
