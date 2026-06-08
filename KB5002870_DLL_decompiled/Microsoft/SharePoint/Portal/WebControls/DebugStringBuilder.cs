using System.Text;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class DebugStringBuilder
{
	private StringBuilder Builder { get; set; }

	public DebugStringBuilder()
	{
		Builder = new StringBuilder();
	}

	public DebugStringBuilder(int capacity)
	{
		Builder = new StringBuilder(capacity);
	}

	public void Append(string value)
	{
		Builder.Append(value);
	}

	public void AppendLine(string value)
	{
		Builder.Append(value);
	}

	public override string ToString()
	{
		return Builder.ToString();
	}
}
