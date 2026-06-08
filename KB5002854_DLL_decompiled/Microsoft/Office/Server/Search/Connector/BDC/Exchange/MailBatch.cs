using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

public class MailBatch
{
	private ExchangeMail[] mails;

	private bool includesLastItemInRange;

	private int offset;

	public ExchangeMail[] Mails
	{
		get
		{
			return mails;
		}
		set
		{
			mails = value;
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

	public MailBatch()
	{
		includesLastItemInRange = true;
	}

	internal MailBatch(string folderId, FindItemResponseMessageType fiResponseMessage)
		: this()
	{
		List<ExchangeMail> list = new List<ExchangeMail>();
		if (fiResponseMessage.RootFolder != null && fiResponseMessage.RootFolder.Item != null)
		{
			ArrayOfRealItemsType arrayOfRealItemsType = (ArrayOfRealItemsType)fiResponseMessage.RootFolder.Item;
			if (arrayOfRealItemsType.Items != null)
			{
				ItemType[] items = arrayOfRealItemsType.Items;
				foreach (ItemType item in items)
				{
					list.Add(new ExchangeMail(item, folderId));
				}
			}
			if (fiResponseMessage.RootFolder.IncludesLastItemInRangeSpecified)
			{
				includesLastItemInRange = fiResponseMessage.RootFolder.IncludesLastItemInRange;
			}
			if (fiResponseMessage.RootFolder.IndexedPagingOffsetSpecified)
			{
				offset = fiResponseMessage.RootFolder.IndexedPagingOffset;
			}
		}
		mails = list.ToArray();
	}

	internal MailBatch(string folderId, ItemType itemType, ExchangeServiceBinding exchangeServiceBinding)
		: this()
	{
		Util.EnsureNotNull("itemType", itemType);
		Util.EnsureNotNull("exchangeServiceBinding", exchangeServiceBinding);
		mails = new ExchangeMail[1]
		{
			new ExchangeMail(itemType, folderId)
		};
		SetOwaIds(exchangeServiceBinding);
	}

	internal MailBatch(string folderId, FindItemResponseMessageType fiResponseMessage, ExchangeServiceBinding exchangeServiceBinding)
		: this(folderId, fiResponseMessage)
	{
		Util.EnsureNotNull("exchangeServiceBinding", exchangeServiceBinding);
		SetOwaIds(exchangeServiceBinding);
		DownloadContent(exchangeServiceBinding);
	}

	private void DownloadContent(ExchangeServiceBinding binding)
	{
		if (mails.Length <= 0)
		{
			return;
		}
		List<BaseItemIdType> list = new List<BaseItemIdType>();
		Dictionary<string, ExchangeMail> dictionary = new Dictionary<string, ExchangeMail>();
		ExchangeMail[] array = mails;
		foreach (ExchangeMail exchangeMail in array)
		{
			ItemIdType itemIdType = new ItemIdType();
			itemIdType.Id = exchangeMail.MailId;
			list.Add(itemIdType);
			dictionary[exchangeMail.MailId] = exchangeMail;
		}
		GetItemType getItemType = new GetItemType();
		getItemType.ItemIds = list.ToArray();
		getItemType.ItemShape = new ItemResponseShapeType();
		getItemType.ItemShape.BodyType = BodyTypeResponseType.Best;
		getItemType.ItemShape.BodyTypeSpecified = true;
		getItemType.ItemShape.BaseShape = DefaultShapeNamesType.AllProperties;
		GetItemResponseType item = binding.GetItem(getItemType);
		ResponseMessageType[] items = item.ResponseMessages.Items;
		foreach (ResponseMessageType responseMessageType in items)
		{
			if (responseMessageType.ResponseClass == ResponseClassType.Success)
			{
				ItemInfoResponseMessageType itemInfoResponseMessageType = (ItemInfoResponseMessageType)responseMessageType;
				ItemType[] items2 = itemInfoResponseMessageType.Items.Items;
				foreach (ItemType itemType in items2)
				{
					dictionary[itemType.ItemId.Id].InitializeContent(itemType);
				}
				continue;
			}
			throw new InvalidOperationException(responseMessageType.MessageText);
		}
	}

	private void SetOwaIds(ExchangeServiceBinding exchangeServiceBinding)
	{
		if (mails.Length <= 0)
		{
			return;
		}
		ConvertIdType convertIdType = new ConvertIdType();
		convertIdType.DestinationFormat = IdFormatType.OwaId;
		convertIdType.SourceIds = new AlternateIdBaseType[mails.Length];
		for (int i = 0; i < mails.Length; i++)
		{
			AlternatePublicFolderItemIdType alternatePublicFolderItemIdType = new AlternatePublicFolderItemIdType();
			alternatePublicFolderItemIdType.Format = IdFormatType.EwsId;
			alternatePublicFolderItemIdType.FolderId = mails[i].MailId;
			alternatePublicFolderItemIdType.ItemId = mails[i].MailId;
			convertIdType.SourceIds[i] = alternatePublicFolderItemIdType;
		}
		ConvertIdResponseType convertIdResponseType = exchangeServiceBinding.ConvertId(convertIdType);
		ResponseMessageType[] items = convertIdResponseType.ResponseMessages.Items;
		for (int j = 0; j < items.Length; j++)
		{
			if (items[j].ResponseClass == ResponseClassType.Success)
			{
				ConvertIdResponseMessageType convertIdResponseMessageType = (ConvertIdResponseMessageType)items[j];
				AlternatePublicFolderItemIdType alternatePublicFolderItemIdType2 = (AlternatePublicFolderItemIdType)convertIdResponseMessageType.AlternateId;
				mails[j].SetOwaUriFromOwaId(alternatePublicFolderItemIdType2.ItemId);
			}
		}
	}
}
