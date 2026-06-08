using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B02 RID: 6914
	public sealed class SPIdentityContextSerializer
	{
		// Token: 0x06011342 RID: 70466 RVA: 0x006AE084 File Offset: 0x006AC284
		public SPIdentityContextSerializer(IIdentityClaimsResolver resolver)
		{
			if (resolver == null)
			{
				throw new ArgumentNullException("resolver");
			}
			this._resolver = resolver;
		}

		// Token: 0x06011343 RID: 70467 RVA: 0x006AE0A4 File Offset: 0x006AC2A4
		public byte[] GetBytes(SPIdentityContext identity)
		{
			if (identity == null)
			{
				return null;
			}
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(memoryStream, Encoding.UTF8, false))
				{
					xmlDictionaryWriter.WriteStartElement("root");
					xmlDictionaryWriter.WriteAttributeString("type", "object");
					this.Write(xmlDictionaryWriter, identity);
					xmlDictionaryWriter.WriteEndElement();
				}
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06011344 RID: 70468 RVA: 0x006AE130 File Offset: 0x006AC330
		public SPIdentityContext GetIdentityContext(byte[] serialized)
		{
			if (serialized == null)
			{
				return null;
			}
			SPIdentityContext spidentityContext;
			using (MemoryStream memoryStream = new MemoryStream(serialized))
			{
				using (XmlDictionaryReader xmlDictionaryReader = JsonReaderWriterFactory.CreateJsonReader(memoryStream, XmlDictionaryReaderQuotas.Max))
				{
					xmlDictionaryReader.ReadStartElement("root");
					spidentityContext = this.Read(xmlDictionaryReader);
					xmlDictionaryReader.ReadEndElement();
				}
			}
			return spidentityContext;
		}

		// Token: 0x06011345 RID: 70469 RVA: 0x006AE1A4 File Offset: 0x006AC3A4
		private void Write(XmlDictionaryWriter writer, SPIdentityContext identity)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			identity.WriteTo(writer, this._resolver);
		}

		// Token: 0x06011346 RID: 70470 RVA: 0x006AE1C1 File Offset: 0x006AC3C1
		private SPIdentityContext Read(XmlDictionaryReader reader)
		{
			return SPIdentityContext.ReadFrom(reader, this._resolver);
		}

		// Token: 0x0400B6B3 RID: 46771
		private IIdentityClaimsResolver _resolver;
	}
}
