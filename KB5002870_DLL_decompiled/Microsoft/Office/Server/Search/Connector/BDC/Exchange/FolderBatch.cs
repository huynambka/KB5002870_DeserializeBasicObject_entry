using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

public class FolderBatch
{
	private Folder[] folders;

	private bool includesLastItemInRange;

	private int offset;

	public Folder[] Folders
	{
		get
		{
			return folders;
		}
		set
		{
			folders = value;
		}
	}

	public bool IncludesLastItemInRange
	{
		get
		{
			return includesLastItemInRange;
		}
		set
		{
			includesLastItemInRange = value;
		}
	}

	public int Offset
	{
		get
		{
			return offset;
		}
		set
		{
			offset = value;
		}
	}

	public FolderBatch()
	{
		includesLastItemInRange = true;
	}

	private FolderBatch(FindFolderResponseMessageType ffResponseMessage)
		: this()
	{
		Util.EnsureNotNull("ffResponseMessage", ffResponseMessage);
		List<Folder> list = new List<Folder>();
		if (ffResponseMessage.RootFolder != null && ffResponseMessage.RootFolder.Folders != null)
		{
			BaseFolderType[] array = ffResponseMessage.RootFolder.Folders;
			foreach (BaseFolderType folder in array)
			{
				list.Add(new Folder(folder));
			}
			if (ffResponseMessage.RootFolder.IncludesLastItemInRangeSpecified)
			{
				includesLastItemInRange = ffResponseMessage.RootFolder.IncludesLastItemInRange;
			}
			if (ffResponseMessage.RootFolder.IndexedPagingOffsetSpecified)
			{
				offset = ffResponseMessage.RootFolder.IndexedPagingOffset;
			}
		}
		folders = list.ToArray();
	}

	internal FolderBatch(BaseFolderType folderType, ExchangeServiceBinding exchangeServiceBinding)
	{
		Util.EnsureNotNull("folderType", folderType);
		Util.EnsureNotNull("exchangeServiceBinding", exchangeServiceBinding);
		folders = new Folder[1]
		{
			new Folder(folderType)
		};
		SetOwaIds(exchangeServiceBinding);
	}

	internal FolderBatch(FindFolderResponseMessageType ffResponseMessage, ExchangeServiceBinding exchangeServiceBinding)
		: this(ffResponseMessage)
	{
		Util.EnsureNotNull("exchangeServiceBinding", exchangeServiceBinding);
		SetOwaIds(exchangeServiceBinding);
	}

	private void SetOwaIds(ExchangeServiceBinding exchangeServiceBinding)
	{
		if (folders.Length <= 0)
		{
			return;
		}
		ConvertIdType convertIdType = new ConvertIdType();
		convertIdType.DestinationFormat = IdFormatType.OwaId;
		convertIdType.SourceIds = new AlternateIdBaseType[folders.Length];
		for (int i = 0; i < folders.Length; i++)
		{
			AlternatePublicFolderIdType alternatePublicFolderIdType = new AlternatePublicFolderIdType();
			alternatePublicFolderIdType.FolderId = folders[i].Id;
			alternatePublicFolderIdType.Format = IdFormatType.EwsId;
			convertIdType.SourceIds[i] = alternatePublicFolderIdType;
		}
		ConvertIdResponseType convertIdResponseType = exchangeServiceBinding.ConvertId(convertIdType);
		ResponseMessageType[] items = convertIdResponseType.ResponseMessages.Items;
		for (int j = 0; j < items.Length; j++)
		{
			if (items[j].ResponseClass == ResponseClassType.Success)
			{
				ConvertIdResponseMessageType convertIdResponseMessageType = (ConvertIdResponseMessageType)items[j];
				AlternatePublicFolderIdType alternatePublicFolderIdType2 = (AlternatePublicFolderIdType)convertIdResponseMessageType.AlternateId;
				folders[j].SetOwaUriFromOwaId(alternatePublicFolderIdType2.FolderId);
			}
		}
	}
}
