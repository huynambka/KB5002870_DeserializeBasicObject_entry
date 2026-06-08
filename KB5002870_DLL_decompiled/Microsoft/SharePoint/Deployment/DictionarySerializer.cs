using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment;

internal class DictionarySerializer : DeploymentSerializationSurrogate
{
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

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		SerializationInfoHelper infoHelper = new SerializationInfoHelper(info);
		MetaInfoProperty metaInfoProperty = new MetaInfoProperty(infoHelper);
		DictionaryEntry dictionaryEntry = new DictionaryEntry(metaInfoProperty.Name, metaInfoProperty);
		return dictionaryEntry;
	}
}
