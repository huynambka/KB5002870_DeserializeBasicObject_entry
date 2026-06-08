using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

internal static class JsonUtilClass
{
	internal static void OutputJson<t>(this t data, Page page, string name)
	{
		if (data == null)
		{
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			byte[] bytes = Encoding.Default.GetBytes("var " + name + " = ");
			memoryStream.Write(bytes, 0, bytes.Length);
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(t));
			dataContractJsonSerializer.WriteObject(memoryStream, data);
			byte[] bytes2 = Encoding.Default.GetBytes(";");
			memoryStream.Write(bytes2, 0, bytes2.Length);
			SPPageContentManager.RegisterClientScriptBlock(page, typeof(t), name, Encoding.Default.GetString(memoryStream.ToArray()));
		}
		finally
		{
			memoryStream.Close();
			memoryStream.Dispose();
		}
	}
}
