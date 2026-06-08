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

namespace Microsoft.SharePoint.Utilities;

internal static class CobaltUtils
{
	public const string AreWeCoauthoringPropertyBagKey = "vti_coauthStatusPropertyBag";

	private static Guid FileStoreThrottlingKillSwitchId = new Guid("12b9ff02-e49b-4f83-8b38-3bde2b907576");

	private static readonly Guid UnhandledExceptionKillSwitchId = new Guid("{6B13DB46-0FF3-4D45-BE93-900E74834E31}");

	public static string CachedNewAuthorInSessionPrefix = StsHostMetadataStorePullCommit.CobaltMetadataKeyPrefix + HostMetadataStore.NewInSessionKeyPrefix;

	private static readonly Guid SiteReadOnlyProtocolCheckInCompatibilityShimKillSwitch = new Guid("57143678-49bc-40e2-a41b-6770993d2694");

	public static CheckOutType GetCobaltCheckOutTypeFromSPCheckOutType(SPFile.SPCheckOutType spCheckOutType)
	{
		return spCheckOutType switch
		{
			SPFile.SPCheckOutType.Offline => CheckOutType.Offline, 
			SPFile.SPCheckOutType.Online => CheckOutType.Online, 
			_ => CheckOutType.None, 
		};
	}

	public static SPFile.SPCheckOutType GetSPCheckOutTypeFromCobaltCheckOutType(CheckOutType cobaltCheckOutType)
	{
		return cobaltCheckOutType switch
		{
			CheckOutType.Offline => SPFile.SPCheckOutType.Offline, 
			CheckOutType.Online => SPFile.SPCheckOutType.Online, 
			_ => SPFile.SPCheckOutType.None, 
		};
	}

	public static LockType GetCobaltLockTypeFromSPLockType(SPFile.SPLockType spLockType)
	{
		return spLockType switch
		{
			SPFile.SPLockType.Exclusive => LockType.ExclusiveLock, 
			SPFile.SPLockType.Shared => LockType.SchemaLock, 
			_ => LockType.None, 
		};
	}

	public static SPFile.SPLockType GetSPLockTypeFromCobaltLockType(LockType cobaltLockType)
	{
		return cobaltLockType switch
		{
			LockType.ExclusiveLock => SPFile.SPLockType.Exclusive, 
			LockType.SchemaLock => SPFile.SPLockType.Shared, 
			_ => SPFile.SPLockType.None, 
		};
	}

	public static bool IsFileStoreWithoutThrottlingFlightEnabled()
	{
		return !SPKillSwitch.IsActivated(FileStoreThrottlingKillSwitchId, "11/21/2017", "SNAP_FileStoreThrottling");
	}

	public static bool IsMetadataBlobsDirectWriteToAzureEnabled()
	{
		return IsFarmFlightEnabled(ExpFeatureId.FileStoreWriteMetadataBlobsDirectToAzure);
	}

	public static bool IsFarmFlightEnabled(ExpFeatureId featureId)
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(featureId);
	}

	public static SPSecurity.GrantAdditionalPermissionsInScope GrantAdditionalPermissionsInScopeIfRequred(SPBasePermissions effectiveRawPermissions, FilePartitionId filePartitionId)
	{
		SPSecurity.GrantAdditionalPermissionsInScope result = null;
		bool flag = filePartitionId == FilePartitionId.WordWacConvertedDocument || filePartitionId == FilePartitionId.O14EditorsTable || filePartitionId == FilePartitionId.CoauthMetadata;
		SPBasePermissions sPBasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;
		bool flag2 = sPBasePermissions != (sPBasePermissions & effectiveRawPermissions);
		if (flag && flag2)
		{
			result = new SPSecurity.GrantAdditionalPermissionsInScope(sPBasePermissions);
		}
		return result;
	}

	public static bool IsUserFlightEnabled(ExpFeatureId featureId)
	{
		return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, featureId);
	}

	public static string GetCurrentUserLoginName()
	{
		if (!SharePointBaseAuditRecord.TryGetCurrentUser(out var loginName, out var _))
		{
			return string.Empty;
		}
		return loginName;
	}

	public static ErrorValue MapHResultToCobaltErrorValue(uint hresult, Request request = null)
	{
		switch (hresult)
		{
		case 2147942402u:
		case 2164391984u:
			return ErrorValue.FileNotFound;
		case 2147942403u:
			return ErrorValue.PathNotFound;
		case 2147944216u:
		case 2164392014u:
			return ErrorValue.QuotaExceeded;
		case 2147942405u:
		case 2147942612u:
			return AccessDeniedError(null, request);
		case 2147943660u:
			return ErrorValue.FileUnauthorizedAccess;
		case 2147942433u:
			return ErrorValue.FileAlreadyLockedOnServer;
		case 2147943550u:
		case 2148734208u:
		case 2148734464u:
		case 2148735236u:
		case 2164391957u:
		case 2164391991u:
		case 2164720145u:
		case 2164720970u:
			return ErrorValue.StoreBusyRetryLater;
		case 2147942424u:
			return ErrorValue.FileTooLarge;
		case 2147942554u:
			return ErrorValue.MinorVersionLimit;
		case 2147942606u:
		case 2164392051u:
		case 2164392055u:
		case 553779315u:
			return ErrorValue.InvalidUrl;
		case 2164391990u:
			return ErrorValue.FileAlreadyCheckedOutOnServer;
		case 2147942558u:
			return ErrorValue.DocumentCheckoutRequired;
		case 2147948402u:
		case 2147948409u:
			return ErrorValue.FileAlreadyLockedOnServer;
		case 2147746278u:
			return ErrorValue.BlockedFileType;
		case 2164392041u:
			return ErrorValue.MissingRequiredProps;
		case 2147749974u:
			return ErrorValue.FileEncrypted;
		case 2164392133u:
		case 2164392134u:
		case 2164392135u:
			return ErrorValue.SharePointValidationFailure;
		case 2164392127u:
			return ErrorValue.DuplicateValueFound;
		case 2164392137u:
			return ErrorValue.InvalidLookupParent;
		case 2164392073u:
			return ErrorValue.CanceledByEventHandler;
		case 2164392120u:
			return ErrorValue.UnsupportedFileType;
		case 2164758019u:
		case 2164758020u:
		case 2164758022u:
		case 2164758024u:
		case 2164758025u:
		case 2164758026u:
		case 2164758028u:
		case 2164758029u:
		case 2164758030u:
		case 2164758031u:
		case 2164758032u:
		case 2164758033u:
		case 2164758034u:
		case 2164758035u:
		case 2164758036u:
			return ErrorValue.KnownVirus;
		case 2164758021u:
		case 2164758023u:
		case 2164758027u:
			return ErrorValue.VirusCleaned;
		case 2147749968u:
		case 2147749969u:
		case 2147749970u:
		case 2147749972u:
		case 2147749973u:
			return ErrorValue.GenericVirus;
		case 2164392044u:
		case 2164392045u:
			return ErrorValue.CanaryError;
		case 2147943860u:
			return ErrorValue.LockRequestFail;
		case 2147942487u:
			if (SPKillSwitch.IsActivated(UnhandledExceptionKillSwitchId, "3/13/2018", "UnhandledExceptionKillSwitchId"))
			{
				return ErrorValue.InvalidArgument;
			}
			return ErrorValue.Unknown;
		case 2164392039u:
			return ErrorValue.FileAlreadyExists;
		case 2148734256u:
			return ErrorValue.UnexpectedServerAbort;
		default:
			if (CobaltErrorHresultUtils.IsCobaltHresult((int)hresult))
			{
				return CobaltErrorHresultUtils.GetErrorValueFromCobaltHresult((int)hresult);
			}
			return ErrorValue.Unknown;
		}
	}

	public static Error MapHResultToCobaltError(uint hresult, string message = null, Request request = null)
	{
		Error error = new Error(MapHResultToCobaltErrorValue(hresult, request), message);
		error.ChainedError = new HResultError(hresult, null);
		return error;
	}

	public static Error MapHResultToCobaltError(int hresult, string message = null, Request request = null)
	{
		return MapHResultToCobaltError((uint)hresult, message, request);
	}

	public static ErrorValue AccessDeniedError(SPSite spSite = null, Request request = null)
	{
		if (spSite == null && SPContext.Current != null)
		{
			spSite = SPContext.Current.Site;
		}
		if (!SPKillSwitch.IsActivated(SiteReadOnlyProtocolCheckInCompatibilityShimKillSwitch, "11/30/2017", "FileStore_SiteReadOnlyCompatibilityShim"))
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
				ULS.SendTraceTag(17363776u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Is user a site admin? {0}.", web.UserIsSiteAdmin);
			}
		}
		return ErrorValue.FileUnauthorizedAccess;
	}

	internal static string CachedNewAuthorInSessionKeyForCurrentUser(SPFile spFile)
	{
		try
		{
			StsHostMetadataStorePullCommit stsHostMetadataStorePullCommit = new StsHostMetadataStorePullCommit(spFile, null);
			return StsHostMetadataStorePullCommit.CobaltMetadataKeyPrefix + stsHostMetadataStorePullCommit.CurrentUserNewInSessionKey;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17363777u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "CachedNewAuthorInSessionKeyForCurrentUser failed: {0}", ex);
		}
		return null;
	}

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
		if (areWeCoauthoring.HasValue)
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
		if (isNewAuthorInSession.HasValue)
		{
			string text = CachedNewAuthorInSessionKeyForCurrentUser(spFile);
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
			UpdatePropertyBag(spFile, lockId, list, toRemove);
		}
	}

	private static void UpdatePropertyBag(SPFile spFile, string lockId, IEnumerable<Tuple<object, object>> argsToAdd, IEnumerable<object> argsToRemove)
	{
		try
		{
			object o = null;
			Hashtable hashtable = new Hashtable();
			foreach (object item in argsToRemove)
			{
				hashtable[item] = null;
			}
			foreach (Tuple<object, object> item2 in argsToAdd)
			{
				hashtable[item2.Item1] = item2.Item2;
			}
			SPUtility.UpdateArrayFromHashtable(ref o, hashtable);
			using (SPEventExecutionScope.CreateEventExecutionFiringScope(eventFiringEnabled: false))
			{
				string newETag = null;
				spFile.UpdateSpecificProperties(o, migrationSemantics: false, systemUpdate: true, useIncomingLastModifiedTime: false, useIncomingCreatedTime: false, null, lockId, out newETag, default(Guid), incrementItemVersion: true, updateNoVersion: false);
			}
		}
		catch (SPException ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SpErrorCode:{0}\n{1}", new object[2]
			{
				ex.ErrorCode.ToString("x", CultureInfo.InvariantCulture),
				ex.ToString()
			});
			ULS.SendTraceTag(17363778u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "UpdatePropertyBag Threw SPException {0}\n{1}}", text, ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17363779u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "UpdatePropertyBag Threw {0}", ex2);
		}
	}

	public static ExpectedStoreAccess GetExpectedAccess(SPFile spFile)
	{
		using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "GetExpectedAccess", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CobaltUtils.cs", 605))
		{
			using (new SPMonitoredScope("Cobalt: Managed Head GetExpectedAccess", 120000u, new SPSqlQueryCounter()))
			{
				uint num = 0u;
				uint num2 = 0u;
				uint num3 = 0u;
				try
				{
					if (!spFile.Exists)
					{
						throw new ErrorException(ErrorValue.FileNotFound);
					}
					if ((spFile.EffectiveRawPermissions & (SPBasePermissions.ViewListItems | SPBasePermissions.Open)) != (SPBasePermissions.ViewListItems | SPBasePermissions.Open))
					{
						num = SPWin32ErrorHelper.HresultFromWin32(5u);
					}
					if ((spFile.EffectiveRawPermissions & (SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open)) != (SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open) || spFile.ListItemAllFields.Fields.Cast<SPField>().Any((SPField field) => field.EnforceUniqueValues))
					{
						num2 = SPWin32ErrorHelper.HresultFromWin32(5u);
					}
					if ((spFile.EffectiveRawPermissions & (SPBasePermissions.ViewListItems | SPBasePermissions.ReviewListItems | SPBasePermissions.Open)) != (SPBasePermissions.ViewListItems | SPBasePermissions.ReviewListItems | SPBasePermissions.Open) || spFile.ListItemAllFields.Fields.Cast<SPField>().Any((SPField field) => field.EnforceUniqueValues))
					{
						num3 = SPWin32ErrorHelper.HresultFromWin32(5u);
					}
					if (num2 == 0 && IsOneNoteFileType(spFile.Name))
					{
						try
						{
							bool flag = !spFile.RequiresCheckout;
							if (flag)
							{
								SPFieldCollection sPFieldCollection = null;
								SPContentType contentType = spFile.Item.ContentType;
								if (contentType != null)
								{
									sPFieldCollection = contentType.Fields;
								}
								else
								{
									SPDocumentLibrary documentLibrary = spFile.DocumentLibrary;
									if (documentLibrary != null)
									{
										sPFieldCollection = documentLibrary.Fields;
									}
								}
								if (sPFieldCollection != null)
								{
									foreach (SPField item in sPFieldCollection)
									{
										if ((item.Required || item.ValidationFormula != null) && spFile.Item[item.InternalName] == null)
										{
											ULS.SendTraceTag(18211023u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Column {0} is either Required = {1} or have validation formula '{2}'", item.Title, item.Required, item.ValidationFormula);
											flag = false;
											break;
										}
									}
								}
							}
							if (!flag)
							{
								num2 = SPWin32ErrorHelper.HresultFromWin32(158u);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(18211024u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "An exception was thrown while checking required properties and property validation.{0}", ex);
						}
					}
				}
				catch (UnauthorizedAccessException e)
				{
					num = HrResultFromException(e);
					num2 = num;
					num3 = num;
				}
				return new ExpectedStoreAccess((num == 0) ? new Error(ErrorValue.Nil) : MapHResultToCobaltError(num), (num2 == 0) ? new Error(ErrorValue.Nil) : MapHResultToCobaltError(num2), (num3 == 0) ? new Error(ErrorValue.Nil) : MapHResultToCobaltError(num3));
			}
		}
	}

	private static uint HrResultFromException(Exception e)
	{
		if (e == null)
		{
			return 2147500037u;
		}
		if (e is DirectoryNotFoundException || e is FileNotFoundException)
		{
			return 2147942402u;
		}
		if (e is SPException ex)
		{
			return (uint)ex.ErrorCode;
		}
		if (e is COMException ex2)
		{
			return (uint)ex2.ErrorCode;
		}
		return (uint)Marshal.GetHRForException(e);
	}

	public static bool IsOneNoteFileType(string path)
	{
		string extension = Path.GetExtension(path);
		if (extension == null)
		{
			return false;
		}
		extension = extension.ToUpperInvariant();
		if (!(extension == ".ONE") && !(extension == ".ONETMP"))
		{
			return extension == ".ONETOC2";
		}
		return true;
	}

	public static bool IsOneNoteToc(string path)
	{
		string extension = Path.GetExtension(path);
		if (extension == null)
		{
			return false;
		}
		extension = extension.ToUpperInvariant();
		return extension == ".ONETOC2";
	}

	public static bool IsFileCoauthoring(SPFile spFile)
	{
		object property = spFile.GetProperty("vti_coauthStatusPropertyBag");
		return property != null;
	}

	public static SPFileVersion GetSPFileVersionFromVersionToken(VersionToken versionToken, SPFileVersionCollection versionCollection)
	{
		if (versionToken == null || versionCollection == null || versionCollection.Count == 0)
		{
			return null;
		}
		SPFileVersion result = null;
		BsnVersionToken bsnVersionToken = versionToken as BsnVersionToken;
		if (bsnVersionToken != null)
		{
			result = versionCollection.GetVersionFromBsn(bsnVersionToken.BlobSequenceNumber);
		}
		else
		{
			MajorMinorVersionToken majorMinorVersionToken = versionToken as MajorMinorVersionToken;
			if (majorMinorVersionToken != null)
			{
				result = versionCollection.GetVersionFromLabel(majorMinorVersionToken.ToString());
			}
		}
		return result;
	}
}
