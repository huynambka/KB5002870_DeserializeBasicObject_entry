using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

internal sealed class ShareMailComposer
{
	private const string HtmlBodySourcePath = "ShareEmailBody.html";

	private const string EmptyDocumentPreviewImagePath = "EmptyDocumentPreview.png";

	private const string DocVizImageSourcePath = "cid:DocumentPreview.jpg";

	private const string ImageResolution = "Width1024";

	private const bool UseEmbeddedColorManagement = true;

	private readonly MiddleTierApi middleTierApi;

	private readonly IDelveApiContext apiContext;

	public ShareMailComposer(IDelveApiContext apiContext, MiddleTierApi middleTierApi)
	{
		this.middleTierApi = middleTierApi;
		this.apiContext = apiContext;
	}

	public async Task<byte[]> DownloadDocumentPreviewAsync(ContentItem item)
	{
		try
		{
			string queryString = string.Empty;
			string previewAddress = ((item.PreviewInfo != null) ? item.PreviewInfo.Address : string.Empty);
			if (!string.IsNullOrEmpty(previewAddress) && previewAddress.Contains("?"))
			{
				queryString = previewAddress.Substring(previewAddress.IndexOf('?') + 1);
			}
			if (string.IsNullOrEmpty(previewAddress))
			{
				ULS.SendTraceTag(17839821u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Preview address is empty, getting the local placeholder image");
				return CropImage(GetLocalImageWithPath("EmptyDocumentPreview.png"));
			}
			string siteId = HttpUtility.ParseQueryString(queryString).Get("guidSite");
			string webId = HttpUtility.ParseQueryString(queryString).Get("guidWeb");
			string uniqueId = HttpUtility.ParseQueryString(queryString).Get("guidFile");
			string docId = HttpUtility.ParseQueryString(queryString).Get("docid");
			string token = HttpUtility.ParseQueryString(queryString).Get("metadataToken");
			string listItemId = HttpUtility.ParseQueryString(queryString).Get("listitemid");
			string index = HttpUtility.ParseQueryString(queryString).Get("index");
			string resolution = "Width1024";
			string path = HttpUtility.ParseQueryString(queryString).Get("path");
			using HttpResponseMessage responseMessage = await middleTierApi.GetPreviewAsync(siteId, webId, uniqueId, docId, token, listItemId, index, resolution, path);
			byte[] previewBytes = await responseMessage.Content.ReadAsByteArrayAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (previewBytes != null && previewBytes.Length > 0)
			{
				return CropImage(previewBytes);
			}
			ULS.SendTraceTag(17839822u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Preview image data is not valid, getting the default placeholder image instead");
			return CropImage(GetLocalImageWithPath("EmptyDocumentPreview.png"));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17584134u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not download the documentPreview. Error Message: {0}", ex);
		}
		return null;
	}

	public async Task<byte[]> GetProfileImageForSender(string senderEmailAddress)
	{
		try
		{
			ProfileImageProvider profileImageProvider = new ProfileImageProvider(apiContext);
			using HttpResponseMessage responseMessage = await profileImageProvider.GetPersonProfileImage(null, senderEmailAddress, "L", disablePlaceholders: true).ConfigureAwait(continueOnCapturedContext: false);
			using Stream mugshotImageStream = await responseMessage.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
			return CropImageToCircle(mugshotImageStream, Color.White);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17584135u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not get the profile image for Share Email. Error Message: {0}", ex);
		}
		return null;
	}

	private static byte[] CropImage(byte[] sourceImage)
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream(sourceImage, 0, sourceImage.Length);
			memoryStream.Write(sourceImage, 0, sourceImage.Length);
			using Image image = Image.FromStream(memoryStream, useEmbeddedColorManagement: true);
			int width = image.Width;
			int height = image.Height;
			height = ((height >= width / 2) ? (width / 2) : height);
			using Bitmap bitmap = new Bitmap(width, height);
			using Graphics graphics = Graphics.FromImage(bitmap);
			Rectangle destRect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
			Rectangle srcRect = new Rectangle(0, 0, width, height);
			graphics.DrawImage(image, destRect, srcRect, GraphicsUnit.Pixel);
			using MemoryStream memoryStream2 = new MemoryStream();
			bitmap.Save(memoryStream2, ImageFormat.Jpeg);
			return memoryStream2.ToArray();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17839823u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not get the Default (Empty)Image for the document. Error Message: {0}", ex);
		}
		return null;
	}

	private static byte[] CropImageToCircle(Stream mugshotByteArrayStream, Color backgroundColor)
	{
		using (mugshotByteArrayStream)
		{
			Image image = Image.FromStream(mugshotByteArrayStream, useEmbeddedColorManagement: true);
			using Image image2 = new Bitmap(image.Width, image.Height, image.PixelFormat);
			using (Graphics graphics = Graphics.FromImage(image2))
			{
				using (Brush brush = new SolidBrush(backgroundColor))
				{
					graphics.FillRectangle(brush, 0, 0, image2.Width, image2.Height);
				}
				using GraphicsPath graphicsPath = new GraphicsPath();
				int num = Math.Abs(image2.Width - image2.Height);
				int x = 0;
				int y = 0;
				int num2 = 0;
				if (image2.Width >= image2.Height)
				{
					x = num / 2;
					num2 = image2.Height;
				}
				else
				{
					y = num / 2;
					num2 = image2.Width;
				}
				graphicsPath.AddEllipse(x, y, num2, num2);
				graphics.SetClip(graphicsPath);
				graphics.DrawImage(image, 0, 0);
			}
			using MemoryStream memoryStream = new MemoryStream();
			image2.Save(memoryStream, ImageFormat.Jpeg);
			return memoryStream.ToArray();
		}
	}

	public string ConstructMailBody(ShareMailData mailData)
	{
		try
		{
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ShareEmailBody.html");
			if (stream != null)
			{
				using (StreamReader streamReader = new StreamReader(stream))
				{
					string format = streamReader.ReadToEnd();
					ULS.SendTraceTag(17839824u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Template is read successfully");
					string text = string.Empty;
					if (mailData.ImageBytes != null)
					{
						text = ((mailData.ImageBytes.Length > 0) ? "cid:DocumentPreview.jpg" : string.Empty);
					}
					return string.Format(format, mailData.SenderFullName, mailData.MessageText, mailData.DocumentAddress, mailData.DocumentTitle, text);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17584136u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not construct the email body. Check if the tmplate file exists and is in correct format. Error Message: {0}", ex);
		}
		throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Share Email body could not be constructed.");
	}

	public byte[] GetLocalImageWithPath(string path)
	{
		try
		{
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path);
			using MemoryStream memoryStream = new MemoryStream();
			if (stream != null)
			{
				stream.CopyTo(memoryStream);
				return memoryStream.ToArray();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17584137u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not open the resource file. Error Message: {0}", ex);
		}
		return null;
	}
}
