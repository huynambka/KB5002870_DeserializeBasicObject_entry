using System;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[Flags]
public enum ExpirationPostActions
{
	None = 0,
	Update = 1,
	Audit = 2,
	RefreshItem = 4,
	OnlyRecalc = 0x10,
	OnlyExempt = 0x20,
	RecalcExpirationDate = 0x11,
	ExemptFromPolicy = 0x21,
	Delete = 0x40,
	Recycle = 0x80,
	UndoCheckOutBeforeUpdate = 0x100,
	KeepCheckedOutToSystem = 0x1000,
	SkipSite = 0x10000,
	Default = 0x13
}
