using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200342E RID: 13358
	internal class CrudXmlBuilder : XmlBuilderBase<SyncRecordCollection>
	{
		// Token: 0x1700A09B RID: 41115
		// (get) Token: 0x0601F2AB RID: 127659 RVA: 0x00AB7F81 File Offset: 0x00AB6181
		// (set) Token: 0x0601F2AC RID: 127660 RVA: 0x00AB7F89 File Offset: 0x00AB6189
		private XmlDocument XmlDoc { get; set; }

		// Token: 0x0601F2AD RID: 127661 RVA: 0x00AB7F92 File Offset: 0x00AB6192
		internal CrudXmlBuilder()
		{
			this.XmlDoc = new XmlDocument();
		}

		// Token: 0x0601F2AE RID: 127662 RVA: 0x00AB7FA8 File Offset: 0x00AB61A8
		protected override XmlDocument BuildXml(SyncRecordCollection crudResults)
		{
			SyncUtils.LoadXmlDoc(this.XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><Items></Items>");
			foreach (SyncRecordBase syncRecordBase in crudResults)
			{
				SyncChange syncChange = syncRecordBase as SyncChange;
				XmlElement xmlElement;
				if (syncChange.ItemType == SyncItemType.Folder)
				{
					xmlElement = this.XmlDoc.CreateElement("Folder");
				}
				else
				{
					if (syncChange.ItemType != SyncItemType.Document)
					{
						ULS.SendTraceTag(4485506U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudXmlBuilder.BuildXml: Invalid resource item type. id={0} itemtype={1}", new object[] { syncChange.ResourceID, syncChange.ItemType });
						throw new ClientSyncInternalServerErrorException("CrudXmlBuilder: Invalid resource item type.");
					}
					xmlElement = this.XmlDoc.CreateElement("Document");
				}
				this.SetResourceXmlElement(crudResults, xmlElement, syncChange);
				XmlNode documentElement = this.XmlDoc.DocumentElement;
				documentElement.AppendChild(xmlElement);
			}
			return this.XmlDoc;
		}

		// Token: 0x0601F2AF RID: 127663 RVA: 0x00AB80AC File Offset: 0x00AB62AC
		private void SetResourceXmlElement(SyncRecordCollection queryResults, XmlElement elem, SyncChange record)
		{
			string writeStatusString = this.GetWriteStatusString(record);
			if (this.IsDelete(record))
			{
				elem.InnerXml = "<ResourceID></ResourceID><ETag></ETag><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IsDeleted></IsDeleted><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><WriteStatus></WriteStatus>";
				if (record.IsDeleted)
				{
					SyncUtils.SetElementValue(elem, "IsDeleted", "True", true);
				}
				else
				{
					SyncUtils.SetElementValue(elem, "IsDeleted", "False", true);
					SyncUtils.SetElementValue(elem, "ETag", record.ETag, true);
				}
			}
			else
			{
				elem.InnerXml = "<ResourceID></ResourceID><ETag></ETag><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><WriteStatus></WriteStatus>";
				SyncUtils.SetElementValue(elem, "ETag", record.ETag, true);
			}
			SyncUtils.SetElementValue(elem, "ResourceID", record.ResourceID, true);
			if (!record.ContainsField(SyncRecordField.DateModified))
			{
				ULS.SendTraceTag(4485507U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudXmlBuilder.SetResourceXmlElement: missing DateModified field. ETag: {0}", new object[] { record.ETag });
				throw new ClientSyncInternalServerErrorException("CrudXmlBuilder: missing DateModified field.");
			}
			string text = null;
			if (record.Permissions != Permissions.None)
			{
				text = SyncUtils.ToString((DateTime)record[SyncRecordField.DateModified], "O");
			}
			SyncUtils.SetElementValue(elem, "DateModified", text, true);
			if (record.WriteStatus == WriteStatus.Success)
			{
				if (record.ItemType == SyncItemType.Document && record.DefaultStream != null)
				{
					XmlBuilderCommon.AddDocumentStreamsElement(this.XmlDoc, elem, record, queryResults.EmitIrm);
					DocumentStream defaultStream = record.DefaultStream;
					if ((defaultStream.XorHash == null || defaultStream.XorHash.Length == 0) && record.CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit))
					{
						ULS.SendTraceTag(4776200U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "CrudXmlBuilder.SetResourceXmlElement: document missing hash after binary commit. resourceId={0}", new object[] { record.ResourceID });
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
			SyncUtils.SetElementValue(elem, "RelationshipName", SPResourcePath.GetDecodedUrlOrDefault(record.RelationshipName), true);
			SyncUtils.SetElementValue(elem, "ParentResourceID", record.ParentResourceID, true);
			SyncUtils.SetElementValue(elem, "WriteStatus", writeStatusString, true);
			XmlBuilderCommon.SetPermissionsElement(queryResults, elem, record);
			XmlBuilderCommon.SetCheckedOutStateElements(queryResults, elem, record);
			XmlBuilderCommon.SetDocumentIrmState(this.XmlDoc, queryResults, elem, record);
			XmlBuilderCommon.AddDocumentVirusStatus(this.XmlDoc, elem, "ParentResourceID", record);
			if (record.SharingLevel != SharingLevel.None)
			{
				SyncUtils.AddChildElement(this.XmlDoc, elem, "SharingLevel", record.SharingLevel.ToString(), true);
			}
			if (record.SpecialFolderType != null)
			{
				XmlBuilderCommon.AddJumpLinkElement(elem, record.SpecialFolderType.Value);
			}
		}

		// Token: 0x0601F2B0 RID: 127664 RVA: 0x00AB8330 File Offset: 0x00AB6530
		private bool IsDelete(SyncChange record)
		{
			return record.WriteMode == WriteMode.Delete || record.WriteMode == WriteMode.DeleteIfEmpty;
		}

		// Token: 0x0601F2B1 RID: 127665 RVA: 0x00AB8346 File Offset: 0x00AB6546
		private string GetWriteStatusString(SyncChange record)
		{
			if (CrudXmlBuilder.g_WriteStatusString.ContainsKey(record.WriteStatus))
			{
				return CrudXmlBuilder.g_WriteStatusString[record.WriteStatus];
			}
			return null;
		}

		// Token: 0x04019A69 RID: 105065
		private const string ResourceXmlTemplate = "<ResourceID></ResourceID><ETag></ETag><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><WriteStatus></WriteStatus>";

		// Token: 0x04019A6A RID: 105066
		private const string ResourceDeleteXmlTemplate = "<ResourceID></ResourceID><ETag></ETag><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IsDeleted></IsDeleted><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><WriteStatus></WriteStatus>";

		// Token: 0x04019A6B RID: 105067
		private const string XmlRootItemsTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Items></Items>";

		// Token: 0x04019A6C RID: 105068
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
	}
}
