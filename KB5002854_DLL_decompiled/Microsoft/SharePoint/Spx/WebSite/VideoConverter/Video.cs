using System.Drawing;

namespace Microsoft.SharePoint.Spx.WebSite.VideoConverter;

public class Video
{
	private string id = string.Empty;

	private string embed = string.Empty;

	private VideoProvider provider;

	private string url = string.Empty;

	private string permission = string.Empty;

	private int width = 425;

	private int height = 350;

	private bool isUploading;

	private string username = string.Empty;

	private string editorFormat = string.Empty;

	private Bitmap snapshot;

	public string Id => id;

	public string EditorFormat => editorFormat;

	public string EmbedFormat => embed;

	public VideoProvider Provider => provider;

	public string Url => url;

	public int Width => width;

	public int Height => height;

	public bool IsUploading
	{
		get
		{
			return isUploading;
		}
		set
		{
			isUploading = value;
		}
	}

	public string Username
	{
		get
		{
			return username;
		}
		set
		{
			username = value;
		}
	}

	public string Permission
	{
		get
		{
			return permission;
		}
		set
		{
			permission = value;
		}
	}

	public Bitmap Snapshot
	{
		get
		{
			return snapshot;
		}
		set
		{
			snapshot = value;
		}
	}

	public Video(string id, string url, string embed, string editorFormat, VideoProvider provider, int width, int height)
	{
		this.id = id;
		this.url = url;
		this.embed = embed;
		this.provider = provider;
		this.width = width;
		this.height = height;
		this.editorFormat = editorFormat;
	}

	protected Video()
	{
	}

	public override bool Equals(object obj)
	{
		return (obj as Video).Id == Id;
	}

	public override int GetHashCode()
	{
		return Id.GetHashCode();
	}
}
