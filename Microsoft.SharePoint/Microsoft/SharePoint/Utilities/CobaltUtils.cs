using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Cobalt;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010F7 RID: 4343
	internal static class CobaltUtils
	{
		// Token: 0x0600AEE4 RID: 44772 RVA: 0x004667A0 File Offset: 0x004649A0
		public static CheckOutType GetCobaltCheckOutTypeFromSPCheckOutType(SPFile.SPCheckOutType spCheckOutType)
		{
			CheckOutType checkOutType;
			switch (spCheckOutType)
			{
			case SPFile.SPCheckOutType.Online:
				checkOutType = CheckOutType.Online;
				break;
			case SPFile.SPCheckOutType.Offline:
				checkOutType = CheckOutType.Offline;
				break;
			default:
				checkOutType = CheckOutType.None;
				break;
			}
			return checkOutType;
		}

		// Token: 0x0600AEE5 RID: 44773 RVA: 0x004667CC File Offset: 0x004649CC
		public static SPFile.SPCheckOutType GetSPCheckOutTypeFromCobaltCheckOutType(CheckOutType cobaltCheckOutType)
		{
			SPFile.SPCheckOutType spcheckOutType;
			switch (cobaltCheckOutType)
			{
			case CheckOutType.Offline:
				spcheckOutType = SPFile.SPCheckOutType.Offline;
				break;
			case CheckOutType.Online:
				spcheckOutType = SPFile.SPCheckOutType.Online;
				break;
			default:
				spcheckOutType = SPFile.SPCheckOutType.None;
				break;
			}
			return spcheckOutType;
		}

		// Token: 0x0600AEE6 RID: 44774 RVA: 0x004667F8 File Offset: 0x004649F8
		public static LockType GetCobaltLockTypeFromSPLockType(SPFile.SPLockType spLockType)
		{
			LockType lockType;
			switch (spLockType)
			{
			case SPFile.SPLockType.Exclusive:
				lockType = LockType.ExclusiveLock;
				break;
			case SPFile.SPLockType.Shared:
				lockType = LockType.SchemaLock;
				break;
			default:
				lockType = LockType.None;
				break;
			}
			return lockType;
		}

		// Token: 0x0600AEE7 RID: 44775 RVA: 0x00466824 File Offset: 0x00464A24
		public static SPFile.SPLockType GetSPLockTypeFromCobaltLockType(LockType cobaltLockType)
		{
			SPFile.SPLockType splockType;
			switch (cobaltLockType)
			{
			case LockType.SchemaLock:
				splockType = SPFile.SPLockType.Shared;
				break;
			case LockType.ExclusiveLock:
				splockType = SPFile.SPLockType.Exclusive;
				break;
			default:
				splockType = SPFile.SPLockType.None;
				break;
			}
			return splockType;
		}

		// Token: 0x0600AEE8 RID: 44776 RVA: 0x00466850 File Offset: 0x00464A50
		public static bool IsFileStoreWithoutThrottlingFlightEnabled()
		{
			return !SPKillSwitch.IsActivated(CobaltUtils.FileStoreThrottlingKillSwitchId, "11/21/2017", "SNAP_FileStoreThrottling");
		}

		// Token: 0x0600AEE9 RID: 44777 RVA: 0x00466869 File Offset: 0x00464A69
		public static bool IsMetadataBlobsDirectWriteToAzureEnabled()
		{
			return CobaltUtils.IsFarmFlightEnabled(ExpFeatureId.FileStoreWriteMetadataBlobsDirectToAzure);
		}

		// Token: 0x0600AEEA RID: 44778 RVA: 0x00466878 File Offset: 0x00464A78
		public static bool IsFarmFlightEnabled(ExpFeatureId featureId)
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(featureId);
		}

		// Token: 0x0600AEEB RID: 44779 RVA: 0x00466890 File Offset: 0x00464A90
		public static SPSecurity.GrantAdditionalPermissionsInScope GrantAdditionalPermissionsInScopeIfRequred(SPBasePermissions effectiveRawPermissions, FilePartitionId filePartitionId)
		{
			SPSecurity.GrantAdditionalPermissionsInScope grantAdditionalPermissionsInScope = null;
			bool flag = filePartitionId == FilePartitionId.WordWacConvertedDocument || filePartitionId == FilePartitionId.O14EditorsTable || filePartitionId == FilePartitionId.CoauthMetadata;
			SPBasePermissions spbasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;
			bool flag2 = spbasePermissions != (spbasePermissions & effectiveRawPermissions);
			if (flag && flag2)
			{
				grantAdditionalPermissionsInScope = new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions);
			}
			return grantAdditionalPermissionsInScope;
		}

		// Token: 0x0600AEEC RID: 44780 RVA: 0x004668E8 File Offset: 0x00464AE8
		public static bool IsUserFlightEnabled(ExpFeatureId featureId)
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, featureId);
		}

		// Token: 0x0600AEED RID: 44781 RVA: 0x0046690C File Offset: 0x00464B0C
		public static string GetCurrentUserLoginName()
		{
			string text;
			string text2;
			if (!SharePointBaseAuditRecord.TryGetCurrentUser(out text, out text2))
			{
				return string.Empty;
			}
			return text;
		}

		// Token: 0x0600AEEE RID: 44782 RVA: 0x0046692C File Offset: 0x00464B2C
		public static ErrorValue MapHResultToCobaltErrorValue(uint hresult, Request request = null)
		{
			if (hresult <= 2147948409U)
			{
				if (hresult <= 2147942554U)
				{
					if (hresult <= 2147942405U)
					{
						if (hresult <= 2147746278U)
						{
							if (hresult == 553779315U)
							{
								goto IL_0356;
							}
							if (hresult != 2147746278U)
							{
								goto IL_0428;
							}
							return ErrorValue.BlockedFileType;
						}
						else
						{
							switch (hresult)
							{
							case 2147749968U:
							case 2147749969U:
							case 2147749970U:
							case 2147749972U:
							case 2147749973U:
								return ErrorValue.GenericVirus;
							case 2147749971U:
								goto IL_0428;
							case 2147749974U:
								return ErrorValue.FileEncrypted;
							default:
								switch (hresult)
								{
								case 2147942402U:
									goto IL_0306;
								case 2147942403U:
									return ErrorValue.PathNotFound;
								case 2147942404U:
									goto IL_0428;
								case 2147942405U:
									break;
								default:
									goto IL_0428;
								}
								break;
							}
						}
					}
					else if (hresult <= 2147942433U)
					{
						if (hresult == 2147942424U)
						{
							return ErrorValue.FileTooLarge;
						}
						if (hresult != 2147942433U)
						{
							goto IL_0428;
						}
						return ErrorValue.FileAlreadyLockedOnServer;
					}
					else if (hresult != 2147942487U)
					{
						if (hresult != 2147942554U)
						{
							goto IL_0428;
						}
						return ErrorValue.MinorVersionLimit;
					}
					else
					{
						if (SPKillSwitch.IsActivated(CobaltUtils.UnhandledExceptionKillSwitchId, "3/13/2018", "UnhandledExceptionKillSwitchId"))
						{
							return ErrorValue.InvalidArgument;
						}
						return ErrorValue.Unknown;
					}
				}
				else if (hresult <= 2147943550U)
				{
					if (hresult <= 2147942606U)
					{
						if (hresult == 2147942558U)
						{
							return ErrorValue.DocumentCheckoutRequired;
						}
						if (hresult != 2147942606U)
						{
							goto IL_0428;
						}
						goto IL_0356;
					}
					else if (hresult != 2147942612U)
					{
						if (hresult != 2147943550U)
						{
							goto IL_0428;
						}
						goto IL_033B;
					}
				}
				else if (hresult <= 2147943860U)
				{
					if (hresult == 2147943660U)
					{
						return ErrorValue.FileUnauthorizedAccess;
					}
					if (hresult != 2147943860U)
					{
						goto IL_0428;
					}
					return ErrorValue.LockRequestFail;
				}
				else
				{
					if (hresult == 2147944216U)
					{
						goto IL_0316;
					}
					if (hresult != 2147948402U && hresult != 2147948409U)
					{
						goto IL_0428;
					}
					return ErrorValue.FileAlreadyLockedOnServer;
				}
				return CobaltUtils.AccessDeniedError(null, request);
			}
			if (hresult <= 2164392045U)
			{
				if (hresult <= 2148735236U)
				{
					if (hresult <= 2148734256U)
					{
						if (hresult == 2148734208U)
						{
							goto IL_033B;
						}
						if (hresult != 2148734256U)
						{
							goto IL_0428;
						}
						return ErrorValue.UnexpectedServerAbort;
					}
					else
					{
						if (hresult != 2148734464U && hresult != 2148735236U)
						{
							goto IL_0428;
						}
						goto IL_033B;
					}
				}
				else if (hresult <= 2164391984U)
				{
					if (hresult == 2164391957U)
					{
						goto IL_033B;
					}
					if (hresult != 2164391984U)
					{
						goto IL_0428;
					}
				}
				else
				{
					switch (hresult)
					{
					case 2164391990U:
						return ErrorValue.FileAlreadyCheckedOutOnServer;
					case 2164391991U:
						goto IL_033B;
					default:
						if (hresult == 2164392014U)
						{
							goto IL_0316;
						}
						switch (hresult)
						{
						case 2164392039U:
							return ErrorValue.FileAlreadyExists;
						case 2164392040U:
						case 2164392042U:
						case 2164392043U:
							goto IL_0428;
						case 2164392041U:
							return ErrorValue.MissingRequiredProps;
						case 2164392044U:
						case 2164392045U:
							return ErrorValue.CanaryError;
						default:
							goto IL_0428;
						}
						break;
					}
				}
			}
			else if (hresult <= 2164392120U)
			{
				if (hresult <= 2164392055U)
				{
					if (hresult != 2164392051U && hresult != 2164392055U)
					{
						goto IL_0428;
					}
					goto IL_0356;
				}
				else
				{
					if (hresult == 2164392073U)
					{
						return ErrorValue.CanceledByEventHandler;
					}
					if (hresult != 2164392120U)
					{
						goto IL_0428;
					}
					return ErrorValue.UnsupportedFileType;
				}
			}
			else if (hresult <= 2164392137U)
			{
				if (hresult == 2164392127U)
				{
					return ErrorValue.DuplicateValueFound;
				}
				switch (hresult)
				{
				case 2164392133U:
				case 2164392134U:
				case 2164392135U:
					return ErrorValue.SharePointValidationFailure;
				case 2164392136U:
					goto IL_0428;
				case 2164392137U:
					return ErrorValue.InvalidLookupParent;
				default:
					goto IL_0428;
				}
			}
			else
			{
				if (hresult == 2164720145U || hresult == 2164720970U)
				{
					goto IL_033B;
				}
				switch (hresult)
				{
				case 2164758019U:
				case 2164758020U:
				case 2164758022U:
				case 2164758024U:
				case 2164758025U:
				case 2164758026U:
				case 2164758028U:
				case 2164758029U:
				case 2164758030U:
				case 2164758031U:
				case 2164758032U:
				case 2164758033U:
				case 2164758034U:
				case 2164758035U:
				case 2164758036U:
					return ErrorValue.KnownVirus;
				case 2164758021U:
				case 2164758023U:
				case 2164758027U:
					return ErrorValue.VirusCleaned;
				default:
					goto IL_0428;
				}
			}
			IL_0306:
			return ErrorValue.FileNotFound;
			IL_0316:
			return ErrorValue.QuotaExceeded;
			IL_033B:
			return ErrorValue.StoreBusyRetryLater;
			IL_0356:
			return ErrorValue.InvalidUrl;
			IL_0428:
			ErrorValue errorValue;
			if (CobaltErrorHresultUtils.IsCobaltHresult((int)hresult))
			{
				errorValue = CobaltErrorHresultUtils.GetErrorValueFromCobaltHresult((int)hresult);
			}
			else
			{
				errorValue = ErrorValue.Unknown;
			}
			return errorValue;
		}

		// Token: 0x0600AEEF RID: 44783 RVA: 0x00466D78 File Offset: 0x00464F78
		public static Error MapHResultToCobaltError(uint hresult, string message = null, Request request = null)
		{
			return new Error(CobaltUtils.MapHResultToCobaltErrorValue(hresult, request), message, 0U)
			{
				ChainedError = new HResultError(hresult, null)
			};
		}

		// Token: 0x0600AEF0 RID: 44784 RVA: 0x00466DA2 File Offset: 0x00464FA2
		public static Error MapHResultToCobaltError(int hresult, string message = null, Request request = null)
		{
			return CobaltUtils.MapHResultToCobaltError((uint)hresult, message, request);
		}

		// Token: 0x0600AEF1 RID: 44785 RVA: 0x00466DAC File Offset: 0x00464FAC
		public static ErrorValue AccessDeniedError(SPSite spSite = null, Request request = null)
		{
			if (spSite == null && SPContext.Current != null)
			{
				spSite = SPContext.Current.Site;
			}
			if (!SPKillSwitch.IsActivated(CobaltUtils.SiteReadOnlyProtocolCheckInCompatibilityShimKillSwitch, "11/30/2017", "FileStore_SiteReadOnlyCompatibilityShim"))
			{
				if (spSite != null && spSite.ReadOnly)
				{
					return ErrorValue.SiteReadOnlyMode;
				}
			}
			else if (spSite != null && spSite.ReadOnly && request != null && request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber != null && request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber.MajorVersion >= 2 && request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber.MinorVersion >= 2)
			{
				return ErrorValue.SiteReadOnlyMode;
			}
			if (SPContext.Current != null)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null)
				{
					ULS.SendTraceTag(17363776U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Is user a site admin? {0}.", new object[] { web.UserIsSiteAdmin });
				}
			}
			return ErrorValue.FileUnauthorizedAccess;
		}

		// Token: 0x0600AEF2 RID: 44786 RVA: 0x00466E8C File Offset: 0x0046508C
		internal static string CachedNewAuthorInSessionKeyForCurrentUser(SPFile spFile)
		{
			try
			{
				StsHostMetadataStorePullCommit stsHostMetadataStorePullCommit = new StsHostMetadataStorePullCommit(spFile, null);
				return StsHostMetadataStorePullCommit.CobaltMetadataKeyPrefix + stsHostMetadataStorePullCommit.CurrentUserNewInSessionKey;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17363777U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "CachedNewAuthorInSessionKeyForCurrentUser failed: {0}", new object[] { ex });
			}
			return null;
		}

		// Token: 0x0600AEF3 RID: 44787 RVA: 0x00466EEC File Offset: 0x004650EC
		internal static void UpdateCachedValuesInPropertyBag(bool? areWeCoauthoring, bool? isNewAuthorInSession, List<object> toRemove, SPFile spFile, string lockId)
		{
			if (spFile == null || !spFile.Exists)
			{
				return;
			}
			List<Tuple<object, object>> list = new List<Tuple<object, object>>();
			if (toRemove == null)
			{
				toRemove = new List<object>();
			}
			if (areWeCoauthoring != null)
			{
				if (areWeCoauthoring.Value)
				{
					if (spFile.Properties["vti_coauthStatusPropertyBag"] == null)
					{
						list.Add(new Tuple<object, object>("vti_coauthStatusPropertyBag", "true"));
					}
				}
				else if (spFile.Properties["vti_coauthStatusPropertyBag"] != null)
				{
					toRemove.Add("vti_coauthStatusPropertyBag");
				}
			}
			if (isNewAuthorInSession != null)
			{
				string text = CobaltUtils.CachedNewAuthorInSessionKeyForCurrentUser(spFile);
				if (text != null)
				{
					if (isNewAuthorInSession.Value)
					{
						if (spFile.Properties[text] == null)
						{
							list.Add(new Tuple<object, object>(text, "true"));
						}
					}
					else if (spFile.Properties[text] != null)
					{
						toRemove.Add(text);
					}
				}
			}
			if (list.Count > 0 || toRemove.Count > 0)
			{
				CobaltUtils.UpdatePropertyBag(spFile, lockId, list, toRemove);
			}
		}

		// Token: 0x0600AEF4 RID: 44788 RVA: 0x00466FDC File Offset: 0x004651DC
		private static void UpdatePropertyBag(SPFile spFile, string lockId, IEnumerable<Tuple<object, object>> argsToAdd, IEnumerable<object> argsToRemove)
		{
			try
			{
				object obj = null;
				Hashtable hashtable = new Hashtable();
				foreach (object obj2 in argsToRemove)
				{
					hashtable[obj2] = null;
				}
				foreach (Tuple<object, object> tuple in argsToAdd)
				{
					hashtable[tuple.Item1] = tuple.Item2;
				}
				SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
				using (SPEventExecutionScope.CreateEventExecutionFiringScope(false))
				{
					string text = null;
					spFile.UpdateSpecificProperties(obj, false, true, false, false, null, lockId, out text, default(Guid), true, false);
				}
			}
			catch (SPException ex)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "SpErrorCode:{0}\n{1}", new object[]
				{
					ex.ErrorCode.ToString("x", CultureInfo.InvariantCulture),
					ex.ToString()
				});
				ULS.SendTraceTag(17363778U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "UpdatePropertyBag Threw SPException {0}\n{1}}", new object[] { text2, ex });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17363779U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "UpdatePropertyBag Threw {0}", new object[] { ex2 });
			}
		}

		// Token: 0x0600AEF5 RID: 44789 RVA: 0x0046718C File Offset: 0x0046538C
		public static ExpectedStoreAccess GetExpectedAccess(SPFile spFile)
		{
			ExpectedStoreAccess expectedStoreAccess;
			using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "GetExpectedAccess", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CobaltUtils.cs", 605))
			{
				using (new SPMonitoredScope("Cobalt: Managed Head GetExpectedAccess", 120000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					uint num = 0U;
					uint num2 = 0U;
					uint num3 = 0U;
					try
					{
						if (!spFile.Exists)
						{
							throw new ErrorException(ErrorValue.FileNotFound, 0U);
						}
						if ((spFile.EffectiveRawPermissions & (SPBasePermissions.ViewListItems | SPBasePermissions.Open)) != (SPBasePermissions.ViewListItems | SPBasePermissions.Open))
						{
							num = SPWin32ErrorHelper.HresultFromWin32(5U);
						}
						if ((spFile.EffectiveRawPermissions & (SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open)) == (SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open))
						{
							if (!spFile.ListItemAllFields.Fields.Cast<SPField>().Any<SPField>((SPField field) => field.EnforceUniqueValues))
							{
								goto IL_00C5;
							}
						}
						num2 = SPWin32ErrorHelper.HresultFromWin32(5U);
						IL_00C5:
						if ((spFile.EffectiveRawPermissions & (SPBasePermissions.ViewListItems | SPBasePermissions.ReviewListItems | SPBasePermissions.Open)) == (SPBasePermissions.ViewListItems | SPBasePermissions.ReviewListItems | SPBasePermissions.Open))
						{
							if (!spFile.ListItemAllFields.Fields.Cast<SPField>().Any<SPField>((SPField field) => field.EnforceUniqueValues))
							{
								goto IL_0115;
							}
						}
						num3 = SPWin32ErrorHelper.HresultFromWin32(5U);
						IL_0115:
						if (num2 == 0U && CobaltUtils.IsOneNoteFileType(spFile.Name))
						{
							try
							{
								bool flag = !spFile.RequiresCheckout;
								if (flag)
								{
									SPFieldCollection spfieldCollection = null;
									SPContentType contentType = spFile.Item.ContentType;
									if (contentType != null)
									{
										spfieldCollection = contentType.Fields;
									}
									else
									{
										SPDocumentLibrary documentLibrary = spFile.DocumentLibrary;
										if (documentLibrary != null)
										{
											spfieldCollection = documentLibrary.Fields;
										}
									}
									if (spfieldCollection != null)
									{
										foreach (object obj in spfieldCollection)
										{
											SPField spfield = (SPField)obj;
											if ((spfield.Required || spfield.ValidationFormula != null) && spFile.Item[spfield.InternalName] == null)
											{
												ULS.SendTraceTag(18211023U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Column {0} is either Required = {1} or have validation formula '{2}'", new object[] { spfield.Title, spfield.Required, spfield.ValidationFormula });
												flag = false;
												break;
											}
										}
									}
								}
								if (!flag)
								{
									num2 = SPWin32ErrorHelper.HresultFromWin32(158U);
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(18211024U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "An exception was thrown while checking required properties and property validation.{0}", new object[] { ex });
							}
						}
					}
					catch (UnauthorizedAccessException ex2)
					{
						num = CobaltUtils.HrResultFromException(ex2);
						num2 = num;
						num3 = num;
					}
					expectedStoreAccess = new ExpectedStoreAccess((num == 0U) ? new Error(ErrorValue.Nil, 0U) : CobaltUtils.MapHResultToCobaltError(num, null, null), (num2 == 0U) ? new Error(ErrorValue.Nil, 0U) : CobaltUtils.MapHResultToCobaltError(num2, null, null), (num3 == 0U) ? new Error(ErrorValue.Nil, 0U) : CobaltUtils.MapHResultToCobaltError(num3, null, null));
				}
			}
			return expectedStoreAccess;
		}

		// Token: 0x0600AEF6 RID: 44790 RVA: 0x004674E8 File Offset: 0x004656E8
		private static uint HrResultFromException(Exception e)
		{
			if (e == null)
			{
				return 2147500037U;
			}
			if (e is DirectoryNotFoundException || e is FileNotFoundException)
			{
				return 2147942402U;
			}
			SPException ex = e as SPException;
			if (ex != null)
			{
				return (uint)ex.ErrorCode;
			}
			COMException ex2 = e as COMException;
			if (ex2 != null)
			{
				return (uint)ex2.ErrorCode;
			}
			return (uint)Marshal.GetHRForException(e);
		}

		// Token: 0x0600AEF7 RID: 44791 RVA: 0x0046753C File Offset: 0x0046573C
		public static bool IsOneNoteFileType(string path)
		{
			string text = Path.GetExtension(path);
			if (text == null)
			{
				return false;
			}
			text = text.ToUpperInvariant();
			return text == ".ONE" || text == ".ONETMP" || text == ".ONETOC2";
		}

		// Token: 0x0600AEF8 RID: 44792 RVA: 0x00467584 File Offset: 0x00465784
		public static bool IsOneNoteToc(string path)
		{
			string text = Path.GetExtension(path);
			if (text == null)
			{
				return false;
			}
			text = text.ToUpperInvariant();
			return text == ".ONETOC2";
		}

		// Token: 0x0600AEF9 RID: 44793 RVA: 0x004675B0 File Offset: 0x004657B0
		public static bool IsFileCoauthoring(SPFile spFile)
		{
			object property = spFile.GetProperty("vti_coauthStatusPropertyBag");
			return property != null;
		}

		// Token: 0x0600AEFA RID: 44794 RVA: 0x004675D4 File Offset: 0x004657D4
		public static SPFileVersion GetSPFileVersionFromVersionToken(VersionToken versionToken, SPFileVersionCollection versionCollection)
		{
			if (versionToken == null || versionCollection == null || versionCollection.Count == 0)
			{
				return null;
			}
			SPFileVersion spfileVersion = null;
			BsnVersionToken bsnVersionToken = versionToken as BsnVersionToken;
			if (bsnVersionToken != null)
			{
				spfileVersion = versionCollection.GetVersionFromBsn(bsnVersionToken.BlobSequenceNumber);
			}
			else
			{
				MajorMinorVersionToken majorMinorVersionToken = versionToken as MajorMinorVersionToken;
				if (majorMinorVersionToken != null)
				{
					spfileVersion = versionCollection.GetVersionFromLabel(majorMinorVersionToken.ToString());
				}
			}
			return spfileVersion;
		}

		// Token: 0x04006434 RID: 25652
		public const string AreWeCoauthoringPropertyBagKey = "vti_coauthStatusPropertyBag";

		// Token: 0x04006435 RID: 25653
		private static Guid FileStoreThrottlingKillSwitchId = new Guid("12b9ff02-e49b-4f83-8b38-3bde2b907576");

		// Token: 0x04006436 RID: 25654
		private static readonly Guid UnhandledExceptionKillSwitchId = new Guid("{6B13DB46-0FF3-4D45-BE93-900E74834E31}");

		// Token: 0x04006437 RID: 25655
		public static string CachedNewAuthorInSessionPrefix = StsHostMetadataStorePullCommit.CobaltMetadataKeyPrefix + HostMetadataStore.NewInSessionKeyPrefix;

		// Token: 0x04006438 RID: 25656
		private static readonly Guid SiteReadOnlyProtocolCheckInCompatibilityShimKillSwitch = new Guid("57143678-49bc-40e2-a41b-6770993d2694");
	}
}
