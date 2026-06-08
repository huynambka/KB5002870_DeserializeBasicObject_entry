using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class CrudXmlBuilder : XmlBuilderBase<SyncRecordCollection>
{
	private const string ResourceXmlTemplate = "<ResourceID></ResourceID><ETag></ETag><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><WriteStatus></WriteStatus>";

	private const string ResourceDeleteXmlTemplate = "<ResourceID></ResourceID><ETag></ETag><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IsDeleted></IsDeleted><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><WriteStatus></WriteStatus>";

	private const string XmlRootItemsTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Items></Items>";

	private static Dictionary<WriteStatus, string> g_WriteStatusString = new Dictionary<WriteStatus, string>
	{
		{
			WriteStatus.Success,
			"Success"
		},
		{
			WriteStatus.AccessDenied,
			"AccessDenied"
		},
		{
			WriteStatus.BadArgument,
			"BadArgument"
		},
		{
			WriteStatus.ChildItemCountExceeded,
			"ChildItemCountExceeded"
		},
		{
			WriteStatus.ContainerNotEmpty,
			"ContainerNotEmpty"
		},
		{
			WriteStatus.CycleDetected,
			"CycleDetected"
		},
		{
			WriteStatus.ItemAlreadyExists,
			"ItemAlreadyExists"
		},
		{
			WriteStatus.ItemDoesNotExist,
			"ItemDoesNotExist"
		},
		{
			WriteStatus.InsufficientSpaceAvailable,
			"InsufficientSpaceAvailable"
		},
		{
			WriteStatus.LockMismatch,
			"LockMismatch"
		},
		{
			WriteStatus.MaxFolderCountExceeded,
			"MaxFolderCountExceeded"
		},
		{
			WriteStatus.MaxDocumentCountExceeded,
			"MaxDocumentCountExceeded"
		},
		{
			WriteStatus.MaxItemCountExceeded,
			"MaxItemCountExceeded"
		},
		{
			WriteStatus.ParentDidNotSucceed,
			"ParentDidNotSucceed"
		},
		{
			WriteStatus.PathIsTooLong,
			"PathIsTooLong"
		},
		{
			WriteStatus.RelationshipNameAlreadyExists,
			"RelationshipNameAlreadyExists"
		},
		{
			WriteStatus.ServiceNotAvailable,
			"ServiceNotAvailable"
		},
		{
			WriteStatus.ServiceReadOnly,
			"ServiceReadOnly"
		},
		{
			WriteStatus.SqlError,
			"SqlError"
		},
		{
			WriteStatus.Unknown,
			"Unknown"
		},
		{
			WriteStatus.UploadSessionIncomplete,
			"UploadSessionIncomplete"
		},
		{
			WriteStatus.VersionNumberDoesNotMatch,
			"VersionNumberDoesNotMatch"
		},
		{
			WriteStatus.RestoreIsOnlyAllowedOnSoftDeletedItems,
			"RestoreIsOnlyAllowedOnSoftDeletedItems"
		},
		{
			WriteStatus.StreamNotSupportedForAssembly,
			"StreamNotSupportedForAssembly"
		},
		{
			WriteStatus.UploadSessionNotFound,
			"UploadSessionNotFound"
		},
		{
			WriteStatus.InternalError,
			"InternalError"
		},
		{
			WriteStatus.UploadSessionInProgress,
			SyncConstants.XClientErrorCodes.UploadSessionInProgress.ToString()
		},
		{
			WriteStatus.Retry,
			"Retry"
		},
		{
			WriteStatus.InvalidCharactersInRelationshipName,
			"InvalidCharactersInRelationshipName"
		},
		{
			WriteStatus.DocumentCheckedOut,
			"DocumentCheckedOut"
		},
		{
			WriteStatus.FileAlreadyExists,
			"FileAlreadyExists"
		},
		{
			WriteStatus.InvalidFileType,
			"InvalidFileType"
		},
		{
			WriteStatus.CannotMoveThickets,
			"CannotMoveThickets"
		},
		{
			WriteStatus.MinorVersionLimitExceeded,
			"MinorVersionLimitExceeded"
		},
		{
			WriteStatus.HashMismatch,
			"HashMismatch"
		},
		{
			WriteStatus.FileTooLarge,
			SyncConstants.XClientErrorCodes.FileTooLarge.ToString()
		},
		{
			WriteStatus.CancelledByEventReceiver,
			"CanceledByEventReceiver"
		},
		{
			WriteStatus.IrmRejected,
			SyncConstants.XClientErrorCodes.IrmRejected.ToString()
		},
		{
			WriteStatus.RequestThrottled,
			"RequestThrottled"
		}
	};

	private XmlDocument XmlDoc { get; set; }

	internal CrudXmlBuilder()
	{
		XmlDoc = new XmlDocument();
	}

	protected override XmlDocument BuildXml(SyncRecordCollection crudResults)
	{
		SyncUtils.LoadXmlDoc(XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><Items></Items>");
		foreach (SyncRecordBase crudResult in crudResults)
		{
			SyncChange syncChange = crudResult as SyncChange;
			XmlElement xmlElement = null;
			if (syncChange.ItemType == SyncItemType.Folder)
			{
				xmlElement = XmlDoc.CreateElement("Folder");
			}
			else
			{
				if (syncChange.ItemType != SyncItemType.Document)
				{
					ULS.SendTraceTag(4485506u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudXmlBuilder.BuildXml: Invalid resource item type. id={0} itemtype={1}", syncChange.ResourceID, syncChange.ItemType);
					throw new ClientSyncInternalServerErrorException("CrudXmlBuilder: Invalid resource item type.");
				}
				xmlElement = XmlDoc.CreateElement("Document");
			}
			SetResourceXmlElement(crudResults, xmlElement, syncChange);
			XmlNode documentElement = XmlDoc.DocumentElement;
			documentElement.AppendChild(xmlElement);
		}
		return XmlDoc;
	}

	private void SetResourceXmlElement(SyncRecordCollection queryResults, XmlElement elem, SyncChange record)
	{
		string writeStatusString = GetWriteStatusString(record);
		if (IsDelete(record))
		{
			elem.InnerXml = "<ResourceID></ResourceID><ETag></ETag><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IsDeleted></IsDeleted><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><WriteStatus></WriteStatus>";
			if (record.IsDeleted)
			{
				SyncUtils.SetElementValue(elem, "IsDeleted", "True");
			}
			else
			{
				SyncUtils.SetElementValue(elem, "IsDeleted", "False");
				SyncUtils.SetElementValue(elem, "ETag", record.ETag);
			}
		}
		else
		{
			elem.InnerXml = "<ResourceID></ResourceID><ETag></ETag><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><WriteStatus></WriteStatus>";
			SyncUtils.SetElementValue(elem, "ETag", record.ETag);
		}
		SyncUtils.SetElementValue(elem, "ResourceID", record.ResourceID);
		if (!record.ContainsField(SyncRecordField.DateModified))
		{
			ULS.SendTraceTag(4485507u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudXmlBuilder.SetResourceXmlElement: missing DateModified field. ETag: {0}", record.ETag);
			throw new ClientSyncInternalServerErrorException("CrudXmlBuilder: missing DateModified field.");
		}
		string childElemValue = null;
		if (record.Permissions != Permissions.None)
		{
			childElemValue = SyncUtils.ToString((DateTime)record[SyncRecordField.DateModified]);
		}
		SyncUtils.SetElementValue(elem, "DateModified", childElemValue);
		if (record.WriteStatus == WriteStatus.Success)
		{
			if (record.ItemType == SyncItemType.Document && record.DefaultStream != null)
			{
				XmlBuilderCommon.AddDocumentStreamsElement(XmlDoc, elem, record, queryResults.EmitIrm);
				DocumentStream defaultStream = record.DefaultStream;
				if ((defaultStream.XorHash == null || defaultStream.XorHash.Length == 0) && record.CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit))
				{
					ULS.SendTraceTag(4776200u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "CrudXmlBuilder.SetResourceXmlElement: document missing hash after binary commit. resourceId={0}", record.ResourceID);
				}
			}
			if (record.Hash != null)
			{
				XmlBuilderCommon.AddCobaltHashElement(elem, record.Hash);
			}
			if (record.VersionToken != null)
			{
				XmlBuilderCommon.AddCobaltVersionTokenElement(elem, record.VersionToken);
			}
			if (record.PerformanceTrace != null)
			{
				XmlBuilderCommon.AddPerformanceTraceElement(elem, record.PerformanceTrace);
			}
		}
		SyncUtils.SetElementValue(elem, "RelationshipName", SPResourcePath.GetDecodedUrlOrDefault(record.RelationshipName));
		SyncUtils.SetElementValue(elem, "ParentResourceID", record.ParentResourceID);
		SyncUtils.SetElementValue(elem, "WriteStatus", writeStatusString);
		XmlBuilderCommon.SetPermissionsElement(queryResults, elem, record);
		XmlBuilderCommon.SetCheckedOutStateElements(queryResults, elem, record);
		XmlBuilderCommon.SetDocumentIrmState(XmlDoc, queryResults, elem, record);
		XmlBuilderCommon.AddDocumentVirusStatus(XmlDoc, elem, "ParentResourceID", record);
		if (record.SharingLevel != SharingLevel.None)
		{
			SyncUtils.AddChildElement(XmlDoc, elem, "SharingLevel", record.SharingLevel.ToString());
		}
		if (record.SpecialFolderType.HasValue)
		{
			XmlBuilderCommon.AddJumpLinkElement(elem, record.SpecialFolderType.Value);
		}
	}

	private bool IsDelete(SyncChange record)
	{
		if (record.WriteMode != WriteMode.Delete)
		{
			return record.WriteMode == WriteMode.DeleteIfEmpty;
		}
		return true;
	}

	private string GetWriteStatusString(SyncChange record)
	{
		if (g_WriteStatusString.ContainsKey(record.WriteStatus))
		{
			return g_WriteStatusString[record.WriteStatus];
		}
		return null;
	}
}
