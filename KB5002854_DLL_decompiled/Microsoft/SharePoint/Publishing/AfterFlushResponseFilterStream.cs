using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Microsoft.SharePoint.Publishing;

internal class AfterFlushResponseFilterStream : Stream
{
	private static readonly Regex bodyClosing = new Regex("</body>", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private readonly Stream nextFilter;

	private bool afterClosingTags;

	private readonly StringBuilder closingTags = new StringBuilder();

	private Encoding encoding;

	public bool DisableFiltering { get; set; }

	public override bool CanRead => nextFilter.CanRead;

	public override bool CanSeek => nextFilter.CanSeek;

	public override bool CanWrite => nextFilter.CanWrite;

	public override long Length => nextFilter.Length;

	public override long Position
	{
		get
		{
			return nextFilter.Position;
		}
		set
		{
			nextFilter.Position = value;
		}
	}

	public AfterFlushResponseFilterStream(Stream filter, Encoding encoding)
	{
		nextFilter = filter;
		this.encoding = encoding;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (!DisableFiltering)
		{
			string text = encoding.GetString(buffer, offset, count);
			if (afterClosingTags)
			{
				closingTags.Append(text);
				return;
			}
			Match match = bodyClosing.Match(text);
			if (match != null && match.Success)
			{
				afterClosingTags = true;
				closingTags.Append(text.Substring(match.Index));
				if (match.Index == 0)
				{
					return;
				}
				buffer = encoding.GetBytes(text.Substring(0, match.Index));
				offset = 0;
				count = buffer.Length;
			}
		}
		nextFilter.Write(buffer, offset, count);
	}

	internal void SendClosingTags()
	{
		DisableFiltering = true;
		if (closingTags.Length > 0)
		{
			HttpContext.Current.Response.Write(closingTags.ToString());
			closingTags.Length = 0;
		}
	}

	public override void Flush()
	{
		if (afterClosingTags)
		{
			DisableFiltering = true;
		}
		nextFilter.Flush();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return nextFilter.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		nextFilter.SetLength(value);
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return nextFilter.Read(buffer, offset, count);
	}
}
