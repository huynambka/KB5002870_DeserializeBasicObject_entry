using System.Text;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

public class Body
{
	private byte[] text;

	private string extension;

	private string contentType;

	public byte[] Text
	{
		get
		{
			return text;
		}
		set
		{
			if (value != null)
			{
				text = value;
			}
			else
			{
				text = new byte[0];
			}
		}
	}

	public string ContentType => contentType;

	public Body()
	{
	}

	public Body(BodyType body)
	{
		contentType = "text/html";
		if (body != null && !string.IsNullOrEmpty(body.Value))
		{
			text = Encoding.UTF8.GetBytes(body.Value);
			if (body.BodyType1 == BodyTypeType.HTML)
			{
				extension = "html";
			}
		}
		else
		{
			text = new byte[0];
		}
	}
}
