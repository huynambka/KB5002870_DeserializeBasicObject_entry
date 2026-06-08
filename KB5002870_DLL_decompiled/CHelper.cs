using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using ATL;
using Microsoft.Office.Server.Search.Connector;
using msclr;

internal class CHelper
{
	public unsafe static int ConvertDateTimeToFileTime(DateTime dateTime, _FILETIME* timeStamp)
	{
		int result = 0;
		if (0L == (nint)timeStamp)
		{
			return -2147467261;
		}
		try
		{
			long num = dateTime.ToFileTimeUtc();
			*(int*)timeStamp = (int)num;
			*(int*)((ulong)(nint)timeStamp + 4uL) = (int)(num >>> 32);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			*(int*)timeStamp = 0;
			*(int*)((ulong)(nint)timeStamp + 4uL) = 0;
		}
		return result;
	}

	public unsafe static int ExtractAttachments(IDocumentContent docContent, gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_0020_005E_003E_0020_005E_003E* attachmentsHandle, int* attachmentsCount, gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_0020_005E_003E_0020_005E_003E* onDemandAttachmentsHandle, int* onDemandAttachmentsCount)
	{
		int result = 0;
		if (null == docContent)
		{
			return -2147467261;
		}
		try
		{
			*attachmentsCount = 0;
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_0020_005E_003E_0020_005E_003E_002E_003D(attachmentsHandle, docContent.InlineAttachments);
			if (null != docContent.InlineAttachments)
			{
				*attachmentsCount = docContent.InlineAttachments.Count;
			}
			*onDemandAttachmentsCount = 0;
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_0020_005E_003E_0020_005E_003E_002E_003D(onDemandAttachmentsHandle, docContent.OnDemandAttachments);
			if (null != docContent.OnDemandAttachments)
			{
				*onDemandAttachmentsCount = docContent.OnDemandAttachments.Count;
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_0020_005E_003E_0020_005E_003E_002E_003D(attachmentsHandle, (IList<IAttachment>)null);
			*attachmentsCount = 0;
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_0020_005E_003E_0020_005E_003E_002E_003D(onDemandAttachmentsHandle, (IList<IAttachment>)null);
			*onDemandAttachmentsCount = 0;
		}
		return result;
	}

	public unsafe static int ExtractStreamableFields(IDocumentContent docContent, gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIStreamableField_0020_005E_003E_0020_005E_003E* fieldsHandle, int* fieldsCount)
	{
		int result = 0;
		if (null == docContent)
		{
			return -2147467261;
		}
		try
		{
			*fieldsCount = 0;
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIStreamableField_0020_005E_003E_0020_005E_003E_002E_003D(fieldsHandle, docContent.StreamableFields);
			if (null != docContent.StreamableFields)
			{
				*fieldsCount = docContent.StreamableFields.Count;
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIStreamableField_0020_005E_003E_0020_005E_003E_002E_003D(fieldsHandle, null);
			*fieldsCount = 0;
		}
		return result;
	}

	public unsafe static int ExtractInlineText(IDocumentContent docContent, gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIText_0020_005E_003E_0020_005E_003E* textHandle, int* textCount)
	{
		int result = 0;
		if (null == docContent)
		{
			return -2147467261;
		}
		try
		{
			*textCount = 0;
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIText_0020_005E_003E_0020_005E_003E_002E_003D(textHandle, docContent.InlineText);
			if (null != docContent.InlineText)
			{
				*textCount = docContent.InlineText.Count;
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIText_0020_005E_003E_0020_005E_003E_002E_003D(textHandle, null);
			*textCount = 0;
		}
		return result;
	}

	public unsafe static int ExtractFields(IDocumentContent docContent, gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_0020_005E_003E* fieldsHandle, int* fieldsCount)
	{
		int result = 0;
		if (null == docContent)
		{
			return -2147467261;
		}
		try
		{
			*fieldsCount = 0;
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_0020_005E_003E_002E_003D(fieldsHandle, docContent.Fields);
			if (null != docContent.Fields)
			{
				*fieldsCount = docContent.Fields.Count;
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_0020_005E_003E_002E_003D(fieldsHandle, null);
			*fieldsCount = 0;
		}
		return result;
	}

	public unsafe static int GetPropertySet(IIndexableItem item, _GUID* pGuid)
	{
		int result = 0;
		if (null == item)
		{
			return -2147467261;
		}
		if (0L == (nint)pGuid)
		{
			return -2147467261;
		}
		try
		{
			ValueType valueType = item.PropertySet;
			if (null != valueType && ((Guid?)valueType).HasValue)
			{
				Marshal.StructureToPtr(ptr: new IntPtr(pGuid), structure: ((Guid?)valueType).Value, fDeleteOld: true);
			}
			else
			{
				// IL cpblk instruction
				System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(pGuid, ref global::_003CModule_003E.IID_BdcPropset, 16);
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int GetDeletedCount(ISmartContainer smartContainer, uint* pdwDeletedCount)
	{
		int result = 0;
		if (0L == (nint)pdwDeletedCount)
		{
			return -2147467261;
		}
		if (null == smartContainer)
		{
			return -2147467261;
		}
		try
		{
			*pdwDeletedCount = (uint)smartContainer.GetDeletedCount();
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int GetLastModifiedTime(IIndexableItem indexableItem, gcroot_003CSystem_003A_003ADateTime_003E* dateTime)
	{
		int result = 0;
		if (null == indexableItem)
		{
			return -2147467261;
		}
		DateTime now = DateTime.Now;
		global::_003CModule_003E.gcroot_003CSystem_003A_003ADateTime_003E_002E_003D(dateTime, now);
		try
		{
			if (indexableItem.LastModifiedTime.HasValue)
			{
				DateTime value = indexableItem.LastModifiedTime.Value;
				global::_003CModule_003E.gcroot_003CSystem_003A_003ADateTime_003E_002E_003D(dateTime, value);
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int GetChangedItems(ISmartContainer smartContainer, DateTime lastModifiedSince, auto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E* linksHandle, [MarshalAs(UnmanagedType.U1)] bool idsOnly)
	{
		int result = 0;
		if (null == smartContainer)
		{
			return -2147467261;
		}
		try
		{
			DeleteEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_003E(linksHandle);
			IEnumerator<IItemInfo> new_ptr = smartContainer.EnumerateChangedItems(lastModifiedSince, idsOnly);
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E_002Ereset(linksHandle, new_ptr);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int GetFolders(ISmartContainer smartContainer, auto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E* linksHandle)
	{
		int result = 0;
		if (null == smartContainer)
		{
			return -2147467261;
		}
		try
		{
			DeleteEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_003E(linksHandle);
			IEnumerator<IItemInfo> new_ptr = smartContainer.EnumerateFolders();
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E_002Ereset(linksHandle, new_ptr);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int ExtractDocumentContent(IDocument document, gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIDocumentContent_0020_005E_003E* contentHandle)
	{
		int result = 0;
		if (null == document)
		{
			return -2147467261;
		}
		try
		{
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIDocumentContent_0020_005E_003E_002E_003D(contentHandle, document.GetContent());
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIDocumentContent_0020_005E_003E_002E_003D(contentHandle, null);
		}
		return result;
	}

	public unsafe static int OpenAttachment(IAttachment attachment, gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIDocument_0020_005E_003E* documentHandle)
	{
		int result = 0;
		if (null == attachment)
		{
			return -2147467261;
		}
		try
		{
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIDocument_0020_005E_003E_002E_003D(documentHandle, attachment.Open());
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIDocument_0020_005E_003E_002E_003D(documentHandle, null);
		}
		return result;
	}

	public unsafe static int ExtractContainerProperties(IContainer container, gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_0020_005E_003E* fieldsHandle, int* fieldsCount)
	{
		int result = 0;
		if (null == container)
		{
			return -2147467261;
		}
		try
		{
			*fieldsCount = 0;
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_0020_005E_003E_002E_003D(fieldsHandle, container.GetFields());
			if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_0020_005E_003E_002E_002EPE_0024AAU_003F_0024IList_0040PE_0024AAUIField_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040_0040Generic_0040Collections_0040System_0040_0040(fieldsHandle))
			{
				*fieldsCount = global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_0020_005E_003E_002E_002D_003E(fieldsHandle).Count;
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_0020_005E_003E_002E_003D(fieldsHandle, null);
			*fieldsCount = 0;
		}
		return result;
	}

	public unsafe static int FetchItem(IConnector connector, IConnectionContext context, auto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIIndexableItem_0020_005E_003E* itemHandle)
	{
		int result = 0;
		if (null == connector)
		{
			return -2147467261;
		}
		if (null == context)
		{
			return -2147467261;
		}
		global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIIndexableItem_0020_005E_003E_002E_002EPE_0024AAUIIndexableItem_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIIndexableItem_0020_005E_003E*)itemHandle);
		global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIIndexableItem_0020_005E_003E_002E_003D((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIIndexableItem_0020_005E_003E*)itemHandle, null);
		try
		{
			IIndexableItem new_ptr = connector.FetchItem(context);
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIIndexableItem_0020_005E_003E_002Ereset(itemHandle, new_ptr);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int GetConnector(Uri uri, gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnector_0020_005E_003E* connectorHandle)
	{
		int result = 0;
		if (null == uri)
		{
			return -2147467261;
		}
		try
		{
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnector_0020_005E_003E_002E_003D(connectorHandle, ProtocolManager.GetConnector(uri));
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int FetchSecurityDescriptor(IIndexableItem item, byte* pBytes, uint dwSize, uint* pdwLength)
	{
		int result = 266768;
		if (null == item)
		{
			return -2147467261;
		}
		try
		{
			if (item.UsesPluggableAuthentication)
			{
				return 1;
			}
			*pdwLength = 0u;
			byte[] securityDescriptor = item.GetSecurityDescriptor();
			if (null != securityDescriptor)
			{
				*pdwLength = (uint)securityDescriptor.Length;
				if ((nuint)securityDescriptor.LongLength <= (nuint)(int)dwSize)
				{
					IntPtr destination = new IntPtr(pBytes);
					Marshal.Copy(securityDescriptor, 0, destination, securityDescriptor.Length);
					if (global::_003CModule_003E.IsValidSecurityDescriptor(pBytes) == 0)
					{
						uint lastError = global::_003CModule_003E.GetLastError();
						result = (((int)lastError > 0) ? ((int)(lastError & 0xFFFF) | -2147024896) : ((int)lastError));
					}
					else
					{
						result = 0;
					}
				}
				else
				{
					int num = -2147024774;
					result = -2147024774;
				}
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int FetchPluggableAuthenticationSecurityDescriptor(IIndexableItem item, byte* pBytes, uint dwSize, uint* pdwLength)
	{
		int result = 266768;
		if (null == item)
		{
			return -2147467261;
		}
		try
		{
			if (!item.UsesPluggableAuthentication)
			{
				return -2147467263;
			}
			*pdwLength = 0u;
			byte[] securityDescriptor = item.GetSecurityDescriptor();
			if (null != securityDescriptor)
			{
				*pdwLength = (uint)securityDescriptor.Length;
				if ((nuint)securityDescriptor.LongLength <= (nuint)(int)dwSize)
				{
					IntPtr destination = new IntPtr(pBytes);
					Marshal.Copy(securityDescriptor, 0, destination, securityDescriptor.Length);
					result = 0;
				}
				else
				{
					int num = -2147024774;
					result = -2147024774;
				}
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static void LogETWCrawlMonitoring(char* pcwszCorrelationId, int protocolHandlerTime, int repositoryTime, int threadWaitingTime, int numGetRequests, int numPostRequests)
	{
		//IL_0016: Expected I8, but got I
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj);
		*(long*)(&obj) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
		try
		{
			if (ToManagedString(&obj, pcwszCorrelationId) >= 0)
			{
				ULSHelper.LogETWCrawlMonitoring(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj)), protocolHandlerTime, repositoryTime, threadWaitingTime, numGetRequests, numPostRequests);
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
	}

	public unsafe static void Log(Exception ex, int* hr)
	{
		//IL_002d: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		//IL_0033: Expected I, but got I8
		//IL_004b: Expected I, but got I8
		//IL_005e: Expected I, but got I8
		//IL_0076: Expected I, but got I8
		//IL_0084: Expected I, but got I8
		BDCExceptionMapper.LogException(ex);
		*hr = (int)BDCExceptionMapper.GetHresultFromException(ex);
		string errorMessageFromException = BDCExceptionMapper.GetErrorMessageFromException(ex);
		if (!string.IsNullOrEmpty(errorMessageFromException))
		{
			IntPtr hglobal = Marshal.StringToHGlobalUni(errorMessageFromException);
			char* ptr = (char*)hglobal.ToInt64();
			ICreateErrorInfo* ptr2 = null;
			IErrorInfo* ptr3 = null;
			if (global::_003CModule_003E.CreateErrorInfo(&ptr2) >= 0 && ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, int>)(*(ulong*)(*(long*)ptr2 + 40)))((nint)ptr2, ptr) >= 0 && ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, void**, int>)(*(ulong*)(*(ulong*)ptr2)))((nint)ptr2, (_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_IErrorInfo), (void**)(&ptr3)) >= 0)
			{
				global::_003CModule_003E.SetErrorInfo(0u, ptr3);
				IErrorInfo* intPtr = ptr3;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr + 16)))((nint)intPtr);
				ICreateErrorInfo* intPtr2 = ptr2;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr2 + 16)))((nint)intPtr2);
				Marshal.FreeHGlobal(hglobal);
			}
		}
	}

	public unsafe static int ToManagedString(auto_gcroot_003CSystem_003A_003AString_0020_005E_003E* strHandle, char* pcswzUnManagedString)
	{
		int result = 0;
		if (0L == (nint)pcswzUnManagedString)
		{
			return -2147467261;
		}
		IntPtr ptr = new IntPtr(pcswzUnManagedString);
		global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)strHandle);
		global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)strHandle, null);
		try
		{
			string new_ptr = Marshal.PtrToStringUni(ptr);
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002Ereset(strHandle, new_ptr);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int CreateImpersonatedContext(auto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E* contextHandle, char* pwszUrl, char* pwzsCrawlTarget, [MarshalAs(UnmanagedType.U1)] bool useSslWithCT, [MarshalAs(UnmanagedType.U1)] bool useCTForIntranet, void* hImpersonationToken, byte* pBytes, uint cBytes, uint filterPipeFlags, bool* revertToFullCrawl, bool* updateSecurity, char* pcwszProxyName, char* pcwszByPassList, uint dwLocalByPassProxy, char* pcwszProxyUserName, char* pcwszProxyPassword, uint crawlId, char* pcwszUserAgent)
	{
		//IL_0072: Expected I8, but got I
		//IL_00cd: Expected I8, but got I
		//IL_00e4: Expected I8, but got I
		//IL_01ea: Expected I8, but got I
		//IL_0201: Expected I8, but got I
		//IL_0386: Expected I8, but got I
		int num = 0;
		if (0L == (nint)hImpersonationToken)
		{
			return -2147467261;
		}
		if (0L == (nint)pcwszProxyName)
		{
			return -2147467261;
		}
		if (0L == (nint)pcwszByPassList)
		{
			return -2147467261;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AUri_0020_005E_003E obj);
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bctor_007D(&obj);
		int result;
		try
		{
			num = ToManagedUri(&obj, pwszUrl);
			if (num < 0)
			{
				result = num;
				goto IL_0050;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj2);
		int result2;
		try
		{
			*(long*)(&obj2) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
			try
			{
				num = ToManagedString(&obj2, pwzsCrawlTarget);
				if (num < 0)
				{
					result2 = num;
					goto IL_0094;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_005b;
			IL_0094:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_00ab;
			end_IL_005b:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj4);
		IntPtr impersonationToken;
		int result3;
		try
		{
			try
			{
				*(long*)(&obj3) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
				try
				{
					*(long*)(&obj4) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
					try
					{
						impersonationToken = new IntPtr(hImpersonationToken);
						num = ToManagedString(&obj3, pcwszProxyName);
						if (num < 0)
						{
							result3 = num;
							goto IL_0110;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_00cd;
					IL_0110:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0127;
					end_IL_00cd:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_00b6;
				IL_0127:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_013e;
				end_IL_00b6:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_00b6_2;
			IL_013e:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0155;
			end_IL_00b6_2:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		int result4;
		try
		{
			try
			{
				try
				{
					try
					{
						num = ToManagedString(&obj4, pcwszByPassList);
						if (num < 0)
						{
							result4 = num;
							goto IL_0183;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_0160;
					IL_0183:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_019a;
					end_IL_0160:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_0160_2;
				IL_019a:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_01b1;
				end_IL_0160_2:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_0160_3;
			IL_01b1:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_01c8;
			end_IL_0160_3:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj5);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj6);
		int result5;
		try
		{
			try
			{
				try
				{
					try
					{
						*(long*)(&obj5) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
						try
						{
							*(long*)(&obj6) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
							try
							{
								if (pcwszProxyUserName != null && *pcwszProxyUserName != 0 && pcwszProxyPassword != null && *pcwszProxyPassword != 0)
								{
									num = ToManagedString(&obj5, pcwszProxyUserName);
									if (num >= 0)
									{
										goto IL_02cb;
									}
									result5 = num;
									goto IL_024d;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_01ea;
							IL_024d:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_0264;
							end_IL_01ea:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_01d3;
						IL_0264:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_027b;
						end_IL_01d3:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_01d3_2;
					IL_027b:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0292;
					end_IL_01d3_2:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_01d3_3;
				IL_0292:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_02a9;
				end_IL_01d3_3:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_01d3_4;
			IL_02a9:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_02c0;
			end_IL_01d3_4:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		goto IL_036f;
		IL_036f:
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj7);
		int result6;
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								*(long*)(&obj7) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
								try
								{
									if (pcwszUserAgent != null)
									{
										num = ToManagedString(&obj7, pcwszUserAgent);
										if (num < 0)
										{
											result6 = num;
											goto IL_03b5;
										}
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj7);
									throw;
								}
								goto end_IL_036f;
								IL_03b5:
								global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj7);
								goto IL_03cc;
								end_IL_036f:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_036f_2;
							IL_03cc:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_03e3;
							end_IL_036f_2:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_036f_3;
						IL_03e3:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_03fa;
						end_IL_036f_3:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_036f_4;
					IL_03fa:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0411;
					end_IL_036f_4:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_036f_5;
				IL_0411:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_0428;
				end_IL_036f_5:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_036f_6;
			IL_0428:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_043f;
			end_IL_036f_6:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		int result7;
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								try
								{
									bool bypassProxyForLocalAddress = dwLocalByPassProxy == 1;
									global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E_002E_002EPE_0024AAUIConnectionContext_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E*)contextHandle);
									global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E_002E_003D((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E*)contextHandle, null);
									try
									{
										string proxyPassword = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj6));
										string proxyUserName = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj5));
										string proxyBypassList = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj4));
										CProxyInfo proxyInfo = new CProxyInfo(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj3)), proxyBypassList, bypassProxyForLocalAddress, proxyUserName, proxyPassword);
										string userAgent = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj7));
										string crawlTarget = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj2));
										CCrawlContext cCrawlContext = new CImpersonatedContext(global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_002EPE_0024AAVUri_0040System_0040_0040(&obj), crawlTarget, useSslWithCT, useCTForIntranet, impersonationToken, pBytes, cBytes, filterPipeFlags, (IProxyInfo)(object)proxyInfo, crawlId, userAgent);
										*revertToFullCrawl = cCrawlContext.RevertToFullCrawl();
										*updateSecurity = cCrawlContext.UpdateSecurity();
										global::_003CModule_003E.msclr_002Eauto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E_002Ereset(contextHandle, (IConnectionContext)(object)cCrawlContext);
									}
									catch (Exception ex)
									{
										Log(ex, &num);
									}
									result7 = num;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj7);
									throw;
								}
								global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj7);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result7;
		IL_0364:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		int result8;
		return result8;
		IL_02c0:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result5;
		IL_0050:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result;
		IL_01c8:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result4;
		IL_0155:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result3;
		IL_00ab:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result2;
		IL_043f:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result6;
		IL_02cb:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								num = ToManagedString(&obj6, pcwszProxyPassword);
								if (num < 0)
								{
									result8 = num;
									goto IL_02f1;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_02cb;
							IL_02f1:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_0308;
							end_IL_02cb:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_02cb_2;
						IL_0308:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_031f;
						end_IL_02cb_2:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_02cb_3;
					IL_031f:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0336;
					end_IL_02cb_3:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_02cb_4;
				IL_0336:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_034d;
				end_IL_02cb_4:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_02cb_5;
			IL_034d:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0364;
			end_IL_02cb_5:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		goto IL_036f;
	}

	public unsafe static int CreateBasicAuthenticationContext(auto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E* contextHandle, char* pwszUrl, char* pwzsCrawlTarget, [MarshalAs(UnmanagedType.U1)] bool useSslWithCT, [MarshalAs(UnmanagedType.U1)] bool useCTForIntranet, char* pwszUser, char* pwszPassword, byte* pBytes, uint cBytes, uint filterPipeFlags, bool* revertToFullCrawl, bool* updateSecurity, char* pcwszProxyName, char* pcwszByPassList, uint dwLocalByPassProxy, char* pcwszProxyUserName, char* pcwszProxyPassword, uint crawlId, char* pcwszUserAgent)
	{
		//IL_0066: Expected I8, but got I
		//IL_00c1: Expected I8, but got I
		//IL_00d8: Expected I8, but got I
		//IL_02b7: Expected I8, but got I
		//IL_02ce: Expected I8, but got I
		//IL_042d: Expected I8, but got I
		//IL_0444: Expected I8, but got I
		//IL_0625: Expected I8, but got I
		int num = 0;
		if (0L == (nint)pwszUser)
		{
			return -2147467261;
		}
		if (0L == (nint)pwszPassword)
		{
			return -2147467261;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AUri_0020_005E_003E obj);
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bctor_007D(&obj);
		int result;
		try
		{
			num = ToManagedUri(&obj, pwszUrl);
			if (num < 0)
			{
				result = num;
				goto IL_0044;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj2);
		int result2;
		try
		{
			*(long*)(&obj2) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
			try
			{
				num = ToManagedString(&obj2, pwzsCrawlTarget);
				if (num < 0)
				{
					result2 = num;
					goto IL_0088;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_004f;
			IL_0088:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_009f;
			end_IL_004f:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj4);
		int result3;
		try
		{
			try
			{
				*(long*)(&obj3) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
				try
				{
					*(long*)(&obj4) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
					try
					{
						num = ToManagedString(&obj3, pwszUser);
						if (num < 0)
						{
							result3 = num;
							goto IL_00fb;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_00c1;
					IL_00fb:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0112;
					end_IL_00c1:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_00aa;
				IL_0112:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_0129;
				end_IL_00aa:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_00aa_2;
			IL_0129:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0140;
			end_IL_00aa_2:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		int result4;
		try
		{
			try
			{
				try
				{
					try
					{
						num = ToManagedString(&obj4, pwszPassword);
						if (num < 0)
						{
							result4 = num;
							goto IL_016e;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_014b;
					IL_016e:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0185;
					end_IL_014b:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_014b_2;
				IL_0185:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_019c;
				end_IL_014b_2:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_014b_3;
			IL_019c:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_01b3;
			end_IL_014b_3:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		try
		{
			try
			{
				try
				{
					try
					{
						if (0L == (nint)pcwszProxyName)
						{
							num = -2147467261;
							goto IL_01dc;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_01be;
					IL_01dc:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_01f3;
					end_IL_01be:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_01be_2;
				IL_01f3:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_020a;
				end_IL_01be_2:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_01be_3;
			IL_020a:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0221;
			end_IL_01be_3:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		try
		{
			try
			{
				try
				{
					try
					{
						if (0L == (nint)pcwszByPassList)
						{
							num = -2147467261;
							goto IL_024d;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_022f;
					IL_024d:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0264;
					end_IL_022f:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_022f_2;
				IL_0264:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_027b;
				end_IL_022f_2:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_022f_3;
			IL_027b:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0292;
			end_IL_022f_3:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj5);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj6);
		int result5;
		try
		{
			try
			{
				try
				{
					try
					{
						*(long*)(&obj5) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
						try
						{
							*(long*)(&obj6) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
							try
							{
								num = ToManagedString(&obj5, pcwszProxyName);
								if (num < 0)
								{
									result5 = num;
									goto IL_02f4;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_02b7;
							IL_02f4:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_030b;
							end_IL_02b7:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_02a0;
						IL_030b:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_0322;
						end_IL_02a0:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_02a0_2;
					IL_0322:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0339;
					end_IL_02a0_2:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_02a0_3;
				IL_0339:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_0350;
				end_IL_02a0_3:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_02a0_4;
			IL_0350:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0367;
			end_IL_02a0_4:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		int result6;
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								num = ToManagedString(&obj6, pcwszByPassList);
								if (num < 0)
								{
									result6 = num;
									goto IL_0398;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_0372;
							IL_0398:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_03af;
							end_IL_0372:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_0372_2;
						IL_03af:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_03c6;
						end_IL_0372_2:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_0372_3;
					IL_03c6:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_03dd;
					end_IL_0372_3:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_0372_4;
				IL_03dd:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_03f4;
				end_IL_0372_4:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_0372_5;
			IL_03f4:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_040b;
			end_IL_0372_5:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj7);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj8);
		int result7;
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								*(long*)(&obj7) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
								try
								{
									*(long*)(&obj8) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
									try
									{
										if (pcwszProxyUserName != null && *pcwszProxyUserName != 0 && pcwszProxyPassword != null && *pcwszProxyPassword != 0)
										{
											num = ToManagedString(&obj7, pcwszProxyUserName);
											if (num >= 0)
											{
												goto IL_053c;
											}
											result7 = num;
											goto IL_0490;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj8);
										throw;
									}
									goto end_IL_042d;
									IL_0490:
									global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj8);
									goto IL_04a7;
									end_IL_042d:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj7);
									throw;
								}
								goto end_IL_0416;
								IL_04a7:
								global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj7);
								goto IL_04be;
								end_IL_0416:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_0416_2;
							IL_04be:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_04d5;
							end_IL_0416_2:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_0416_3;
						IL_04d5:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_04ec;
						end_IL_0416_3:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_0416_4;
					IL_04ec:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0503;
					end_IL_0416_4:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_0416_5;
				IL_0503:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_051a;
				end_IL_0416_5:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_0416_6;
			IL_051a:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0531;
			end_IL_0416_6:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		goto IL_060e;
		IL_060e:
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj9);
		int result8;
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								try
								{
									try
									{
										*(long*)(&obj9) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
										try
										{
											if (pcwszUserAgent != null)
											{
												num = ToManagedString(&obj9, pcwszUserAgent);
												if (num < 0)
												{
													result8 = num;
													goto IL_0654;
												}
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj9);
											throw;
										}
										goto end_IL_060e;
										IL_0654:
										global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj9);
										goto IL_066b;
										end_IL_060e:;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj8);
										throw;
									}
									goto end_IL_060e_2;
									IL_066b:
									global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj8);
									goto IL_0682;
									end_IL_060e_2:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj7);
									throw;
								}
								goto end_IL_060e_3;
								IL_0682:
								global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj7);
								goto IL_0699;
								end_IL_060e_3:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_060e_4;
							IL_0699:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_06b0;
							end_IL_060e_4:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_060e_5;
						IL_06b0:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_06c7;
						end_IL_060e_5:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_060e_6;
					IL_06c7:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_06de;
					end_IL_060e_6:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_060e_7;
				IL_06de:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_06f5;
				end_IL_060e_7:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_060e_8;
			IL_06f5:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_070c;
			end_IL_060e_8:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		int result9;
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								try
								{
									try
									{
										try
										{
											bool bypassProxyForLocalAddress = dwLocalByPassProxy == 1;
											global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E_002E_002EPE_0024AAUIConnectionContext_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E*)contextHandle);
											global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E_002E_003D((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E*)contextHandle, null);
											try
											{
												string proxyPassword = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj8));
												string proxyUserName = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj7));
												string proxyBypassList = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj6));
												CProxyInfo proxyInfo = new CProxyInfo(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj5)), proxyBypassList, bypassProxyForLocalAddress, proxyUserName, proxyPassword);
												string userAgent = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj9));
												string passWord = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj4));
												string userName = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj3));
												string crawlTarget = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj2));
												CCrawlContext cCrawlContext = new CBasicAuthenticationContext(global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_002EPE_0024AAVUri_0040System_0040_0040(&obj), crawlTarget, useSslWithCT, useCTForIntranet, userName, passWord, pBytes, cBytes, filterPipeFlags, (IProxyInfo)(object)proxyInfo, crawlId, userAgent);
												*revertToFullCrawl = cCrawlContext.RevertToFullCrawl();
												*updateSecurity = cCrawlContext.UpdateSecurity();
												global::_003CModule_003E.msclr_002Eauto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E_002Ereset(contextHandle, (IConnectionContext)(object)cCrawlContext);
											}
											catch (Exception ex)
											{
												Log(ex, &num);
											}
											result9 = num;
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj9);
											throw;
										}
										global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj9);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj8);
										throw;
									}
									global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj8);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj7);
									throw;
								}
								global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj7);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result9;
		IL_070c:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result8;
		IL_0044:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result;
		IL_0531:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result7;
		IL_040b:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result6;
		IL_0367:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result5;
		IL_0292:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return -2147467261;
		IL_0221:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return -2147467261;
		IL_01b3:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result4;
		IL_0140:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result3;
		IL_009f:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result2;
		IL_053c:
		int result10;
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								try
								{
									try
									{
										num = ToManagedString(&obj8, pcwszProxyPassword);
										if (num < 0)
										{
											result10 = num;
											goto IL_0562;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj8);
										throw;
									}
									goto end_IL_053c;
									IL_0562:
									global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj8);
									goto IL_0579;
									end_IL_053c:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj7);
									throw;
								}
								goto end_IL_053c_2;
								IL_0579:
								global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj7);
								goto IL_0590;
								end_IL_053c_2:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_053c_3;
							IL_0590:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_05a7;
							end_IL_053c_3:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_053c_4;
						IL_05a7:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_05be;
						end_IL_053c_4:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_053c_5;
					IL_05be:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_05d5;
					end_IL_053c_5:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_053c_6;
				IL_05d5:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_05ec;
				end_IL_053c_6:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_053c_7;
			IL_05ec:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0603;
			end_IL_053c_7:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		goto IL_060e;
		IL_0603:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result10;
	}

	public unsafe static int CreateAnonymousContext(auto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E* contextHandle, char* pwszUrl, char* pwzsCrawlTarget, [MarshalAs(UnmanagedType.U1)] bool useSslWithCT, [MarshalAs(UnmanagedType.U1)] bool useCTForIntranet, byte* pBytes, uint cBytes, uint filterPipeFlags, bool* revertToFullCrawl, bool* updateSecurity, char* pcwszProxyName, char* pcwszByPassList, uint dwLocalByPassProxy, char* pcwszProxyUserName, char* pcwszProxyPassword, uint crawlId, char* pcwszUserAgent)
	{
		//IL_004e: Expected I8, but got I
		//IL_012f: Expected I8, but got I
		//IL_0146: Expected I8, but got I
		//IL_0243: Expected I8, but got I
		//IL_025a: Expected I8, but got I
		//IL_03df: Expected I8, but got I
		int num = 0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AUri_0020_005E_003E obj);
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bctor_007D(&obj);
		int result;
		try
		{
			num = ToManagedUri(&obj, pwszUrl);
			if (num < 0)
			{
				result = num;
				goto IL_002c;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj2);
		int result2;
		try
		{
			*(long*)(&obj2) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
			try
			{
				num = ToManagedString(&obj2, pwzsCrawlTarget);
				if (num < 0)
				{
					result2 = num;
					goto IL_0070;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_0037;
			IL_0070:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0087;
			end_IL_0037:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		try
		{
			try
			{
				if (0L == (nint)pcwszProxyName)
				{
					num = -2147467261;
					goto IL_00b0;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_0092;
			IL_00b0:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_00c7;
			end_IL_0092:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		try
		{
			try
			{
				if (0L == (nint)pcwszByPassList)
				{
					num = -2147467261;
					goto IL_00f3;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_00d5;
			IL_00f3:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_010a;
			end_IL_00d5:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj4);
		int result3;
		try
		{
			try
			{
				*(long*)(&obj3) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
				try
				{
					*(long*)(&obj4) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
					try
					{
						num = ToManagedString(&obj3, pcwszProxyName);
						if (num < 0)
						{
							result3 = num;
							goto IL_0169;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_012f;
					IL_0169:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_0180;
					end_IL_012f:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_0118;
				IL_0180:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_0197;
				end_IL_0118:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_0118_2;
			IL_0197:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_01ae;
			end_IL_0118_2:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		int result4;
		try
		{
			try
			{
				try
				{
					try
					{
						num = ToManagedString(&obj4, pcwszByPassList);
						if (num < 0)
						{
							result4 = num;
							goto IL_01dc;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_01b9;
					IL_01dc:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_01f3;
					end_IL_01b9:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_01b9_2;
				IL_01f3:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_020a;
				end_IL_01b9_2:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_01b9_3;
			IL_020a:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0221;
			end_IL_01b9_3:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj5);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj6);
		int result5;
		try
		{
			try
			{
				try
				{
					try
					{
						*(long*)(&obj5) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
						try
						{
							*(long*)(&obj6) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
							try
							{
								if (pcwszProxyUserName != null && *pcwszProxyUserName != 0 && pcwszProxyPassword != null && *pcwszProxyPassword != 0)
								{
									num = ToManagedString(&obj5, pcwszProxyUserName);
									if (num >= 0)
									{
										goto IL_0324;
									}
									result5 = num;
									goto IL_02a6;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_0243;
							IL_02a6:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_02bd;
							end_IL_0243:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_022c;
						IL_02bd:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_02d4;
						end_IL_022c:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_022c_2;
					IL_02d4:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_02eb;
					end_IL_022c_2:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_022c_3;
				IL_02eb:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_0302;
				end_IL_022c_3:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_022c_4;
			IL_0302:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0319;
			end_IL_022c_4:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		goto IL_03c8;
		IL_002c:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result;
		IL_0087:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result2;
		IL_0498:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		int result6;
		return result6;
		IL_0319:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result5;
		IL_0221:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result4;
		IL_01ae:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result3;
		IL_010a:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return -2147467261;
		IL_0324:
		int result7;
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								num = ToManagedString(&obj6, pcwszProxyPassword);
								if (num < 0)
								{
									result7 = num;
									goto IL_034a;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_0324;
							IL_034a:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_0361;
							end_IL_0324:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_0324_2;
						IL_0361:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_0378;
						end_IL_0324_2:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_0324_3;
					IL_0378:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_038f;
					end_IL_0324_3:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_0324_4;
				IL_038f:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_03a6;
				end_IL_0324_4:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_0324_5;
			IL_03a6:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_03bd;
			end_IL_0324_5:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		goto IL_03c8;
		IL_03bd:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result7;
		IL_03c8:
		System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj7);
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								*(long*)(&obj7) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
								try
								{
									if (pcwszUserAgent != null)
									{
										num = ToManagedString(&obj7, pcwszUserAgent);
										if (num < 0)
										{
											result6 = num;
											goto IL_040e;
										}
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj7);
									throw;
								}
								goto end_IL_03c8;
								IL_040e:
								global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj7);
								goto IL_0425;
								end_IL_03c8:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							goto end_IL_03c8_2;
							IL_0425:
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
							goto IL_043c;
							end_IL_03c8_2:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						goto end_IL_03c8_3;
						IL_043c:
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
						goto IL_0453;
						end_IL_03c8_3:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					goto end_IL_03c8_4;
					IL_0453:
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
					goto IL_046a;
					end_IL_03c8_4:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				goto end_IL_03c8_5;
				IL_046a:
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
				goto IL_0481;
				end_IL_03c8_5:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			goto end_IL_03c8_6;
			IL_0481:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
			goto IL_0498;
			end_IL_03c8_6:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		int result8;
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								try
								{
									bool bypassProxyForLocalAddress = dwLocalByPassProxy == 1;
									global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E_002E_002EPE_0024AAUIConnectionContext_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E*)contextHandle);
									global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E_002E_003D((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E*)contextHandle, null);
									try
									{
										string proxyPassword = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj6));
										string proxyUserName = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj5));
										string proxyBypassList = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj4));
										CProxyInfo proxyInfo = new CProxyInfo(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj3)), proxyBypassList, bypassProxyForLocalAddress, proxyUserName, proxyPassword);
										string userAgent = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj7));
										string crawlTarget = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj2));
										CCrawlContext cCrawlContext = new CCrawlContext(global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_002EPE_0024AAVUri_0040System_0040_0040(&obj), crawlTarget, useSslWithCT, useCTForIntranet, (AuthType)4, pBytes, cBytes, filterPipeFlags, (IProxyInfo)(object)proxyInfo, crawlId, userAgent);
										*revertToFullCrawl = cCrawlContext.RevertToFullCrawl();
										*updateSecurity = cCrawlContext.UpdateSecurity();
										global::_003CModule_003E.msclr_002Eauto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIConnectionContext_0020_005E_003E_002Ereset(contextHandle, (IConnectionContext)(object)cCrawlContext);
									}
									catch (Exception ex)
									{
										Log(ex, &num);
									}
									result8 = num;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj7);
									throw;
								}
								global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj7);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj6);
								throw;
							}
							global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj6);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj5);
							throw;
						}
						global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj5);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj4);
						throw;
					}
					global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj4);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj3);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AUri_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return result8;
		IL_00c7:
		global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_007Bdtor_007D(&obj);
		return -2147467261;
	}

	public unsafe static int ToManagedUri(gcroot_003CSystem_003A_003AUri_0020_005E_003E* uriHandle, char* pwszUrl)
	{
		//IL_0019: Expected I8, but got I
		int num = 0;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out auto_gcroot_003CSystem_003A_003AString_0020_005E_003E obj);
			*(long*)(&obj) = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
			int result;
			try
			{
				num = ToManagedString(&obj, pwszUrl);
				if (num < 0)
				{
					result = num;
					goto IL_003a;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			try
			{
				string uriString = global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)(&obj));
				global::_003CModule_003E.gcroot_003CSystem_003A_003AUri_0020_005E_003E_002E_003D(uriHandle, new Uri(uriString));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<auto_gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
			goto end_IL_0002;
			IL_003a:
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return result;
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			Log(ex, &num);
		}
		return num;
	}

	public unsafe static int GetAllItems(IContainer container, auto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E* linksHandle, [MarshalAs(UnmanagedType.U1)] bool securityUpdateOnly)
	{
		int result = 0;
		if (null == container)
		{
			return -2147467261;
		}
		try
		{
			DeleteEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_003E(linksHandle);
			IEnumerator<IItemInfo> new_ptr = container.Enumerate(securityUpdateOnly);
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E_002Ereset(linksHandle, new_ptr);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int GetChanges(ISynchronizableContainer container, byte* pBytes, uint cbBytes, auto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E* linksHandle)
	{
		int num = 0;
		if (null == container)
		{
			return -2147467261;
		}
		try
		{
			DeleteEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_003E(linksHandle);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E obj);
			int result;
			if (0L != (nint)pBytes && cbBytes != 0)
			{
				global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bctor_007D(&obj);
				try
				{
					if (num < 0)
					{
						result = num;
						goto IL_0046;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				try
				{
					try
					{
						global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_003D(&obj, new byte[cbBytes]);
						IntPtr source = new IntPtr(pBytes);
						Marshal.Copy(source, global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_002EP_002401EAE(&obj), 0, (int)cbBytes);
					}
					catch (Exception ex)
					{
						Log(ex, &num);
					}
					container.SynchronizationCookie = global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_002EP_002401EAE(&obj);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D(&obj);
			}
			IEnumerator<IItemChangeInfo> new_ptr = container.EnumerateChanges();
			global::_003CModule_003E.msclr_002Eauto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E_002Ereset(linksHandle, new_ptr);
			goto end_IL_000d;
			IL_0046:
			global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D(&obj);
			return result;
			end_IL_000d:;
		}
		catch (Exception ex2)
		{
			Log(ex2, &num);
		}
		return num;
	}

	public unsafe static int ExtractSynchronizationCookie(ISynchronizableContainer container, tagPROPVARIANT* pPropValue)
	{
		//IL_0016: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		int num = 0;
		if (0L == (nint)pPropValue)
		{
			return -2147467261;
		}
		*(short*)pPropValue = 65;
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((ulong)(nint)pPropValue + 8uL);
		*(int*)ptr = 0;
		tagPROPVARIANT* ptr2 = (tagPROPVARIANT*)((ulong)(nint)pPropValue + 16uL);
		*(long*)ptr2 = 0L;
		try
		{
			if (null != container.SynchronizationCookie)
			{
				*(int*)ptr = container.SynchronizationCookie.Length;
				num = ToUnmanagedByteArray(container.SynchronizationCookie, (byte**)ptr2);
			}
		}
		catch (Exception ex)
		{
			Log(ex, &num);
		}
		finally
		{
			if (num < 0)
			{
				*(short*)pPropValue = 65;
				*(int*)((ulong)(nint)pPropValue + 8uL) = 0;
				*(long*)((ulong)(nint)pPropValue + 16uL) = 0L;
			}
		}
		return num;
	}

	public unsafe static int ToUnmanagedByteArray(byte[] source, byte** ppBytes)
	{
		//IL_0021: Expected I8, but got I
		if (0L == (nint)ppBytes)
		{
			return -2147467261;
		}
		if (null == source)
		{
			return -2147467261;
		}
		void* ptr = global::_003CModule_003E.CoTaskMemAlloc((ulong)source.LongLength);
		*(long*)ppBytes = (nint)ptr;
		if (0L == (nint)ptr)
		{
			return -2147024882;
		}
		IntPtr destination = new IntPtr(ptr);
		Marshal.Copy(source, 0, destination, source.Length);
		return 0;
	}

	public unsafe static int ExtractFromListAt_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_003E(int index, IList<IAttachment> list, gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_0020_005E_003E* valueHandle)
	{
		int result = 0;
		if (null == list)
		{
			return -2147467261;
		}
		try
		{
			IAttachment val = list[index];
			if (null == val)
			{
				result = -2147467261;
				return -2147467261;
			}
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_0020_005E_003E_002E_003D(valueHandle, val);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIAttachment_0020_005E_003E_002E_003D(valueHandle, null);
		}
		return result;
	}

	public unsafe static int FillOutPSTATForProperty(IField prop, tagSTAT_CHUNK* pStat)
	{
		//IL_006b: Expected I, but got I8
		//IL_0095: Expected I, but got I8
		int result = 0;
		if (null == prop)
		{
			return -2147467261;
		}
		if (0L == (nint)pStat)
		{
			return -2147467261;
		}
		try
		{
			*(int*)((ulong)(nint)pStat + 4uL) = 2;
			*(int*)((ulong)(nint)pStat + 8uL) = 2;
			int num = ((!prop.LCID.HasValue) ? 1033 : prop.LCID.Value);
			*(int*)((ulong)(nint)pStat + 12uL) = num;
			*(int*)((ulong)(nint)pStat + 32uL) = 0;
			FromManagedString(prop.Name, (char**)((ulong)(nint)pStat + 40uL));
			ValueType valueType = prop.PropertySet;
			if (null != valueType && ((Guid?)valueType).HasValue)
			{
				Marshal.StructureToPtr(ptr: new IntPtr((void*)((ulong)(nint)pStat + 16uL)), structure: ((Guid?)valueType).Value, fDeleteOld: true);
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int FromManagedString(string managedString, char** pwszValue)
	{
		//IL_002f: Expected I8, but got I
		if (null != managedString)
		{
			if (managedString == null)
			{
				throw new ArgumentNullException("managedString");
			}
			void* ptr = Marshal.StringToHGlobalUni(managedString).ToPointer();
			*(long*)pwszValue = (nint)ptr;
			if (0L == (nint)ptr)
			{
				return -2147024882;
			}
		}
		else
		{
			*(long*)pwszValue = 0L;
		}
		return 0;
	}

	public unsafe static int SetStringOnPropVariant(string str, tagPROPVARIANT* pPropVariant, int position)
	{
		//IL_0048: Expected I, but got I8
		int result = 0;
		if (0L == (nint)pPropVariant)
		{
			return -2147467261;
		}
		long num = (long)position * 24L;
		*(short*)(*(long*)((ulong)(nint)pPropVariant + 16uL) + num) = 31;
		if (string.IsNullOrEmpty(str))
		{
			*(long*)(num + *(long*)((ulong)(nint)pPropVariant + 16uL) + 8) = 0L;
		}
		else
		{
			result = FromManagedString(str, (char**)(num + *(long*)((ulong)(nint)pPropVariant + 16uL) + 8));
		}
		return result;
	}

	public unsafe static int SetFileTimeOnPropVariant(DateTime date, tagPROPVARIANT* pPropVariant, int position)
	{
		if (0L == (nint)pPropVariant)
		{
			return -2147467261;
		}
		long num = date.ToFileTimeUtc();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _FILETIME fILETIME);
		*(int*)(&fILETIME) = (int)num;
		System.Runtime.CompilerServices.Unsafe.As<_FILETIME, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref fILETIME, 4)) = (int)(num >>> 32);
		long num2 = (long)position * 24L;
		*(short*)(*(long*)((ulong)(nint)pPropVariant + 16uL) + num2) = 64;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(num2 + *(long*)((ulong)(nint)pPropVariant + 16uL) + 8, ref fILETIME, 8);
		return 0;
	}

	public unsafe static int SetUriOnPropVariant(Uri uri, tagPROPVARIANT* pPropVariant, int position)
	{
		int result = 0;
		if (null == uri)
		{
			return -2147467261;
		}
		if (0L == (nint)pPropVariant)
		{
			return -2147467261;
		}
		try
		{
			result = SetStringOnPropVariant(uri.OriginalString, pPropVariant, position);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int CacheItemInfo([MarshalAs(UnmanagedType.U1)] bool revertToFullCrawl, [MarshalAs(UnmanagedType.U1)] bool updateSecurity, tagPROPVARIANT* pPropValue, IInfo itemInfo)
	{
		//IL_0021: Expected I, but got I8
		//IL_002b: Expected I, but got I8
		int num = 0;
		if (0L == (nint)pPropValue)
		{
			return -2147467261;
		}
		if (null == itemInfo)
		{
			return -2147467261;
		}
		*(short*)pPropValue = 65;
		tagPROPVARIANT* ptr = (tagPROPVARIANT*)((ulong)(nint)pPropValue + 8uL);
		*(int*)ptr = 0;
		tagPROPVARIANT* ptr2 = (tagPROPVARIANT*)((ulong)(nint)pPropValue + 16uL);
		*(long*)ptr2 = 0L;
		try
		{
			CItemCache cItemCache = new CItemCache(revertToFullCrawl, updateSecurity);
			cItemCache.Cache(itemInfo);
			byte[] array = cItemCache.Serialize();
			*(int*)ptr = array.Length;
			num = ToUnmanagedByteArray(array, (byte**)ptr2);
		}
		catch (Exception ex)
		{
			Log(ex, &num);
		}
		finally
		{
			if (num < 0)
			{
				*(short*)pPropValue = 65;
				*(int*)((ulong)(nint)pPropValue + 8uL) = 0;
				*(long*)((ulong)(nint)pPropValue + 16uL) = 0L;
			}
		}
		return num;
	}

	public unsafe static int ComputeHash(string input, gcroot_003CSystem_003A_003AString_0020_005E_003E* output)
	{
		int result = 0;
		if (null == input)
		{
			return -2147467261;
		}
		try
		{
			MD5 mD = MD5.Create();
			byte[] bytes = Encoding.Unicode.GetBytes(input);
			byte[] inArray = mD.ComputeHash(bytes);
			global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D(output, Convert.ToBase64String(inArray));
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int CopyString(char* pswzSource, char** ppswzDest)
	{
		//IL_003a: Expected I, but got I8
		if (0L == (nint)pswzSource)
		{
			return -2147467261;
		}
		ulong num = global::_003CModule_003E.wcsnlen(pswzSource, 65535uL);
		ulong num2 = *(ulong*)ppswzDest;
		if (0 == num2)
		{
			return -2147024882;
		}
		return (global::_003CModule_003E.wcsncpy_s((char*)num2, num + 1, pswzSource, ulong.MaxValue) == 80) ? (-2147024774) : 0;
	}

	public unsafe static int BindFilterToText(IText pText, IProtocolHandlerSite* pProtocolHandlerSite, IFilter** ppFilter)
	{
		//Discarded unreachable code: IL_05fb, IL_05fd, IL_05ff, IL_0601
		//IL_0009: Expected I8, but got I
		//IL_0349: Expected I, but got I8
		//IL_0306: Expected I, but got I8
		//IL_0306: Expected I, but got I8
		//IL_0318: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_0033: Expected I, but got I8
		//IL_0543: Expected I, but got I8
		//IL_054c: Expected I8, but got I
		//IL_0579: Expected I, but got I8
		//IL_0579: Expected I, but got I8
		//IL_05a3: Expected I, but got I8
		//IL_05a3: Expected I, but got I8
		//IL_05cd: Expected I, but got I8
		//IL_05cd: Expected I, but got I8
		//IL_05f7: Expected I, but got I8
		//IL_05f7: Expected I, but got I8
		//IL_00d2: Expected I, but got I8
		//IL_00d2: Expected I, but got I8
		//IL_0124: Expected I, but got I8
		//IL_0124: Expected I, but got I8
		//IL_04ae: Expected I, but got I8
		//IL_04ae: Expected I, but got I8
		//IL_04c7: Expected I, but got I8
		//IL_04c7: Expected I, but got I8
		//IL_04e0: Expected I, but got I8
		//IL_04e0: Expected I, but got I8
		//IL_04f9: Expected I, but got I8
		//IL_04f9: Expected I, but got I8
		//IL_0443: Expected I, but got I8
		//IL_0443: Expected I, but got I8
		//IL_045c: Expected I, but got I8
		//IL_045c: Expected I, but got I8
		//IL_0475: Expected I, but got I8
		//IL_0475: Expected I, but got I8
		//IL_048e: Expected I, but got I8
		//IL_048e: Expected I, but got I8
		//IL_022d: Expected I, but got I8
		//IL_022d: Expected I, but got I8
		//IL_03d8: Expected I, but got I8
		//IL_03d8: Expected I, but got I8
		//IL_0287: Expected I, but got I8
		//IL_029b: Expected I, but got I8
		//IL_029b: Expected I, but got I8
		//IL_029b: Expected I, but got I8
		//IL_03f1: Expected I, but got I8
		//IL_03f1: Expected I, but got I8
		//IL_040a: Expected I, but got I8
		//IL_040a: Expected I, but got I8
		//IL_0423: Expected I, but got I8
		//IL_0423: Expected I, but got I8
		//IL_036d: Expected I, but got I8
		//IL_036d: Expected I, but got I8
		//IL_0386: Expected I, but got I8
		//IL_0386: Expected I, but got I8
		//IL_039f: Expected I, but got I8
		//IL_039f: Expected I, but got I8
		//IL_03b8: Expected I, but got I8
		//IL_03b8: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		int num2 = 0;
		if (null == pText)
		{
			return -2147467261;
		}
		if (0L == (nint)pProtocolHandlerSite)
		{
			return -2147467261;
		}
		if (0L == (nint)ppFilter)
		{
			return -2147467261;
		}
		char* ptr = null;
		char* ptr2 = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIFilter_003E cComPtr_003CIFilter_003E);
		*(long*)(&cComPtr_003CIFilter_003E) = 0L;
		byte b = 0;
		int result5;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIPersistStream_003E cComPtr_003CIPersistStream_003E);
			*(long*)(&cComPtr_003CIPersistStream_003E) = 0L;
			byte b2 = 0;
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIUnknown_003E cComPtr_003CIUnknown_003E);
				*(long*)(&cComPtr_003CIUnknown_003E) = 0L;
				byte b3 = 0;
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIStream_003E cComPtr_003CIStream_003E);
					*(long*)(&cComPtr_003CIStream_003E) = 0L;
					byte b4 = 0;
					try
					{
						IntPtr intPtr = IntPtr.Zero;
						try
						{
							int result;
							int result2;
							int result3;
							int result4;
							try
							{
								System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AString_0020_005E_003E obj);
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D(&obj, pText.Extension);
								System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AString_0020_005E_003E obj2);
								try
								{
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D(&obj2, pText.ContentType);
									try
									{
										if (!string.IsNullOrEmpty(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj)))
										{
											ptr = (char*)Marshal.StringToHGlobalUni(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj)).ToPointer();
										}
										if (!string.IsNullOrEmpty(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj2)))
										{
											ptr2 = (char*)Marshal.StringToHGlobalUni(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj2)).ToPointer();
										}
										num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, char*, char*, IFilter**, int>)(*(ulong*)(*(long*)pProtocolHandlerSite + 24)))((nint)pProtocolHandlerSite, null, ptr2, ptr, (IFilter**)(&cComPtr_003CIFilter_003E));
										if (num2 < 0)
										{
											result = num2;
											goto IL_00ec;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
										throw;
									}
									goto end_IL_0065;
									IL_00ec:
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
									goto IL_0103;
									end_IL_0065:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
									throw;
								}
								try
								{
									try
									{
										num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CIFilter_003E)))))((nint)(*(long*)(&cComPtr_003CIFilter_003E)), (_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_IPersistStream), (void**)(&cComPtr_003CIPersistStream_003E));
										if (num2 < 0)
										{
											result2 = num2;
											goto IL_013e;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
										throw;
									}
									goto end_IL_0110;
									IL_013e:
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
									goto IL_0155;
									end_IL_0110:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
									throw;
								}
								System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E obj3);
								try
								{
									try
									{
										global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bctor_007D(&obj3);
										try
										{
											if (null != pText.Contents)
											{
												global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_003D(&obj3, pText.Contents);
											}
											else
											{
												global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_003D(&obj3, new byte[0]);
											}
											intPtr = Marshal.GetIUnknownForObject(new CManagedStream(new MemoryStream(global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_002EP_002401EAE(&obj3))));
											global::_003CModule_003E.ATL_002ECComPtr_003CIUnknown_003E_002E_003D(&cComPtr_003CIUnknown_003E, (IUnknown*)intPtr.ToPointer());
											if (0 == *(long*)(&cComPtr_003CIUnknown_003E))
											{
												num2 = -2147467261;
												result3 = -2147467261;
												goto IL_01de;
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D), &obj3);
											throw;
										}
										goto end_IL_0162;
										IL_01de:
										global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D(&obj3);
										goto IL_01f5;
										end_IL_0162:;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
										throw;
									}
									goto end_IL_0162_2;
									IL_01f5:
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
									goto IL_020c;
									end_IL_0162_2:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
									throw;
								}
								try
								{
									try
									{
										try
										{
											num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CIUnknown_003E)))))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)), (_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_IStream), (void**)(&cComPtr_003CIStream_003E));
											if (num2 < 0)
											{
												result4 = num2;
												goto IL_0247;
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D), &obj3);
											throw;
										}
										goto end_IL_0219;
										IL_0247:
										global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D(&obj3);
										goto IL_025e;
										end_IL_0219:;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
										throw;
									}
									goto end_IL_0219_2;
									IL_025e:
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
									goto IL_0275;
									end_IL_0219_2:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
									throw;
								}
								try
								{
									try
									{
										try
										{
											IStream* ptr3 = (IStream*)(*(ulong*)(&cComPtr_003CIStream_003E));
											num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IStream*, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 40)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)), (IStream*)(*(ulong*)(&cComPtr_003CIStream_003E)));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D), &obj3);
											throw;
										}
										global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D(&obj3);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
										throw;
									}
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
									throw;
								}
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
								goto end_IL_0057;
								IL_0103:
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
								goto IL_0498;
								IL_0275:
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
								goto IL_0354;
								IL_020c:
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
								goto IL_03c2;
								IL_0155:
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
								goto IL_042d;
								end_IL_0057:;
							}
							catch (Exception ex)
							{
								Log(ex, &num2);
							}
							catch when (((Func<bool>)delegate
							{
								// Could not convert BlockContainer to single expression
								uint exceptionCode = (uint)Marshal.GetExceptionCode();
								return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
							}).Invoke())
							{
								uint num3 = 0u;
								global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
								try
								{
									try
									{
										num2 = -2147467259;
										goto end_IL_0319;
									}
									catch when (((Func<bool>)delegate
									{
										// Could not convert BlockContainer to single expression
										num3 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
										return (byte)num3 != 0;
									}).Invoke())
									{
									}
									if (num3 != 0)
									{
										throw;
									}
									end_IL_0319:;
								}
								finally
								{
									global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num3);
								}
							}
							goto end_IL_0057_2;
							IL_0354:
							b4 = 1;
							if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
							}
							b3 = 1;
							if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
							}
							b2 = 1;
							if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
							}
							b = 1;
							if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
							}
							return result4;
							IL_0498:
							if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
							}
							b3 = 1;
							if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
							}
							b2 = 1;
							if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
							}
							b = 1;
							if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
							}
							return result;
							IL_042d:
							if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
							}
							b3 = 1;
							if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
							}
							b2 = 1;
							if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
							}
							b = 1;
							if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
							}
							return result2;
							IL_03c2:
							if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
							}
							b3 = 1;
							if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
							}
							b2 = 1;
							if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
							}
							b = 1;
							if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
							}
							return result3;
							end_IL_0057_2:;
						}
						finally
						{
							if (0L != (nint)ptr)
							{
								global::_003CModule_003E.CoTaskMemFree(ptr);
							}
							if (0L != (nint)ptr2)
							{
								global::_003CModule_003E.CoTaskMemFree(ptr2);
							}
							if (intPtr != IntPtr.Zero)
							{
								Marshal.Release(intPtr);
							}
						}
						if (num2 >= 0)
						{
							IFilter* ptr4 = (IFilter*)(*(ulong*)(&cComPtr_003CIFilter_003E));
							*(long*)(&cComPtr_003CIFilter_003E) = 0L;
							*(long*)ppFilter = (nint)ptr4;
						}
						result5 = num2;
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIStream_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIStream_003E_002E_007Bdtor_007D), &cComPtr_003CIStream_003E);
						}
						throw;
					}
					if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIUnknown_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIUnknown_003E_002E_007Bdtor_007D), &cComPtr_003CIUnknown_003E);
					}
					throw;
				}
				if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIPersistStream_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIPersistStream_003E_002E_007Bdtor_007D), &cComPtr_003CIPersistStream_003E);
				}
				throw;
			}
			if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIFilter_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIFilter_003E_002E_007Bdtor_007D), &cComPtr_003CIFilter_003E);
			}
			throw;
		}
		if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
		}
		return result5;
	}

	public unsafe static int BindFilterToStreamableField(IStreamableField pField, IProtocolHandlerSite* pProtocolHandlerSite, IFilter** pFilter, void* hImpersonationToken)
	{
		//Discarded unreachable code: IL_066a, IL_066c, IL_066e, IL_0670, IL_0673
		//IL_0009: Expected I8, but got I
		//IL_0301: Expected I, but got I8
		//IL_02be: Expected I, but got I8
		//IL_02be: Expected I, but got I8
		//IL_02d0: Expected I, but got I8
		//IL_057f: Expected I, but got I8
		//IL_0588: Expected I8, but got I
		//IL_05b5: Expected I, but got I8
		//IL_05b5: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		//IL_005d: Expected I, but got I8
		//IL_05df: Expected I, but got I8
		//IL_05df: Expected I, but got I8
		//IL_0609: Expected I, but got I8
		//IL_0609: Expected I, but got I8
		//IL_0633: Expected I, but got I8
		//IL_0633: Expected I, but got I8
		//IL_0104: Expected I, but got I8
		//IL_0104: Expected I, but got I8
		//IL_0156: Expected I, but got I8
		//IL_0156: Expected I, but got I8
		//IL_04c9: Expected I, but got I8
		//IL_04c9: Expected I, but got I8
		//IL_04e2: Expected I, but got I8
		//IL_04e2: Expected I, but got I8
		//IL_04fb: Expected I, but got I8
		//IL_04fb: Expected I, but got I8
		//IL_0514: Expected I, but got I8
		//IL_0514: Expected I, but got I8
		//IL_043d: Expected I, but got I8
		//IL_043d: Expected I, but got I8
		//IL_0456: Expected I, but got I8
		//IL_0456: Expected I, but got I8
		//IL_0213: Expected I, but got I8
		//IL_0213: Expected I, but got I8
		//IL_046f: Expected I, but got I8
		//IL_046f: Expected I, but got I8
		//IL_0488: Expected I, but got I8
		//IL_0488: Expected I, but got I8
		//IL_03b1: Expected I, but got I8
		//IL_03b1: Expected I, but got I8
		//IL_03ca: Expected I, but got I8
		//IL_03ca: Expected I, but got I8
		//IL_0256: Expected I, but got I8
		//IL_026a: Expected I, but got I8
		//IL_026a: Expected I, but got I8
		//IL_026a: Expected I, but got I8
		//IL_03e3: Expected I, but got I8
		//IL_03e3: Expected I, but got I8
		//IL_03fc: Expected I, but got I8
		//IL_03fc: Expected I, but got I8
		//IL_0325: Expected I, but got I8
		//IL_0325: Expected I, but got I8
		//IL_033e: Expected I, but got I8
		//IL_033e: Expected I, but got I8
		//IL_0357: Expected I, but got I8
		//IL_0357: Expected I, but got I8
		//IL_0370: Expected I, but got I8
		//IL_0370: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		int num2 = 0;
		if (null == pField)
		{
			return -2147467261;
		}
		if (0L == (nint)pProtocolHandlerSite)
		{
			return -2147467261;
		}
		if (0L == (nint)pFilter)
		{
			return -2147467261;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CImpersonater cImpersonater);
		global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bctor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
		try
		{
			System.Runtime.CompilerServices.Unsafe.As<CImpersonater, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cImpersonater, 8)) = 0L;
			global::_003CModule_003E.CImpersonater_002EImpersonate(&cImpersonater, hImpersonationToken);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
			throw;
		}
		byte b = 0;
		int result5;
		try
		{
			char* ptr = null;
			char* ptr2 = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIFilter_003E cComPtr_003CIFilter_003E);
			*(long*)(&cComPtr_003CIFilter_003E) = 0L;
			byte b2 = 0;
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIPersistStream_003E cComPtr_003CIPersistStream_003E);
				*(long*)(&cComPtr_003CIPersistStream_003E) = 0L;
				byte b3 = 0;
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIUnknown_003E cComPtr_003CIUnknown_003E);
					*(long*)(&cComPtr_003CIUnknown_003E) = 0L;
					byte b4 = 0;
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIStream_003E cComPtr_003CIStream_003E);
						*(long*)(&cComPtr_003CIStream_003E) = 0L;
						byte b5 = 0;
						try
						{
							IntPtr intPtr = IntPtr.Zero;
							IntPtr intPtr2 = new IntPtr(hImpersonationToken);
							try
							{
								int result;
								int result2;
								int result3;
								int result4;
								try
								{
									System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AString_0020_005E_003E obj);
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D(&obj, pField.Extension);
									System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AString_0020_005E_003E obj2);
									try
									{
										global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D(&obj2, pField.ContentType);
										try
										{
											if (!string.IsNullOrEmpty(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj)))
											{
												ptr = (char*)Marshal.StringToHGlobalUni(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj)).ToPointer();
											}
											if (!string.IsNullOrEmpty(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj2)))
											{
												ptr2 = (char*)Marshal.StringToHGlobalUni(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj2)).ToPointer();
											}
											num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, char*, char*, IFilter**, int>)(*(ulong*)(*(long*)pProtocolHandlerSite + 24)))((nint)pProtocolHandlerSite, null, ptr2, ptr, (IFilter**)(&cComPtr_003CIFilter_003E));
											if (num2 < 0)
											{
												result = num2;
												goto IL_011e;
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
											throw;
										}
										goto end_IL_0097;
										IL_011e:
										global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
										goto IL_0135;
										end_IL_0097:;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
										throw;
									}
									try
									{
										try
										{
											num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CIFilter_003E)))))((nint)(*(long*)(&cComPtr_003CIFilter_003E)), (_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_IPersistStream), (void**)(&cComPtr_003CIPersistStream_003E));
											if (num2 < 0)
											{
												result2 = num2;
												goto IL_0170;
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
											throw;
										}
										goto end_IL_0142;
										IL_0170:
										global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
										goto IL_0187;
										end_IL_0142:;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
										throw;
									}
									try
									{
										try
										{
											intPtr = Marshal.GetIUnknownForObject(new CManagedStream(pField.Open()));
											global::_003CModule_003E.ATL_002ECComPtr_003CIUnknown_003E_002E_003D(&cComPtr_003CIUnknown_003E, (IUnknown*)intPtr.ToPointer());
											if (0 == *(long*)(&cComPtr_003CIUnknown_003E))
											{
												num2 = -2147467261;
												result3 = -2147467261;
												goto IL_01db;
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
											throw;
										}
										goto end_IL_0194;
										IL_01db:
										global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
										goto IL_01f2;
										end_IL_0194:;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
										throw;
									}
									try
									{
										try
										{
											num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CIUnknown_003E)))))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)), (_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_IStream), (void**)(&cComPtr_003CIStream_003E));
											if (num2 < 0)
											{
												result4 = num2;
												goto IL_022d;
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
											throw;
										}
										goto end_IL_01ff;
										IL_022d:
										global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
										goto IL_0244;
										end_IL_01ff:;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
										throw;
									}
									try
									{
										try
										{
											IStream* ptr3 = (IStream*)(*(ulong*)(&cComPtr_003CIStream_003E));
											num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IStream*, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 40)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)), (IStream*)(*(ulong*)(&cComPtr_003CIStream_003E)));
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
											throw;
										}
										global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
										throw;
									}
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
									goto end_IL_0089;
									IL_0135:
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
									goto IL_04b3;
									IL_0244:
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
									goto IL_030c;
									IL_01f2:
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
									goto IL_039b;
									IL_0187:
									global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
									goto IL_0427;
									end_IL_0089:;
								}
								catch (Exception ex)
								{
									Log(ex, &num2);
								}
								catch when (((Func<bool>)delegate
								{
									// Could not convert BlockContainer to single expression
									uint exceptionCode = (uint)Marshal.GetExceptionCode();
									return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
								}).Invoke())
								{
									uint num3 = 0u;
									global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
									try
									{
										try
										{
											num2 = -2147467259;
											goto end_IL_02d1;
										}
										catch when (((Func<bool>)delegate
										{
											// Could not convert BlockContainer to single expression
											num3 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
											return (byte)num3 != 0;
										}).Invoke())
										{
										}
										if (num3 != 0)
										{
											throw;
										}
										end_IL_02d1:;
									}
									finally
									{
										global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num3);
									}
								}
								goto end_IL_0089_2;
								IL_030c:
								b5 = 1;
								if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
								}
								b4 = 1;
								if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
								}
								b3 = 1;
								if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
								}
								b2 = 1;
								if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
								}
								b = 1;
								try
								{
									global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
									throw;
								}
								global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
								return result4;
								IL_0427:
								if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
								}
								b4 = 1;
								if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
								}
								b3 = 1;
								if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
								}
								b2 = 1;
								if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
								}
								b = 1;
								try
								{
									global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
									throw;
								}
								global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
								return result2;
								IL_039b:
								if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
								}
								b4 = 1;
								if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
								}
								b3 = 1;
								if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
								}
								b2 = 1;
								if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
								}
								b = 1;
								try
								{
									global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
									throw;
								}
								global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
								return result3;
								IL_04b3:
								if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
								}
								b4 = 1;
								if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
								}
								b3 = 1;
								if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
								}
								b2 = 1;
								if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
								{
									((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
								}
								b = 1;
								try
								{
									global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
									throw;
								}
								global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
								return result;
								end_IL_0089_2:;
							}
							finally
							{
								if (0L != (nint)ptr)
								{
									global::_003CModule_003E.CoTaskMemFree(ptr);
								}
								if (0L != (nint)ptr2)
								{
									global::_003CModule_003E.CoTaskMemFree(ptr2);
								}
								if (intPtr != IntPtr.Zero)
								{
									Marshal.Release(intPtr);
								}
							}
							if (num2 >= 0)
							{
								IFilter* ptr4 = (IFilter*)(*(ulong*)(&cComPtr_003CIFilter_003E));
								*(long*)(&cComPtr_003CIFilter_003E) = 0L;
								*(long*)pFilter = (nint)ptr4;
							}
							result5 = num2;
						}
						catch
						{
							//try-fault
							if (b5 == 0)
							{
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIStream_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIStream_003E_002E_007Bdtor_007D), &cComPtr_003CIStream_003E);
							}
							throw;
						}
						if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
						}
					}
					catch
					{
						//try-fault
						if (b4 == 0)
						{
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIUnknown_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIUnknown_003E_002E_007Bdtor_007D), &cComPtr_003CIUnknown_003E);
						}
						throw;
					}
					if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
					}
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIPersistStream_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIPersistStream_003E_002E_007Bdtor_007D), &cComPtr_003CIPersistStream_003E);
					}
					throw;
				}
				if (*(long*)(&cComPtr_003CIPersistStream_003E) != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIPersistStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIPersistStream_003E)));
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIFilter_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIFilter_003E_002E_007Bdtor_007D), &cComPtr_003CIFilter_003E);
				}
				throw;
			}
			if (*(long*)(&cComPtr_003CIFilter_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIFilter_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIFilter_003E)));
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CImpersonater*, void>)(&global::_003CModule_003E.CImpersonater_002E_007Bdtor_007D), &cImpersonater);
			}
			throw;
		}
		try
		{
			global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
			throw;
		}
		global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
		return result5;
	}

	public unsafe static int BindStreamToText(IText pText, IStream** ppStream, char* pwszDocFormat, uint* pcbDocFormatSize, char* pwszExtension, uint* pcbExtensionSize)
	{
		//Discarded unreachable code: IL_057f, IL_0581
		//IL_0009: Expected I8, but got I
		//IL_03ed: Expected I, but got I8
		//IL_03aa: Expected I, but got I8
		//IL_03aa: Expected I, but got I8
		//IL_03bc: Expected I, but got I8
		//IL_0023: Expected I, but got I8
		//IL_0026: Expected I, but got I8
		//IL_051b: Expected I, but got I8
		//IL_0524: Expected I8, but got I
		//IL_0551: Expected I, but got I8
		//IL_0551: Expected I, but got I8
		//IL_057b: Expected I, but got I8
		//IL_057b: Expected I, but got I8
		//IL_009d: Expected I8, but got I
		//IL_0093: Expected I, but got I8
		//IL_04bc: Expected I, but got I8
		//IL_04bc: Expected I, but got I8
		//IL_04d5: Expected I, but got I8
		//IL_04d5: Expected I, but got I8
		//IL_018b: Expected I8, but got I
		//IL_0181: Expected I, but got I8
		//IL_0483: Expected I, but got I8
		//IL_0483: Expected I, but got I8
		//IL_049c: Expected I, but got I8
		//IL_049c: Expected I, but got I8
		//IL_02fb: Expected I, but got I8
		//IL_02fb: Expected I, but got I8
		//IL_044a: Expected I, but got I8
		//IL_044a: Expected I, but got I8
		//IL_0463: Expected I, but got I8
		//IL_0463: Expected I, but got I8
		//IL_0411: Expected I, but got I8
		//IL_0411: Expected I, but got I8
		//IL_042a: Expected I, but got I8
		//IL_042a: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		int num2 = 0;
		if (null == pText)
		{
			return -2147467261;
		}
		if (0L == (nint)ppStream)
		{
			return -2147467261;
		}
		char* ptr = null;
		char* ptr2 = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIUnknown_003E cComPtr_003CIUnknown_003E);
		*(long*)(&cComPtr_003CIUnknown_003E) = 0L;
		byte b = 0;
		int result5;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIStream_003E cComPtr_003CIStream_003E);
			*(long*)(&cComPtr_003CIStream_003E) = 0L;
			byte b2 = 0;
			try
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					int result;
					int result2;
					int result3;
					int result4;
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AString_0020_005E_003E obj);
						global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D(&obj, pText.Extension);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AString_0020_005E_003E obj2);
						ulong num3;
						try
						{
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D(&obj2, pText.ContentType);
							try
							{
								if (!string.IsNullOrEmpty(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj)))
								{
									ptr = (char*)Marshal.StringToHGlobalUni(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj)).ToPointer();
									char* ptr3 = ptr;
									while (System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr3) != 0)
									{
										ptr3 = (char*)((ulong)(nint)ptr3 + 2uL);
									}
									num3 = (ulong)((nint)((byte*)ptr3 - (nuint)ptr) >> 1);
									if (*pcbExtensionSize >= num3)
									{
										goto IL_00ef;
									}
									*pcbExtensionSize = (uint)num3;
									int num4 = -2147024774;
									result = -2147024774;
									goto IL_00cb;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
							goto end_IL_004a;
							IL_00cb:
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
							goto IL_00e2;
							end_IL_004a:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						try
						{
							try
							{
								*pcbExtensionSize = 0u;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						goto IL_0146;
						IL_00ef:
						try
						{
							try
							{
								*pcbExtensionSize = (uint)num3;
								num2 = CopyString(ptr, &pwszExtension);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						goto IL_0146;
						IL_00e2:
						global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
						goto IL_04a6;
						IL_0146:
						ulong num5;
						try
						{
							try
							{
								if (!string.IsNullOrEmpty(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj2)))
								{
									ptr2 = (char*)Marshal.StringToHGlobalUni(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj2)).ToPointer();
									char* ptr4 = ptr2;
									while (System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr4) != 0)
									{
										ptr4 = (char*)((ulong)(nint)ptr4 + 2uL);
									}
									num5 = (ulong)((nint)((byte*)ptr4 - (nuint)ptr2) >> 1);
									if (*pcbDocFormatSize >= num5)
									{
										goto IL_01db;
									}
									*pcbDocFormatSize = (uint)num5;
									int num6 = -2147024774;
									result2 = -2147024774;
									goto IL_01b7;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
							goto end_IL_0146;
							IL_01b7:
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
							goto IL_01ce;
							end_IL_0146:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						try
						{
							try
							{
								*pcbDocFormatSize = 0u;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						goto IL_0230;
						IL_01db:
						try
						{
							try
							{
								*pcbDocFormatSize = (uint)num5;
								num2 = CopyString(ptr2, &pwszDocFormat);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						goto IL_0230;
						IL_0343:
						global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
						goto IL_03f8;
						IL_0230:
						System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E obj3);
						try
						{
							try
							{
								global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bctor_007D(&obj3);
								try
								{
									if (null != pText.Contents)
									{
										global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_003D(&obj3, pText.Contents);
									}
									else
									{
										global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_003D(&obj3, new byte[0]);
									}
									intPtr = Marshal.GetIUnknownForObject(new CManagedStream(new MemoryStream(global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_002EP_002401EAE(&obj3))));
									global::_003CModule_003E.ATL_002ECComPtr_003CIUnknown_003E_002E_003D(&cComPtr_003CIUnknown_003E, (IUnknown*)intPtr.ToPointer());
									if (0 == *(long*)(&cComPtr_003CIUnknown_003E))
									{
										num2 = -2147467261;
										result3 = -2147467261;
										goto IL_02ac;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D), &obj3);
									throw;
								}
								goto end_IL_0230;
								IL_02ac:
								global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D(&obj3);
								goto IL_02c3;
								end_IL_0230:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
							goto end_IL_0230_2;
							IL_02c3:
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
							goto IL_02da;
							end_IL_0230_2:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						try
						{
							try
							{
								try
								{
									num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CIUnknown_003E)))))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)), (_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_IStream), (void**)(&cComPtr_003CIStream_003E));
									if (num2 < 0)
									{
										result4 = num2;
										goto IL_0315;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D), &obj3);
									throw;
								}
								goto end_IL_02e7;
								IL_0315:
								global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D(&obj3);
								goto IL_032c;
								end_IL_02e7:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
							goto end_IL_02e7_2;
							IL_032c:
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
							goto IL_0343;
							end_IL_02e7_2:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						try
						{
							try
							{
								global::_003CModule_003E.gcroot_003Ccli_003A_003Aarray_003Cunsigned_0020char_0020_003E_005E_003E_002E_007Bdtor_007D(&obj3);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
						goto end_IL_003c;
						IL_02da:
						global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
						goto IL_0434;
						IL_01ce:
						global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
						goto IL_046d;
						end_IL_003c:;
					}
					catch (Exception ex)
					{
						Log(ex, &num2);
					}
					catch when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						uint exceptionCode = (uint)Marshal.GetExceptionCode();
						return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
					}).Invoke())
					{
						uint num7 = 0u;
						global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
						try
						{
							try
							{
								num2 = -2147467259;
								goto end_IL_03bd;
							}
							catch when (((Func<bool>)delegate
							{
								// Could not convert BlockContainer to single expression
								num7 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
								return (byte)num7 != 0;
							}).Invoke())
							{
							}
							if (num7 != 0)
							{
								throw;
							}
							end_IL_03bd:;
						}
						finally
						{
							global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num7);
						}
					}
					goto end_IL_003c_2;
					IL_03f8:
					b2 = 1;
					if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
					}
					b = 1;
					if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
					}
					return result4;
					IL_0434:
					if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
					}
					b = 1;
					if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
					}
					return result3;
					IL_046d:
					if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
					}
					b = 1;
					if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
					}
					return result2;
					IL_04a6:
					if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
					}
					b = 1;
					if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
					}
					return result;
					end_IL_003c_2:;
				}
				finally
				{
					if (0L != (nint)ptr)
					{
						global::_003CModule_003E.CoTaskMemFree(ptr);
					}
					if (0L != (nint)ptr2)
					{
						global::_003CModule_003E.CoTaskMemFree(ptr2);
					}
					if (intPtr != IntPtr.Zero)
					{
						Marshal.Release(intPtr);
					}
				}
				if (num2 >= 0)
				{
					IStream* ptr5 = (IStream*)(*(ulong*)(&cComPtr_003CIStream_003E));
					*(long*)(&cComPtr_003CIStream_003E) = 0L;
					*(long*)ppStream = (nint)ptr5;
				}
				result5 = num2;
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIStream_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIStream_003E_002E_007Bdtor_007D), &cComPtr_003CIStream_003E);
				}
				throw;
			}
			if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIUnknown_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIUnknown_003E_002E_007Bdtor_007D), &cComPtr_003CIUnknown_003E);
			}
			throw;
		}
		if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
		}
		return result5;
	}

	public unsafe static int BindToStreamableField(IStreamableField pField, IStream** ppStream, void* hImpersonationToken, char* pwszDocFormat, uint* pcbDocFormatSize, char* pwszExtension, uint* pcbExtensionSize)
	{
		//Discarded unreachable code: IL_05f3, IL_05f5, IL_05f7
		//IL_0009: Expected I8, but got I
		//IL_03ad: Expected I, but got I8
		//IL_036a: Expected I, but got I8
		//IL_036a: Expected I, but got I8
		//IL_037c: Expected I, but got I8
		//IL_055d: Expected I, but got I8
		//IL_0566: Expected I8, but got I
		//IL_004d: Expected I, but got I8
		//IL_0050: Expected I, but got I8
		//IL_0593: Expected I, but got I8
		//IL_0593: Expected I, but got I8
		//IL_05bd: Expected I, but got I8
		//IL_05bd: Expected I, but got I8
		//IL_00d2: Expected I8, but got I
		//IL_00c7: Expected I, but got I8
		//IL_04dc: Expected I, but got I8
		//IL_04dc: Expected I, but got I8
		//IL_04f5: Expected I, but got I8
		//IL_04f5: Expected I, but got I8
		//IL_01c1: Expected I8, but got I
		//IL_01b7: Expected I, but got I8
		//IL_0483: Expected I, but got I8
		//IL_0483: Expected I, but got I8
		//IL_049c: Expected I, but got I8
		//IL_049c: Expected I, but got I8
		//IL_02e9: Expected I, but got I8
		//IL_02e9: Expected I, but got I8
		//IL_042a: Expected I, but got I8
		//IL_042a: Expected I, but got I8
		//IL_0443: Expected I, but got I8
		//IL_0443: Expected I, but got I8
		//IL_03d1: Expected I, but got I8
		//IL_03d1: Expected I, but got I8
		//IL_03ea: Expected I, but got I8
		//IL_03ea: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		int num2 = 0;
		if (null == pField)
		{
			return -2147467261;
		}
		if (0L == (nint)ppStream)
		{
			return -2147467261;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CImpersonater cImpersonater);
		global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bctor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
		try
		{
			System.Runtime.CompilerServices.Unsafe.As<CImpersonater, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref cImpersonater, 8)) = 0L;
			global::_003CModule_003E.CImpersonater_002EImpersonate(&cImpersonater, hImpersonationToken);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
			throw;
		}
		byte b = 0;
		int result5;
		try
		{
			char* ptr = null;
			char* ptr2 = null;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIUnknown_003E cComPtr_003CIUnknown_003E);
			*(long*)(&cComPtr_003CIUnknown_003E) = 0L;
			byte b2 = 0;
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIStream_003E cComPtr_003CIStream_003E);
				*(long*)(&cComPtr_003CIStream_003E) = 0L;
				byte b3 = 0;
				try
				{
					IntPtr intPtr = IntPtr.Zero;
					IntPtr intPtr2 = new IntPtr(hImpersonationToken);
					try
					{
						int result;
						int result2;
						int result3;
						int result4;
						try
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AString_0020_005E_003E obj);
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D(&obj, pField.Extension);
							System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AString_0020_005E_003E obj2);
							ulong num3;
							try
							{
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D(&obj2, pField.ContentType);
								try
								{
									if (!string.IsNullOrEmpty(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj)))
									{
										ptr = (char*)Marshal.StringToHGlobalUni(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj)).ToPointer();
										char* ptr3 = ptr;
										while (System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr3) != 0)
										{
											ptr3 = (char*)((ulong)(nint)ptr3 + 2uL);
										}
										num3 = (ulong)((nint)((byte*)ptr3 - (nuint)ptr) >> 1);
										if (*pcbExtensionSize >= num3)
										{
											goto IL_0124;
										}
										*pcbExtensionSize = (uint)num3;
										int num4 = -2147024774;
										result = -2147024774;
										goto IL_0100;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
									throw;
								}
								goto end_IL_007c;
								IL_0100:
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
								goto IL_0117;
								end_IL_007c:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
								throw;
							}
							try
							{
								try
								{
									*pcbExtensionSize = 0u;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
									throw;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
								throw;
							}
							goto IL_017c;
							IL_0124:
							try
							{
								try
								{
									*pcbExtensionSize = (uint)num3;
									num2 = CopyString(ptr, &pwszExtension);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
									throw;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
								throw;
							}
							goto IL_017c;
							IL_0117:
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
							goto IL_04c6;
							IL_017c:
							ulong num5;
							try
							{
								try
								{
									if (!string.IsNullOrEmpty(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj2)))
									{
										ptr2 = (char*)Marshal.StringToHGlobalUni(global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(&obj2)).ToPointer();
										char* ptr4 = ptr2;
										while (System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr4) != 0)
										{
											ptr4 = (char*)((ulong)(nint)ptr4 + 2uL);
										}
										num5 = (ulong)((nint)((byte*)ptr4 - (nuint)ptr2) >> 1);
										if (*pcbDocFormatSize >= num5)
										{
											goto IL_0213;
										}
										*pcbDocFormatSize = (uint)num5;
										int num6 = -2147024774;
										result2 = -2147024774;
										goto IL_01ef;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
									throw;
								}
								goto end_IL_017c;
								IL_01ef:
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
								goto IL_0206;
								end_IL_017c:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
								throw;
							}
							try
							{
								try
								{
									*pcbDocFormatSize = 0u;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
									throw;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
								throw;
							}
							goto IL_026a;
							IL_0213:
							try
							{
								try
								{
									*pcbDocFormatSize = (uint)num5;
									num2 = CopyString(ptr2, &pwszDocFormat);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
									throw;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
								throw;
							}
							goto IL_026a;
							IL_031a:
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
							goto IL_03b8;
							IL_026a:
							try
							{
								try
								{
									intPtr = Marshal.GetIUnknownForObject(new CManagedStream(pField.Open()));
									global::_003CModule_003E.ATL_002ECComPtr_003CIUnknown_003E_002E_003D(&cComPtr_003CIUnknown_003E, (IUnknown*)intPtr.ToPointer());
									if (0 == *(long*)(&cComPtr_003CIUnknown_003E))
									{
										num2 = -2147467261;
										result3 = -2147467261;
										goto IL_02b1;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
									throw;
								}
								goto end_IL_026a;
								IL_02b1:
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
								goto IL_02c8;
								end_IL_026a:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
								throw;
							}
							try
							{
								try
								{
									num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _GUID*, void**, int>)(*(ulong*)(*(ulong*)(*(ulong*)(&cComPtr_003CIUnknown_003E)))))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)), (_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E.IID_IStream), (void**)(&cComPtr_003CIStream_003E));
									if (num2 < 0)
									{
										result4 = num2;
										goto IL_0303;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj2);
									throw;
								}
								goto end_IL_02d5;
								IL_0303:
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
								goto IL_031a;
								end_IL_02d5:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
								throw;
							}
							try
							{
								global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj2);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AString_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D), &obj);
								throw;
							}
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
							goto end_IL_006e;
							IL_02c8:
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
							goto IL_0414;
							IL_0206:
							global::_003CModule_003E.gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(&obj);
							goto IL_046d;
							end_IL_006e:;
						}
						catch (Exception ex)
						{
							Log(ex, &num2);
						}
						catch when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							uint exceptionCode = (uint)Marshal.GetExceptionCode();
							return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
						}).Invoke())
						{
							uint num7 = 0u;
							global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
							try
							{
								try
								{
									num2 = -2147467259;
									goto end_IL_037d;
								}
								catch when (((Func<bool>)delegate
								{
									// Could not convert BlockContainer to single expression
									num7 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
									return (byte)num7 != 0;
								}).Invoke())
								{
								}
								if (num7 != 0)
								{
									throw;
								}
								end_IL_037d:;
							}
							finally
							{
								global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num7);
							}
						}
						goto end_IL_006e_2;
						IL_03b8:
						b3 = 1;
						if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
						}
						b2 = 1;
						if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
						}
						b = 1;
						try
						{
							global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
							throw;
						}
						global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
						return result4;
						IL_04c6:
						if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
						}
						b2 = 1;
						if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
						}
						b = 1;
						try
						{
							global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
							throw;
						}
						global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
						return result;
						IL_0414:
						if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
						}
						b2 = 1;
						if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
						}
						b = 1;
						try
						{
							global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
							throw;
						}
						global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
						return result3;
						IL_046d:
						if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
						}
						b2 = 1;
						if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
						{
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
						}
						b = 1;
						try
						{
							global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
							throw;
						}
						global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
						return result2;
						end_IL_006e_2:;
					}
					finally
					{
						if (0L != (nint)ptr)
						{
							global::_003CModule_003E.CoTaskMemFree(ptr);
						}
						if (0L != (nint)ptr2)
						{
							global::_003CModule_003E.CoTaskMemFree(ptr2);
						}
						if (intPtr != IntPtr.Zero)
						{
							Marshal.Release(intPtr);
						}
					}
					if (num2 >= 0)
					{
						IStream* ptr5 = (IStream*)(*(ulong*)(&cComPtr_003CIStream_003E));
						*(long*)(&cComPtr_003CIStream_003E) = 0L;
						*(long*)ppStream = (nint)ptr5;
					}
					result5 = num2;
				}
				catch
				{
					//try-fault
					if (b3 == 0)
					{
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIStream_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIStream_003E_002E_007Bdtor_007D), &cComPtr_003CIStream_003E);
					}
					throw;
				}
				if (*(long*)(&cComPtr_003CIStream_003E) != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIStream_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIStream_003E)));
				}
			}
			catch
			{
				//try-fault
				if (b2 == 0)
				{
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIUnknown_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIUnknown_003E_002E_007Bdtor_007D), &cComPtr_003CIUnknown_003E);
				}
				throw;
			}
			if (*(long*)(&cComPtr_003CIUnknown_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIUnknown_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIUnknown_003E)));
			}
		}
		catch
		{
			//try-fault
			if (b == 0)
			{
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CImpersonater*, void>)(&global::_003CModule_003E.CImpersonater_002E_007Bdtor_007D), &cImpersonater);
			}
			throw;
		}
		try
		{
			global::_003CModule_003E.CImpersonater_002EUndo(&cImpersonater);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D), &cImpersonater);
			throw;
		}
		global::_003CModule_003E.gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ASecurity_003A_003APrincipal_003A_003AWindowsImpersonationContext_0020_005E_003E*)(&cImpersonater));
		return result5;
	}

	public unsafe static int ExtractFromListAt_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIStreamableField_003E(int index, IList<IStreamableField> list, gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIStreamableField_0020_005E_003E* valueHandle)
	{
		int result = 0;
		if (null == list)
		{
			return -2147467261;
		}
		try
		{
			IStreamableField val = list[index];
			if (null == val)
			{
				result = -2147467261;
				return -2147467261;
			}
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIStreamableField_0020_005E_003E_002E_003D(valueHandle, val);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIStreamableField_0020_005E_003E_002E_003D(valueHandle, null);
		}
		return result;
	}

	public unsafe static int AdvanceEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_003E(IEnumerator<IItemInfo> enumerator, bool* hasValue)
	{
		int result = 0;
		if (null == enumerator)
		{
			return -2147467261;
		}
		*hasValue = false;
		try
		{
			*hasValue = enumerator.MoveNext();
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int ExtractCurrent_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_003E(IEnumerator<IItemInfo> enumerator, auto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E* valueHandle)
	{
		int result = 0;
		if (null == enumerator)
		{
			return -2147467261;
		}
		try
		{
			if (null != enumerator.Current)
			{
				IItemInfo val = global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_002E_002EPE_0024AAUIItemInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E*)valueHandle);
				IItemInfo val2 = global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_002E_002EPE_0024AAUIItemInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E*)valueHandle);
				global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_002E_003D((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E*)valueHandle, null);
				IItemInfo val3 = val;
				if (val is IDisposable disposable)
				{
					disposable.Dispose();
				}
				IItemInfo current = enumerator.Current;
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_002Ereset(valueHandle, current);
			}
			else
			{
				result = -2147467261;
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int ExtractFromListAt_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_003E(int index, IList<IField> list, gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E* valueHandle)
	{
		int result = 0;
		if (null == list)
		{
			return -2147467261;
		}
		try
		{
			IField val = list[index];
			if (null == val)
			{
				result = -2147467261;
				return -2147467261;
			}
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_002E_003D(valueHandle, val);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIField_0020_005E_003E_002E_003D(valueHandle, null);
		}
		return result;
	}

	public unsafe static void DeleteEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_003E(auto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E* enumeratorHandle)
	{
		if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E_002E_002EPE_0024AAU_003F_0024IEnumerator_0040PE_0024AAUIItemInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040_0040Generic_0040Collections_0040System_0040_0040((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E*)enumeratorHandle))
		{
			IEnumerator<IItemInfo> enumerator = global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E_002E_002EPE_0024AAU_003F_0024IEnumerator_0040PE_0024AAUIItemInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040_0040Generic_0040Collections_0040System_0040_0040((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E*)enumeratorHandle);
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E_002E_002EPE_0024AAU_003F_0024IEnumerator_0040PE_0024AAUIItemInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040_0040Generic_0040Collections_0040System_0040_0040((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E*)enumeratorHandle);
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemInfo_0020_005E_003E_0020_005E_003E*)enumeratorHandle, null);
			enumerator?.Dispose();
		}
	}

	public unsafe static void DeleteEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_003E(auto_gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E* enumeratorHandle)
	{
		if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E_002E_002EPE_0024AAU_003F_0024IEnumerator_0040PE_0024AAUIItemChangeInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040_0040Generic_0040Collections_0040System_0040_0040((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E*)enumeratorHandle))
		{
			IEnumerator<IItemChangeInfo> enumerator = global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E_002E_002EPE_0024AAU_003F_0024IEnumerator_0040PE_0024AAUIItemChangeInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040_0040Generic_0040Collections_0040System_0040_0040((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E*)enumeratorHandle);
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E_002E_002EPE_0024AAU_003F_0024IEnumerator_0040PE_0024AAUIItemChangeInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040_0040Generic_0040Collections_0040System_0040_0040((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E*)enumeratorHandle);
			global::_003CModule_003E.gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_0020_005E_003E*)enumeratorHandle, null);
			enumerator?.Dispose();
		}
	}

	public unsafe static int AdvanceEnumerator_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_003E(IEnumerator<IItemChangeInfo> enumerator, bool* hasValue)
	{
		int result = 0;
		if (null == enumerator)
		{
			return -2147467261;
		}
		*hasValue = false;
		try
		{
			*hasValue = enumerator.MoveNext();
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int ExtractCurrent_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_003E(IEnumerator<IItemChangeInfo> enumerator, auto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E* valueHandle)
	{
		int result = 0;
		if (null == enumerator)
		{
			return -2147467261;
		}
		try
		{
			if (null != enumerator.Current)
			{
				IItemChangeInfo val = global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_002E_002EPE_0024AAUIItemChangeInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E*)valueHandle);
				IItemChangeInfo val2 = global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_002E_002EPE_0024AAUIItemChangeInfo_0040Connector_0040Search_0040Server_0040Office_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E*)valueHandle);
				global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_002E_003D((gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E*)valueHandle, null);
				IItemChangeInfo val3 = val;
				if (val is IDisposable disposable)
				{
					disposable.Dispose();
				}
				IItemChangeInfo current = enumerator.Current;
				global::_003CModule_003E.msclr_002Eauto_gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIItemChangeInfo_0020_005E_003E_002Ereset(valueHandle, current);
			}
			else
			{
				result = -2147467261;
			}
		}
		catch (Exception ex)
		{
			Log(ex, &result);
		}
		return result;
	}

	public unsafe static int ExtractFromListAt_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIText_003E(int index, IList<IText> list, gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIText_0020_005E_003E* valueHandle)
	{
		int result = 0;
		if (null == list)
		{
			return -2147467261;
		}
		try
		{
			IText val = list[index];
			if (null == val)
			{
				result = -2147467261;
				return -2147467261;
			}
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIText_0020_005E_003E_002E_003D(valueHandle, val);
		}
		catch (Exception ex)
		{
			Log(ex, &result);
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AConnector_003A_003AIText_0020_005E_003E_002E_003D(valueHandle, null);
		}
		return result;
	}
}
