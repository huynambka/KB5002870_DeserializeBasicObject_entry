using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

[DataContract(Name = "SiteImageRenditions")]
public sealed class ImageRenditionCollection : ICollection<ImageRendition>, IEnumerable<ImageRendition>, IEnumerable
{
	private const int NotExistingFileId = -1;

	private const string RenditionsXmlFileName = "PublishingImageRenditions.xml";

	private static readonly string RenditionsLocation = CommonUtilities.ConcatUrls("_catalogs/masterpage", "PublishingImageRenditions.xml");

	private Guid siteId;

	private Guid webId;

	private Guid listId;

	private int itemId;

	[DataMember(Name = "NextId")]
	private int nextId;

	[DataMember(Name = "Renditions")]
	private List<ImageRendition> renditions;

	public ImageRendition this[int index] => renditions[index];

	public int Count => renditions.Count;

	public bool IsReadOnly => false;

	private ImageRenditionCollection()
	{
		renditions = new List<ImageRendition>();
	}

	public void Add(ImageRendition rendition)
	{
		if (rendition == null)
		{
			throw new ArgumentNullException("rendition");
		}
		rendition.ValidateOrThrow();
		rendition.Id = checked(nextId++);
		renditions.Add(rendition);
	}

	public void Clear()
	{
		renditions.Clear();
	}

	public bool Contains(ImageRendition rendition)
	{
		return renditions.Contains(rendition);
	}

	public void CopyTo(ImageRendition[] array, int arrayIndex)
	{
		renditions.CopyTo(array, arrayIndex);
	}

	public bool Remove(ImageRendition rendition)
	{
		return renditions.Remove(rendition);
	}

	internal ImageRendition GetRenditionById(int id)
	{
		return renditions.FirstOrDefault((ImageRendition r) => r.Id == id);
	}

	internal ImageRendition GetRenditionByNameAndDimensions(string name, int width, int height)
	{
		return renditions.FirstOrDefault((ImageRendition r) => r.Name.Equals(name, StringComparison.Ordinal) && r.Width == width && r.Height == height);
	}

	internal static void SetRenditionsCsom(List<ImageRendition> renditions)
	{
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			throw new NotSupportedException();
		}
		Guid iD = SPContext.Current.Site.ID;
		ImageRenditionCollection imageRenditionCollection = GetRenditions(iD);
		Dictionary<int, ImageRendition> dictionary = imageRenditionCollection.renditions.ToDictionary((ImageRendition r) => r.Id);
		imageRenditionCollection.renditions.Clear();
		foreach (ImageRendition rendition in renditions)
		{
			bool flag = false;
			if (rendition.Id <= 0 || !dictionary.TryGetValue(rendition.Id, out var value))
			{
				value = new ImageRendition();
				flag = true;
			}
			value.Width = rendition.Width;
			value.Height = rendition.Height;
			value.Name = rendition.Name;
			if (flag)
			{
				imageRenditionCollection.Add(value);
			}
			else
			{
				imageRenditionCollection.renditions.Add(value);
			}
		}
		imageRenditionCollection.Update();
	}

	public void Update()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		foreach (ImageRendition rendition in renditions)
		{
			rendition.ValidateOrThrow();
			rendition.IncrementVersionIfChanged();
		}
		bool flag = false;
		SPContext current2 = SPContext.Current;
		SPSite val;
		if (current2 != null && current2.Site != null && current2.Site.ID == siteId)
		{
			val = current2.Site;
			flag = true;
		}
		else
		{
			val = new SPSite(siteId);
		}
		try
		{
			SetRenditions(val, this);
		}
		finally
		{
			if (!flag)
			{
				val.Dispose();
			}
		}
	}

	internal bool ShouldInvalidate(SPChangeItem change)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected I4, but got Unknown
		Guid beforeListId = change.ListId;
		int num = change.Id;
		if ((int)((SPChange)change).ChangeType == 5)
		{
			beforeListId = change.BeforeListId;
			num = change.BeforeId;
		}
		if (change.WebId == webId && beforeListId == listId)
		{
			SPChangeType changeType = ((SPChange)change).ChangeType;
			switch (changeType - 1)
			{
			case 0:
				return itemId == -1;
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 14:
				if (itemId != num)
				{
					return itemId == -1;
				}
				return true;
			}
		}
		return false;
	}

	internal static ImageRenditionCollection GetRenditions(Guid siteId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		ImageRenditionCollection result = null;
		ULS.SendTraceTag(1341128u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetRenditions: Reading image renditions for site {0}", siteId);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)checked(delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteId);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				try
				{
					try
					{
						SPFile file = rootWeb.GetFile(CommonUtilities.ConcatUrls(val.ServerRelativeUrl, RenditionsLocation));
						if (file != null && file.Exists)
						{
							using Stream stream = file.OpenBinaryStream();
							DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(ImageRenditionCollection));
							result = dataContractSerializer.ReadObject(stream) as ImageRenditionCollection;
							result.siteId = siteId;
							result.webId = rootWeb.ID;
							result.listId = file.Item.ParentList.ID;
							result.itemId = ((SPItem)file.Item).ID;
							for (int i = 0; i < result.Count; i++)
							{
								ImageRendition imageRendition = result[i];
								if (!imageRendition.IsValid)
								{
									result.Remove(imageRendition);
									i--;
								}
								else
								{
									imageRendition.SaveCurrentValuesAsStored();
								}
							}
						}
					}
					catch (FileNotFoundException)
					{
						result = null;
					}
					catch (DirectoryNotFoundException)
					{
						result = null;
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(1341129u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetRenditions: Exception when attempting to read image renditions XML {0} {1}", ex3.Message, ex3.StackTrace);
						throw;
					}
					if (result == null)
					{
						ULS.SendTraceTag(1341130u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetRenditions: Image rendition XML not found, returning the default renditions...");
						Guid iD = rootWeb.GetCatalog((SPListTemplateType)116).ID;
						result = new ImageRenditionCollection
						{
							nextId = 1,
							siteId = siteId,
							webId = rootWeb.ID,
							listId = iD,
							itemId = -1
						};
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}));
		return result;
	}

	private static void SetRenditions(SPSite site, ImageRenditionCollection renditions)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between Unknown and I4
		try
		{
			ULS.SendTraceTag(1341131u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SetRenditions: Saving new image renditions XML for site {0}", site.ID);
			SPWeb rootWeb = site.RootWeb;
			SPFile val = null;
			SPFolder val2 = null;
			try
			{
				val = rootWeb.GetFile(CommonUtilities.ConcatUrls(site.ServerRelativeUrl, RenditionsLocation));
				val2 = val.ParentFolder;
				((SPSecurableObject)val.DocumentLibrary).CheckPermissions((SPBasePermissions)30);
				if (val.Exists && (int)val.CheckOutType == 2)
				{
					val.CheckOut();
				}
			}
			catch (FileNotFoundException)
			{
				val2 = rootWeb.GetCatalog((SPListTemplateType)116).RootFolder;
			}
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(ImageRenditionCollection));
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractSerializer.WriteObject(memoryStream, renditions);
				val = val2.Files.Add("PublishingImageRenditions.xml", (Stream)memoryStream, true);
			}
			SetImageRenditionsItemContentType(rootWeb, val);
			if ((int)val.Level == 255)
			{
				val.CheckIn(string.Empty, (SPCheckinType)1);
			}
			if ((int)val.Level == 2)
			{
				if (((SPList)val.DocumentLibrary).EnableModeration)
				{
					val.Approve(string.Empty);
				}
				else
				{
					val.Publish(string.Empty);
				}
			}
			foreach (ImageRendition rendition in renditions.renditions)
			{
				rendition.SaveCurrentValuesAsStored();
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1341132u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "SetRenditions: Exception when attempting to write image renditions XML {0} {1}", ex2.Message, ex2.StackTrace);
			throw;
		}
	}

	private static void SetImageRenditionsItemContentType(SPWeb rootWeb, SPFile xmlFile)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = rootWeb.AvailableContentTypes[SPBuiltInContentTypeId.Document];
		if (val != null)
		{
			xmlFile.Item[SPBuiltInFieldId.ContentType] = val.Name;
			xmlFile.Item.SystemUpdate();
			ULS.SendTraceTag(2160272u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SetImageRenditionsItemContentType: Set renditions file to use document content type in the catalogs list at {0}", rootWeb.Url);
		}
	}

	public IEnumerator<ImageRendition> GetEnumerator()
	{
		return renditions.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return renditions.GetEnumerator();
	}
}
