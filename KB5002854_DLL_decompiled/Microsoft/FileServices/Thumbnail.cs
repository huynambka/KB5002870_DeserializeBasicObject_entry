using System;
using System.IO;
using System.Net;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "thumbnail", RequiredRight = ResourceRight.None, ServerTypeId = "13DDD0A6-D95A-4A62-BAB3-363AE06EB73E", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Thumbnail
{
	private const int DefaultProofTokenExpirationDays = 1;

	private readonly FileSystemItem m_item;

	private readonly Lazy<Tuple<int, int, PreviewImageResolution>> m_scaledDimensions;

	[ClientCallableProperty(Name = "width", RequiredRight = ResourceRight.None)]
	public int Width => m_scaledDimensions.Value.Item1;

	[ClientCallableProperty(Name = "height", RequiredRight = ResourceRight.None)]
	public int Height => m_scaledDimensions.Value.Item2;

	[ClientCallableProperty(Name = "url", RequiredRight = ResourceRight.None)]
	public string Url { get; set; }

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "content", RequiredRight = ResourceRight.None)]
	public Stream Content
	{
		get
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null)
			{
				current.Location = new Uri(Url);
				current.StatusCode = HttpStatusCode.Found;
			}
			return Stream.Null;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "thumbnailContent", Internal = true, RequiredRight = ResourceRight.None)]
	public Stream ThumbnailContent
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			using Stream stream = PreviewGenerationUtils.OpenPreviewStream(m_item.Item.File, m_scaledDimensions.Value.Item3);
			string text = default(string);
			int num = default(int);
			int num2 = default(int);
			PreviewImageSource val = default(PreviewImageSource);
			if (stream != null)
			{
				return SPDocumentPreviewData.ParseDocumentPreviewStream(stream, ref text, ref num, ref num2, ref val);
			}
			return null;
		}
	}

	public Thumbnail(int desiredWidth, int desiredHeight, Lazy<Tuple<int, int, PreviewImageResolution>> scaledDimenions, FileSystemItem item, string size)
	{
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		m_item = item;
		m_scaledDimensions = scaledDimenions;
		if (m_scaledDimensions == null)
		{
			m_scaledDimensions = new Lazy<Tuple<int, int, PreviewImageResolution>>(() => Tuple.Create<int, int, PreviewImageResolution>(desiredWidth, desiredHeight, PreviewStreamConstants.GetBestResolution(desiredWidth, desiredHeight)));
		}
		Uri uri = null;
		if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.MediaTAForThumbnail))
		{
			if (m_item.Item != null)
			{
				string extension = Path.GetExtension(m_item.Item.Url);
				SPWeb web = m_item.Item.Web;
				_ = m_item.Item.Web.Site;
				MediaTAUrlGenerator val = new MediaTAUrlGenerator(web, m_item.Item, m_item.Item.UniqueId, extension, m_item.Item.Level);
				uri = new Uri(val.GenerateThumbnailUrl(false, (int?)desiredWidth, (int?)desiredHeight));
			}
			else
			{
				string extension2 = Path.GetExtension(m_item.Name);
				string leftPart = new Uri(m_item.InternalWebUrl).GetLeftPart(UriPartial.Authority);
				MediaTAUrlGenerator val2 = new MediaTAUrlGenerator(m_item.WebId, m_item.SiteId, leftPart, m_item.ListId, m_item.UniqueId, extension2, (SPFileLevel)1, 1033u, true);
				uri = new Uri(val2.GenerateThumbnailUrl(false, (int?)desiredWidth, (int?)desiredHeight));
			}
		}
		else
		{
			uri = new Uri(UrlHelper.GenerateThumbnailUrl(m_item, size));
			uri = ProofTokenUtility.AddHashedProofTokenToUri(m_item.Drive.Web, uri, DateTime.UtcNow.AddDays(1.0), false, false);
		}
		Url = uri.OriginalString;
	}
}
