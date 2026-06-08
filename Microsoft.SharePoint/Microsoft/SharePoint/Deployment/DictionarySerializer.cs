using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001778 RID: 6008
	internal class DictionarySerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F90B RID: 63755 RVA: 0x00611EC8 File Offset: 0x006100C8
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			MetaInfoProperty metaInfoProperty = dictionaryEntry.Value as MetaInfoProperty;
			if (metaInfoProperty == null)
			{
				metaInfoProperty = new MetaInfoProperty((string)dictionaryEntry.Key, dictionaryEntry.Value);
			}
			metaInfoProperty.Serialize(info);
		}

		// Token: 0x0600F90C RID: 63756 RVA: 0x00611F0C File Offset: 0x0061010C
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(info);
			MetaInfoProperty metaInfoProperty = new MetaInfoProperty(serializationInfoHelper);
			DictionaryEntry dictionaryEntry = new DictionaryEntry(metaInfoProperty.Name, metaInfoProperty);
			return dictionaryEntry;
		}
	}
}
