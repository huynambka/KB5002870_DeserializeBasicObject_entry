using System;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200127F RID: 4735
	public enum SPAppUIState
	{
		// Token: 0x04006E6C RID: 28268
		Uninstalled,
		// Token: 0x04006E6D RID: 28269
		InstalledOk,
		// Token: 0x04006E6E RID: 28270
		InstalledFailedUpdateTryAgain,
		// Token: 0x04006E6F RID: 28271
		InstalledNormalUpdateAvailable,
		// Token: 0x04006E70 RID: 28272
		InstalledProblemWithUpgradeTryAgain,
		// Token: 0x04006E71 RID: 28273
		UpdateManuallyCancelledShowSameAsNormalUpdateAvailable,
		// Token: 0x04006E72 RID: 28274
		UserCancelledUpdateRollingBack,
		// Token: 0x04006E73 RID: 28275
		InitializedMiddownload,
		// Token: 0x04006E74 RID: 28276
		InitializedDidntInstallRemoveOrInstallShouldWork,
		// Token: 0x04006E75 RID: 28277
		InitializedInstallFailedCanRetry,
		// Token: 0x04006E76 RID: 28278
		InstallingSomeTroubleCanRetryMightNeedAdmin,
		// Token: 0x04006E77 RID: 28279
		UpgradeStuckCanRetry,
		// Token: 0x04006E78 RID: 28280
		UpgradeStuckOMEXWantsUnstuckNowCallAdmin,
		// Token: 0x04006E79 RID: 28281
		InitializedDownloadInvalidatedUninstallTryAgain,
		// Token: 0x04006E7A RID: 28282
		SomethingWentWrongThenWeBrokeUninstallAndAreStuck,
		// Token: 0x04006E7B RID: 28283
		SystemDecidedToRemoveAppEverythingWorking,
		// Token: 0x04006E7C RID: 28284
		UninstallingInError,
		// Token: 0x04006E7D RID: 28285
		UserTriedToRemoveButWeAreStuckOnUninstall,
		// Token: 0x04006E7E RID: 28286
		UninstallingInErrorOMEXSomethingWrongDoSameAsUpdateForOMEX,
		// Token: 0x04006E7F RID: 28287
		InstalledProblemWithUpgradeTryAgainImmediately,
		// Token: 0x04006E80 RID: 28288
		UpdateHadAnIssueWeAreRollingBack,
		// Token: 0x04006E81 RID: 28289
		InstalledFlagged,
		// Token: 0x04006E82 RID: 28290
		InstalledWithdrawnUpdateAvailable,
		// Token: 0x04006E83 RID: 28291
		InstalledWithdrawn,
		// Token: 0x04006E84 RID: 28292
		InstalledFlaggedUpdateAvailable,
		// Token: 0x04006E85 RID: 28293
		InstalledUpdateImmediatelyUpdateAvailable,
		// Token: 0x04006E86 RID: 28294
		InstalledRevoked,
		// Token: 0x04006E87 RID: 28295
		InstalledRevokedUpdateAvailable,
		// Token: 0x04006E88 RID: 28296
		SomethingWentWrongKillbitting,
		// Token: 0x04006E89 RID: 28297
		WeAreMidKillingAnApp,
		// Token: 0x04006E8A RID: 28298
		Disabled,
		// Token: 0x04006E8B RID: 28299
		InstalledRemoved,
		// Token: 0x04006E8C RID: 28300
		InstalledRemovedUpdateAvailable,
		// Token: 0x04006E8D RID: 28301
		InstallingInProgress,
		// Token: 0x04006E8E RID: 28302
		RegisteringInstall,
		// Token: 0x04006E8F RID: 28303
		UninstallingNormal,
		// Token: 0x04006E90 RID: 28304
		UserDecidedToRemoveAppEverythingWorking,
		// Token: 0x04006E91 RID: 28305
		NotPossible,
		// Token: 0x04006E92 RID: 28306
		UpgradingEverythingGood,
		// Token: 0x04006E93 RID: 28307
		RegisteringUpdate,
		// Token: 0x04006E94 RID: 28308
		UpdateDownloadInProgress,
		// Token: 0x04006E95 RID: 28309
		UpdateDownloadFailed,
		// Token: 0x04006E96 RID: 28310
		SecretRolling,
		// Token: 0x04006E97 RID: 28311
		SecretRollingInError
	}
}
