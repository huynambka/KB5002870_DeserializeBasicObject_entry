using System.Security.Principal;
using System.Text;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class ByteArraySidEncoder : ISidEncoder
{
	public string EncodeSid(string sid)
	{
		SecurityIdentifier securityIdentifier = new SecurityIdentifier(sid);
		byte[] array = new byte[securityIdentifier.BinaryLength];
		securityIdentifier.GetBinaryForm(array, 0);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < securityIdentifier.BinaryLength; i++)
		{
			stringBuilder.AppendFormat("\\{0:x2}", array[i]);
		}
		return stringBuilder.ToString();
	}
}
