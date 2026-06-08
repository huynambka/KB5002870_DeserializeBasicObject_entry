using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ImageListItemCollection : CollectionBase
{
	public ImageListItem this[int index]
	{
		get
		{
			return (ImageListItem)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public ImageListItem this[string index]
	{
		get
		{
			return FindByValue(index);
		}
		set
		{
			ImageListItem value2 = FindByValue(index);
			base.List[base.List.IndexOf(value2)] = value;
		}
	}

	public void Add(ImageListItem item)
	{
		base.List.Add(item);
	}

	public void Add(string text, string value, string imageUrl)
	{
		base.List.Add(new ImageListItem(text, value, imageUrl));
	}

	public void Insert(int index, ImageListItem item)
	{
		base.List.Insert(index, item);
	}

	public void Insert(int index, string text, string value, string imageUrl)
	{
		base.List.Insert(index, new ImageListItem(text, value, imageUrl));
	}

	public void Remove(ImageListItem item)
	{
		base.List.Remove(item);
	}

	public void Remove(string value)
	{
		base.List.Remove(FindByValue(value));
	}

	public ImageListItem FindByText(string text)
	{
		foreach (ImageListItem item in base.List)
		{
			if (item.Text == text)
			{
				return item;
			}
		}
		return null;
	}

	public ImageListItem FindByValue(string value)
	{
		foreach (ImageListItem item in base.List)
		{
			if (item.Value == value)
			{
				return item;
			}
		}
		return null;
	}

	public ImageListItem FindByImageUrl(string imageUrl)
	{
		foreach (ImageListItem item in base.List)
		{
			if (item.ImageUrl == imageUrl)
			{
				return item;
			}
		}
		return null;
	}

	public int IndexOf(ImageListItem item)
	{
		return base.List.IndexOf(item);
	}

	public void SortByParent()
	{
		ImageListItemCollection imageListItemCollection = new ImageListItemCollection();
		foreach (ImageListItem item in base.List)
		{
			if (item.ParentValue != null)
			{
				ImageListItem imageListItem2 = this[item.ParentValue];
				if (imageListItem2 != null)
				{
					if (imageListItem2._Children == null)
					{
						imageListItem2._Children = new ImageListItemCollection();
					}
					imageListItem2._Children.Add(item);
				}
				else
				{
					imageListItemCollection.Add(item);
				}
			}
			else
			{
				imageListItemCollection.Add(item);
			}
		}
		base.List.Clear();
		foreach (ImageListItem item2 in imageListItemCollection)
		{
			base.List.Add(item2);
			if (item2._Children != null)
			{
				item2._Children.CopyItemsIncludingChildrenTo(base.List);
			}
		}
		foreach (ImageListItem item3 in base.List)
		{
			item3._Children = null;
		}
	}

	public void CopyItemsIncludingChildrenTo(IList list)
	{
		Verify.ArgumentNotNull(list, "list", 0u, ULSCat.msoulscat_mosschart);
		foreach (ImageListItem item in base.List)
		{
			list.Add(item);
			if (item._Children != null)
			{
				item._Children.CopyItemsIncludingChildrenTo(list);
			}
		}
	}

	public int CountParents(ImageListItem item)
	{
		Verify.ArgumentNotNull(item, "item", 0u, ULSCat.msoulscat_mosschart);
		if (item.ParentValue == null)
		{
			return 0;
		}
		ImageListItem imageListItem = this[item.ParentValue];
		if (imageListItem == null)
		{
			return 0;
		}
		return checked(1 + CountParents(imageListItem));
	}

	public static string SaveToBase64String(ImageListItemCollection collection)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using MemoryStream memoryStream = new MemoryStream();
		binaryFormatter.Serialize(memoryStream, collection);
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public static ImageListItemCollection LoadFromBase64String(string base64string)
	{
		byte[] buffer = Convert.FromBase64String(base64string);
		using MemoryStream serializationStream = new MemoryStream(buffer);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<ImageListItemCollection>("ImageListItemCollection Deserialization");
		return (ImageListItemCollection)binaryFormatter.Deserialize(serializationStream);
	}

	public static string SaveToCsvString(ImageListItemCollection collection)
	{
		Verify.ArgumentNotNull(collection, "collection", 0u, ULSCat.msoulscat_mosschart);
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		foreach (ImageListItem item in collection)
		{
			if (item.ParentValue != null)
			{
				stringWriter.WriteLine("{0}|{1}|{2}|{3}|{4}", item.Selected ? 1 : 0, item.Value, item.ImageUrl, item.Text, item.ParentValue);
			}
			else
			{
				stringWriter.WriteLine("{0}|{1}|{2}|{3}", item.Selected ? 1 : 0, item.Value, item.ImageUrl, item.Text);
			}
		}
		return stringWriter.ToString();
	}

	public static ImageListItemCollection LoadFromCsvString(string csv)
	{
		ImageListItemCollection imageListItemCollection = new ImageListItemCollection();
		using StringReader stringReader = new StringReader(csv);
		for (string text = stringReader.ReadLine(); text != null; text = stringReader.ReadLine())
		{
			ImageListItem imageListItem = null;
			string[] array = text.Split('|');
			imageListItem = ((array.Length != 5) ? new ImageListItem(array[3], array[1], array[2]) : new ImageListItem(array[3], array[1], array[2], array[4]));
			imageListItem.Selected = array[0] == "1";
			imageListItemCollection.Add(imageListItem);
		}
		return imageListItemCollection;
	}
}
