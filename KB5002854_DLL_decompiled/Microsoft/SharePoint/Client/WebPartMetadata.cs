using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Client;

[ClientCallableMetadataType(Name = "WebPart", ServerTypeId = "{612a6bd9-6c99-43c9-813a-8d7e19702118}", ScriptClientNamespace = "SP.WebParts", ManagedClientNamespace = "Microsoft.SharePoint.Client.WebParts", MetadataTypeFor = typeof(WebPart))]
internal class WebPartMetadata
{
	[ClientCallable]
	public string Title
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ClientCallable]
	public bool IsClosed => false;

	[ClientCallable]
	public int ZoneIndex => 0;

	[ClientCallable]
	public string TitleUrl
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ClientCallable]
	public string Subtitle => null;

	[ClientCallable]
	public bool Hidden
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ClientCallable]
	public WebPartExportModeMetadata ExportMode
	{
		get
		{
			return WebPartExportModeMetadata.None;
		}
		set
		{
		}
	}

	[ClientCallableProperty(DelegateMethodName = "Microsoft.SharePoint.Client.WebPartMetadata.CustomProperties")]
	public SPPropertyValues Properties => null;

	internal static SPPropertyValues CustomProperties(WebPart webpart)
	{
		return new SPWebPartPropertyValues(webpart);
	}
}
