using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D22 RID: 11554
	internal class BaseXsltInfo
	{
		// Token: 0x0601BFCE RID: 114638 RVA: 0x00981B18 File Offset: 0x0097FD18
		public STransform DeserializeCustomXsl(byte[] deltaCompilationCustomXslBinary)
		{
			MemoryStream memoryStream = new MemoryStream();
			STransform stransform = null;
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				binaryWriter.Write(deltaCompilationCustomXslBinary);
				binaryWriter.Flush();
				memoryStream.Position = 0L;
				stransform = (STransform)this.delterFormatter.Deserialize(memoryStream);
			}
			return stransform;
		}

		// Token: 0x04017626 RID: 95782
		public STransform baseXslt;

		// Token: 0x04017627 RID: 95783
		public BinaryFormatter delterFormatter;

		// Token: 0x04017628 RID: 95784
		public string hashKey;
	}
}
